# Emergency Events — 事件玩法设计规则

本规范定义一个事件何时达到可审查、可调研、可映射运行时的设计状态。适用于 Foundation/MTF、GOI、System Incident、目标 事件、Chain Scenario 与 Rare Scenario；若某字段对事件不适用，填写 `N/A` 和理由，不能静默省略。

它审查的是玩家在一局 SCP:SL 中经历的事件。`L3`、`BIO`、`Target=4`、`MTF_SURFACE`、`E11-SR`、`Timer=60`、`WorldEffect` 和 `Cleanup` 属于 运行时规格。参数齐全不等于玩法完整；能被 API 实现也不等于值得加入。

单位使命与“为什么是它”由 [MISSION_IDENTITY](../catalog/MISSION_IDENTITY.md) 定义；本规范回答事件设计如何完整、可玩、可审查。后续样板事件、社区/服务器/原著调研与现行 45 张事件复审都应同时使用两者。本规范不为现有事件打分或裁决。

五张旧版规则验证样板见 [EVENT_GAMEPLAY_SAMPLES](../../FYI/samples/EVENT_GAMEPLAY_SAMPLES.md)，仅供历史参考，不构成现行设计要求。

## 1. 设计对象与阶段

每个事件先写 **玩法设计**，再写 **运行时规格**。

| 层 | 服务对象 | 要回答的问题 |
|---|---|---|
| 玩法设计 | 玩家、策划、测试者、设计审核者 | 为什么发生、玩家知道什么、如何行动、遭遇什么反制、局势怎样改变 |
| 运行时规格 | 事件包、Director、运行时实现与测试 | 用哪些现有事实、接口、资源所有者、事件和清理边界实现已通过审查的玩法 |

玩法设计 未通过前，不得用 运行时 字段填充空缺或开始 生产事件包。运行时规格 必须指向一条具体玩法流程；参数、状态名和 API 清单不能代替流程。

**顺序：** 回合 Situation → 任务要求 → 匹配组织/单位 → 玩法设计 → 证据 研究 → 设计审查 → 运行时规格。不得因为“还没用某支 MTF/GOI”而倒推一个任务。

### 设计状态

这些状态描述文档成熟度，不表示代码完成或服务器已验证。

| 状态 | 可检查定义 |
|---|---|
| `CONCEPT` | 只有事件想法/钩子；尚无可复述的完整玩家流程 |
| `DRAFT` | 有基本流程，但必填信息、反制、结果、身份或证据仍缺失 |
| `GAMEPLAY COMPLETE` | §2–§4 的 玩法设计 必填内容完整；通过玩法 Gate，准备接受 研究门槛 |
| `RESEARCH REQUIRED` | 需要补 SL、原著、社区或服务器证据；未调研前不得标为已审阅 |
| `DESIGN REVIEWED` | Gate A–C 通过，证据与裁决记录齐全；允许开始 运行时规格 |
| `RUNTIME SPEC READY` | Gate D 通过，规格映射当前代码/API 契约，风险、owner、rollback 与验证边界明确 |
| `PRODUCTION READY` | 运行时规格 符合当前契约且已完成实现准入审核，可进入生产实现；不表示代码已实现、构建通过或实服验证通过 |

Gate 发现问题时退回对应状态。研究 发现玩法或单位职责不成立时，回到 玩法设计；不得仅在 运行时 一层绕过。

## 2. 玩法设计内容与写法

以下内容用于检查设计是否完整，不要求把每个字段都写成正文小标题。事件流程以自然、具体的简体中文连贯叙述，按真实对局中的发生顺序展开；设计冲突、技术阻塞和待确认事项另列短节。复杂事件可以分出有意义的阶段，简单事件只需交代出生、效果生效、自由行动与退出。

