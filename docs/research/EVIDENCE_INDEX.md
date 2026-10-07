# Phase 4 — Evidence Index

研究日期：2026-10-07。固定对象为五张 Gameplay Sample。Evidence ID 在各 Dossier 间共用；检索摘要不是证据，只有打开的原始页面、官方资料或项目仓库进入本索引。

## 版本与解释边界

- SCP:SL 官方公告显示本轮检索到的最新正式版本为 **14.2.7（2026-05-30）**；官方 Wiki 的 Updates 索引最后编辑于 2026-08-27，但索引只列到 14.2.5。官方 Wiki 单项机制页面并不总标注适用 build，故下列机制证据标为“当前参考／版本敏感”，部署服务器仍须按实际 build 验证。
- SCP Wiki 的 MTF / GOI 页面是协作式虚构材料，存在多个 Canon；它们准确证明“该页面如何定义”，不能证明所有 SCP 作品只有一个固定版本。
- 社区帖子只证明该发帖者及该讨论串中可见的观点。本文没有将点赞数或单帖提升为整体玩家共识。
- 公开插件仓库只证明 README / 源码中记录了一个技术先例；不证明它目前仍兼容、被大量服务器采用或得到玩家认可。

## A. SCP:SL Native Mechanics

### SL-001 — 官方 14.2.7 发布公告

- **Domain / Source Type:** SCP:SL Native / Northwood 官方 Steam 公告（S1）
- **Title / Publisher:** “14.2.7 is out.” / Northwood Studios
- **URL:** <https://steamcommunity.com/games/700330/announcements/detail/678499812547495757>
- **Published / Accessed:** 2026-05-30 / 2026-10-07
- **Game / Plugin Version:** SCP:SL 14.2.7
- **Classification / Weight:** FACT / A
- **Claim Supported:** 研究日附近最新可确认的正式版本基线为 14.2.7。
- **Summary:** 官方 Steam 公告页标题和发布日期标明 14.2.7 于 2026-05-30 发布。
- **Limitations:** 不证明任一社区服已升级到此版本；公告正文抓取不稳定。本轮服务器实际 build 未知。
- **Independent Source Group:** Northwood release announcement / 14.2.7

### SL-002 — 官方 Wiki Updates 索引

- **Domain / Source Type:** SCP:SL Native / Northwood 运营的官方 Wiki（S1）
- **Title / Publisher:** Updates / SCP:SL English Official Wiki
- **URL:** <https://en.scpslgame.com/index.php?title=Updates>
- **Published / Accessed:** 持续维护；页面显示最后编辑 2026-08-27 / 2026-10-07
- **Game / Plugin Version:** 页面索引记录到 14.2.5（2026-01-07），未列出后来公告中的 14.2.6 / 14.2.7
- **Classification / Weight:** FACT / A
- **Claim Supported:** 官方 Wiki 本身与官方 release feed 的版本索引存在延迟；不能只凭 Wiki 更新表判定最新版本。
- **Summary:** 官方 Wiki 更新索引显示 14.2.5 为最靠前版本，但官方 Steam 新闻后续发布 14.2.7。
- **Limitations:** 更新页面不完整不代表机制页面全部过时；逐项事实仍需按页面日期及版本状态审查。
- **Independent Source Group:** Northwood official Wiki update index

### SL-003 — Respawn / Spectator / Mini-wave

- **Domain / Source Type:** SCP:SL Native / 官方 Wiki（S1）
- **Title / Publisher:** Spawning Mechanics / SCP:SL English Official Wiki
- **URL:** <https://en.scpslgame.com/index.php?title=Spawning_Mechanics>
- **Published / Accessed:** 页面最后修改 2026-10-06 / 2026-10-07
- **Game / Plugin Version:** 当前官方 Wiki 参考；具体服务器配置及 build unknown
- **Classification / Weight:** FACT / A
- **Claim Supported:** MTF / Chaos reinforcement 和 round-start 使用不同生成机制；复活玩家来自 Spectator 队列，且存在 Primary / Mini-wave、Influence 与可配置时间。
- **Summary:** 官方页说明 MTF / Chaos 使用 Respawn Tokens；Primary Wave 后可通过 Influence 达成 Mini-wave，默认时序和人数受服端 population/config 影响。Spectator 可观看存活玩家，也有自身准备/选择行为。
- **Limitations:** 服务器可以改参数；本证据不能预测某一服的波次时间。事件额外占用 Spectator 可能改变等待体验，但具体幅度是 DESIGN INFERENCE。
- **Independent Source Group:** SCP:SL official Wiki / spawning

### SL-004 — 原版 MTF 的任务语境

- **Domain / Source Type:** SCP:SL Native / 官方 Wiki（S1）
- **Title / Publisher:** Mobile Task Force / SCP:SL English Official Wiki
- **URL:** <https://en.scpslgame.com/index.php?title=Mobile_Task_Force>
- **Published / Accessed:** 页面编辑日期未确认 / 2026-10-07
- **Game / Plugin Version:** 当前 Wiki 参考；版本未绑定
- **Classification / Weight:** FACT / A
- **Claim Supported:** 原版 MTF 的游戏目标围绕进入设施、收容/消灭 SCP、撤出 Foundation 人员，并不是一个带复杂任务系统的专属小队。
- **Summary:** 官方角色页说明 MTF 单位/装备，并链接到当前胜负与复活规则；配合原版队伍状态，支撑“标准清扫与撤出”是自然基准。
- **Limitations:** 页面没有提供玩家任务理解实验，也没有要求每一波必须按清单完成额外 objective。
- **Independent Source Group:** SCP:SL official Wiki / MTF

### SL-005 — 设施分区与路线条件

