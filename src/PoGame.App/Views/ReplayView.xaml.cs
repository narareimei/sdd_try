using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using PoGame.App.Audio;
using PoGame.App.Controls;
using PoGame.Core.Game;
using PoGame.Core.Models;
using PoGame.Core.Storage;

namespace PoGame.App.Views;

/// <summary>
/// 保存されたプレイ記録の一覧表示および 1 手ずつの盤面再生を行う画面です。
/// </summary>
public partial class ReplayView : UserControl
{
    private readonly MainWindow _mainWindow;
    private readonly AnimalSoundPlayer _soundPlayer;
    private readonly GameRecordStore _recordStore;
    private readonly DispatcherTimer _autoPlayTimer;

    private readonly PieceControl[,] _pieceControls = new PieceControl[Board.Size, Board.Size];
    private List<GameRecord> _records = new();
    private GameRecord? _selectedRecord;
    private int _currentStep;

    public ReplayView(
        MainWindow mainWindow,
        AnimalSoundPlayer soundPlayer,
        GameRecordStore recordStore)
    {
        InitializeComponent();
        _mainWindow = mainWindow;
        _soundPlayer = soundPlayer;
        _recordStore = recordStore;

        _autoPlayTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(950)
        };
        _autoPlayTimer.Tick += AutoPlayTimer_Tick;
        Unloaded += (_, _) => _autoPlayTimer.Stop();

