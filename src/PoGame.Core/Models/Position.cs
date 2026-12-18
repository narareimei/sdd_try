using System.Text.Json.Serialization;

namespace PoGame.Core.Models;

/// <summary>
/// 5×5 盤面上の 1 つのマス座標（行・列）を表す値型です。
/// 行（Row）と列（Column）はそれぞれ 0〜4 の範囲をとります。
/// </summary>
public readonly record struct Position
{
    /// <summary>盤面サイズ（5×5）の定数です。</summary>
    public const int BoardSize = 5;

    /// <summary>行番号（上から 0〜4）</summary>
    public int Row { get; }

    /// <summary>列番号（左から 0〜4）</summary>
    public int Column { get; }

    /// <summary>
    /// 座標を作成します。盤面外（0〜4以外）が指定された場合は例外を送出します。
    /// 値生成時に範囲チェックを行うことで、不正な座標がゲームロジックに混入するのを防ぎます。
    /// JSON 復元時にもこのコンストラクタが使われるよう <see cref="JsonConstructorAttribute"/> を付与しています。
    /// </summary>
    /// <param name="row">行番号（0〜4）</param>
    /// <param name="column">列番号（0〜4）</param>
    [JsonConstructor]
    public Position(int row, int column)
    {
        if (!IsInBounds(row, column))
        {
            throw new ArgumentOutOfRangeException(
                nameof(row),
                $"座標 ({row}, {column}) は 5×5 盤面の範囲外です。0〜{BoardSize - 1} を指定してください。");
        }

        Row = row;
        Column = column;
    }

    /// <summary>
    /// 指定された行・列が 5×5 盤面の範囲内かどうかを判定します。
    /// </summary>
    /// <param name="row">行番号</param>
    /// <param name="column">列番号</param>
    /// <returns>範囲内であれば true</returns>
    public static bool IsInBounds(int row, int column)
        => row >= 0 && row < BoardSize && column >= 0 && column < BoardSize;

    /// <summary>
    /// 人間が読みやすい 1 始まりの表記（例: "2行目 3列目"）を返します。
    /// </summary>
    public string ToJapaneseLabel() => $"{Row + 1}行目 {Column + 1}列目";
}
