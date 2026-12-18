using System.Diagnostics;
using PoGame.Core.AI;
using PoGame.Core.Game;
using PoGame.Core.Models;

namespace PoGame.Core.Tests;

/// <summary>
/// コンピュータ AI（<see cref="ComputerPlayer"/>）のレベル別動作と応答速度の単体テストです。
/// </summary>
public class ComputerPlayerTests
{
    [Theory]
    [InlineData(DifficultyLevel.Beginner)]
    [InlineData(DifficultyLevel.Intermediate)]
    [InlineData(DifficultyLevel.Unbeatable)]
    public void ChooseMove_ReturnsValidLegalMove(DifficultyLevel level)
    {
        var board = new Board();
        board.ApplyMove(new Position(0, 1), CellState.Dog);

        var ai = new ComputerPlayer();
        var sw = Stopwatch.StartNew();
        Position? chosen = ai.ChooseMove(board, CellState.Mouse, level);
        sw.Stop();

        Assert.NotNull(chosen);
        Assert.True(board.IsLegalMove(chosen.Value, CellState.Mouse));
        // 成功基準 SC-004: 1 手あたりの思考待ち時間は 3 秒以内
        Assert.True(sw.Elapsed < TimeSpan.FromSeconds(3), $"レベル {level} の思考時間が長すぎます: {sw.Elapsed}");
    }

    [Fact]
    public void UnbeatableLevel_OutperformsBeginnerInSimulatedMatches()
    {
        var ai = new ComputerPlayer();
        int unbeatableWins = 0;

        // 先手(Unbeatable) vs 後手(Beginner) で複数局対戦させ、圧倒的に勝てることを確認します
        for (int match = 0; match < 5; match++)
        {
            var game = new ReversiGame(DifficultyLevel.Unbeatable);
            while (!game.IsGameOver)
            {
                var level = game.CurrentPlayer == CellState.Dog
                    ? DifficultyLevel.Unbeatable
                    : DifficultyLevel.Beginner;

                Position? move = ai.ChooseMove(game.Board, game.CurrentPlayer, level);
                Assert.NotNull(move);
                game.PlayMove(move.Value);
            }

            if (game.Result == GameResult.DogWin)
            {
                unbeatableWins++;
            }
        }

        Assert.True(unbeatableWins >= 4, $"Unbeatable が期待通り勝てていません: {unbeatableWins}/5 勝");
    }
}
