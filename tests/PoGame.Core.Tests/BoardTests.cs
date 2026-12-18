using PoGame.Core.Game;
using PoGame.Core.Models;

namespace PoGame.Core.Tests;

/// <summary>
/// 5×5 盤面（<see cref="Board"/>）と対局進行（<see cref="ReversiGame"/>）の単体テストです。
/// </summary>
public class BoardTests
{
    [Fact]
    public void InitialBoard_HasExpectedFourPieces()
    {
        var board = new Board();

        Assert.Equal(2, board.DogCount);
        Assert.Equal(2, board.MouseCount);
        Assert.Equal(21, board.EmptyCount);
        Assert.Equal(CellState.Mouse, board.GetCell(1, 1));
        Assert.Equal(CellState.Dog, board.GetCell(1, 2));
        Assert.Equal(CellState.Dog, board.GetCell(2, 1));
        Assert.Equal(CellState.Mouse, board.GetCell(2, 2));
    }

    [Fact]
    public void Position_OutOfBounds_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Position(-1, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Position(0, 5));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Position(5, 2));
    }

    [Fact]
    public void InitialBoard_DogHasFourLegalMoves()
    {
        var board = new Board();
        var moves = board.GetLegalMoves(CellState.Dog);

        // (0,1), (1,0), (2,3), (3,2) の 4 箇所に置けるはずです
        Assert.Equal(4, moves.Count);
        Assert.Contains(new Position(0, 1), moves);
        Assert.Contains(new Position(1, 0), moves);
        Assert.Contains(new Position(2, 3), moves);
        Assert.Contains(new Position(3, 2), moves);
    }

    [Fact]
    public void ApplyMove_FlipsOpponentPieceAndUpdatesCounts()
    {
        var board = new Board();
        var flipped = board.ApplyMove(new Position(0, 1), CellState.Dog);

        Assert.Single(flipped);
        Assert.Equal(new Position(1, 1), flipped[0]);
        Assert.Equal(4, board.DogCount);
        Assert.Equal(1, board.MouseCount);
        Assert.Equal(CellState.Dog, board.GetCell(0, 1));
        Assert.Equal(CellState.Dog, board.GetCell(1, 1));
    }

    [Fact]
    public void ApplyMove_InvalidSquare_ReturnsEmptyAndDoesNotModifyBoard()
    {
        var board = new Board();
        var flipped = board.ApplyMove(new Position(0, 0), CellState.Dog);

        Assert.Empty(flipped);
        Assert.Equal(2, board.DogCount);
        Assert.Equal(2, board.MouseCount);
        Assert.Equal(CellState.Empty, board.GetCell(0, 0));
    }

    [Fact]
    public void ReversiGame_CanPlayFullGameToCompletion()
    {
        var game = new ReversiGame(DifficultyLevel.Beginner);
        int safety = 0;

        while (!game.IsGameOver && safety < 50)
        {
            var legal = game.Board.GetLegalMoves(game.CurrentPlayer);
            Assert.NotEmpty(legal);

            var outcome = game.PlayMove(legal[0]);
            Assert.True(outcome.IsSuccess);
            safety++;
        }

        Assert.True(game.IsGameOver);
        Assert.NotEqual(GameResult.InProgress, game.Result);
        Assert.Equal(25, game.Board.DogCount + game.Board.MouseCount + game.Board.EmptyCount);
    }
}
