namespace PoGame.Core.Models;

/// <summary>
/// コンピュータ対戦相手の強さレベル（3段階）を表します。
/// </summary>
public enum DifficultyLevel
{
    /// <summary>レベル1: 始めたて初心者向け（ランダムに手を選びます）</summary>
    Beginner = 1,

    /// <summary>レベル2: 少し強い（1手先の盤面を評価して手を選びます）</summary>
    Intermediate = 2,

    /// <summary>レベル3: もう誰も勝てない（先読み探索で最善手を選びます）</summary>
    Unbeatable = 3
}

/// <summary>
/// <see cref="DifficultyLevel"/> の表示用補助メソッドを提供します。
/// </summary>
public static class DifficultyLevelExtensions
{
    /// <summary>
    /// UI 表示用のわかりやすい日本語ラベルを返します。
    /// </summary>
    /// <param name="level">強さレベル</param>
    /// <returns>日本語のレベル表記</returns>
    public static string ToDisplayText(this DifficultyLevel level) => level switch
    {
        DifficultyLevel.Beginner => "レベル1：始めたて初心者向け",
        DifficultyLevel.Intermediate => "レベル2：少し強い",
        DifficultyLevel.Unbeatable => "レベル3：もう誰も勝てない",
        _ => "不明"
    };
}
