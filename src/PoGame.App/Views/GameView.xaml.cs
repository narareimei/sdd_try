using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using PoGame.App.Audio;
using PoGame.App.Controls;
using PoGame.Core.AI;
using PoGame.Core.Game;
using PoGame.Core.Models;
using PoGame.Core.Storage;

namespace PoGame.App.Views;

/// <summary>
/// 5×5 一人プレイ用リバーシの対局画面です。
/// プレイヤーの着手、コンピュータ AI の非同期思考、裏返し時の鳴き声再生、終局時の記録保存を行います。
/// </summary>
public partial class GameView : UserControl
{
    private readonly MainWindow _mainWindow;
    private readonly DifficultyLevel _difficulty;
    private readonly AnimalSoundPlayer _soundPlayer;
    private readonly GameRecordStore _recordStore;
    private readonly ComputerPlayer _aiPlayer = new();

    private ReversiGame _game;
    private bool _isAiThinking;
    private bool _isRecordSaved;

    // 5×5 の各マスボタンと駒表示コントロールを配列で保持し、高速に再描画できるようにします
    private readonly Button[,] _cellButtons = new Button[Board.Size, Board.Size];
    private readonly PieceControl[,] _pieceControls = new PieceControl[Board.Size, Board.Size];
    private readonly Ellipse[,] _legalHints = new Ellipse[Board.Size, Board.Size];

    public GameView(
        MainWindow mainWindow,
        DifficultyLevel difficulty,
        AnimalSoundPlayer soundPlayer,
        GameRecordStore recordStore)
    {
        InitializeComponent();
        _mainWindow = mainWindow;
        _difficulty = difficulty;
        _soundPlayer = soundPlayer;
        _recordStore = recordStore;

        _game = new ReversiGame(_difficulty);
        DifficultyText.Text = _difficulty.ToDisplayText();

        BuildBoardGrid();
        RefreshBoardUi();
    }

    /// <summary>
    /// 5×5 の盤面ボタンと駒表示コントロールを初期化して配置します。
    /// </summary>
    private void BuildBoardGrid()
    {
        BoardGrid.Children.Clear();

        for (int r = 0; r < Board.Size; r++)
        {
            for (int c = 0; c < Board.Size; c++)
            {
                var grid = new Grid();

                // 合法手を示すわかりやすい黄色い丸（置けるマスだけ表示します）
                var hint = new Ellipse
                {
                    Width = 26,
                    Height = 26,
                    Fill = new SolidColorBrush(Color.FromArgb(200, 255, 235, 59)),
                    Stroke = new SolidColorBrush(Color.FromRgb(180, 140, 0)),
                    StrokeThickness = 2,
                    Visibility = Visibility.Collapsed,
                    IsHitTestVisible = false
                };

                var piece = new PieceControl();

                grid.Children.Add(hint);
                grid.Children.Add(piece);

                var button = new Button
                {
                    Content = grid,
                    Margin = new Thickness(3),
                    Background = new SolidColorBrush(Color.FromRgb(0x2E, 0x7D, 0x32)),
                    BorderBrush = new SolidColorBrush(Color.FromRgb(0x1B, 0x4D, 0x1E)),
                    BorderThickness = new Thickness(2),
                    Tag = new Position(r, c),
                    Cursor = System.Windows.Input.Cursors.Hand
                };
                button.Click += CellButton_Click;

                _cellButtons[r, c] = button;
                _pieceControls[r, c] = piece;
                _legalHints[r, c] = hint;

                BoardGrid.Children.Add(button);
            }
        }
    }

    /// <summary>
    /// 現在の盤面状態・駒数・合法手ハイライト・手番表示を画面に反映します。
    /// </summary>
    private void RefreshBoardUi()
    {
        var legalMoves = (!_game.IsGameOver && !_isAiThinking && _game.CurrentPlayer == CellState.Dog)
            ? _game.Board.GetLegalMoves(CellState.Dog).ToHashSet()
            : new HashSet<Position>();

        for (int r = 0; r < Board.Size; r++)
        {
            for (int c = 0; c < Board.Size; c++)
            {
                var pos = new Position(r, c);
                _pieceControls[r, c].PieceState = _game.Board.GetCell(pos);

                bool isLegal = legalMoves.Contains(pos);
                _legalHints[r, c].Visibility = isLegal ? Visibility.Visible : Visibility.Collapsed;
                _cellButtons[r, c].Background = new SolidColorBrush(
                    isLegal
                        ? Color.FromRgb(0x38, 0x8E, 0x3C)
                        : Color.FromRgb(0x2E, 0x7D, 0x32));
            }
        }

        DogCountText.Text = $"{_game.Board.DogCount} 枚";
        MouseCountText.Text = $"{_game.Board.MouseCount} 枚";

        if (_game.IsGameOver)
        {
            TurnText.Text = "対局終了";
            TurnBanner.Background = new SolidColorBrush(Color.FromRgb(0xD4, 0xEF, 0xDF));
            TurnBanner.BorderBrush = new SolidColorBrush(Color.FromRgb(0x1E, 0x84, 0x49));
            ShowGameOver();
        }
        else if (_isAiThinking || _game.CurrentPlayer == CellState.Mouse)
        {
            TurnText.Text = "コンピュータの番です（ネズミ）";
            TurnBanner.Background = new SolidColorBrush(Color.FromRgb(0xEB, 0xED, 0xEF));
            TurnBanner.BorderBrush = new SolidColorBrush(Color.FromRgb(0x5D, 0x6D, 0x7E));
        }
        else
        {
            TurnText.Text = "あなたの番です（犬）";
            TurnBanner.Background = new SolidColorBrush(Color.FromRgb(0xFF, 0xF3, 0xCD));
            TurnBanner.BorderBrush = new SolidColorBrush(Color.FromRgb(0xD3, 0x9E, 0x00));
        }
    }