```text
Event ID / Working Title:
设计状态: CONCEPT | DRAFT | GAMEPLAY COMPLETE | RESEARCH REQUIRED | DESIGN REVIEWED | RUNTIME SPEC READY | PRODUCTION READY
Event Type: Foundation/MTF | GOI | System Incident | Objective | Chain Scenario | Rare Scenario

事件概览 / 事件概述:
Situation / 当前回合发生了什么:
部署理由 / 为什么现在发生、为什么派这支单位:
使命原则 / 这支单位在本事件中的行动原则:
Primary Mission / 首要任务:
Secondary Mission / 次要任务:
Out of Scope / 明确不负责什么:

玩家简报 / 玩家刷新时收到的信息:
Initial Knowledge / 玩家初始知道什么:
Unknown Information / 必须通过推进才能知道什么:
信息流 / 新信息从何而来、谁能收到、何时收到:

实际游戏过程 (Gameplay Runtime Timeline):
  按事件实际顺序叙述入场、首次行动、过程变化、分支与结局。
  说明玩家的位置、视听信息、可执行动作、技能与反馈。
  在相关行动发生时交代队友协作、对手反制和转换条件。
  明确固定经过时间、条件发生与玩家行动三种推进方式。
  阶段数量由玩法决定，不预设 Phase 1/2/3 或统一生命周期。

Player Actions / 实际可执行的按键、物品、位置与对象:
Opposition / 对手及其目标:
Counterplay / 对手可用的具体反制:
Escalation / 局势怎样恶化或升级:
Branches / 条件、分支及各自走向:
Success Outcome / 成功后真实改变:
Failure Outcome / 失败后真实改变:
事件结束后的状态 / 参与者、设施、目标及世界状态:

标志性机制 / 标志性玩法机制:
Primary 玩法 Verb:
Secondary 玩法动词: (0–3)
与相似事件的差异:
SCP:SL 机制锚点:
Lore Anchors:
Mission Identity:

SL Fit: 0–5
Lore Fit: 0–5 | N/A with reason if no organization/lore claim
玩法价值: 0–5
Novelty: 0–5
Similarity Tags:
Stall Risk: LOW | MEDIUM | HIGH
观战价值:
复杂度预算: LIGHT | STANDARD | COMPLEX | RARE
Research Evidence: NOT RESEARCHED
Design Review Verdict: KEEP | REWORK | MERGE_FRAMEWORK | RARE | CUT | PENDING
```

正文以连贯段落为主，用“事件开始后”“随后”“当……时”“如果……”说明动作之间的关系。不要以“**T0 启动。**”“**玩家驱动。**”“**条件触发。**”等加粗短标签加句号开头，也不要为每句话单独分标题。System Incident 同样要说明设施中的玩家看到什么、能做什么以及如何影响结果；没有玩家交互时，写清可见变化及效果何时退出。

固定时长只引用已有数值，例如“经过 30 秒后”；条件转换要写出实际状态，例如“当核弹进入不可逆锁定时”；移动、交战、拾取和交互由玩家推进，不推定固定耗时。广播在对应时机保留完整原文，或直接链接该事件的专属广播资源。玩法能力、玩家提示、独立胜负及分支规则同样属于设计资产，不能以精简为由删去，也不能为补足叙述而新增。

## 3. 玩家流程验收

### 3.1 完整 玩法流程

“调查三个目标后撤离”“清除敌人”“守 60 秒”“处理异常”“修复设施”都不是完整流程。每个目标必须展开到玩家能做的动作、反馈和状态变化，至少覆盖适合该事件的以下节点：

流程中应能读出：玩家从哪里开始、先去哪、拿什么或操作什么、技能如何使用、完成后局势如何改变、反方如何打断或改变计划，最后怎样成功、失败、放弃或中止。目标消失、成员死亡、无人参与和原版回合提前结束的处理必须明确；尚无规则的情况单列为待确认事项。玩家不参与时如何继续正常回合也需交代。没有独特机制的事件应保留编号并标明设计不足，不能用技术生命周期或通用对抗段落补齐。

### 3.2 5–10 分钟脑补测试

让一个完全没看源码的人只读 玩法设计，复述接下来约 5–10 分钟内：

- 玩家去哪、寻找或观察什么；
- 玩家做哪些互动、拿取、搬运、守卫或攻击动作；
- 遇到什么阻力，以及阻力如何改变任务；
- 信息与目标怎样推进；
- 成功和失败各自如何发生。

