# Phase 4 — 证据索引

研究日期：2026-10-07。固定对象为五张 玩法 样板。证据 ID 在各 研究档案 间共用；检索摘要不是证据，只有打开的原始页面、官方资料或项目仓库进入本索引。

## 版本与解释边界

- SCP:SL 官方公告显示本轮检索到的最新正式版本为 **14.2.7（2026-05-30）**；官方 Wiki 的 Updates 索引最后编辑于 2026-08-27，但索引只列到 14.2.5。官方 Wiki 单项机制页面并不总标注适用 build，故下列机制证据标为“当前参考／版本敏感”，部署服务器仍须按实际 build 验证。
- SCP Wiki 的 MTF / GOI 页面是协作式虚构材料，存在多个 正典；它们准确证明“该页面如何定义”，不能证明所有 SCP 作品只有一个固定版本。
- 社区帖子只证明该发帖者及该讨论串中可见的观点。本文没有将点赞数或单帖提升为整体玩家共识。
- 公开插件仓库只证明 README / 源码中记录了一个技术先例；不证明它目前仍兼容、被大量服务器采用或得到玩家认可。

## A. SCP:SL 原生机制

### SL-001 — 官方 14.2.7 发布公告

- **领域 / 来源类型:** SCP:SL 原生 / Northwood 官方 Steam 公告（S1）
- **标题 / 发布者:** “14.2.7 is out.” / Northwood Studios
- **URL:** <https://steamcommunity.com/games/700330/announcements/detail/678499812547495757>
- **发布日期 / 访问日期:** 2026-05-30 / 2026-10-07
- **游戏 / 插件版本:** SCP:SL 14.2.7
- **分类 / 证据权重:** FACT / A
- **支持的主张:** 研究日附近最新可确认的正式版本基线为 14.2.7。
- **摘要:** 官方 Steam 公告页标题和发布日期标明 14.2.7 于 2026-05-30 发布。
- **限制:** 不证明任一社区服已升级到此版本；公告正文抓取不稳定。本轮服务器实际 build 未知。
- **独立来源组:** Northwood release announcement / 14.2.7

### SL-002 — 官方 Wiki Updates 索引

- **领域 / 来源类型:** SCP:SL 原生 / Northwood 运营的官方 Wiki（S1）
- **标题 / 发布者:** Updates / SCP:SL English Official Wiki
- **URL:** <https://en.scpslgame.com/index.php?title=Updates>
- **发布日期 / 访问日期:** 持续维护；页面显示最后编辑 2026-08-27 / 2026-10-07
- **游戏 / 插件版本:** 页面索引记录到 14.2.5（2026-01-07），未列出后来公告中的 14.2.6 / 14.2.7
- **分类 / 证据权重:** FACT / A
- **支持的主张:** 官方 Wiki 本身与官方 release feed 的版本索引存在延迟；不能只凭 Wiki 更新表判定最新版本。
- **摘要:** 官方 Wiki 更新索引显示 14.2.5 为最靠前版本，但官方 Steam 新闻后续发布 14.2.7。
- **限制:** 更新页面不完整不代表机制页面全部过时；逐项事实仍需按页面日期及版本状态审查。
- **独立来源组:** Northwood official Wiki update index

### SL-003 — Respawn / Spectator / Mini-wave

- **领域 / 来源类型:** SCP:SL 原生 / 官方 Wiki（S1）
- **标题 / 发布者:** Spawning Mechanics / SCP:SL English Official Wiki
- **URL:** <https://en.scpslgame.com/index.php?title=Spawning_Mechanics>
- **发布日期 / 访问日期:** 页面最后修改 2026-10-06 / 2026-10-07
- **游戏 / 插件版本:** 当前官方 Wiki 参考；具体服务器配置及 build unknown
- **分类 / 证据权重:** FACT / A
- **支持的主张:** MTF / Chaos reinforcement 和 round-start 使用不同生成机制；复活玩家来自 Spectator 队列，且存在 主要 / Mini-wave、Influence 与可配置时间。
- **摘要:** 官方页说明 MTF / Chaos 使用 Respawn Tokens；主要 Wave 后可通过 Influence 达成 Mini-wave，默认时序和人数受服端 population/config 影响。Spectator 可观看存活玩家，也有自身准备/选择行为。
- **限制:** 服务器可以改参数；本证据不能预测某一服的波次时间。事件额外占用 Spectator 可能改变等待体验，但具体幅度是 DESIGN INFERENCE。
- **独立来源组:** SCP:SL official Wiki / spawning

### SL-004 — 原版 MTF 的任务语境

- **领域 / 来源类型:** SCP:SL 原生 / 官方 Wiki（S1）
- **标题 / 发布者:** Mobile Task Force / SCP:SL English Official Wiki
- **URL:** <https://en.scpslgame.com/index.php?title=Mobile_Task_Force>
- **发布日期 / 访问日期:** 页面编辑日期未确认 / 2026-10-07
- **游戏 / 插件版本:** 当前 Wiki 参考；版本未绑定
- **分类 / 证据权重:** FACT / A
- **支持的主张:** 原版 MTF 的游戏目标围绕进入设施、收容/消灭 SCP、撤出 Foundation 人员，并不是一个带复杂任务系统的专属小队。
- **摘要:** 官方角色页说明 MTF 单位/装备，并链接到当前胜负与复活规则；配合原版队伍状态，支撑“标准清扫与撤出”是自然基准。
- **限制:** 页面没有提供玩家任务理解实验，也没有要求每一波必须按清单完成额外 objective。
- **独立来源组:** SCP:SL official Wiki / MTF

### SL-005 — 设施分区与路线条件