    private async void CellButton_Click(object sender, RoutedEventArgs e)
    {
        if (_game.IsGameOver || _isAiThinking || _game.CurrentPlayer != CellState.Dog)
        {
            return;
        }

        if (sender is not Button { Tag: Position pos })
        {
            return;
        }

        var outcome = _game.PlayMove(pos);
        if (!outcome.IsSuccess)
        {
            MessageText.Text = "そのマスには置けません。黄色い丸がついているマスを選んでください。";
            return;
        }

        // 駒を裏返して犬が表になったので、犬の鳴き声を再生します
        if (outcome.Move is { FlippedPositions.Count: > 0 })
        {
            _soundPlayer.PlayAnimalVoice(CellState.Dog);
        }

        if (outcome.AutoPassMove is not null)
        {
            MessageText.Text = $"あなたは {pos.ToJapaneseLabel()} に置きました。相手は置ける場所がないためパスします。続けてあなたの番です。";
        }
        else
        {
            MessageText.Text = $"あなたは {pos.ToJapaneseLabel()} に置きました。";
        }

        RefreshBoardUi();

        // 次がコンピュータ（ネズミ）の番であれば思考を開始します
        if (!_game.IsGameOver && _game.CurrentPlayer == CellState.Mouse)
        {
            await RunComputerTurnsAsync();
        }
    }

    /// <summary>
    /// コンピュータの手番を実行します。プレイヤーがパスになった場合は続けてコンピュータが打ちます。
    /// </summary>
    private async Task RunComputerTurnsAsync()
    {
        _isAiThinking = true;
        RefreshBoardUi();

        try
        {
            while (!_game.IsGameOver && _game.CurrentPlayer == CellState.Mouse)
            {
                // 年配の方にも相手の手が見えるよう少し間を置きつつ、別スレッドで思考計算を行います
                var snapshot = _game.Board.Clone();
                Position? chosen = await Task.Run(async () =>
                {
                    await Task.Delay(450);
                    return _aiPlayer.ChooseMove(snapshot, CellState.Mouse, _difficulty);
                });

                if (chosen is null)
                {
                    break;
                }

                var outcome = _game.PlayMove(chosen.Value);
                if (!outcome.IsSuccess)
                {
                    break;
                }

                // 駒を裏返してネズミが表になったので、ネズミの鳴き声を再生します
                if (outcome.Move is { FlippedPositions.Count: > 0 })
                {
                    _soundPlayer.PlayAnimalVoice(CellState.Mouse);
                }

                if (outcome.AutoPassMove is not null)
                {
                    MessageText.Text = $"相手は {chosen.Value.ToJapaneseLabel()} に置きました。あなたは置ける場所がないためパスします。";
                }
                else
                {
                    MessageText.Text = $"相手は {chosen.Value.ToJapaneseLabel()} に置きました。あなたの番です。";
                }

                RefreshBoardUi();
            }
        }
        finally
        {
            _isAiThinking = false;
            RefreshBoardUi();
        }
    }

    /// <summary>
    /// 終局時の結果表示と、プレイ記録のローカル自動保存を行います。
    /// </summary>
    private void ShowGameOver()
    {
        ResultPanel.Visibility = Visibility.Visible;
        ResultTitleText.Text = _game.Result.ToDisplayText();
        ResultDetailText.Text = $"最終結果：犬 {_game.Board.DogCount} 枚 ／ ネズミ {_game.Board.MouseCount} 枚";
        MessageText.Text = "対局が終わりました。この対局の記録は自動で保存されました。";

        if (!_isRecordSaved)
        {
            _recordStore.Save(_game.ToGameRecord());
            _isRecordSaved = true;
        }
    }

    private void RestartButton_Click(object sender, RoutedEventArgs e)
    {
        _game = new ReversiGame(_difficulty);
        _isAiThinking = false;
        _isRecordSaved = false;
        ResultPanel.Visibility = Visibility.Collapsed;
        MessageText.Text = "新しい対局を始めます。黄色い丸のマスをクリックしてください。";
        RefreshBoardUi();
    }

    private void GoToReplayButton_Click(object sender, RoutedEventArgs e)
    {
        _mainWindow.ShowReplayView();
    }
}
