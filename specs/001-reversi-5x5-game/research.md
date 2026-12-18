# Research & Technical Decisions: 5x5 一人プレイ用リバーシゲーム (po_game)

**Feature**: `001-reversi-5x5-game` | **Date**: 2026-12-18

## 1. UI フレームワークの選定

- **Decision**: WPF (Windows Presentation Foundation / `net9.0-windows`) を採用し、MVVM フレームワーク等の外部ライブラリは導入せず素直なコードビハインド構成とする。
- **Rationale**:
  - Windows 11 の高 DPI 環境でも文字やイラストがぼやけず、年配の方にも見やすい大きなフォント・高コントラスト配色・余白のあるレスポンシブなレイアウトを標準機能だけで構築できる。
  - 5×5 の盤面（`UniformGrid` 等）や、犬・ネズミのイラスト駒の描画・反転表現が WinForms よりシンプルかつ美しく実装できる。
  - 外部の MVVM ライブラリや DI コンテナを導入しないことで、憲章「I. Simplicity First」および「II. Learning-Friendly Japanese Comments」に沿った、初学者が追いやすいストレートなコード構造になる。
- **Alternatives considered**:
  - **Windows Forms (WinForms)**: シンプルだが高 DPI スケーリングや滑らかなベクターイラスト描画・モダンな余白デザインに手間がかかるため見送り。
  - **WinUI 3 / MAUI**: プロジェクト構成やビルド要件が重く、学習者にとって敷居が高いため見送り。

## 2. プロジェクト構成（ロジックと UI の分離）

- **Decision**: `PoGame.Core`（純粋な C# ゲームロジック・AI・記録管理のクラスライブラリ）、`PoGame.App`（WPF デスクトップ UI）、`PoGame.Core.Tests`（単体テスト）の 3 プロジェクト構成とする。
- **Rationale**:
  - 憲章「V. Verifiable & Maintainable Structure」に従い、UI に依存せずに盤面ロジック・AI・記録保存をテスト可能にする。
  - 同時に過度なレイヤー分割（Repository パターンや過剰なインターフェース乱立）は行わず、最小限の分離にとどめる。
- **Alternatives considered**:
  - **単一 WPF プロジェクトのみ**: 画面コードとゲームルールが混在し、ルール検証の自動テストが書きにくくなるため見送り。

## 3. 駒のイラスト表現（犬・ネズミ）と鳴き声再生

- **Decision**:
  - **イラスト**: 外部画像やネットワーク取得に頼らず、WPF の XAML ベクター描画（`Viewbox` + `Canvas` / `Path` による親しみやすい犬・ネズミのイラスト）としてローカル実装する。
  - **鳴き声**: .NET 標準の `System.Media.SoundPlayer` を用いて、アプリに同梱したローカル `.wav` リソース（犬の鳴き声・ネズミの鳴き声）を再生する。音声デバイスがない環境でも例外で止まらないよう安全にハンドリングする。
- **Rationale**:
  - 外部アセット管理やネットワーク通信を一切不要にし、憲章「IV. Strict Offline Operation」と拡大表示時の鮮明さ（憲章 III）を両立できる。
  - `System.Media.SoundPlayer` は追加 NuGet パッケージ不要で標準 Windows 環境で確実に動作する。
- **Alternatives considered**:
  - **NAudio 等の外部音声ライブラリ**: 今回の要件（鳴き声の単発再生とミュート切替）に対して過剰な依存となるため見送り。

## 4. コンピュータ AI（強さレベル 3 段階）

- **Decision**:
  - **レベル 1（始めたて初心者向け）**: 合法手の中からランダムに 1 手選択する。
  - **レベル 2（少し強い）**: 各合法手を打った直後の 1 手先盤面を評価し、位置の重み（角を高評価・角隣接を低評価）＋駒数差で最良の手を選ぶ。
  - **レベル 3（もう誰も勝てない）**: Alpha-Beta 枝刈り付きの Minimax 探索（または NegaMax 探索）を採用する。5×5 盤面は最大 21 手（初期 4 枚を除く）と小規模なため、序盤は深さ制限付き探索（例：深さ 8〜10）、中盤以降は終局まで完全読み切りを行っても 1 手あたり 3 秒以内（通常数ミリ秒〜数百ミリ秒）で最善手を返せる。
- **Rationale**:
  - 外部 AI ライブラリを使わず純粋な C# の再帰関数のみで実装でき、ゲームアルゴリズムの学習教材としても非常にわかりやすい。
- **Alternatives considered**:
  - **モンテカルロ木探索 (MCTS)**: 5×5 盤面では Alpha-Beta 完全読みの方が実装がシンプルで、かつ「もう誰も勝てない」レベルの強さを確実に達成できるため見送り。

## 5. プレイ記録の永続化（Storage）

- **Decision**: .NET 標準の `System.Text.Json` を使用し、ユーザーのローカルアプリデータフォルダ（`%LocalAppData%\po_game\records\`）に 1 対局 1 JSON ファイル（またはインデックス／一覧）として保存する。
- **Rationale**:
  - SQLite などの外部 DB 依存を追加する必要がなく、人間がテキストエディタで中身を確認することもでき学習向きである。
  - 完全ローカル完結であり、ネットワーク通信は一切発生しない。
- **Alternatives considered**:
  - **SQLite / Entity Framework Core**: 5×5 リバーシのプレイ記録保存には過剰であり、構成が複雑になるため見送り。
