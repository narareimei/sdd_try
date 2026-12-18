# Core API & UI Contract: PoGame.Core

**Feature**: `001-reversi-5x5-game` | **Date**: 2026-12-18

本プロジェクトはローカルデスクトップアプリであり外部ネットワーク API は持たないため、UI 層（`PoGame.App`）とロジック層（`PoGame.Core`）の境界契約、およびローカル保存ファイルのフォーマット契約を定義する。

---

## 1. ゲーム進行契約 (`ReversiGame` / `Board`)

- **初期盤面生成**: `CreateInitialBoard()` により 5×5 盤面と初期 4 枚をセットアップする。
- **合法手取得**: `GetLegalMoves(CellState player)` により、現在 `player` が着手可能な `Position` の一覧を返す。
- **着手適用**: `ApplyMove(Position pos)` により駒を配置し、裏返された駒の座標リストを含む `MoveRecord` を返す。不正なマスの場合は例外ではなく失敗結果（または事前チェックで無効化）として安全に扱う。
- **パス・終局判定**:
  - 現在手番に合法手がなく相手にある場合は「パス」として記録し、手番を交代する。
  - 双方に合法手がない、または空きマスが 0 の場合は `IsGameOver = true` とし、`DogCount` / `MouseCount` から `GameResult` を確定する。

---

## 2. AI 思考契約 (`ComputerPlayer`)

- **入力**: 現在の `Board`、コンピュータ側の `CellState`、および `DifficultyLevel`（1〜3）。
- **出力**: 選択された合法手 `Position`（合法手が 0 件の場合は `null`）。
- **性能保証**: レベル 1〜3 いずれも、1 手あたりの計算を 3 秒以内（目標 数十ミリ秒以内）で完了し、UI スレッドをフリーズさせないよう非同期（`Task.Run` 等）で呼び出せる純粋な計算メソッドとして提供する。

---

## 3. プレイ記録保存契約 (`GameRecordStore`)

- **保存先**: `%LocalAppData%\po_game\records\{PlayedAt}_{Id}.json`
- **フォーマット**: UTF-8 JSON（`System.Text.Json` 使用）
- **操作**:
  - `Save(GameRecord record)`: 対局結果を JSON ファイルとしてローカル保存する。
  - `LoadAll()`: 保存済み記録を新しい順（`PlayedAt` 降順）に読み込む。壊れた JSON ファイルがあってもアプリ全体を落とさずスキップする。
  - `Delete(string id)`: 任意の記録をローカルから削除する（任意管理用）。

---

## 4. サウンド再生契約 (`AnimalSoundPlayer` in `PoGame.App`)

- **トリガー**: `MoveRecord.FlippedPositions.Count > 0` のとき、`MoveRecord.Player`（＝新しく表示された面の動物）に応じた鳴き声を 1 回再生する。
- **ミュート**: `IsMuted == true` のときは再生をスキップする。
- **安全性**: オーディオデバイス不在・ファイル欠損時も例外を外へ漏らさず、対局進行を妨げない。