- **Domain / Source Type:** SCP:SL Native / 官方 Wiki（S1）
- **Title / Publisher:** Light Containment Zone; Heavy Containment Zone; Entrance Zone; Surface Zone; Decontamination Process
- **URLs:** <https://en.scpslgame.com/index.php?title=Light_Containment_Zone> · <https://en.scpslgame.com/index.php?title=Heavy_Containment_Zone> · <https://en.scpslgame.com/index.php?title=Entrance_Zone> · <https://en.scpslgame.com/index.php?title=Surface_Zone> · <https://en.scpslgame.com/index.php?title=Decontamination_Process>
- **Published / Accessed:** 持续更新；各页编辑日不一 / 2026-10-07
- **Game / Plugin Version:** 当前 Wiki 参考；服务器地图种子、配置和路径因局变化
- **Classification / Weight:** FACT / A
- **Claim Supported:** 地图路线不是固定模板；分区、checkpoint、电梯、表面撤离点、LCZ Decontamination 会改变行动窗口。
- **Summary:** LCZ 有多个可能布局、特殊房间和通向 HCZ 的 checkpoint；HCZ 有多种布局；LCZ Decontamination 以定时流程迫使人员移动；Surface 保留撤离、复活入口与 Warhead 控制点。
- **Limitations:** Wiki 地图概述不能替代各布局的实际通行时间；无全地图步行采样或双人火力走测。
- **Independent Source Group:** SCP:SL official Wiki / map and decontamination pages

### SL-006 — Emergency Power Station 与 079 收容

- **Domain / Source Type:** SCP:SL Native / 官方 Wiki（S1）
- **Title / Publisher:** SCP-079; Emergency Power Station / SCP:SL English Official Wiki
- **URLs:** <https://en.scpslgame.com/index.php?title=079> · <https://en.scpslgame.com/index.php?title=Emergency_Power_Station>
- **Published / Accessed:** 持续更新 / 2026-10-07
- **Game / Plugin Version:** 当前 Wiki 参考；实际服务器 build unknown
- **Classification / Weight:** FACT / A
- **Claim Supported:** Generator 是解锁并执行 SCP-079 recontainment 的原生对象，不是通用设施供电修复按钮。
- **Summary:** 三个 Emergency Power Station / Generators 在 HCZ；需要 Armory Access 2 Keycard，启动各自 125 秒充能；完成后须在 079 收容室按下按钮。启动会通知 079 并可被其队友阻挠。
- **Limitations:** 精确时序、取消/恢复细节会受版本改变；设计不可把“启动 Generator”直接描述为原版供电恢复。
- **Independent Source Group:** SCP:SL official Wiki / SCP-079 recontainment

### SL-007 — 079 原生 blackout / door control

- **Domain / Source Type:** SCP:SL Native / 官方 Wiki（S1）
- **Title / Publisher:** SCP-079 / SCP:SL English Official Wiki
- **URL:** <https://en.scpslgame.com/index.php?title=079>
- **Published / Accessed:** 持续更新 / 2026-10-07
- **Game / Plugin Version:** 当前 Wiki 参考，个别数值须按 14.2.7 实服复核
- **Classification / Weight:** FACT / A
- **Claim Supported:** 黑灯和门控已是 SCP-079 的原版对抗能力；额外事件不能假设独占这些资源。
- **Summary:** 页面记录 079 可进行房间 blackout、后期 zone blackout、远程门控制；当前描述中 zone blackout 为 60 秒并消耗 AP。
- **Limitations:** 页面与 build 同步状态未逐项由官方 patch 核验；不将页面数值作为 Event 设计常量。
- **Independent Source Group:** SCP:SL official Wiki / SCP-079 abilities

### SL-008 — 049 与环境污染不是同一事实

- **Domain / Source Type:** SCP:SL Native / 官方 Wiki（S1）
- **Title / Publisher:** SCP-049 / SCP:SL English Official Wiki
- **URL:** <https://en.scpslgame.com/index.php?title=SCP-049>
- **Published / Accessed:** 持续更新 / 2026-10-07
- **Game / Plugin Version:** 当前 Wiki 参考；数值版本敏感
- **Classification / Weight:** FACT / A
- **Claim Supported:** 原版 049 的核心回合影响是杀人、复活 corpse 成为 049-2 及支援僵尸；房间污染不是其原版“感染场”。
- **Summary:** 049 可在 corpse 尚未 respawn/decay 时通过交互复活人类；也能复活 049-2。官方玩法页没有 M07 式污染区域或 Cleanse 世界效果。
- **Limitations:** 不否定事件/插件添加环境危害；它们须明确标作 plugin representation。
- **Independent Source Group:** SCP:SL official Wiki / SCP-049

### SL-009 — 049-2 是活动角色威胁

- **Domain / Source Type:** SCP:SL Native / 官方 Wiki（S1）
- **Title / Publisher:** SCP-049-2 / SCP:SL English Official Wiki
- **URL:** <https://en.scpslgame.com/index.php?stableid=3782&title=SCP-049-2>
- **Published / Accessed:** 页面最后修改 2025-08-30 / 2026-10-07
- **Game / Plugin Version:** Recent but version-sensitive; 14.2.7 实服未核对
- **Classification / Weight:** FACT / A
- **Claim Supported:** 049-2 由 049 复活玩家产生；其威胁取决于数量/支援，且其存活计入胜负规则时有专门语义。
- **Summary:** 官方页说明 049-2 的角色能力、复活来源和团队胜负中的特殊处理。
- **Limitations:** 不是所有“生化污染”或 M07 typed WorldEffect 的来源；不要用 049-2 数量代替环境状态。
- **Independent Source Group:** SCP:SL official Wiki / SCP-049-2

### SL-010 — 物品移动与丢失