- **领域 / 来源类型:** SCP:SL 原生 / 官方 Wiki（S1）
- **标题 / 发布者:** Light Containment Zone; Heavy Containment Zone; Entrance Zone; Surface Zone; Decontamination Process
- **URLs:** <https://en.scpslgame.com/index.php?title=Light_Containment_Zone> · <https://en.scpslgame.com/index.php?title=Heavy_Containment_Zone> · <https://en.scpslgame.com/index.php?title=Entrance_Zone> · <https://en.scpslgame.com/index.php?title=Surface_Zone> · <https://en.scpslgame.com/index.php?title=Decontamination_Process>
- **发布日期 / 访问日期:** 持续更新；各页编辑日不一 / 2026-10-07
- **游戏 / 插件版本:** 当前 Wiki 参考；服务器地图种子、配置和路径因局变化
- **分类 / 证据权重:** FACT / A
- **支持的主张:** 地图路线不是固定模板；分区、checkpoint、电梯、表面撤离点、LCZ Decontamination 会改变行动窗口。
- **摘要:** LCZ 有多个可能布局、特殊房间和通向 HCZ 的 checkpoint；HCZ 有多种布局；LCZ Decontamination 以定时流程迫使人员移动；Surface 保留撤离、复活入口与 Warhead 控制点。
- **限制:** Wiki 地图概述不能替代各布局的实际通行时间；无全地图步行采样或双人火力走测。
- **独立来源组:** SCP:SL official Wiki / map and decontamination pages

### SL-006 — Emergency Power Station 与 079 收容

- **领域 / 来源类型:** SCP:SL 原生 / 官方 Wiki（S1）
- **标题 / 发布者:** SCP-079; Emergency Power Station / SCP:SL English Official Wiki
- **URLs:** <https://en.scpslgame.com/index.php?title=079> · <https://en.scpslgame.com/index.php?title=Emergency_Power_Station>
- **发布日期 / 访问日期:** 持续更新 / 2026-10-07
- **游戏 / 插件版本:** 当前 Wiki 参考；实际服务器 build unknown
- **分类 / 证据权重:** FACT / A
- **支持的主张:** Generator 是解锁并执行 SCP-079 recontainment 的原生对象，不是通用设施供电修复按钮。
- **摘要:** 三个 Emergency Power Station / Generators 在 HCZ；需要 Armory Access 2 Keycard，启动各自 125 秒充能；完成后须在 079 收容室按下按钮。启动会通知 079 并可被其队友阻挠。
- **限制:** 精确时序、取消/恢复细节会受版本改变；设计不可把“启动 Generator”直接描述为原版供电恢复。
- **独立来源组:** SCP:SL official Wiki / SCP-079 recontainment

### SL-007 — 079 原生停电与门控制

- **领域 / 来源类型:** SCP:SL 原生 / 官方 Wiki（S1）
- **标题 / 发布者:** SCP-079 / SCP:SL English Official Wiki
- **URL:** <https://en.scpslgame.com/index.php?title=079>
- **发布日期 / 访问日期:** 持续更新 / 2026-10-07
- **游戏 / 插件版本:** 当前 Wiki 参考，个别数值须按 14.2.7 实服复核
- **分类 / 证据权重:** FACT / A
- **支持的主张:** 黑灯和门控已是 SCP-079 的原版对抗能力；额外事件不能假设独占这些资源。
- **摘要:** 页面记录 079 可进行房间 blackout、后期 zone blackout、远程门控制；当前描述中 zone blackout 为 60 秒并消耗 AP。
- **限制:** 页面与 build 同步状态未逐项由官方 patch 核验；不将页面数值作为 事件 设计常量。
- **独立来源组:** SCP:SL official Wiki / SCP-079 abilities

### SL-008 — 049 与环境污染不是同一事实

- **领域 / 来源类型:** SCP:SL 原生 / 官方 Wiki（S1）
- **标题 / 发布者:** SCP-049 / SCP:SL English Official Wiki
- **URL:** <https://en.scpslgame.com/index.php?title=SCP-049>
- **发布日期 / 访问日期:** 持续更新 / 2026-10-07
- **游戏 / 插件版本:** 当前 Wiki 参考；数值版本敏感
- **分类 / 证据权重:** FACT / A
- **支持的主张:** 原版 049 的核心回合影响是杀人、复活 corpse 成为 049-2 及支援僵尸；房间污染不是其原版“感染场”。
- **摘要:** 049 可在 corpse 尚未 respawn/decay 时通过交互复活人类；也能复活 049-2。官方玩法页没有 M07 式污染区域或 Cleanse 世界效果。
- **限制:** 不否定事件/插件添加环境危害；它们须明确标作 plugin representation。
- **独立来源组:** SCP:SL official Wiki / SCP-049

### SL-009 — 049-2 是活动角色威胁

- **领域 / 来源类型:** SCP:SL 原生 / 官方 Wiki（S1）
- **标题 / 发布者:** SCP-049-2 / SCP:SL English Official Wiki
- **URL:** <https://en.scpslgame.com/index.php?stableid=3782&title=SCP-049-2>
- **发布日期 / 访问日期:** 页面最后修改 2025-08-30 / 2026-10-07
- **游戏 / 插件版本:** 近期 but version-sensitive; 14.2.7 实服未核对
- **分类 / 证据权重:** FACT / A
- **支持的主张:** 049-2 由 049 复活玩家产生；其威胁取决于数量/支援，且其存活计入胜负规则时有专门语义。
- **摘要:** 官方页说明 049-2 的角色能力、复活来源和团队胜负中的特殊处理。
- **限制:** 不是所有“生化污染”或 M07 typed WorldEffect 的来源；不要用 049-2 数量代替环境状态。
- **独立来源组:** SCP:SL official Wiki / SCP-049-2

### SL-010 — 物品移动与丢失

