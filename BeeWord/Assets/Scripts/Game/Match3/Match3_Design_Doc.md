# Match3 三消游戏 — 代码逻辑文档

## 一、架构概览

```
┌─────────────────────────────────────────────────────────┐
│                      View 层 (Unity)                     │
│  Match3View (MonoBehaviour)    GemView (MonoBehaviour)   │
│  - UI 创建/销毁/动画           - 点击/拖拽输入处理         │
│  - 坐标转换 (Grid ↔ Screen)   - 颜色/高亮/特殊标记显示    │
└──────────────────────┬──────────────────────────────────┘
                       │ 事件驱动 (C# event)
                       │ OnGemsSwapped / OnGemsDestroyed
                       │ OnGemsFallen / OnGemsSpawned ...
┌──────────────────────┴──────────────────────────────────┐
│                    Logic 层 (纯 C#)                       │
│  Match3GameLogic ─── 核心控制器 (状态机 + 流程编排)        │
│  ├── Match3Board ──── 棋盘数据 (二维数组 + 英雄池)         │
│  ├── Match3Matcher ── 匹配检测 (4方向扫描 + 合并)          │
│  ├── Match3Gravity ── 重力下落 + 空位填充                   │
│  ├── Match3SpecialHandler ── 特殊宝石效果                   │
│  └── Match3ScoreManager ── 计分/步数/胜负判定               │
└─────────────────────────────────────────────────────────┘
```

**设计原则**：MVC 分层，逻辑层完全不依赖 Unity 引擎，可独立进行单元测试。逻辑层通过 C# `event` 单向通知视图层，视图层通过调用 `TrySwap()` 向逻辑层传递玩家操作。

---

## 二、文件结构

| 文件 | 职责 | 层级 |
|------|------|------|
| `Match3Types.cs` | 枚举类型 + GridPos 坐标结构体 | 基础类型 |
| `Gem.cs` | 宝石数据模型 | 数据层 |
| `Match3Board.cs` | 棋盘二维数组 + 格子状态 + 英雄池 | 数据层 |
| `Match3Matcher.cs` | 匹配检测算法 | 逻辑层 |
| `Match3Gravity.cs` | 重力下落 + 空位填充 | 逻辑层 |
| `Match3SpecialHandler.cs` | 特殊宝石触发/组合效果 | 逻辑层 |
| `Match3ScoreManager.cs` | 计分公式 + 步数管理 + 胜负 | 逻辑层 |
| `Match3GameLogic.cs` | 核心控制器 (状态机 + 流程编排) | 逻辑层 |
| `Match3View.cs` | Unity 视图 + 动画 + UI 更新 | 视图层 |
| `GemView.cs` | 单个宝石 UI + 输入处理 | 视图层 |

---

## 三、核心数据类型

### 3.1 GemType（宝石颜色）

```
None=0, Red=1, Blue=2, Green=3, Yellow=4, Purple=5, Orange=6
```

**仅用于视觉显示**，不参与匹配判定。

### 3.2 SpecialGemType（特殊宝石）

| 值 | 名称 | 产生条件 | 触发效果 |
|----|------|----------|----------|
| None | 普通 | — | — |
| StripedH | 横条纹 | 纵向4连 | 消除整行 |
| StripedV | 纵条纹 | 横向4连 | 消除整列 |
| Wrapped | 包裹 | L/T形3+3交叉 或 斜线4连 | 消除3×3区域 |
| ColorBomb | 彩色炸弹 | 5连及以上 | 消除全场同 heroId 宝石 |

### 3.3 BoardCellType（格子类型）

```
Normal=0   — 普通可玩格子
Blocked=1  — 阻挡，不可放置宝石，宝石无法通过
Ice=2      — 冰层覆盖，需要在相邻位置消除来破冰
Stone=3    — 石块障碍
```

### 3.4 GameState（游戏状态机）

