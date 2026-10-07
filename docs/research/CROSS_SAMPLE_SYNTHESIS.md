# Phase 4 — Cross-Sample Research Synthesis

研究日期：2026-10-07。研究范围仅含五张 Gameplay Sample；本文件引用 [Evidence Index](EVIDENCE_INDEX.md)、[Query Log](QUERY_LOG.md) 和各独立 Dossier。它给出 Phase 5 的设计输入，不是最终整卡 Verdict。

## 1. 五张样板的研究结论

| Sample | 当前最稳的元素 | 主要风险 | Research Recommendation | Confidence |
|---|---|---|---|---|
| FOUNDATION_E11_SWEEP | 原版 MTF 进入设施、有限路线、可选人员撤出；无须额外能力 | E11 的 lore 其实是标准协议失效/多重突破响应，不是泛化普通队；D-Class处置语义冲突；路径和 briefing 未测试 | MODERATE_REWORK：保留轻量、可选方向，澄清 E11 叙事尺度及 D-Class 规则 | MEDIUM（native/lore）；LOW（玩家偏好/路线） |
| FOUNDATION_BETA7_BIO | 分离房间环境 WorldEffect 与 049/049-2 角色威胁；现有 M07 Cleanse 作为单一事实源 | 45 秒抵达机会未知；纯 049/049-2 分支削弱专业身份；交互体验没有服务器/玩家验证 | MODERATE_REWORK：污染为主资格，角色威胁仅辅助；验证时间窗 | LOW–MEDIUM |
| FOUNDATION_NU7_CBRN | Nu-7 parent 的 site-scale armed response 有源材料依据；可使用原生路径/物品/撤离 | CBRN 与 Beta-7 直接重叠；2–6人可能变成更重装备的搬运队；Item provider / anti-stall缺失 | MAJOR_REWORK；如果不能形成 site-scale armed doctrine，可作为 RARE_CANDIDATE | LOW |
| GOI_UIU_INVESTIGATION | 信息发现改变下一步行动的概念区别于纯突入；不以身份/持物推断犯罪 | UIU进入Site-02的联合授权、证据来源、法律权限/物品交接均需显式设计；发现的 UIU plugin 只是NTF替代队 | MAJOR_REWORK：先冻结授权与证据Provider，再设计交互 | LOW |
| CHAIN_FACILITY_BLACKOUT | 无专属刷新小队仍可改变所有玩家的环境决策；玩家可选择回应 | 原生079已有灯/门能力；Generator是079收容链而不是供电修复；当前玩家体验证据历史且分裂 | MODERATE_REWORK：限定为自有局部环境故障，完全隔离079收容与Generator语义 | LOW（体验）；HIGH（Generator事实） |

没有一张 Sample 通过完整 Research Gate。各卡缺少当前服玩家测试、中文社区充分覆盖和详细可比服务器运营数据。

## 2. Beta-7 vs Nu-7 CBRN Research Comparison

| Dimension | Beta-7 | Nu-7 CBRN | Evidence-based boundary |
|---|---|---|---|
| Lore Mission | 极端生物、化学、放射性危害收容/清理；考虑广域传播 | battalion-scale armed force；包含 CBRN platoon，回应大型设施失联、全站突破/敌方入侵/灾难 | 同一 Task Forces hub 同时支持 hazard cleanup 与 site-scale armed response；不支持独占式“Beta7=生化，Nu7=CBRN”切分。 [LORE-001] |
| Operational Scale | 专业危害处置小队可以缩编为单局队伍（Project Adaptation） | 原著描述是营级且有多种支援单元；2–6人的任务压缩更大 | 大尺度危机中 Nu-7 有自然 parent rationale；小队运样本不是充分差异。 |
| Biohazard / CBRN | 直接职责覆盖 biological、chemical、radiological | CBRN 是 Nu-7 battalion 的一项组成能力 | 明确重叠。 |
| Combat / Facility | 以危险区域识别、封控和清理为优先；武装是保护处置过程 | 以武装恢复设施控制、应对 hostile/compromised site 为主，CBRN 在该行动中作为能力 | 这是合理的 Project Design boundary，但须通过玩法结果表现，而不是人数/枪械数值。 |
| 049 / 049-2 | 可能的 role threats，但不是 Beta-7 唯一资格 | 可能出现在更大的设施失控环境，但不是 Nu-7 CBRN profile 的证明 | SCP-049 角色威胁不能替代环境污染。 |
| Hostile GOI | 非必要；有则改变危险区域处置 | 敌对 GOI/设施失控可能支持 Nu-7 parent deployment | 若只有“更多敌人”，仍可能是 E11。 |
| Expected Team Scale | 样板 2–6；research未证明最小规模 | 2–6远低于 Lore battalion；需要明确被压缩的子任务 | 各自规模适配仍待设计与试服。 |
| Server / Player Precedent | 未找到可检视的真实 Beta-7 Cleanse 流程 | 未找到可检视的 Nu-7 CBRN transport 流程 | 缺少直接先例不能当负面结论，但没有证据支持双卡当前玩法。 |
| Risk of Overlap | 049-only fallback变成通用战斗 | CBRN搬运变成更重的Bio任务 | 边界尚未被玩家动作与结果证明。 |