- **领域 / 来源类型:** SCP:SL 原生 / 官方 Wiki（S1）
- **标题 / 发布者:** Inventory Mechanics / SCP:SL English Official Wiki
- **URL:** <https://en.scpslgame.com/index.php?title=Inventory_Mechanics>
- **发布日期 / 访问日期:** 持续更新 / 2026-10-07
- **游戏 / 插件版本:** 当前 Wiki 参考
- **分类 / 证据权重:** FACT / A
- **支持的主张:** 物品可被玩家丢弃/投掷，死亡与战斗会改变携带人；任务物确实可能易手、落地或被放到非预期位置。
- **摘要:** 官方页确认玩家能投掷持有物品；不同物品有原生效果。配合普通库存与角色死亡行为，这使目标物不能假定始终在原持有者身上。
- **限制:** 游戏原生物品没有事件任务的 serial ownership、最后确认区域或防藏匿协议。
- **独立来源组:** SCP:SL official Wiki / inventory

### SL-011 — Workstation 的实际用途

- **领域 / 来源类型:** SCP:SL 原生 / 官方 Wiki（S1）
- **标题 / 发布者:** Workstation / SCP:SL English Official Wiki
- **URL:** <https://en.scpslgame.com/index.php?title=Workstation>
- **发布日期 / 访问日期:** 页面最后编辑 2026-09-30 / 2026-10-07
- **游戏 / 插件版本:** 当前 Wiki 参考
- **分类 / 证据权重:** FACT / A
- **支持的主张:** Workstation 是原生武器配件台，不是可直接承载案件档案/调查证据的原生终端。
- **摘要:** 官方页面说明 Workstation 用于增加/移除武器配件。
- **限制:** 事件 可把它当作经过声明的替代交互点，但不能称它原生支持读取设施转移记录。
- **独立来源组:** SCP:SL official Wiki / Workstation

### SL-012 — Door 机制页面过时风险

- **领域 / 来源类型:** SCP:SL 原生 / 官方 Wiki（S1）
- **标题 / 发布者:** Door Mechanics / SCP:SL English Official Wiki
- **URL:** <https://en.scpslgame.com/index.php?title=Door_Mechanics>
- **发布日期 / 访问日期:** 页面日期不明、页面自述待重写 / 2026-10-07
- **游戏 / 插件版本:** VERSION UNKNOWN / HISTORICAL OR STALE
- **分类 / 证据权重:** FACT / A（只针对页面状态）
- **支持的主张:** 当前公开门机制页明确警告内容可能已过时或错误。
- **摘要:** 页面隐藏并声明将重做；只适合确认“门类型/抗性/权限/开关速度等有多种机制”，不能支撑具体数值和事件规则。
- **限制:** 所有黑障门锁、出口安全、079 仲裁应继续作为 runtime/live validation，而非用旧表格推演。
- **独立来源组:** SCP:SL official Wiki / Door Mechanics

<a id="sl-013-tutorial-当前不是常规刷新职业"></a>
### SL-013 — Tutorial 当前不是常规刷新职业

- **领域 / 来源类型:** SCP:SL 原生 / 官方 Wiki（S1）
- **标题 / 发布者:** Tutorial / SCP:SL English Official Wiki
- **URL:** <https://en.scpslgame.com/index.php?title=Tutorial>
- **发布日期 / 访问日期:** 页面最后编辑 2026-10-03 / 2026-10-07
- **游戏 / 插件版本:** 当前 Wiki 参考
- **分类 / 证据权重:** FACT / A
- **支持的主张:** Tutorial 是 unused class，可通过 Remote Admin 生成，和标准可玩阵营不同。
- **摘要:** 页面将 Tutorial 列作 unused class，列出 Surface spawn location、没有常规盟友/敌人并可由 RA 生成；社区用于事件/管理功能的扩展属于服端做法。
- **限制:** 官方公开页面没有说明 Tutorial 自定义 faction 与 回合 End 的完整边界；不可据此声称它一定阻止或不会阻止胜负结算。
- **独立来源组:** SCP:SL official Wiki / Tutorial

### SL-014 — 回合结束条件

- **领域 / 来源类型:** SCP:SL 原生 / 官方 Wiki（S1）
- **标题 / 发布者:** Victory Conditions / SCP:SL English Official Wiki
- **URL:** <https://en.scpslgame.com/index.php?title=Victory_Conditions>
- **发布日期 / 访问日期:** 页面编辑日未确认 / 2026-10-07
- **游戏 / 插件版本:** 当前 Wiki 参考；自定义 队伍 行为要代码/实服核验
- **分类 / 证据权重:** FACT / A
- **支持的主张:** 原版 round-end condition 按三组原生存活阵营组合判断，winner 再由逃脱人员和存活 SCP 等因素决定。
- **摘要:** 当前页列出三类剩余存活组合作为结束条件，并注明 049-2 对“活 SCP”统计的特殊规则。
- **限制:** 不能仅由公开摘要推断 Tutorial / 自定义 队伍 是否满足底层角色查询；这是 运行时 决定 / 实服测试。
- **独立来源组:** SCP:SL official Wiki / Victory Conditions

## B. SCP 设定 / 来源资料

### LORE-001 — Epsilon-11、Beta-7、Nu-7 的任务条目

