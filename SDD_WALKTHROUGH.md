# GitHub Spec Kit で体験する仕様駆動開発（SDD）共有ガイド

このドキュメントは、**GitHub Spec Kit**（`github/spec-kit`）を Google Antigravity 上で試し、ゼロからデスクトップアプリ **「5×5 一人プレイ用リバーシ (`po_game`)」** を作り上げた一連のやり取りをまとめたものです。

> **この資料の目的**
> Spec Kit を使った SDD（Spec-Driven Development）が実際にどう進むのか、そして **「AI がコードを書く時代に、人間は何をする役割なのか」** を共有すること。

---

## 1. SDD（仕様駆動開発）の全体像と「人の役割」

従来の開発では「いきなりコードを書く／AI に『〇〇を作って』と丸投げする」ことも多いですが、Spec Kit による SDD では **実装の前に 4 つの合意ドキュメントを段階的に積み上げます**。

```mermaid
flowchart LR
    A["1. 憲章<br/>/speckit-constitution"] --> B["2. 仕様<br/>/speckit-specify"]
    B --> C["3. 設計計画<br/>/speckit-plan"]
    C --> D["4. タスク分解<br/>/speckit-tasks"]
    D --> E["5. 実装・検証<br/>/speckit-implement"]
```

### 一言でいうと、人と AI の役割分担はこうなります

| 役割 | 担当すること |
| :--- | :--- |
| **人（開発者・オーナー）** | **「目的・方針・体験（WHAT / WHY）」を決め、各フェーズの成果物を確認・判断する** |
| **AI（Spec Kit）** | **人の意図を構造化ドキュメントへ落とし込み、整合性を保ったまま設計・分解・実装・テストまで実行する** |

人間は「1行ずつコードを書く作業」から離れ、**プロダクトの方向性と品質のゲートキーパー**としての役割に集中します。

---

## 2. フェーズ別：実際に人がやったこと・AI がやったこと

今回作成した **`po_game`**（5×5 一人プレイ用リバーシ）を例に、各ステップで人が何を入力し、AI が何を生成したかを追います。

### Step 0：環境セットアップ（事前準備）
* **人の役割**：`specify-cli` を使い、プロジェクトで SDD を使える状態にする（1回のみ）。
* **実行したこと**：
  ```powershell
  uv tool install specify-cli --from git+https://github.com/github/spec-kit.git
  specify init . --integration agy --script ps
  ```
* **できたこと**：`.specify/`（テンプレート・補助スクリプト群）と `.agents/skills/speckit-*`（スラッシュコマンド群）が配置された。

---

### Step 1：プロジェクト憲章を作る（`/speckit-constitution`）
プロジェクト全体で**絶対に守りたい原則・制約**を決めるフェーズです。

* **人がやったこと（入力した内容）**
  * プロジェクト名：`po_game`
  * 技術前提：Windows 11、.NET、C# デスクトップアプリ、**ネットワークにアクセスしない**
  * 重視する原則：**シンプル最優先**、**利用者がコードを見て学習できるよう分かりやすい日本語コメント**、**年配の方にも見やすい UX**
* **AI がやったこと**
  * 上記を 5 つの原則（Core Principles）とレビュー観点に構造化し、`.specify/memory/constitution.md`（v1.0.0）として明文化。
* **ここでの人の役割のポイント**
  > コードの書き方や画面デザインの細部ではなく、**「このアプリで何が一番大切か（価値観と制約）」** を言語化して AI と握る。

---

### Step 2：仕様書を作る（`/speckit-specify`）
**「何を作るか（WHAT）」** と **「誰がどう使うか（WHY）」** を定義するフェーズです。

* **人がやったこと（入力した内容）**
  * 一人プレイ用リバーシ（マス目は 5×5）
  * 強さレベルは 3 段階（1: 始めたて初心者向け、2: 少し強い、3: もう誰も勝てない）
  * 駒は表が犬のイラスト、裏がネズミのイラスト
  * 裏返す際に、表示される側の動物の鳴き声が鳴る
  * プレイ記録・再生機能
* **AI がやったこと**
  * 実装技術（WPF か WinForms か等）には踏み込まず、ユーザー価値に絞った仕様書 `specs/001-reversi-5x5-game/spec.md` を生成：
    * **User Story 1〜3**（P1: 基本対局＋鳴き声 MVP、P2: 3段階 AI、P3: 記録と再生）
    * **Edge Cases**（不正マスクリック、連続パス、記録 0 件、音声デバイス不在時）
    * **Functional Requirements**（FR-001〜FR-011）および **Success Criteria**（SC-001〜SC-006）
    * **品質チェックリスト** `checklists/requirements.md`（全 16 項目を自動検証）
* **ここでの人の役割のポイント**
  > **「技術的な作り方（HOW）」を書かなくてよい。** 欲しい体験・ルール・こだわりを自然な言葉で伝えることに集中する。
  > （曖昧な点をさらに詰めたい場合は、ここで `/speckit-clarify` を挟むこともできる。）

---

### Step 3：技術設計・実装計画を作る（`/speckit-plan`）
仕様書と憲章をもとに、**「どう実現するか（HOW）」** を設計するフェーズです。

* **人がやったこと**
  * `/speckit-plan` を実行し、AI が提案した技術選定・構成が憲章（シンプルさ・学習しやすさ・オフライン）に合っているかを確認する。