### Verdict — **BOUNDARY PARTIALLY SUPPORTED**

Nu-7 的**父级**身份（灾难/被攻陷设施中的大规模武装恢复）与 Beta-7 的**专业 hazard containment/cleanup**存在合理差异；但当前 `FOUNDATION_NU7_CBRN` 的独立 CBRN profile 没有被 Lore 或 server/player evidence 证明独立于 Beta-7。两张可以共存的前提是：Beta-7以危害识别、局部控制和清理为 mission；Nu-7 CBRN 必须把 CBRN能力嵌入设施级武装恢复/区域控制，而不是“Beta-7加重武器”。否则合并 profile、降为罕见子场景或改使命应留给 Phase 5 决策。

## 3. UIU Generic Gunmen Test — **PARTIALLY**

调查发现、核验授权和改变下一步行动在设计概念上区别于一般武装突入；但公开 UIU 插件先例只是替换一波 NTF 的武装支援队，原生 SL 没有证据库/法定管辖/交接事实，Lore 也没有给 UIU 默认进入 Site-02 扣押证物的普遍权限。若没有事件授权和 Provider，最终会退化成“拿枪进设施、拿一件东西、撤离”。[LORE-002..004, TECH-009, SL-010..011]

**Phase 5 consequence:** 保留“信息改变行动”的机制；重做 UIU 的入场合法性、事件授权、证据来源与交接范围。不要用服内关系矩阵或自定义称号自动授予执法权。

## 4. Blackout Player Experience Findings

- **FACT:** 原生 079 可操纵照明和门；Emergency Power Stations 是 079 收容步骤。额外插件写灯/门与原生系统会争夺资源。 [SL-006..007, SL-012]
- **COMMUNITY SENTIMENT:** 黑暗有两种相反体验：恐怖感/伏击与夜视价值；可见性差、依赖手电、移动不便与“只是 inconvenience”。讨论主要来自 2018、2020 和 2025；不能当作 14.2.7 当前共识。 [COMM-006..008]
- **SERVER PRACTICE:** 旧全回合 Blackout plugin 要玩家启动全部三个 Generator 才复亮。它证明曾经有人实现这种模式，不证明结果好；与当前原生 Generator 语义冲突。 [TECH-004]
- **DESIGN INFERENCE:** 可取的方向是小范围、有反馈、可忽略/协助、有安全退出的 incident。不要将整服强制转成“修电网”小游戏，不允许事件反写原生 079 收容进度。
- **仍未知:** 玩家对当前灯光、强度、时长、黑暗下的门控、Camping 和出口被阻断的接受度；只能经当前 build 的服测与无引导玩家验证。

## 5. E11 Taskification Risk

当前样板轻量路线目标具有少量玩家意见支持（late wave 缺目标），但同批资料中也有“未知开局更有代入感”“MTF/CI阶段本身拖沓”“事件轮应属于 modded server”的反例。 [COMM-001..005]

**结论:** brief 可明确当前 life 的目的与已知区域，但不得把全部 reinforcement 变成指定路线/唯一胜利任务。原版的战斗、疏散与动态阵营本身已有玩法目标。最需验证的不是“有没有任务”，而是这项 optional direction 是否缩短迷路、不延长死亡等待、不妨碍普通 MTF 行动。

## 6. 对十个综合问题的回答