- **领域 / 来源类型:** 设定 / SCP Wiki Task Forces hub（S1，协作式原著汇总）
- **标题 / 发布者:** Mobile Task Forces / SCP Wiki
- **URL:** <https://scp-wiki.wikidot.com/task-forces/noredirect/true>
- **发布日期 / 访问日期:** Hub 创建/更新年份未在可访问页确认 / 2026-10-07
- **游戏 / 插件版本:** N/A；正典 version: plural
- **分类 / 证据权重:** FACT / A（针对该 Hub 明文）
- **支持的主张:** E11 为内保、标准协议失效与多重 breach 情境响应；Beta-7 专注极端生化/化学/辐射 hazard 收容与清理，并考虑广域/疫情传播；Nu-7 是 battalion-scale armed response，含 CBRN platoon、engineer、NWS 等，回应重大设施失联并疑似 site-wide breach、敌方入侵或灾难。
- **摘要:** Hub 提供可对比的单位任务词条。它同时说明 MTF 规模、构成和用途可不同。
- **限制:** SCP Wiki 是共同创作，不是唯一 正典。结论只写“该任务组汇总页所述”；Nu-7 CBRN profile 的独立事件形式仍是 项目改编。
- **独立来源组:** SCP Wiki / Task Forces hub

<a id="lore-002-uiu-原始机构身份"></a>
### LORE-002 — UIU 原始机构身份

- **领域 / 来源类型:** 设定 / SCP Wiki UIU Hub（S1，协作式）
- **标题 / 发布者:** Unusual Incidents 单位 Hub / SCP Wiki
- **URL:** <https://scp-wiki.wikidot.com/unusual-incidents-unit-hub>
- **发布日期 / 访问日期:** 当前 Hub 版本日期未确认 / 2026-10-07
- **游戏 / 插件版本:** N/A；正典 version plural
- **分类 / 证据权重:** FACT / A（针对该 Hub）
- **支持的主张:** UIU 属于 FBI，处理美国境内难以解释的 paranormal/unusual cases，机构形象在不同写作中有不同资源与能力表现。
- **摘要:** Hub 以 FBI 文件/录用备忘录框架描述案件调查、理解异常与保护公众；作品可把 UIU 写成有经验或资源不足，不能概括成“弱版 Foundation”这一固定事实。
- **限制:** 不是对所有 SCP 正典 的统一法规。未证实 UIU 对 Site-02 有常设管辖权。
- **独立来源组:** SCP Wiki / UIU Hub

### LORE-003 — UIU 的跨组织合作与背景

- **领域 / 来源类型:** 设定 / SCP Wiki Groups of Interest（S1，协作式）
- **标题 / 发布者:** Groups of Interest — UIU section / SCP Wiki
- **URL:** <https://scp-wiki.wikidot.com/groups-of-interest>
- **发布日期 / 访问日期:** 当前页面编辑日未逐项确认 / 2026-10-07
- **游戏 / 插件版本:** N/A；正典 version plural
- **分类 / 证据权重:** FACT / A（针对该 GOI 页面）
- **支持的主张:** UIU 是 FBI 背景的异常调查单位；相关故事可包含与 Foundation 的监督或联合行动。
- **摘要:** UIU 条目提及 FBI agent 背景、特定 field office、调查/对抗与部分联合行动。该材料支持“有明确授权的合作情境可以成为游戏改编”，不支持 UIU 默认进入任何 Foundation Site 并扣押物品。
- **限制:** Hub 列表简述不是统一适用的跨 正典 法条。
- **独立来源组:** SCP Wiki / Groups of Interest

### LORE-004 — UIU 具体案件／管辖权场景

- **领域 / 来源类型:** 设定 / 单篇 UIU Case File（S1 原始故事）
- **标题 / 发布者:** UIU File: 1972-055 (Case File “Faultline”) / SCP Wiki
- **URL:** <https://scp-wiki.wikidot.com/uiu-file-1972-055>
- **发布日期 / 访问日期:** 原文页面发布时间未核验 / 2026-10-07
- **游戏 / 插件版本:** N/A；单篇故事，不等于统一 正典
- **分类 / 证据权重:** FACT / A（只作此故事事实）
- **支持的主张:** UIU 行动可以由特定异常案件、权限和与 Foundation 的谈判/合作关系构成；其权限不是自动覆盖 Site-02 的泛用执法令。
- **摘要:** 个别案例表现 UIU 介入异常事件、拘留未授权者或与 Foundation 交涉，适合作为权限必须在剧情中交代的例子。
- **限制:** 个别故事不得泛化为所有 UIU 的固定授权模式。
- **独立来源组:** SCP Wiki / UIU Case File 1972-055

## C. 玩家社区

### COMM-001 — Late game MTF/Chaos 的目标感

- **领域 / 来源类型:** 社区 / Reddit 单一讨论（S4）
- **标题 / 发布者:** “Game needs more stuff for MTF and Chaos to do in Late Game” / r/SCPSecretLab
- **URL:** <https://www.reddit.com/r/SCPSecretLab/comments/1tfustn/game_needs_more_stuff_for_mtf_and_chaos_to_do_in/>
- **发布日期 / 访问日期:** 2026-05-17 / 2026-10-07
- **游戏 / 插件版本:** 14.2-era likely; author did not state server version/config
- **分类 / 证据权重:** COMMUNITY SENTIMENT / D
- **支持的主张:** 有玩家认为后期重复的 MTF/Chaos wave 逐渐变成无计划的冲锋、死亡和再刷新，并提出回收 SCP item / special weapon 作为额外目标。
- **摘要:** OP 把早/中/后期体验区分，认为 late game 任务感弱；评论有玩家认同“入局时不了解局势”本身能增加临场感，也有提案让玩家取出物品。
- **限制:** 单个 Reddit 贴及其评论，不代表普遍偏好；也同时提供反证：信息未知和无完整全局指引可能是角色代入的一部分。
- **独立来源组:** Reddit / 未知_Ladder late-game MTF thread

### COMM-002 — 新玩家不理解跨队伍目标