- **Domain / Source Type:** SCP:SL Native / 官方 Wiki（S1）
- **Title / Publisher:** Inventory Mechanics / SCP:SL English Official Wiki
- **URL:** <https://en.scpslgame.com/index.php?title=Inventory_Mechanics>
- **Published / Accessed:** 持续更新 / 2026-10-07
- **Game / Plugin Version:** 当前 Wiki 参考
- **Classification / Weight:** FACT / A
- **Claim Supported:** 物品可被玩家丢弃/投掷，死亡与战斗会改变携带人；任务物确实可能易手、落地或被放到非预期位置。
- **Summary:** 官方页确认玩家能投掷持有物品；不同物品有原生效果。配合普通库存与角色死亡行为，这使目标物不能假定始终在原持有者身上。
- **Limitations:** 游戏原生物品没有事件任务的 serial ownership、最后确认区域或防藏匿协议。
- **Independent Source Group:** SCP:SL official Wiki / inventory

### SL-011 — Workstation 的实际用途

- **Domain / Source Type:** SCP:SL Native / 官方 Wiki（S1）
- **Title / Publisher:** Workstation / SCP:SL English Official Wiki
- **URL:** <https://en.scpslgame.com/index.php?title=Workstation>
- **Published / Accessed:** 页面最后编辑 2026-09-30 / 2026-10-07
- **Game / Plugin Version:** 当前 Wiki 参考
- **Classification / Weight:** FACT / A
- **Claim Supported:** Workstation 是原生武器配件台，不是可直接承载案件档案/调查证据的原生终端。
- **Summary:** 官方页面说明 Workstation 用于增加/移除武器配件。
- **Limitations:** Event 可把它当作经过声明的替代交互点，但不能称它原生支持读取设施转移记录。
- **Independent Source Group:** SCP:SL official Wiki / Workstation

### SL-012 — Door mechanics 页面声明过时风险

- **Domain / Source Type:** SCP:SL Native / 官方 Wiki（S1）
- **Title / Publisher:** Door Mechanics / SCP:SL English Official Wiki
- **URL:** <https://en.scpslgame.com/index.php?title=Door_Mechanics>
- **Published / Accessed:** 页面日期不明、页面自述待重写 / 2026-10-07
- **Game / Plugin Version:** VERSION UNKNOWN / HISTORICAL OR STALE
- **Classification / Weight:** FACT / A（只针对页面状态）
- **Claim Supported:** 当前公开门机制页明确警告内容可能已过时或错误。
- **Summary:** 页面隐藏并声明将重做；只适合确认“门类型/抗性/权限/开关速度等有多种机制”，不能支撑具体数值和事件规则。
- **Limitations:** 所有黑障门锁、出口安全、079 仲裁应继续作为 runtime/live validation，而非用旧表格推演。
- **Independent Source Group:** SCP:SL official Wiki / Door Mechanics

### SL-013 — Tutorial 当前不是常规刷新职业

- **Domain / Source Type:** SCP:SL Native / 官方 Wiki（S1）
- **Title / Publisher:** Tutorial / SCP:SL English Official Wiki
- **URL:** <https://en.scpslgame.com/index.php?title=Tutorial>
- **Published / Accessed:** 页面最后编辑 2026-10-03 / 2026-10-07
- **Game / Plugin Version:** 当前 Wiki 参考
- **Classification / Weight:** FACT / A
- **Claim Supported:** Tutorial 是 unused class，可通过 Remote Admin 生成，和标准可玩阵营不同。
- **Summary:** 页面将 Tutorial 列作 unused class，列出 Surface spawn location、没有常规盟友/敌人并可由 RA 生成；社区用于事件/管理功能的扩展属于服端做法。
- **Limitations:** 官方公开页面没有说明 Tutorial 自定义 faction 与 Round End 的完整边界；不可据此声称它一定阻止或不会阻止胜负结算。
- **Independent Source Group:** SCP:SL official Wiki / Tutorial

### SL-014 — Round End 条件

- **Domain / Source Type:** SCP:SL Native / 官方 Wiki（S1）
- **Title / Publisher:** Victory Conditions / SCP:SL English Official Wiki
- **URL:** <https://en.scpslgame.com/index.php?title=Victory_Conditions>
- **Published / Accessed:** 页面编辑日未确认 / 2026-10-07
- **Game / Plugin Version:** 当前 Wiki 参考；自定义 Team 行为要代码/实服核验
- **Classification / Weight:** FACT / A
- **Claim Supported:** 原版 round-end condition 按三组原生存活阵营组合判断，winner 再由逃脱人员和存活 SCP 等因素决定。
- **Summary:** 当前页列出三类剩余存活组合作为结束条件，并注明 049-2 对“活 SCP”统计的特殊规则。
- **Limitations:** 不能仅由公开摘要推断 Tutorial / 自定义 Team 是否满足底层角色查询；这是 Runtime Decision / live test。
- **Independent Source Group:** SCP:SL official Wiki / Victory Conditions

## B. SCP Lore / Source Material

### LORE-001 — Epsilon-11、Beta-7、Nu-7 的任务条目