1. **基础最稳：E11。** Native anchor 最多、额外对象最少；仍需处理 E11 的 lore尺度和 D-Class 冲突。
2. **最需要重做：UIU 和 Nu-7 CBRN。** UIU缺授权和证据Provider；Nu-7子任务重叠、队伍缩编与搬运身份不足。
3. **最符合自然SL节奏：E11。** 依赖真实房间/门/人员/撤离；方向提示不可强制。
4. **最容易拖局：Nu-7 CBRN与UIU。** 一个目标物可藏/丢失，一个证据/权限可无法判断；两者都依赖尚未定义的 recovery provider。Blackout若锁出口也能拖局。
5. **最依赖插件人工对象：UIU；其次 Nu-7。** UIU的批准、档案和分支记录全需 Event provider；Nu-7需样本 identity/传输账本。
6. **Mission Identity 最强：Beta-7的“环境危害/清理”线索最清楚，但只在污染事实存在时成立。** Nu-7的 parent doctrine 有 Lore 支持，当前 CBRN 单卡还不够。此结论不改 provisional score。
7. **Beta-7与Nu-7 CBRN 是否值得同时存在：目前只获得部分支持。** 两者可以按 hazard cleanup vs catastrophic armed facility control 区分；当前两张的独立任务流程尚未达到此边界。
8. **UIU Investigation 是否适合 SL：概念可行，但当前样本尚无可实现授权链；玩家节奏证据不足。** 不能以 Lore 名称代替 Provider。
9. **Blackout 应主动 Objective 还是环境 Incident：更适合作为环境 Incident + 可选响应，而非全服强制 Objective。** 这来自 native/resource ownership 和负面体验风险的设计推论，不是玩家共识。
10. **E11任务化程度：轻量 briefing + 可选方向。** 不需要额外能力、全图任务链、持续 HUD 或任务失败惩罚。
11. **社区最常见失败模式：本轮样本太小，不能称“最常见”。** 出现了目标不清、晚期 wave 无目标/重复、队伍切换争议、黑暗不便、respawn压力；只有少数独立讨论。
12. **可借鉴原则：目标短且可读、使用原生世界状态、对事件外玩家保持自愿、失败能有限释放、不要让事件重新定义 Round End。** 这是证据加设计推论，不是成熟服务器最佳实践清单。

## 7. Cross-Event Research Matrix

矩阵是本轮外部证据的定性比较，不是重算 Sample 或 Mission Identity 分数。

| Sample | Community Familiarity | Novelty | Mission Clarity | Counterplay | Stall Risk | Server Precedent | Lore Confidence | SL Integration | Technical Precedent | Research Confidence |
|---|---|---|---|---|---|---|---|---|---|---|
| E11 Sweep | High（原版MTF熟悉）；有限escort未知 | Low–Medium（清扫/撤出常见） | Medium；方向需测 | Medium（路线/拒绝同行） | Low–Medium，地图待走测 | Low（只有通用events） | Medium（单一Task Forces hub） | High | Medium（custom waves存在） | MEDIUM |
| Beta-7 Bio | Low（自定义专队） | Medium | Medium；污染cue需确认 | Medium（打断/区域干扰是假设） | Medium（45s窗口+静态交互） | Low（感染插件非Cleanse） | Medium | High（M07现有WorldEffect） | Medium | LOW–MEDIUM |
| Nu-7 CBRN | Low | Medium，但与Beta7重复风险高 | Low–Medium | Low–Medium（运样本） | High（藏匿/长路径） | Low | Low–Medium（parent高，profile低） | Medium | Medium（role/transport precedent非此玩法） | LOW |
| UIU Investigation | Low | Medium–High（概念）；实做先例少 | Low（授权/证据无Provider） | Low–Medium（物件争夺） | Medium–High | Low（UIU先例是NTF替代） | Low–Medium（Canon多元、权限不明） | Low–Medium | Medium（角色/HUD可做，调查契约无） | LOW |
| Facility Blackout | Medium（原版079熟悉） | Low–Medium（黑暗事件已有旧先例） | Medium | Medium（原生079对抗） | Medium | Low（单个旧插件） | N/A | Medium（要让出资源给079） | Medium（旧插件API） | LOW |

## 8. Top Positive Patterns

