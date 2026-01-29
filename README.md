# Core Wars
## Core Warは以下の要素を持つプログラミングゲームです：

- **Redcode**: 仮想アセンブリ言語
- **MARS** (Memory Array Redcode Simulator): 仮想マシン
- **Warriors**: 互いに戦うプログラム
- メモリの可視化とバトルのアニメーション

## 実装内容

### 🎮 Core War シミュレーター
- **MARS** (Memory Array Redcode Simulator): 8000セルの仮想メモリで動作
- **Redcode命令セット**: DAT, MOV, ADD, SUB, MUL, DIV, MOD, JMP, JMZ, JMN, DJN, CMP, SLT, SPL, NOP
- **アドレッシングモード**: Immediate (#), Direct ($), Indirect (@), Decrement (<)

### 👾 プリセット戦士
1. **Dwarf** - クラシックなボンバー（5命令ごとにDAT爆弾を設置）
2. **Imp** - メモリを走査するシンプルな戦士
3. **Mouse** - スキャナー＆ボンバー
4. **Gemini** - 自己複製型戦士

### 🎨 GUI機能
- **メモリビジュアライゼーション**: 8000セルをカラーグリッドで表示
  - 黒: 空き
  - 赤: Warrior 1
  - 青: Warrior 2
- **バトルコントロール**: Start/Stop/Reset ボタン
- **速度調整**: 1-100サイクル/秒のスライダー
- **リアルタイム統計**: サイクル数、生存戦士数
- **ダークテーマUI**: Visual Studio風のデザイン

### 使い方
1. 各戦士をドロップダウンから選択
2. "Start Battle" ボタンをクリック
3. メモリ上でバトルの様子をリアルタイムで観察
4. 速度スライダーでシミュレーション速度を調整
---