- **Domain / Source Type:** Lore / SCP Wiki Task Forces hub（S1，协作式原著汇总）
- **Title / Publisher:** Mobile Task Forces / SCP Wiki
- **URL:** <https://scp-wiki.wikidot.com/task-forces/noredirect/true>
- **Published / Accessed:** Hub 创建/更新年份未在可访问页确认 / 2026-10-07
- **Game / Plugin Version:** N/A；Canon version: plural
- **Classification / Weight:** FACT / A（针对该 Hub 明文）
- **Claim Supported:** E11 为内保、标准协议失效与多重 breach 情境响应；Beta-7 专注极端生化/化学/辐射 hazard 收容与清理，并考虑广域/疫情传播；Nu-7 是 battalion-scale armed response，含 CBRN platoon、engineer、NWS 等，回应重大设施失联并疑似 site-wide breach、敌方入侵或灾难。
- **Summary:** Hub 提供可对比的单位任务词条。它同时说明 MTF 规模、构成和用途可不同。
- **Limitations:** SCP Wiki 是共同创作，不是唯一 Canon。结论只写“该任务组汇总页所述”；Nu-7 CBRN profile 的独立事件形式仍是 Project Adaptation。
- **Independent Source Group:** SCP Wiki / Task Forces hub

### LORE-002 — UIU 原始机构身份

- **Domain / Source Type:** Lore / SCP Wiki UIU Hub（S1，协作式）
- **Title / Publisher:** Unusual Incidents Unit Hub / SCP Wiki
- **URL:** <https://scp-wiki.wikidot.com/unusual-incidents-unit-hub>
- **Published / Accessed:** 当前 Hub 版本日期未确认 / 2026-10-07
- **Game / Plugin Version:** N/A；Canon version plural
- **Classification / Weight:** FACT / A（针对该 Hub）
- **Claim Supported:** UIU 属于 FBI，处理美国境内难以解释的 paranormal/unusual cases，机构形象在不同写作中有不同资源与能力表现。
- **Summary:** Hub 以 FBI 文件/录用备忘录框架描述案件调查、理解异常与保护公众；作品可把 UIU 写成有经验或资源不足，不能概括成“弱版 Foundation”这一固定事实。
- **Limitations:** 不是对所有 SCP Canon 的统一法规。未证实 UIU 对 Site-02 有常设管辖权。
- **Independent Source Group:** SCP Wiki / UIU Hub

### LORE-003 — UIU 的跨组织合作与背景

- **Domain / Source Type:** Lore / SCP Wiki Groups of Interest（S1，协作式）
- **Title / Publisher:** Groups of Interest — UIU section / SCP Wiki
- **URL:** <https://scp-wiki.wikidot.com/groups-of-interest>
- **Published / Accessed:** 当前页面编辑日未逐项确认 / 2026-10-07
- **Game / Plugin Version:** N/A；Canon version plural
- **Classification / Weight:** FACT / A（针对该 GOI 页面）
- **Claim Supported:** UIU 是 FBI 背景的异常调查单位；相关故事可包含与 Foundation 的监督或联合行动。
- **Summary:** UIU 条目提及 FBI agent 背景、特定 field office、调查/对抗与部分联合行动。该材料支持“有明确授权的合作情境可以成为游戏改编”，不支持 UIU 默认进入任何 Foundation Site 并扣押物品。
- **Limitations:** Hub 列表简述不是统一适用的跨 Canon 法条。
- **Independent Source Group:** SCP Wiki / Groups of Interest

### LORE-004 — UIU 具体案件／管辖权场景

- **Domain / Source Type:** Lore / 单篇 UIU Case File（S1 原始故事）
- **Title / Publisher:** UIU File: 1972-055 (Case File “Faultline”) / SCP Wiki
- **URL:** <https://scp-wiki.wikidot.com/uiu-file-1972-055>
- **Published / Accessed:** 原文页面发布时间未核验 / 2026-10-07
- **Game / Plugin Version:** N/A；单篇故事，不等于统一 Canon
- **Classification / Weight:** FACT / A（只作此故事事实）
- **Claim Supported:** UIU 行动可以由特定异常案件、权限和与 Foundation 的谈判/合作关系构成；其权限不是自动覆盖 Site-02 的泛用执法令。
- **Summary:** 个别案例表现 UIU 介入异常事件、拘留未授权者或与 Foundation 交涉，适合作为权限必须在剧情中交代的例子。
- **Limitations:** 个别故事不得泛化为所有 UIU 的固定授权模式。
- **Independent Source Group:** SCP Wiki / UIU Case File 1972-055

## C. Player Community

### COMM-001 — Late game MTF/Chaos 的目标感

- **Domain / Source Type:** Community / Reddit 单一讨论（S4）
- **Title / Publisher:** “Game needs more stuff for MTF and Chaos to do in Late Game” / r/SCPSecretLab
- **URL:** <https://www.reddit.com/r/SCPSecretLab/comments/1tfustn/game_needs_more_stuff_for_mtf_and_chaos_to_do_in/>
- **Published / Accessed:** 2026-05-17 / 2026-10-07
- **Game / Plugin Version:** 14.2-era likely; author did not state server version/config
- **Classification / Weight:** COMMUNITY SENTIMENT / D
- **Claim Supported:** 有玩家认为后期重复的 MTF/Chaos wave 逐渐变成无计划的冲锋、死亡和再刷新，并提出回收 SCP item / special weapon 作为额外目标。
- **Summary:** OP 把早/中/后期体验区分，认为 late game 任务感弱；评论有玩家认同“入局时不了解局势”本身能增加临场感，也有提案让玩家取出物品。
- **Limitations:** 单个 Reddit 贴及其评论，不代表普遍偏好；也同时提供反证：信息未知和无完整全局指引可能是角色代入的一部分。
- **Independent Source Group:** Reddit / Unknown_Ladder late-game MTF thread

### COMM-002 — 新玩家不理解跨队伍目标

