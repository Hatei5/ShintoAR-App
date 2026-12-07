# ⛩ Shinto AR — Meiji Shrine AR Guide

**[🇯🇵 日本語](#日本語) | [🇬🇧 English](#english)**

> 明治神宮を舞台に、神社の参拝作法と神道文化を AR で楽しく学べるスタンプラリー型アプリ
> An AR stamp-rally app that teaches shrine etiquette and Shinto culture at Meiji Shrine, Tokyo.

### ▶ デモ動画 / Demo video
[![Shinto AR demo](https://img.youtube.com/vi/uRfCRHwdSEA/hqdefault.jpg)](https://youtu.be/uRfCRHwdSEA)

📝 制作記録 / Process blog: [Major Project](https://honokadesign.blogspot.com/2024/09/major-project.html)

<!-- スクリーンショット / Screenshots -->
<!-- ![Map](docs/map.png) ![AR](docs/ar.png) ![Stamp](docs/stamp.png) -->

---

## 日本語

### 課題 — なぜ作ったか
神社を訪れる海外観光客や若い世代の多くは、「鳥居でなぜ一礼するの？」「手水の正しい順番は？」といった**参拝の作法や意味を知らないまま**通り過ぎてしまいます。
看板や説明文は読まれにくい。そこで、**スマホをかざすと巫女のキャラクターが現れて、その場で作法を教えてくれる**体験をつくりました。

### 体験の流れ
1. **イントロ** — キャラクターのストーリーで神社と神道の世界観を紹介
2. **マップ** — 境内の5つのスポットを地図から選ぶ
3. **AR体験** — 各スポットで画像マーカーにスマホをかざすと、3Dキャラクターと動画・音声で作法を解説
4. **スタンプ** — 体験を終えるとスタンプを獲得。全スポット制覇を目指す

| スポット | 学べること |
|---|---|
| ⛩ 鳥居（Torii） | 鳥居の意味と、くぐる前の一礼 |
| 🌲 参道（Sando） | 参道の歩き方（真ん中は神様の通り道） |
| 💧 手水舎（Temizu） | 手と口を清める正しい手順 |
| 🦁 狛犬（Komainu） | 狛犬の役割と由来 |
| 🙏 参拝（Sankei）・ご祈祷（Gokito） | 二礼二拍手一礼の作法、ご祈祷について |

### 制作プロセス（15週間）
1. **リサーチ**：Google レビュー・TripAdvisor の神社の口コミを分析し、外国人観光客がつまずくポイントを整理。似たアプリ3つを比較分析
2. **UX 設計**：アプリがある場合／ない場合のユーザージャーニーを比較し、課題を特定。フローチャート・情報設計（IA）を作成
3. **UI 設計**：ワイヤーフレーム・ムードボード → デザインシステムを作成し、画面全体のトーンを統一
4. **フィードバックで進化**：先生の助言から「スポットごとに物語を見せ、スタンプを集める」スタンプラリー形式に発展
5. **技術検証**：ARCore Geospatial（位置情報AR）も試したうえで、安定して動く Vuforia の画像認識 AR を採用
6. **実装**：3Dキャラクターのアニメーションは AI ツール（Unity Muse）を活用。3D を正しくカメラの前に表示できるまで **66回以上テスト**

### デザインの工夫
- **キャラクターが案内役**：巫女や着物の女の子の3Dモデルが話しかけ、文字が1文字ずつ表示される会話演出で「読まされる」感覚をなくした
- **スタンプラリーでゲーム化**：スポットごとに「説明 → ストーリー → AR → スタンプ」の流れを統一し、全部集めたくなる動機をつくった
- **和の世界観**：神社の背景・和風のボタン・BGMで、アプリを開いた瞬間から参拝の気分に
- **ユーザー視点の細かい機能**：ミュート切替、ボタン効果音、AR画面のスクリーンショット共有

### 技術
- **Unity**（C#）／ **Vuforia Engine**（画像認識 Image Target による AR）
- Timeline・Animator による3Dキャラクターのアニメーション
- TextMesh Pro（会話テキスト）、動画・音声の再生制御
- 自作スクリプト：`Dialogue.cs`（会話）、`TextReveal.cs`（文字送り）、`ChangeScene.cs`（画面遷移）、`PlayAudioVideo.cs`（動画・音声）、`ScreenshotButton.cs`（スクショ）、`MuteToggle.cs`（ミュート）
- 対象プラットフォーム：Android

### 動かし方
1. [Vuforia Engine 10.28](https://developer.vuforia.com/downloads/sdk) の Unity パッケージ（`com.ptc.vuforia.engine-10.28.4.tgz`）をダウンロードし、`Packages/` フォルダに置く（容量が大きいためリポジトリには含めていません）
2. Unity でこのフォルダを開く
3. [Vuforia Developer Portal](https://developer.vuforia.com/) で無料の Basic ライセンスキーを取得し、`Vuforia Engine Configuration` に設定
   （※ライセンスキーは公開しないため、このリポジトリには含めていません）
4. Android 向けにビルドして実機で起動

> 一部の大容量素材（100MB超のテクスチャ等）とビルド済み APK はリポジトリに含めていません。

### 学んだこと
- 「説明を読ませる」のではなく「体験させる」ことで、文化の理解がぐっと深まる
- 企画・UIデザイン・3D・実装を一人で通して形にする力
- 現地の動線（鳥居 → 参道 → 手水舎 → 本殿）に沿って体験を設計する、サービスデザインの視点

### 開発情報
- 制作：Hono（企画・UI/UXデザイン・開発）
- Taylor's University（マレーシア）Bachelor of Design (Hons) in Creative Media — Major Project
- 開発時期：2024年9月〜12月

---

## English

### The problem
Many international visitors and young people walk through Japanese shrines **without knowing the etiquette or its meaning** — why bow at the torii gate? What is the right order at the purification fountain?
Signboards rarely get read. So I designed an experience where **a shrine-maiden character appears through your phone and teaches you on the spot.**

### How it works
1. **Intro** — a short character story introduces the world of Shinto
2. **Map** — choose one of five spots in the shrine grounds
3. **AR** — point your phone at the image marker; a 3D character explains the etiquette with video and audio
4. **Stamp** — finish the spot to earn a stamp and aim to collect them all

| Spot | What you learn |
|---|---|
| ⛩ Torii gate | Its meaning and bowing before you enter |
| 🌲 Sando (approach) | How to walk it — the centre is the path of the gods |
| 💧 Temizu (purification) | The correct steps to cleanse hands and mouth |
| 🦁 Komainu (guardian dogs) | Their role and origin |
| 🙏 Sankei & Gokito (prayer) | "Bow twice, clap twice, bow once", and formal prayers |

### Process (15 weeks)
1. **Research** — analysed shrine reviews on Google and TripAdvisor to find where international visitors struggle; compared three similar apps
2. **UX** — mapped the user journey with vs. without the app, then built a flow chart and information architecture
3. **UI** — wireframes and mood board → a design system to keep every screen consistent
4. **Iterating on feedback** — tutor feedback turned the idea into a stamp rally with a story at each spot
5. **Tech exploration** — tried ARCore Geospatial (location-based AR), then chose Vuforia image-target AR for reliability
6. **Build** — animated 3D characters with an AI tool (Unity Muse); tested **66+ times** until the 3D content appeared correctly in front of the camera

### Design decisions
- **A character as your guide** — 3D characters talk to you, with typewriter-style dialogue so it never feels like reading a sign
- **Gamified as a stamp rally** — every spot follows the same flow (intro → story → AR → stamp) to motivate completion
- **Japanese atmosphere** — shrine backgrounds, Japanese-style buttons and music set the mood from the first screen
- **Small UX touches** — mute toggle, button sounds, screenshot sharing in AR

### Tech
- **Unity** (C#) / **Vuforia Engine** (Image Target AR)
- Timeline & Animator for 3D character animation
- TextMesh Pro dialogue, video and audio playback
- Custom scripts: `Dialogue.cs`, `TextReveal.cs`, `ChangeScene.cs`, `PlayAudioVideo.cs`, `ScreenshotButton.cs`, `MuteToggle.cs`
- Platform: Android

### Run it
1. Download the [Vuforia Engine 10.28](https://developer.vuforia.com/downloads/sdk) Unity package (`com.ptc.vuforia.engine-10.28.4.tgz`) and place it in `Packages/` (not included due to its size)
2. Open this folder in Unity
3. Get a free Basic license key from the [Vuforia Developer Portal](https://developer.vuforia.com/) and set it in `Vuforia Engine Configuration` (the key is intentionally not included)
4. Build for Android and run on a device

> Some very large assets (100MB+) and built APKs are not included in this repository.

### What I learned
- Letting people *experience* culture works far better than asking them to read about it
- Taking one product from concept, UI design and 3D through to implementation on my own
- A service-design view: shaping the experience around the real visitor route (torii → approach → fountain → main hall)

### Info
- By Hono (concept, UI/UX design, development)
- Major Project, Bachelor of Design (Hons) in Creative Media, Taylor's University (Malaysia)
- September–December 2024
