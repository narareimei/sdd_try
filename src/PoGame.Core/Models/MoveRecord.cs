namespace PoGame.Core.Models;

/// <summary>
/// 対局中の「1手」の記録を表します。
/// パスした場合も 1 手として記録し、再生時に手番の流れを正確に再現できるようにします。
/// </summary>
public sealed class MoveRecord
{
    /// <summary>何手目か（1 から始まる連番）</summary>
    public int TurnNumber { get; set; }

    /// <summary>この手を打った（またはパスした）側の駒</summary>
    public CellState Player { get; set; }

    /// <summary>置ける場所がなくパスした手であれば true</summary>
    public bool IsPass { get; set; }

    /// <summary>駒を置いた行番号（0〜4）。パスの場合は null</summary>
    public int? Row { get; set; }

    /// <summary>駒を置いた列番号（0〜4）。パスの場合は null</summary>
    public int? Column { get; set; }

    /// <summary>
    /// この手によって裏返された相手の駒の座標一覧です。
    /// 鳴き声の再生判定や、再生画面でのハイライト表示に利用します。
    /// </summary>
    public List<Position> FlippedPositions { get; set; } = new();
}