| Pattern | Evidence / interpretation |
|---|---|
| `NATURAL_SL_OBJECT` | 真实 Door、Room、SCP、Pickup、Escape 能让玩家不用学习一整套任务物；地图步行和竞争仍要实测。 [SL-005, SL-010] |
| `CLEAR_SHORT_TERM_GOAL` | 一名新人报告不知道普通目标；一名晚期玩家希望 MTF/CI 有更多事做。可试短 briefing，但样本不能证明一定有效。 [COMM-001..002] |
| `ROLE_SPECIALIZATION` | Beta-7 的hazard处理和 Nu-7 的站点灾难响应都有任务组页面依据；需要用玩家动作而非装备实现差异。 [LORE-001] |
| `INFORMATION_DISCOVERY` | UIU concept 适合让信息改变下一步，但社区/服务器尚无有效验证；视为待测设计模式。 [LORE-002..004] |
| `ROUND_STATE_REACTIVITY` | Blackout 事件若跟真实 room/door/light/079 状态和响应结果同步，比独立计时演出更可解释。 [SL-006..007] |
| `OPTIONAL_PARTICIPATION` | 玩家对原版 event-round 的适配度存在分歧；旁观者/非参与玩家不应被强行纳入。 [COMM-004..005, SERVER-001] |

## 9. Top Failure Modes

这里只列有至少一条真实证据或机制证据支撑的风险；不是统计“最常见”。

| Failure mode | Evidence / impact |
|---|---|
| `UNCLEAR_OBJECTIVE` | 有新玩家不能解释跨阵营 respawn 的队伍目标；任务提示可能帮助，但同样增加UI负荷。 [COMM-002] |
| `EVENT_HIJACKS_ROUND` | 有玩家认为额外 event round 不适合 base game；强制全服修复/任务可让基础对局失去选择。 [COMM-004..005] |
| `RESPAWN_STARVATION` / excessive pressure | 原生 wave 使用 Spectator queue；另有玩家抱怨 Mini-wave 造成 SCP 无休息。额外专队必须按人口/预约计算。 [SL-003, COMM-009] |
| `EXCESSIVE_TRAVEL` | 区域地图布局变化且 decontamination 制造真实截止压力；45s BIO窗口和搬运路线不能靠纸面推断。 [SL-005..006] |
| `OBJECTIVE_HIDING` / `TARGET_LOSS` | 原生物品可投掷/转移，但没有事件回收记录；Nu7/UIU需真实 Provider。 [SL-010] |
| `NO_COUNTERPLAY` / `STATIC_HOLD` | Sample 的短站点净化没有用户验证；需要非击杀反制且不能退化为守一个点。 |
| `ROLE_CONFUSION` | 049-2角色威胁与M07房间污染概念不同；UIU身份名不能赋予管辖；两个混淆均可能误导事件信息。 [SL-008..009, LORE-002..004] |
| `ONE_SIDED_FUN` | 单个近期049-2讨论中既有人抱怨转化后玩法单调/自杀退出，也有人认为成群僵尸强且好玩；没有退出率数据。 [COMM-010] |
| `MAP_DEPENDENCY` / visibility burden | 旧黑暗讨论同时呈现过暗和气氛正面感；地图/灯光改版后必须再测。 [COMM-006..008] |

## 10. Counter-Evidence Summary

- **E11:** “增加明确目标就会更好”受到玩家偏好原版不确定性、反对后期阶段或认为 event round 不适合 base 的反证挑战。目标应可选且短。
- **Beta-7:** “净化一定比战斗好玩”没有玩家证据。专注清理可能变成站点，049/049-2战斗节奏也可能被拉长；目前只能保留为实验。
- **Nu-7 CBRN:** 最大反证是同一Lore材料把 Beta-7 的广义CBRN处置与 Nu-7 自身CBRN排在一起；“更重武装”不是任务身份。
- **UIU:** 探索/证据有Lore可联想，但缺管辖权；找到的 UIU 服务器插件实践实际是 NTF替代支援队，且已弃用。
- **Blackout:** Horror收益与操作不便两面并存；native Generator事实直接反驳把其作为普通供电恢复物。

## 11. Initial 12 RISK 回访