```
Idle → PlayerInput ⇄ Matching → Resolving → PlayerInput
                                     ↓
                                  GameOver
```

### 3.5 GridPos（网格坐标）

```csharp
struct GridPos { int Row; int Col; }
```

Row 从上到下递增（0=顶行），Col 从左到右递增（0=左列）。支持 `+` 运算符用于方向偏移。

### 3.6 Gem（宝石数据模型）

```
字段:
  Type      — GemType，视觉颜色
  HeroId    — int，匹配判定的核心字段
  Special   — SpecialGemType，特殊类型
  Pos       — GridPos，当前位置
  IsMatched — bool，是否待消除
  IsMoving  — bool，是否正在动画

关键方法:
  IsSameType(other) → heroId 相同 且 heroId≠0 即可匹配
  CanMatch          → Type≠None 且 非 ColorBomb
```

**核心设计：匹配基于 heroId，而非 GemType。** 同一 GemType（颜色相同）但 heroId 不同的宝石**不能**三消；不同 GemType 但 heroId 相同的宝石**可以**三消。

---

## 四、关卡配置

```csharp
class Match3LevelConfig {
    int Rows = 8;
    int Cols = 8;
    int TotalMoves = 30;
    int TargetScore = 5000;
    int RandomSeed = 0;               // 0=随机, 非0=固定种子
    List<HeroGemConfig> HeroPool;     // 英雄池
    List<GridPos> BlockedCells;       // 阻挡格
    List<IceCell> IceCells;           // 冰层格

    struct HeroGemConfig {
        int HeroId;     // 匹配用
        GemType Type;   // 视觉用
    }
}
```

默认英雄池由视图层的 `_gemColors` 数组生成：6种颜色 → heroId 1~6，与 GemType 1~6 一一对应。

---

## 五、棋盘系统（Match3Board）

### 5.1 数据结构

- `Gem[,] _gems` — 宝石二维数组
- `BoardCell[,] _cells` — 格子状态二维数组
- `List<HeroGemConfig> _heroPool` — 英雄池
- `Random _random` — 伪随机数生成器（支持种子复现）

### 5.2 初始填充算法

`FillBoard()` 从左到右、从上到下逐格填充。每个格子调用 `RandomHeroNoMatch(row, col)` 选取英雄：

1. 检查 **横向**：左边连续2个宝石若同 heroId → 排除该 heroId
2. 检查 **纵向**：上面连续2个宝石若同 heroId → 排除该 heroId
3. 检查 **左上→右下对角线（\）**：左上连续2个若同 heroId → 排除
4. 检查 **右上→左下对角线（/）**：右上连续2个若同 heroId → 排除
5. 从英雄池中剔除所有被排除的 heroId，随机选一个

**保证：初始棋盘在4个方向上都不存在三连。**

### 5.3 运行时填充

`RandomHero()` — 下落填充时使用，不做预排除（允许产生新的匹配，触发连锁）。

---

## 六、匹配检测（Match3Matcher）

### 6.1 扫描方向

```
(0,1)  → 横向
(1,0)  → 纵向
(1,1)  → 左上→右下对角线 (\)
(1,-1) → 右上→左下对角线 (/)
```

### 6.2 FindAllMatches 算法

```
对每个方向 dir:
  对每个格子 (r,c):
    如果已扫描过 (r,c,dir) → 跳过
    从 (r,c) 沿 dir 延伸，收集连续同 heroId 的宝石
    如果 count >= 3:
      记录为一次 MatchResult
      标记线段上所有位置为已扫描（避免重复）
      根据 count 和方向决定产出的特殊宝石类型

合并交叉重叠的匹配:
  两个3连匹配若共享一个交叉点且 heroId 相同 → 合并为 L/T 形
  升级产出为 Wrapped 包裹宝石
```

去重通过 `PackScanKey(row, col, dir)` 将位置+方向编码为 long 键值。

### 6.3 特殊宝石产出规则