        BuildReplayGrid();
        LoadRecords();
    }

    /// <summary>
    /// 再生用の 5×5 盤面グリッドを構築します。
    /// </summary>
    private void BuildReplayGrid()
    {
        ReplayBoardGrid.Children.Clear();
        for (int r = 0; r < Board.Size; r++)
        {
            for (int c = 0; c < Board.Size; c++)
            {
                var piece = new PieceControl();
                var border = new Border
                {
                    Margin = new Thickness(2.5),
                    Background = new SolidColorBrush(Color.FromRgb(0x2E, 0x7D, 0x32)),
                    BorderBrush = new SolidColorBrush(Color.FromRgb(0x1B, 0x4D, 0x1E)),
                    BorderThickness = new Thickness(2),
                    Child = piece
                };

                _pieceControls[r, c] = piece;
                ReplayBoardGrid.Children.Add(border);
            }
        }
    }

    /// <summary>
    /// ローカル保存されているプレイ記録を読み込んで一覧に表示します。
    /// </summary>
    private void LoadRecords()
    {
        StopAutoPlay();
        _records = _recordStore.LoadAll();
        RecordListBox.Items.Clear();

        if (_records.Count == 0)
        {
            EmptyMessageText.Visibility = Visibility.Visible;
            _selectedRecord = null;
            _currentStep = 0;
            DeleteRecordButton.IsEnabled = false;
            RenderBoardAtStep(0, playVoice: false);
            return;
        }

        EmptyMessageText.Visibility = Visibility.Collapsed;
        foreach (var rec in _records)
        {
            var item = new ListBoxItem
            {
                Tag = rec,
                Padding = new Thickness(10, 8, 10, 8),
                Content = $"{rec.PlayedAt:yyyy/MM/dd HH:mm}\n{rec.Difficulty.ToDisplayText()}\n{rec.Result.ToDisplayText()}（犬 {rec.DogCount} - ネズミ {rec.MouseCount}）"
            };
            RecordListBox.Items.Add(item);
        }

        RecordListBox.SelectedIndex = 0;
    }

    private void RecordListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        StopAutoPlay();
        if (RecordListBox.SelectedItem is ListBoxItem { Tag: GameRecord record })
        {
            _selectedRecord = record;
            _currentStep = 0;
            DeleteRecordButton.IsEnabled = true;
            RenderBoardAtStep(0, playVoice: false);
        }
        else
        {
            _selectedRecord = null;
            DeleteRecordButton.IsEnabled = false;
        }
    }

    /// <summary>
    /// 指定された手数（0〜総手数）までの手順を初期盤面から順に再現して画面に描画します。
    /// </summary>
    private void RenderBoardAtStep(int step, bool playVoice)
    {
        var board = new Board();

        if (_selectedRecord is null)
        {
            DrawBoard(board);
            StepCounterText.Text = "記録がありません";
            StepDetailText.Text = "まずは対局を 1 局完了すると、ここに記録が表示されます。";
            UpdateControlButtons();
            return;
        }

        int clampedStep = Math.Clamp(step, 0, _selectedRecord.Moves.Count);
        MoveRecord? lastMove = null;

        for (int i = 0; i < clampedStep; i++)
        {
            lastMove = _selectedRecord.Moves[i];
            if (!lastMove.IsPass && lastMove.Row.HasValue && lastMove.Column.HasValue)
            {
                board.ApplyMove(new Position(lastMove.Row.Value, lastMove.Column.Value), lastMove.Player);
            }
        }

        _currentStep = clampedStep;
        DrawBoard(board);

        if (playVoice && lastMove is { IsPass: false, FlippedPositions.Count: > 0 })
        {
            _soundPlayer.PlayAnimalVoice(lastMove.Player);
        }

        StepCounterText.Text = $"{_currentStep} / {_selectedRecord.Moves.Count} 手目（犬 {board.DogCount} - ネズミ {board.MouseCount}）";

        if (_currentStep == 0 || lastMove is null)
        {
            StepDetailText.Text = "開始時の盤面です。「次の手」または「自動再生」で進められます。";
        }
        else if (lastMove.IsPass)
        {
            StepDetailText.Text = $"{lastMove.Player.ToJapaneseName()} は置ける場所がないためパスしました。";
        }
        else if (lastMove.Row.HasValue && lastMove.Column.HasValue)
        {
            var pos = new Position(lastMove.Row.Value, lastMove.Column.Value);
            StepDetailText.Text = $"{lastMove.Player.ToJapaneseName()} が {pos.ToJapaneseLabel()} に置きました。";
        }

        UpdateControlButtons();
    }

    private void DrawBoard(Board board)
    {
        for (int r = 0; r < Board.Size; r++)
        {
            for (int c = 0; c < Board.Size; c++)
            {
                _pieceControls[r, c].PieceState = board.GetCell(r, c);
            }
        }
    }

    private void UpdateControlButtons()
    {
        bool hasRecord = _selectedRecord is not null;
        int total = _selectedRecord?.Moves.Count ?? 0;

        FirstButton.IsEnabled = hasRecord && _currentStep > 0;
        PrevButton.IsEnabled = hasRecord && _currentStep > 0;
        NextButton.IsEnabled = hasRecord && _currentStep < total;
        AutoPlayButton.IsEnabled = hasRecord && total > 0;
    }

    private void FirstButton_Click(object sender, RoutedEventArgs e)
    {
        StopAutoPlay();
        RenderBoardAtStep(0, playVoice: false);
    }

    private void PrevButton_Click(object sender, RoutedEventArgs e)
    {
        StopAutoPlay();
        RenderBoardAtStep(_currentStep - 1, playVoice: false);
    }

    private void NextButton_Click(object sender, RoutedEventArgs e)
    {
        StopAutoPlay();
        RenderBoardAtStep(_currentStep + 1, playVoice: true);
    }

    private void AutoPlayButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedRecord is null) return;

        if (_autoPlayTimer.IsEnabled)
        {
            StopAutoPlay();
            return;
        }

        // 最後まで進んでいる場合は最初から自動再生し直します
        if (_currentStep >= _selectedRecord.Moves.Count)
        {
            RenderBoardAtStep(0, playVoice: false);
        }

        _autoPlayTimer.Start();
        AutoPlayButton.Content = "⏸ 一時停止";
    }

    private void AutoPlayTimer_Tick(object? sender, EventArgs e)
    {
        if (_selectedRecord is null || _currentStep >= _selectedRecord.Moves.Count)
        {
            StopAutoPlay();
            return;
        }

        RenderBoardAtStep(_currentStep + 1, playVoice: true);

        if (_currentStep >= _selectedRecord.Moves.Count)
        {
            StopAutoPlay();
        }
    }

    private void StopAutoPlay()
    {
        _autoPlayTimer.Stop();
        AutoPlayButton.Content = "▶ 自動再生";
    }

    private void DeleteRecordButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedRecord is null) return;

        _recordStore.Delete(_selectedRecord.Id);
        LoadRecords();
    }
}
