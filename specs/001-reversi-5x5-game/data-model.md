# Data Model: 5x5 一人プレイ用リバーシゲーム (po_game)

**Feature**: `001-reversi-5x5-game` | **Date**: 2026-12-18

## 1. 列挙型 (Enums)

### `CellState`（マスの状態）
- `Empty` (0): 空きマス
- `Dog` (1): 犬の駒（表・プレイヤー側の初期デフォルト）
- `Mouse` (2): ネズミの駒（裏・コンピュータ側の初期デフォルト）

### `DifficultyLevel`（強さレベル）
- `Beginner` (1): 1: 始めたて初心者向け
- `Intermediate` (2): 2: 少し強い
- `Unbeatable` (3): 3: もう誰も勝てない

### `GameResult`（対局結果）
- `InProgress`: 対局中
- `DogWin`: 犬（プレイヤー）の勝ち
- `MouseWin`: ネズミ（コンピュータ）の勝ち
- `Draw`: 引き分け

---

## 2. エンティティ / 値オブジェクト

### `Position`（盤面座標）
- `Row` (`int`, 0〜4): 行番号（上から 0〜4）
- `Column` (`int`, 0〜4): 列番号（左から 0〜4）
- **Validation**: `0 <= Row < 5` かつ `0 <= Column < 5`

### `Board`（5×5 盤面）
- `Size` (`const int = 5`): 盤面の辺の長さ
- `Cells` (`CellState[5, 5]`): 各マスの状態
- **Initial State**:
  - `(1, 1) = Mouse`, `(1, 2) = Dog`
  - `(2, 1) = Dog`, `(2, 2) = Mouse`
  - その他はすべて `Empty`
- **State Transitions**:
  - 合法手 `(row, col)` へ `player` の駒を置くと、対象マスが `player` になり、8 方向で挟まれた相手駒すべてが `player` に反転する。

### `MoveRecord`（1 手の記録）
- `TurnNumber` (`int`, 1 始まり): 何手目か
- `Player` (`CellState`): 着手した側（`Dog` または `Mouse`）
- `IsPass` (`bool`): パスだった場合は `true`
- `Row` (`int?`): 着手行（パスの場合は `null`）
- `Column` (`int?`): 着手列（パスの場合は `null`）
- `FlippedPositions` (`List<Position>`): この手で裏返された駒の座標一覧（鳴き声判定・再生アニメーションに使用）

### `GameRecord`（プレイ記録）
- `Id` (`string` / GUID 文字列): 一意の識別子
- `PlayedAt` (`DateTimeOffset`): 対局終了日時（ローカル時刻）
- `Difficulty` (`DifficultyLevel`): 対戦した強さレベル
- `Result` (`GameResult`): 最終結果
- `DogCount` (`int`): 最終的な犬の駒数
- `MouseCount` (`int`): 最終的なネズミの駒数
- `Moves` (`List<MoveRecord>`): 対局開始から終局までの全手順

---

## 3. エンティティ間の関連

```text
GameRecord (1) ──< (0..*) MoveRecord
                          └── (0..*) Position (FlippedPositions)
Board (5x5 Cells) ── updated by ──> MoveRecord
```