- **领域 / 来源类型:** 社区 / Reddit 单一讨论（S4）
- **标题 / 发布者:** “Don’t understand the 目标” / r/SCPSecretLab
- **URL:** <https://www.reddit.com/r/SCPSecretLab/comments/1n7vnmr/dont_understand_the_objective/>
- **发布日期 / 访问日期:** 2025-09-04 / 2026-10-07
- **游戏 / 插件版本:** 14.1/14.2 era not stated precisely
- **分类 / 证据权重:** COMMUNITY SENTIMENT / D
- **支持的主张:** 新玩家报告其不知道跨死后换阵营的目标逻辑；回复指出不同 life 的阵营目标和“以当前角色贡献为单位”的理解框架。
- **摘要:** 原帖困惑“我死后会变 CI/MTF，为什么争胜？”评论呈现对 faction-shuffle 的解释，并有人说这正是游戏特点。
- **限制:** 讨论同时有“规则不清”和“队伍轮换是核心体验”的相反意见；它支持简洁教学价值，不支持把每一回合改成固定任务制。
- **独立来源组:** Reddit / newbie objective discussion

### COMM-003 — 队伍轮换与个体投入存在争议

- **领域 / 来源类型:** 社区 / Reddit 单一讨论串（S4）
- **标题 / 发布者:** “SL Has a SERIOUS Respawn Problem” / r/SCPSecretLab
- **URL:** <https://www.reddit.com/r/SCPSecretLab/comments/1ivw4wt/sl_has_a_serious_respawn_problem/>
- **发布日期 / 访问日期:** 2025-02-22 / 2026-10-07
- **游戏 / 插件版本:** 14.0 era, pre-14.2; exact build unknown
- **分类 / 证据权重:** COMMUNITY SENTIMENT / D
- **支持的主张:** 部分玩家认为跨阵营复活会削弱对自己早期贡献的归属；评论也反对把游戏改造成固定阵营竞争。
- **摘要:** OP 举例玩家努力帮助 Foundation 后死去，接着作为 Chaos 出生并感到自己在反对之前的努力；评论争论这是不是设计缺陷还是游戏的非竞技定位。
- **限制:** 旧一代 respawn 机制讨论；反映争议和角色转换风险，不代表 14.2.7 的玩家分布。
- **独立来源组:** Reddit / respawn allegiance discussion

### COMM-004 — 后期 wave 体验与 Spectator 等待风险

- **领域 / 来源类型:** 社区 / Reddit 单一讨论（S4）
- **标题 / 发布者:** “Any servers that’s only the first phase?” / r/SCPSecretLab
- **URL:** <https://www.reddit.com/r/SCPSecretLab/comments/1qzv9gu/any_servers_thats_only_the_first_phase/>
- **发布日期 / 访问日期:** 2026 年初（原页显示约 6 个月前；具体日未能核实）/ 2026-10-07
- **游戏 / 插件版本:** 未知
- **分类 / 证据权重:** COMMUNITY SENTIMENT / D
- **支持的主张:** 有新玩家把 MTF/Chaos 反复进场、死亡、等待下一波视为拖沓，并偏好仅保留前期逃生阶段；评论将其视为游戏的一个必要阶段或建议 RP server。
- **摘要:** 这是明确的反向证据：额外 mission 可能帮助方向感，但也可能无法解决用户本来就不喜欢后期 wave 的问题；重度任务目标甚至可能进一步延长此阶段。
- **限制:** 单个新玩家需求，评论样本小；不代表多数玩家或运营服意见。
- **独立来源组:** Reddit / first-phase-only server request

### COMM-005 — 事件 rounds 是否适合原版游戏

- **领域 / 来源类型:** 社区 / Reddit 单一讨论（S4）
- **标题 / 发布者:** “Why don’t they add event rounds” / r/SCPSecretLab
- **URL:** <https://www.reddit.com/r/SCPSecretLab/comments/18q8og7/why_dont_they_add_event_rounds/>
- **发布日期 / 访问日期:** 2023 年 12 月（页面相对时间）/ 2026-10-07
- **游戏 / 插件版本:** 13.x era; historical
- **分类 / 证据权重:** COMMUNITY SENTIMENT / D
- **支持的主张:** 对 event-round 有兴趣的玩家存在；回复也有人认为这不适合 base game、应由 plugins/modded servers 提供。
- **摘要:** 原帖提出定期特殊对局；多个短回复把 event rounds 指向 modded server / plugin，并质疑其与 base game 目标的契合度。
- **限制:** 历史单帖、小样本；不可视为官方设计政策或社区共识。
- **独立来源组:** Reddit / event rounds suggestion

### COMM-006 — 原版 079 blackout 感受分歧

- **领域 / 来源类型:** 社区 / Reddit 单一讨论串（S4）
- **标题 / 发布者:** “Was 14.0 rushed?” / r/SCPSecretLab
- **URL:** <https://www.reddit.com/r/SCPSecretLab/comments/1hs9nou/was_140_rushed/>
- **发布日期 / 访问日期:** 2025-01-03 / 2026-10-07
- **游戏 / 插件版本:** 14.0 release era; pre-14.2
- **分类 / 证据权重:** COMMUNITY SENTIMENT / D
- **支持的主张:** 该讨论中有人觉得 HCZ zone blackout 变成不太有威胁的“不便”，也有人认为 blackout 应持续更久以增强恐怖感。
- **摘要:** 同一讨论串直接展示“blackout 是有效恐怖压迫”与“只是 inconvenience”两种体验解释。
- **限制:** 14.0 的光照对象、平衡和地图与 14.2.7 不同；观点仅作机制方向反证。
- **独立来源组:** Reddit / 14.0 blackout discussion

### COMM-007 — 旧版 lighting patch 的可读性争议

