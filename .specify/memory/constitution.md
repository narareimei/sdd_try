<!--
Sync Impact Report
- Version change: initial template -> 1.0.0 (Initial ratification for po_game)
- Modified principles:
  - [PRINCIPLE_1_NAME] -> I. Simplicity First (NON-NEGOTIABLE)
  - [PRINCIPLE_2_NAME] -> II. Learning-Friendly Japanese Comments
  - [PRINCIPLE_3_NAME] -> III. Senior-Friendly UX & Accessibility
  - [PRINCIPLE_4_NAME] -> IV. Strict Offline Operation
  - [PRINCIPLE_5_NAME] -> V. Verifiable & Maintainable Structure
- Added sections:
  - Technology Stack & Environment Constraints (from [SECTION_2_NAME])
  - Development Workflow & Quality Gates (from [SECTION_3_NAME])
- Removed sections: None
- Follow-up TODOs: None
-->
# po_game Constitution

## Core Principles

### I. Simplicity First (NON-NEGOTIABLE)

すべての設計と実装において、シンプルであることを最優先とする（MUST）。過度な抽象化、不要なデザインパターン、過剰な外部ライブラリの導入は避け、標準的な .NET / C# の機能で素直に書ける構造を選択する（MUST）。1つのクラスやメソッドの責務を小さく保ち、初学者がコード全体を見通せる構成を維持する（SHOULD）。

### II. Learning-Friendly Japanese Comments

本プロジェクトのソースコードは利用者が読んで学習する教材でもあるため、すべての公開クラス・メソッド・重要な処理にはわかりやすい日本語のコメントおよび XML ドキュメントコメント（`/// <summary>`）を記述する（MUST）。処理の「何をしているか」だけでなく、「なぜこの書き方をするのか」という意図やポイントを初学者にも伝わる平易な日本語で説明する（SHOULD）。

### III. Senior-Friendly UX & Accessibility

年配の方でも迷わず見やすく操作できる画面設計を必須とする（MUST）。十分な文字サイズ、背景との高いコントラスト比、余白のあるレイアウトを採用し、押しやすい大きめのボタンを配置する（MUST）。専門用語や英語表記を避け、直感的でわかりやすい日本語のラベルと案内メッセージを提供する（MUST）。

### IV. Strict Offline Operation

アプリケーションは完全にオフラインで動作し、いかなるネットワークアクセス（HTTP 通信、外部 API 呼び出し、テレメトリ送信、オンラインアップデート確認など）も行わない（MUST）。ゲームデータや設定の保存が必要な場合も、ローカル環境内で完結させる（MUST）。

### V. Verifiable & Maintainable Structure

シンプルな設計を保ちつつ、主要なゲームロジックは UI から分離して単体テストまたは容易な手動検証が可能な構造とする（SHOULD）。ビルド手順や起動方法は複雑な事前設定を必要とせず、Windows 11 上の標準的な .NET 環境でそのままビルド・実行できる状態を保つ（MUST）。

## Technology Stack & Environment Constraints

- **対象 OS**: Windows 11
- **プラットフォーム / 言語**: .NET デスクトップアプリケーション（C#）
- **UI フレームワーク**: 標準的な .NET デスクトップ UI（WPF または WinForms など、学習しやすくシンプルに保てるもの）を仕様・設計フェーズで明確に選定する
- **ネットワーク要件**: 外部通信・インターネット接続を一切使用しない完全ローカル実行

## Development Workflow & Quality Gates

すべての機能設計（`/speckit-plan`）および実装（`/speckit-implement`）は、以下の観点で自己レビューおよび確認を行う（MUST）：

1. **シンプルさ**: 同じ目的を達成するもっと単純な書き方がないか確認したか。
2. **日本語コメント**: 学習者が読んで理解できる日本語コメント・XML ドキュメントが付与されているか。
3. **見やすさ・使いやすさ**: 文字サイズ、配色コントラスト、ボタンの大きさ、日本語表現が年配の方にも配慮されているか。
4. **オフライン保証**: ネットワーク通信を行うコードや依存パッケージが含まれていないか。

## Governance

本憲章は `po_game` における最上位の開発規範であり、他の実装慣習や場当たり的な変更よりも優先される（MUST）。

- **改定手順**: 憲章を変更する場合は、変更理由と既存コードへの影響を明文化し、本ファイルを更新する（MUST）。
- **バージョニング方針**: セマンティックバージョニング（`MAJOR.MINOR.PATCH`）に従う。原則の削除や後方互換性のない根本的な変更は `MAJOR`、新規原則の追加や大幅な拡張は `MINOR`、文言の明確化や誤字修正は `PATCH` をインクリメントする。
- **遵守確認**: 仕様策定・設計・実装の各ステップにおいて本憲章への準拠を確認し、逸脱が避けられない場合はその理由を明記する（MUST）。

**Version**: 1.0.0 | **Ratified**: 2026-12-18 | **Last Amended**: 2026-12-18
