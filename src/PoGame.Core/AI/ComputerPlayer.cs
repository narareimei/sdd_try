using PoGame.Core.Game;
using PoGame.Core.Models;

namespace PoGame.Core.AI;

/// <summary>
/// コンピュータ側の思考（次の一手の選択）を担当するクラスです。
/// 強さレベル 1〜3 に応じて異なるアルゴリズムで手を選びます。
/// </summary>
public sealed class ComputerPlayer
{
    private readonly Random _random = new();

    /// <summary>
    /// 5×5 盤面における各マスの位置評価テーブルです。
    /// 角（4隅）は一度取ると絶対に裏返されないため最も高い価値を持ちます。
    /// </summary>
    private static readonly int[,] PositionWeights =
    {
        {  30, -10,   8, -10,  30 },
        { -10, -15,  -2, -15, -10 },
        {   8,  -2,   4,  -2,   8 },
        { -10, -15,  -2, -15, -10 },
        {  30, -10,   8, -10,  30 }
    };

    /// <summary>
    /// 現在の盤面と強さレベルに基づき、コンピュータの次の一手を決定します。
    /// 合法手が 1 つもない場合は null を返します。
    /// </summary>
    public Position? ChooseMove(Board board, CellState aiPlayer, DifficultyLevel difficulty)
    {
        var legalMoves = board.GetLegalMoves(aiPlayer);
        if (legalMoves.Count == 0)
        {
            return null;
        }

        return difficulty switch
        {
            DifficultyLevel.Beginner => ChooseRandomMove(legalMoves),
            DifficultyLevel.Intermediate => ChooseGreedyMove(board, aiPlayer, legalMoves),
            DifficultyLevel.Unbeatable => ChooseBestMoveAlphaBeta(board, aiPlayer, legalMoves),
            _ => ChooseRandomMove(legalMoves)
        };
    }

    /// <summary>
    /// レベル 1（始めたて初心者向け）: 合法手の中からランダムに 1 手を選びます。
    /// </summary>
    private Position ChooseRandomMove(List<Position> legalMoves)
        => legalMoves[_random.Next(legalMoves.Count)];

    /// <summary>
    /// レベル 2（少し強い）: 1 手打った直後の盤面を評価し、最も評価点が高い手を選びます。
    /// </summary>
    private static Position ChooseGreedyMove(Board board, CellState aiPlayer, List<Position> legalMoves)
    {
        Position bestMove = legalMoves[0];
        int bestScore = int.MinValue;

        foreach (var move in legalMoves)
        {
            var nextBoard = board.Clone();
            nextBoard.ApplyMove(move, aiPlayer);

            int score = EvaluateHeuristic(nextBoard, aiPlayer);
            if (score > bestScore)
            {
                bestScore = score;
                bestMove = move;
            }
        }

        return bestMove;
    }

    /// <summary>
    /// レベル 3（もう誰も勝てない）: Alpha-Beta 枝刈りを用いた先読み探索で最善手を選びます。
    /// 5×5 盤面は最大 21 手しか残らないため、中盤以降は終局まで完全読み切りを行います。
    /// </summary>
    private static Position ChooseBestMoveAlphaBeta(Board board, CellState aiPlayer, List<Position> legalMoves)
    {
        int emptyCount = board.EmptyCount;
        // 序盤でも深さ 10 手先まで読み、残り 14 マス以下では終局まで完全探索します
        int maxDepth = emptyCount <= 14 ? emptyCount + 2 : 10;

        var orderedMoves = OrderMoves(legalMoves);
        Position bestMove = orderedMoves[0];
        int bestScore = int.MinValue;
        int alpha = int.MinValue + 1;
        int beta = int.MaxValue;

        foreach (var move in orderedMoves)
        {
            var nextBoard = board.Clone();
            nextBoard.ApplyMove(move, aiPlayer);

            int score = -NegaMax(nextBoard, aiPlayer.Opponent(), maxDepth - 1, -beta, -alpha, false);
            if (score > bestScore)
            {
                bestScore = score;
                bestMove = move;
            }

            if (score > alpha)
            {
                alpha = score;
            }
        }

        return bestMove;
    }

    /// <summary>
    /// NegaMax 法（Alpha-Beta 枝刈り付き）による再帰探索です。
    /// 常に「現在の手番側から見た有利さ」を正の値として返します。
    /// </summary>
    private static int NegaMax(Board board, CellState currentPlayer, int depth, int alpha, int beta, bool previousPassed)
    {
        var legalMoves = board.GetLegalMoves(currentPlayer);

        // 合法手がない場合：相手も連続パスなら終局、そうでなければパスして相手番へ
        if (legalMoves.Count == 0)
        {
            if (previousPassed || board.EmptyCount == 0)
            {
                return EvaluateTerminal(board, currentPlayer);
            }

            return -NegaMax(board, currentPlayer.Opponent(), depth, -beta, -alpha, true);
        }

        if (depth <= 0)
        {
            return EvaluateHeuristic(board, currentPlayer);
        }

        int best = int.MinValue;
        foreach (var move in OrderMoves(legalMoves))
        {
            var nextBoard = board.Clone();
            nextBoard.ApplyMove(move, currentPlayer);

            int score = -NegaMax(nextBoard, currentPlayer.Opponent(), depth - 1, -beta, -alpha, false);
            if (score > best)
            {
                best = score;
            }

            if (best > alpha)
            {
                alpha = best;
            }

            if (alpha >= beta)
            {
                // Beta カット：これ以上探索しても相手がこの手を選ばないため枝刈りします
                break;
            }
        }

        return best;
    }

    /// <summary>
    /// 探索効率を高めるため、角や評価の高いマスを先に調べるように並べ替えます。
    /// </summary>
    private static List<Position> OrderMoves(List<Position> moves)
        => moves.OrderByDescending(m => PositionWeights[m.Row, m.Column]).ToList();

    /// <summary>
    /// 終局時の厳密な評価値（勝ちを大きく優遇し、さらに駒数差を加味）を返します。
    /// </summary>
    private static int EvaluateTerminal(Board board, CellState perspective)
    {
        int myCount = board.CountPieces(perspective);
        int oppCount = board.CountPieces(perspective.Opponent());
        int diff = myCount - oppCount;

        if (diff > 0) return 10000 + diff;
        if (diff < 0) return -10000 + diff;
        return 0;
    }

    /// <summary>
    /// 途中局面の評価値（位置の重み＋置ける手数の差＋駒数差）を計算します。
    /// </summary>
    private static int EvaluateHeuristic(Board board, CellState perspective)
    {
        CellState opponent = perspective.Opponent();
        int positionalScore = 0;

        for (int r = 0; r < Board.Size; r++)
        {
            for (int c = 0; c < Board.Size; c++)
            {
                CellState cell = board.GetCell(r, c);
                if (cell == perspective)
                {
                    positionalScore += PositionWeights[r, c];
                }
                else if (cell == opponent)
                {
                    positionalScore -= PositionWeights[r, c];
                }
            }
        }

        int mobilityDiff = board.GetLegalMoves(perspective).Count - board.GetLegalMoves(opponent).Count;
        int pieceDiff = board.CountPieces(perspective) - board.CountPieces(opponent);

        return positionalScore + (mobilityDiff * 4) + pieceDiff;
    }
}