- **领域 / 来源类型:** 社区 / Steam 讨论串（S4）
- **标题 / 发布者:** “Game is TOO DARK since lighting patch” / SCP:SL Steam Discussions
- **URL:** <https://steamcommunity.com/app/700330/discussions/0/3288067088096445872/>
- **发布日期 / 访问日期:** 2018-04-15 / 2026-10-07
- **游戏 / 插件版本:** v7/v8-era likely; HISTORICAL
- **分类 / 证据权重:** COMMUNITY SENTIMENT / D
- **支持的主张:** 部分玩家把黑暗当作可读性/视力不适，另一些玩家认为黑暗提供恐怖气氛、掩护与夜视价值。
- **摘要:** 五条评论内存在明确正反意见；负面谈 gamma、亮度和 flashlight，正面谈恐怖气氛与 SCP 利益。
- **限制:** 很旧，样本极小，发生在旧 lighting patch；只能证明体验存在权衡，不能预测当前光照。
- **独立来源组:** Steam / 2018 lighting patch thread

### COMM-008 — 从全局全黑开局的反对意见

- **领域 / 来源类型:** 社区 / Steam 讨论串（S4）
- **标题 / 发布者:** “Generator Malfunction (Dark Level)” / SCP:SL Steam Suggestions & Feedback
- **URL:** <https://steamcommunity.com/app/700330/discussions/10/2849047119437146604/>
- **发布日期 / 访问日期:** 2020-09-27 至 2020-10-07 / 2026-10-07
- **游戏 / 插件版本:** v10-era; HISTORICAL
- **分类 / 证据权重:** COMMUNITY SENTIMENT / D
- **支持的主张:** 该全黑开局提案出现“没有手电会被迫黏着队伍、影响探索”和“从黑暗开局令人烦”的反对意见。
- **摘要:** 页面有四条回复；至少两条反对，重点是早期资源搜索与自由移动被压缩。
- **限制:** 2020 旧版本、短讨论；不等价于短时局部黑障，也不能据此断言现代玩家普遍反感。
- **独立来源组:** Steam / generator malfunction suggestion

### COMM-009 — 重复 reinforcement 对 SCP 阵营压力

- **领域 / 来源类型:** 社区 / Reddit 单一讨论（S4）
- **标题 / 发布者:** “Playing as SCP is not fun nowadays” / r/SCPSecretLab
- **URL:** <https://www.reddit.com/r/SCPSecretLab/comments/1kpmfk9/playing_as_scp_is_not_fun_nowadays/>
- **发布日期 / 访问日期:** 2025 年 5 月（页面约 1.4 年前的索引与 Reddit 时间标记不完全一致，具体日以页面时间标记为准）/ 2026-10-07
- **游戏 / 插件版本:** 作者自述 unmodded 25-player setting；版本不详
- **分类 / 证据权重:** COMMUNITY SENTIMENT / D
- **支持的主张:** 有 SCP 玩家报告连续 主要/Mini-wave 带来不间断战斗压力；为额外刷入一支特殊队伍提供反证。
- **摘要:** 作者将 Mini-wave 持续补入与 SCP 缺少恢复窗口联系起来，并指出人数、道具和地图布局影响战斗。
- **限制:** 单一抱怨帖、作者主动承认是 rant；原帖子具体玩法设置可能不是当前主流服务器。
- **独立来源组:** Reddit / SCP respawn pressure discussion

### COMM-010 — SCP-049-2 的玩法反馈存在分歧

- **领域 / 来源类型:** 社区 / Reddit 单一讨论串（S4）
- **标题 / 发布者:** “Zombies are boring” / r/SCPSecretLab
- **URL:** <https://www.reddit.com/r/SCPSecretLab/comments/1tly7cq/zombies_are_boring/>
- **发布日期 / 访问日期:** 2026-05-24 / 2026-10-07
- **游戏 / 插件版本:** 14.2 era likely; thread does not state server build
- **分类 / 证据权重:** COMMUNITY SENTIMENT / D
- **支持的主张:** 有玩家报告被转成 049-2 后只有“跑近并攻击”的重复体验，且有人称玩家会自杀/退出；回复也反驳僵尸无聊，强调多人 Horde 可很强且能快速结束对局。
- **摘要:** 同一讨论串内既有玩法单调与自杀/退出投诉，也有“有趣/强势/成群很有效”的反向意见。适合作为角色威胁路线的两面证据。
- **限制:** 一个 Reddit 讨论；OP关于“多数玩家自杀/退出”的数字没有数据支撑，不能引用为总体比例。
- **独立来源组:** Reddit / 049-2 experience discussion

## D. 服务器与改造生态

### SERVER-001 — 官方社区服务器指南

- **领域 / 来源类型:** 服务器 / Northwood 官方服务器规范（S1）
- **标题 / 发布者:** 社区 服务器 Guidelines / Northwood Studios
- **URL:** <https://scpslgame.com/Verified_server_rules.pdf>
- **发布日期 / 访问日期:** 页面版本发布日期未在抓取中确认为当期；截至 2026-10-07 可访问 / 2026-10-07
- **游戏 / 插件版本:** 服务器 policy; not a gameplay build
- **分类 / 证据权重:** SERVER PRACTICE / A
- **支持的主张:** 社区 server 可以 mod，但必须正确申报；短时 staff-organized event 是被规则承认的一类用法。
- **摘要:** 指引区分 vanilla、modded 与 transparently modded，并约束服务器状态说明。
- **限制:** 证明政策允许某类运营，不证明任何事件玩法好玩或无害。
- **独立来源组:** Northwood / 社区 服务器 Guidelines

### SERVER-002 — Noah’s Nation 活动服公开说明

