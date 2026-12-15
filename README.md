# MonsterAreFighting

> Unity 回合制肉鸽游戏（毕业设计） · 个人独立项目

**求职意向：** Unity 客户端开发工程师  
**作者：** 夏钰杭 · 814947442@qq.com

---

## 项目简介

独立开展 Unity 回合制肉鸽游戏的全流程开发（毕业设计），涵盖系统设计、C# 代码实现、数值体系搭建与游戏文档撰写。

- **引擎版本：** Unity 2021.3.34f1（UGUI）
- **开发周期：** 2025.10 – 2026.02
- **开发方式：** 独立开发（场景搭建、逻辑编写、功能调试、数值平衡）

## 内容规模

- **6 类魔物 + 1 个 BOSS**（MourningWood）
- **70 个技能**（主动技能 + 被动技能）
- **22 种增益 / 减益效果**
- **20 件遗物**
- **16 个随机事件**
- **3 档可玩难度**
- **随机地图生成**

## 玩法与系统

- **冒险流程**：开始界面 → 魔物选择 → 随机地图节点探索 → 回合制战斗 / 商店 / 随机事件 → 结算
- **回合制战斗**：技能、Buff / Debuff、遗物与法力 / 护盾等数值联动
- **构筑与成长**：通过技能学习、遗物搭配与 Buff 叠加形成不同构筑流派
- **游戏文档**：配套设计文档与数值配置

## 技术亮点

### 事件驱动战斗系统

- 通过 `EventAggregator` 发布 / 订阅战斗事件，系统间解耦。
- 定义 16 类战斗事件参数（`MonsterBattleStartEventArgs`、`MonsterRoundStartEventArgs`、`MonsterDeathEventArgs`、`MonsterHurtEventArgs`、`MonsterAttackEventArgs`、`MonsterHealEventArgs`、`MonsterAddBuffEventArgs`、`MonsterUseSkillEventArgs` 等），覆盖战斗全生命周期。

### 数据驱动 + 工厂注册

- `MonsterFactory`、`SkillFactory`、`RelicFactory` 统一创建与注册内容，新增魔物 / 技能 / 遗物按同一模式扩展。
- 技能分为普通攻击、主动技能、被动技能；Buff 与 Debuff 通过 `BuffManager` 统一管理。

### UI 与表现

- 战斗信息面板、技能 / 遗物 / Buff 详情页、图鉴页、地图节点、升级选择界面、飘字（FloatingText）等。

## 界面预览

![UI Preview](Assets/Resources/01_TravelBook/Preview/Preview_UI_TravelBook_Inventory.png)

## 代码导览

| 路径 | 说明 |
| --- | --- |
| `Assets/Scripts/Main/` | 核心数据、战斗流程与结算（Attacker / Damage / Data / GameData / Enums 等） |
| `Assets/Scripts/Event/` | 战斗事件定义与 `EventAggregator` |
| `Assets/Scripts/Monster/Monsters/` | 6 类魔物与 BOSS 实现，`MonsterFactory` 负责注册 |
| `Assets/Scripts/Skill/` | 技能系统（NormalAttack / Skill / Passive）与 `SkillFactory` |
| `Assets/Scripts/Buff/` | Buff 基类、`BuffManager` 与 22 种增益 / 减益实现 |
| `Assets/Scripts/Relic/` | 遗物基类、`RelicFactory` 与 20 件遗物实现 |
| `Assets/Scripts/SPEvent/SpecialEvent.cs` | 随机事件 |
| `Assets/Scripts/UI/` | 各场景 UI 控制脚本 |
| `Assets/Scenes/` | `StartScene` / `ChooseMonsterScene` / `LevelMapScene` / `BattleScene1` / `ShopScene` / `SpecialEventScene` |

## 如何运行

1. 点击仓库页面 `Code → Download ZIP`，或 `git clone` 到本地。
2. 使用 **Unity Hub** 安装并打开 **Unity 2021.3.34f1**，选择项目根目录。
3. 打开 `Assets/Scenes/StartScene.unity`，点击 Play 即可开始游戏。

> 说明：仓库未提交 `Library/`、`Temp/` 等 Unity 缓存目录，首次打开需要等待 Unity 重新导入资源。
