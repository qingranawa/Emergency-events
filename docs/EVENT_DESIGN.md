# 紧急事件插件事件设计稿

> 设计状态：RX 式事件内容规格，面向后续 Event Pack 实现。
>
> 本文允许事件拥有独立的刷新、目标、系统和胜利条件。设计稿完成不代表事件已经注册或通过实服验证；当前代码中已经接入的正式 Event Pack 仍以仓库现行契约为准。

## 0. 总设计：把事件做成可以插入回合的场景

Emergency Events 参考 Gmod RXSEND Breach 的多阵营结构，也吸收 SCP: 5K 的调查、突袭、阶段目标、随机房间、团队续命和撤离玩法。

一个事件最少做三件事：

1. 找出一批可以参加事件的玩家。
2. 把他们以事件指定的身份刷新到明确地点。
3. 给他们应用这次事件的装备、物品、状态效果、阵营关系和攻击关系。

这只是事件的入口。事件后面可以继续拥有自己的内容：

- 只有刷新动作的轻量事件；
- 需要完成目标的行动事件；
- 会改变地图或回合规则的系统事件；
- 有多阶段、分支、团队复活和阵营胜利的完整事件。

事件不需要在逻辑上假扮成原版 MTF 或 Chaos 增援。它可以借用原版的出生点、角色和物品，也可以用 Tutorial 承载自定义人员，再由插件把参与者送到指定地点。

### 0.1 每个事件的基础字段

| 字段 | 说明 |
|---|---|
| Event ID | 稳定、唯一的事件标识 |
| 事件名称 | 玩家看到的名称 |
| 事件类型 | SpawnOnly、Objective、System 或 Chain |
| 刷新条件 | 人口、D-LRC、Crisis、回合时间、目标存在情况或人工调用 |
| 刷新地点 | MTF、Chaos、Surface、Tutorial Tower、指定房间或安全点 |
| 刷新主体 | MTF、GOI、UIU、SCP 相关参与者或系统对象 |
| 刷新人数 | 固定数量或人口档位表 |
| 角色承载 | 原版角色、Tutorial 或其他自定义角色 |
| 装备 | 枪械、弹药、钥匙卡、护甲、药品、SCP 物品和特殊武器 |
| 阵营关系 | 对各原版和自定义阵营的初始关系 |
| 攻击关系 | 允许伤害、禁止伤害、目标标记或阶段关系 |
| 广播 | CASSIE 语音、字幕、随机呼号和广播时机 |
| 行动目标 | 参与者需要完成的目标，可为空 |
| 自定义系统 | 计时器、区域、物品、阶段、能力或复活，可为空 |
| 胜利条件 | 事件内部成功/失败条件，可为空 |
| 清理 | 取消、回合结束、插件禁用和启动失败的清理方案 |

### 0.2 三种事件规模

#### 刷新型事件

事件完成刷新、传送、装备和广播后就结束事件流程。玩家仍然留在回合里，按照事件给出的阵营关系继续游戏。

适合：

- 普通 Epsilon-11；
- 普通 QRT；
- 普通混沌突击；
- 只提供火力的基金会或 GOI 支援。

#### 目标型事件

事件刷新后继续监听少量明确目标。目标必须来自真实的玩家、角色、房间、物品、门、发电机、核弹、逃脱或计时器状态。

适合：

- GOC 核弹行动；
- UIU 调查；
- Beta-7 生物危机；
- Alpha-4 异常物运输回收；
- Psi-7 修复。

#### 系统型或链式事件

事件本身拥有多个阶段、地图状态或规则变化。它可以衍生后续事件，也可以形成自己的阵营胜利。

适合：

- 猩红之子仪式；
- GOC 奇术攻击；
- UIU 生物混合体突袭；
- 随机房间行动；
- 黑障扩散；
- 空间裂隙。

### 0.3 刷新流程与事件运行分开

简单事件：

~~~text
选择事件
→ 选择参与者
→ 传送到刷新地点
→ 设置角色和装备
→ 设置阵营关系
→ 播放广播
→ 刷新完成，事件流程结束
~~~

复杂事件：

~~~text
选择事件
→ 选择参与者
→ 传送到刷新地点
→ 设置角色和装备
→ 建立事件系统
→ 播放广播
→ 监听目标、阶段和胜负
→ 事件完成或失败
→ 清理事件系统
~~~

事件流程结束只表示 Director 不再占用这次调度位置。参与者仍然继续留在回合里。事件运行状态只有在确实存在持续目标、特殊关系、阶段、计时器或胜负条件时才保留。

### 0.4 内容优先原则

D-LRC、Crisis、FDI 和 Event Director 的作用是帮助事件找到合适的出现时机。它们不应决定所有事件必须拥有怎样的内容。

当前阶段优先顺序：

~~~text
事件刷新地点
→ 刷新主体和人数
→ 装备与物品
→ 阵营关系与攻击关系
→ 广播
→ 玩家行动目标
→ 必要的自定义系统
→ 必要的胜利条件
→ 评估系统接入
~~~

简单事件可以使用简单条件。只有确实依赖战局状态的事件，才增加 D-LRC、Crisis、FDI 或 Director 的细分条件。

### 0.5 条件写法约定

- `L0–L5` 只表示 `EventResponseLevel`，也就是事件对 D-LRC 最低响应等级的要求，不是 Crisis 的严重程度。
- `BIO`、`SYS`、`CON`、`SEC`、`GOI`、`WAR`、`END` 表示 Crisis Tag；同一行写多个标签时，默认是全部同时成立。
- `E/D/C/B/A` 表示回合开始时锁定的人口档位；事件启动前只按 `TargetPersonnel`、`MinimumPersonnel` 和实际 Spectator 数量重算可刷人数，不临时切换人口档位。
- `刷新条件` 由 Event Director 判断；Event Pack 在真正启动前必须重新验证条件，失败就回滚，不消费事件成本或专业响应。

### 0.6 人口档位与事件预算

当前 Round Core 使用回合开始人数锁定人口档位。事件表中的五档编制以此为基准：

| 档位 | 回合开始人数 | 原版开局编制概览 | 事件设计含义 |
|---|---:|---|---|
| E | 16–19 | SCP 3、设施警卫2、混沌2、D级6–8、科研人员3–4 | 只允许小型事件；每个参与者都必须对目标有贡献 |
| D | 20–25 | SCP 4、设施警卫3、混沌3、D级7–10、科研人员3–5 | 可以形成2–4人的完整小队 |
| C | 26–31 | SCP 4–5、设施警卫4、混沌4、D级9–12、科研人员5–6 | 允许加入一名指挥、支援或目标专家 |
| B | 32–37 | SCP 5–6、设施警卫5、混沌5、D级11–14、科研人员6–7 | 可以形成双组协同或一支复杂目标小队 |
| A | 38–45 | SCP 6–7、设施警卫6、混沌6、D级13–17、科研人员7–9 | 才允许大型链式事件和多角色编制 |

每张参与者事件卡必须有自己的“人口编制与装备”表。表中人数是该档位的 `TargetPersonnel`，并同时写明职业组成和装备；事件启动时再与实际可用 Spectator 数量取小值，但不得低于该事件的最低人数。系统事件不刷新玩家，必须明确写出“无人员、无装备”。

装备平衡遵循三个约束：E/D 档不同时发放多件高威胁特殊武器；C 档最多配置一件改变战局的特殊武器；B/A 档才允许两件或以上特殊武器，但必须绑定目标、弹药、冷却或撤离条件。任何一张事件卡都不能因为人口档位变大而只增加血量，必须说明新增人数承担的岗位和装备。

### 0.7 设计稿与源码边界

本稿已经把事件内容整理成可以交给 Event Pack 开发的规格，但不把规格冒充成已完成的代码。当前仓库已有 Event Director、Crisis、D-LRC、FDI 和回合生命周期框架；生产 Event Pack 仍未注册。表中的 `P0/P1/P2/P3` 是实现优先级，不是完成状态。后续开发必须把每张事件卡的条件、人数、地点、装备、关系、目标和清理逐项接入，并分别完成自动化、隔离服和真人回合验证。

### 0.8 玩家说明与实际承载物

事件卡先写给玩家和策划看，再写给开发者看。正文使用社区常见的中文叫法；第一次出现时在后面补英文，方便和游戏、插件文档对照。`Event ID`、`ItemType`、角色 ID 和 API 名称属于实现标识，继续保留原文。

“节点”“终端”“锚点”“核心”“证据包”可以作为剧情里的名字，但它们不能只停留在概念上。只要它是事件的任务目标，默认就要绑定成一件运行时生成的可拾取物品。插件可以拿原版物品做替身，再给它换名字、改尺寸、改颜色和附加效果；这和用一个放大的硬币（Coin）代替 SCP-035 面具是同一种做法。发电机、门和灯光只在事件本来就处理设施状态时直接使用，不拿它们冒充一个不存在的“终端”。

常用承载方式如下：

| 剧情叫法 | 实际承载物 | 玩家看到或操作的东西 | 插件负责的部分 |
|---|---|---|---|
| 节点终端、异常核心 | 放大的硬币（Coin）或自定义物品 | 房间里的一件可以拾取、丢下和争夺的物品 | 改名、外观、大小、进度和特殊效果 |
| 奇术节点、现实锚点 | SCP-244-A/B（雾罐） | 指定房间里的罐体 | 记录它属于哪个事件、是否被搬走、两件物品之间的状态 |
| 生物样本、资料、证据 | SCP-1507 录音带、钥匙卡或自定义物品 | 可以被某个玩家带走的实体 | 拾取、掉落、交接、摧毁和携带者死亡后的处理 |
| 网络终端 | 放大的硬币（Coin）或自定义物品 | 一件可以拿在手里的“网络模块” | 拾取、携带、交接和使用时改变指定的广播台或改枪台状态 |
| 工程节点 | 发电机（Generator）或具体的门（Door） | 玩家能走到并操作的门、发电机 | 记录临时故障、修复进度和恢复前的状态快照 |
| 核武器目标 | 地下核弹控制杆、地表核弹控制室和核弹状态 | 玩家实际拉动的控制杆或核弹控制流程 | 监听核弹启动、停止、锁定和爆炸 |
| 人形目标 | 具体玩家、教程角色（Tutorial）或 SCP-049-2 | 一个能移动、受伤、死亡和逃脱的目标 | 临时身份、敌友关系、护送状态和胜负判定 |
| 区域目标 | 具体房间、走廊、门前区域或地表撤离区 | 玩家能进入或守住的地图位置 | 判断玩家是否在场、人数是否足够和计时是否完成 |
| 无形目标 | 教程角色玩家或插件生成的可追踪物品 | 目标在暴露前不可见，暴露后能被看到或攻击 | 隐藏、暴露窗口、可伤害状态和追踪效果 |

如果没有合适的原版物品，才使用插件生成物。它仍然必须有一个原版 ItemType 作为底层可拾取物，或者由 Custom Item 明确指定承载物；插件只负责改显示名、尺寸、颜色和效果，不要求修改 Unity 地图。插件生成物必须写明底层物品、显示名称、模型或尺寸、拾取/丢弃方式、谁能操作、被破坏后的结果和回合结束时的清理方式。没有这些说明的“节点”只算设计想法，还不能进入实现清单。