- **Domain / Source Type:** Community / Reddit 单一讨论（S4）
- **Title / Publisher:** “Don’t understand the Objective” / r/SCPSecretLab
- **URL:** <https://www.reddit.com/r/SCPSecretLab/comments/1n7vnmr/dont_understand_the_objective/>
- **Published / Accessed:** 2025-09-04 / 2026-10-07
- **Game / Plugin Version:** 14.1/14.2 era not stated precisely
- **Classification / Weight:** COMMUNITY SENTIMENT / D
- **Claim Supported:** 新玩家报告其不知道跨死后换阵营的目标逻辑；回复指出不同 life 的阵营目标和“以当前角色贡献为单位”的理解框架。
- **Summary:** 原帖困惑“我死后会变 CI/MTF，为什么争胜？”评论呈现对 faction-shuffle 的解释，并有人说这正是游戏特点。
- **Limitations:** 讨论同时有“规则不清”和“队伍轮换是核心体验”的相反意见；它支持简洁教学价值，不支持把每一回合改成固定任务制。
- **Independent Source Group:** Reddit / newbie objective discussion

### COMM-003 — 队伍轮换与个体投入存在争议

- **Domain / Source Type:** Community / Reddit 单一讨论串（S4）
- **Title / Publisher:** “SL Has a SERIOUS Respawn Problem” / r/SCPSecretLab
- **URL:** <https://www.reddit.com/r/SCPSecretLab/comments/1ivw4wt/sl_has_a_serious_respawn_problem/>
- **Published / Accessed:** 2025-02-22 / 2026-10-07
- **Game / Plugin Version:** 14.0 era, pre-14.2; exact build unknown
- **Classification / Weight:** COMMUNITY SENTIMENT / D
- **Claim Supported:** 部分玩家认为跨阵营复活会削弱对自己早期贡献的归属；评论也反对把游戏改造成固定阵营竞争。
- **Summary:** OP 举例玩家努力帮助 Foundation 后死去，接着作为 Chaos 出生并感到自己在反对之前的努力；评论争论这是不是设计缺陷还是游戏的非竞技定位。
- **Limitations:** 旧一代 respawn 机制讨论；反映争议和角色转换风险，不代表 14.2.7 的玩家分布。
- **Independent Source Group:** Reddit / respawn allegiance discussion

### COMM-004 — 后期 wave 体验与 Spectator 等待风险

- **Domain / Source Type:** Community / Reddit 单一讨论（S4）
- **Title / Publisher:** “Any servers that’s only the first phase?” / r/SCPSecretLab
- **URL:** <https://www.reddit.com/r/SCPSecretLab/comments/1qzv9gu/any_servers_thats_only_the_first_phase/>
- **Published / Accessed:** 2026 年初（原页显示约 6 个月前；具体日未能核实）/ 2026-10-07
- **Game / Plugin Version:** Unknown
- **Classification / Weight:** COMMUNITY SENTIMENT / D
- **Claim Supported:** 有新玩家把 MTF/Chaos 反复进场、死亡、等待下一波视为拖沓，并偏好仅保留前期逃生阶段；评论将其视为游戏的一个必要阶段或建议 RP server。
- **Summary:** 这是明确的反向证据：额外 mission 可能帮助方向感，但也可能无法解决用户本来就不喜欢后期 wave 的问题；重度任务目标甚至可能进一步延长此阶段。
- **Limitations:** 单个新玩家需求，评论样本小；不代表多数玩家或运营服意见。
- **Independent Source Group:** Reddit / first-phase-only server request

### COMM-005 — Event rounds 是否适合原版游戏

- **Domain / Source Type:** Community / Reddit 单一讨论（S4）
- **Title / Publisher:** “Why don’t they add event rounds” / r/SCPSecretLab
- **URL:** <https://www.reddit.com/r/SCPSecretLab/comments/18q8og7/why_dont_they_add_event_rounds/>
- **Published / Accessed:** 2023 年 12 月（页面相对时间）/ 2026-10-07
- **Game / Plugin Version:** 13.x era; historical
- **Classification / Weight:** COMMUNITY SENTIMENT / D
- **Claim Supported:** 对 event-round 有兴趣的玩家存在；回复也有人认为这不适合 base game、应由 plugins/modded servers 提供。
- **Summary:** 原帖提出定期特殊对局；多个短回复把 event rounds 指向 modded server / plugin，并质疑其与 base game 目标的契合度。
- **Limitations:** 历史单帖、小样本；不可视为官方设计政策或社区共识。
- **Independent Source Group:** Reddit / event rounds suggestion

### COMM-006 — 原版 079 blackout 感受分歧

- **Domain / Source Type:** Community / Reddit 单一讨论串（S4）
- **Title / Publisher:** “Was 14.0 rushed?” / r/SCPSecretLab
- **URL:** <https://www.reddit.com/r/SCPSecretLab/comments/1hs9nou/was_140_rushed/>
- **Published / Accessed:** 2025-01-03 / 2026-10-07
- **Game / Plugin Version:** 14.0 release era; pre-14.2
- **Classification / Weight:** COMMUNITY SENTIMENT / D
- **Claim Supported:** 该讨论中有人觉得 HCZ zone blackout 变成不太有威胁的“不便”，也有人认为 blackout 应持续更久以增强恐怖感。
- **Summary:** 同一讨论串直接展示“blackout 是有效恐怖压迫”与“只是 inconvenience”两种体验解释。
- **Limitations:** 14.0 的光照对象、平衡和地图与 14.2.7 不同；观点仅作机制方向反证。
- **Independent Source Group:** Reddit / 14.0 blackout discussion

### COMM-007 — 旧版 lighting patch 的可读性争议

