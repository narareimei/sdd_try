using PoGame.Core.Models;

namespace PoGame.Core.Game;

/// <summary>
/// 5×5 のリバーシ盤面と、合法手判定・駒の裏返しルールを担当するクラスです。
/// UI に依存しない純粋なロジックとして実装しているため、単体テストや AI 探索でもそのまま利用できます。
/// </summary>
public sealed class Board
{
    /// <summary>盤面の一辺のマス数（5×5）</summary>
    public const int Size = Position.BoardSize;

    /// <summary>
    /// 8方向（上、下、左、右、斜め4方向）の行・列の移動量です。
    /// ループで全方向を統一的にチェックするために配列で定義しています。
    /// </summary>
    private static readonly (int dRow, int dCol)[] Directions =
    {
        (-1, -1), (-1, 0), (-1, 1),
        ( 0, -1),          ( 0, 1),
        ( 1, -1), ( 1, 0), ( 1, 1)
    };

    private readonly CellState[,] _cells;

    /// <summary>
    /// 初期配置の 5×5 盤面を生成します。
    /// </summary>
    public Board()
    {
        _cells = new CellState[Size, Size];
        ResetToInitial();
    }

    /// <summary>
    /// 複製用の内部コンストラクタです。AI が先読みで盤面をコピーするときに使います。
    /// </summary>
    private Board(CellState[,] sourceCells)
    {
        _cells = (CellState[,])sourceCells.Clone();
    }

    /// <summary>
    /// 盤面を初期状態（中央付近の 4 マスに犬 2 枚・ネズミ 2 枚）に戻します。
    /// </summary>
    public void ResetToInitial()
    {
        Array.Clear(_cells, 0, _cells.Length);

        // 5×5 盤面（0〜4）の中央付近 4 マスに交互に配置します
        _cells[1, 1] = CellState.Mouse;
        _cells[1, 2] = CellState.Dog;
        _cells[2, 1] = CellState.Dog;
        _cells[2, 2] = CellState.Mouse;
    }

    /// <summary>
    /// 現在の盤面の独立したコピーを作成します。
    /// </summary>
    public Board Clone() => new(_cells);

    /// <summary>
    /// 指定座標のマスの状態を取得します。
    /// </summary>
    public CellState GetCell(int row, int column)
    {
        if (!Position.IsInBounds(row, column))
        {
            throw new ArgumentOutOfRangeException(nameof(row), $"座標 ({row}, {column}) は盤面外です。");
        }

        return _cells[row, column];
    }

    /// <summary>
    /// 指定座標のマスの状態を取得します。
    /// </summary>
    public CellState GetCell(Position pos) => _cells[pos.Row, pos.Column];

    /// <summary>
    /// 盤面上の「犬」の駒数を数えます。
    /// </summary>
    public int DogCount => CountPieces(CellState.Dog);

    /// <summary>
    /// 盤面上の「ネズミ」の駒数を数えます。
    /// </summary>
    public int MouseCount => CountPieces(CellState.Mouse);

    /// <summary>
    /// 盤面上の空きマス数を数えます。
    /// </summary>
    public int EmptyCount => CountPieces(CellState.Empty);

    /// <summary>
    /// 指定した状態のマスがいくつあるかを数えます。
    /// </summary>
    public int CountPieces(CellState target)
    {
        int count = 0;
        for (int r = 0; r < Size; r++)
        {
            for (int c = 0; c < Size; c++)
            {
                if (_cells[r, c] == target)
                {
                    count++;
                }
            }
        }

        return count;
    }

    /// <summary>
    /// 指定した位置に <paramref name="player"/> が駒を置いた場合、裏返せる相手駒の座標一覧を返します。
    /// 1 枚も裏返せない場合（または既に駒がある場合）は空のリストを返します。
    /// </summary>
    public List<Position> GetFlippablePositions(Position pos, CellState player)
    {
        var result = new List<Position>();

        // 既に駒が置かれているマスには置けません
        if (_cells[pos.Row, pos.Column] != CellState.Empty || player == CellState.Empty)
        {
            return result;
        }

        CellState opponent = player.Opponent();

        // 8方向を順番に調べ、相手の駒を自分の駒で挟めるか確認します
        foreach (var (dRow, dCol) in Directions)
        {
            var candidates = new List<Position>();
            int r = pos.Row + dRow;
            int c = pos.Column + dCol;

            // 相手の駒が連続している間は候補に追加し続けます
            while (Position.IsInBounds(r, c) && _cells[r, c] == opponent)
            {
                candidates.Add(new Position(r, c));
                r += dRow;
                c += dCol;
            }

            // 相手駒の先に自分の駒があれば、挟んだことになるので確定します
            if (candidates.Count > 0 && Position.IsInBounds(r, c) && _cells[r, c] == player)
            {
                result.AddRange(candidates);
            }
        }

        return result;
    }

    /// <summary>
    /// 指定した位置が <paramref name="player"/> にとって合法手（置けるマス）かを判定します。
    /// </summary>
    public bool IsLegalMove(Position pos, CellState player)
        => GetFlippablePositions(pos, player).Count > 0;

    /// <summary>
    /// 現在 <paramref name="player"/> が置けるすべての合法手マスを返します。
    /// </summary>
    public List<Position> GetLegalMoves(CellState player)
    {
        var moves = new List<Position>();
        for (int r = 0; r < Size; r++)
        {
            for (int c = 0; c < Size; c++)
            {
                var pos = new Position(r, c);
                if (IsLegalMove(pos, player))
                {
                    moves.Add(pos);
                }
            }
        }

        return moves;
    }

    /// <summary>
    /// 指定した位置に <paramref name="player"/> の駒を置き、挟んだ相手の駒を裏返します。
    /// 不正な手の場合は盤面を変更せず空リストを返します。
    /// </summary>
    /// <returns>裏返された駒の座標リスト（置けなかった場合は空リスト）</returns>
    public List<Position> ApplyMove(Position pos, CellState player)
    {
        var flipped = GetFlippablePositions(pos, player);
        if (flipped.Count == 0)
        {
            return flipped;
        }

        _cells[pos.Row, pos.Column] = player;
        foreach (var f in flipped)
        {
            _cells[f.Row, f.Column] = player;
        }

        return flipped;
    }
}
