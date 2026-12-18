---

description: "Task list for 5x5 一人プレイ用リバーシゲーム (po_game)"
---

# Tasks: 5x5 一人プレイ用リバーシゲーム (po_game)

**Input**: Design documents from `/specs/001-reversi-5x5-game/`

**Prerequisites**: `plan.md`, `spec.md`, `research.md`, `data-model.md`, `contracts/core-api.md`, `quickstart.md`

**Tests**: 憲章 V（ロジックの分離と検証可能性）および `plan.md` に基づき、`PoGame.Core.Tests` による単体テストタスクを含みます。

**Organization**: ユーザーストーリー（US1〜US3）ごとに独立して実装・検証できるよう構成しています。

## Format: `[ID] [P?] [Story] Description`

- **[P]**: 依存関係がなく並列実行可能（別ファイル）
- **[Story]**: 対応するユーザーストーリー（`[US1]`, `[US2]`, `[US3]`）
- 各タスクに対象ファイルパスを明記しています

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: .NET 9 ソリューションと 3 プロジェクト、同梱音声リソース、`.gitignore` の初期構築

- [X] T001 `PoGame.sln`、`src/PoGame.Core/PoGame.Core.csproj`、`src/PoGame.App/PoGame.App.csproj`（WPF `net9.0-windows`）、`tests/PoGame.Core.Tests/PoGame.Core.Tests.csproj`（xUnit）を作成する
- [X] T002 [P] 犬・ネズミの鳴き声ローカル WAV リソースを `src/PoGame.App/Assets/dog.wav` および `src/PoGame.App/Assets/mouse.wav` に配置し、`src/PoGame.App/PoGame.App.csproj` に埋め込み/コンテンツ設定を行う
- [X] T003 [P] .NET 向け `.gitignore`（`bin/`, `obj/`, `*.user`, `*.suo` 等）をリポジトリルート `.gitignore` に作成する

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: すべてのユーザーストーリーが依存するコアモデル・5×5 盤面ロジック・対局進行管理の構築

**⚠️ CRITICAL**: Phase 2 完了後に各ユーザーストーリーの実装へ進みます

- [X] T004 [P] `CellState`（Empty/Dog/Mouse）、`DifficultyLevel`（1〜3）、`GameResult` 列挙型を `src/PoGame.Core/Models/CellState.cs`、`src/PoGame.Core/Models/DifficultyLevel.cs`、`src/PoGame.Core/Models/GameResult.cs` に作成する（`data-model.md` の Enum 定義に準拠）
- [X] T005 [P] `Position`（`data-model.md` の `Position.Row` 0〜4 / `Position.Column` 0〜4 制約検証付き）を `src/PoGame.Core/Models/Position.cs` に作成する
- [X] T006 [P] `MoveRecord`（`data-model.md` の `MoveRecord.TurnNumber` 1始まり, `Player`, `IsPass`, `Row`, `Column`, `FlippedPositions`）と `GameRecord`（`Id`, `PlayedAt`, `Difficulty`, `Result`, `DogCount`, `MouseCount`, `Moves`）を `src/PoGame.Core/Models/MoveRecord.cs` と `src/PoGame.Core/Models/GameRecord.cs` に作成する
- [X] T007 `Board` クラス（`data-model.md` の `Board.Size` = 5、`Board.Cells` 初期4枚配置 `(1,1)=Mouse`, `(1,2)=Dog`, `(2,1)=Dog`, `(2,2)=Mouse`、合法手取得、8方向裏返し処理）を `src/PoGame.Core/Game/Board.cs` に実装する（依存: T004, T005）
- [X] T008 `ReversiGame` クラス（手番管理、自動パス判定、終局判定、駒数カウント、手順履歴蓄積）を `src/PoGame.Core/Game/ReversiGame.cs` に実装する（依存: T006, T007）
- [X] T009 `Board` および `ReversiGame` の単体テスト（初期配置・合法手・裏返し・パス・終局）を `tests/PoGame.Core.Tests/BoardTests.cs` に作成する（依存: T008）

**Checkpoint**: `dotnet test PoGame.sln` でコア盤面ロジックがすべてパスする状態