| 匹配模式 | 产出 | 生成位置 |
|----------|------|----------|
| 横向4连 | StripedV（纵条纹） | positions[1] |
| 纵向4连 | StripedH（横条纹） | positions[1] |
| 对角线4连 | Wrapped（包裹） | positions[1] |
| 5连及以上 | ColorBomb（彩色炸弹） | positions[2] |
| 两个3连交叉（L/T形） | Wrapped（包裹） | 交叉点 |

### 6.4 可行移动检测

`HasPossibleMove()` 遍历所有不重复的格子对 (O(n^4))，对每一对执行：

```
交换 → 检查是否有匹配 → 换回
如果任一对交换后能产生匹配 → return true
```

**支持任意距离交换**（不限相邻）。

---

## 七、重力系统（Match3Gravity）

### 7.1 ApplyGravity — 下落

逐列从底部向上扫描，使用**写指针算法**：

```
对每一列 c:
  writeRow = 最底行
  从底往上扫描:
    遇到 Blocked 格 → writeRow 跳到其上方
    遇到宝石:
      如果 row ≠ writeRow → 移动到 writeRow 位置
      writeRow--
```

写指针始终指向"下一个宝石该落到的位置"，遇到阻挡格则在阻挡格上方重新开始。

### 7.2 FillEmptySlots — 填充

下落完成后，遍历所有可玩空格，用 `board.RandomHero()` 填入新宝石。

**返回值**：`List<FallMove>` / `List<SpawnInfo>`，用于驱动视图层动画。

---

## 八、特殊宝石效果（Match3SpecialHandler）

### 8.1 单个触发

| 类型 | 效果 |
|------|------|
| StripedH | 消除整行 |
| StripedV | 消除整列 |
| Wrapped | 消除 3×3 区域 |
| ColorBomb | 消除全场所有同 heroId 的宝石 |

### 8.2 组合触发（两个特殊宝石交换）

| 组合 | 效果 | 优先级 |
|------|------|--------|
| ColorBomb + ColorBomb | 清除全场所有宝石 | 最高 |
| ColorBomb + 其他特殊 | 全场同 heroId 宝石升级为该特殊类型 | 高 |
| 条纹 + 条纹 | 十字消除（整行+整列） | 中 |
| Wrapped + Wrapped | 5×5 大范围爆炸 | 中 |
| Wrapped + 条纹 | 大十字（3行+3列） | 低 |

---

## 九、计分系统（Match3ScoreManager）

### 9.1 分数公式

```
常规匹配得分 = baseScore(10) × count × countBonus × comboMultiplier [× specialBonus]

countBonus    = 1.0 + (count - 3) × 0.5
                3消=1.0, 4消=1.5, 5消=2.0, 6消=2.5 ...

comboMultiplier = 1.0 + (combo - 1) × 0.25
                  第1次=1.0, 第2次=1.25, 第3次=1.5 ...

specialBonus  = 产出特殊宝石时 ×1.5
```

### 9.2 特殊消除得分

```
特殊效果得分 = destroyedCount × baseScore(10) × 2
```

### 9.3 胜负条件

- **胜利**：`Score >= TargetScore`
- **失败**：`MovesLeft <= 0 && Score < TargetScore`

---

## 十、核心流程（Match3GameLogic）

### 10.1 玩家操作流程

```
TrySwap(from, to):
  1. 校验: 状态=PlayerInput, from!=to, 两个位置都有宝石
  2. 特殊组合: 双方都是特殊宝石 → 直接触发组合效果 → 消耗步数
  3. 执行交换 → 触发 OnGemsSwapped 事件
  4. 检查匹配:
     有匹配 → 消耗步数 → 进入 ResolveBoard
     无匹配 → 换回原位 → 触发 OnSwapRejected
```

### 10.2 消除解算循环