复述若无法形成连贯事件，标记 `GAMEPLAY DESIGN = FAIL`，状态最多为 `DRAFT`。明显更短或更长的事件可偏离 5–10 分钟，但必须写预计节奏并把从开始到结束的实际过程说明白。时长本身不能补足玩法缺口。

### 3.3 玩家行动

动作必须能由玩家执行并能由测试者验证。每个关键动作至少说明：

`触发/前置 → 玩家动作 → 目标对象/位置 → 持续或进度 → 中断条件 → 可见反馈 → 结果`

“处理、解决、调查、稳定、恢复、控制、净化、封锁、分析”不能单独作为动作。必须紧跟对象和方法，例如具体拾取什么、放到哪件 Workstation、按住或操作多久、离开范围/被抢/死亡时如何中断。没有已确定的原版对象时，把设计对象标成插件表现物，并说明玩家怎么发现和使用。

### 3.4 信息流

每个事件分别说明玩家：

1. 刷新时知道什么、目标是什么、第一步在哪里；
2. 哪些关键事实尚未知；
3. 通过何种途径获知新信息——Brief/Hint/HUD/CASSIE/Radio、Room discovery、Pickup、目标 interaction 或队友行动；
4. 谁能看到这条信息、何时可见，以及错误/过期信息如何纠正。

不要求开局泄露全部坐标和答案；也不允许把核心目标藏在后台状态或假设玩家天然知道路线。玩家需要做出选择时，必须给出足以理解选择的已知信息。

### 3.5 反制方式 与对抗

每个 目标 事件 都要说明对手“杀光任务人员”以外能做什么，例如抢/移动目标物、中断互动、破坏装置、占住房间、锁门、欺骗任务方、抢先完成目标、迫使改道或利用事件资源。写清反制条件、影响与任务方的可回应方式。

若唯一反制是击杀，标 `COUNTERPLAY WEAK` 并进入 Rework 审核；这不是自动 CUT，但 Gate B 不能在没有设计者和审核者明确记录接受理由与补救方案时通过。SpawnOnly 若没有 目标 对抗，标 N/A 并说明它如何避免伪装成任务事件。

### 3.6 成功 / 失败 与世界影响

成功/失败不能只改变任务文字、积分或广播。至少一项结果改变回合中的设施状态、目标实体、角色状态、污染、路线、Warhead、门、Generator、后续事件资格、阵营控制、可用资源、撤离状态、异常物归属或回合信息。写出结果发生前后分别是什么，以及哪个参与者能确认改变。

若事件结束后真实局势几乎不变，标 `WORLD IMPACT WEAK`。成功/失败只是 outcome 的标签，不能代替具体后果。已经发生的原版不可逆事实不能在文档中假定可以复原。

## 4. SL、设定 与 玩法 Anchors

### 4.1 SCP:SL 锚点

列出事件实际依赖的 SCP:SL 对象、玩家身份和局势，例如 SCP 角色、049-2、Door、Generator、Warhead、Decontamination、Escape、Room、Workstation、Intercom、Pickup、Keycard、Surface、HCZ、EZ、LCZ、Respawn、Spectator、CASSIE。对每个核心锚点标明：

- `NATIVE SL FACT`：当前回合真实存在、由游戏/上游快照产生的对象或事实；
- `PLUGIN REPRESENTATION`：插件用真实可感知对象/反馈承载的任务规则；
- `CUSTOM FICTION`：项目新增的异常、组织事实或故事内容。

自创内容可以合理扩展游戏，但必须说明玩家如何看见、听见、拾取、进入、操作、遭受影响或明确观察到它。若核心现象只有后台变量/抽象百分比，标 `CUSTOM PHENOMENON VISIBILITY = FAIL`。

主要依赖插件抽象节点、能量、稳定指数或不可操作“终端”，且与自然 SL 回合对象几乎无关时，降低 与 SCP:SL 的契合度 并说明替换成原版对象的可行性。插件生成物只有在玩家可感知、可交互且有清楚反馈时才算可用的 玩法 Anchor。

### 4.2 设定 Anchors 与 使命身份

涉及 MTF、GOI、Foundation unit 或 SCP 组织时，分别记录：

