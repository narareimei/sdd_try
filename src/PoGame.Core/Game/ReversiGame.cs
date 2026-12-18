using PoGame.Core.Models;

namespace PoGame.Core.Game;

/// <summary>
/// 1 手を実行したときの結果をまとめた構造体です。
/// UI 側が「駒が置かれたか」「相手がパスしたか」「終局したか」を迷わず判定できるようにします。
/// </summary>
public sealed class MoveOutcome
{
    /// <summary>着手が有効で盤面に適用された場合は true</summary>
    public bool IsSuccess { get; init; }

    /// <summary>適用された着手記録（失敗時は null）</summary>
    public MoveRecord? Move { get; init; }

    /// <summary>この手の直後に相手側が置ける場所がなく自動パスが発生した場合、そのパス記録</summary>
    public MoveRecord? AutoPassMove { get; init; }

    /// <summary>この手によって対局が終了した場合は true</summary>
    public bool IsGameOver { get; init; }
}

/// <summary>
/// リバーシ 1 対局の進行（手番交代・自動パス判定・終局判定・棋譜記録）を管理するクラスです。
/// </summary>
public sealed class ReversiGame
{
    /// <summary>現在の 5×5 盤面</summary>
    public Board Board { get; } = new();

    /// <summary>現在の手番側（初期はプレイヤー＝犬から開始）</summary>
    public CellState CurrentPlayer { get; private set; } = CellState.Dog;

    /// <summary>対戦相手の強さレベル</summary>
    public DifficultyLevel Difficulty { get; }

    /// <summary>対局が終了していれば true</summary>
    public bool IsGameOver { get; private set; }

    /// <summary>現在の勝敗結果</summary>
    public GameResult Result { get; private set; } = GameResult.InProgress;

    /// <summary>これまでに行われた全手順（パスを含む）</summary>
    public List<MoveRecord> Moves { get; } = new();

    /// <summary>
    /// 指定した強さレベルで新しい対局を開始します。
    /// </summary>
    /// <param name="difficulty">コンピュータの強さレベル</param>
    public ReversiGame(DifficultyLevel difficulty = DifficultyLevel.Beginner)
    {
        Difficulty = difficulty;
    }

    /// <summary>
    /// 現在の手番プレイヤーが指定座標へ駒を置くことを試みます。
    /// 相手の合法手がない場合は自動パス処理、双方にない場合は終局処理まで一貫して行います。
    /// </summary>
    public MoveOutcome PlayMove(Position pos)
    {
        if (IsGameOver)
        {
            return new MoveOutcome { IsSuccess = false, IsGameOver = true };
        }

        var flipped = Board.ApplyMove(pos, CurrentPlayer);
        if (flipped.Count == 0)
        {
            return new MoveOutcome { IsSuccess = false, IsGameOver = false };
        }

        var moveRecord = new MoveRecord
        {
            TurnNumber = Moves.Count + 1,
            Player = CurrentPlayer,
            IsPass = false,
            Row = pos.Row,
            Column = pos.Column,
            FlippedPositions = flipped
        };
        Moves.Add(moveRecord);

        // 次の手番（相手側）に合法手があるかを確認します
        CellState nextPlayer = CurrentPlayer.Opponent();
        if (Board.GetLegalMoves(nextPlayer).Count > 0)
        {
            CurrentPlayer = nextPlayer;
            return new MoveOutcome
            {
                IsSuccess = true,
                Move = moveRecord,
                IsGameOver = false
            };
        }

        // 相手に合法手がない場合：自分側に合法手が残っていれば相手をパスさせます
        if (Board.GetLegalMoves(CurrentPlayer).Count > 0)
        {
            var passRecord = new MoveRecord
            {
                TurnNumber = Moves.Count + 1,
                Player = nextPlayer,
                IsPass = true
            };
            Moves.Add(passRecord);

            // CurrentPlayer はそのまま続行
            return new MoveOutcome
            {
                IsSuccess = true,
                Move = moveRecord,
                AutoPassMove = passRecord,
                IsGameOver = false
            };
        }

        // 双方ともに合法手がない（または全マス埋まった）ため終局とします
        IsGameOver = true;
        Result = EvaluateResult(Board);

        return new MoveOutcome
        {
            IsSuccess = true,
            Move = moveRecord,
            IsGameOver = true
        };
    }

    /// <summary>
    /// 現在の盤面の駒数から勝敗結果を判定します。
    /// </summary>
    public static GameResult EvaluateResult(Board board)
    {
        int dog = board.DogCount;
        int mouse = board.MouseCount;

        if (dog > mouse) return GameResult.DogWin;
        if (mouse > dog) return GameResult.MouseWin;
        return GameResult.Draw;
    }

    /// <summary>
    /// 現在の対局結果を保存用の <see cref="GameRecord"/> オブジェクトに変換します。
    /// </summary>
    public GameRecord ToGameRecord()
    {
        return new GameRecord
        {
            PlayedAt = DateTimeOffset.Now,
            Difficulty = Difficulty,
            Result = IsGameOver ? Result : GameResult.InProgress,
            DogCount = Board.DogCount,
            MouseCount = Board.MouseCount,
            Moves = Moves.Select(m => new MoveRecord
            {
                TurnNumber = m.TurnNumber,
                Player = m.Player,
                IsPass = m.IsPass,
                Row = m.Row,
                Column = m.Column,
                FlippedPositions = new List<Position>(m.FlippedPositions)
            }).ToList()
        };
    }
}
