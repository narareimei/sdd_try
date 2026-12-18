using System.Windows;
using System.Windows.Controls;
using PoGame.Core.Models;

namespace PoGame.App.Views;

/// <summary>
/// タイトル画面および強さレベル（3段階）の選択画面です。
/// </summary>
public partial class TitleView : UserControl
{
    private readonly MainWindow _mainWindow;

    public TitleView(MainWindow mainWindow)
    {
        InitializeComponent();
        _mainWindow = mainWindow;
    }

    private DifficultyLevel GetSelectedDifficulty()
    {
        if (Level2Radio.IsChecked == true) return DifficultyLevel.Intermediate;
        if (Level3Radio.IsChecked == true) return DifficultyLevel.Unbeatable;
        return DifficultyLevel.Beginner;
    }

    private void StartGameButton_Click(object sender, RoutedEventArgs e)
    {
        _mainWindow.ShowGameView(GetSelectedDifficulty());
    }

    private void OpenReplayButton_Click(object sender, RoutedEventArgs e)
    {
        _mainWindow.ShowReplayView();
    }
}