- `Source-derived`：可追溯到原著来源的组织职责/描述；
- `项目设定改编`：为了 Site-02/SCP:SL 回合而作的项目改编；
- `Original Fiction`：本项目新增的故事、目标、设备、能力或人物。

装备、人数、流程、武器与特殊能力如果是项目设计，必须标 `项目设定改编` 或 `Original Fiction`，不能写成原著固定设定。未核来源先写 `NOT RESEARCHED`；不得凭记忆扩写原著事实。若事件任务与该单位主要原著职责联系不明显，标 `LORE FIT RISK`，留到 研究门槛 核实。

**使命身份 Test：** 为什么必须是这个单位？如果把组织名替换成 Epsilon-11，而部署原因、任务、玩家流程、机制和结局仍完全成立，标 `MISSION IDENTITY WEAK`，后续进入 MTF 使命身份 矩阵。不要为了身份标签硬造能力。

大量 MTF/GOI 可以使用同一底层 目标 Framework、相似装备或共享 API。这本身不是重复。审核比较部署原因、使命原则、玩家流程、标志性机制 与成败意义；这些全部相同才构成身份换皮风险。先确认 回合 Situation，再由 任务要求 匹配最合适的单位。

不涉及任何组织/原著职责的 System Incident，设定契合度 与 使命身份 填 `N/A` 并说明，不为了评分强加 SCP lore。

### 4.3 主要玩法动词

每张事件选择一个能概括玩家核心行动的 `Primary 玩法 Verb`，最多三个 次要玩法动词。分类词可用稳定英文，正文用中文解释。可选词包括：

`Sweep, Contain, Cleanse, Investigate, Identify, Recover, Transport, Escort, Capture, Defend, Hold, Sabotage, Repair, Restore, Secure, Interdict, Deceive, Evacuate, Observe, Track, Extract, Disable, Intercept`。

动词要对应实际 玩家行动。若写 `Investigate`，必须说明观察/拾取/操作什么证据并如何获得结论；写 `Contain`，必须说明阻止什么目标、用什么对象、完成后有什么状态改变。

### 4.4 标志性机制 与相似性

每个专业单位/事件尝试定义一个有身份依据的 `标志性机制`。可以是已有 SL/M07/共享系统的特殊用法，不要求新写系统。若没有合理且有趣的机制，填写 `NONE / NEEDS DESIGN`，不得硬造荒唐技能。

为每张事件选择适用的 `Similarity Tags`，例如：`Combat, Search, Investigate, Transport, Escort, Hold, Facility, Information, Stealth, Deception, Sabotage, Cleanse, Capture, Escape, Recovery, SystemControl`。

`Novelty` 衡量它在 Emergency 事件 内是否有独立体验；相似性 Tags 用于发现重复，标签重合本身不等于抄袭或应删除。比较对象时逐项检查 主要玩法动词、流程、目标对象、反制与结局；这些大部分一致时必须进入 `Similarity Review`，决定保留、共享框架、重做或合并。

## 5. 评分与风险

四项评分彼此独立，不能求和掩盖硬伤。每项写分数、两三句证据和最主要的失分点；0–5 使用本节定义。设定契合度 对不涉及 设定 的事件填 N/A。

### 与 SCP:SL 的契合度

| 分数 | 依据 |
|---:|---|
| 5 | 几乎全部建立在真实 SL 机制与自然回合状态上 |
| 4 | 主体自然，只有少量插件扩展 |
| 3 | 真实 SL 机制与人工任务结构各占明显部分 |
| 2 | 依赖大量插件虚构对象 |
| 1 | 几乎与真实 SL 回合无关 |
| 0 | 换成其他 FPS 也完全成立，缺乏 SL 锚点 |

### 设定契合度

| 分数 | 依据 |
|---:|---|
| 5 | 有证据支持单位职责和事件高度吻合 |
| 4 | 有合理 Site-02 游戏化适配 |
| 3 | 能解释，但需要明显 项目改编 |
| 2 | 职责联系较弱，需重新论证 |
| 1 | 基本只借用了单位名称 |
| 0 | 明显违背经核实的来源定位 |

### 玩法 Value