| Risk | Phase 4 finding | Resolution class | Research / evidence |
|---|---|---|---|
| R01 45s污染来不及到达 | 有效风险；官方地图/波次无法算到场时间，M07时长不属于外部社区问题 | PARTIALLY RESEARCHED + RUNTIME/DESIGN DECISION | SL-003, SL-005; Beta-7 Q2; 下一步服端测实际触发到到场时间 |
| R02 Beta-7纯角色分支像E11 | Beta-7 Lore主身份是异常危害区域处置，单有049-2不足以构成同等Bio响应 | RESEARCH FINDING | LORE-001; Beta-7 Q4 |
| R03 两人Nu-7沦为搬物 | 没找到直接实践或玩家数据；不能从纸面消除 | INSUFFICIENT EVIDENCE | Nu-7 Q3/Q5; 需要两人 adversarial playtest |
| R04 BIO Source/AnyOf未冻结 | 不由研究决定；Director AND/OR /事实接口是项目架构选择 | DESIGN DECISION + RUNTIME DECISION | NOT RESOLVABLE BY RESEARCH |
| R05 UIU授权来源/Provider缺失 | UIU Lore支持调查/个别合作，但未支持默认Site-02管辖；仍需项目授权事实 | PARTIALLY RESEARCHED + DESIGN/RUNTIME DECISION | LORE-002..004; UIU Q1/Q4 |
| R06 Tutorial生命周期与抢装备 | 官方把Tutorial列为unused/RA class；Round End/custom role行为及社区滥用仍未核实 | OPEN RUNTIME QUESTION | SL-013..014; UIU Q8 |
| R07 Generator恢复会误导079机制 | 原生事实明确：Generator是079 containment chain，不是电网修复 | FACT CONFIRMED | SL-006; Blackout Q2 |
| R08 Door/light多owner和出口安全 | 079原生控灯/门，老插件也能写；官方Door页自己标stale，仲裁与出口仍需runtime/live test | PARTIALLY RESEARCHED + RUNTIME DECISION | SL-007, SL-012, TECH-003 |
| R09 样本/证据藏匿和标识 | 原生物品能移动/投掷；Event serial、last-seen、recoverable boundary需Runtime契约 | FACT + RUNTIME GAP | SL-010; Nu7 Q5; UIU Q6 |
| R10 无陌生读者/真实服务器验证 | 本轮没有用户实验、中文视频评论无法访问，仍完全开放 | NOT RESOLVED | Coverage gap; Phase 5 reader validation/real server |
| R11 E11 D-Class处置与救援冲突 | E11引用来源不授权一般处置D-Class；是事件目标与服务器规则的设计冻结，不由Lore搜索替代 | DESIGN DECISION | LORE-001; E11 Q5 |
| R12 正式胜负、optional Objective边界 | 原版胜负规则有官方来源；Event资格、AnyOf、结果是否影响胜负/事件链仍是项目规则 | PARTIALLY RESEARCHED + DESIGN/RUNTIME DECISION | SL-014; Protocol risk remains |

## 12. Research Question Resolution Summary

| Status | Count | Questions |
|---|---:|---|
| ANSWERED | 2 | Beta-7 Q1, Q7 |
| PARTIALLY ANSWERED | 26 | E11 6; Beta-7 6; Nu-7 5; UIU 4; Blackout 5 |
| CONFLICTING EVIDENCE | 2 | E11 Q1; Blackout Q1 |
| INSUFFICIENT EVIDENCE | 10 | E11 Q3; Nu-7 Q3/Q6/Q8; UIU Q2/Q3/Q7/Q8; Blackout Q4/Q7 |
| **Total** | **40** | 所有问题均有状态；无 NOT RESEARCHED 问题 |

## 13. Coverage, Bias and Still Unknown