```
ResolveBoard():
  重置 Combo
  loop:
    matches = FindAllMatches()
    如果 matches 为空 → 退出循环

    Combo++
    触发 OnMatchFound

    对每个 match:
      计算分数
      对 match 中每个宝石:
        如果是特殊宝石 → 触发连锁效果 → 收集额外消除位置
        加入消除列表
      如果 match 产出特殊宝石 → 在指定位置放置新特殊宝石

    处理冰层破裂（消除位置的8邻居）
    移除所有被消除的宝石
    触发 OnGemsDestroyed

    下落 → 触发 OnGemsFallen
    填充 → 触发 OnGemsSpawned

    → 回到 loop 检查新匹配（连锁）

  CheckGameOver()
```

### 10.3 冰层处理

消除位置的8方向邻居（含对角线）如果有冰层格子：
- `IceLayer--`
- 冰层归零 → 格子变回 `Normal`

### 10.4 无可行移动

棋盘上找不到任何有效交换时，调用 `Board.FillBoard()` 重新洗牌。

---

## 十一、视图层

### 11.1 Match3View

| 功能 | 实现方式 |
|------|----------|
| 宝石管理 | `Dictionary<GridPos, GemView>` 映射 |
| 坐标转换 | `GridToLocal()` / `ScreenToGrid()` |
| 动画播放 | 协程 (Coroutine)：交换/消除/下落/生成 |
| 输入处理 | 点击选择模式（两次点击交换） |
| UI更新 | 事件回调更新 Score/Moves/Combo/GameOver |

**坐标系**：以 `_boardRoot` 中心为原点，X 右，Y 上。Row增大 → Y减小（从上往下），Col增大 → X增大（从左往右）。

### 11.2 GemView

| 功能 | 实现方式 |
|------|----------|
| 点击 | `IPointerClickHandler` → 调用 `boardView.OnGemClicked()` |
| 拖拽 | `IBeginDragHandler/IDragHandler/IEndDragHandler` |
| 拖拽目标 | 松手时通过 `ScreenToGrid()` 反算目标格子（支持任意位置） |
| 高亮 | 选中时颜色向白色混合40% |
| HeroId显示 | 子节点 Text 组件显示数字 |

---

## 十二、事件流总览

```
玩家点击/拖拽
    |
Match3View.OnGemClicked(pos)
    |
Match3GameLogic.TrySwap(from, to)
    |-- OnGemsSwapped --> View: 播放交换动画
    |       |
    |   ResolveBoard() 循环:
    |   |-- OnMatchFound --> View: (预留特效)
    |   |-- OnGemsDestroyed --> View: 缩小消失动画
    |   |-- OnGemsFallen --> View: 下落动画
    |   |-- OnGemsSpawned --> View: 放大出现动画
    |   |-- (继续循环直到无匹配)
    |       |
    |   OnGameOver --> View: 显示结算面板
    |
    |-- OnSwapRejected --> View: 弹回动画

ScoreManager:
    OnScoreChanged --> View: 更新分数文本
    OnMovesChanged --> View: 更新步数文本
    OnComboChanged --> View: 显示/隐藏连击文本
```

---

## 十三、已知限制与扩展点

1. **逻辑-动画同步**：逻辑层同步执行完整个消除循环，视图层的动画协程在后续帧才播放。动画中已加入空引用保护防止访问已销毁对象，但视觉上消除/下落/生成会同时发生而非顺序播放。
2. **HasPossibleMove 复杂度**：O(n^4) 全对遍历，8x8 棋盘下约 2000 次交换尝试，每次 `HasAnyMatch()` 又是全盘扫描。性能可接受但可优化。
3. **特殊宝石视觉**：目前仅 ColorBomb 有视觉区分（白色），StripedH/V/Wrapped 的视觉标记为预留。
4. **音效/粒子**：`OnMatchFound`、`OnGemsDestroyed` 等事件已暴露，可在这些回调中接入音效和粒子系统。
5. **关卡编辑器**：`Match3LevelConfig` 支持 BlockedCells 和 IceCells，可扩展为可视化关卡编辑。