| 分数 | 依据 |
|---:|---|
| 5 | 目标清晰、互动丰富、有决策和反制，结果改变回合 |
| 4 | 有明显独特玩法，只有少量常规任务结构 |
| 3 | 可玩，主要流程成立但较常规 |
| 2 | 重复、静态或主要依赖击杀 |
| 1 | 几乎只是换皮增援 |
| 0 | 没有玩家可执行的玩法 |

### 新颖度

| 分数 | 依据 |
|---:|---|
| 5 | 在 Emergency 事件 内几乎独一无二 |
| 4 | 共享基础组件，但核心体验明显不同 |
| 3 | 与其他事件共享较多流程，仍有可识别差异 |
| 2 | 主要只是任务语境不同 |
| 1 | 明显换皮 |
| 0 | 没有独立存在价值，已有事件即可承载 |

### 准入与风险门槛

- Gate A 要求 与 SCP:SL 的契合度 ≥2。涉及组织时 设定契合度 ≤2 必须标 `LORE FIT RISK`，并在完成进一步论证/研究前退回；研究未完成不代表低分已解决。
- Gate B 要求 玩法 Value ≥3，5–10 分钟脑补测试通过，关键 玩家行动 与 信息流 齐全，成功/失败至少有一项真实 世界 影响。`COUNTERPLAY WEAK` 必须有明确审核者接受和补救依据才可带风险通过。
- 新颖度 ≤1 必须做 相似性 审查；低分不会单独自动 CUT，但在 审查 结论 前不能略过相似卡比较。
- `Stall Risk=HIGH` 必须给出 anti-stall rule，说明触发条件、时限/恢复路径、谁获得反馈、如何结束，且不靠无限延长回合。
- 评分和风险不能被 运行时 实现性抵消。若低于 Gate 阈值或风险没有处理，整体 Gate 不通过。

### 拖局风险

| 等级 | 判据 |
|---|---|
| LOW | 目标持续可见/可找，交互有明确时限或进度，失败出口清楚 |
| MEDIUM | 有丢失、等待、守点或追踪风险，但有具体恢复/结束路径 |
| HIGH | 目标永久丢失、追最后一名玩家、无限防守/长站点、连续枯燥互动、路线不明、任务物可无限藏匿、等待自然事件或阻止回合结束 |

高风险至少提供一种可执行的 anti-stall rule，例如到期公开线索、目标自动回收/替换、守点失败结算、局势变化后限时收尾或明确放弃/撤离分支。不能让失败路径无限挂起。

### 观察者价值

说明事件是否从 Spectator 选人、预计占用人数与时间、死亡后是否长时间无法回归、是否独占大量观察者、是否抢走或混淆 M02 主要 Wave 成员、事件数量如何影响其他死亡玩家等待。引用 M01/M02 既有事实，不自行计算或修改算法。高占用/长时间不可回归须给出参与上限、结束/释放条件或其他缓解设计；具体配额等待 事件 Design 与 M05 契约确定。

### 复杂度预算

| 等级 | 允许复杂度 | 设计审查 |
|---|---|---|
| `LIGHT` | 一次明确改变或简单刷新；少量既有对象；无复杂阶段 | 低频预算不应支撑不必要的子系统 |
| `STANDARD` | 一条完整 目标、清晰对手与一项核心机制 | 适合常规任务价值与节奏 |
| `COMPLEX` | 多阶段/分支/专属状态；需要更高可读性与完整回滚设计 | 任务价值、预计频率和测试预算须匹配 |
| `RARE` | 可明显改变正常规则的大型/特殊场景 | 必须符合下节 Rare Scenario 标准；不得每局出现 |

复杂度预算 衡量内容/状态/分支数量，不代表 EventResponseLevel、生产优先级或完成度。复杂度必须与出现频率、任务价值、世界观重要性及 Spectator 成本匹配；能共用 运行时 framework 时优先复用。

### Rare Scenario

Rare Scenario 必须低频、有强且可说明的前置条件、明显区别于常规回合、玩家容易识别其重要性，并能证明额外复杂度的必要性。其前置事实、触发上限、失败和清理仍需明确；“Rare”不能成为绕开 RoundEnd、M05、资源所有者 或测试的理由。本规范不预先认定任何现有/未来事件一定属于 Rare。