- **领域 / 来源类型:** 服务器 / 服务器开发者公开仓库自述（S2）
- **标题 / 发布者:** AutoEvents / Noah’s Nation SCP:SL server
- **URL:** <https://github.com/uncarve/AutoEvents>
- **发布日期 / 访问日期:** Repo 页面活动时间不确定；README 声明服务该服务器 / 2026-10-07
- **游戏 / 插件版本:** 未知; current server build unknown
- **分类 / 证据权重:** SERVER PRACTICE / D
- **支持的主张:** 至少有一个服务器用专有插件承载自动/手动小型游戏事件、玩家投票和胜者下一局角色选择。
- **摘要:** Repo 自述是 Noah’s Nation 的私有 event/mode plugin，包含球生存、Hide-and-Seek 等独立模式及 event/vote 命令。
- **限制:** 没有公开配置、玩家反馈、活跃状态、时长、参与率或与普通 round 的并发细节；不是品质证明。
- **独立来源组:** Noah’s Nation / AutoEvents repository

### SERVER-003 — 中文梦之樱服务器目录条目

- **领域 / 来源类型:** 服务器 / 第三方服务器列表的服主自述（S2）
- **标题 / 发布者:** [CN]梦之樱服务器 插件一服 / GameMonitoring
- **URL:** <https://gamemonitoring.net/scp-secret-laboratory/servers/13963559>
- **发布日期 / 访问日期:** directory listing date not established; snapshot accessed 2026-10-07
- **游戏 / 插件版本:** 当前 listed build/status not independently confirmed
- **分类 / 证据权重:** SERVER PRACTICE / D
- **支持的主张:** 中文社区至少公开宣传包含插件角色、更多特遣队、特殊事件和强化 SCP 的 heavily modded server。
- **摘要:** 列表名称由服主选择，能作为中文服务器样本存在及 modding style 的线索。
- **限制:** 第三方列表非 Northwood；页面标题不足以说明任何 event 流程、在线人数、实际部署频率或玩家评价；不把它当“成熟玩法成功”案例。
- **独立来源组:** GameMonitoring / Dream Cherry CN server listing

## E. 插件与技术先例

### TECH-001 — LabAPI 官方扩展边界

- **领域 / 来源类型:** 技术 / Northwood 官方 GitHub（S1）
- **标题 / 发布者:** LabAPI / Northwood Studios
- **URL:** <https://github.com/northwood-studios/LabAPI>
- **发布日期 / 访问日期:** 持续提交 / 2026-10-07
- **游戏 / 插件版本:** 当前 master；具体 release tag 未用于此项能力边界
- **分类 / 证据权重:** FACT / A
- **支持的主张:** 官方框架提供 server-side plugin loader、game mechanics wrappers 和事件接口；具体安全性仍需本仓库代码审查。
- **摘要:** 官方项目定位是 SCP:SL server-side modding framework。
- **限制:** 存在框架不等于 Emergency 事件 已有同等接口/能力；不把它升级成生产契约。
- **独立来源组:** Northwood / LabAPI

### TECH-002 — AutoEvent 的 mini-game 模式

- **领域 / 来源类型:** 技术 / 插件作者公开仓库（S1 项目源）
- **标题 / 发布者:** AutoEvent / MedveMarci
- **URL:** <https://github.com/MedveMarci/AutoEvent>
- **发布日期 / 访问日期:** 持续更新；页上版本/target build 未明确 / 2026-10-07
- **游戏 / 插件版本:** LabAPI plugin; exact compatible game/API version UNKNOWN
- **分类 / 证据权重:** FACT / A（仅仓库公开功能说明）
- **支持的主张:** 生态中已有通过自定义地图/规则实现 MTF vs Chaos、Zombie Infection、Nuke Run 等 mini-game 的插件先例。
- **摘要:** README 列出 26 个 mini-games；多为 round takeover 或独立小模式，而不是保留原生回合并插入局部 objective。
- **限制:** README 功能清单不证明活跃服部署、玩家接受度或与普通 respawn 并存。
- **独立来源组:** MedveMarci / AutoEvent

### TECH-003 — EXILED Lights 资源写入先例与警告

- **领域 / 来源类型:** 技术 / 插件公开仓库（S1 项目源）
- **标题 / 发布者:** Lights / ImBeryl
- **URL:** <https://github.com/ImBeryl/Lights>
- **发布日期 / 访问日期:** Repo 更新时间早于研究日；README 当前快照 / 2026-10-07
- **游戏 / 插件版本:** EXILED generation/version not confirmed; compatibility with 14.2.7 unknown
- **分类 / 证据权重:** FACT / A（仅 README 所述）
- **支持的主张:** 插件能够按 room/zone 改灯色/强度/blackout、锁门并配置自动 preset；作者自己注明门锁功能“works weird”。
- **摘要:** 这既是 light/door 写入的技术先例，也显示门状态叠加并非可靠事务。
- **限制:** 年代旧、作者警告、无实时服验证；不可作为当前 API 或安全出口保证。
- **独立来源组:** ImBeryl / Lights

### TECH-004 — 全回合停电插件

- **领域 / 来源类型:** 技术 / EXILED 插件公开仓库（S1 项目源）
- **标题 / 发布者:** Blackout / x0jony
- **URL:** <https://github.com/x0jony/Blackout>
- **发布日期 / 访问日期:** Repo 当前可读、提交历史主要为 2024 前后 / 2026-10-07
- **游戏 / 插件版本:** Old EXILED target; exact supported build unknown
- **分类 / 证据权重:** FACT / A（仅代码仓库 README）
- **支持的主张:** 公开插件把整局 设施 灯关闭，为玩家随机提供光源，并要求启动三台原生 Generator 才恢复。
- **摘要:** 证明曾有“full-round dark mode + generator restoration”的实现先例；与当前原版 Generator=079 recontain 的语义冲突，是本项目应避免复制的反例。
- **限制:** 一个低关注仓库，无法证明该玩法有人长期运营或玩家喜欢；年代旧、无用户体验报告。
- **独立来源组:** x0jony / Blackout

### TECH-005 — CustomRespawnWaves 注册模式

