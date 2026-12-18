namespace PoGame.Core.Models;

/// <summary>
/// 1 回の対局全体をまとめたプレイ記録です。
/// ローカルの JSON ファイルへそのまま保存・復元できるシンプルな構造にしています。
/// </summary>
public sealed class GameRecord
{
    /// <summary>対局記録を一意に識別する ID</summary>
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    /// <summary>対局が終了した日時（ローカル時刻）</summary>
    public DateTimeOffset PlayedAt { get; set; } = DateTimeOffset.Now;

    /// <summary>対戦したコンピュータの強さレベル</summary>
    public DifficultyLevel Difficulty { get; set; }

    /// <summary>最終的な勝敗結果</summary>
    public GameResult Result { get; set; }

    /// <summary>終局時の犬（プレイヤー）の駒数</summary>
    public int DogCount { get; set; }

    /// <summary>終局時のネズミ（コンピュータ）の駒数</summary>
    public int MouseCount { get; set; }

    /// <summary>対局開始から終局までの全手順</summary>
    public List<MoveRecord> Moves { get; set; } = new();
}