外部调研方法、来源/证据分级和 研究档案 以 [EVENT_RESEARCH_PROTOCOL](../../research/RESEARCH_PROTOCOL.md) 为准；本规范定义设计标准，二者不重复维护。

## 6. 研究 证据 与研究问题

Gate C 之前，每份设计都留存以下字段。当前尚未开展的调研统一写 `NOT RESEARCHED`，不得用常识、搜索摘要或未核证的记忆伪造结论。

| 证据 Field | 必填记录 |
|---|---|
| SL Official 证据 | 官方游戏规则/对象/API依据、版本或链接；分清玩法事实与实现事实 |
| 设定 证据 | 原著页面/段落、来源、日期；引用范围支撑哪项职责判断 |
| 社区 证据 | 社区实际玩法/评价来源、样本与日期；玩家喜恶不得从单个帖子泛化 |
| 服务器 先例 | 服务器、插件/模式、版本与具体先例；先例不等于普遍有效 |
| 已知 失败模式 | 拖局、信息不清、目标丢失、恶意利用、性能或公平性失败及出处 |
| Design 经验 | 证据对当前流程、反制、频率或 SL/设定契合度 的具体影响 |
| 置信度 | HIGH / MEDIUM / LOW，并说明样本范围与不确定性 |

调研必须围绕问题，不做泛泛组织介绍：

- 这个事件放进 SL 当前回合节奏是否合理？有没有更自然的原版对象？
- 类似玩法被社区/服务器怎样实现，玩家喜欢或反感什么？证据覆盖哪些服务器/玩家？
- 是否容易拖局、逼玩家长时间站点、隐藏任务物或延长 Spectator 等待？
- 任务目标和提示是否清楚？失败模式与反制在真实服如何出现？
- 该 MTF/GOI 的原著职责是否匹配，来源对具体主张提供了什么证据？
- 项目改编 是否过度？有无更贴近 SL 的现有机制？
- 是否存在已知无聊、失衡、易滥用或维护成本过高的做法？

研究 发现冲突时，记录来源差异、版本和置信度；不能挑选单一先例冒充共识。未完成相关领域研究则保持 `RESEARCH REQUIRED`。

## 7. Gate 与 审查 结论

Gate 按顺序推进。前一个 Gate 未通过时不进入后一个 Gate 的正式准入；修订后重跑受影响的 Gate。

| Gate | 检查 | 通过产物 |
|---|---|---|
| **A — Concept Fit** | 回合 Situation 先于派遣；SL/设定 Anchors 与评分有证据；MTF 使命身份 测试；没有为使用单位反向造任务 | 事件值得在本项目保留为候选；LORE/IDENTITY 风险已明确安排 |
| **B — 玩法** | 完整 玩家 Flow、5–10 分钟测试、具体动作/信息流/反制、分支、真实成败结果、Stall/Spectator/复杂度 风险 | 状态可到 `GAMEPLAY COMPLETE`；没有参数填空替代玩法 |
| **C — 研究** | SL 官方、适用的原著、社区与服务器证据；已知 失败模式、经验、置信度；无未经证明的 lore 声明 | `DESIGN REVIEWED`；证据不足处保留风险，不假称调研完成 |
| **D — 运行时** | 当前 M05 字段和 AND 语义、事实提供器 状态、M07/Shared HUD/Badge/WorldEffect 公共契约、资源/参与者 owner、API、rollback、cleanup、测试与 live 验证边界 | `RUNTIME SPEC READY`；通过正式准入审核后才可 `PRODUCTION READY` |

Gate D 不重新设计玩法。发现 API/字段不能表达需求时，回到设计决策或明确 PENDING/BLOCKED；不得在 事件包 中另算 M01–M05 的事实，也不得默默改变 OR 为 AND。

每份审查记录使用一个 `Design Review Verdict`：

| 结论 | 含义 |
|---|---|
| `KEEP` | 核心身份和玩法成立，按已审阅设计保留 |
| `REWORK` | 身份可保留，流程、机制、信息或结果需要重做 |
| `MERGE_FRAMEWORK` | 身份保留，但底层流程应与其他事件共享框架；需说明各自玩家体验为何仍不同 |
| `RARE` | 只适合作为低频特殊场景，并通过 Rare Scenario 标准 |
| `CUT` | 缺乏 SL 联系、适用的原著联系或玩家玩法价值，且没有可接受的重做方向 |
| `PENDING` | 证据或审核缺失，尚不能裁决 |