---

## Phase 3: User Story 1 - 5x5 盤面での一人プレイ対局と動物駒・鳴き声体験 (Priority: P1) 🎯 MVP

**Goal**: 5×5 盤面で犬（表）とネズミ（裏）の駒を置き合い、裏返した側の動物の鳴き声が鳴る一人プレイ対局を最後まで遊べるようにする

**Independent Test**: アプリを起動して対局を開始し、駒の配置・自動裏返し・鳴き声再生・パス判定・最終勝敗表示まで一連の対局を完遂できること

- [X] T010 [P] [US1] 安全な鳴き声再生クラス `AnimalSoundPlayer`（`System.Media.SoundPlayer` 使用、`IsMuted` 切替、音声デバイス不在・ファイル欠損時の例外安全ハンドリング）を `src/PoGame.App/Audio/AnimalSoundPlayer.cs` に実装する
- [X] T011 [P] [US1] 表が犬・裏がネズミの XAML ベクターイラスト駒コントロール `PieceControl` を `src/PoGame.App/Controls/PieceControl.xaml` および `src/PoGame.App/Controls/PieceControl.xaml.cs` に実装する
- [X] T012 [P] [US1] 年配の方にも見やすい大きな文字・高コントラスト・大きなボタン・音声ミュート切替を備えた画面コンテナ `MainWindow` を `src/PoGame.App/MainWindow.xaml` および `src/PoGame.App/MainWindow.xaml.cs` に実装する
- [X] T013 [US1] タイトル・対局開始画面 `TitleView` を `src/PoGame.App/Views/TitleView.xaml` および `src/PoGame.App/Views/TitleView.xaml.cs` に実装する（依存: T012）
- [X] T014 [US1] 5×5 対局画面 `GameView`（5×5 グリッド、合法手ハイライト、不正マスクリック時の日本語案内、手番・駒数表示、裏返し時の `AnimalSoundPlayer` 再生、自動パス案内、終局結果表示）を `src/PoGame.App/Views/GameView.xaml` および `src/PoGame.App/Views/GameView.xaml.cs` に実装する（依存: T008, T010, T011, T013）

**Checkpoint**: MVP（基本対局＋動物イラスト＋鳴き声）が単体で動作・検証可能な状態

---

## Phase 4: User Story 2 - 3段階の強さレベルに応じた対戦 (Priority: P2)

**Goal**: 「1: 始めたて初心者向け」「2: 少し強い」「3: もう誰も勝てない」の 3 段階から選んで対戦できるようにする

**Independent Test**: レベル 1〜3 をそれぞれ選択して対局でき、レベル 3 が 3 秒以内に最善手を応答すること

- [X] T015 [P] [US2] `ComputerPlayer` クラス（レベル1: ランダム、レベル2: 位置重み＋駒数評価、レベル3: Alpha-Beta 枝刈り探索・終盤完全読み切り）を `src/PoGame.Core/AI/ComputerPlayer.cs` に実装する（依存: T007）
- [X] T016 [P] [US2] `ComputerPlayer` の単体テスト（全レベルの合法手返却、レベル 3 の 3 秒以内応答、レベル 1 との強度差）を `tests/PoGame.Core.Tests/ComputerPlayerTests.cs` に作成する（依存: T015）
- [X] T017 [US2] `TitleView` に 3 段階の強さレベル選択 UI を追加し、`GameView` で選択レベルに応じた非同期 AI 思考（UI フリーズ防止）と現在レベル表示を連携する（`src/PoGame.App/Views/TitleView.xaml`, `src/PoGame.App/Views/TitleView.xaml.cs`, `src/PoGame.App/Views/GameView.xaml`, `src/PoGame.App/Views/GameView.xaml.cs`）（依存: T014, T015）

**Checkpoint**: 3 段階の難易度選択と AI 対戦が完全に機能する状態

---

## Phase 5: User Story 3 - プレイ記録の自動保存と再生機能 (Priority: P3)

**Goal**: 対局結果をローカルに自動保存し、過去の対局一覧から選んで 1 手ずつ／自動再生で振り返りできるようにする