* **AI がやったこと**
  * 環境（.NET 9.0 SDK）を確認した上で、以下の設計ドキュメント群を生成：
    * `research.md`：UI（WPF + コードビハインド、外部 MVVM なし）、AI（Alpha-Beta 探索）、音声（同梱 WAV + `SoundPlayer`）、保存（ローカル JSON）の選定理由
    * `data-model.md`：`Board`、`Position`、`MoveRecord`、`GameRecord` などのデータ構造
    * `contracts/core-api.md`：ロジック層（`PoGame.Core`）と UI 層（`PoGame.App`）の境界契約
    * `quickstart.md`：ビルド・テスト・手動確認の手順書
    * `plan.md`：プロジェクト構成と憲章チェック結果
* **ここでの人の役割のポイント**
  > 技術選定や設計の妥当性を確認する（既存プロジェクトがある場合は「既存の設計パターンに合わせて」と指示するポイント）。

---

### Step 4：タスクに分解する（`/speckit-tasks`）
実装計画を、依存関係のある実行可能な作業リストへ落とし込むフェーズです。

* **人がやったこと**
  * `/speckit-tasks` を実行し、段階的（MVP 優先）な作業順になっているかを確認する。
* **AI がやったこと**
  * Setup → Foundational → US1（MVP）→ US2 → US3 → Polish の順で **全 25 タスク（`T001`〜`T025`）** を `tasks.md` に生成。
* **ここでの人の役割のポイント**
  > 実装前に「どこからどこまで作るか（スコープと順番）」を把握し、必要なら優先順位を調整する。

---

### Step 5：実装と検証（`/speckit-implement`）
タスク一覧に沿ってコードを書き、テストで検証するフェーズです。

* **人がやったこと**
  * `/speckit-implement` を実行し、最終的なビルド・テスト結果を確認した上で、実際にアプリを起動して操作感（年配の方に見やすいか、鳴き声が心地よいか等）を確かめる。
* **AI がやったこと**
  * `.NET 9` ソリューション（`PoGame.Core`, `PoGame.App`, `PoGame.Core.Tests`）とローカル WAV アセットを構築し、全 25 タスクを実装。
  * 単体テスト実行時に `Position` の JSON デシリアライズ不具合（座標が `(0,0)` に戻るバグ）を自動検出し、`[JsonConstructor]` を付与して修正。
  * 最終的に **ビルド 0 エラー・0 警告**、**単体テスト 13/13 合格** を確認し、`tasks.md` の全チェックボックスを完了（`[X]`）に更新。
* **ここでの人の役割のポイント**
  > 自動テストで担保できない**「人間の感覚（見やすさ・遊びやすさ・言葉の自然さ）」**を最後に実機で確認し、改善要望を出す。

---

## 3. 実践の中で分かった Spec Kit / SDD のよくある疑問（Q&A）

| 疑問 | 回答・運用イメージ |
| :--- | :--- |
| **Q. 既存プログラムがある場合でも使える？** | **使える。** 既存リポジトリに `specify init .` で導入でき、既存コードを読み取った上で新機能追加や改修の仕様・プランを作れる。途中からコードと仕様を突き合わせる `/speckit-converge` もある。 |
| **Q. 実装方針を既存ソースに合わせられる？** | **合わせられる。** `/speckit-constitution` に「既存スタイル踏襲」を書き、`/speckit-plan` 時に既存のお手本ファイルを指定するとブレを抑えられる。 |
| **Q. CLI や Skill を入れずに Markdown だけでもできる？** | **できる。** `templates/commands/*.md` 相当のプロンプトを Markdown として置き、チャットから参照させれば同じ SDD サイクルを回せる（ただし連番フォルダ生成などのスクリプト自動化は手動／AI 代行になる）。 |
| **Q. 仕様書の構成を自分好みに変えられる？** | **変えられる。** `.specify/templates/spec-template.md` を編集するか、`/speckit-specify` 実行時に「〇〇のセクションを入れて」と指示するだけで構成をカスタマイズできる。 |

---

## 4. まとめ：SDD を試して見えた「人の役割」

Spec Kit を使った SDD において、人間が担う役割は次の 4 つに集約されます。

1. **憲章を決める（価値観と制約の定義）**：何を最優先し、何をしてはいけないかを決める。
2. **仕様を伝える（WHAT / WHY の提示）**：誰のために、どんな体験・機能が必要かを言葉にする。
3. **節目をレビューする（計画・タスクの確認）**：AI が作った設計や作業順序が意図とズレていないか確認する。
4. **人の感覚で確かめる（UX・体験の最終確認）**：動かしてみて「見やすいか・わかりやすいか」を評価し、次の改善へつなげる。

---

## 付録：今回の実践で生成された主なファイル

* **プロジェクト憲章**: [`.specify/memory/constitution.md`](./.specify/memory/constitution.md)
* **仕様書・チェックリスト**: [`specs/001-reversi-5x5-game/spec.md`](./specs/001-reversi-5x5-game/spec.md) / [`checklists/requirements.md`](./specs/001-reversi-5x5-game/checklists/requirements.md)
* **設計ドキュメント**: [`plan.md`](./specs/001-reversi-5x5-game/plan.md) / [`research.md`](./specs/001-reversi-5x5-game/research.md) / [`data-model.md`](./specs/001-reversi-5x5-game/data-model.md) / [`contracts/core-api.md`](./specs/001-reversi-5x5-game/contracts/core-api.md) / [`quickstart.md`](./specs/001-reversi-5x5-game/quickstart.md)
* **タスク一覧**: [`specs/001-reversi-5x5-game/tasks.md`](./specs/001-reversi-5x5-game/tasks.md)
* **実装コード**: [`src/PoGame.Core/`](./src/PoGame.Core/)（ロジック・AI・記録保存）、[`src/PoGame.App/`](./src/PoGame.App/)（WPF UI・音声）、[`tests/PoGame.Core.Tests/`](./tests/PoGame.Core.Tests/)（単体テスト 13 件）