结论 是内容审查结果，不是 M05 `Category`、`Source`、`ProductionReady` 或代码注册标志。多个 结论 都需附理由和审查人/日期；本规范不对现行 45 张卡作结论。

## 8. 运行时规格 分层模板

只有 玩法设计 通过 Gate A–C 后才填此部分。它解释“如何实现已批准的玩法”，不重复完整玩家故事。

```text
Runtime Status: RUNTIME SPEC READY | PENDING | BLOCKED
玩法 Design reference / revision:
Design Review Verdict / reviewer / date:

Director Header:
  EventId:
  DisplayName:
  Category: Support | NonSupport | PENDING DESIGN
  Source: Foundation | Chaos | Goi | ProfessionalCrisisResponse | Internal | PENDING DESIGN
  RequiredResponseLevel: L0..L5 | PENDING DESIGN
  RequiredCrisisTags: [] # 当前为 AND；Alternative Eligibility 单独列出
  IsEnabled:
  Priority:
  Weight:
  RequiresUndergroundFacility:
PopulationProfiles E/D/C/B/A:
  TargetPersonnel:
  MinimumPersonnel:
  AllowDownscale:
  CompositionProfileId:
  LoadoutProfileId:
Eligibility and Alternative Conditions:
Additional Facts / Provider / owner / RoundId / validity:
Spawn / SL anchors / role handoff:
Player presentation / 共用 HUD / Badge contract:
Relation / Resource / Participant ownership:
Required / Optional effects and failure behavior:
成功 / 失败 mapping to real world state:
Cleanup / rollback / irreversible effects:
API / version constraints / server verification:
Automated tests / RuntimeHarness / live validation:
Known risks / unresolved contract:
```

字段名必须符合当前 [EVENT_PACK_DEVELOPMENT](EVENT_PACK_DEVELOPMENT.md) 和代码。RequiredCrisisTags 当前是 AND；未知 Provider、AnyOf、专属 Badge、Tutorial RoundEnd 或资源写入能力必须标 Pending，不能用看似完整的空值注册。测试分别说明纯逻辑、正式 server-reference build、RuntimeHarness 与真人服结果。

### Generic Example（结构示意，不是新增事件）

- **玩法设计 记录**：不要只写“调查异常终端”。写清参与者如何获知线索、找到具体地点、取得可识别的任务物、将其放入明确的交互对象、保持交互多久、什么动作会中断、对手怎样抢夺/锁门、成功或失败改变了哪个真实对象，以及结束后参与者和目标处于什么状态。若这些答案未知，保留 `DRAFT`。
- **运行时规格 映射**：上述“任务物/交互对象/中断”要再映射到具体 Pickup、Workstation/事件对象、事件或计时器、事实提供器、ResourceKey、必需/可选 失败处理、清理与测试。若目标物身份、权限或可用 API 未知，标 `PENDING_PROVIDER`/`BLOCKED`；不能因为已有 `Timer=60` 或 `RequiredCrisisTags=[SYS]` 就认为设计完整。

该示例只演示两层的信息差异，不定义可注册 EventId、任务背景、装备、Director 数值或完整新事件。

## 9. 规范维护

事件 Design Rules 只定义设计审查标准。现行 45 张事件的玩家流程由 [EVENT_DESIGN](../catalog/EVENT_DESIGN.md) 管理，逐卡运行时映射由 [EVENT_TECHNICAL_SPEC](../catalog/EVENT_TECHNICAL_SPEC.md) 管理；运行接线、owner 与公共架构由 [EVENT_PACK_DEVELOPMENT](EVENT_PACK_DEVELOPMENT.md)、[ARCHITECTURE](../../current/ARCHITECTURE.md) 和 [RUNTIME_CONTRACTS](../../current/RUNTIME_CONTRACTS.md) 管理。更新规范不得暗中改动既有事件玩法或生产代码。