**Independent Test**: 1 局終局後に記録一覧へ保存され、再生画面で「次の手」「前の手」「自動再生／一時停止」「最初へ戻る」により盤面が 100% 再現されること

- [X] T018 [P] [US3] `GameRecordStore` クラス（`%LocalAppData%\po_game\records\` への `Save` / `LoadAll` / `Delete`、破損 JSON スキップ）を `src/PoGame.Core/Storage/GameRecordStore.cs` に実装する（依存: T006）
- [X] T019 [P] [US3] `GameRecordStore` の単体テスト（保存・降順読込・破損ファイル耐性・削除）を `tests/PoGame.Core.Tests/GameRecordStoreTests.cs` に作成する（依存: T018）
- [X] T020 [US3] `GameView` の終局時に `GameRecordStore.Save` でプレイ記録を自動保存する処理を追加する（`src/PoGame.App/Views/GameView.xaml.cs`）（依存: T014, T018）
- [X] T021 [US3] プレイ記録一覧・再生画面 `ReplayView`（一覧表示、0件時案内、1手進む・1手戻る・自動再生／一時停止・最初へ戻る、再生時の鳴き声連動、削除機能）を `src/PoGame.App/Views/ReplayView.xaml` および `src/PoGame.App/Views/ReplayView.xaml.cs` に実装する（依存: T010, T011, T018）
- [X] T022 [US3] `TitleView` および `MainWindow` から `ReplayView` への画面遷移を接続する（`src/PoGame.App/Views/TitleView.xaml`, `src/PoGame.App/Views/TitleView.xaml.cs`, `src/PoGame.App/MainWindow.xaml.cs`）（依存: T013, T021）

**Checkpoint**: 対局・AI 3段階・記録保存と再生のすべてのストーリーが動作する状態

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: 憲章準拠の最終確認（日本語コメント・年配者向け UX・完全オフライン・全体ビルド/テスト）

- [X] T023 [P] 全公開クラス・メソッドへの日本語 XML ドキュメントコメント（`/// <summary>`）および初学者向け解説コメントの記載漏れを確認・補完する
- [X] T024 [P] ネットワーク関連コード・外部通信依存が含まれていないこと、および全画面の文字サイズ・コントラスト・日本語表現を確認する
- [X] T025 `dotnet build PoGame.sln` および `dotnet test PoGame.sln` を実行し、`specs/001-reversi-5x5-game/quickstart.md` の手順で動作を最終検証する

---

## Dependencies & Execution Order

### Phase Dependencies

1. **Setup (Phase 1)**: 依存なし — 最初に実行
2. **Foundational (Phase 2)**: Phase 1 完了後に実行 — すべての User Story をブロック
3. **User Story 1 (Phase 3 / P1)**: Phase 2 完了後に開始可能（MVP）
4. **User Story 2 (Phase 4 / P2)**: Phase 2 完了後に `ComputerPlayer`（T015〜T016）を開始でき、UI 統合（T017）は US1 完了後に接続
5. **User Story 3 (Phase 5 / P3)**: Phase 2 完了後に `GameRecordStore`（T018〜T019）を開始でき、UI 統合（T020〜T022）は US1 完了後に接続
6. **Polish (Phase 6)**: Phase 3〜5 完了後に実行

### Parallel Opportunities

* **Phase 2**: `T004`, `T005`, `T006` は別ファイルのため並列作成可能
* **Phase 3 (US1)**: `T010`, `T011`, `T012` は互いに独立しており並列作成可能
* **Phase 4 (US2) & Phase 5 (US3)**: コア層の `T015`（AI）と `T018`（記録ストア）は並列実装可能

---

## Implementation Strategy

### MVP First (User Story 1 まで)
1. Phase 1（Setup）→ Phase 2（Foundational）を完了し、`BoardTests` が通ることを確認する
2. Phase 3（User Story 1）を完了し、5×5 対局・犬ネズミ駒・鳴き声の MVP 動作を確認する
3. Phase 4（User Story 2: 3段階 AI）→ Phase 5（User Story 3: 記録と再生）→ Phase 6（仕上げ・全体テスト）の順で完成させる