- **Domain / Source Type:** Community / Steam 讨论串（S4）
- **Title / Publisher:** “Game is TOO DARK since lighting patch” / SCP:SL Steam Discussions
- **URL:** <https://steamcommunity.com/app/700330/discussions/0/3288067088096445872/>
- **Published / Accessed:** 2018-04-15 / 2026-10-07
- **Game / Plugin Version:** v7/v8-era likely; HISTORICAL
- **Classification / Weight:** COMMUNITY SENTIMENT / D
- **Claim Supported:** 部分玩家把黑暗当作可读性/视力不适，另一些玩家认为黑暗提供恐怖气氛、掩护与夜视价值。
- **Summary:** 五条评论内存在明确正反意见；负面谈 gamma、亮度和 flashlight，正面谈恐怖气氛与 SCP 利益。
- **Limitations:** 很旧，样本极小，发生在旧 lighting patch；只能证明体验存在权衡，不能预测当前光照。
- **Independent Source Group:** Steam / 2018 lighting patch thread

### COMM-008 — 从全局全黑开局的反对意见

- **Domain / Source Type:** Community / Steam 讨论串（S4）
- **Title / Publisher:** “Generator Malfunction (Dark Level)” / SCP:SL Steam Suggestions & Feedback
- **URL:** <https://steamcommunity.com/app/700330/discussions/10/2849047119437146604/>
- **Published / Accessed:** 2020-09-27 至 2020-10-07 / 2026-10-07
- **Game / Plugin Version:** v10-era; HISTORICAL
- **Classification / Weight:** COMMUNITY SENTIMENT / D
- **Claim Supported:** 该全黑开局提案出现“没有手电会被迫黏着队伍、影响探索”和“从黑暗开局令人烦”的反对意见。
- **Summary:** 页面有四条回复；至少两条反对，重点是早期资源搜索与自由移动被压缩。
- **Limitations:** 2020 旧版本、短讨论；不等价于短时局部黑障，也不能据此断言现代玩家普遍反感。
- **Independent Source Group:** Steam / generator malfunction suggestion

### COMM-009 — 重复 reinforcement 对 SCP 阵营压力

- **Domain / Source Type:** Community / Reddit 单一讨论（S4）
- **Title / Publisher:** “Playing as SCP is not fun nowadays” / r/SCPSecretLab
- **URL:** <https://www.reddit.com/r/SCPSecretLab/comments/1kpmfk9/playing_as_scp_is_not_fun_nowadays/>
- **Published / Accessed:** 2025 年 5 月（页面约 1.4 年前的索引与 Reddit 时间标记不完全一致，具体日以页面时间标记为准）/ 2026-10-07
- **Game / Plugin Version:** 作者自述 unmodded 25-player setting；版本不详
- **Classification / Weight:** COMMUNITY SENTIMENT / D
- **Claim Supported:** 有 SCP 玩家报告连续 Primary/Mini-wave 带来不间断战斗压力；为额外刷入一支特殊队伍提供反证。
- **Summary:** 作者将 Mini-wave 持续补入与 SCP 缺少恢复窗口联系起来，并指出人数、道具和地图布局影响战斗。
- **Limitations:** 单一抱怨帖、作者主动承认是 rant；原帖子具体玩法设置可能不是当前主流服务器。
- **Independent Source Group:** Reddit / SCP respawn pressure discussion

### COMM-010 — SCP-049-2 的玩法反馈存在分歧

- **Domain / Source Type:** Community / Reddit 单一讨论串（S4）
- **Title / Publisher:** “Zombies are boring” / r/SCPSecretLab
- **URL:** <https://www.reddit.com/r/SCPSecretLab/comments/1tly7cq/zombies_are_boring/>
- **Published / Accessed:** 2026-05-24 / 2026-10-07
- **Game / Plugin Version:** 14.2 era likely; thread does not state server build
- **Classification / Weight:** COMMUNITY SENTIMENT / D
- **Claim Supported:** 有玩家报告被转成 049-2 后只有“跑近并攻击”的重复体验，且有人称玩家会自杀/退出；回复也反驳僵尸无聊，强调多人 Horde 可很强且能快速结束对局。
- **Summary:** 同一讨论串内既有玩法单调与自杀/退出投诉，也有“有趣/强势/成群很有效”的反向意见。适合作为角色威胁路线的两面证据。
- **Limitations:** 一个 Reddit 讨论；OP关于“多数玩家自杀/退出”的数字没有数据支撑，不能引用为总体比例。
- **Independent Source Group:** Reddit / 049-2 experience discussion

## D. Server / Modded Ecosystem

### SERVER-001 — 官方 Community Server Guidelines

- **Domain / Source Type:** Server / Northwood 官方服务器规范（S1）
- **Title / Publisher:** Community Server Guidelines / Northwood Studios
- **URL:** <https://scpslgame.com/Verified_server_rules.pdf>
- **Published / Accessed:** 页面版本发布日期未在抓取中确认为当期；截至 2026-10-07 可访问 / 2026-10-07
- **Game / Plugin Version:** Server policy; not a gameplay build
- **Classification / Weight:** SERVER PRACTICE / A
- **Claim Supported:** Community server 可以 mod，但必须正确申报；短时 staff-organized event 是被规则承认的一类用法。
- **Summary:** 指引区分 vanilla、modded 与 transparently modded，并约束服务器状态说明。
- **Limitations:** 证明政策允许某类运营，不证明任何事件玩法好玩或无害。
- **Independent Source Group:** Northwood / Community Server Guidelines

### SERVER-002 — Noah’s Nation 活动服公开说明

- **Domain / Source Type:** Server / 服务器开发者公开仓库自述（S2）
- **Title / Publisher:** AutoEvents / Noah’s Nation SCP:SL server
- **URL:** <https://github.com/uncarve/AutoEvents>
- **Published / Accessed:** Repo 页面活动时间不确定；README 声明服务该服务器 / 2026-10-07
- **Game / Plugin Version:** Unknown; current server build unknown
- **Classification / Weight:** SERVER PRACTICE / D
- **Claim Supported:** 至少有一个服务器用专有插件承载自动/手动小型游戏事件、玩家投票和胜者下一局角色选择。
- **Summary:** Repo 自述是 Noah’s Nation 的私有 event/mode plugin，包含球生存、Hide-and-Seek 等独立模式及 event/vote 命令。
- **Limitations:** 没有公开配置、玩家反馈、活跃状态、时长、参与率或与普通 round 的并发细节；不是品质证明。
- **Independent Source Group:** Noah’s Nation / AutoEvents repository