运行时实现优先使用 EXILED 的 `Pickup.CreateAndSpawn(ItemType, Vector3, ...)` 生成地上的物品，再按需要设置 `Pickup.Scale`；如果需要统一管理名称和效果，则使用 Custom Item（自定义物品）并指定一个底层 ItemType。插件监听物品拾取、丢弃、使用、携带者死亡和物品被销毁等状态，就可以实现“抢走终端”“把样本带走”“把面具交给别人”等玩法。相关接口：[EXILED Pickup API](https://exmod-team.github.io/EXILED/api/Exiled.API.Features.Pickups.Pickup.html)、[EXILED CustomItem API](https://exmod-team.github.io/EXILED/api/Exiled.CustomItems.API.Features.CustomItem.html)。

## 1. 运行时设计

### 1.1 参与者选择

默认从在线 Spectator 中选择参与者：

1. 过滤在线且仍为 Spectator 的玩家；
2. 检查 MinimumPersonnel 和 TargetPersonnel；
3. 保存玩家原始角色、位置、物品和称号；
4. 设置为 Tutorial 或事件指定的承载角色；
5. 传送到事件 SpawnLocation；
6. 清空并应用事件装备；
7. 设置事件 Badge 和关系；
8. 播放一次事件广播。

如果角色转换、装备添加或传送失败，整次事件回滚，不留下半套装备或错误角色。

### 1.2 刷新地点

| 地点 ID | 位置 | 用途 |
|---|---|---|
| MTF_SURFACE | 地表 MTF 出生区域 | 基金会 MTF、QRT |
| CHAOS_SURFACE | 地表 Chaos 出生区域 | 混沌事件 |
| GATE_A_SURFACE | Gate A 地表一侧 | 外部组织进入、UIU、蛇之手 |
| GATE_B_SURFACE | Gate B 地表一侧 | GOC、样本回收、外部撤离 |
| TUTORIAL_TOWER | 地表 Tutorial Tower | Tutorial 承载的自定义组织 |
| HCZ_NUKE | HCZ 阿尔法弹头井 | 核弹、地下渗透、破坏事件 |
| SURFACE_NUKE | 地表核弹控制室 | 核弹启动、核弹拦截 |
| HCZ_049 | SCP-049 收容区域 | 生物危机和样本事件 |
| HCZ_096 | SCP-096 收容区域 | 视觉危机 |
| HCZ_106 | SCP-106 收容区域 | 仪式和 SCP 救援 |
| EZ_INTERCOM | Entrance Zone Intercom 区域 | QRT、Gamma-5、修复事件 |
| ESCAPE_SURFACE | 地表逃生区域 | 护送、救援、样本撤离 |
| RANDOM_SAFE_ROOMS | 配置好的安全房间集合 | 清扫、随机房间、侦察 |

刷新位置不能进入墙体、深坑、净化区域、核弹爆炸地下区或不可达的封闭空间。若指定房间不存在，使用该事件配置的安全后备点。

### 1.3 自定义阵营

Tutorial 没有 Foundation、Chaos、GOI 或 SCP 的原版敌友关系。事件必须保存事件参与者集合，并通过关系矩阵处理伤害：

| 关系 | 行为 |
|---|---|
| FRIENDLY | 阻止双方伤害 |
| HOSTILE | 允许正常伤害 |
| NEUTRAL | 初始不互相伤害，受到攻击后转敌对 |
| SELECTIVE | 只有指定目标或 Badge 可以被攻击 |
| SCRIPTED | 根据事件阶段改变 |

伤害关系应在 Hurting/Hurt 事件中处理。角色死亡应在 Died 事件中记录。玩家切换角色、离开、进入观察者或逃脱时要更新事件成员状态。

### 1.4 事件系统模块

后续 Event Pack 可以按需要复用：

| 模块 | 功能 |
|---|---|
| SpawnCoordinator | 选择玩家、转换角色、传送和回滚 |
| LoadoutService | 清理背包、发放装备、应用效果和恢复 |
| RelationMatrix | 初始与动态敌我关系 |
| AreaTrigger | 房间、区域、半径和玩家进出检测 |
| InteractionObjective | 终端、发电机、门、Workstation 和交互进度 |
| ItemObjective | 物品拾取、放置、掉落、归属和摧毁 |
| WarheadAdapter | 核弹杆、启动、取消、锁定和爆炸 |
| EscapeAdapter | Escaping、Escaped、地表撤离和自定义撤离 |
| StageController | 阶段推进、分支和一次性触发 |
| TimerService | 阶段计时、冷却和超时 |
| OutcomeService | 事件成功、失败、奖励和后续事件 |
| CleanupService | 回合结束、插件禁用和事件取消的统一清理 |

### 1.5 真实机制边界

优先使用：

- Player 角色、生命值、死亡和击杀；
- Player.Position 和 Room；
- Door、Generator、Workstation 和 Intercom；
- Keycard、Firearm、Armor、治疗物品和 SCP 物品；
- SCP-049、SCP-049-2、SCP-096、SCP-173 等真实角色；
- Alpha Warhead、Decontamination、Escape 和 Respawn；
- CASSIE 和 Player.ShowHint；
- EXILED 的 Player、Warhead、Door、Item 和交互事件。

以下内容必须明确写成插件系统，不能冒充原版状态：

- O5 指挥权限实体；
- 证据调查完成；
- 仪式核心和魔法结界；
- 全设施统一撤离状态；
- 自定义传送门；
- 自定义复活；
- 事件专属感染、污染和任务进度；
- 新武器、新模型和新 NPC。

### 1.6 连锁事件

一个事件可以触发另一个事件，但必须绑定来源和冷却：

~~~text
Assessment 达到高危
→ GOC Containment Team

Assessment 达到失控
→ GOC High Noble Phantom / Aether Storm

UIU Investigation 完成
→ UIU Biohybrid Raid

Generator Cascade 失败
→ Facility Blackout

Scarlet King Ritual 建立节点
→ GOC Thaumaturgic Strike

Random Chambers 完成
→ 事件奖励或下一组随机目标
~~~

后续事件不能因为“上一个事件刷新过”就自动合法，仍要重新检查回合、人口、设施状态和可用参与者。

## 2. 装备与广播

### 2.1 常用装备模板

| 模板 | 配置 |
|---|---|
| MTF_STANDARD | MTF-E11-SR、MTF Operative Keycard、Combat Armor、急救包、Radio |
| MTF_COMMAND | FR-MG-0 或 MTF-E11-SR、MTF Captain/O5 Keycard、Combat/Heavy Armor、急救包、肾上腺素 |
| MTF_CBRN | MTF-E11-SR、MTF Captain Keycard、Combat Armor、急救包×2、肾上腺素，可选 SCP-1853 |
| MTF_VISUAL | MTF-E11-SR、Containment Access Keycard、Combat Armor、SCP-1344；永久视觉效果由插件维护，不发放额外治疗物品 |
| CHAOS_ASSAULT | AK、Logicer 或 Shotgun、Chaos Insurgency Access Device、Combat/Heavy Armor、急救包、SCP-1853 |
| GOI_OPERATION | MTF-E11-SR 或 FR-MG-0、Chaos Insurgency Access Device、Combat Armor、Radio、肾上腺素 |
| UIU_OPERATION | MTF-E11-SR、MTF Captain Keycard、Combat Armor、Flashbang、Radio、手电筒 |
| SCARLET_RITUAL | MTF-E11-SR/AK、SCP-244-A、SCP-1853、Radio、手提灯；仪式强化由插件实现，不发放消耗品替代物 |

### 2.1.1 游戏物品 ID 对照表

下表按当前项目使用的 EXILED 9.14.2 依赖和公开 EXILED/NW Documentation 整理。代码中调用的是 `ItemType.X`，其中“数值 ID”是游戏枚举的当前数值；游戏更新可能改变数字，实际插件应优先使用调用名，并在目标服务器重新确认。

| 中文名称 | 数值 ID | 调用 ID 名 | 类别 |
|---|---:|---|---|
| 无物品 | -1 | `ItemType.None` | 空值 |
| 清洁工钥匙卡 | 0 | `ItemType.KeycardJanitor` | 钥匙卡 |
| 科研人员钥匙卡 | 1 | `ItemType.KeycardScientist` | 钥匙卡 |
| 科研主管钥匙卡 | 2 | `ItemType.KeycardResearchCoordinator` | 钥匙卡 |
| 区域主管钥匙卡 | 3 | `ItemType.KeycardZoneManager` | 钥匙卡 |
| 设施警卫钥匙卡 | 4 | `ItemType.KeycardGuard` | 钥匙卡 |
| MTF 列兵钥匙卡 | 5 | `ItemType.KeycardMTFPrivate` | 钥匙卡 |
| 收容工程师钥匙卡 | 6 | `ItemType.KeycardContainmentEngineer` | 钥匙卡 |
| MTF 特工钥匙卡 | 7 | `ItemType.KeycardMTFOperative` | 钥匙卡 |
| MTF 指挥官钥匙卡 | 8 | `ItemType.KeycardMTFCaptain` | 钥匙卡 |
| 设施主管钥匙卡 | 9 | `ItemType.KeycardFacilityManager` | 钥匙卡 |
| 混沌分裂者钥匙卡 | 10 | `ItemType.KeycardChaosInsurgency` | 钥匙卡 |
| O5 钥匙卡 | 11 | `ItemType.KeycardO5` | 钥匙卡 |
| 无线电 | 12 | `ItemType.Radio` | 通讯 |
| COM-15 手枪 | 13 | `ItemType.GunCOM15` | 枪械 |
| 急救包 | 14 | `ItemType.Medkit` | 医疗 |
| 手电筒 | 15 | `ItemType.Flashlight` | 工具 |
| Micro H.I.D. | 16 | `ItemType.MicroHID` | 特殊武器 |
| SCP-500 | 17 | `ItemType.SCP500` | SCP 物品 |
| SCP-207 | 18 | `ItemType.SCP207` | SCP 物品 |
| 12号霰弹 | 19 | `ItemType.Ammo12gauge` | 弹药 |
| MTF-E11-SR | 20 | `ItemType.GunE11SR` | 枪械 |
| Crossvec | 21 | `ItemType.GunCrossvec` | 枪械 |
| 5.56×45 弹药 | 22 | `ItemType.Ammo556x45` | 弹药 |
| FSP-9 | 23 | `ItemType.GunFSP9` | 枪械 |
| Logicer | 24 | `ItemType.GunLogicer` | 枪械 |
| 高爆手雷 | 25 | `ItemType.GrenadeHE` | 投掷物 |
| 闪光弹 | 26 | `ItemType.GrenadeFlash` | 投掷物 |
| .44口径弹药 | 27 | `ItemType.Ammo44cal` | 弹药 |
| 7.62×39 弹药 | 28 | `ItemType.Ammo762x39` | 弹药 |
| 9×19 弹药 | 29 | `ItemType.Ammo9x19` | 弹药 |
| COM-18 手枪 | 30 | `ItemType.GunCOM18` | 枪械 |
| SCP-018 | 31 | `ItemType.SCP018` | SCP 物品 |
| SCP-268 | 32 | `ItemType.SCP268` | SCP 物品 |
| 肾上腺素 | 33 | `ItemType.Adrenaline` | 医疗 |
| 止痛药 | 34 | `ItemType.Painkillers` | 医疗 |
| 硬币 | 35 | `ItemType.Coin` | 杂项 |
| 轻型护甲 | 36 | `ItemType.ArmorLight` | 护甲 |
| 战斗护甲 | 37 | `ItemType.ArmorCombat` | 护甲 |
| 重型护甲 | 38 | `ItemType.ArmorHeavy` | 护甲 |
| 左轮手枪 | 39 | `ItemType.GunRevolver` | 枪械 |
| AK 步枪 | 40 | `ItemType.GunAK` | 枪械 |
| 霰弹枪 | 41 | `ItemType.GunShotgun` | 枪械 |
| SCP-330 糖果碗 | 42 | `ItemType.SCP330` | SCP 物品 |
| SCP-2176 | 43 | `ItemType.SCP2176` | SCP 物品 |
| SCP-244-A | 44 | `ItemType.SCP244a` | SCP 物品 |
| SCP-244-B | 45 | `ItemType.SCP244b` | SCP 物品 |
| SCP-1853 | 46 | `ItemType.SCP1853` | SCP 物品 |
| 3-X 粒子裂解器 | 47 | `ItemType.ParticleDisruptor` | 特殊武器 |
| COM-45 手枪 | 48 | `ItemType.GunCom45` | 枪械 |
| SCP-1576 | 49 | `ItemType.SCP1576` | SCP 物品 |
| Jailbird 囚鸟 | 50 | `ItemType.Jailbird` | 特殊武器 |
| 反 SCP-207 | 51 | `ItemType.AntiSCP207` | 医疗 |
| FR-MG-0 | 52 | `ItemType.GunFRMG0` | 枪械 |
| A-7 | 53 | `ItemType.GunA7` | 枪械 |
| 手提灯 | 54 | `ItemType.Lantern` | 工具 |
| SCP-1344 | 55 | `ItemType.SCP1344` | SCP 物品 |
| 雪球 | 56 | `ItemType.Snowball` | 投掷物 |
| 煤炭 | 57 | `ItemType.Coal` | 杂项 |
| 特殊煤炭 | 58 | `ItemType.SpecialCoal` | 杂项 |
| SCP-1507 录音带 | 59 | `ItemType.SCP1507Tape` | SCP 物品 |
| 调试布娃娃移动器 | 60 | `ItemType.DebugRagdollMover` | 调试 |
| 地表通行证 | 61 | `ItemType.SurfaceAccessPass` | 通行物品 |
| SCP-127 | 62 | `ItemType.GunSCP127` | 枪械/SCP 物品 |
| 自定义特遣队钥匙卡 | 63 | `ItemType.KeycardCustomTaskForce` | 自定义钥匙卡 |
| 自定义 Site-02 钥匙卡 | 64 | `ItemType.KeycardCustomSite02` | 自定义钥匙卡 |
| 自定义管理钥匙卡 | 65 | `ItemType.KeycardCustomManagement` | 自定义钥匙卡 |
| 自定义金属箱钥匙卡 | 66 | `ItemType.KeycardCustomMetalCase` | 自定义钥匙卡 |
| 棉花糖物品 | 67 | `ItemType.MarshmallowItem` | 杂项 |
| SCP-1509 | 68 | `ItemType.SCP1509` | SCP 物品 |
| SCP-021-J | 69 | `ItemType.Scp021J` | SCP 物品 |

自定义武器、GOC 装甲、Sample、异常节点、事件徽章和任务终端不属于上表原版 `ItemType`；它们必须使用 Custom Item、Role 状态或 Plugin Object 单独注册，不能伪装成某个原版数值 ID。

### 2.2 CASSIE 规则

CASSIE 是预录词库系统。组织缩写使用分开的字母：

~~~text
G O C
F B I
C B R N
A R I
~~~

常用短语：

~~~text
MtfUnit
HasEntered
AllRemaining
AllSecured
NoSCPsLeft
~~~

随机呼号必须保存两个值：

~~~text
VoiceToken: NATO_E
DisplayCallsign: ECHO
~~~

语音使用 VoiceToken，字幕、Hint、日志和后续广播显示 DisplayCallsign。NATO_A 到 NATO_Z 的映射表保留在 NU-7 CBRN 事件中。

每次游戏更新后，在 RA 或 Localadmin 执行 cassiewords，以当前版本的词库为准。

公开查词参考：[C.A.S.S.I.E. - All Words](https://steamcommunity.com/sharedfiles/filedetails/?id=1577299753)。该页面只用于设计阶段核对；实际服务器以当前版本 `cassiewords` 输出为准。事件广播的字幕可以写完整中文和呼号，但 link 参数内只能放合法 CASSIE 词/短语、字母、数字、NATO 代号和已验证的控制指令。

## 2.3 职业娱乐角色包

本节是本项目的职业娱乐角色基线。角色包负责定义职业身份、血量、装备、技能和刷新条件；事件卡负责把角色或角色小队插入具体回合。角色名称是玩家看到的称号，内部实现必须使用稳定的 Profile ID，不能直接把显示名称当作唯一键。

### 2.3.1 角色实现约定

- 主动技能、被动技能、冷却、范围、持续时间和一次性机会都由插件维护。
- 能用 SCP:SL 原版物品表达的能力，优先使用真实物品；只在需要自定义数值、触发条件或持续效果时使用插件状态。
- 角色转换、装备发放和技能初始化必须作为一次原子刷新处理；失败时回滚角色、位置和物品。
- 技能状态要记录到角色实例，玩家死亡、掉线、切换角色、回合结束和插件禁用时统一清理。
- 两个角色可以显示相同编号，但内部 Profile ID 必须不同。当前职业包中两个 D-11424 分别使用 D_11424_VETERAN 和 D_11424_LUCKY。
- 背景介绍、角色称号和技能名称是表现层内容；胜负判定仍须绑定玩家、角色、物品、房间、门、交互、计时器或其他可读取状态。

### 2.3.2 D 级人员加强包

| Profile ID | 显示角色 | 刷新条件与数值 | 被动技能 | 主动技能 |
|---|---|---|---|---|
| D_9341_SURVIVOR | D-9341「幸存者」 | 开局职业池 | 100 HP；首次受到致命伤害时保留1 HP，并获得5秒、15%移速 | 「紧急逃生」冷却90秒：恢复25 HP，并在8秒内获得30%移速 |
| D_11424_VETERAN | D-11424「老兵」 | 开局职业池 | 120 HP；武器抗性15% | 「压制射击」冷却60秒：连续射击时获得持续5秒的 SCP-1853效果和15%移速，技能窗口持续8秒 |
| D_7294_MUSICIAN | D-7294「音乐家」 | 开局职业池 | 100 HP；永久 SCP-1853效果 | 「你滴，音乐家?」冷却90秒：10秒内获得25%移速，并提高威胁度与 SCP-1853效果 |
| D_00341_OBSERVER | D-00341「观察者」 | 开局职业池 | 80 HP；附近有钥匙卡或物品掉落时收到提示 | 「过载黑客」冷却75秒：强行打开一扇门，包括封锁门；自身进入10秒缓慢 |
| D_20384_EXPERIMENTER | D-20384「实验狂徒」 | 开局职业池 | 90 HP；首次使用 SCP 特殊物品时免疫其负面效果 | 「高风险试验」冷却120秒：消耗20 HP，随机生成一件 SCP 特殊物品 |
| D_11424_LUCKY | D-11424「倒霉幸运儿」 | 开局职业池 | 85 HP；受到攻击时有15%概率完全免伤 | 「背水一搏」冷却100秒：15秒内攻击伤害提高20%，但立即损失20 HP |
| D_2179_DISASTER_SURVIVOR | D-2179「灾难幸存者」 | 开局职业池 | 110 HP；设施进入紧急状态或播放对应 CASSIE 广播时获得10%移速 | 「绝境求生」冷却120秒：恢复15 HP，并在10秒内降低15%所受伤害 |
| D_217_INFECTED_CARRIER | D-217「感染载体」 | 开局职业池 | 95 HP；死亡时爆炸，对5米内目标造成500 HP伤害，附近死亡人类转化为 SCP-049-2 | 「感染觉醒」冷却90秒：10秒内攻击附带中毒，每秒2 HP，持续5秒 |

D 级职业的共同目标仍然是利用设施内路线逃生。职业技能只改变个人能力，不自动改变 D 级的基础阵营；护送、营救和撤离关系由对应事件卡决定。

### 2.3.3 科研人员加强包

#### 四天启

四天启职业每局随机选择一名，不与其他四天启同时出现。它们使用原版 Scientist 承载，并通过插件初始化技能。

| Profile ID | 显示角色 | 数值 | 被动技能 | 主动技能 |
|---|---|---:|---|---|
| SCIENTIST_BRIGHT | Dr. Bright | 200 HP | 「意识转移」：死亡后若15米内有人类，8秒后以50 HP附身该目标复活；每局最多2次 | 「异常研究」冷却120秒：随机获得一件 SCP 特殊物品，自身20秒内移速降低10% |
| SCIENTIST_CLEF | Dr. Clef | 200 HP | 「危险直觉」：SCP 接近时获得10秒 SCP-1344效果，冷却40秒 | 「影遁」冷却90秒：隐身8秒、移速提高15%；攻击或交互会立即解除 |
| SCIENTIST_KONDRAKI | Dr. Kondraki | 180 HP | 「混乱创造」：击杀敌人恢复10 HP，恢复上限150 HP | 「蝴蝶风暴」冷却100秒：释放幻影蝴蝶，使5米内敌人视野模糊6秒 |
| SCIENTIST_GEARS | Dr. Gears | 90 HP | 无额外被动 | 「机械重构」冷却75秒：修复一扇损坏或锁死的门，或立即恢复20护甲 |

#### 其他科研人员

| Profile ID | 显示角色 | 数值 | 被动技能 | 主动技能 |
|---|---|---:|---|---|
| SCIENTIST_ICEBERG | Dr. Iceberg「嘉豪」 | 95 HP | 「冷静推理」：识别到 SCP 时获得5秒 SCP-1344效果，冷却60秒 | 「冻结判断」冷却80秒：10秒内免疫心脏骤停，并获得10%移速 |
| SCIENTIST_LIGHT | Dr. Light「研究主管」 | 100 HP | 「权威调度」：10米内友方移速提高5%、门交互速度提高10% | 「紧急指令」冷却120秒：全体队友10秒内伤害提高10%、移速提高10%；「我能不能大声说话?」冷却120秒：获得广播麦30秒 |

#### Dr. Maynard

SCIENTIST_MAYNARD 只有在 SCP-079 存在时进入职业池。其初始角色为 Scientist、阵营为 SCP，75 HP，出生于机房，携带手枪和30发子弹。

- 开局随机获得一件 SCP 特殊物品。
- 「危险研究」：每击杀一个敌对目标，血量上限增加。D 级人员和博士 +2；设施警卫和 Tutorial +3；九尾狐列兵、混沌步枪手和征召兵 +5；九尾狐中士和混沌掠夺者 +6；九尾狐指挥官和混沌压制者 +8；最高300 HP。
- 「实验事件」冷却90秒：随机传送到一个 SCP 收容间；LCZ 净化后只能传送到 HCZ 随机 SCP 收容间。每次传送附带15秒隐身和贤者模式，期间不能攻击且不受伤害。
- 「研究成果」冷却60秒：消耗20 HP，随机获得 SCP-2176、SCP-018、SCP-268 或 SCP-1853；特殊角色不发放 SCP-500、糖果或 SCP-207。

Dr. Maynard 的 SCP 阵营关系、传送、继承和研究成果全部由独立事件实例维护，不直接改写普通 Scientist 的原版阵营。

### 2.3.4 SCP 加强包

| Profile ID | 显示角色 | 数值与刷新 | 被动技能 | 主动技能或特殊规则 |
|---|---|---|---|---|
| SCP_096_ENHANCED | SCP-096 加强 | 3200 HP | 「Face ID」：狂暴时移速提高13% | 保留原版目标、狂暴和攻击状态 |
| SCP_049_ENHANCED | SCP-049 加强 | 3700 HP | 「救死扶伤」：无限 SCP-1344效果 | 「瘟疫感染」冷却40秒：前方5米造成20 HP伤害并施加5秒缓慢；目标低于50 HP时立即转为 SCP-049-2 |
| SCP_939_53 | SCP-939-53 | 2700 HP | 静止3秒后下一次攻击额外造成15%伤害 | 「隐秘潜伏」冷却50秒：获得15秒 SCP-1344效果和 Fade 100%全隐身 |
| SCP_939_89 | SCP-939-89 | 3200 HP | 攻击命中后使目标移速降低10%，持续3秒 | 保留原版 SCP-939 的隐身、咆哮和移动机制 |
| SCP_939_101 | SCP-939-101「我复活了，牢大」 | 3000 HP | 脱战3秒后每2秒恢复5 HP；3米内造成0.5秒短暂眩晕；同区域有其他939时，全体移速提高10%、攻击提高3% | 「残肢突袭」冷却45秒：向前冲刺4米，对路径目标造成35 HP并短暂击退 |
| SCP_106_ENHANCED | SCP-106 加强 | 3200 HP | 「足力健老人鞋」：移速提高15%，精力消耗速度降低5% | 保留原版口袋维度、传送门和腐化机制 |
| SCP_079_ENHANCED | SCP-079 加强 | 初始等级2 | 「SCP都加强了我也要」：电力消耗降低5%，经验获取增加5；「基金会FVV」：4级后关灯不限次数且不消耗电力；「区域闸总」：5级后区域停电和封锁的电力消耗减半 | 由 SCP-079 原版电力、经验、等级、灯光和区域控制状态驱动 |
| SCP_173_ENHANCED | SCP-173 加强 | 5000 HP | 「视力疲劳」：眨眼冷却减少30%；「都有份」：每次攻击变为群体伤害，被掐死目标周围2米内玩家损失50 HP | 「我们都在努力的活着」：可以把门撞飞；群伤和门破坏由插件监听攻击与门状态实现 |
| SCP_049_2_ENHANCED | SCP-049-2 加强 | 全体700 HP | 「时代变了，人类」：出生自带无限子弹手枪且不可丢弃；「作战协同」：SCP-049释放 F 技能后，全体移速提高5%、伤害提高3% | 「立长立贤」：SCP-049 死亡时选择当前血量最高的049-2继承为普通049；下次继承时血量减半，最低250 HP |

SCP-939-53、SCP-939-89 和 SCP-939-101 是三个独立 Profile，不得用显示名称 SCP-939 覆盖彼此。SCP-049-2 的继承必须保存继承次数、当前候选和最低血量限制，回合结束时清除。

### 2.3.5 角色包与事件卡的关系

职业娱乐角色包可以作为开局职业、普通增援职业或事件小队职业使用。事件卡需要额外声明：

- 角色来自开局职业池、原版增援、在线 Spectator 还是既有玩家；
- 角色使用原版阵营还是 Tutorial 承载；
- 职业技能是否在该事件中开启；
- 该职业的目标、攻击关系和撤离方式；
- 技能效果丢失、角色死亡、玩家掉线和事件取消时的清理方式。

没有在本节列出的角色，可以作为事件名称或背景使用，但不能擅自继承另一个 Profile 的技能、数值或装备。

## 3. 事件总表

| Event ID | 名称 | 类型 | 规模 |
|---|---|---|---|
| GOI_FACILITY_ASSAULT | GOC 攻击组核弹行动 | Objective | GOC 小队 |
| GOI_GOC_ASSESSMENT | GOC 评估组侦察 | Objective/Chain | 评估小队 |
| GOI_GOC_THAMATURGIC_STRIKE | GOC 奇术攻击组 | System/Objective | 奇术小队 |
| GOI_UIU_INVESTIGATION | FBI 特异事故处调查行动 | Objective | UIU 小队 |
| GOI_CHAOS_ALPHA_ASSAULT | 混沌 Alpha 重型突击 | SpawnOnly/Objective | 重装小队 |
| GOI_CHAOS_SABOTAGE_CELL | 混沌破坏小组 | Objective | 破坏小组 |
| GOI_GRU_P_INTERVENTION | GRU-P 介入行动 | Objective | 合同小组 |
| GOI_SCARLET_KING_RITUAL | 猩红之子仪式 | System/Objective | 仪式小组 |
| GOI_SERPENTS_HAND_RESCUE | 蛇之手救援 | Objective/System | 救援小组 |
| GOI_GOC_BIO_RECOVERY | GOC 生物样本回收 | Objective | 回收小组 |
| CHAIN_UIU_BIOHYBRID_RAID | UIU 生物混合体突袭 | Chain | 突袭小组 |
| FOUNDATION_NU7_CBRN | NU-7 CBRN 代号小组 | SpawnOnly/Objective | CBRN 小组 |
| FOUNDATION_ALPHA1_COMMAND | Alpha-1 指挥安全行动 | Objective | 指挥小组 |
| FOUNDATION_BETA7_BIO | Beta-7 生物危机响应 | Objective | 生物响应 |
| FOUNDATION_ETA10_VISUAL | ETA-10 视觉危机响应 | Objective | 视觉响应 |
| FOUNDATION_ALPHA4_COURIER | Alpha-4 异常物运输回收 | Objective | 回收小组 |
| FOUNDATION_DELTA5_SWEEP | Delta-5 深度掩护回收 | Objective | 掩护小组 |
| FOUNDATION_GAMMA5_AP5 | Gamma-5 AP-5 信息行动 | System/Objective | 信息小组 |
| FOUNDATION_QRT | 基金会快速反应部队 | SpawnOnly | 快速支援 |
| FOUNDATION_ALPHA9_SURFACE | Alpha-9 人形异常协同 | Objective | 协同小组 |
| FOUNDATION_TAU5_RECURSION | Tau-5 轮回复生行动 | Objective/System | 复生小组 |
| FOUNDATION_E11_SWEEP | Epsilon-11 常规清扫 | SpawnOnly/Objective | 基础 MTF |
| FOUNDATION_ZETA9_MOLE_RATS | Zeta-9 地下渗透 | Objective/System | 地下小组 |
| FOUNDATION_PSI7_ENGINEERING | Psi-7 异常建筑处理 | Objective | 工程小组 |
| FOUNDATION_SIGMA9_RECON | Sigma-9 空中支援标定 | Objective | 空中支援小组 |
| FOUNDATION_NU7_INFANTRY_ASSAULT | NU-7 步兵连设施夺回 | Objective | 步兵分支 |
| FOUNDATION_NU7_ENGINEER_RESPONSE | NU-7 战斗工兵响应 | Objective | 工兵分支 |
| FOUNDATION_NU7_NWS_SECURITY | NU-7 核武器安全 | Objective | 核武器专家组 |
| FOUNDATION_MU4_CYBER_RESPONSE | Mu-4 电子异常响应 | Objective | 电子响应小组 |
| FOUNDATION_KAPPA10_CYBER_ANOMALY | Kappa-10 网络异常处理 | Objective/System | 网络异常小组 |
| FOUNDATION_LAMBDA5_REALITY_STABILIZATION | Lambda-5 现实稳定行动 | Objective/System | 现实稳定小组 |
| FOUNDATION_THETA90_TOPOLOGY | Theta-90 拓扑异常处理 | Objective/System | 拓扑小组 |
| FOUNDATION_IOTA10_JURISDICTION | Iota-10 证据管辖移交 | Objective | 卧底执法小组 |
| FOUNDATION_OMEGA1_ETHICS_REVIEW | Omega-1 基金会伦理审查 | Objective | 内部审查小组 |
| FOUNDATION_MU13_INCORPOREAL | Mu-13 无形异常追踪 | Objective | 无形异常小组 |
| FOUNDATION_BETA1_COUNTERINFILTRATION | Beta-1 反渗透行动 | Objective | 反渗透小组 |
| SYSTEM_ARI_DOOR_OVERRIDE | ARI 远程门禁接管 | System | 系统事件 |
| SYSTEM_ARI_LIGHTS | ARI 灯光与电力异常 | System | 系统事件 |
| SYSTEM_EMERGENCY_EVACUATION | 设施紧急疏散 | System | 系统事件 |
| SYSTEM_079_FACILITY_TAKEOVER | 系统级设施接管 | System | 系统事件 |
| SYSTEM_DECONTAMINATION_OVERRIDE | LCZ 净化协议提前启动 | System | 系统事件 |
| SYSTEM_GENERATOR_CASCADE | 应急发电机级联故障 | System/Objective | 系统事件 |
| SYSTEM_POCKET_RIFT | 空间裂隙 | System | 系统事件 |
| SYSTEM_MEMETIC_BROADCAST | 认知危害广播 | System | 系统事件 |
| SYSTEM_DEADMAN_SWITCH | 核弹死手协议 | System/Objective | 系统事件 |
| CHAIN_RANDOM_CHAMBERS | 随机房间行动 | Chain | 多阶段事件 |
| CHAIN_FACILITY_BLACKOUT | 设施黑障扩散 | Chain/System | 多阶段事件 |

### 3.1 MTF 原著校对原则

SCP 基金会的 MTF 不是“换一套皮肤的普通九尾狐”。原著中的每支 MTF 通常围绕特定威胁类型、情报任务、环境或组织权限建立。下面的任务方向来自 SCP Foundation 的 Mobile Task Forces 资料；人数、装备、刷新点和插件胜负条件属于本项目对 Site-02 的游戏化适配，不是原著固定数值。

| 分队 | 原著定位 | 本项目适配 |
|---|---|---|
| Alpha-1「红右手」 | 向 O5 委员会直接报告，执行最高保密级别行动 | 指挥安全、内部黑行动和关键目标处理；不作为普通清场波次 |
| Alpha-4「Pony Express」 | 追踪、拦截和回收通过邮政/包裹运输的异常物 | 改成 Site-02 的异常物品运输与回收，不再使用 Gamma-4 名义做普通护送 |
| Alpha-9「Last Hope」 | 训练并使用人形 SCP 执行现场任务 | 事件目标应包含可合作的异常人形或 Tutorial 承载目标，不能只写普通地表清扫 |
| Beta-1「Cauterizers」 | 处理基金会内部渗透、间谍和信息泄露 | 针对伪装 GOI、叛变人员和泄密终端 |
| Beta-7「Maz Hatters」 | 生物、化学、放射性危害的获取、收容与清理 | 当前 Beta-7 生物危机事件符合定位 |
| Delta-5「Front Runners」 | 深度掩护小组，抢先回收其他 GOI 感兴趣的异常 | 改成敌对 GOI 目标物抢先回收，不再叫普通区域清扫 |
| Epsilon-11「Nine-Tailed Fox」 | 基金会内部安全，标准协议失效和多重收容失效时部署 | 当前常规清扫符合定位，是 Site-02 的基准 MTF |
| Eta-5「Jäger Bombers」 | 追踪、捕获和收容30米以上的大型侵略者 | Site-02 默认不刷新；只有存在大型自定义目标时才开放 |
| Eta-10「See No Evil」 | 视觉认知危害、视觉模因和间接观察 | 当前视觉危机事件符合定位 |
| Gamma-5「Red Herrings」 | 阻止异常知识和事件信息扩散，使用记忆处理和误导 | 当前 AP-5 信息行动符合定位 |
| Iota-10「Damn Feds」 | 卧底执法、异常证据移交和管辖权转移 | 新增法律管辖和证据接管事件 |
| Kappa-10「Skynet」 | 使用 AIC 和研究人员处理网络/电子异常 | 新增网络异常事件；不把普通 Intercom 故障冒充 Kappa-10 |
| Lambda-5「White Rabbits」 | 不稳定现实、空间和时间异常 | 新增现实稳定事件 |
| Mu-4「Debuggers」 | 异常电子设备、传输和网络事件 | 新增终端/电子设备回收事件 |
| Mu-13「Ghostbusters」 | 无形、非实体、具有智能或适应性的异常 | 新增无形异常追踪事件 |
| Nu-7「Hammer Down」 | 营级 Armed Mobile Task Force，应对大规模军事化或设施级灾难 | 按营级拆分多个 AMTF/排级事件，不能固定成一支四人小队 |
| Omega-1「Law's Left Hand」 | 向伦理委员会负责，处置被判定为不道德的高层基金会人员 | 新增基金会内部审查事件，不把它当 SCP 猎杀队 |
| Psi-7「Home Improvement」 | 调查、收容或拆除异常建筑，尤其是居民建筑 | 将原 Psi-7 发电机维修事件改为异常建筑处理 |
| Sigma-9「Valkyries」 | 空中支援和空中异常作战 | 将原 Sigma-9 室内侦察改为空中支援标定，空袭效果由插件模拟 |
| Tau-5「Samsara」 | 不死半机械克隆体，处理奇术和灵能威胁 | 当前轮回复生事件保留，但目标应偏向奇术/灵能异常 |
| Theta-90「Angle Grinders」 | 异常拓扑、几何和时空结构 | 新增拓扑异常事件 |
| Chi-7「Plague Tamers」 | 微生物、病原体和生化异常 | 可作为 Beta-7 的高危专门分支；本轮先放入分支目录 |

原著定位只约束“他们为什么会来、擅长处理什么”。本项目可以给他们配置 Site-02 内的枪械、钥匙卡和插件技能，但这些内容必须标记为 `Project Adaptation`，不能写成 SCP Wiki 已经规定的固定装备。

### 3.2 NU-7「落锤」营级编制与 AMTF 分支

原著条目把 Armed Mobile Task Force Nu-7 描述为营级力量，包含三个连级特战步兵单位、轻装甲连、坦克排、直升机分队、CBRN 排、战斗工兵排、核武器专家组和支援人员。本项目将 `AMTF` 用作 Armed Mobile Task Force 的部署标签，不把它当成独立于 MTF 的新阵营。

| 分支 | 任务对象 | Site-02 中的可实现玩法 |
|---|---|---|
| NU7_HQ | 指挥、通信、任务分配 | 事件标记、目标分配和一次撤离路线广播 |
| NU7_INFANTRY_A/B/C | 敌对 GOI、武装暴乱和设施夺回 | 使用不同刷新点进入，分组清除指定区域；三个连级名义是项目编制，不宣称原著固定字母命名 |
| NU7_CBRN | 生物、化学、放射性污染 | 读取 SCP-049-2、SCP-244、污染区域和样本状态 |
| NU7_ENGINEER | 被破坏的门、发电机和设施节点 | 维修或封锁门禁，激活发电机，设置工程目标进度 |
| NU7_NWS | 核武器、弹头和核材料安全 | 保护、锁定或取消核弹流程，监听 Warhead 状态 |
| NU7_RECON/SUPPORT | 侦察、通信、火力支援 | 标记敌对 GOI、提供补给和区域报告；不直接生成虚假空中载具 |
| AMTF_HEAVY_SUPPORT | 轻装甲、重火力和地表封锁 | 用 Heavy Armor、FR-MG-0、A-7 和区域封锁效果模拟重型支援；不伪造可驾驶坦克或直升机 |

NU-7 事件不再只使用一个“2–6人落锤小队”模板。较小人口只刷新一个排级分支；B/A 档才允许两个分支协同，例如 CBRN + 工兵、步兵 + NWS 或侦察 + 重火力。每个分支都有独立的响应等级、人口编制、装备预算和目标对象。

本稿对应的可实现事件卡为：`FOUNDATION_NU7_CBRN`（CBRN）、`FOUNDATION_NU7_INFANTRY_ASSAULT`（步兵）、`FOUNDATION_NU7_ENGINEER_RESPONSE`（工兵）和 `FOUNDATION_NU7_NWS_SECURITY`（核武器安全）。`NU7_HQ`、`NU7_RECON/SUPPORT` 和 `AMTF_HEAVY_SUPPORT` 先作为这些卡的编制/负载标签；只有在确实需要独立目标时再拆成单独事件，避免小人口回合一次刷新整营。

原著参考：[SCP Foundation Mobile Task Forces](https://scp-wiki.wikidot.com/task-forces)。

## 4. GOI 事件

### 4.1 GOC 攻击组核弹行动

Event ID：GOI_FACILITY_ASSAULT
类型：Objective
实现层级：P0；当前仓库尚未注册生产 Event Pack，本卡是下一阶段的完整实现规格。

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

**设计目标：** 让全球超自然联盟（GOC）的到场真正改变核弹争夺，而不是只多出一队拿枪的人。

**设计理由：** GOC和基金会的冲突很适合围绕核弹展开。核弹控制杆、启动倒计时和地表控制室本来就在游戏里，玩家不用学习一套凭空出现的新按钮。

**简要玩法：** GOC从 Gate B 进入设施，先赶到地下核弹室拉下控制杆，再穿过设施到地表控制室启动弹头。基金会要在路上拦住他们，其他敌对组织也可以趁乱抢控制权；倒计时进入最后阶段后，所有人都知道这场追逐快要没有回头路了。核弹真正锁定后，GOC成员的任务就变成赶紧离开地表，不能继续留在设施里打第二场无关的内战。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 2 | 1名突击员、1名爆破/观察员 | E11-SR、混沌钥匙卡、战斗甲；爆破员高爆手雷 |
| D | 3 | 2名突击员、1名爆破员 | E11-SR、混沌钥匙卡、战斗甲、高爆手雷 |
| C | 4 | 2名突击员、1名爆破员、1名医疗员 | E11-SR、FR-MG-0、战斗甲、急救包 |
| B | 5 | 3名突击员、1名重火力、1名医疗/通信员 | FR-MG-0、E11-SR、重型甲、急救包、高爆手雷 |
| A | 6 | 3名突击员、1名重火力、1名爆破员、1名指挥/医疗员 | FR-MG-0、E11-SR、重型甲、混沌钥匙卡、急救包、高爆手雷 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | 已满足本卡 L3 响应等级，核弹尚未爆炸，可用 Spectator 满足当前人口档位 |
| 刷新地点 | GATE_B_SURFACE；没有地表插入点时使用配置的 GOC 后备点 |
| 刷新主体 | GOC 攻击组，使用 Tutorial 承载 |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 初始与 Foundation Neutral；与 SCP、Chaos 和其他 GOI Hostile |
| 攻击关系 | 核弹启动前，Foundation 只能在 HCZ_NUKE 攻击 GOC；Warhead.IsLocked 后允许 Foundation 攻击全部 GOC；小组内部禁止友伤 |
| 玩家目标 | 进入 HCZ_NUKE 将弹头切换到 Ready，前往 SURFACE_NUKE 启动阿尔法弹头 |
| 事件系统 | 监听 Warhead 控制杆、Starting、Stopping、Detonating、Detonated；进入锁定阶段后把成员送到 ESCAPE_SURFACE |
| 胜利条件 | 核弹进入不可逆锁定阶段，并至少一名 GOC 成员通过插件撤离判定 |
| 失败条件 | GOC 全灭、启动失败、核弹状态不合法、回合结束或插件禁用 |
| 清理 | 恢复失败转换的角色、位置、物品、称号、伤害过滤、传送和回调 |

Chaos Insurgency Access Device 使用游戏中的混沌分裂者设备权限，可以打开高权限门禁和核弹控制面板。Tutorial 进入逃生区域不自动等同于原版 D-Class/Scientist Escape，撤离结果必须由 Event Pack 明确处理。

广播：

~~~text
<color=red>外部威胁警报。</color><link=" External Threat Alarm "><split>所有人员请注意，<color=#990033>全球超自然联盟攻击组</color>已进入设施。<link=" Attention All Facility Personnel . The G O C Attack Team HasEntered "><split>请立即阻止其未经授权启动阿尔法弹头。<link=" All Personnel Immediately Stop Unauthorized Warhead Activation ">
~~~

### 4.2 GOC 评估组侦察

Event ID：GOI_GOC_ASSESSMENT
类型：Objective/Chain
实现层级：P1。

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

**设计目标：** 让GOC先摸清Site-02现在到底乱成什么样，再决定要不要派更重的部队进来。

**设计理由：** 评估队不是攻击队。它需要一个拿了就会暴露、丢了就会中断的东西，才能让其他玩家有机会追赶和抢夺，而不是让评估变成站在空气旁边等计时器。

**简要玩法：** 评估队从 Gate A 进入，带着一件扫描记录器，依次走进三间被选中的房间。每到一间房，他们要拿起房间里的记录器，在里面停留一会儿，让扫描完成；队友负责看住门口。基金会可以趁他们扫描时发动袭击，混沌也可以把记录器抢走。三份记录都拿到后，GOC可以选择撤离，或者把情报交给后续攻击队。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 1 | 1名评估员 | E11-SR、混沌钥匙卡、轻型甲、无线电 |
| D | 2 | 1名评估员、1名警戒员 | E11-SR、混沌钥匙卡、战斗甲、无线电 |
| C | 3 | 1名评估员、1名警戒员、1名医疗/记录员 | E11-SR、FR-MG-0、战斗甲、急救包、SCP-1344 |
| B | 4 | 2名评估员、1名警戒员、1名医疗员 | E11-SR、FR-MG-0、战斗甲、急救包、SCP-1344、SCP-2176 |
| A | 5 | 2名评估员、2名警戒员、1名小组长 | FR-MG-0、E11-SR、指挥/战斗甲、无线电、SCP-1344、SCP-2176 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | 已满足本卡 L3 响应等级，或 Director 检测到 GOI/CON Active；核弹未爆炸 |
| 刷新地点 | GATE_A_SURFACE |
| 刷新主体 | GOC 评估组（按人口编制表） |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 对 Foundation 初始 Neutral；对 SCP 和敌对 GOI Hostile；被 Foundation 先攻击后转 Hostile |
| 攻击关系 | 未遭攻击前禁止主动伤害 Foundation；Foundation 先攻击后双方转 Hostile；对 SCP、敌对 GOI 和事件指定目标允许伤害；小组内部禁止友伤 |
| 目标 | 检查3个随机目标房间，确认 SCP、敌对人员和设施状态 |
| 系统 | 使用 Workstation、门旁终端或服务器生成的交互对象；单人持续交互20秒，其他成员可以保护 |
| 后续 | 完成2个目标后，Director 可以选择触发 GOI_FACILITY_ASSAULT、GOI_GOC_THAMATURGIC_STRIKE 或 GOI_GOC_BIO_RECOVERY |
| 胜利 | 3个目标完成并至少一名成员撤离 |
| 失败 | 全员死亡、目标房间失效或计时结束 |
| 清理 | 删除交互对象、扫描状态、Hint 和后续事件请求 |

广播：

~~~text
<color=#990033>全球超自然联盟评估单位</color>已进入设施。<link=" Attention All Personnel . The G O C Unit HasEntered "><split>检测到异常活动，请报告位置。<link=" Anomaly Activity Detected . All Personnel Report Location ">
~~~

### 4.3 GOC 奇术攻击组

Event ID：GOI_GOC_THAMATURGIC_STRIKE
类型：System/Objective
实现层级：P2。

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

**设计目标：** 让GOC处理正在成形的奇术，而不是拿着一把裂解器到处找普通SCP。

**设计理由：** 奇术可以很夸张，但玩家必须知道自己到底要找什么。把三个奇术位置做成三件会被抢走的异常物品，既有仪式感，也给基金会和其他GOI留下了明确的反制手段。

**简要玩法：** GOC进入设施后，会收到三处奇术物品的位置。每处都放着一只异常雾罐，他们要把雾罐带到指定区域、守住一段时间并完成封锁。罐子被敌人拿走，或者负责操作的人死亡，当前封锁就会停下来。三处都处理完后，正在形成的仪式或裂隙会消失，GOC小队随后撤离。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 2 | 1名奇术操作员、1名警戒员 | E11-SR、混沌钥匙卡、战斗甲、SCP-244-A |
| D | 3 | 1名奇术操作员、2名警戒员 | E11-SR、混沌钥匙卡、战斗甲、SCP-244-A、急救包 |
| C | 4 | 2名奇术操作员、1名警戒员、1名医疗员 | E11-SR、FR-MG-0、战斗甲、SCP-244-A、SCP-1853、急救包 |
| B | 5 | 2名奇术操作员、2名警戒员、1名节点支援员 | FR-MG-0、E11-SR、战斗/重型甲、SCP-244-A、SCP-1853、3-X粒子裂解器 |
| A | 6 | 2名奇术操作员、2名警戒员、1名医疗员、1名节点支援员 | FR-MG-0、E11-SR、重型甲、SCP-244-A、SCP-1853、3-X粒子裂解器、急救包 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | 猩红之子仪式或其他异常节点已经建立 |
| 刷新地点 | GATE_A_SURFACE，随后前往3个异常节点 |
| 刷新主体 | GOC 奇术攻击组（按人口编制表） |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 对正在阻止同一异常的 Foundation Neutral；对仪式参与者和敌对 GOI Hostile |
| 攻击关系 | 对 Foundation 默认禁止伤害，若 Foundation 先攻击或进入节点封锁范围则转 Hostile；对仪式参与者和敌对 GOI 允许伤害；小组内部禁止友伤 |
| 目标 | 关闭3个异常节点，切断仪式或异常通道 |
| 系统 | 节点由 SCP-244-A/B、Workstation 或服务器生成的可交互对象表示；一名成员持续交互25秒，离开范围会暂停进度 |
| 奇术效果 | 节点激活时可以改变房间灯光、施加短暂失明/减速、播放 Hint 或生成冰雾；每个效果都由事件状态统一清理 |
| 胜利 | 3个节点关闭，关联仪式或裂隙进入失败状态 |
| 失败 | 全员死亡、节点全部超时或回合结束 |
| 清理 | 删除节点、恢复灯光、清除状态效果、Hint 和阶段回调 |

广播：

~~~text
<color=#990033>全球超自然联盟奇术攻击组</color>已进入设施。<link=" Attention All Personnel . The G O C Attack Team HasEntered "><split>检测到异常活动，请报告位置。<link=" Anomaly Activity Detected . All Personnel Report Location ">
~~~

### 4.4 FBI 特异事故处调查行动

Event ID：GOI_UIU_INVESTIGATION
类型：Objective
实现层级：P1。

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

**设计目标：** 让特异事故处（UIU）像执法调查队一样进入设施取证，查清基金会或其他组织到底做了什么。

**设计理由：** UIU最有意思的地方不是火力，而是它不能随便杀人。调查对象要有可以被拿走的证据，违法人员也要被明确指认，否则所谓调查就只剩下换皮枪战。

**简要玩法：** UIU从 Gate A 进入，先在入口区域寻找调查记录器。每拿到一份记录，他们就会得到一条关于设施、实验或敌对组织的线索。调查员需要在几个房间之间来回取证，持有记录器时很容易被发现；被标记的违法人员可以被UIU逮捕或自卫击退，但普通科研人员和D级人员不会因为站在旁边就自动变成敌人。证据凑齐后，UIU要赶在紧急疏散前把资料带走。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 2 | 1名调查员、1名现场员 | COM-18、MTF特工卡、轻型甲、无线电 |
| D | 3 | 2名调查员、1名现场员 | COM-18、E11-SR、MTF特工卡、战斗甲、闪光弹 |
| C | 4 | 2名调查员、1名现场员、1名证据员 | E11-SR、MTF指挥官卡、战斗甲、无线电、闪光弹、急救包 |
| B | 5 | 3名调查员、1名证据员、1名安全员 | E11-SR、FR-MG-0、指挥/战斗甲、无线电、闪光弹、SCP-2176 |
| A | 6 | 3名调查员、1名证据员、1名安全员、1名行动长 | FR-MG-0、E11-SR、指挥甲、MTF指挥官卡、无线电、SCP-2176、急救包 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | 已满足本卡 L4 响应等级，且 GOI/SEC Active；可用观察者达到当前人口档位最低人数 |
| 刷新地点 | GATE_A_SURFACE |
| 刷新主体 | UIU（按人口编制表），使用 Tutorial 承载 |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 未标记的 Scientist、Class-D 和平民 Neutral；Foundation 武装人员 Neutral；敌对 GOI Hostile |
| 攻击关系 | UIU 只可主动伤害带有事件违法 Badge 的人类、敌对 GOI 和指定异常目标；对未标记人类禁止主动伤害；遭受攻击时允许自卫；小组内部禁止友伤 |
| 目标 | 在 Entrance Zone 完成5个调查终端，每个终端需要一名 UIU 成员持续30秒 |
| 系统 | 终端使用 Workstation、Intercom 终端或指定房间交互对象；一次只能处理一个终端 |
| 执法扩展 | 事件开始后的人类对人类击杀可以生成可处决 Badge；SCP、环境、核弹和净化不生成 Badge |
| 胜利 | 至少完成3个终端，并有一名 UIU 成员到达撤离点 |
| 失败 | UIU 全灭或调查计时结束 |
| 清理 | 删除终端、Badge、Hint、伤害过滤、证据状态和计时器 |

广播：

~~~text
<color=#FF7F50>联邦调查局特异事故处</color>已进入设施。<link=" jam_040_2 Attention All Personnel . The F B I Anomaly Unit HasEntered "><split>所有人员停止武装冲突并配合检查。<link=" All Personnel Stop and Cooperate ">
~~~

### 4.5 混沌 Alpha 重型装备队

Event ID：GOI_CHAOS_ALPHA_ASSAULT
类型：SpawnOnly/Objective
实现层级：P0。

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

**设计目标：** 让混沌重装队给基金会防线制造正面压力，同时给设施里的D级人员留出逃生机会。

**设计理由：** 这是一个简单的战斗事件，重点就是队伍怎么推进、谁负责压制、谁保护撤离路线。它不需要额外塞进一个不存在的装置，免得一张本来应该直接开打的卡被复杂目标拖慢。

**简要玩法：** 混沌从地表出生点冲进设施，优先攻击基金会武装力量，为被困的D级人员打开一条路。重装成员负责顶住火力，突击成员负责清理门口和转角，医疗员则尽量把队伍维持在一起。D级人员可以选择跟着混沌逃跑，也可以趁混乱自己找出口。混沌不需要清空整张地图，只要突破指定防线并让目标人员离开，就完成了这次突击。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 2 | 1名步枪手、1名突击/爆破手 | AK、混沌钥匙卡、战斗甲、高爆手雷 |
| D | 3 | 2名步枪手、1名突击手 | AK、FSP-9、混沌钥匙卡、战斗甲、高爆手雷 |
| C | 4 | 2名步枪手、1名压制员、1名医疗员 | AK、Logicer、混沌钥匙卡、战斗甲、SCP-1853、急救包 |
| B | 5 | 2名步枪手、1名压制员、1名爆破员、1名指挥员 | AK、Logicer、霰弹枪、重型甲、SCP-1853、高爆手雷 |
| A | 6 | 3名步枪手、1名压制员、1名爆破员、1名指挥/医疗员 | AK、Logicer、FR-MG-0、重型甲、SCP-1853、高爆手雷、急救包 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | 已满足本卡 L3 响应等级，且 Foundation 存在可攻击力量 |
| 刷新地点 | CHAOS_SURFACE |
| 刷新主体 | 混沌 Alpha 重型装备队 |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 对 Chaos 和 Class-D Friendly；对 Foundation、MTF、Scientists 和 SCP Hostile |
| 攻击关系 | 对 Foundation、MTF、Scientists、SCP 和敌对 GOI 允许主动伤害；对 Chaos/Class-D 禁止伤害；小组内部禁止友伤 |
| 目标 | 清除 Foundation 现存战斗力量 |
| 系统 | 默认无持续系统；刷新完成后结束事件流程 |
| 胜利 | SpawnOnly 模式无独立胜利；Objective 模式下基金会目标清空且至少一名成员撤离 |
| 失败 | 启动失败或全员死亡 |
| 清理 | 启动失败时恢复玩家状态；成功后只保留事件关系和回合清理 |

广播：

~~~text
<color=red>外部威胁警报。</color><link=" External Threat Alarm "><split><color=#7FFF00>混沌分裂者 Alpha 重型装备队</color>已进入设施。<link=" Attention All Personnel . ChaosInsurgency Alpha Heavy Team HasEntered "><split>设施进入全面警戒状态。<link=" Facility Is in Full Alert ">
~~~

### 4.6 混沌破坏小组

Event ID：GOI_CHAOS_SABOTAGE_CELL
类型：Objective
实现层级：P1。

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

**设计目标：** 让混沌用一件真正能被抢走的破坏装置，瘫痪基金会的重要设施。

**设计理由：** 破坏事件最怕只写“在节点处安装装置”。玩家应该能看见那件东西，把它捡走，丢到角落，甚至拿去反过来利用。

**简要玩法：** 破坏小组从地表进入，携带一件伪装成普通物资的破坏装置。他们要把装置带到发电机、门或广播台附近，拿在手里完成安装。安装过程中任何人都可以冲进来把装置抢走；装置一旦掉到远处，倒计时就会暂停。安装成功后，混沌只需要守住一小段时间，基金会也可以拆掉它，不必和整支混沌队打到最后一个人。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 1 | 1名破坏员 | COM-18、混沌钥匙卡、轻型甲、SCP-2176 |
| D | 2 | 1名破坏员、1名掩护员 | FSP-9、COM-18、混沌钥匙卡、轻型甲、SCP-2176 |
| C | 3 | 1名破坏员、1名掩护员、1名通信员 | FSP-9、AK、混沌钥匙卡、战斗甲、SCP-2176、无线电 |
| B | 4 | 2名破坏员、1名掩护员、1名撤离员 | AK、FSP-9、混沌钥匙卡、战斗甲、SCP-2176、高爆手雷 |
| A | 4 | 2名破坏员、1名掩护员、1名指挥/撤离员 | AK、Logicer、混沌钥匙卡、战斗/重型甲、SCP-2176、高爆手雷、无线电 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | SYS、SEC 或 GOI 危机，核弹未爆炸 |
| 刷新地点 | CHAOS_SURFACE |
| 刷新主体 | 混沌破坏小组（按人口编制表） |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 对 Chaos 和 Class-D Friendly；对 Foundation、MTF、Scientists 和 SCP Hostile |
| 攻击关系 | 对 Foundation、MTF、Scientists、SCP 和敌对 GOI 允许主动伤害；对 Chaos/Class-D 禁止伤害；任何玩家都可以攻击或拆除破坏装置；小组内部禁止友伤 |
| 目标 | 从应急发电机、Intercom、HCZ_NUKE 控制台和指定门中破坏至少2个 |
| 系统 | 目标点使用20秒放置进度；完成后进入90秒倒计时；其他玩家可以拆除未完成装置 |
| 胜利 | 至少2个目标完成，并有一名成员撤离 |
| 失败 | 装置全部拆除、全员死亡或计时结束 |
| 清理 | 删除装置、恢复门/发电机状态和爆炸回调 |

广播：

~~~text
<color=red>外部威胁警报。</color><link=" External Threat Alarm "><split>混沌分裂者破坏单位已进入设施。<link=" ChaosInsurgency Unit HasEntered "><split>所有人员保持警惕。<link=" All Personnel Stay Alert ">
~~~

### 4.7 GRU-P 介入行动

Event ID：GOI_GRU_P_INTERVENTION
类型：Objective
实现层级：P1。

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

**设计目标：** 让GRU-P像接了一份危险合同的外来小队，围绕一个明确物品决定帮谁、躲谁。

**设计理由：** GRU-P不需要复杂的固定阵营规则。每局给它一件合同物和一个交货地点，玩家就会自然产生护送、背叛和抢货。

**简要玩法：** GRU-P进入设施后才知道这次合同要拿什么：可能是一份录音带、一张高级钥匙卡，也可能是一件SCP物品。小队先找到货，再决定是绕开基金会，还是直接从另一支GOI手里抢出来。合同物被谁拿着，谁就会成为所有人的目标；拿到 Gate B 后，GRU-P可以交货并离开，不必为了证明自己完成任务而继续猎杀整座设施。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 2 | 1名合同负责人、1名警戒员 | E11-SR、混沌钥匙卡、轻型甲、无线电 |
| D | 3 | 1名合同负责人、1名警戒员、1名医疗员 | E11-SR、AK、混沌钥匙卡、战斗甲、急救包 |
| C | 4 | 1名负责人、2名警戒员、1名证据员 | E11-SR、AK、混沌钥匙卡、战斗甲、SCP-1853、SCP-2176 |
| B | 4 | 1名负责人、1名重火力、1名警戒员、1名证据员 | FR-MG-0、AK、战斗/重型甲、SCP-1853、SCP-2176 |
| A | 5 | 1名负责人、2名警戒员、1名重火力、1名撤离员 | FR-MG-0、AK、混沌钥匙卡、重型甲、SCP-1853、SCP-2176、地表通行证 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | 已满足本卡 L3 响应等级，每局最多3次 |
| 刷新地点 | GATE_A_SURFACE |
| 刷新主体 | GRU-P 合同小组（按人口编制表） |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 刷新时随机选择 Foundation Support 或 Chaos Support，写入本次实例 |
| 攻击关系 | Support 路线决定唯一 Hostile 阵营；未被选中的人类阵营 Neutral，携带目标物品的一方可被合同小组攻击；小组内部禁止友伤 |
| 目标 | 回收一个指定 SCP 物品或 Sample，并带到 GATE_B_SURFACE |
| 系统 | 目标只在刷新时抽取一次；目标掉落后参与者看到最后已知位置 |
| 胜利 | 目标到达撤离点 |
| 失败 | 目标被摧毁、全员死亡或合同计时结束 |
| 清理 | 清除路线关系、目标标记、物品归属和计时器 |

广播：

~~~text
<color=red>外部威胁警报。</color><link=" External Threat Alarm "><split>G R U P 单位已进入设施。<link=" G R U P Unit HasEntered "><split>所有人员保持警惕。<link=" All Personnel Stay Alert ">
~~~

### 4.8 猩红之子仪式

Event ID：GOI_SCARLET_KING_RITUAL
类型：System/Objective
实现层级：P2。

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

**设计目标：** 让猩红之子保护一件会被所有人看见、也会被所有人抢走的仪式物品。

**设计理由：** 仪式的紧张感来自守不守得住，而不是来自一句“仪式节点已建立”。手提灯本身就是游戏里的物品，拿它当仪式火种比放一个看不见的魔法点可靠得多。

**简要玩法：** 教团成员从地表进入，带着手提灯前往SCP-106房间。有人拿灯，有人清路，有人留在后面阻挡追兵。手提灯必须在房间里持续存在一段时间，灯被敌人拿走、带离或持有者死亡，仪式就会停下来。基金会不需要杀光所有教徒，只要夺走手提灯并带到指定交接处，就能中止这场仪式。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 3 | 2名仪式成员、1名警戒员 | AK、混沌钥匙卡、手提灯、SCP-244-A |
| D | 4 | 2名仪式成员、2名警戒员 | AK、E11-SR、混沌钥匙卡、手提灯、SCP-244-A |
| C | 5 | 3名仪式成员、1名警戒员、1名携灯员 | AK、E11-SR、混沌钥匙卡、手提灯、SCP-244-A、SCP-1853 |
| B | 6 | 3名仪式成员、2名警戒员、1名节点守卫 | AK、Logicer、混沌钥匙卡、手提灯、SCP-244-A、SCP-1853、3-X粒子裂解器 |
| A | 7 | 4名仪式成员、2名警戒员、1名节点守卫 | AK、Logicer、FR-MG-0、重型甲、手提灯、SCP-244-A、SCP-1853、3-X粒子裂解器 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | CON 或 GOI 危机，HCZ_106 可用；可用参与者达到当前人口档位最低人数 |
| 刷新地点 | TUTORIAL_TOWER；目标区域为 HCZ_106 |
| 刷新主体 | 猩红之子教会（按人口编制表） |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 教会成员 Friendly；对 Foundation、Chaos、UIU、GOC 和其他 GOI Hostile；对 SCP 可配置 Neutral 或 Friendly |
| 攻击关系 | 对 Foundation、Chaos、UIU、GOC 和敌对 GOI 允许主动伤害；仪式保护目标按实例配置；小组内部禁止友伤 |
| 目标 | 将 SCP-244-A 运送并放置到 HCZ_106 指定区域 |
| 系统 | SCP-244-A 使用真实冰雾效果；插件额外检查区域和持续240秒计时 |
| 阶段 | 搬运 → 放置 → 保护容器 → 仪式完成 |
| 胜利 | 容器在目标区域连续240秒 |
| 失败 | 容器被移走或摧毁、区域失守或教会全灭 |
| 清理 | 删除仪式状态、计时器、目标标记、效果和容器归属 |

广播：

~~~text
<color=red>所有人员注意，设施进入全面警戒状态。</color><link=" Attention All Personnel . Facility Is in Full Alert "><split><color=red>猩红之子教会</color>已进入设施。<link=" Red King Group HasEntered "><split>检测到异常活动，立即阻止该组织。<link=" Anomaly Activity Detected . All Personnel Stop the Red King Group ">
~~~

### 4.9 蛇之手救援行动

Event ID：GOI_SERPENTS_HAND_RESCUE
类型：Objective/System
实现层级：P2。

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

**设计目标：** 让蛇之手真正帮助异常和SCP物品逃出去，而不是变成另一支进设施杀人的队伍。

**设计理由：** 蛇之手最清楚的任务就是救人和带走异常物。护送对象必须是一个能移动、能被抢走的玩家或物品，其他阵营才有办法判断自己该拦谁。

**简要玩法：** 蛇之手从 Gate A 进入，找到事件指定的SCP物品，或者去接应一名愿意合作的异常角色。拿到目标以后，他们要一路避开基金会封锁，把物品或目标送到地表。基金会可以拦截，混沌可能想抢走东西，SCP也可能因为误判而攻击蛇之手。只要目标真的离开设施，蛇之手就完成任务；不要求他们把所有人都杀掉。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 2 | 1名引导员、1名护卫 | FSP-9、科研人员卡、轻型甲、SCP-268 |
| D | 3 | 1名引导员、1名护卫、1名医疗员 | FSP-9、Crossvec、科研人员卡、战斗甲、SCP-268、急救包 |
| C | 4 | 2名引导员、1名护卫、1名撤离员 | Crossvec、E11-SR、科研人员卡、战斗甲、SCP-268、SCP-2176 |
| B | 5 | 2名引导员、2名护卫、1名门路员 | E11-SR、AK、MTF特工卡、战斗甲、SCP-268、SCP-2176、高爆手雷 |
| A | 6 | 2名引导员、2名护卫、1名医疗员、1名撤离员 | E11-SR、AK、FR-MG-0、战斗甲、SCP-268、SCP-2176、急救包 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | 场上存在至少1名 SCP，或有2个可回收 SCP 物品 |
| 刷新地点 | GATE_A_SURFACE |
| 刷新主体 | 蛇之手（按人口编制表） |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 对选定 SCP Friendly；对 Foundation、MTF、UIU Hostile；对 Chaos Neutral |
| 攻击关系 | 对选定 SCP 和携带救援物品的成员禁止伤害；对 Foundation、MTF、UIU 允许主动伤害；对 Chaos 只有在受到攻击或其阻拦救援时转 Hostile；小组内部禁止友伤 |
| 目标 | 帮助选定 SCP 到达 ESCAPE_SURFACE，或带出2个指定 SCP 物品 |
| 系统 | 设置一对固定 Wormhole 传送点；进入区域后传送到另一端，冷却90秒 |
| 胜利 | 一名选定 SCP 完成插件撤离，或2个目标物品到达撤离点 |
| 失败 | SCP 被重新收容、物品被摧毁或蛇之手全灭 |
| 清理 | 删除传送点、关系覆盖、目标和冷却回调 |

广播：

~~~text
<color=#7B68EE>蛇之手单位</color>已进入设施。<link=" Attention All Personnel . Serpents Hand HasEntered "><split>所有人员保持警惕。<link=" All Personnel Stay Alert ">
~~~

### 4.10 GOC 生物样本回收

Event ID：GOI_GOC_BIO_RECOVERY
类型：Objective
实现层级：P1。

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

**设计目标：** 让GOC生物回收组围绕一份会掉在地上的生物样本展开争夺。

**设计理由：** 生物回收比“杀光僵尸”更像一次行动。样本必须是实体，携带者死了会掉下来，别的阵营才有机会截胡。

**简要玩法：** 回收组从地表进入，前往049区域寻找样本。找到以后，一人负责拿样本，其他人保护他的路线；基金会可以把样本夺走，SCP-049和049-2会不断把他们逼退。样本到达 Gate B 后，回收组就算成功，随后立即撤离。样本丢失或被摧毁，队伍不能假装任务已经完成。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 2 | 1名生物回收员、1名警戒员 | E11-SR、混沌钥匙卡、战斗甲、急救包 |
| D | 3 | 1名回收员、1名警戒员、1名医疗员 | E11-SR、混沌钥匙卡、战斗甲、SCP-1853、急救包 |
| C | 4 | 1名回收员、2名警戒员、1名医疗员 | E11-SR、FR-MG-0、混沌钥匙卡、战斗甲、SCP-1853、SCP-244-A、急救包 |
| B | 5 | 2名回收员、2名警戒员、1名样本员 | FR-MG-0、E11-SR、重型甲、SCP-1853、SCP-244-A、急救包 |
| A | 6 | 2名回收员、2名警戒员、1名样本员、1名指挥员 | FR-MG-0、E11-SR、重型甲、混沌钥匙卡、SCP-1853、SCP-244-A、急救包 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | BIO 危机，SCP-049 或大量 SCP-049-2 存在，核弹未爆炸 |
| 刷新地点 | GATE_B_SURFACE |
| 刷新主体 | GOC 生物回收组（按人口编制表） |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 对未武装 Foundation 人员 Neutral；对 SCP-049、SCP-049-2 和敌对 GOI Hostile |
| 攻击关系 | 对 SCP-049、SCP-049-2、敌对 GOI 和抢夺 Sample 的人允许主动伤害；对未武装 Foundation 人员禁止主动伤害；遭受攻击时允许自卫；小组内部禁止友伤 |
| 目标 | 从 HCZ_049 或随机 BIO 目标房间回收 Sample |
| 系统 | Sample 使用 SCP-1853 或插件自定义物品承载；持有者死亡后掉落，其他回收组成员可以拾取 |
| 胜利 | Sample 到达 GATE_B_SURFACE，至少一名成员存活 |
| 失败 | Sample 被摧毁、全员死亡或回收时间结束 |
| 清理 | 删除 Sample、携带者状态、目标标记和临时关系 |

广播：

~~~text
<color=#990033>全球超自然联盟生物回收单位</color>已进入设施。<link=" Attention All Personnel . The G O C Unit HasEntered "><split>检测到生物危害。<link=" Biological Hazard Detected "><split>所有人员保持警惕。<link=" All Personnel Stay Alert ">
~~~

### 4.11 UIU 生物混合体突袭

Event ID：CHAIN_UIU_BIOHYBRID_RAID
类型：Chain
实现层级：P2。

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

**设计目标：** 把UIU的调查推进成一场真正有前后变化的生物混合体突袭。

**设计理由：** 三阶段事件必须让玩家看到事情越来越糟，而不是每阶段只换一个变量。先拿记录，再面对049-2，最后带着样本逃跑，过程自然也好实现。

**简要玩法：** 第一阶段，UIU进入实验区域，收集三件实验记录器，拼出混合体的位置。第二阶段，记录被读完后，实验室里出现一小批049-2，原本安静的取证行动变成逃命。第三阶段，队伍要在混乱中找到真正的样本并带出设施。基金会可以封锁路线，其他GOI可以抢样本，UIU如果只顾着打架而忘了拿东西，最后仍然算失败。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 2 | 1名调查员、1名样本员 | COM-18、MTF特工卡、战斗甲、闪光弹 |
| D | 3 | 1名调查员、1名样本员、1名掩护员 | E11-SR、COM-18、MTF特工卡、战斗甲、闪光弹、急救包 |
| C | 4 | 2名调查员、1名样本员、1名医疗员 | E11-SR、MTF指挥官卡、战斗甲、SCP-1853、闪光弹、急救包 |
| B | 5 | 2名调查员、1名样本员、1名掩护员、1名医疗员 | E11-SR、FR-MG-0、指挥/战斗甲、SCP-1853、SCP-244-A、闪光弹 |
| A | 6 | 2名调查员、1名样本员、1名掩护员、1名医疗员、1名指挥员 | FR-MG-0、E11-SR、指挥/重型甲、SCP-1853、SCP-244-A、闪光弹、急救包 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | BIO Active 且已满足本卡 L4 响应等级，或资料窃取终端在最后阶段发现生物混合体目标 |
| 刷新地点 | GATE_A_SURFACE，目标房间随机选择 |
| 刷新主体 | UIU（按人口编制表） |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 对未标记 Foundation 人员 Neutral；对实验目标、敌对 GOI 和失控 SCP Hostile |
| 攻击关系 | 对实验目标、敌对 GOI 和失控 SCP 允许主动伤害；对未标记 Foundation 人员禁止主动伤害；遭受攻击时允许自卫；小组内部禁止友伤 |
| 第一阶段 | 在3个随机房间关闭实验终端，每个25秒 |
| 第二阶段 | 完成2个终端后，从 Spectator 中刷新一小波 SCP-049-2；没有可用观察者时启用服务器生成的伤害区域 |
| 第三阶段 | 在最后目标房间取得 Sample 并撤离 |
| 胜利 | Sample 带出设施 |
| 失败 | Sample 被摧毁、终端全部失败或 UIU 全灭 |
| 清理 | 删除终端、Sample、阶段状态、SCP-049-2 事件标记和回调 |

广播：

~~~text
<color=#FF7F50>联邦调查局特异事故处</color>已进入设施。<link=" Attention All Personnel . The F B I Anomaly Unit HasEntered "><split>检测到生物危害。<link=" Biological Hazard Detected "><split>立即报告异常位置。<link=" Immediately Report Anomaly Location ">
~~~

## 5. 基金会事件
### 5.1 NU-7“落锤” CBRN 代号作战小组

Event ID：FOUNDATION_NU7_CBRN
类型：SpawnOnly/Objective
实现层级：P0。

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

**设计目标：** 让NU-7的CBRN小组处理真正的生物污染，成为一支有专业任务的小队。

**设计理由：** CBRN成员的价值在于看污染、封污染、带走样本。SCP-049、049-2和SCP-244都已经能在游戏里制造这种场景，不需要再发明一套看不见的污染数值。

**简要玩法：** 带着随机NATO呼号的CBRN小组从地表进入，沿着污染提示前往049区域。小队要确认感染者数量，处理失控的049-2，并把污染雾罐搬到指定位置。负责拿罐子的成员不能冲在最前面，因为一旦他死了，物品就会掉在地上，大家必须先把它抢回来。污染点全部处理后，至少一人回到地表报告，事件才真正结束。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 2 | 1名 CBRN 组员、1名警戒员 | E11-SR、MTF指挥官卡、战斗甲、急救包 |
| D | 3 | 1名 CBRN 组员、1名警戒员、1名医疗员 | E11-SR、MTF指挥官卡、战斗甲、急救包、肾上腺素 |
| C | 4 | 2名 CBRN 组员、1名警戒员、1名医疗员 | E11-SR、FR-MG-0、MTF指挥官卡、战斗甲、急救包、SCP-1853 |
| B | 5 | 2名 CBRN 组员、1名警戒员、1名医疗员、1名工兵联络员 | FR-MG-0、E11-SR、战斗甲、急救包、SCP-1853、SCP-244-A |
| A | 6 | 2名 CBRN 组员、2名警戒员、1名医疗员、1名工兵联络员 | FR-MG-0、E11-SR、重型甲、MTF指挥官卡、急救包、SCP-1853、SCP-244-A |

| 字段 | 设计 |
|---|---|
| 刷新条件 | CON + BIO 同时活动，或场上 SCP-049/SCP-049-2 达到 CBRN 阈值 |
| 刷新地点 | MTF_SURFACE |
| 刷新主体 | NU-7 CBRN 排下属的一支代号作战小组 |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 对 Foundation、MTF、Scientists 和 Facility Guard Friendly；对 SCP、Chaos 和敌对 GOI Hostile |
| 攻击关系 | 对 SCP、Chaos 和敌对 GOI 允许主动伤害；对 Foundation、MTF、Scientists 和 Facility Guard 禁止伤害；小组内部禁止友伤 |
| 玩家目标 | 处理 CON + BIO 关联的 SCP-049、SCP-049-2 和事件锁定目标 |
| 基础模式 | 没有 CBRN 专属系统时，刷新、装备和广播完成后结束事件流程 |
| 可选系统 | CBRNProtocol 开启后，使用 Hint 显示污染目标，读取 SCP-049/SCP-049-2 状态，处理 SCP-244 雾区 |
| 随机代号 | 启动时从 NATO_A 到 NATO_Z 抽取一个代号，例如 NATO_E 对应 ECHO |
| 胜利 | 基础模式无独立胜利；CBRNProtocol 模式下，目标全部处理或至少一名成员撤离 |
| 失败 | 启动失败或小组全灭 |
| 清理 | 清除 CBRNProtocol、Hint、代号和关系；失败时恢复承载玩家 |

广播：

~~~text
注意。<link=" Attention "><split>机动特遣队 <color=#70C3FF>NU-7“落锤”</color> <color=#FFFF00>CBRN 排·ECHO 作战小组</color> 已进入设施。<link=" MtfUnit NU 7 C B R N Team Designated NATO_E HasEntered "><split><link=" AllRemaining ">建议所有幸存人员继续执行标准疏散方案，直至 NU-7 CBRN ECHO 小组抵达您所处的位置。<split>NU-7 CBRN ECHO 小组将报告 SCP 收容与生物危害状态。<link=" Report SCP And Biological Hazard Status ">
~~~

代号映射：

| 语音 | 文字 |
|---|---|
| NATO_A | ALPHA |
| NATO_B | BRAVO |
| NATO_C | CHARLIE |
| NATO_D | DELTA |
| NATO_E | ECHO |
| NATO_F | FOXTROT |
| NATO_G | GOLF |
| NATO_H | HOTEL |
| NATO_I | INDIA |
| NATO_J | JULIET |
| NATO_K | KILO |
| NATO_L | LIMA |
| NATO_M | MIKE |
| NATO_N | NOVEMBER |
| NATO_O | OSCAR |
| NATO_P | PAPA |
| NATO_Q | QUEBEC |
| NATO_R | ROMEO |
| NATO_S | SIERRA |
| NATO_T | TANGO |
| NATO_U | UNIFORM |
| NATO_V | VICTOR |
| NATO_W | WHISKEY |
| NATO_X | XRAY |
| NATO_Y | YANKEE |
| NATO_Z | ZULU |

### 5.2 Alpha-1“红右手”指挥安全行动

Event ID：FOUNDATION_ALPHA1_COMMAND
类型：Objective
实现层级：P1。

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

**设计目标：** 让Alpha-1处理基金会内部最重要的命令和核弹风险，而不是普通清场。

**设计理由：** Alpha-1的身份来自权限和任务保密。它应该追一个被授权的目标，守一段核弹流程，而不是看到任何人都开火。

**简要玩法：** 红右手从地表进入后，会先收到一份保密命令：可能是保护O5钥匙卡，也可能是把非法接近核弹的人赶走。小队要确认目标、控制核弹区域，并在必要时护送关键物品离开。其他基金会人员在没有被列入目标前不会受到攻击；一旦命令确认，Alpha-1才可以执行拘留或清除。任务完成后他们会撤回，不会顺路把设施所有人都处理掉。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 1 | 1名指挥安全员 | E11-SR、MTF指挥官卡、战斗甲、无线电 |
| D | 2 | 1名指挥安全员、1名警戒员 | E11-SR、MTF指挥官卡、战斗甲、急救包 |
| C | 3 | 1名指挥安全员、1名警戒员、1名核弹联络员 | FR-MG-0、MTF指挥官卡、战斗甲、无线电、急救包 |
| B | 4 | 1名指挥官、2名警戒员、1名核弹联络员 | FR-MG-0、E11-SR、重型甲、O5钥匙卡、无线电 |
| A | 5 | 1名指挥官、2名警戒员、1名核弹联络员、1名医疗员 | FR-MG-0、E11-SR、重型甲、O5钥匙卡、无线电、急救包 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | GOI 活动、核弹已解锁，或 Foundation 指挥链需要恢复 |
| 刷新地点 | MTF_SURFACE |
| 刷新主体 | Alpha-1（按人口编制表） |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 对 Foundation、MTF、Scientists 和 Facility Guard Friendly；对敌对 GOI Hostile；对 SCP 按 Foundation 关系 |
| 攻击关系 | 对敌对 GOI 和事件锁定 SCP 允许主动伤害；对 Foundation、MTF、Scientists 和 Facility Guard 禁止伤害；核弹拦截阶段只允许目标区域内的阻止动作；小组内部禁止友伤 |
| 玩家目标 | 处理敌对人类；在核弹已 Ready/Active 时前往 HCZ_NUKE 或 SURFACE_NUKE 拦截 |
| 事件系统 | 监听核弹控制杆、Starting、Stopping 和 Detonating；O5 Keycard 只作为真实钥匙卡使用 |
| 胜利 | 目标 GOI 清除且核弹未进入锁定，或至少一名成员完成核弹控制点占领 |
| 失败 | Alpha-1 全灭或核弹锁定 |
| 清理 | 清除核弹占领进度、关系覆盖和成员状态 |

广播：

~~~text
机动特遣队 <color=#003DCA>Alpha-1“红右手”</color> 已进入设施。<link=" MtfUnit Alpha 1 HasEntered "><split>所有存活单位立即向 MTF 团队报告。<link=" All Personnel Report to MtfUnit "><split>阻止未经授权的核弹启动。<link=" Stop Unauthorized Warhead Activation ">
~~~

### 5.3 Beta-7“疯帽商”生物危机响应

Event ID：FOUNDATION_BETA7_BIO
类型：Objective
实现层级：P1。

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

**设计目标：** 让Beta-7负责生物危机的收尾：压住049-2，再把049重新关回去。

**设计理由：** 这张卡的目标完全可以由游戏里的真实角色状态表达。049-2还活着时，队伍就不能说危机结束；不需要添加假感染条。

**简要玩法：** Beta-7从地表进入后，第一件事不是分散搜索，而是找到049-2最多的区域，把它们逐个压下去。等感染者数量降下来，小队再去确认SCP-049是否被重新收容。049还在外面时，Beta-7就必须留下来处理，不能只杀几个僵尸就宣布胜利。队伍全灭或净化开始时仍未完成，任务失败。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 2 | 1名生物员、1名护卫 | E11-SR、收容工程师卡、战斗甲、急救包 |
| D | 3 | 1名生物员、1名护卫、1名医疗员 | E11-SR、收容工程师卡、战斗甲、急救包×2 |
| C | 4 | 2名生物员、1名护卫、1名医疗员 | E11-SR、MTF指挥官卡、战斗甲、SCP-1853、急救包×2 |
| B | 5 | 2名生物员、1名护卫、1名医疗员、1名封锁员 | E11-SR、FR-MG-0、战斗甲、SCP-1853、SCP-244-A、急救包 |
| A | 6 | 2名生物员、2名护卫、1名医疗员、1名封锁员 | FR-MG-0、E11-SR、重型甲、SCP-1853、SCP-244-A、急救包×2 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | 场上 SCP-049-2 数量不少于6名 |
| 刷新地点 | MTF_SURFACE |
| 刷新主体 | Beta-7（按人口编制表） |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | Foundation Friendly；SCP-049 和 SCP-049-2 Hostile；其他 GOI 按 Foundation 关系 |
| 攻击关系 | 只对 SCP-049、SCP-049-2 和事件指定敌对 GOI 允许主动伤害；对 Foundation 人员禁止伤害；小组内部禁止友伤 |
| 玩家目标 | 处理场上的 SCP-049-2，重新收容 SCP-049 |
| 事件系统 | 直接读取 SCP-049 和 SCP-049-2 角色状态；不创建假的感染次数 |
| 胜利 | SCP-049 被重新收容且场上没有 SCP-049-2 |
| 失败 | Beta-7 全灭或回合结束 |
| 清理 | 清除目标计数、Hint 和标记 |

广播：

~~~text
机动特遣队 <color=#FFFF00>Beta-7“疯帽商”</color> 已进入设施。<link=" MtfUnit Beta 7 HasEntered "><split>检测到生物危害。收容程序启动。<link=" Biological Hazard Detected . Containment Procedure Initiated "><split><link=" AllRemaining ">建议所有幸存人员继续执行标准疏散方案，直至 Beta-7 小队抵达您所处的位置。
~~~

### 5.4 ETA-10“非礼勿视”视觉危机响应

Event ID：FOUNDATION_ETA10_VISUAL
类型：Objective
实现层级：P1。

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

**设计目标：** 让ETA-10处理“看见就会出事”的视觉危机，帮助其他人安全接近096或173。

**设计理由：** 这支队伍的特色是观察方式，而不是更大的枪。SCP-1344本身就是可以发给玩家、也会影响玩家行动的物品。

**简要玩法：** ETA-10从地表进入，先给队员分发视觉设备，再靠近被标记的096或173。没有设备的人不能随意冲进目标区域，因为一次误视就可能把整条走廊变成灾难。观察员负责确认目标位置，护卫负责挡住敌对人员；目标重新收容后，小队立即撤离，不会把所有普通玩家当成视觉危害处理。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 1 | 1名视觉观察员 | E11-SR、收容工程师卡、轻型甲、SCP-1344 |
| D | 2 | 1名视觉观察员、1名护卫 | E11-SR、收容工程师卡、战斗甲、SCP-1344、闪光弹 |
| C | 3 | 1名观察员、1名护卫、1名记录员 | E11-SR、MTF指挥官卡、战斗甲、SCP-1344、SCP-2176 |
| B | 4 | 2名观察员、1名护卫、1名医疗员 | E11-SR、FR-MG-0、战斗甲、SCP-1344、SCP-2176、急救包 |
| A | 5 | 2名观察员、2名护卫、1名指挥员 | FR-MG-0、E11-SR、重型甲、MTF指挥官卡、SCP-1344、SCP-2176 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | 场上存在 SCP-096 或 SCP-173 |
| 刷新地点 | MTF_SURFACE |
| 刷新主体 | ETA-10（按人口编制表） |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | Foundation Friendly；相关 SCP Hostile；其他 GOI 按 Foundation 关系 |
| 攻击关系 | 对目标 SCP 和正在破坏收容的敌对 GOI 允许主动伤害；对 Foundation 人员禁止伤害；不得把 SCP-1344 的视觉信息当作额外伤害判定；小组内部禁止友伤 |
| 玩家目标 | 重新收容 SCP-096 或 SCP-173，减少错误触发 |
| 事件系统 | SCP-1344 使用5秒，装备后不能正常取下；只使用真实透墙识别和失明代价 |
| 胜利 | 目标 SCP 被重新收容 |
| 失败 | ETA-10 全灭或目标被其他事件移除 |
| 清理 | 清除事件 Hint 和关系；不强制移除玩家已经装备的 SCP-1344 |

广播：

~~~text
机动特遣队 <color=#0096FF>ETA-10“非礼勿视”</color> 已进入设施。<link=" MtfUnit Eta 10 HasEntered "><split><link=" AllRemaining ">建议所有幸存人员继续执行标准疏散方案，直至 ETA-10 小队抵达您所处的位置。<split>禁止直视 SCP-096。<link=" Do Not Look At SCP 0 9 6 ">
~~~

### 5.5 Alpha-4“Pony Express”异常物运输回收

Event ID：FOUNDATION_ALPHA4_COURIER
类型：Objective
实现层级：P1；Site-02 的运输回收适配。

响应等级：L2（要求 D-LRC FinalLevel ≥ L2）。

**设计目标：** 让Alpha-4执行异常物运输和回收，把一件货安全送出去。

**设计理由：** Alpha-4的重点是异常物在路上，而不是护送几个普通人。一个会掉落、会被抢走的包裹能直接制造追逐。

**简要玩法：** Alpha-4从Gate A进入，先找到敌对组织正在转移的异常包裹。拿到包裹后，他们要选择一条不容易被堵死的路线，把东西带到交接点，再从地表离开。包裹持有者死亡，物品会落地，敌人可以抢走；Alpha-4不能把包裹藏起来后去参加别的战斗。只要货物完成交接并有成员撤离，任务结束。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 2 | 1名运输员、1名掩护员 | FSP-9、MTF特工卡、轻型甲、无线电 |
| D | 3 | 1名运输员、1名掩护员、1名证据员 | FSP-9、E11-SR、MTF特工卡、战斗甲、SCP-2176 |
| C | 4 | 1名运输员、2名掩护员、1名证据员 | E11-SR、MTF指挥官卡、战斗甲、SCP-2176、急救包 |
| B | 5 | 2名运输员、2名掩护员、1名交接员 | E11-SR、FR-MG-0、战斗甲、SCP-2176、无线电、急救包 |
| A | 6 | 2名运输员、2名掩护员、1名交接员、1名行动长 | FR-MG-0、E11-SR、MTF指挥官卡、重型甲、SCP-2176、无线电、急救包 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | CON/GOI Active 且已满足本卡 L2 响应等级，存在指定异常物或资料包；同一回合最多一次 |
| 刷新地点 | GATE_A_SURFACE |
| 刷新主体 | Alpha-4“Pony Express”运输回收小组 |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 对 Foundation、Scientists 和 Facility Guard Friendly；对持有目标的敌对 GOI、目标守卫和主动阻拦者 Hostile |
| 攻击关系 | 只对事件标记的目标守卫和敌对 GOI 允许主动伤害；对未武装 Foundation 人员和非目标平民禁止主动伤害；遭受攻击时允许自卫；小组内部禁止友伤 |
| 玩家目标 | 回收指定异常物，完成 GATE_A_SURFACE 交接并撤离 |
| 事件系统 | 使用 ItemObjective 记录物品归属、拾取、掉落、交接和 ESCAPE_SURFACE；原版物品直接使用 ItemType，Sample/资料包使用 Plugin Object |
| 胜利 | 目标物完成交接，且至少一名 Alpha-4 成员撤离 |
| 失败 | 目标物被摧毁、永久离场、交接计时结束或小组全灭 |
| 清理 | 删除目标标记、交接区、临时关系和未完成的 Plugin Object |

广播：

~~~text
机动特遣队 <color=#EE9A00>Alpha-4“Pony Express”</color> 已进入设施。<link=" MtfUnit Alpha 4 HasEntered "><split><link=" AllRemaining ">建议所有幸存人员继续执行标准疏散方案，直至 Alpha-4 小队抵达您所处的位置。<split>报告 SCP 收容状态。<link=" Report SCP Status ">
~~~

### 5.6 Delta-5“前线奔跑者”深度掩护回收

Event ID：FOUNDATION_DELTA5_SWEEP
类型：Objective
实现层级：P1。

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

**设计目标：** 让Delta-5抢在敌对GOI之前拿走它们想要的异常物。

**设计理由：** Delta-5是深度掩护和抢先回收，不是Epsilon-11的隐形版本。目标物和敌方持有者必须明确，调查就不能靠猜。

**简要玩法：** 事件导演（Director）会先确定一件敌对组织正在寻找的东西。Delta-5从地表或掩护点进入，尽量少开枪，先把货拿到手，再从另一条路线撤离。敌方会知道货物被抢，开始追着持有者跑；无关的科研人员和D级人员不会因为挡路就自动变成敌人。Delta-5把货送到交接区并离开后，任务完成。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 1 | 1名深度掩护回收员 | COM-18、MTF特工卡、轻型甲、SCP-1344 |
| D | 2 | 1名回收员、1名掩护员 | COM-18、FSP-9、MTF特工卡、轻型甲、SCP-2176 |
| C | 3 | 1名回收员、1名掩护员、1名交接员 | FSP-9、E11-SR、MTF特工卡、战斗甲、SCP-1344、SCP-2176 |
| B | 4 | 2名回收员、1名掩护员、1名交接员 | E11-SR、MTF指挥官卡、战斗甲、SCP-1344、SCP-2176、无线电 |
| A | 4 | 2名回收员、1名掩护员、1名行动长 | E11-SR、FR-MG-0、重型甲、SCP-1344、SCP-2176、无线电 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | GOI Active 且已满足本卡 L3 响应等级，存在被敌对 GOI 标记或正在运输的异常物/资料包 |
| 刷新地点 | GATE_A_SURFACE 或事件指定的 RANDOM_SAFE_ROOM |
| 刷新主体 | Delta-5“Front Runners”深度掩护细胞 |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 对 Foundation Friendly；对目标敌对 GOI 和目标守卫 Hostile；对无关人员 Neutral |
| 攻击关系 | 只对事件标记的目标守卫、敌对 GOI 和持有目标者允许主动伤害；不因“可疑”自动扩大伤害范围；小组内部禁止友伤 |
| 玩家目标 | 抢先取得目标物，避开无关交战，并把目标带到指定交接区 |
| 事件系统 | 使用 ItemObjective、深度掩护标记、路线和交接计时；净化区、核爆区和不可达房间不得入选 |
| 胜利 | 目标物先于敌对 GOI 完成交接，至少一名 Delta-5 成员撤离 |
| 失败 | 敌对 GOI 先完成交接、目标物被摧毁、计时结束或小组全灭 |
| 清理 | 清除目标物、掩护标记、路线 Hint、临时关系和交接状态 |

广播：

~~~text
机动特遣队 <color=#FFA07A>Delta-5“前线奔跑者”</color> 已进入设施。<link=" MtfUnit Delta 5 HasEntered "><split>检测到严重收容失效。<link=" Serious Containment Breach Detected "><split>所有人员远离设施出口。<link=" All Personnel Avoid Facility Exit ">
~~~

### 5.7 Gamma-5“红鲱鱼”AP-5 信息行动

Event ID：FOUNDATION_GAMMA5_AP5
类型：System/Objective
实现层级：P2。

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

**设计目标：** 让Gamma-5用假消息拖住敌人，同时守住一条真的撤离路线。

**设计理由：** 信息战的乐趣在于玩家拿到不同线索后会做出不同选择。假目标可以用可拾取的标牌表现，真假结果再用玩家自己的Hint补充。

**简要玩法：** Gamma-5从广播台附近进入，先把几件假情报牌放到不同路线，再把真正的撤离资料交给指定人员。其他玩家会看到互相矛盾的提示，有人会追着假目标跑，也有人会盯着拿着真实资料的人。Gamma-5不需要杀光追兵，只要真实资料被带到正确地点并有成员撤离，行动就算成功。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 1 | 1名信息员 | COM-18、MTF特工卡、轻型甲、无线电 |
| D | 2 | 1名信息员、1名掩护员 | COM-18、FSP-9、MTF特工卡、战斗甲、SCP-2176 |
| C | 3 | 1名信息员、1名掩护员、1名真目标联络员 | E11-SR、MTF指挥官卡、战斗甲、SCP-2176、无线电 |
| B | 4 | 2名信息员、1名掩护员、1名联络员 | E11-SR、FR-MG-0、战斗甲、SCP-2176、SCP-268、无线电 |
| A | 5 | 2名信息员、1名掩护员、1名联络员、1名安全员 | FR-MG-0、E11-SR、指挥/重型甲、SCP-2176、SCP-268、无线电 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | GOI 危机或敌对势力人数较多，每局最多1次 |
| 刷新地点 | EZ_INTERCOM |
| 刷新主体 | Gamma-5（按人口编制表） |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | Foundation Friendly；敌对 GOI Hostile |
| 攻击关系 | 对敌对 GOI 允许主动伤害；对 Foundation、人类幸存者和真实撤离路线保护对象禁止伤害；小组内部禁止友伤 |
| 玩家目标 | 建立错误情报，保护真实撤离路线 |
| 事件系统 | 使用个人 Hint、3个假目标房间和1个真目标房间；不伪造核弹和 Primary Wave 状态 |
| 胜利 | 真目标完成并至少一名成员撤离 |
| 失败 | 真目标被发现或 Gamma-5 全灭 |
| 清理 | 删除假目标、Hint、阶段状态和房间标记 |

广播：

~~~text
机动特遣队 <color=#8B4C39>Gamma-5“红鲱鱼”</color> 已进入设施。<link=" MtfUnit Gamma 5 HasEntered "><split>A P 5 协议已启动。<link=" A P 5 Protocol Initiated "><split>所有人员远离设施出口。<link=" All Personnel Avoid Facility Exit ">
~~~

### 5.8 基金会快速反应部队

Event ID：FOUNDATION_QRT
类型：SpawnOnly
实现层级：P0。

响应等级：L2（要求 D-LRC FinalLevel ≥ L2）。

**设计目标：** 提供一支能够马上补上缺口的快速反应队，让设施防线重新有人守。

**设计理由：** QRT的价值就是及时出现。它不应该为了显得特殊而背一件复杂任务物，刷新、装备和队友关系本身就足够。

**简要玩法：** QRT从地表进入，指挥者会告诉他们最需要支援的方向：可能是护住一扇门，也可能是把一群幸存者送到出口。队伍会先补最危险的缺口，而不是自己另开一条任务线；如果现场已经稳定，QRT就跟随基金会继续作战。刷新完成后事件调度可以结束，但玩家仍然留在回合里发挥作用。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 2 | 2名基础响应员 | E11-SR、MTF特工卡、战斗甲、急救包 |
| D | 3 | 2名基础响应员、1名医疗员 | E11-SR、MTF特工卡、战斗甲、急救包 |
| C | 4 | 3名基础响应员、1名小组长 | E11-SR、MTF指挥官卡、战斗甲、急救包、无线电 |
| B | 5 | 3名基础响应员、1名中士、1名小组长 | E11-SR、FR-MG-0、MTF指挥官卡、战斗甲、急救包、无线电 |
| A | 6 | 4名基础响应员、1名中士、1名指挥员 | E11-SR、FR-MG-0、重型甲、MTF指挥官卡、急救包、无线电 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | Head of Foundation/管理员调用，或高等级 Crisis 触发 |
| 刷新地点 | MTF_SURFACE |
| 刷新主体 | QRT（按人口编制表），从在线 Spectator 中选择 |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | Foundation Friendly；敌对 GOI 和 SCP Hostile |
| 攻击关系 | 对敌对 GOI 和 SCP 允许主动伤害；对 Foundation、MTF、Scientists 和 Facility Guard 禁止伤害；小组内部禁止友伤 |
| 玩家目标 | 补充防线和保护撤离路线 |
| 事件系统 | 默认没有独立系统；调用者可以指定 LoadoutProfile |
| 胜利 | 无独立胜利，刷新完成即结束事件流程 |
| 失败 | 可用观察者不足或角色转换失败 |
| 清理 | 启动失败时恢复玩家；成功后只保留正常事件关系 |

广播：

~~~text
<color=#40E0D0>快速反应部队警报。</color><link=" jam_040_2 Attention All Personnel . Foundation Backup Unit HasEntered "><split>后备小队正在赶来。<link=" Foundation Backup Unit Is On The Way "><split>所有单位保持警惕。<link=" All Personnel Stay Alert ">
~~~

### 5.9 Alpha-9“最后的希望”人形异常协同

Event ID：FOUNDATION_ALPHA9_SURFACE
类型：Objective
实现层级：P2。

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

**设计目标：** 让Alpha-9执行它最特别的任务：带着一个愿意合作的人形异常逃出设施。

**设计理由：** 如果Alpha-9只在核爆后清理地表，它和普通MTF没有区别。一个会走、会受伤、会被敌人抢走的合作目标，才让这支队伍有自己的味道。

**简要玩法：** Alpha-9从地表接应一名被批准合作的人形异常。这个目标可能是临时转为教程角色的玩家，也可能是被插件标记为合作对象的049-2。小队需要一路保护它，不能把它丢在身后自己冲到出口；敌对GOI可以截击，SCP也可能误把它当成普通人类。合作目标和至少一名Alpha-9成员一起到达地表后，事件完成。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 2 | 1名人形异常联络员、1名护送员 | E11-SR、MTF特工卡、战斗甲、SCP-2176 |
| D | 3 | 1名联络员、1名护送员、1名医疗员 | E11-SR、MTF特工卡、战斗甲、SCP-2176、急救包 |
| C | 4 | 1名联络员、2名护送员、1名医疗员 | E11-SR、MTF指挥官卡、战斗甲、SCP-1344、SCP-2176、急救包 |
| B | 4 | 1名联络员、2名护送员、1名掩护员 | E11-SR、FR-MG-0、战斗甲、SCP-1344、SCP-2176、急救包 |
| A | 5 | 1名联络员、2名护送员、1名掩护员、1名行动长 | FR-MG-0、E11-SR、重型甲、MTF指挥官卡、SCP-1344、SCP-2176 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | CON/GOI Active 且已满足本卡 L4 响应等级，存在被批准的合作人形异常目标；核弹未锁定 |
| 刷新地点 | GATE_B_SURFACE，随后前往目标所在房间 |
| 刷新主体 | Alpha-9“Last Hope”人形异常协同小组 |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 对 Foundation、Scientists 和协同目标 Friendly；对敌对 GOI、失控 SCP 和未标记人类 Hostile；协同目标不自动成为全体 SCP 的友军 |
| 攻击关系 | 对事件标记的敌对 GOI 和失控目标允许主动伤害；对协同目标、Foundation 人员和普通幸存者禁止伤害；小组内部禁止友伤 |
| 玩家目标 | 找到、保护并护送合作人形异常到 ESCAPE_SURFACE |
| 事件系统 | 通过 Tutorial 或 SCP-049-2 承载目标，使用临时 RelationMatrix、护送标记、AreaTrigger 和 EscapeAdapter；不把任意 SCP 永久改成友军 |
| 胜利 | 合作目标和至少一名 Alpha-9 成员完成地表撤离 |
| 失败 | 合作目标死亡、关系初始化失败、Alpha-9 全灭或核弹进入不可逆锁定 |
| 清理 | 清除协同目标标记、临时关系、护送路线、Hint 和承载玩家状态 |

广播：

~~~text
机动特遣队 <color=#082E54>Alpha-9“最后的希望”</color> 已进入设施。<link=" MtfUnit Alpha 9 HasEntered "><split><link=" AllRemaining ">建议所有幸存人员继续执行标准疏散方案，直至 Alpha-9 小队抵达您所处的位置。<split>报告 SCP 收容状态。<link=" Report SCP Status ">
~~~

### 5.10 Tau-5“轮回”复生行动

Event ID：FOUNDATION_TAU5_RECURSION
类型：Objective/System
实现层级：P2。

响应等级：L5（要求 D-LRC FinalLevel ≥ L5）。

**设计目标：** 让Tau-5处理奇术或灵能异常，并把有限复生变成玩家真正能感受到的代价。

**设计理由：** Tau-5的复生不能只是无限续杯。队伍每死一次，就应该离目标更近、资源更少，最后围绕一件具体异常物完成任务。

**简要玩法：** Tau-5进入设施后，要找到两件被奇术影响的异常物品。第一轮成员负责确认路线，后续队伍负责把物品搬到封锁区；如果整队阵亡，插件会从旁观者里重新选出同样规模的成员，但复生次数有限。物品被敌人抢走，Tau-5就得重新追。两件物品都封锁后，或者最后一名成员带着控制物撤离，事件结束。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 2 | 1名节点操作员、1名护卫 | E11-SR、MTF指挥官卡、战斗甲、SCP-244-A |
| D | 3 | 1名节点操作员、1名护卫、1名医疗员 | E11-SR、MTF指挥官卡、战斗甲、SCP-244-A、急救包 |
| C | 4 | 2名节点操作员、1名护卫、1名医疗员 | E11-SR、FR-MG-0、战斗甲、SCP-244-A、SCP-1853、急救包 |
| B | 4 | 2名节点操作员、1名护卫、1名复生记录员 | FR-MG-0、E11-SR、重型甲、SCP-244-A、SCP-1853、SCP-2176 |
| A | 5 | 2名节点操作员、1名护卫、1名复生记录员、1名指挥员 | FR-MG-0、E11-SR、重型甲、MTF指挥官卡、SCP-244-A、SCP-1853、SCP-2176 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | SYS/CON Active 且已满足本卡 L5 响应等级，存在奇术/灵能异常节点，且 Director 允许特殊复生 |
| 刷新地点 | MTF_SURFACE |
| 刷新主体 | Tau-5“Samsara”奇术节点响应小组 |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 对 Foundation、MTF、Scientists 和 Facility Guard Friendly；对奇术节点守卫、失控 SCP 和敌对 GOI Hostile |
| 攻击关系 | 只对节点守卫、失控 SCP 和敌对 GOI 允许主动伤害；对无关 Foundation 人员禁止伤害；复生成员沿用同一关系矩阵；小组内部禁止友伤 |
| 玩家目标 | 封锁或净化奇术/灵能异常节点，并在复生次数耗尽前完成节点争夺 |
| 事件系统 | 监听节点 AreaTrigger、交互进度和小队全灭；从 Spectator 重选同档成员，最多追加2轮；复生无敌窗口仅作为插件状态，不能改写原版复活波次 |
| 平衡 | 自定义复生不消费原版 Primary Wave 的 Influence 或 Respawn Token |
| 胜利 | 节点被封锁/净化，或至少一名成员携带节点控制权撤离 |
| 失败 | 复生次数耗尽、节点被敌方夺取或事件全灭 |
| 清理 | 清除节点、WaveIndex、复生计数、临时无敌、装备和回调 |

广播：

~~~text
<color=red>紧急响应。</color><link=" Emergency "><split>机动特遣队 <color=#8B1A1A>Tau-5“轮回”</color> 已进入设施。<link=" Emergency MtfUnit Tau 5 HasEntered "><split>收容程序启动。<link=" Containment Procedure Initiated ">
~~~

### 5.11 Epsilon-11 常规清扫

Event ID：FOUNDATION_E11_SWEEP
类型：SpawnOnly/Objective
实现层级：P0。

响应等级：L2（要求 D-LRC FinalLevel ≥ L2）。

**设计目标：** 作为最普通、最可靠的基金会清扫队，处理眼前的SCP和敌对武装。

**设计理由：** Epsilon-11不需要每次都背一套复杂机制。它应该是其他特殊MTF的基准：进场、清理、护送、撤离。

**简要玩法：** 九尾狐从地表进入，先确认哪里最危险，再沿着设施里的真实路线推进。有人负责盯SCP，有人保护科研人员和D级人员前往出口；如果混沌或其他GOI在路上出现，队伍会先处理这些直接威胁。任务完成的标准由本次事件决定，可能是守住一扇门，也可能是护送目标逃生，但不会要求他们去找一个从来不存在的终端。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 2 | 1名列兵、1名中士 | E11-SR、MTF特工卡、战斗甲、急救包 |
| D | 3 | 2名列兵、1名中士 | E11-SR、MTF特工卡、战斗甲、急救包 |
| C | 4 | 2名列兵、1名中士、1名指挥员 | E11-SR、MTF指挥官卡、战斗甲、急救包、无线电 |
| B | 5 | 3名列兵、1名中士、1名指挥员 | E11-SR、FR-MG-0、MTF指挥官卡、战斗甲、急救包、无线电 |
| A | 6 | 4名列兵、1名中士、1名指挥员 | E11-SR、FR-MG-0、重型甲、MTF指挥官卡、急救包、无线电 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | 普通 CON 危机或 Director 选择基础 Foundation 响应 |
| 刷新地点 | MTF_SURFACE |
| 刷新主体 | Epsilon-11（按人口编制表） |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | Foundation Friendly；SCP、Chaos 和 GOI Hostile |
| 攻击关系 | 对 SCP、Chaos 和敌对 GOI 允许主动伤害；对 Foundation、MTF、Scientists、Facility Guard 和待救援人员禁止伤害；小组内部禁止友伤 |
| 玩家目标 | 处理 D-Class、阻止 SCP 外逃、协助 Scientist 撤离 |
| 事件系统 | 默认无特殊系统，使用原版击杀、收容和逃脱 |
| 胜利 | SpawnOnly 模式无独立胜利；Objective 模式按配置判定 |
| 失败 | 启动失败或小队全灭 |
| 清理 | 清除自定义承载状态 |

广播：

~~~text
机动特遣队 <color=#70C3FF>Epsilon-11</color> 已进入设施。<link=" MtfUnit Epsilon 11 HasEntered "><split><link=" AllRemaining ">建议所有幸存人员继续执行标准疏散方案，直至 Epsilon-11 小队抵达您所处的位置。<split>报告 SCP 收容状态。<link=" Report SCP Status ">
~~~

### 5.12 Zeta-9“鼹鼠”地下渗透

Event ID：FOUNDATION_ZETA9_MOLE_RATS
类型：Objective/System
实现层级：P2。

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

**设计目标：** 让Zeta-9处理地下和封闭路线里的异常，让“鼹鼠”真的体现在走法上。

**设计理由：** Zeta-9的特色是地下环境和不稳定路线。用具体房间、门和一件小型定位物就够了，不需要给地图打洞。

**简要玩法：** Zeta-9从核弹井或电梯区域进入，带着定位物沿地下路线走。队伍要在三个房间里依次找到目标物，确认路线没有被敌对组织截断，再回到入口。定位物掉了，下一段路线就不会开放；有人被困或全队撤散，任务会停在当前阶段。完成三个房间后，他们把定位物带回交接处，行动结束。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 1 | 1名地下侦察员 | E11-SR、MTF特工卡、轻型甲、SCP-1344 |
| D | 2 | 1名地下侦察员、1名锚定员 | E11-SR、MTF特工卡、战斗甲、SCP-2176 |
| C | 3 | 1名侦察员、1名锚定员、1名护卫 | E11-SR、MTF指挥官卡、战斗甲、SCP-1344、SCP-2176 |
| B | 4 | 2名侦察员、1名锚定员、1名护卫 | E11-SR、FR-MG-0、战斗甲、SCP-1344、SCP-2176、SCP-244-A |
| A | 5 | 2名侦察员、1名锚定员、1名护卫、1名医疗员 | FR-MG-0、E11-SR、重型甲、SCP-1344、SCP-2176、SCP-244-A、急救包 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | HCZ 或 SYS 危机，HCZ 仍可访问 |
| 刷新地点 | HCZ_NUKE 或 HCZ 电梯区域 |
| 刷新主体 | Zeta-9（按人口编制表） |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | Foundation Friendly；SCP、Chaos 和 GOI Hostile |
| 攻击关系 | 对 SCP、Chaos 和敌对 GOI 允许主动伤害；对 Foundation、MTF、Scientists 和 Facility Guard 禁止伤害；小组内部禁止友伤 |
| 玩家目标 | 从地下路线进入3个指定房间并处理目标 |
| 事件系统 | 使用固定房间连接和短距离传送点模拟地下穿行；传送点不能穿墙，目标点不能位于核爆/净化区 |
| 胜利 | 3个地下目标完成并返回 HCZ_NUKE |
| 失败 | 全灭、目标房间失效或计时结束 |
| 清理 | 删除传送点、目标状态和 Hint |

广播：

~~~text
机动特遣队 <color=#B8860B>Zeta-9“鼹鼠”</color> 已进入设施。<link=" MtfUnit Zeta 9 HasEntered "><split><link=" AllRemaining ">建议所有幸存人员继续执行标准疏散方案，直至 Zeta-9 小队抵达您所处的位置。<split>检测到严重收容失效。<link=" Serious Containment Breach Detected ">
~~~

### 5.13 Psi-7“Home Improvement”异常建筑处理

Event ID：FOUNDATION_PSI7_ENGINEERING
类型：Objective
实现层级：P1。

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

**设计目标：** 让Psi-7处理一处异常建筑空间，而不是把它写成普通发电机维修队。

**设计理由：** Site-02没有可编辑的异常房屋，所以把“建筑”定义成一组实际房间，再用一件可拾取的封锁物告诉玩家这里正在处理什么。

**简要玩法：** Psi-7从地表进入一组被判定为异常的房间。第一步是把封锁物带到入口，防止其他人继续进入；第二步是在房间里完成勘察；最后把封锁物放回交接点，宣布这片空间暂时安全。敌对GOI可以把封锁物拿走，房间里的SCP也会让他们无法安静工作。任务的结果是封存或放弃这组房间，而不是修改地图的墙壁。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 1 | 1名建筑调查员 | COM-18、收容工程师卡、轻型甲、SCP-2176 |
| D | 2 | 1名调查员、1名封锁员 | COM-18、E11-SR、收容工程师卡、战斗甲、SCP-2176 |
| C | 3 | 1名调查员、1名封锁员、1名工程员 | E11-SR、MTF特工卡、战斗甲、SCP-2176、SCP-244-A |
| B | 4 | 1名调查员、2名工程员、1名护卫 | E11-SR、FR-MG-0、收容工程师卡、战斗甲、SCP-2176、SCP-244-A、急救包 |
| A | 5 | 1名调查员、2名工程员、1名护卫、1名指挥员 | FR-MG-0、E11-SR、重型甲、MTF指挥官卡、SCP-2176、SCP-244-A、急救包 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | CON/SYS Active 且已满足本卡 L3 响应等级，且配置的异常建筑房间组合仍可访问 |
| 刷新地点 | GATE_A_SURFACE |
| 刷新主体 | Psi-7“Home Improvement”异常建筑处理小组 |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 对 Foundation、MTF、Scientists 和 Facility Guard Friendly；对异常建筑内的失控目标和主动阻拦的敌对 GOI Hostile |
| 攻击关系 | 只对事件标记的建筑守卫、异常目标和敌对 GOI 允许主动伤害；对未标记 Foundation 人员禁止伤害；小组内部禁止友伤 |
| 玩家目标 | 完成异常建筑勘察、隔离和封存/拆除三个阶段 |
| 事件系统 | 使用 AreaTrigger、Door/Room 状态、灯光状态、InteractionObjective 和 TimerService；拆除结果记录为 Plugin Object 状态，不改写地图几何 |
| 胜利 | 三阶段完成且异常建筑被封存或拆除 |
| 失败 | 小组全灭、目标房间失效、建筑扩散计时结束或回合结束 |
| 清理 | 清除异常建筑标记、临时门灯状态、SCP-2176 区域和 Hint；保留真实门/发电机的原版状态 |

广播：

~~~text
机动特遣队 <color=#9370DB>Psi-7“Home Improvement”</color> 已进入设施。<link=" MtfUnit Psi 7 HasEntered "><split>设施系统故障已确认。<link=" Facility System Failure Detected "><split>收容程序启动。<link=" Containment Procedure Initiated ">
~~~

### 5.14 Sigma-9“Valkyries”空中支援标定

Event ID：FOUNDATION_SIGMA9_RECON
类型：Objective
实现层级：P1。

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

**设计目标：** 让Sigma-9做地表空中支援的前进标定，把它和普通室内侦察区分开。

**设计理由：** Sigma-9有空中分队背景，但Site-02里没有可驾驶直升机。让玩家带着无线电标定器守住一块地表区域，插件再模拟一次远程支援，强度和边界都更好控制。

**简要玩法：** Sigma-9从地表入口进入，找到敌对GOI集结点或空中异常的目标位置。标定员要拿着标定器站在指定区域里保持信号，队友则负责挡住前来打断的人。信号完成后，插件会在那片区域打出一次短暂照明、压制或范围打击；支援落下后，队伍立刻撤离。标定失败时不会凭空生成一架飞机继续撞地图。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 1 | 1名地表标定员 | COM-18、MTF特工卡、轻型甲、无线电 |
| D | 2 | 1名标定员、1名观察员 | COM-18、E11-SR、MTF特工卡、轻型甲、SCP-2176 |
| C | 3 | 1名标定员、1名观察员、1名护卫 | E11-SR、MTF指挥官卡、战斗甲、SCP-2176、无线电 |
| B | 4 | 1名标定员、1名观察员、1名护卫、1名通信员 | E11-SR、FR-MG-0、战斗甲、SCP-2176、无线电、急救包 |
| A | 4 | 1名标定员、1名观察员、1名护卫、1名支援员 | FR-MG-0、E11-SR、重型甲、SCP-2176、无线电、急救包 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | GOI/CON Active 且已满足本卡 L3 响应等级，且地表存在敌对集结点或空中异常标记 |
| 刷新地点 | GATE_A_SURFACE |
| 刷新主体 | Sigma-9“Valkyries”前进空中支援标定小组 |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 对 Foundation、MTF、Scientists 和 Facility Guard Friendly；对地表敌对 GOI、异常空中目标和事件标记守卫 Hostile |
| 攻击关系 | 只对事件标记的地表目标允许主动伤害；未完成标定前不扩大交战范围；对 Foundation 人员禁止伤害；小组内部禁止友伤 |
| 玩家目标 | 在标定区保持有效信号，触发一次远程空中支援，并安全撤离 |
| 事件系统 | 使用 SurfaceAreaTrigger、LineOfSight、Radio 状态和 30 秒 TimerService；RemoteSupportAdapter 只模拟照明/压制/区域伤害，不生成可驾驶载具 |
| 胜利 | 支援效果成功落地且至少一名成员撤离 |
| 失败 | 标定中断、目标离开地表、全灭或计时结束 |
| 清理 | 清除目标标记、标定区、支援回调、区域效果和 Radio Hint |

广播：

~~~text
机动特遣队 <color=#708090>Sigma-9“Valkyries”</color> 已进入设施。<link=" MtfUnit Sigma 9 HasEntered "><split><link=" AllRemaining ">建议所有幸存人员继续执行标准疏散方案，直至 Sigma-9 小队抵达您所处的位置。<split>报告设施状态。<link=" Report Facility Status ">
~~~

### 5.15 NU-7 步兵连设施夺回

Event ID：FOUNDATION_NU7_INFANTRY_ASSAULT
类型：Objective
实现层级：P1；NU-7 营级编制的步兵分支适配。

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

**设计目标：** 让NU-7的步兵分支专门处理武装GOI入侵和设施夺回。

**设计理由：** NU-7是营级武装力量，不能每次都缩成一支普通四人清场队。步兵分支应该面对的是拿枪的人、被占领的区域和设施控制权。

**简要玩法：** NU-7步兵从地表冲进被敌对GOI占据的区域。前排负责压住火力，后排负责清理通道；当区域里的敌人被赶走后，小队还要留在里面守住一段时间，防止对方马上反扑。无关的科研人员和未武装D级人员可以从旁边经过，不会因为站在区域里就自动变成目标。区域夺回后，步兵可以撤回地表。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 2 | 1名步兵、1名火力支援员 | E11-SR、MTF特工卡、战斗甲、高爆手雷 |
| D | 3 | 2名步兵、1名火力支援员 | E11-SR、MTF特工卡、战斗甲、高爆手雷、急救包 |
| C | 4 | 2名步兵、1名压制员、1名医疗员 | E11-SR、FR-MG-0、MTF指挥官卡、战斗甲、高爆手雷、急救包 |
| B | 5 | 3名步兵、1名压制员、1名指挥员 | FR-MG-0、E11-SR、重型甲、MTF指挥官卡、高爆手雷、急救包 |
| A | 6 | 3名步兵、1名压制员、1名爆破员、1名指挥/医疗员 | FR-MG-0、E11-SR、重型甲、MTF指挥官卡、高爆手雷、急救包、SCP-1853 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | GOI Active 且已满足本卡 L4 响应等级，且指定区域存在至少4名武装敌对人类或设施夺取标记 |
| 刷新地点 | MTF_SURFACE |
| 刷新主体 | NU-7 步兵分支；按人口档位表现为排级至连级部署 |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 对 Foundation、MTF、Scientists 和 Facility Guard Friendly；对事件标记的敌对 GOI 和武装暴乱者 Hostile；对 SCP 仅按任务标记或自卫处理 |
| 攻击关系 | 只对事件标记的敌对 GOI、武装暴乱者和主动攻击者允许主动伤害；对未武装平民与无关 Foundation 人员禁止主动伤害；小组内部禁止友伤 |
| 玩家目标 | 夺回指定区域，清除标记目标并完成占领计时 |
| 事件系统 | 使用 AreaTrigger、敌对目标清单、人数优势判定和 60 秒 TimerService；不创建虚假区域占领阵营 |
| 胜利 | 目标区域被夺回且占领计时完成 |
| 失败 | 小组全灭、目标区域失效或敌对 GOI 在时限内重新夺回区域 |
| 清理 | 清除区域标记、目标清单、占领进度、Hint 和临时关系 |

广播：

~~~text
机动特遣队 <color=#70C3FF>NU-7“落锤”步兵分支</color> 已进入设施。<link=" MtfUnit Nu 7 HasEntered "><split>检测到严重收容失效。<link=" Serious Containment Breach Detected "><split><link=" AllRemaining ">建议所有幸存人员继续执行标准疏散方案，直至 NU-7 步兵分支抵达您所处的位置。
~~~

### 5.16 NU-7 战斗工兵响应

Event ID：FOUNDATION_NU7_ENGINEER_RESPONSE
类型：Objective
实现层级：P1；NU-7 战斗工兵排适配。

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

**设计目标：** 让NU-7工兵把被破坏的门和发电机重新交回基金会控制。

**设计理由：** 工兵已经有真实对象可以处理，Generator和Door都能在游戏里看到、操作和监听，没必要再叫一个抽象节点。

**简要玩法：** 工兵从地表进入后，先去最影响路线的那扇门或那台发电机。操作员需要站在旁边持续工作，警戒员负责挡住破坏者；敌人一旦把工兵赶走，修复就会停下来。两个设施对象恢复后，工兵可以把工程记录带回地表，任务结束。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 1 | 1名战斗工兵 | COM-18、收容工程师卡、轻型甲、SCP-2176 |
| D | 2 | 1名战斗工兵、1名警戒员 | E11-SR、收容工程师卡、战斗甲、SCP-2176 |
| C | 3 | 1名工兵、1名警戒员、1名医疗员 | E11-SR、MTF特工卡、战斗甲、SCP-2176、急救包 |
| B | 4 | 2名工兵、1名警戒员、1名通信员 | E11-SR、FR-MG-0、收容工程师卡、战斗甲、SCP-2176、无线电 |
| A | 5 | 2名工兵、1名警戒员、1名通信员、1名护卫 | FR-MG-0、E11-SR、重型甲、MTF指挥官卡、SCP-2176、无线电、急救包 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | SYS/CON Active 且已满足本卡 L3 响应等级，且至少一个 Door、Generator 或设施节点被标记为损坏/封锁 |
| 刷新地点 | GATE_A_SURFACE 或 EZ_INTERCOM |
| 刷新主体 | NU-7 战斗工兵排 |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 对 Foundation、MTF、Scientists 和 Facility Guard Friendly；对破坏节点的敌对 GOI Hostile；对无关 SCP Neutral，除非其进入目标区造成威胁 |
| 攻击关系 | 对事件标记的破坏者和目标区内主动攻击者允许主动伤害；保护操作员和未武装人员；小组内部禁止友伤 |
| 玩家目标 | 完成两个设施节点的修复、封锁或重新上锁 |
| 事件系统 | 使用 UnlockingGenerator、OpeningGenerator、Door 交互、AreaTrigger 和阶段计时；不修改地图文件，不伪造发电机已激活结果 |
| 胜利 | 两个节点完成并至少一名工兵存活 |
| 失败 | 节点不可用、交互连续中断超过时限或小组全灭 |
| 清理 | 清除工程标记、临时门状态、交互回调、Hint 和关系覆盖 |

广播：

~~~text
机动特遣队 <color=#70C3FF>NU-7“落锤”战斗工兵排</color> 已进入设施。<link=" MtfUnit Nu 7 HasEntered "><split>设施系统故障已确认。<link=" Facility System Failure Detected "><split>修复程序启动。<link=" Repair Procedure Initiated ">
~~~

### 5.17 NU-7 核武器安全分支

Event ID：FOUNDATION_NU7_NWS_SECURITY
类型：Objective
实现层级：P1；NU-7 核武器专家组适配。

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

**设计目标：** 让NU-7核武器专家组专门处理核弹控制权被敌对GOI争夺的情况。

**设计理由：** 核武器安全任务已经有非常明确的游戏对象：控制杆、核弹状态和核弹室。把目标写清楚，比给队伍增加一个假核弹终端更可靠。

**简要玩法：** NWS小组从地表进入核弹区域，先确认核弹现在是待机、启动还是已经进入不可逆阶段。有人守控制杆，有人拦截试图靠近的敌对人员；如果控制区失守，核弹流程就可能继续向前走。小队要么把非法启动压下来，要么保护合法的基金会操作，最后在核弹室外完成撤离。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 1 | 1名核武器安全员 | E11-SR、MTF指挥官卡、战斗甲、无线电 |
| D | 2 | 1名核武器安全员、1名近身警戒员 | E11-SR、MTF指挥官卡、战斗甲、无线电 |
| C | 3 | 1名核武器安全员、1名警戒员、1名医疗员 | FR-MG-0、MTF指挥官卡、战斗甲、无线电、急救包 |
| B | 4 | 1名核武器安全员、2名警戒员、1名核弹联络员 | FR-MG-0、E11-SR、重型甲、O5钥匙卡、无线电 |
| A | 5 | 1名核武器安全员、2名警戒员、1名核弹联络员、1名医疗员 | FR-MG-0、E11-SR、重型甲、O5钥匙卡、无线电、急救包 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | 核弹处于 Ready/Starting，或 GOI 正在非法争夺核弹控制权；响应等级至少 L4 |
| 刷新地点 | MTF_SURFACE，目标为 HCZ_NUKE 或 SURFACE_NUKE |
| 刷新主体 | NU-7 核武器专家组与近身警戒分队 |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 对 Foundation、MTF、Scientists 和 Facility Guard Friendly；对非法操作员与进入控制区的敌对 GOI Hostile；对 SCP 仅在其威胁核武器时交战 |
| 攻击关系 | 只对非法操作员、事件标记的控制区入侵者和主动攻击者允许主动伤害；对合法操作人员与未武装人员禁止主动伤害；小组内部禁止友伤 |
| 玩家目标 | 控制核弹区域，完成 Warhead 锁定/取消或保护合法启动流程 |
| 事件系统 | 使用 Warhead.IsLocked、启动/停止/爆炸事件、控制区 AreaTrigger 和操作员清单；最终30秒锁定等原版限制优先于事件奖励 |
| 胜利 | 核弹流程被安全锁定/取消，或合法启动完成并由 Foundation 取得控制权 |
| 失败 | 核弹爆炸、控制区失守、流程进入不可逆阶段或小组全灭 |
| 清理 | 解除控制区、操作员清单、临时关系和广播回调，不逆转已发生的爆炸 |

广播：

~~~text
机动特遣队 <color=#70C3FF>NU-7“落锤”核武器安全分支</color> 已进入设施。<link=" MtfUnit Nu 7 HasEntered "><split>阻止未经授权的核弹启动。<link=" Stop Unauthorized Warhead Activation ">
~~~

### 5.18 Mu-4“Debuggers”电子异常响应

Event ID：FOUNDATION_MU4_CYBER_RESPONSE
类型：Objective
实现层级：P1；电子传输异常适配。

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

**设计目标：** 让Mu-4处理异常电子设备，但让玩家实际拿的是一件会被抢走的电子模块。

**设计理由：** 游戏里的电脑设备可以作为地点，但“网络节点”本身不是玩家手里的东西。用大号硬币做模块，玩家就能理解为什么要带它、守它。

**简要玩法：** Mu-4从广播台附近进入，寻找两个被异常信号影响的模块。每找到一个模块，队员都要把它带回交接处，途中不能让敌对GOI抢走。模块带回后，插件才会把对应的广播台或改枪台恢复正常。两件模块都交回，Mu-4就完成回收，不会为了一个普通断电事件在全图搜索。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 1 | 1名电子异常技师 | COM-18、MTF特工卡、轻型甲、SCP-2176 |
| D | 2 | 1名技师、1名安全员 | COM-18、E11-SR、MTF特工卡、战斗甲、SCP-2176 |
| C | 3 | 1名技师、1名安全员、1名记录员 | E11-SR、MTF指挥官卡、战斗甲、SCP-2176、无线电 |
| B | 4 | 2名技师、1名安全员、1名记录员 | E11-SR、FR-MG-0、战斗甲、SCP-2176、无线电、急救包 |
| A | 4 | 2名技师、1名安全员、1名记录员 | FR-MG-0、E11-SR、MTF指挥官卡、重型甲、SCP-2176、无线电、急救包 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | SYS Active 且已满足本卡 L3 响应等级，且存在两个被标记的异常 Intercom、Workstation 或传输节点 |
| 刷新地点 | EZ_INTERCOM |
| 刷新主体 | Mu-4“Debuggers”电子异常响应小组 |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 对 Foundation、MTF、Scientists 和 Facility Guard Friendly；对篡改节点的敌对 GOI Hostile；对未标记人员 Neutral |
| 攻击关系 | 只对事件标记的篡改者、目标守卫和主动攻击者允许主动伤害；对操作终端的无武装人员禁止主动伤害；小组内部禁止友伤 |
| 玩家目标 | 完成两个电子节点的隔离、读取和恢复，并带回异常日志 |
| 事件系统 | 使用 Intercom/Workstation 状态、InteractionObjective、ItemObjective 和 TimerService；异常日志使用 Plugin Object，不能冒充原版物品 |
| 胜利 | 两个节点恢复，日志交回 EZ_INTERCOM，至少一名成员存活 |
| 失败 | 节点被摧毁、日志永久丢失、计时结束或小组全灭 |
| 清理 | 清除电子节点标记、日志对象、终端回调和临时关系 |

广播：

~~~text
机动特遣队 <color=#708090>Mu-4“Debuggers”</color> 已进入设施。<link=" MtfUnit Mu 4 HasEntered "><split>设施系统故障已确认。<link=" Facility System Failure Detected "><split>报告设施状态。<link=" Report Facility Status ">
~~~

### 5.19 Kappa-10“Skynet”网络异常处理

Event ID：FOUNDATION_KAPPA10_CYBER_ANOMALY
类型：Objective/System
实现层级：P2；AIC/网络异常的插件系统。

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

**设计目标：** 让Kappa-10处理一台被异常智能接管的设备或一段被污染的研究资料。

**设计理由：** Kappa-10涉及AIC和网络异常，但玩家不可能真的走进网络。把网络入侵转成模块和资料的拾取、验证、交接，玩法清楚，插件也能控制范围。

**简要玩法：** Kappa-10进入广播台区域后，要先找到被异常智能控制的网络模块，再找一份记录异常行为的录音带。队员需要把模块带到指定改枪台附近完成验证，验证期间模块不能离开手里太远；敌对GOI可以抢走模块，让验证重新开始。模块和记录都安全交回后，异常会话才会被切断，Kappa-10随后撤离。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 1 | 1名 AIC 联络员 | COM-18、科研主管卡、轻型甲、SCP-2176 |
| D | 2 | 1名 AIC 联络员、1名网络安全员 | COM-18、E11-SR、科研主管卡、战斗甲、SCP-2176 |
| C | 3 | 1名联络员、1名网络安全员、1名研究员 | E11-SR、MTF特工卡、战斗甲、SCP-2176、SCP-268 |
| B | 4 | 1名联络员、2名网络安全员、1名研究员 | E11-SR、FR-MG-0、MTF指挥官卡、战斗甲、SCP-2176、SCP-268、无线电 |
| A | 4 | 1名联络员、2名网络安全员、1名研究员 | FR-MG-0、E11-SR、重型甲、MTF指挥官卡、SCP-2176、SCP-268、急救包 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | SYS Active 且已满足本卡 L4 响应等级，且存在 AIC、研究网络或异常会话标记 |
| 刷新地点 | EZ_INTERCOM |
| 刷新主体 | Kappa-10“Skynet”AIC 联络与网络异常小组 |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 对 Foundation、MTF、Scientists 和 Facility Guard Friendly；对被标记的 AIC 载体、网络守卫和敌对 GOI Hostile；对普通玩家 Neutral |
| 攻击关系 | 只对事件标记目标和主动攻击者允许主动伤害；对无关科研人员与未武装人员禁止主动伤害；小组内部禁止友伤 |
| 玩家目标 | 隔离网络异常，完成双终端验证并取得会话控制权 |
| 事件系统 | 使用 AICSession、Workstation、InteractionObjective、权限临时覆盖和阶段计时；所有网络状态均为插件对象，不能宣称玩家进入真实网络空间 |
| 胜利 | 会话被隔离并完成验证，至少一名成员撤离或交回控制权 |
| 失败 | 异常会话扩散到未标记终端、验证超时或小组全灭 |
| 清理 | 恢复临时终端权限、清除 AICSession、Hint、广播和阶段回调 |

广播：

~~~text
机动特遣队 <color=#708090>Kappa-10“Skynet”</color> 已进入设施。<link=" MtfUnit Kappa 10 HasEntered "><split>设施系统故障已确认。<link=" Facility System Failure Detected "><split>报告设施状态。<link=" Report Facility Status ">
~~~

### 5.20 Lambda-5“White Rabbits”现实稳定行动

Event ID：FOUNDATION_LAMBDA5_REALITY_STABILIZATION
类型：Objective/System
实现层级：P2；现实稳定插件系统。

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

**设计目标：** 让Lambda-5处理两件会让路线错乱的现实异常物品。

**设计理由：** 空间异常不需要真的改地图。只要两件可搬运物品分别放在两个安全房间，玩家就能直观看到异常物被守住、搬走和重新定位。

**简要玩法：** Lambda-5进入设施后，会得到两处异常物品的位置。小队先把第一只雾罐带到指定房间，稳定一段时间，再把第二只带到另一边；途中敌人可以把罐子抢走，或者故意把它丢到错误的房间。两件物品都稳定后，插件才会打开一个很短的异常通道，让队伍离开危险路线。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 2 | 1名现实锚定员、1名护卫 | E11-SR、MTF特工卡、战斗甲、SCP-244-A |
| D | 3 | 1名锚定员、1名护卫、1名记录员 | E11-SR、MTF特工卡、战斗甲、SCP-244-A、SCP-2176 |
| C | 4 | 2名锚定员、1名护卫、1名医疗员 | E11-SR、MTF指挥官卡、战斗甲、SCP-244-A、SCP-2176、急救包 |
| B | 4 | 2名锚定员、1名护卫、1名通信员 | E11-SR、FR-MG-0、战斗甲、SCP-244-A、SCP-2176、SCP-268 |
| A | 5 | 2名锚定员、1名护卫、1名通信员、1名指挥员 | FR-MG-0、E11-SR、重型甲、MTF指挥官卡、SCP-244-A、SCP-2176、SCP-268 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | SYS/CON Active 且已满足本卡 L4 响应等级，且存在两个可达的现实不稳定节点 |
| 刷新地点 | MTF_SURFACE |
| 刷新主体 | Lambda-5“White Rabbits”现实稳定小组 |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 对 Foundation、MTF、Scientists 和 Facility Guard Friendly；对节点内失控目标和敌对 GOI Hostile；对普通 SCP 按当前任务标记处理 |
| 攻击关系 | 只对事件标记的节点守卫和主动攻击者允许主动伤害；对无关 Foundation 人员禁止主动伤害；小组内部禁止友伤 |
| 玩家目标 | 校准两个现实节点，使设施路线恢复稳定 |
| 事件系统 | 使用白名单 RoomPair、AreaTrigger、InteractionObjective 和 TimerService；连接关闭时玩家回到已验证房间，不允许任意传送 |
| 胜利 | 两个节点稳定并持续 30 秒 |
| 失败 | 节点超时、目标房间被净化/核爆覆盖或小组全灭 |
| 清理 | 关闭 RoomPair、清除节点、传送回调、Hint 和临时关系 |

广播：

~~~text
机动特遣队 <color=#9370DB>Lambda-5“White Rabbits”</color> 已进入设施。<link=" MtfUnit Lambda 5 HasEntered "><split>检测到严重收容失效。<link=" Serious Containment Breach Detected "><split>收容程序启动。<link=" Containment Procedure Initiated ">
~~~

### 5.21 Theta-90“Angle Grinders”拓扑异常处理

Event ID：FOUNDATION_THETA90_TOPOLOGY
类型：Objective/System
实现层级：P2；异常拓扑插件系统。

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

**设计目标：** 让Theta-90处理一条走不对就会回到原点的异常路线。

**设计理由：** 拓扑异常最容易写成空气中的“锚点”。给队伍两枚实际可拾取的路线标记，玩家至少知道自己在找什么、谁手里的东西必须被保护。

**简要玩法：** Theta-90从随机安全房间进入异常路线，先找到第一枚路线标记，再沿着指定门走到第二个房间。标记必须按顺序带到两个位置，少带一枚或顺序错了，路线就不会闭合。敌对玩家可以抢走标记，让小队重新找回。两个标记归位后，循环走廊恢复正常，队伍从入口撤离。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 1 | 1名拓扑调查员 | COM-18、收容工程师卡、轻型甲、SCP-2176 |
| D | 2 | 1名调查员、1名锚定员 | E11-SR、收容工程师卡、战斗甲、SCP-2176 |
| C | 3 | 1名调查员、1名锚定员、1名护卫 | E11-SR、MTF特工卡、战斗甲、SCP-2176、SCP-244-A |
| B | 4 | 1名调查员、2名锚定员、1名护卫 | E11-SR、FR-MG-0、收容工程师卡、战斗甲、SCP-2176、SCP-244-A、无线电 |
| A | 4 | 1名调查员、2名锚定员、1名护卫 | FR-MG-0、E11-SR、MTF指挥官卡、重型甲、SCP-2176、SCP-244-A、无线电 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | CON Active 且已满足本卡 L4 响应等级，且存在可用的拓扑异常房间组 |
| 刷新地点 | RANDOM_SAFE_ROOMS |
| 刷新主体 | Theta-90“Angle Grinders”拓扑调查小组 |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 对 Foundation、MTF、Scientists 和 Facility Guard Friendly；对拓扑区内的失控目标和敌对 GOI Hostile；对无关人员 Neutral |
| 攻击关系 | 只对事件标记目标和主动攻击者允许主动伤害；不因玩家进入异常房间就自动变成敌人；小组内部禁止友伤 |
| 玩家目标 | 完成两个锚点的路线验证并关闭拓扑回路 |
| 事件系统 | 使用白名单 RoomPair、Door 状态、AreaTrigger、路线计数和 TimerService；不运行全图随机传送或改变地图几何 |
| 胜利 | 两个锚点完成且拓扑回路关闭 |
| 失败 | 锚点失效、房间被净化/核爆覆盖、路线超时或小组全灭 |
| 清理 | 清除拓扑房间组、门状态、路线计数、Hint 和回调 |

广播：

~~~text
机动特遣队 <color=#9370DB>Theta-90“Angle Grinders”</color> 已进入设施。<link=" MtfUnit Theta 90 HasEntered "><split>检测到严重收容失效。<link=" Serious Containment Breach Detected "><split>报告设施状态。<link=" Report Facility Status ">
~~~

### 5.22 Iota-10“Damn Feds”证据管辖移交

Event ID：FOUNDATION_IOTA10_JURISDICTION
类型：Objective
实现层级：P1；卧底执法和证据移交适配。

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

**设计目标：** 让Iota-10负责把异常证据从现场带到指定管辖方手中。

**设计理由：** Iota-10的重点是执法和证据移交，不是清场。证据只要是一件能拿走的物品，玩家就会自然理解谁在抢、谁在保护。

**简要玩法：** Iota-10从Gate A进入，找到一份被敌对GOI持有的异常证据。队员要先确认拿证据的人，再把物品带回地表交接区；普通基金会人员不会因为拒绝让路就自动成为敌人。敌对GOI可以把证据抢走，Iota-10也可以选择绕路而不是一路开枪。证据完成移交后，行动结束。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 1 | 1名证据移交员 | COM-18、MTF特工卡、轻型甲、无线电 |
| D | 2 | 1名移交员、1名掩护员 | COM-18、FSP-9、MTF特工卡、轻型甲、SCP-2176 |
| C | 3 | 1名移交员、1名掩护员、1名证据员 | FSP-9、E11-SR、MTF指挥官卡、战斗甲、SCP-2176、无线电 |
| B | 4 | 1名移交员、2名掩护员、1名证据员 | E11-SR、FR-MG-0、战斗甲、SCP-2176、无线电、急救包 |
| A | 4 | 1名移交员、2名掩护员、1名证据员 | FR-MG-0、E11-SR、MTF指挥官卡、重型甲、SCP-2176、无线电、急救包 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | GOI Active 且已满足本卡 L3 响应等级，且存在异常证据包、管辖移交标记或敌对 GOI 证据链 |
| 刷新地点 | GATE_A_SURFACE |
| 刷新主体 | Iota-10“Damn Feds”卧底执法与证据移交小组 |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 对已授权的 Foundation 交接人员 Friendly；对无关 Foundation、Scientists 和 Facility Guard Neutral；对证据持有的敌对 GOI Hostile |
| 攻击关系 | 只对事件标记的敌对 GOI、拒绝移交且主动攻击者允许主动伤害；对普通平民和未武装 Foundation 人员禁止主动伤害；小组内部禁止友伤 |
| 玩家目标 | 找到证据包，确认管辖并完成地表交接/撤离 |
| 事件系统 | 使用 ItemObjective、证据持有者标记、角色识别、交接区和 EscapeAdapter；证据包使用 Plugin Object 或事件指定 ItemType |
| 胜利 | 证据完成交接，至少一名 Iota-10 成员离开交接区 |
| 失败 | 证据被摧毁、敌对 GOI 完成交接、超时或小组全灭 |
| 清理 | 清除证据包、交接标记、临时关系、路线 Hint 和日志 |

广播：

~~~text
机动特遣队 <color=#708090>Iota-10“Damn Feds”</color> 已进入设施。<link=" MtfUnit Iota 10 HasEntered "><split><link=" AllRemaining ">建议所有幸存人员继续执行标准疏散方案，直至 Iota-10 小队抵达您所处的位置。<split>报告设施状态。<link=" Report Facility Status ">
~~~

### 5.23 Omega-1“Law’s Left Hand”基金会伦理审查

Event ID：FOUNDATION_OMEGA1_ETHICS_REVIEW
类型：Objective
实现层级：P2；基金会内部目标事件。

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

**设计目标：** 让Omega-1调查被伦理委员会点名的基金会人员或项目。

**设计理由：** Omega-1不应该默认敌视所有基金会成员。它需要一份授权和一个具体目标，玩家才能区分审查行动与普通内战。

**简要玩法：** Omega-1从地表进入，先拿到授权令牌，再去找被点名的高层人员或违规实验记录。授权没有确认之前，他们只能盘问、跟踪和保护证据；授权确认后，才可以拘留目标，必要时执行处置。其他基金会成员可以协助，也可以试图把证据抢走。证据封存或目标完成移交后，Omega-1立刻撤离。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 1 | 1名审查执行员 | E11-SR、MTF指挥官卡、战斗甲、无线电 |
| D | 2 | 1名审查执行员、1名记录员 | E11-SR、MTF指挥官卡、战斗甲、SCP-2176 |
| C | 3 | 1名执行员、1名记录员、1名控制员 | FR-MG-0、MTF指挥官卡、战斗甲、SCP-2176、急救包 |
| B | 4 | 1名执行员、1名记录员、1名控制员、1名警戒员 | FR-MG-0、E11-SR、重型甲、O5钥匙卡、SCP-2176、无线电 |
| A | 5 | 2名执行员、1名记录员、1名控制员、1名警戒员 | FR-MG-0、E11-SR、重型甲、O5钥匙卡、SCP-2176、Jailbird（单件） |

| 字段 | 设计 |
|---|---|
| 刷新条件 | SEC Active 且已满足本卡 L4 响应等级，且存在经 Director 授权的审查目标 |
| 刷新地点 | MTF_SURFACE |
| 刷新主体 | Omega-1“Law’s Left Hand”伦理执行小组 |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 对未被标记的 Foundation、MTF、Scientists 和 Facility Guard Friendly；对审查目标在授权确认前 Neutral，确认后 Hostile/Restrained；对敌对 GOI 按 Foundation 关系 |
| 攻击关系 | 只有授权确认后的审查目标、协助其逃逸的敌对人员和主动攻击者可被主动伤害；禁止无差别攻击基金会人员；小组内部禁止友伤 |
| 玩家目标 | 核验授权、控制审查目标并完成移交或处置 |
| 事件系统 | 使用 TargetAuthorization、角色标记、InteractionObjective、Restrained 状态和交接区；授权失败时事件立即转入取消清理 |
| 胜利 | 目标完成移交/处置，或违规终端与审查文件被安全封存 |
| 失败 | 授权目标逃离、证据被摧毁、授权撤销或小组全灭 |
| 清理 | 清除授权标记、目标关系、Restrained 状态、事件装备和审查日志 |

广播：

~~~text
机动特遣队 <color=#8B1A1A>Omega-1“Law’s Left Hand”</color> 已进入设施。<link=" MtfUnit Omega 1 HasEntered "><split>所有单位保持警惕。<link=" All Personnel Stay Alert "><split>报告设施状态。<link=" Report Facility Status ">
~~~

### 5.24 Mu-13“Ghostbusters”无形异常追踪

Event ID：FOUNDATION_MU13_INCORPOREAL
类型：Objective
实现层级：P2；无形异常插件系统。

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

**设计目标：** 让Mu-13追捕一个只有在短时间内能被看见和伤害的异常目标。

**设计理由：** 无形异常可以存在，但不能只写成一个插件布尔值。目标必须是一个真实玩家或可拾取物，暴露时机也必须让其他玩家看得懂。

**简要玩法：** Mu-13进入设施后，会追踪一名被标记的教程角色异常。目标平时很难被看到，只有当它经过两枚锚定物附近时才会短暂暴露；Mu-13要用视觉设备确认位置，再在暴露时间里攻击。目标可以逃跑，也可以把锚定物搬走来改变路线。目标被封存或逃出白名单区域后，事件结束。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 2 | 1名相位追踪员、1名锚定员 | E11-SR、MTF特工卡、战斗甲、SCP-1344 |
| D | 3 | 1名追踪员、1名锚定员、1名护卫 | E11-SR、MTF特工卡、战斗甲、SCP-1344、SCP-2176 |
| C | 4 | 2名追踪员、1名锚定员、1名护卫 | E11-SR、MTF指挥官卡、战斗甲、SCP-1344、SCP-2176、SCP-244-A |
| B | 4 | 2名追踪员、1名锚定员、1名护卫 | E11-SR、FR-MG-0、战斗甲、SCP-1344、SCP-2176、SCP-244-A、急救包 |
| A | 5 | 2名追踪员、1名锚定员、1名护卫、1名指挥员 | FR-MG-0、E11-SR、重型甲、MTF指挥官卡、SCP-1344、SCP-2176、SCP-244-A、急救包 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | CON Active 且已满足本卡 L4 响应等级，且存在无形、非实体或自适应异常目标标记 |
| 刷新地点 | MTF_SURFACE 或 RANDOM_SAFE_ROOM |
| 刷新主体 | Mu-13“Ghostbusters”无形异常追踪小组 |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 对 Foundation、MTF、Scientists 和 Facility Guard Friendly；对事件标记的无形异常 Hostile；对未标记人类和普通隐身状态 Neutral |
| 攻击关系 | 仅在异常目标处于 Exposed 状态时允许主动伤害；对无关玩家、普通 SCP 和未标记隐身者禁止主动伤害；小组内部禁止友伤 |
| 玩家目标 | 追踪异常，建立两个锚点并在暴露窗口内完成封存/击破 |
| 事件系统 | 使用 PhaseTarget、SCP-1344 识别、SCP-2176 区域锚、AreaTrigger 和暴露计时；PhaseTarget 是 Plugin Object，不伪造原版角色能力 |
| 胜利 | 目标被封存/击破且至少一名成员存活 |
| 失败 | 目标离开白名单区域、暴露窗口耗尽、计时结束或小组全灭 |
| 清理 | 清除 PhaseTarget、锚点、暴露状态、临时关系、Hint 和区域效果 |

广播：

~~~text
机动特遣队 <color=#708090>Mu-13“Ghostbusters”</color> 已进入设施。<link=" MtfUnit Mu 13 HasEntered "><split>检测到严重收容失效。<link=" Serious Containment Breach Detected "><split>收容程序启动。<link=" Containment Procedure Initiated ">
~~~

### 5.25 Beta-1“Cauterizers”反渗透行动

Event ID：FOUNDATION_BETA1_COUNTERINFILTRATION
类型：Objective
实现层级：P2；基金会内部反渗透适配。

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

**设计目标：** 让Beta-1查出混进基金会内部的敌对GOI成员，把泄密证据带回来。

**设计理由：** 反渗透不能靠看衣服和钥匙卡猜人。它需要一件证据和一个被确认的玩家目标，调查过程才不会变成随机处决。

**简要玩法：** Beta-1从广播台附近进入，先找到泄密记录，再根据记录核验几名嫌疑人的身份。确认之前，他们不能随便开枪；确认之后，目标可能逃跑，其他阵营也可能故意制造混乱。Beta-1要控制目标、封存记录，并把证据带回交接处。嫌疑人逃掉不代表所有普通人员都变成敌人。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 1 | 1名反渗透调查员 | COM-18、MTF特工卡、轻型甲、无线电 |
| D | 2 | 1名调查员、1名身份核验员 | COM-18、FSP-9、MTF特工卡、轻型甲、SCP-2176 |
| C | 3 | 1名调查员、1名核验员、1名证据员 | E11-SR、MTF指挥官卡、战斗甲、SCP-2176、SCP-268 |
| B | 4 | 1名调查员、1名核验员、1名证据员、1名护卫 | E11-SR、FR-MG-0、战斗甲、SCP-2176、SCP-268、无线电 |
| A | 4 | 1名调查员、1名核验员、1名证据员、1名护卫 | FR-MG-0、E11-SR、MTF指挥官卡、重型甲、SCP-2176、SCP-268、急救包 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | SEC/GOI Active 且已满足本卡 L4 响应等级，且存在已确认的渗透或信息泄露标记 |
| 刷新地点 | EZ_INTERCOM 或 GATE_A_SURFACE |
| 刷新主体 | Beta-1“Cauterizers”反渗透小组 |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 对未标记 Foundation、MTF、Scientists 和 Facility Guard Friendly；对确认的渗透者、泄密协助者和敌对 GOI Hostile；未完成核验前对嫌疑人 Neutral |
| 攻击关系 | 只有完成核验的目标、主动攻击者和明确协助逃逸者可被主动伤害；禁止依据外观或钥匙卡单独处决；小组内部禁止友伤 |
| 玩家目标 | 核验身份、控制渗透者、封存泄密终端并带回证据 |
| 事件系统 | 使用 TargetAuthorization、Keycard/Role 标记、Workstation、ItemObjective、交接区和阶段计时；身份判定由事件标记提供，不读取单一外观作为证据 |
| 胜利 | 目标被控制，终端被封存，证据完成交接 |
| 失败 | 渗透者逃离、证据被摧毁、泄密扩散或小组全灭 |
| 清理 | 清除目标授权、证据、终端状态、Hint、临时关系和审查日志 |

广播：

~~~text
机动特遣队 <color=#8B4C39>Beta-1“Cauterizers”</color> 已进入设施。<link=" MtfUnit Beta 1 HasEntered "><split>所有单位保持警惕。<link=" All Personnel Stay Alert "><split>报告设施状态。<link=" Report Facility Status ">
~~~

## 6. 系统事件
### 6.1 ARI 远程门禁接管

Event ID：SYSTEM_ARI_DOOR_OVERRIDE
类型：System
实现层级：P1。

响应等级：L2（要求 D-LRC FinalLevel ≥ L2）。

**设计目标：** 让ARI短时间接管几扇现有的门，改变路线后再把门还原。

**设计理由：** 门本身就是游戏里的对象。系统事件只需保存门原来的状态，玩家就能立刻看出哪里被接管，也不会留下地图改坏的后遗症。

**简要玩法：** 事件开始时，几扇门突然按照错误的顺序开关，原本能走的路线被截断，另一条路线被迫打开。玩家可以趁门再次打开时穿过去，也可以等基金会把控制权抢回来。时间结束或事件被取消后，门恢复成原来的状态。


人口编制与装备：无，本事件只修改设施状态，不刷新玩家。

| 字段 | 设计 |
|---|---|
| 触发条件 | SYS 危机或管理员调用 |
| 作用范围 | 配置指定的 Door 集合 |
| 机制 | 对每扇目标门执行强制打开或强制锁定中的一种状态，并保存原状态 |
| 限制 | SCP-079、SCP-106 收容门和核弹流程相关门逐项配置 |
| 胜利 | 目标门状态持续到计时结束；系统事件不拥有阵营胜利 |
| 失败 | 目标门已被摧毁、设施进入核爆清理或插件无法取得门状态快照 |
| 清理 | 按快照恢复门的打开、关闭和锁定状态 |

广播：

~~~text
<color=#00FF00>[ARI]</color> ARI 安全系统生效，设施门控制系统已被 AR-500 协议接管。<link=" A R 5 0 0 Protocol Initiated . Facility Door System Taken Over ">
~~~

### 6.2 ARI 灯光与电力异常

Event ID：SYSTEM_ARI_LIGHTS
类型：System
实现层级：P1。

响应等级：L2（要求 D-LRC FinalLevel ≥ L2）。

**设计目标：** 制造一段有范围的停电，让玩家在看不清路的情况下重新决定怎么走。

**设计理由：** 灯光异常已经有真实效果，最重要的是限定范围和时间。把它写成物品任务反而会让一个纯氛围事件变得笨重。

**简要玩法：** 设施的一部分灯突然熄灭，玩家会发现熟悉的走廊变得很危险。停电不会一直持续，大家可以选择躲在黑暗里、带着手电穿过去，或者等基金会修复。计时结束后灯光恢复，事件不改变核弹和净化的真实流程。


人口编制与装备：无，本事件只修改设施状态，不刷新玩家。

| 字段 | 设计 |
|---|---|
| 触发条件 | SYS 危机、发电机级联或管理员调用 |
| 作用范围 | 配置指定区域；无法局部控制时使用全设施模式 |
| 机制 | 使用房间灯光接口，或 Map.TurnOffAllLights 施加持续时间 |
| 限制 | 不直接篡改核弹、应急发电机和 SCP-079 核心状态 |
| 胜利 | 系统效果持续到计时结束 |
| 失败 | 局部灯光接口不可用且配置禁止全设施模式，或设施进入不可恢复状态 |
| 清理 | 恢复灯光原状态，删除灯光回调 |

广播：

~~~text
<color=#00FF00>[ARI]</color> ARI 安全系统生效，设施电力系统已被 AR-500 协议接管。<link=" A R 5 0 0 Protocol Initiated . Facility Power System Taken Over ">
~~~

### 6.3 设施紧急疏散协议

Event ID：SYSTEM_EMERGENCY_EVACUATION
类型：System
实现层级：P1。

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

**设计目标：** 把回合最后的撤离目标说清楚，让玩家知道现在该往哪里跑。

**设计理由：** 广播不是目标本身。玩家需要一个实际存在的地表逃生区域，进入那里才算离开危险。

**简要玩法：** 紧急疏散开始后，广播告诉所有人设施即将关闭。玩家要放下无关战斗，沿着出口往地表跑；基金会可能负责开路，其他GOI可能堵住出口。有人带着任务物品，也必须先完成交接或决定放弃。达到撤离人数，或者倒计时结束，事件就进入结算。


人口编制与装备：无，本事件只修改设施状态，不刷新玩家。

| 字段 | 设计 |
|---|---|
| 触发条件 | END、核弹、严重 CON 或管理员调用 |
| 作用范围 | 全设施 |
| 机制 | CASSIE 广播、Surface 逃生点 Hint、可选区域计时；广播本身不改变玩家角色和原版回合状态 |
| 目标 | 引导玩家离开指定区域，或为当前事件提供一个明确的插件撤离点 |
| 胜利 | 指定人数进入 ESCAPE_SURFACE，或核弹爆炸前达到撤离人数 |
| 失败 | 计时结束仍未达到人数，或设施进入不可恢复状态 |
| 清理 | 清除区域计时、Hint 和事件标记，不强制结束回合 |

广播：

~~~text
所有人员注意，设施紧急疏散协议已启动。<link=" Attention All Personnel . Facility Emergency Evacuation Protocol Initiated "><split>所有人员立即撤离。<link=" All Personnel Evacuate Immediately ">
~~~

### 6.4 系统级设施接管

Event ID：SYSTEM_079_FACILITY_TAKEOVER
类型：System
实现层级：P2。

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

**设计目标：** 模拟一次SCP-079风格的设施接管，让门、灯和广播一起和玩家作对。

**设计理由：** SCP-079的感觉来自设施被控制，而不是一个看不见的AI节点。门、灯光和广播都已经能在游戏里产生明显反馈。

**简要玩法：** 几扇门会自己关上，部分走廊突然变暗，广播还会给出互相矛盾的提示。玩家必须记住真正的路线，等基金会重新夺回控制权；如果敌对GOI趁乱进入，局面会更糟。接管持续一段时间后，或者基金会完成恢复操作，设施回到正常状态。


人口编制与装备：无，本事件只修改设施状态，不刷新玩家。

| 字段 | 设计 |
|---|---|
| 触发条件 | SYS 危机或 SCP-079 达到事件配置状态 |
| 作用范围 | 3–6扇门、一个区域灯光和一个广播状态 |
| 机制 | 使用 Door、灯光、CASSIE 和 Hint 模拟系统接管，不伪造 SCP-079 玩家控制权 |
| 阶段 | 接管门禁 → 关闭灯光 → 错误路线提示 → 恢复或被切断 |
| 胜利 | 系统接管持续60秒，或 Foundation 完成指定恢复操作 |
| 失败 | Foundation 未在时间内恢复 |
| 清理 | 恢复事件临时改动的门、灯光、广播和阶段状态 |

广播：

~~~text
<color=red>警告。</color><link=" Warning "><split>设施系统故障。<link=" Facility System Failure "><split>安全门控制系统已被接管。<link=" Security Door System Taken Over ">
~~~

### 6.5 LCZ 净化协议提前启动

Event ID：SYSTEM_DECONTAMINATION_OVERRIDE
类型：System
实现层级：P2。

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

**设计目标：** 让LCZ提前进入净化，逼着里面的人立刻做出撤离选择。

**设计理由：** 净化程序是游戏本来就有的强制状态。直接使用它，比额外发明一套“进入区域就死”的规则更容易理解。

**简要玩法：** 广播突然宣布LCZ即将净化，里面的人必须马上离开。有人会冲向电梯，有人会回头救队友，敌对阵营也可能故意堵住出口。净化开始后，仍留在里面的人会承担原版后果；离开LCZ的人则可以继续参加回合。


人口编制与装备：无，本事件只修改设施状态，不刷新玩家。

| 字段 | 设计 |
|---|---|
| 触发条件 | BIO/CON 危机，LCZ 尚未净化 |
| 作用范围 | Light Containment Zone |
| 机制 | 调用 Map.StartDecontamination 或当前 EXILED 等价接口 |
| 目标 | 让 LCZ 人员在净化开始前离开 |
| 胜利 | 指定人员全部离开 LCZ |
| 失败 | 净化开始时目标仍在 LCZ，或事件启动条件失效 |
| 清理 | 净化开始后不逆转原版流程，只清理事件提示和目标 |

广播：

~~~text
<color=red>危险。</color><link=" Danger "><split>Light Zone 净化程序已启动。<link=" Light Zone Decontamination Initiated "><split>立即撤离。<link=" Evacuate Immediately ">
~~~

### 6.6 应急发电机级联故障

Event ID：SYSTEM_GENERATOR_CASCADE
类型：System/Objective
实现层级：P1。

响应等级：L2（要求 D-LRC FinalLevel ≥ L2）。

**设计目标：** 让几台真实发电机接连出问题，把设施压力逐步推高。

**设计理由：** 发电机本来就是玩家会操作的对象。它比“应急能源节点”具体，也能自然产生维修和保护路线。

**简要玩法：** 第一台发电机出故障后，基金会必须赶过去处理；修好第一台，第二台才暴露问题。敌对GOI可以趁维修员工作时进攻，也可以直接把路堵住。三台发电机都恢复后，灯光和门禁慢慢回稳；如果没人处理，黑障会继续扩散。


人口编制与装备：无，本事件只修改设施状态，不刷新玩家。

| 字段 | 设计 |
|---|---|
| 触发条件 | SYS 危机、发电机状态异常或管理员调用 |
| 作用范围 | 随机选择3个 Emergency Power Station |
| 机制 | 生成逐个激活的修复链，使用发电机解锁、打开和激活事件 |
| 阶段 | 第一个目标警告 → 第二个目标关闭部分灯光 → 第三个目标触发区域黑障 |
| 反制 | Foundation/Psi-7 激活目标，可提前结束当前阶段 |
| 胜利 | 全部目标发电机激活 |
| 失败 | 计时结束或设施进入不可恢复状态 |
| 清理 | 不删除玩家已经完成的原版发电机激活，只清除级联目标和灯光效果 |

广播：

~~~text
<color=red>警告。</color><link=" Warning "><split>发电机故障已确认。<link=" Generator Failure Detected "><split>所有发电机必须被激活。<link=" All Generators Must Be Activated ">
~~~

### 6.7 空间裂隙

Event ID：SYSTEM_POCKET_RIFT
类型：System
实现层级：P2。

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

**设计目标：** 让一条短暂的空间裂隙成为玩家可以看见、可以搬走、也可以关闭的异常。

**设计理由：** 空间裂隙如果只是一对空气坐标，玩家不知道自己该保护什么。两件异常物品能把裂隙的两端明确表示出来。

**简要玩法：** 两个安全房间里各出现一只异常雾罐，玩家靠近其中一只时，会被短暂送到另一边。基金会可以把两只罐子守住一段时间来关闭裂隙，其他人则可能利用裂隙逃跑或把罐子搬走。雾罐离开指定房间后，裂隙会暂时失效。


人口编制与装备：无，本事件只修改设施状态，不刷新玩家。

| 字段 | 设计 |
|---|---|
| 触发条件 | CON、GOI 或异常事件阶段 |
| 作用范围 | 两个随机安全房间 |
| 机制 | 生成两个不可见或低装饰传送区域，玩家进入后传送到另一端，冷却15秒 |
| 反制 | Foundation 在两个节点各保持一名成员20秒 |
| 限制 | 不传送到核爆区、净化区、墙体内部或不可达区域 |
| 胜利 | 两个节点关闭 |
| 失败 | 90秒后裂隙扩大，触发一次区域伤害或随机位移 |
| 清理 | 删除传送区域、冷却、Hint 和位移回调 |

广播：

~~~text
<color=red>警告。</color><link=" Warning "><split>检测到异常活动。<link=" Anomaly Activity Detected "><split>立即撤离区域。<link=" Evacuate Area ">
~~~

### 6.8 认知危害广播

Event ID：SYSTEM_MEMETIC_BROADCAST
类型：System
实现层级：P2。

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

**设计目标：** 让玩家在真假广播之间做选择，但保证真目标是一个能被携带和交接的东西。

**设计理由：** 认知危害不能只靠一条模糊Hint。玩家应该手里有一份情报，其他人也能抢走它，然后大家围绕真假路线行动。

**简要玩法：** 广播会给出相互矛盾的撤离消息，场上同时出现几件真假不明的情报牌。拿到真正情报的人会看到正确路线，但他也会成为追击目标；拿到假牌的人可能把队伍带进死路。真正情报被带到正确房间后，认知危害停止，错误情报随事件一起清掉。


人口编制与装备：无，本事件只修改设施状态，不刷新玩家。

| 字段 | 设计 |
|---|---|
| 触发条件 | SYS/GOI 危机或认知危害阶段 |
| 作用范围 | 一次全服 CASSIE，随后按玩家分组发送 Hint |
| 机制 | CASSIE 只播放广播系统故障通知；真假路线通过个人 Hint 提供 |
| 目标 | 让玩家识别真实撤离点或目标房间 |
| 限制 | 不篡改核弹、净化和 Primary Wave 的真实状态 |
| 胜利 | 情报持有者到达正确房间 |
| 失败 | 错误目标被激活或计时结束 |
| 清理 | 清除个人 Hint、分组和目标房间状态 |

广播：

~~~text
<color=red>警告。</color><link=" Warning "><split>广播系统故障。<link=" Announcement System Malfunction "><split>重复。<link=" Repeat ">
~~~

### 6.9 核弹死手协议

Event ID：SYSTEM_DEADMAN_SWITCH
类型：System/Objective
实现层级：P2。

响应等级：L4（要求 D-LRC FinalLevel ≥ L4）。

**设计目标：** 让指定控制者死亡后留下一个可以被基金会及时拆掉的核弹后果。

**设计理由：** 死手协议最适合绑定玩家死亡和真实核弹状态。控制者是谁、核弹现在怎样，玩家都能查到。

**简要玩法：** 只要核弹已经进入待机状态，指定控制者一死，死手倒计时就开始。基金会可以赶到核弹室阻止流程，敌对GOI也可以趁这段时间把人挡在外面。倒计时结束后，真实核弹继续按规则推进；控制者没死，事件就不会提前吓全场。


人口编制与装备：无，本事件只修改设施状态，不刷新玩家。

| 字段 | 设计 |
|---|---|
| 触发条件 | 核弹已 Ready，指定控制者存在，或管理员调用 |
| 作用范围 | HCZ_NUKE、SURFACE_NUKE |
| 机制 | 监听指定控制者死亡；死亡后进入 Deadman 倒计时，并尝试启动原版核弹 |
| 目标 | Foundation 在倒计时结束前到达控制室并取消，或让死手协议完成 |
| 胜利 | 按配置判定核弹被取消或进入锁定 |
| 失败 | 控制者不存在、核弹已爆炸或事件对象失效 |
| 清理 | 取消 Deadman 回调、解除面板状态和清除目标 Hint |

广播：

~~~text
<color=red>警告。</color><link=" Warning "><split>检测到未经授权的核弹启动。<link=" Unauthorized Warhead Activation "><split>起爆程序已启动。<link=" Detonation Sequence Initiated ">
~~~

### 6.10 随机房间行动

Event ID：CHAIN_RANDOM_CHAMBERS
类型：Chain
实现层级：P2。

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

**设计目标：** 把随机房间行动做成一串能实际完成的房间任务，而不是随机抽几个抽象名词。

**设计理由：** 随机性只有在玩家知道要拿什么、修什么或守什么时才有趣。每个房间目标都从现有物品、发电机、门、玩家或区域里抽取。

**简要玩法：** 小队进入第一个随机房间后，才知道这里要做什么：可能是拿走一枚异常硬币，可能是把一只雾罐送到出口，也可能是启动一台发电机。完成当前房间后，下一间才会开放；队伍全灭时，是否重新选人由事件设置决定。三个房间都完成后，所有人必须到地表撤离，不能在最后一步继续逗留。


人口编制与装备：

| 档位 | 人数 | 人口编制 | 装备预算 |
|---|---:|---|---|
| E | 2 | 1名行动员、1名支援员 | E11-SR、MTF特工卡、战斗甲、急救包 |
| D | 3 | 2名行动员、1名支援员 | E11-SR、MTF特工卡、战斗甲、急救包、无线电 |
| C | 4 | 2名行动员、1名支援员、1名目标专家 | E11-SR、MTF指挥官卡、战斗甲、随机目标物×1、急救包 |
| B | 5 | 3名行动员、1名支援员、1名目标专家 | E11-SR、FR-MG-0、MTF指挥官卡、战斗甲、随机目标物×1、无线电 |
| A | 6 | 3名行动员、1名支援员、1名目标专家、1名指挥员 | FR-MG-0、E11-SR、重型甲、MTF指挥官卡、随机目标物×1、急救包、无线电 |

| 字段 | 设计 |
|---|---|
| 刷新条件 | 已满足本卡 L3 响应等级或由 Director 选择更高等级，可用 Spectator 达到当前人口档位最低人数，且至少一个目标房间可用 |
| 刷新地点 | TUTORIAL_TOWER，随后进入3个随机安全房间 |
| 刷新主体 | Foundation、UIU、GOC 或 GOI 小组 |
| 人员数量 | 按上方“人口编制与装备”表读取 TargetPersonnel；与可用 Spectator 取小值，不低于该事件最低人数。 |
| 装备 | 按上方“人口编制与装备”表逐档发放；只使用表中列出的原版 ItemType 或明确标注的 Plugin Object。 |
| 阵营关系 | 按实例阵营模板初始化，目标房间内的指定对象写入本次事件成员关系 |
| 攻击关系 | RelationMatrix 随实例阵营确定；指定敌对目标可主动伤害，非目标人类初始 Neutral，遭受攻击后转 Hostile，小组内部禁止友伤 |
| 目标池 | 激活发电机、回收 SCP 物品、关闭终端、保持区域60秒、处理指定角色 |
| 阶段 | 每次只开放一个目标；完成后解锁下一个随机目标 |
| 续命 | 可配置0–2枚 Event Revival Token；团队全灭时从 Spectator 刷新一名或一小组成员 |
| 胜利 | 完成3个房间目标并从 ESCAPE_SURFACE 撤离 |
| 失败 | 目标全部失败、续命耗尽或计时结束 |
| 清理 | 删除目标房间状态、交互对象、续命代币和阶段回调 |

广播：

~~~text
<color=#40E0D0>设施行动警报。</color><link=" Attention All Personnel . Facility Operation Initiated "><split>所有单位报告。<link=" All Personnel Report ">
~~~

### 6.11 设施黑障扩散

Event ID：CHAIN_FACILITY_BLACKOUT
类型：Chain/System
实现层级：P2。

响应等级：L3（要求 D-LRC FinalLevel ≥ L3）。

**设计目标：** 让停电从一片区域慢慢扩大到整座设施，玩家每一阶段都有机会把它压回去。

**设计理由：** 黑障本身是设施状态，不需要再额外放一颗黑障核心。灯光、门和发电机已经能表现它的扩散和反制。

**简要玩法：** 最开始只有HCZ变黑，玩家还能靠手电和熟悉的路线行动；接着门禁开始失灵，EZ也陷入黑暗。基金会或工兵可以修好指定发电机，把黑障压回去；没人处理时，下一片区域会继续断电。最后阶段要么恢复设施，要么所有人开始撤离。


人口编制与装备：无，本事件只修改设施状态，不刷新玩家。

| 字段 | 设计 |
|---|---|
| 触发条件 | SYS 危机、发电机级联或 ARI 电力事件 |
| 作用范围 | 从 HCZ 逐阶段扩散到 EZ 和 LCZ |
| 机制 | 由 StageController 按阶段计时切换指定区域灯光与门状态；每次切换保存快照，只允许一个事件实例拥有同一目标区域 |
| 阶段 | HCZ 黑障30秒 → 门禁干扰30秒 → EZ 黑障30秒 → 恢复或进入疏散 |
| 反制 | Foundation/Psi-7 激活指定发电机或完成修复进度 |
| 胜利 | Foundation 完成恢复，或黑障自然结束 |
| 失败 | 全阶段完成后进入 SYSTEM_EMERGENCY_EVACUATION |
| 清理 | 恢复灯光、门状态、Hint 和阶段回调 |

广播：

~~~text
<color=red>警告。</color><link=" Warning "><split>设施电力故障。<link=" Facility Power Failure "><split>灯光已关闭。<link=" Lights Deactivated ">
~~~

## 7. 事件开发验收表

### 7.1 基础刷新验收

- Event ID 唯一且稳定。
- 刷新条件明确。
- SpawnLocation 明确，且有安全后备点。
- 参与者数量有固定值或完整人口档位。
- 参与者来源明确，通常从在线 Spectator 选择。
- 角色承载方式明确。
- 角色转换失败可以回滚。
- 装备添加失败不会留下半套装备。
- 广播在角色和装备成功后只播放一次。
- 事件成功刷新后，简单事件可以立即结束调度。

### 7.2 阵营与攻击验收

- Foundation、Chaos、SCP、Class-D、Scientist 和其他 GOI 的关系逐项写明。
- Tutorial 参与者不依赖原版 Team 自动获得敌友关系。
- 伤害关系能在 Hurting/Hurt 事件中判断。
- 玩家死亡由 Died 事件记录。
- 动态关系有明确的阶段或触发事件。
- 玩家离开、复活、逃脱或切换角色后关系不会残留。

### 7.3 目标与系统验收

- 每个目标都有真实状态来源。
- 每个计时器都有唯一句柄和取消入口。
- 每个交互目标都有进度、离开范围、重复操作和失败处理。
- 每个物品目标都能处理拾取、掉落、摧毁和携带者死亡。
- 每个阶段只能推进一次。
- 后续事件重新检查资格，不直接继承上一个事件的合法性。
- 事件胜利不会未经配置直接结束整局。

### 7.4 清理验收

- Round End 清理。
- WaitingForPlayers 清理。
- LOW_POPULATION_SUSPENDED 清理。
- 插件禁用清理。
- 事件取消清理。
- Event Pack 启动失败回滚。
- 门、灯光、物品、Hint、Badge、关系和传送点全部有归属。
- 自定义复活不污染原版 Primary Wave 的 Influence、Respawn Token 和历史。

## 8. 实现顺序

### P0：刷新层

- GOI_FACILITY_ASSAULT 的明确出生点和撤离适配。
- FOUNDATION_NU7_CBRN。
- FOUNDATION_E11_SWEEP。
- FOUNDATION_QRT。
- GOI_CHAOS_ALPHA_ASSAULT。
- GOI_UIU_INVESTIGATION 的基础刷新部分。

### P1：目标层

- FOUNDATION_BETA7_BIO。
- FOUNDATION_ETA10_VISUAL。
- FOUNDATION_ALPHA1_COMMAND。
- GOI_GOC_ASSESSMENT。
- GOI_GOC_BIO_RECOVERY。
- GOI_CHAOS_SABOTAGE_CELL。
- FOUNDATION_ALPHA4_COURIER。
- FOUNDATION_NU7_INFANTRY_ASSAULT。
- FOUNDATION_NU7_ENGINEER_RESPONSE。
- FOUNDATION_NU7_NWS_SECURITY。
- FOUNDATION_MU4_CYBER_RESPONSE。
- FOUNDATION_IOTA10_JURISDICTION。
- FOUNDATION_PSI7_ENGINEERING。
- FOUNDATION_SIGMA9_RECON。

### P2：系统层

- GOI_SCARLET_KING_RITUAL。
- GOI_GOC_THAMATURGIC_STRIKE。
- GOI_SERPENTS_HAND_RESCUE。
- CHAIN_UIU_BIOHYBRID_RAID。
- FOUNDATION_TAU5_RECURSION。
- FOUNDATION_ALPHA9_SURFACE。
- FOUNDATION_KAPPA10_CYBER_ANOMALY。
- FOUNDATION_LAMBDA5_REALITY_STABILIZATION。
- FOUNDATION_THETA90_TOPOLOGY。
- FOUNDATION_OMEGA1_ETHICS_REVIEW。
- FOUNDATION_MU13_INCORPOREAL。
- FOUNDATION_BETA1_COUNTERINFILTRATION。
- FOUNDATION_ZETA9_MOLE_RATS。
- FOUNDATION_GAMMA5_AP5。
- CHAIN_RANDOM_CHAMBERS。

### P3：设施层

- SYSTEM_ARI_DOOR_OVERRIDE。
- SYSTEM_ARI_LIGHTS。
- SYSTEM_GENERATOR_CASCADE。
- CHAIN_FACILITY_BLACKOUT。
- SYSTEM_POCKET_RIFT。
- SYSTEM_DECONTAMINATION_OVERRIDE。
- SYSTEM_DEADMAN_SWITCH。
- SYSTEM_MEMETIC_BROADCAST。

## 9. 参考资料与转译原则

本稿参考了以下资料中的玩法结构：

- RXSEND Breach 的多阵营刷新、独立装备、角色能力、GOC 核弹路线、UIU 终端目标、猩红之子仪式、蛇之手救援和快速反应部队。
- SCP: 5K 的 UIU Area-12 突袭、GOC 外勤调查、异常目标、合作任务、半随机房间、团队全灭后的复活和挑战房间。
- SCP:SL 官方资料中的核弹、逃生室、Tutorial、SCP-049/049-2、SCP-096、SCP-1344、SCP-1853、SCP-244、Jailbird、Micro H.I.D.、钥匙卡、发电机和 CASSIE。
- EXILED 官方事件、玩家、Warhead、Door、Item 和交互事件 API。

RXSEND 和 SCP: 5K 的数值、模型、地图、角色名称和具体实现不直接复制。这里借鉴的是事件结构：不同势力有不同目标、装备、能力和撤离方式；大型事件可以有阶段、随机目标、续命和独立胜利。

参考资料：

- [RXSEND Breach 玩家指南](https://steamcommunity.com/sharedfiles/filedetails/?id=3256575768)
- [RXSEND Breach Wiki](https://rxsendbreach.wiki.gg/zh/)
- [SCP: 5K Steam 商店页面](https://store.steampowered.com/app/872670/_/?l=english)
- [SCP: 5K 官方开发公告](https://steamcommunity.com/app/872670/announcements/?l=polish)
- [SCP: Secret Laboratory English Official Wiki](https://en.scpslgame.com/index.php?title=SCP%3A_Secret_Laboratory)
- [SCP:SL C.A.S.S.I.E.](https://en.scpslgame.com/index.php?title=C.A.S.S.I.E.)
- [SCP:SL Alpha Warhead](https://en.scpslgame.com/index.php?title=Alpha_Warhead)
- [SCP:SL Keycards](https://en.scpslgame.com/index.php?title=Keycards)
- [EXILED 官方事件文档](https://github.com/Exiled-Team/EXILED/blob/master/docs/docs/Plugins/Events.md)
- [EXILED Player API](https://exmod-team.github.io/EXILED/api/Exiled.API.Features.Player.html)
- [EXILED Warhead 事件 API](https://exmod-team.github.io/EXILED/api/Exiled.Events.Handlers.Warhead.html)

---

> 事件作者：清然（2816401189）<br>
> 监制：黑奴 & 新怒：虚无<br>
> 重制版作者；事件指导：Awni（MVP）

##### 紧急事件制作组

- 本项目采用 CC BY-SA 3.0 许可协议进行授权。
- 基于 SCP：基金会世界观的插件，适用于 SCP：秘密实验室。
