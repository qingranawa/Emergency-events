# Phase 8 — 证据索引

研究访问日期：2026-10-10。研究范围为 EVENT_DESIGN 中现有 47 张正式卡；本档案记录本轮新访问的外部来源。Phase 4 证据索引 与 研究档案 保持原样，必要时直接引用既有 证据 ID。

## 证据使用边界

- SCP:SL 官方 Wiki 页面说明页面所记载的机制，不自动证明测试服务器正在运行同一 build。当前可确认的最新官方版本为 14.2.7；任何逐服结论仍需记录服务器 build。
- SCP Wiki 的 MTF、GOI 与 正典 页面是协作式虚构材料。它们支持“该页面/故事这样描述”，不建立跨所有作品的唯一正史。
- 社区帖子仅代表可见发帖者/回复者。不同立场并存时保留冲突；未做代表性抽样，不使用“玩家普遍认为”。
- 服务器 README、规则和公告分别证明发布者所声明的设计/规则；不能证明实际参与人数、留存、好玩程度或长期效果。
- 外部 API/插件仅证明技术先例。它不等于当前 Emergency 事件 已有契约或安全实现。

## A — SCP:SL 原生机制

### P8-SL-001 — SCP:SL 14.2.7 发布公告

- **标题 / 发布者:** “14.2.7 is out.” / Northwood Studios
- **URL:** [官方 Steam 公告](https://steamcommunity.com/games/700330/announcements/detail/678499812547495757)
- **发布日期 / 访问日期:** 2026-05-30 / 2026-10-10
- **版本 / 状态:** SCP:SL 14.2.7；`CURRENT` release reference
- **来源类别 / Weight:** S1 / A
- **分类:** FACT
- **支持的主张:** 研究日期前可核实的最新官方正式版本公告为 14.2.7。
- **摘要:** 官方公告记录的是一组小型修复，未冻结本文引用的机制页面适用 build。
- **限制:** 不证明每个社区服已升级到 14.2.7；运行服版本必须单独核对。
- **独立来源组:** Northwood official release feed / 14.2.7

### P8-SL-002 — 刷新机制

- **标题 / 发布者:** “刷新机制” / SCP:SL English Official Wiki
- **URL:** [官方 Wiki 页面](https://en.scpslgame.com/index.php?title=Spawning_Mechanics)
- **发布日期 / 访问日期:** 页面最近修改日期沿用 Phase 4 记录 2026-10-06 / 2026-10-10
- **版本 / 状态:** 页面机制参考，未绑定 14.2.7 实服；`RECENT BUT VERSION-SENSITIVE`
- **来源类别 / Weight:** S1 / A（仅对页面所述系统）
- **分类:** FACT
- **支持的主张:** 游戏将 round-start queue 与 MTF/Chaos Respawn Token 系统区分；增援来自 Spectator 参与池，服端设置和 wave 机制会影响实际体验。
- **摘要:** 官方页明确存在不同玩家生成系统和 MTF/Chaos respawn tokens。Phase 4 已记录 primary/mini-wave、队列与服端配置影响。
- **限制:** 不提供 EE 额外预占玩家的效果数据，也不能据此推算某测试服队列延迟。
- **独立来源组:** SCP:SL official Wiki / spawning

### P8-SL-003 — Emergency Power Station

- **标题 / 发布者:** “Emergency Power Station” / SCP:SL English Official Wiki
- **URL:** [官方 Wiki 页面](https://en.scpslgame.com/index.php?title=Emergency_Power_Station)
- **发布日期 / 访问日期:** 页面发布日期未标；访问 2026-10-10
- **版本 / 状态:** 当前页面参考，build 未绑定；`RECENT BUT VERSION-SENSITIVE`
- **来源类别 / Weight:** S1 / A
- **分类:** FACT
- **支持的主张:** 原版 Generator 位于 HCZ，是 SCP-079 收容链对象；启用它会启动可被取消/对抗的过程并通知 079，不是普通楼宇电网修理站。
- **摘要:** 页面记载 3 个 Emergency Power Station、门卡访问及开关启动流程；与 SCP-079 收容室访问关系明确。
- **限制:** 精确秒数可能随版本调整；本研究只用对象语义和 079 关系，不把页面时序冻结进 EE。
- **独立来源组:** SCP:SL official Wiki / Emergency Power Station

### P8-SL-004 — SCP-079 的门与灯能力

- **标题 / 发布者:** “SCP-079” / SCP:SL English Official Wiki
- **URL:** [官方 Wiki 页面](https://en.scpslgame.com/index.php/SCP-079)
- **发布日期 / 访问日期:** 页面持续维护、单项更新日期未在本次核实 / 2026-10-10
- **版本 / 状态:** 机制参考；具体能力时序需在 14.2.7 目标服验证；`RECENT BUT VERSION-SENSITIVE`
- **来源类别 / Weight:** S1 / A（能力存在）；数值不作当前常量
- **分类:** FACT
- **支持的主张:** 原版 079 能控制门并发动房间/区域 blackout；门灯事件会与活跃 079 共用原生资源和玩法空间。
- **摘要:** 官方页把 blackout、门锁/控制放在 079 的能力中。设施事件不得把自己获得 Door/Light 所有权当成既定行为。
- **限制:** 不确定不同服务器 build、配置和新光源道具下的实际能见度与强度；需实服测量。
- **独立来源组:** SCP:SL official Wiki / SCP-079

### P8-SL-005 — Victory Conditions

- **标题 / 发布者:** “Victory Conditions” / SCP:SL English Official Wiki
- **URL:** [官方 Wiki 页面](https://en.scpslgame.com/index.php?title=Victory_Conditions)
- **发布日期 / 访问日期:** 页面日期未在本次核实 / 2026-10-10
- **版本 / 状态:** 当前规则参考；自定义角色底层分类未验证；`RECENT BUT VERSION-SENSITIVE`
- **来源类别 / Weight:** S1 / A（原版团队条件）
- **分类:** FACT
- **支持的主张:** 原版回合结束与赢家按原生阵营存活组合、逃脱人数和存活 SCP 等事实计算；049-2 不计为“存活 SCP”这一赢家因子。
- **摘要:** 页面列出原版结束条件和胜者计算输入。普通事件只能通过实际改变这些世界事实间接影响回合，不直接声明 Winner。
- **限制:** 不能由公开页面推断 Tutorial、自定义 faction 或插件改 team 时的底层 回合 End 行为。
- **独立来源组:** SCP:SL official Wiki / Victory Conditions

### P8-SL-006 — 物品栏机制

- **标题 / 发布者:** “物品栏机制” / SCP:SL English Official Wiki
- **URL:** [官方 Wiki 页面](https://en.scpslgame.com/index.php?title=Inventory_Mechanics)
- **发布日期 / 访问日期:** 页面持续维护；访问 2026-10-10
- **版本 / 状态:** 当前库存说明；服务器道具插件身份不在范围；`RECENT BUT VERSION-SENSITIVE`
- **来源类别 / Weight:** S1 / A
- **分类:** FACT
- **支持的主张:** 原版物品使用库存与世界拾取物行为；它不提供 EE 任务 保管权、序列身份和防藏匿协议。
- **摘要:** 官方页面说明库存槽位和道具种类。死亡掉落、投掷与易手的具体依据另引用 Phase 4 `SL-010`，不从本页面单独外推。
- **限制:** 具体掉落、拾取阻断与自定义 Item 行为要以当前 API/实服核验。
- **独立来源组:** SCP:SL official Wiki / 物品栏机制

### P8-SL-007 — 净化流程

- **标题 / 发布者:** “净化流程” / SCP:SL English Official Wiki
- **URL:** [官方 Wiki 页面](https://en.scpslgame.com/index.php?title=Decontamination_Process)
- **发布日期 / 访问日期:** 页面日期未在本次核实 / 2026-10-10
- **版本 / 状态:** 当前地图/回合机制参考；精确时间版本敏感
- **来源类别 / Weight:** S1 / A
- **分类:** FACT
- **支持的主张:** 原版 LCZ Decontamination 是广播预告、区域关闭并压缩可玩空间的回合时钟，不是任意 Bio Crisis 的可逆插件倒数。
- **摘要:** 官方页描述 LCZ 关闭与地图范围缩小；Phase 4 记录其公告与时间流程。
- **限制:** 页面显示的秒数不用于 Phase 8 数值平衡；地图步行窗口仍需实服验证。
- **独立来源组:** SCP:SL official Wiki / Decontamination

### P8-SL-008 — Warhead Detonation

- **标题 / 发布者:** “Warhead Detonation” / SCP:SL English Official Wiki
- **URL:** [官方 Wiki 页面](https://en.scpslgame.com/index.php?title=Alpha_Warhead)
- **发布日期 / 访问日期:** 页面日期未在本次核实 / 2026-10-10
- **版本 / 状态:** 当前机制参考，时序需核实；`RECENT BUT VERSION-SENSITIVE`
- **来源类别 / Weight:** S1 / A
- **分类:** FACT
- **支持的主张:** Warhead 是严重收容失控时摧毁地下设施并迫使玩家撤往 Surface 的原版终局状态。
- **摘要:** 页面说明地表撤离与地下爆炸的世界后果；事件 cleanup 不能把已发生的爆炸回滚成未发生。
- **限制:** 页面不裁定 EE 是否应启动/授权 Warhead，这属于项目和运行时边界。
- **独立来源组:** SCP:SL official Wiki / Warhead

<a id="b-scp-lore-source-material"></a>
## B — SCP 设定 / 来源资料

### P8-LORE-001 — 机动特遣队 Hub

- **标题 / 发布者:** “Mobile Task Forces” / SCP Wiki
- **URL:** [MTF 总览与任务条目](https://scp-wiki.wikidot.com/task-forces/tGM)
- **发布日期 / 访问日期:** 页面持续维护；访问 2026-10-10
- **版本 / 状态:** N/A；多 正典 / 页面级描述
- **来源类别 / Weight:** S1 / A（仅对 Hub 的陈述）
- **分类:** FACT
- **支持的主张:** MTF 规模、组织结构与用途差异很大；各专业队由特定威胁/情况驱动，而非统一的精英枪队。该页可供 21 支 EE MTF 的职责比较。
- **摘要:** 页面分别描述 Alpha-1、Alpha-4、Alpha-9、Beta-1、Beta-7、Delta-5、Epsilon-11、Eta-10、Gamma-5、Iota-10、Kappa-10、Lambda-5、Mu-4、Mu-13、Nu-7、Omega-1、Psi-7、Sigma-9、Tau-5、Theta-90、Zeta-9；各条目的详尽摘录集中在 `MTF_GOI_LORE.md`。
- **限制:** 该项目是协作型条目汇总，不统一约束所有 canon。每个 EE 使用都仍需区分 来源-derived 与 项目改编。
- **独立来源组:** SCP Wiki / Task Forces Hub

### P8-LORE-002 — 利益相关组织

- **标题 / 发布者:** “利益相关组织” / SCP Wiki
- **URL:** [GOI 总览](https://scp-wiki.wikidot.com/groups-of-interest)
- **发布日期 / 访问日期:** 页面持续维护；访问 2026-10-10
- **版本 / 状态:** N/A；多 正典 / 页面级描述
- **来源类别 / Weight:** S1 / A（仅对 Hub 的描述）
- **分类:** FACT
- **支持的主张:** GOC、UIU、Chaos、GRU-P、Serpent’s Hand、Children of the Scarlet King 的组织动机/规模/相互关系并不等价，也不必然符合 EE 当前“敌对武装小队”预设。
- **摘要:** GOC 定位为保护人类/掩盖异常并识别 parathreat 的组织；UIU 是 FBI 异常事件/犯罪应对单位；Chaos 是从基金会分裂出的敌对力量；Hand 倾向支持异常生命；GRU-P 历史变动明显；Children 是多教会/个体的伞形集合。
- **限制:** Hub 以基金会视角整理资料，关系和具体行为存在 canon/作者差异；不将组织总览当统一操作规则。
- **独立来源组:** SCP Wiki / 利益相关组织 Hub

### P8-LORE-003 — 正典 Hub

- **标题 / 发布者:** “正典 Hub” / SCP Wiki
- **URL:** [正典 Hub](https://scp-wiki.wikidot.com/canon-hub)
- **发布日期 / 访问日期:** 页面持续维护；访问 2026-10-10
- **版本 / 状态:** N/A
- **来源类别 / Weight:** S1 / A
- **分类:** FACT
- **支持的主张:** SCP Wiki 中存在多个可选择的 正典 与共享设定；单篇故事的部署、关系或能力不能升级为跨所有作品的固定规则。
- **摘要:** 页面将不同 正典 集合和阅读入口并列展示。
- **限制:** 它是阅读/协作规则说明，不替具体 MTF 条目决定某个 EE 改编是否合理。
- **独立来源组:** SCP Wiki / 正典 Hub

### P8-LORE-004 — SCP-3673 / Zeta-9 探索

- **标题 / 发布者:** “SCP-3673” / SCP Wiki
- **URL:** [SCP-3673](https://scp-wiki.wikidot.com/scp-3673)
- **发布日期 / 访问日期:** 原文发布日期本次未确认 / 2026-10-10
- **版本 / 状态:** 单篇故事/条目；canon-specific
- **来源类别 / Weight:** S1 / A（该故事事实），非单位通用职责证明
- **分类:** FACT
- **支持的主张:** 该故事写到 Zeta-9 在异常空间内进行路径标记、绳索/导航协作与探索；操作可成为玩法，但这个案例不能证明所有 Zeta-9 行动都必须照此进行。
- **摘要:** 任务记录展示了探索队调整路径、留下可读标记并因实际风险改变计划。
- **限制:** 一个案例；不证明 SCP:SL 当前地图能实现拓扑变化或让 EE 复制绳索系统。
- **独立来源组:** SCP Wiki / SCP-3673

### P8-LORE-005 — SCP-1730 / Zeta-9 与 Tau-5 个案

- **标题 / 发布者:** “SCP-1730” / SCP Wiki
- **URL:** [SCP-1730](https://scp-wiki.wikidot.com/scp-1730)
- **发布日期 / 访问日期:** 原文日期未在本次核实 / 2026-10-10
- **版本 / 状态:** 单篇大型故事；canon-specific
- **来源类别 / Weight:** S1 / A（只针对故事表现）
- **分类:** FACT
- **支持的主张:** 该故事将 Zeta-9 的路线/空间探索能力和 Tau-5 置于异常设施行动中；它是任务协作和特殊规模的例子，不等于通用的两点搬运任务规范。
- **摘要:** 读者可以观察团队在设施异常中的角色分工，但故事规模与 SL 单局的短时玩家任务差异很大。
- **限制:** 单篇跨设定故事；不作为所有作品中的共同组织标准，也不为当前 EE 提供新 API。
- **独立来源组:** SCP Wiki / SCP-1730

### P8-LORE-006 — SCP-CN MTF 翻译页

- **标题 / 发布者:** “机动特遣队” / SCP 基金会中文分部
- **URL:** [中文 MTF 页](https://scp-cn.wiki/task-forces)
- **发布日期 / 访问日期:** 页面持续更新；访问 2026-10-10
- **版本 / 状态:** 中文翻译/整理页；源文为英文 SCP Wiki MTF Hub
- **来源类别 / Weight:** S1 / A（对译文内容）；与 P8-LORE-001 非独立
- **分类:** FACT
- **支持的主张:** 中文读者可用的单位术语/翻译可对照英文 MTF Hub；它没有构成独立 canon 或中文玩家意见样本。
- **摘要:** 页面明确链接英文源文并翻译多支 MTF 的职责。
- **限制:** 不能把翻译站的单位文本计为第二个独立 设定 source，也不代表中文玩家接受度。
- **独立来源组:** SCP Wiki / Task Forces Hub（与 P8-LORE-001 同源）

## C — 玩家社区

### P8-COMM-001 — Late-game MTF / Chaos 目标感

- **标题 / 发布者:** “Game needs more stuff for MTF and Chaos to do in Late Game” / r/SCPSecretLab
- **URL:** [Reddit 原讨论](https://www.reddit.com/r/SCPSecretLab/comments/1tfustn/game_needs_more_stuff_for_mtf_and_chaos_to_do_in/)
- **发布日期 / 访问日期:** 2026-05-17 / 2026-10-10
- **版本 / 状态:** 14.2-era likely；作者未声明服端配置；`RECENT BUT VERSION-SENSITIVE`
- **来源类别 / Weight:** S4 / D
- **分类:** COMMUNITY SENTIMENT
- **支持的主张:** 一名玩家认为后期连续 MTF/Chaos wave 会变成反复冲锋，并提议回收 SCP item/武器；回复中也有玩家表示晚加入时不知道局势反而符合临场感。
- **摘要:** 同一线程同时呈现“想要额外方向”和“保持信息不完全也有代入感”两类反应。
- **限制:** 单个自选 Reddit 讨论；不代表全体玩家或证明额外 目标 能改善体验。
- **独立来源组:** Reddit / 1tfustn thread

### P8-COMM-002 — Spectator 等待体验

- **标题 / 发布者:** “This game has insane spectate time” / r/SCPSecretLab
- **URL:** [Reddit 原讨论](https://www.reddit.com/r/SCPSecretLab/comments/1w5fspg/this_game_has_insane_spectate_time/)
- **发布日期 / 访问日期:** 2026-09-02 / 2026-10-10
- **版本 / 状态:** 近期；具体服、人口与 wave 配置 unknown
- **来源类别 / Weight:** S4 / D
- **分类:** COMMUNITY SENTIMENT
- **支持的主张:** 一名玩家报告约四分钟观战等待并称其会让玩家离开；同帖回复描述把 Spectator 用于看地图、社交或休息。
- **摘要:** 这是一条关于等待成本的个体案例，同时有非负面使用体验。
- **限制:** 无遥测、样本量小；不证明所有事件增援会造成相同延迟。
- **独立来源组:** Reddit / 1w5fspg thread

### P8-COMM-003 — MTF / Chaos 识别混淆

- **标题 / 发布者:** “How to deal with an MTF spawn” / r/SCPSecretLab
- **URL:** [Reddit 原讨论](https://www.reddit.com/r/SCPSecretLab/comments/1bdph1r/)
- **发布日期 / 访问日期:** 2024-03-13 / 2026-10-10
- **版本 / 状态:** 历史; `HISTORICAL`
- **来源类别 / Weight:** S4 / D
- **分类:** COMMUNITY SENTIMENT
- **支持的主张:** 有回复者明确报告交战时难区分 MTF 与 Chaos，也有帖子描述玩家看不出身份而迟疑。
- **摘要:** 该案例支持可读身份标记/友敌识别是自定义阵营风险，而非玩家必然读懂服装或阵营名。
- **限制:** 单一梗帖/讨论线程，未测试 EE 自定义 UI；不能估算误伤率。
- **独立来源组:** Reddit / 1bdph1r thread

### P8-COMM-004 — Wave 频率与参与人数争论

- **标题 / 发布者:** “Small hot take: I don’t like how the new spawn waves work” / r/SCPSecretLab
- **URL:** [Reddit 原讨论](https://www.reddit.com/r/SCPSecretLab/comments/1ofw9xy/small_hot_take_i_dont_like_how_the_new_spawn/)
- **发布日期 / 访问日期:** 2025-10-25 / 2026-10-10
- **版本 / 状态:** 14.2-era; server population/config not stated
- **来源类别 / Weight:** S4 / D
- **分类:** COMMUNITY SENTIMENT
- **支持的主张:** 一名玩家不喜欢更新后的等待时间/少人数刷新；回复表达相反观点，认为团队协作比人数更重要。
- **摘要:** 特殊波次的人数和频率会触发相反体验，不能仅因小队“更精锐”就假定更好。
- **限制:** 单线程；不是随机样本或服务器运营数据。
- **独立来源组:** Reddit / 1ofw9xy thread

### P8-COMM-005 — 049-2 的正面体验个案

- **标题 / 发布者:** “Anyone else actually enjoy playing 049-2?” / r/SCPSecretLab
- **URL:** [Reddit 原讨论](https://www.reddit.com/r/SCPSecretLab/comments/pna314/)
- **发布日期 / 访问日期:** 2021-09-13 / 2026-10-10
- **版本 / 状态:** 旧玩法版本；`HISTORICAL`
- **来源类别 / Weight:** S4 / D
- **分类:** COMMUNITY SENTIMENT
- **支持的主张:** 一名玩家喜欢从 Spectator/人类角色转成 SCP 阵营，并称成群或利用狭道时有趣；其个人主要抱怨攻击动作单调。
- **摘要:** 049-2 可以带来重新进入回合的正面体验，也可能因战斗动作单一而被认为乏味。
- **限制:** 2021 机制/装备背景过旧，不外推当前数值或普遍偏好。
- **独立来源组:** Reddit / pna314 thread

### P8-COMM-006 — 049-2 负面体验个案

- **标题 / 发布者:** “049-2 is not fun to play as” / r/SCPSecretLab
- **URL:** [Reddit 原讨论](https://www.reddit.com/r/SCPSecretLab/comments/1hcfybd/0492_is_not_fun_to_play_as/)
- **发布日期 / 访问日期:** 2024-12-12 / 2026-10-10
- **版本 / 状态:** 近期版本附近；具体服不明
- **来源类别 / Weight:** S4 / D
- **分类:** COMMUNITY SENTIMENT
- **支持的主张:** 一名玩家认为成为 049-2 会错过下次 MTF/Chaos wave 且角色操作单调。
- **摘要:** 角色转换可能与原版复活期待冲突；Beta-7/GOC Bio 不应靠无限转化或强制牺牲玩家体验来支撑。
- **限制:** 一名玩家的体验，不证明退出率或当前 049-2 总体满意度。
- **独立来源组:** Reddit / 1hcfybd thread

### P8-COMM-007 — 2026 049 / zombie 争论

- **标题 / 发布者:** “Zombies are boring” / r/SCPSecretLab
- **URL:** [Reddit 原讨论](https://www.reddit.com/r/SCPSecretLab/comments/1tly7cq/zombies_are_boring/)
- **发布日期 / 访问日期:** 2026-05-24 / 2026-10-10
- **版本 / 状态:** 近期；具体服务器 unknown
- **来源类别 / Weight:** S4 / D
- **分类:** COMMUNITY SENTIMENT
- **支持的主张:** 发帖标题表达乏味体验，回复提出增强成长；另有回复反驳，认为僵尸群可强且能让回合很快结束。
- **摘要:** 近期意见仍冲突；单纯“减少/增加 049-2”不是已经研究证明的体验方案。
- **限制:** 单线程，回复互相争论；不能当作偏好调查。
- **独立来源组:** Reddit / 1tly7cq thread

### P8-COMM-008 — SCP-079 blackout 的气氛与挫败冲突

- **标题 / 发布者:** “Was 14.0 rushed?” / r/SCPSecretLab
- **URL:** [Reddit 原讨论](https://www.reddit.com/r/SCPSecretLab/comments/1hs9nou/)
- **发布日期 / 访问日期:** 2025 前后（页面时间显示约 1.8 年前；精确日期未核实）/ 2026-10-10
- **版本 / 状态:** 14.0 时期；`HISTORICAL`
- **来源类别 / Weight:** S4 / D
- **分类:** COMMUNITY SENTIMENT
- **支持的主张:** 同一讨论中有人认为区域 blackout 是有效恐怖氛围，也有人认为看不见只是烦人，另有回复称 blackout 令玩家只能逃跑且给 SCP 优势。
- **摘要:** 黑暗强度可能同时制造氛围与降低玩家 Agency；不能从“氛围”推导全设施长时间黑暗。
- **限制:** 旧版本讨论；地图照明、手电和 079 机制可能已变。
- **独立来源组:** Reddit / 1hs9nou thread

### P8-COMM-009 — 旧版全局 blackout 的正面提案

- **标题 / 发布者:** Steam Discussions thread on a full-round blackout
- **URL:** [Steam 原讨论](https://steamcommunity.com/app/700330/discussions/0/2849047119437146604/)
- **发布日期 / 访问日期:** 2020 / 2026-10-10
- **版本 / 状态:** `HISTORICAL`
- **来源类别 / Weight:** S4 / D
- **分类:** COMMUNITY SENTIMENT
- **支持的主张:** 一名玩家表达对整局黑暗恐怖氛围的兴趣并提出其他玩法构思。
- **摘要:** 支持“有玩家喜欢黑暗氛围”这一窄主张，不能证明全局停电经长期运营后仍受欢迎。
- **限制:** 早期版本、个体提案；没有服端数据或结果。
- **独立来源组:** Steam / 2849047119437146604

### P8-COMM-010 — UIU 特殊复活波次的赞成与反对意见

- **标题 / 发布者:** “Rate my plugins” / r/SCPSecretLab
- **URL:** [Reddit 原讨论](https://www.reddit.com/r/SCPSecretLab/comments/1g9ilbd/rate_my_plugins/)
- **发布日期 / 访问日期:** 页面显示约 2024 年（精确日期未核实）/ 2026-10-10
- **版本 / 状态:** 版本、服务器人口与是否持续运行 unknown；`VERSION UNKNOWN`
- **来源类别 / Weight:** S4 / D
- **分类:** COMMUNITY SENTIMENT
- **支持的主张:** 同一讨论中，服主把 UIU Rescue Squad 描述为较少、装备更好的 MTF 式波次；一名回复者反对其 设定 与游戏影响，具体担忧包括其他 Spectator 等待和装备强度；另有回复提出仅在后期不利局势、核爆后生成并以平局结束的改法。
- **摘要:** 单一案例同时提供特定 UIU 实现构想、反对意见和一个条件化替代思路。它支持“自定义 UIU 的人数、装备、出场时机与原版波次需一起考虑”，不支持某个方案已被玩家普遍接受。
- **限制:** 一个自选线程；讨论者未提供运营数据，改进方案也只是建议。不得将其当作 UIU 的 设定 权限或稳定服务器先例。
- **独立来源组:** Reddit / 1g9ilbd thread

## D — 服务器与改造生态

### P8-SERVER-001 — Noah’s Nation 自动事件

- **标题 / 发布者:** `uncarve/AutoEvents` / Noah’s Nation plugin author
- **URL:** [GitHub 仓库](https://github.com/uncarve/AutoEvents)
- **发布日期 / 访问日期:** README/repository archived 2025-04-02 / 2026-10-10
- **服务器 / 时期:** Noah’s Nation；规模、地区、实际运行频率 unknown；EXILED-era API，兼容版本需核查
- **来源类别 / Weight:** S2 / D
- **分类:** SERVER PRACTICE
- **支持的主张:** 公开仓库声明了多个自定义模式；其中 Protect the President 以玩家护送 Scientist President 至 Escape、敌方阻止为核心。
- **摘要:** 这是 escort/对抗目标先例，目标能被描述为原生玩家和 Escape 状态；README 也包含 ZombieEscape/小游戏。
- **限制:** 私人服务器插件，仓库归档；README 不能证明玩家反馈、平衡、持续运营或实测效果。
- **独立来源组:** Noah’s Nation / AutoEvents repository

### P8-SERVER-002 — 中文角色与阵营插件

- **标题 / 发布者:** `BigPotatoServer/Plugin-Characters-and-Factions`
- **URL:** [GitHub 仓库](https://github.com/BigPotatoServer/Plugin-Characters-and-Factions)
- **发布日期 / 访问日期:** README 当前版本/发布日期未完全核实 / 2026-10-10
- **服务器 / 时期:** 中文社区插件；README 声明 EXILED 8.x；实际部署服和当前兼容性 unknown
- **来源类别 / Weight:** S2 / D
- **分类:** SERVER PRACTICE
- **支持的主张:** 公开插件把 CI/MTF 快速支援、GOC、Serpent’s Hand、Alpha-9 等实现为不同出现时机/任务并提供持续角色提示。
- **摘要:** README 中 CI/MTF 的任务仍常以消灭对方为核心，并自述部分角色能力强到需要调低频率。
- **限制:** 作者文档不是玩家反馈/平衡遥测；代码/版本并未在 EE 当前依赖环境中验证。
- **独立来源组:** BigPotatoServer / Plugin-Characters-and-Factions

### P8-SERVER-003 — 中文 5K 模式插件

- **标题 / 发布者:** `SL-114514NM/AutoEvent_5KMode`
- **URL:** [GitHub 仓库](https://github.com/SL-114514NM/AutoEvent_5KMode)
- **发布日期 / 访问日期:** README 当前日期未核实 / 2026-10-10
- **服务器 / 时期:** 中文 LabAPI plugin；运行服务器/实际开服状态 unknown
- **来源类别 / Weight:** S2 / D
- **分类:** SERVER PRACTICE
- **支持的主张:** 公开配置/代码方向涵盖多自定义阵营、可选结局和角色目标；README 自述部分阵营/角色“逆天”或需要平衡。
- **摘要:** 先例显示公开开发者尝试用 faction/endings 扩展回合，也记录了自认过强的风险。
- **限制:** 无可核验的玩家留存、胜率、match duration 或独立运营评估；不能称作长期成功案例。
- **独立来源组:** SL-114514NM / AutoEvent_5KMode

### P8-SERVER-004 — 停电插件

- **标题 / 发布者:** `x0jony/Blackout`
- **URL:** [GitHub 仓库](https://github.com/x0jony/Blackout)
- **发布日期 / 访问日期:** README 最近具体运行版本未声明 / 2026-10-10
- **服务器 / 时期:** EXILED plugin；1 star at access; runtime version unknown
- **来源类别 / Weight:** S2 / D
- **分类:** SERVER PRACTICE
- **支持的主张:** 有插件用整局关灯、给全员手电、禁用 Tesla、广播并通过启动三台原版 Generator 结束 blackout。
- **摘要:** 这证明存在“强制全局黑暗 + Generator 恢复”的实现先例；其 Generator 解释与当前原版 079 收容链不符，不适合作为推荐模式。
- **限制:** 仓库 README 无玩家体验数据，版本/适配性未验证；先例不是最佳实践。
- **独立来源组:** x0jony / Blackout repository

### P8-SERVER-005 — 中文服务器自定义角色规则

- **标题 / 发布者:** Kigen SCP:SL public server listing/rules
- **URL:** [服务器公开规则页](https://kigen.co/scpsl/pastebin.php?id=VpjZAy6v)
- **发布日期 / 访问日期:** 页面日期未提供 / 2026-10-10
- **服务器 / 时期:** 中文服；规模/地区状态 unknown
- **来源类别 / Weight:** S2 / D
- **分类:** SERVER PRACTICE
- **支持的主张:** 规则要求特殊角色遵循任务并限制无证据猜杀/破坏玩法，说明定制身份需要可读任务规则和滥用边界。
- **摘要:** 这是一个服主规则案例，不证明规则能否被遵守或改善体验。
- **限制:** 缺玩家反馈、运营数据、事件录像和发布日期；不可推广到中文服行业。
- **独立来源组:** Kigen / public server listing

### P8-SERVER-006 — 德国事件服公告

- **标题 / 发布者:** Einfach Gaming SCP:SL Eventserver Info
- **URL:** [论坛公告](https://www.einfach-gaming.de/forum/thread/40046-scp-sl-eventserver-infobeitrag/)
- **发布日期 / 访问日期:** 2026-06-29（后续编辑至 2026-07-05）/ 2026-10-10
- **服务器 / 时期:** 德语社群；自述轻度模组 + event channel；开服/实际活动结果未核验
- **来源类别 / Weight:** S2 / D
- **分类:** SERVER PRACTICE
- **支持的主张:** 公告声明 event server 计划、玩家建议渠道和 anti-spawn-teamkill guardrail。
- **摘要:** 它展示运营方会把活动反馈入口和出生点滥用预防写成显式规则。
- **限制:** 属计划/宣传帖，不是已运行玩法录像或效果评估；不能证明成熟运营。
- **独立来源组:** Einfach Gaming / Eventserver announcement

### P8-SERVER-007 — 官方社区服务器指南

- **标题 / 发布者:** 社区 服务器 Guidelines / Northwood Studios
- **URL:** [官方服务器指南](https://scpslgame.com/community-server-guidelines)
- **发布日期 / 访问日期:** 当前页面；访问 2026-10-10
- **版本 / 状态:** 当前规则页
- **来源类别 / Weight:** S1 / A（指南规则）
- **分类:** FACT
- **支持的主张:** 社区服务器对 modded 状态/公开标识有透明度要求；服务器事件不能让玩家误以为是 vanilla 机制。
- **摘要:** 官方指南要求向 Central Servers 正确报告 modded 信息，并对某些短 staff event 说明公开标记例外。
- **限制:** 这是发布/服务器运营规则，不是事件玩法质量评价。
- **独立来源组:** Northwood / 社区 服务器 Guidelines

## E — 插件与技术先例

### P8-TECH-001 — LabAPI

- **标题 / 发布者:** LabAPI official repository / Northwood Studios
- **URL:** [GitHub 仓库](https://github.com/northwood-studios/LabAPI)
- **发布日期 / 访问日期:** 仓库持续更新；访问 2026-10-10
- **版本 / 状态:** 当前仓库页面；Emergency 事件 当前构建引用是否兼容未验证
- **来源类别 / Weight:** S1 / A（项目存在与自述用途）
- **分类:** FACT
- **支持的主张:** Northwood 提供官方服务端 modding framework 和事件/对象扩展接口。
- **摘要:** 仓库自述为 SCP:SL 官方 modding framework，并包含项目和示例。
- **限制:** 不证明当前 EE 版本可安全操作所有目标、资源和角色生命周期。
- **独立来源组:** Northwood / LabAPI repository

### P8-TECH-002 — EXILED

- **标题 / 发布者:** EXILED repository / Exiled-Team
- **URL:** [GitHub repository](https://github.com/Exiled-Team/EXILED)
- **发布日期 / 访问日期:** 仓库持续更新；访问 2026-10-10
- **版本 / 状态:** 当前仓库；本项目依赖版本与部署 build 另行核查
- **来源类别 / Weight:** S1 / A（框架自述）
- **分类:** FACT
- **支持的主张:** EXILED 提供通过事件/hook 扩展服务端行为的插件框架。
- **摘要:** 仓库说明该框架通过 Harmony 与游戏行为集成。
- **限制:** 插件框架能 hook 不代表临时关系、EventInstanceId lease、回合 End 或并发清理已经有现成安全方案。
- **独立来源组:** Exiled-Team / EXILED repository

### P8-TECH-003 — Scripted 事件 Reloaded

- **标题 / 发布者:** Scripted 事件 Reloaded repository and public development story
- **URLs:** [SER repository](https://github.com/Elektryk-Andrzej/ScriptedEventsReloaded) · [Site-02 Chinese newsletter feature](https://scpslgame.cn/2025720bs.html)
- **发布日期 / 访问日期:** 仓库持续更新；中文文章 2025-07-20；访问 2026-10-10
- **版本 / 状态:** 当前项目页面但底层插件兼容版本仍需逐服确认
- **来源类别 / Weight:** S2 / D
- **分类:** SERVER PRACTICE / FACT（脚本项目能力自述）
- **支持的主张:** 服务器可用脚本化事件/条件和共享脚本社区承载自定义事件；访谈例子提到在 MTF wave 中生成伪装 Chaos。
- **摘要:** 说明事件脚本能压低创作门槛并形成共享实践；项目维护者同时指出旧架构技术债务并进行重写。
- **限制:** 中文文章是同一开发者材料的翻译/社区刊载，不计第二个独立证据；未提供 EE 需要的资源仲裁/参与者安全保证。
- **独立来源组:** Scripted 事件 / maintainer materials

## 证据强度小结

本索引刻意没有把少量社区帖子升级为 S3/C 级“重复趋势”。官方事实多为 A 级；服务器/社区案例大多 D 级；SCP 设定 对具体页面的事实可为 A，但将其泛化到所有 canon 必须降级为 inference。对 47 卡的研究深度与证据覆盖见 [研究 矩阵](EVENT_RESEARCH_MATRIX.md) 与 [研究缺口](RESEARCH_GAPS.md)。
