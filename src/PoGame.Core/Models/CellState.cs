namespace PoGame.Core.Models;

/// <summary>
/// 盤面の各マスに置かれている駒の状態を表します。
/// 表が「犬」、裏が「ネズミ」の駒に対応しています。
/// </summary>
public enum CellState
{
    /// <summary>まだ駒が置かれていない空きマス</summary>
    Empty = 0,

    /// <summary>表向き（犬のイラスト）の駒。デフォルトではプレイヤー側です。</summary>
    Dog = 1,

    /// <summary>裏向き（ネズミのイラスト）の駒。デフォルトではコンピュータ側です。</summary>
    Mouse = 2
}

/// <summary>
/// <see cref="CellState"/> に対する便利な補助メソッドを提供します。
/// </summary>
public static class CellStateExtensions
{
    /// <summary>
    /// 現在の駒と反対側（相手側）の駒を返します。
    /// 駒を裏返す処理や手番交代でよく使うため、共通メソッドとして切り出しています。
    /// </summary>
    /// <param name="state">現在の駒の状態</param>
    /// <returns>犬ならネズミ、ネズミなら犬。空きマスの場合は例外を送出します。</returns>
    public static CellState Opponent(this CellState state) => state switch
    {
        CellState.Dog => CellState.Mouse,
        CellState.Mouse => CellState.Dog,
        _ => throw new ArgumentOutOfRangeException(nameof(state), state, "空きマスには相手の駒が存在しません。")
    };

    /// <summary>
    /// 画面表示やログ出力向けの日本語名称を返します。
    /// </summary>
    /// <param name="state">駒の状態</param>
    /// <returns>日本語の名称（「犬」「ネズミ」「空き」）</returns>
    public static string ToJapaneseName(this CellState state) => state switch
    {
        CellState.Dog => "犬",
        CellState.Mouse => "ネズミ",
        _ => "空き"
    };
}