### SERVER-003 — 中文梦之樱服务器目录条目

- **Domain / Source Type:** Server / 第三方服务器列表的服主自述（S2）
- **Title / Publisher:** [CN]梦之樱服务器 插件一服 / GameMonitoring
- **URL:** <https://gamemonitoring.net/scp-secret-laboratory/servers/13963559>
- **Published / Accessed:** directory listing date not established; snapshot accessed 2026-10-07
- **Game / Plugin Version:** Current listed build/status not independently confirmed
- **Classification / Weight:** SERVER PRACTICE / D
- **Claim Supported:** 中文社区至少公开宣传包含插件角色、更多特遣队、特殊事件和强化 SCP 的 heavily modded server。
- **Summary:** 列表名称由服主选择，能作为中文服务器样本存在及 modding style 的线索。
- **Limitations:** 第三方列表非 Northwood；页面标题不足以说明任何 event 流程、在线人数、实际部署频率或玩家评价；不把它当“成熟玩法成功”案例。
- **Independent Source Group:** GameMonitoring / Dream Cherry CN server listing

## E. Plugin / Technical Precedent

### TECH-001 — LabAPI 官方扩展边界

- **Domain / Source Type:** Technical / Northwood 官方 GitHub（S1）
- **Title / Publisher:** LabAPI / Northwood Studios
- **URL:** <https://github.com/northwood-studios/LabAPI>
- **Published / Accessed:** 持续提交 / 2026-10-07
- **Game / Plugin Version:** 当前 master；具体 release tag 未用于此项能力边界
- **Classification / Weight:** FACT / A
- **Claim Supported:** 官方框架提供 server-side plugin loader、game mechanics wrappers 和事件接口；具体安全性仍需本仓库代码审查。
- **Summary:** 官方项目定位是 SCP:SL server-side modding framework。
- **Limitations:** 存在框架不等于 Emergency Events 已有同等接口/能力；不把它升级成生产契约。
- **Independent Source Group:** Northwood / LabAPI

### TECH-002 — AutoEvent 的 mini-game 模式

- **Domain / Source Type:** Technical / 插件作者公开仓库（S1 项目源）
- **Title / Publisher:** AutoEvent / MedveMarci
- **URL:** <https://github.com/MedveMarci/AutoEvent>
- **Published / Accessed:** 持续更新；页上版本/target build 未明确 / 2026-10-07
- **Game / Plugin Version:** LabAPI plugin; exact compatible game/API version UNKNOWN
- **Classification / Weight:** FACT / A（仅仓库公开功能说明）
- **Claim Supported:** 生态中已有通过自定义地图/规则实现 MTF vs Chaos、Zombie Infection、Nuke Run 等 mini-game 的插件先例。
- **Summary:** README 列出 26 个 mini-games；多为 round takeover 或独立小模式，而不是保留原生回合并插入局部 objective。
- **Limitations:** README 功能清单不证明活跃服部署、玩家接受度或与普通 respawn 并存。
- **Independent Source Group:** MedveMarci / AutoEvent

### TECH-003 — EXILED Lights 资源写入先例与警告

- **Domain / Source Type:** Technical / 插件公开仓库（S1 项目源）
- **Title / Publisher:** Lights / ImBeryl
- **URL:** <https://github.com/ImBeryl/Lights>
- **Published / Accessed:** Repo 更新时间早于研究日；README 当前快照 / 2026-10-07
- **Game / Plugin Version:** EXILED generation/version not confirmed; compatibility with 14.2.7 unknown
- **Classification / Weight:** FACT / A（仅 README 所述）
- **Claim Supported:** 插件能够按 room/zone 改灯色/强度/blackout、锁门并配置自动 preset；作者自己注明门锁功能“works weird”。
- **Summary:** 这既是 light/door 写入的技术先例，也显示门状态叠加并非可靠事务。
- **Limitations:** 年代旧、作者警告、无实时服验证；不可作为当前 API 或安全出口保证。
- **Independent Source Group:** ImBeryl / Lights

### TECH-004 — 全回合 Blackout plugin

- **Domain / Source Type:** Technical / EXILED 插件公开仓库（S1 项目源）
- **Title / Publisher:** Blackout / x0jony
- **URL:** <https://github.com/x0jony/Blackout>
- **Published / Accessed:** Repo 当前可读、提交历史主要为 2024 前后 / 2026-10-07
- **Game / Plugin Version:** Old EXILED target; exact supported build unknown
- **Classification / Weight:** FACT / A（仅代码仓库 README）
- **Claim Supported:** 公开插件把整局 Facility 灯关闭，为玩家随机提供光源，并要求启动三台原生 Generator 才恢复。
- **Summary:** 证明曾有“full-round dark mode + generator restoration”的实现先例；与当前原版 Generator=079 recontain 的语义冲突，是本项目应避免复制的反例。
- **Limitations:** 一个低关注仓库，无法证明该玩法有人长期运营或玩家喜欢；年代旧、无用户体验报告。
- **Independent Source Group:** x0jony / Blackout

### TECH-005 — CustomRespawnWaves 注册模式

