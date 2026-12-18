namespace PoGame.Core.Models;

/// <summary>
/// 対局の勝敗結果を表します。
/// </summary>
public enum GameResult
{
    /// <summary>まだ対局が進行中</summary>
    InProgress = 0,

    /// <summary>犬（プレイヤー）の勝ち</summary>
    DogWin = 1,

    /// <summary>ネズミ（コンピュータ）の勝ち</summary>
    MouseWin = 2,

    /// <summary>引き分け（同数）</summary>
    Draw = 3
}

/// <summary>
/// <see cref="GameResult"/> の日本語表示用補助メソッドを提供します。
/// </summary>
public static class GameResultExtensions
{
    /// <summary>
    /// 年配の方にも一目でわかる日本語の勝敗メッセージを返します。
    /// </summary>
    /// <param name="result">対局結果</param>
    /// <returns>日本語の勝敗テキスト</returns>
    public static string ToDisplayText(this GameResult result) => result switch
    {
        GameResult.DogWin => "あなたの勝ち！（犬の勝利）",
        GameResult.MouseWin => "コンピュータの勝ち（ネズミの勝利）",
        GameResult.Draw => "引き分け",
        _ => "対局中"
    };
}
