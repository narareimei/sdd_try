using PoGame.Core.Models;
using PoGame.Core.Storage;

namespace PoGame.Core.Tests;

/// <summary>
/// プレイ記録ストア（<see cref="GameRecordStore"/>）の保存・読込・削除の単体テストです。
/// </summary>
public class GameRecordStoreTests : IDisposable
{
    private readonly string _tempDir;

    public GameRecordStoreTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "po_game_test_" + Guid.NewGuid().ToString("N"));
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }
    }

    [Fact]
    public void SaveAndLoadAll_PreservesMovesAndOrdersNewestFirst()
    {
        var store = new GameRecordStore(_tempDir);

        var older = new GameRecord
        {
            Id = "older1",
            PlayedAt = DateTimeOffset.Now.AddMinutes(-10),
            Difficulty = DifficultyLevel.Beginner,
            Result = GameResult.DogWin,
            DogCount = 15,
            MouseCount = 10
        };

        var newer = new GameRecord
        {
            Id = "newer2",
            PlayedAt = DateTimeOffset.Now,
            Difficulty = DifficultyLevel.Unbeatable,
            Result = GameResult.MouseWin,
            DogCount = 8,
            MouseCount = 17,
            Moves =
            {
                new MoveRecord
                {
                    TurnNumber = 1,
                    Player = CellState.Dog,
                    Row = 0,
                    Column = 1,
                    FlippedPositions = { new Position(1, 1) }
                }
            }
        };

        store.Save(older);
        store.Save(newer);

        var loaded = store.LoadAll();
        Assert.Equal(2, loaded.Count);
        Assert.Equal("newer2", loaded[0].Id);
        Assert.Equal("older1", loaded[1].Id);
        Assert.Single(loaded[0].Moves);
        Assert.Equal(new Position(1, 1), loaded[0].Moves[0].FlippedPositions[0]);
    }

    [Fact]
    public void LoadAll_SkipsCorruptedJsonFiles()
    {
        var store = new GameRecordStore(_tempDir);
        Directory.CreateDirectory(_tempDir);
        File.WriteAllText(Path.Combine(_tempDir, "broken.json"), "{ invalid json !!!");

        var valid = new GameRecord { Id = "valid1", Difficulty = DifficultyLevel.Intermediate };
        store.Save(valid);

        var loaded = store.LoadAll();
        Assert.Single(loaded);
        Assert.Equal("valid1", loaded[0].Id);
    }

    [Fact]
    public void Delete_RemovesTargetRecord()
    {
        var store = new GameRecordStore(_tempDir);
        var record = new GameRecord { Id = "del1", Difficulty = DifficultyLevel.Beginner };
        store.Save(record);

        Assert.True(store.Delete("del1"));
        Assert.Empty(store.LoadAll());
    }
}