- **Domain / Source Type:** Technical / 插件公开仓库（S1 项目源）
- **Title / Publisher:** CustomRespawnWaves / SlejmUr
- **URL:** <https://github.com/SlejmUr/CustomRespawnWaves>
- **Published / Accessed:** Repo release/date 未确认为当前 / 2026-10-07
- **Game / Plugin Version:** Unknown; 1-star small repository
- **Classification / Weight:** FACT / A（仅示例代码/README）
- **Claim Supported:** 有第三方 API 以 time-based wave class + register-on-plugin-enable 的方式扩展 respawn wave。
- **Summary:** README 说明通过 `CustomTimeBasedWave` 和 `RegisterWave()` 注册。
- **Limitations:** 不能证明不影响 vanilla queue、wave balance、participant lease、round end 或当前 LabAPI 兼容性。
- **Independent Source Group:** SlejmUr / CustomRespawnWaves

### TECH-006 — 中文 PSCFaction 角色/增援案例

- **Domain / Source Type:** Technical / 中文 LabAPI 插件公开仓库（S1 项目源）
- **Title / Publisher:** PSCFaction / whystars
- **URL:** <https://github.com/whystars/PSCFaction>
- **Published / Accessed:** README 标 LabAPI 1.1.7；repo 活动状态快照 / 2026-10-07
- **Game / Plugin Version:** LabAPI 1.1.7；release/build compatibility needs live verification
- **Classification / Weight:** FACT / A（仅仓库玩法契约）
- **Claim Supported:** 一个中文定制 faction 用指定警卫角色启动广播作为召援条件，带主/应急增援、阵营关系、定点刷新与配置化提示。
- **Summary:** README 描述了一个“通话成功→友军增援；发起者死亡→应急增援并叛变”的分支，能作为状态生命周期和失败分支技术样例。
- **Limitations:** 4 stars 的单项目，不说明服务器使用规模或用户反馈；不能当作可直接移植的 M02/EE contract。
- **Independent Source Group:** whystars / PSCFaction

### TECH-007 — 中文 STS-5 高介入事件案例

- **Domain / Source Type:** Technical / 中文 LabAPI 插件公开仓库（S1 项目源）
- **Title / Publisher:** STSFifth / whystars
- **URL:** <https://github.com/whystars/STSFifth>
- **Published / Accessed:** GitHub 页面更新于 2026-08 左右 / 2026-10-07
- **Game / Plugin Version:** LabAPI target; exact current build not independently run
- **Classification / Weight:** FACT / A（仅仓库 README）
- **Claim Supported:** 可实现延迟从 Spectator 选择 3–6 个玩家、custom role/loadout/HUD/CASSIE、custom Warhead 与胜负结束。
- **Summary:** README 公开说明 STS-5 会按延迟选观察者并提供自定义任务 HUD；其 Omega warhead 可停止 Alpha Warhead、造成群体处置/传送并强制胜利。
- **Limitations:** 这是极强 round override 的实现先例，不等于应采用；没有玩家评测、活动频率或相容性测试。
- **Independent Source Group:** whystars / STSFifth

### TECH-008 — SCP-008 infection plugin

- **Domain / Source Type:** Technical / LabAPI 插件公开仓库（S1 项目源）
- **Title / Publisher:** SCP-008-X-LabAPI / FrikandelbroodjeCommunity
- **URL:** <https://github.com/FrikandelbroodjeCommunity/SCP-008-X-LabAPI>
- **Published / Accessed:** Repo 当前页面 / 2026-10-07
- **Game / Plugin Version:** LabAPI; release target version not confirmed
- **Classification / Weight:** FACT / A（仅源码 README）
- **Claim Supported:** Infection can use explicit hit/item source, HP drain, 1-HP floor, death-to-zombie conversion and cure items.
- **Summary:** 插件示例通过感染状态与可用物品构成完整感染 loop，包括没有 049 时生成感染物品的配置。
- **Limitations:** 是新感染玩法，不是 Beta-7 room cleanse、现场交互或真实污染区域证据；不能据其推断玩家满意度。
- **Independent Source Group:** FrikandelbroodjeCommunity / SCP-008-X

### TECH-009 — 历史 UIU reinforcement 插件

- **Domain / Source Type:** Technical / 旧 EXILED 插件仓库（S1 项目源）
- **Title / Publisher:** UIU Rescue Squad / Marco15453-Archived
- **URL:** <https://github.com/Marco15453-Archived/UIURescueSquad>
- **Published / Accessed:** 仓库已标注 ABANDONED，归档 2023-11 左右 / 2026-10-07
- **Game / Plugin Version:** Historical EXILED / old game build; unsupported
- **Classification / Weight:** FACT / A（仓库状态/README）
- **Claim Supported:** 旧插件曾将 UIU 作为可替代一波 NTF 的武装支援小队，而不是调查型单位。
- **Summary:** README 公开 UIU spawn chance, role size, entrance announcements, replacement for NTF and RespawnTimer integration.
- **Limitations:** 已弃用，缺玩家反馈；只能说明旧插件曾选择“UIU=NTF reinforcement reskin/support”，也因此不能证明该身份有成功或 lore 正确性。
- **Independent Source Group:** Marco15453-Archived / UIU Rescue Squad

## 证据分布口径

- Domain 分布：Native SL 14；Lore 4；Community 10；Server 3；Technical Precedent 9（合计 40 条）。
- Evidence Weight：A 28、B 0、C 0、D 12、E 0。A 只指向官方/原始材料能直接证明的特定事实或仓库自述；并不代表其设计更好。D 是单条论坛或单个服务器条目。
- 没有 B 级“多个成熟服务器经验一致”样本，也没有把中文社群观点提升为社区趋势。
- Evidence Weight 不表示相互印证后的设计信心；Dossier Confidence 另外考虑证据独立性、版本和覆盖范围。
