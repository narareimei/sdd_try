# Implementation Plan: 5x5 一人プレイ用リバーシゲーム (po_game)

**Branch**: `001-reversi-5x5-game` | **Date**: 2026-12-18 | **Spec**: [spec.md](./spec.md)

**Note**: This template is filled in by the `/speckit-plan` command; its definition describes the execution workflow.

## Summary

Windows 11 向けの完全オフライン .NET 9 (C# / WPF) デスクトップアプリケーションとして、5×5 盤面の一人プレイ用リバーシゲーム `po_game` を構築する。表が犬・裏がネズミのイラスト駒（XAML ベクター描画）、裏返し時の動物鳴き声再生（同梱 WAV + `System.Media.SoundPlayer`）、3 段階の強さレベル（ランダム／1手先評価／Alpha-Beta 探索）、およびプレイ記録のローカル JSON 保存・再生機能を提供する。学習者向けのわかりやすい日本語コメントと年配の方にも見やすい大きな UI を最優先とする。

## Technical Context

**Language/Version**: C# / .NET 9.0 (`net9.0-windows` / `net9.0`)

**Primary Dependencies**: .NET 標準ライブラリのみ（WPF, `System.Text.Json`, `System.Media.SoundPlayer`）。アプリ本体への外部 NuGet パッケージ追加なし（テストプロジェクトのみ標準の `xunit` を使用）。

**Storage**: ローカル JSON ファイル（`%LocalAppData%\po_game\records\` 配下に 1 対局 1 ファイルで保存）

**Testing**: xUnit (`PoGame.Core.Tests`) によるルール・AI・記録保存の単体テスト + `quickstart.md` に基づく WPF アプリの手動検証

**Target Platform**: Windows 11 デスクトップ

**Project Type**: desktop-app（`PoGame.Core` ライブラリ + `PoGame.App` WPF アプリ + `PoGame.Core.Tests` テスト）

**Performance Goals**: コンピュータ AI（レベル 3 含む）の 1 手あたり思考時間は 3 秒以内（目標 数百ミリ秒以内）、鳴き声再生の応答は 0.5 秒以内

**Constraints**: 完全オフライン動作（ネットワーク通信 0 回）、外部アセットダウンロードなし、年配の方にも見やすい大きな文字・高コントラスト UI、初学者が読んで学べる日本語コメント必須

**Scale/Scope**: 5×5（25マス）リバーシ、画面構成は「タイトル／レベル選択」「対局画面」「プレイ記録一覧・再生画面」の 3 画面中心

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- **I. Simplicity First (NON-NEGOTIABLE)**: **PASS** — 外部 MVVM フレームワーク・DI コンテナ・DB を使わず、純粋な C# ロジックと素直な WPF コードビハインドで構成。
- **II. Learning-Friendly Japanese Comments**: **PASS** — すべての公開クラス・メソッド・重要ロジックに日本語 XML ドキュメントコメントと意図を説明するコメントを記述する方針を設計に組み込み済み。
- **III. Senior-Friendly UX & Accessibility**: **PASS** — 大きなフォント・高コントラスト・大きなボタン・平易な日本語ラベル・合法手ハイライトを UI 設計の必須要件として定義済み。
- **IV. Strict Offline Operation**: **PASS** — ネットワーク API 参照なし。イラスト（XAML ベクター）および音声（同梱 WAV リソース）はすべてアプリ内に同梱。
- **V. Verifiable & Maintainable Structure**: **PASS** — ゲームロジックを `PoGame.Core` に分離して単体テスト可能にし、`dotnet build` / `dotnet test` / `dotnet run` でそのまま動作する構成。

*(Post-Design Re-check)*: Phase 1 設計（`data-model.md`, `contracts/core-api.md`, `quickstart.md`）完了後も、すべての憲章項目に違反・例外なし。

## Project Structure

### Documentation (this feature)

```text
specs/001-reversi-5x5-game/
├── plan.md              # This file (/speckit-plan command output)
├── research.md          # Phase 0 output (/speckit-plan command)
├── data-model.md        # Phase 1 output (/speckit-plan command)
├── quickstart.md        # Phase 1 output (/speckit-plan command)
├── contracts/           # Phase 1 output (/speckit-plan command)
│   └── core-api.md
└── tasks.md             # Phase 2 output (/speckit-tasks command - NOT created by /speckit-plan)
```

### Source Code (repository root)

```text
PoGame.sln
src/
├── PoGame.Core/                  # 純粋な C# ゲームロジック・AI・記録保存
│   ├── Models/
│   │   ├── CellState.cs          # マスの状態（Empty / Dog / Mouse）
│   │   ├── DifficultyLevel.cs    # 強さレベル（1〜3）
│   │   ├── GameResult.cs         # 勝敗結果
│   │   ├── Position.cs           # 5x5 座標
│   │   ├── MoveRecord.cs         # 1手の記録（座標・パス・裏返し位置）
│   │   └── GameRecord.cs         # 1対局のプレイ記録
│   ├── Game/
│   │   ├── Board.cs              # 5x5 盤面・合法手・裏返しロジック
│   │   └── ReversiGame.cs        # 対局進行（手番・パス・終局管理）
│   ├── AI/
│   │   └── ComputerPlayer.cs     # レベル 1〜3 の思考ルーチン
│   └── Storage/
│       └── GameRecordStore.cs    # ローカル JSON 保存・読込・削除
└── PoGame.App/                   # WPF デスクトップアプリケーション
    ├── App.xaml / App.xaml.cs
    ├── MainWindow.xaml / .cs     # 画面遷移コンテナ・共通ヘッダー・ミュート切替
    ├── Views/
    │   ├── TitleView.xaml / .cs  # タイトル・強さレベル選択画面
    │   ├── GameView.xaml / .cs   # 5x5 対局画面（駒表示・手番・結果表示）
    │   └── ReplayView.xaml / .cs # プレイ記録一覧＆再生画面
    ├── Controls/
    │   └── PieceControl.xaml / .cs # 犬（表）・ネズミ（裏）のベクター駒コントロール
    ├── Audio/
    │   └── AnimalSoundPlayer.cs  # 同梱 WAV の安全再生・ミュート制御
    └── Assets/
        ├── dog.wav               # 犬の鳴き声（ローカル同梱 WAV）
        └── mouse.wav             # ネズミの鳴き声（ローカル同梱 WAV）

tests/
└── PoGame.Core.Tests/            # xUnit 単体テスト
    ├── BoardTests.cs             # 初期配置・合法手・裏返し・終局テスト
    ├── ComputerPlayerTests.cs    # レベル 1〜3 の動作確認テスト
    └── GameRecordStoreTests.cs   # JSON 保存・読込テスト
```

**Structure Decision**: ロジックと UI を明確に分離しつつ過剰な抽象化を避けるため、`.NET 9` の 3 プロジェクト構成（`PoGame.Core`, `PoGame.App`, `PoGame.Core.Tests`）を採用する。

## Complexity Tracking

憲章への違反はないため該当なし。