- **领域 / 来源类型:** 技术 / 插件公开仓库（S1 项目源）
- **标题 / 发布者:** CustomRespawnWaves / SlejmUr
- **URL:** <https://github.com/SlejmUr/CustomRespawnWaves>
- **发布日期 / 访问日期:** Repo release/date 未确认为当前 / 2026-10-07
- **游戏 / 插件版本:** 未知; 1-star small repository
- **分类 / 证据权重:** FACT / A（仅示例代码/README）
- **支持的主张:** 有第三方 API 以 time-based wave class + register-on-plugin-enable 的方式扩展 respawn wave。
- **摘要:** README 说明通过 `CustomTimeBasedWave` 和 `RegisterWave()` 注册。
- **限制:** 不能证明不影响 vanilla queue、wave balance、participant lease、round end 或当前 LabAPI 兼容性。
- **独立来源组:** SlejmUr / CustomRespawnWaves

### TECH-006 — 中文 PSCFaction 角色/增援案例

- **领域 / 来源类型:** 技术 / 中文 LabAPI 插件公开仓库（S1 项目源）
- **标题 / 发布者:** PSCFaction / whystars
- **URL:** <https://github.com/whystars/PSCFaction>
- **发布日期 / 访问日期:** README 标 LabAPI 1.1.7；repo 活动状态快照 / 2026-10-07
- **游戏 / 插件版本:** LabAPI 1.1.7；release/build compatibility needs live verification
- **分类 / 证据权重:** FACT / A（仅仓库玩法契约）
- **支持的主张:** 一个中文定制 faction 用指定警卫角色启动广播作为召援条件，带主/应急增援、阵营关系、定点刷新与配置化提示。
- **摘要:** README 描述了一个“通话成功→友军增援；发起者死亡→应急增援并叛变”的分支，能作为状态生命周期和失败分支技术样例。
- **限制:** 4 stars 的单项目，不说明服务器使用规模或用户反馈；不能当作可直接移植的 M02/EE contract。
- **独立来源组:** whystars / PSCFaction

### TECH-007 — 中文 STS-5 高介入事件案例

- **领域 / 来源类型:** 技术 / 中文 LabAPI 插件公开仓库（S1 项目源）
- **标题 / 发布者:** STSFifth / whystars
- **URL:** <https://github.com/whystars/STSFifth>
- **发布日期 / 访问日期:** GitHub 页面更新于 2026-08 左右 / 2026-10-07
- **游戏 / 插件版本:** LabAPI target; exact current build not independently run
- **分类 / 证据权重:** FACT / A（仅仓库 README）
- **支持的主张:** 可实现延迟从 Spectator 选择 3–6 个玩家、custom role/loadout/HUD/CASSIE、custom Warhead 与胜负结束。
- **摘要:** README 公开说明 STS-5 会按延迟选观察者并提供自定义任务 HUD；其 Omega warhead 可停止 Alpha Warhead、造成群体处置/传送并强制胜利。
- **限制:** 这是极强 round override 的实现先例，不等于应采用；没有玩家评测、活动频率或相容性测试。
- **独立来源组:** whystars / STSFifth

### TECH-008 — SCP-008 感染插件

- **领域 / 来源类型:** 技术 / LabAPI 插件公开仓库（S1 项目源）
- **标题 / 发布者:** SCP-008-X-LabAPI / FrikandelbroodjeCommunity
- **URL:** <https://github.com/FrikandelbroodjeCommunity/SCP-008-X-LabAPI>
- **发布日期 / 访问日期:** Repo 当前页面 / 2026-10-07
- **游戏 / 插件版本:** LabAPI; release target version not confirmed
- **分类 / 证据权重:** FACT / A（仅源码 README）
- **支持的主张:** Infection can use explicit hit/item source, HP drain, 1-HP floor, death-to-zombie conversion and cure items.
- **摘要:** 插件示例通过感染状态与可用物品构成完整感染 loop，包括没有 049 时生成感染物品的配置。
- **限制:** 是新感染玩法，不是 Beta-7 room cleanse、现场交互或真实污染区域证据；不能据其推断玩家满意度。
- **独立来源组:** FrikandelbroodjeCommunity / SCP-008-X

### TECH-009 — 历史 UIU reinforcement 插件

- **领域 / 来源类型:** 技术 / 旧 EXILED 插件仓库（S1 项目源）
- **标题 / 发布者:** UIU Rescue Squad / Marco15453-Archived
- **URL:** <https://github.com/Marco15453-Archived/UIURescueSquad>
- **发布日期 / 访问日期:** 仓库已标注 ABANDONED，归档 2023-11 左右 / 2026-10-07
- **游戏 / 插件版本:** 历史 EXILED / old game build; unsupported
- **分类 / 证据权重:** FACT / A（仓库状态/README）
- **支持的主张:** 旧插件曾将 UIU 作为可替代一波 NTF 的武装支援小队，而不是调查型单位。
- **摘要:** README 公开 UIU spawn chance, role size, entrance announcements, replacement for NTF and RespawnTimer integration.
- **限制:** 已弃用，缺玩家反馈；只能说明旧插件曾选择“UIU=NTF reinforcement reskin/support”，也因此不能证明该身份有成功或 lore 正确性。
- **独立来源组:** Marco15453-Archived / UIU Rescue Squad

## 证据分布口径

- 领域 分布：原生 SL 14；设定 4；社区 10；服务器 3；技术 先例 9（合计 40 条）。
- 证据 Weight：A 28、B 0、C 0、D 12、E 0。A 只指向官方/原始材料能直接证明的特定事实或仓库自述；并不代表其设计更好。D 是单条论坛或单个服务器条目。
- 没有 B 级“多个成熟服务器经验一致”样本，也没有把中文社群观点提升为社区趋势。
- 证据 Weight 不表示相互印证后的设计信心；研究档案 置信度 另外考虑证据独立性、版本和覆盖范围。
