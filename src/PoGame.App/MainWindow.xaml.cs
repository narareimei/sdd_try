using System.Windows;
using System.Windows.Media;
using PoGame.App.Audio;
using PoGame.App.Views;
using PoGame.Core.Models;
using PoGame.Core.Storage;

namespace PoGame.App;

/// <summary>
/// アプリケーション全体の画面遷移と共通の音声・記録管理を保持するメインウィンドウです。
/// </summary>
public partial class MainWindow : Window
{
    private readonly AnimalSoundPlayer _soundPlayer = new();
    private readonly GameRecordStore _recordStore = new();

    public MainWindow()
    {
        InitializeComponent();
        ShowTitleView();
    }

    /// <summary>
    /// タイトル・レベル選択画面を表示します。
    /// </summary>
    public void ShowTitleView()
    {
        HomeButton.Visibility = Visibility.Collapsed;
        MainContent.Content = new TitleView(this);
    }

    /// <summary>
    /// 指定された強さレベルで 5×5 リバーシ対局画面を表示します。
    /// </summary>
    /// <param name="difficulty">選択された強さレベル</param>
    public void ShowGameView(DifficultyLevel difficulty)
    {
        HomeButton.Visibility = Visibility.Visible;
        MainContent.Content = new GameView(this, difficulty, _soundPlayer, _recordStore);
    }

    /// <summary>
    /// プレイ記録の一覧・再生画面を表示します。
    /// </summary>
    public void ShowReplayView()
    {
        HomeButton.Visibility = Visibility.Visible;
        MainContent.Content = new ReplayView(this, _soundPlayer, _recordStore);
    }

    private void MuteButton_Click(object sender, RoutedEventArgs e)
    {
        _soundPlayer.IsMuted = !_soundPlayer.IsMuted;

        if (_soundPlayer.IsMuted)
        {
            MuteButton.Content = "🔇 音声：オフ";
            MuteButton.Background = new SolidColorBrush(Color.FromRgb(0xBD, 0xC3, 0xC7));
        }
        else
        {
            MuteButton.Content = "🔊 音声：オン";
            MuteButton.Background = new SolidColorBrush(Color.FromRgb(0xEC, 0xF0, 0xF1));
        }
    }

    private void HomeButton_Click(object sender, RoutedEventArgs e)
    {
        ShowTitleView();
    }
}
