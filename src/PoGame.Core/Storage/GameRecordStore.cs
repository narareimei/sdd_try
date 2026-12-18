using System.Text.Json;
using PoGame.Core.Models;

namespace PoGame.Core.Storage;

/// <summary>
/// 対局のプレイ記録（<see cref="GameRecord"/>）をローカルの JSON ファイルとして保存・読み込みするクラスです。
/// ネットワークや外部データベースを使わず、完全オフラインで完結します。
/// </summary>
public sealed class GameRecordStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _directoryPath;

    /// <summary>
    /// 記録ストアを初期化します。保存先を省略した場合は標準のローカルアプリデータフォルダを使用します。
    /// テスト時に一時フォルダを指定できるよう、コンストラクタでパスを切り替えられる設計にしています。
    /// </summary>
    /// <param name="directoryPath">保存先フォルダパス（省略時は %LocalAppData%\po_game\records）</param>
    public GameRecordStore(string? directoryPath = null)
    {
        _directoryPath = string.IsNullOrWhiteSpace(directoryPath)
            ? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "po_game",
                "records")
            : directoryPath;
    }

    /// <summary>
    /// プレイ記録を 1 つの JSON ファイルとしてローカル保存します。
    /// </summary>
    public void Save(GameRecord record)
    {
        Directory.CreateDirectory(_directoryPath);

        string fileName = $"{record.PlayedAt:yyyyMMdd_HHmmss}_{record.Id}.json";
        string filePath = Path.Combine(_directoryPath, fileName);

        string json = JsonSerializer.Serialize(record, JsonOptions);
        File.WriteAllText(filePath, json);
    }

    /// <summary>
    /// 保存されているすべてのプレイ記録を新しい順（日時の降順）で読み込みます。
    /// 破損した JSON ファイルが含まれていても、そのファイルだけスキップしてアプリを止めません。
    /// </summary>
    public List<GameRecord> LoadAll()
    {
        var records = new List<GameRecord>();
        if (!Directory.Exists(_directoryPath))
        {
            return records;
        }

        foreach (string filePath in Directory.EnumerateFiles(_directoryPath, "*.json"))
        {
            try
            {
                string json = File.ReadAllText(filePath);
                var record = JsonSerializer.Deserialize<GameRecord>(json, JsonOptions);
                if (record is not null)
                {
                    records.Add(record);
                }
            }
            catch
            {
                // 読み込めないファイルがあっても他の記録表示を妨げないためスキップします
            }
        }

        return records.OrderByDescending(r => r.PlayedAt).ToList();
    }

    /// <summary>
    /// 指定された ID のプレイ記録ファイルを削除します。
    /// </summary>
    public bool Delete(string id)
    {
        if (!Directory.Exists(_directoryPath))
        {
            return false;
        }

        foreach (string filePath in Directory.EnumerateFiles(_directoryPath, $"*_{id}.json"))
        {
            File.Delete(filePath);
            return true;
        }

        return false;
    }
}
