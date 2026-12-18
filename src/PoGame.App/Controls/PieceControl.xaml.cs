using System.Windows;
using System.Windows.Controls;
using PoGame.Core.Models;

namespace PoGame.App.Controls;

/// <summary>
/// 盤面の 1 マスに表示する「犬（表）」または「ネズミ（裏）」のイラスト駒コントロールです。
/// </summary>
public partial class PieceControl : UserControl
{
    /// <summary>
    /// 表示する駒の状態を指定する依存関係プロパティです。
    /// </summary>
    public static readonly DependencyProperty PieceStateProperty =
        DependencyProperty.Register(
            nameof(PieceState),
            typeof(CellState),
            typeof(PieceControl),
            new PropertyMetadata(CellState.Empty, OnPieceStateChanged));

    /// <summary>
    /// 現在表示している駒の状態（Empty / Dog / Mouse）
    /// </summary>
    public CellState PieceState
    {
        get => (CellState)GetValue(PieceStateProperty);
        set => SetValue(PieceStateProperty, value);
    }

    public PieceControl()
    {
        InitializeComponent();
        UpdateVisual();
    }

    private static void OnPieceStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is PieceControl control)
        {
            control.UpdateVisual();
        }
    }

    /// <summary>
    /// <see cref="PieceState"/> に応じて犬・ネズミ・非表示を切り替えます。
    /// </summary>
    private void UpdateVisual()
    {
        DogCanvas.Visibility = PieceState == CellState.Dog ? Visibility.Visible : Visibility.Collapsed;
        MouseCanvas.Visibility = PieceState == CellState.Mouse ? Visibility.Visible : Visibility.Collapsed;
    }
}