- **中文社区覆盖缺口：**实际搜索了中文服务器、特殊MTF、停电、049感染、插件和5K关键词。找到公共服主频道、服务器列表和中文 LabAPI 插件，但 Bilibili 原视频页面在工具中返回 Internal Error，无法观察内容/评论；不把摘要当证据。中文玩家体验不代表已覆盖。
- **国际社区覆盖：**打开 Reddit 与 Steam 原讨论，Reddit帖子多为单个长评/讨论串；Steam暗度意见多来自 2018–2020，版本历史性强。没有直接获取大型国际服运营指标。
- **Server sampling bias：**样本偏公开 GitHub 插件作者和能被搜索索引的服主；中国案例只证明一个目录条目；没有足够覆盖 Vanilla+、RP、event-heavy与人口规模，也没有把某插件的存在称作成熟成功实践。
- **Lore bias:** Task Forces/GOI Hub 是协作作品和多Canon；单条 Hub 只能支撑限定版本描述。
- **Version bias:** 机制依据按官方14.2.7基线阅读，但官方Wiki页可能不同步；非官方插件大多更旧，不能代替正式API review。
- **Still Unknown:** 当前版的地图路线时长；Beta-7 Cleanse中断体验；普通玩家对短任务提示的理解；Nu-7双人最低规模；UIU授权文本是否能被玩家接受；证据丢失频率；Blackout当前光照下的体验、079资源仲裁与安全出口；Tutorial自定义队伍Round End表现；中文玩家对特殊事件的整体看法。

## 14. Phase 5 Design Revision Inputs

以下 KEEP/CHANGE/REMOVE/VERIFY 指具体设计元素，不是整卡 Verdict。

### FOUNDATION_E11_SWEEP

- **KEEP:** 真实房间/门/撤离；一条短任务线；可选帮助幸存者；不要求击杀最后SCP。
- **CHANGE:** 任务 framing 适配 E11 emergency response；弱化“标准普通单位” lore claim；解决 D-Class规则矛盾。
- **REMOVE:** 强制全波玩家遵循唯一清扫路线或改变原版胜负/复活票。
- **VERIFY LATER:** 两人 choke、具体路线、简报信息量、拒绝接应率和对 M02 预约的影响。

### FOUNDATION_BETA7_BIO

- **KEEP:** 环境污染与049/049-2角色威胁分离；复用 M07 WorldEffect/Cleanse；局部结果。
- **CHANGE:** 完整任务应要求环境hazard事实；角色-only支线降级或移除；将清理呈现为短、可被反制的区域行动。
- **REMOVE:** Beta-7=049专属队、自动传播、全地图049-2清零条件。
- **VERIFY LATER:** 45s有效任务窗口、到达时间分布、Cleanse交互时长与玩家理解。

### FOUNDATION_NU7_CBRN

- **KEEP:** Nu-7父级“灾难设施武装恢复”的方向；CBRN作为其行动能力之一；原生撤出路线。
- **CHANGE:** 建立 facility-control 层面的动作和结果；说明少人数是 Project Adaptation；重做与Beta-7的职责边界。
- **REMOVE:** 只靠重装备、只靠“更大污染”、把运样本当充分身份。
- **VERIFY LATER:** 2人玩法、目标物防藏匿、终点/路径和spawn频率。

### GOI_UIU_INVESTIGATION

- **KEEP:** 情报逐步揭示并改变行动；无证据不作罪责判断；不直接夺取普通玩家物品。
- **CHANGE:** 写清 UIU 被邀请/获得的授权；定义样本、记录来源和合法交接；证据动作立即推动一个有差异的选择。
- **REMOVE:** 默认Site-02执法权、用Workstation伪装文件系统、通过徽章/角色推断违法。
- **VERIFY LATER:** 玩家阅读时长、证据是否容易隐藏、Tutorial Round End与身份清理、服规授权边界。

### CHAIN_FACILITY_BLACKOUT

- **KEEP:** 没有参与小队也有环境决策；响应可选；升级会看玩家对可见状态的处理；失败能释放。
- **CHANGE:** 以独立局部故障表示，不用原生Generator作为普通供电修复；明确和079照明/门状态的资源仲裁。
- **REMOVE:** 复制旧插件的整局停电 + 启动三个Generator恢复灯光；永久门锁/阻止Round End。
- **VERIFY LATER:** 14.2.7地图中的可见度、事件/079叠加、玩家响应比例与安全撤离。

## 15. Research Gate 与下一阶段边界

本轮完成了初次外部研究，但五张样板都**未通过 Research Gate**：native baseline 大体核实；Lore 结论有协作 Canon 限制；直接 server/player 证据不足；中文玩家覆盖不足；关键 runtime/provider 决策尚未冻结。通过后仍不自动表示 Production Ready。

Phase 5 可以基于本报告修订五张样板、安排陌生读者测试与服端测试。其余42张事件、47卡Verdict、正式 Lore score 与 Event Pack实现均不在本轮。
