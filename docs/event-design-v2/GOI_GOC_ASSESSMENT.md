# GOI_GOC_ASSESSMENT — GOC 现场威胁评估 v2

**Draft Status：CONDITIONAL GAMEPLAY CANDIDATE；DESIGN BLOCKED（部署理由和可验证报告结果缺失）**
**Content Treatment：REWORK（提案）｜Framework Strategy：SHARED reconnaissance / evidence lifecycle｜Deployment Frequency：PENDING**
**范围：**保留正式 Event ID。不是新 GOC doctrine、扫描器实现或后续 GOI 事件触发批准。

## Part A — Gameplay Design

### 1. 当前回合与目标事实

Phase 8 的 GOC 页面级身份包括保护人类、维持 Veil、处理 parathreat；这不意味着 GOC 必定与 Foundation 敌对或友好。[P8-LORE-002；Phase 8 MTF_GOI_LORE.md] 评估行动只在有一条实际、与人类安全有关的异常威胁事实时才有理由。本局“发生了哪起异常现场事件、谁要求评估、谁接收报告”目前都无来源。

| 事实 / 对象 | 分类 | 当前核对 |
|---|---|---|
| 一名活跃、可移动的 SCP 角色 | VANILLA STATE | 角色存在可供观察；它单独不足以证明 GOC 应加入每一局 SCP 回合。 |
| 能说明 GOC 介入必要性的具体 parathreat / 人类风险事实 | UNSUPPORTED PREMISE | Phase 8 没有该 Site-02 本局事实，不能以“有 SCP”替代。 |
| 目标的位置、当前是否可见、最后观察状态 | VANILLA STATE（玩家直观观察）；结构化 last-known 为 PENDING PROVIDER | 不给穿墙坐标；目标离开视线后，报告只能是 last-known，不可当作实时位置。 |
| 三间扫描房间、记录器、后续单位 | 本稿不采用 | 不随机生成扫描点；新扫描物不是部署条件。 |

### 2. 独立使命、简报与第一分钟

**候选使命：**以直接观察建立一份及时、有限、可由队伍使用的威胁报告，使 GOC 玩家决定继续观察、改变路线或安全撤出；不执行执法、不判罪、不自动攻击 Foundation，也不触发后续 GOC 事件。与 GOC Facility Assault 的核弹/设施夺权不同，与 UIU 的案件证据/管辖也不同。

**条件式 Brief：**“评估目标：一个真实、当前活跃的移动异常威胁。可信情报：……（若无有效情报则不提供位置）。确认视觉接触后通过队伍语音报告房间、可见状态和时间。评估不等于攻击授权。”

建议从地表 Gate A 进入仅作候选；没有逐图路线核验，不冻结出生点、装备或人口。初始知道真实威胁类别与任务限制；不知道目标当前房间、意图或下一步 GOC 响应。第一分钟先选择一条实际可走路线观察，不去随机房间站点，也不强迫队员带扫描仪。

### 3. 时间顺序 Gameplay Walkthrough

1. **接近：**队员沿现有通路到达能看见公共区域的真实门口。观察员从可见位置辨认移动异常是否还在；护卫看另一条真实入口。
2. **首次确认：**队员在安全视线内看到目标后，用现有语音/无线电向同队报出“目标仍可见、所在房间、报告时间”。不得报墙后位置或把声音/猜测升级成确定坐标。
3. **信息带来选择：**如果目标仍可观察且没有人类受困迹象，团队可继续跟踪下一处自然可见通路；如果现场拥挤、门口受压或目标已离开，改为远距离观察或退出。报告不会自动指挥其他 GOI、揭露全图敌人或改变 Foundation 权限。
4. **反方行动：**SCP 可经原生路线离开视线、攻击、关门/利用已有门路；Foundation 队伍可封路、提前重收容或要求 GOC 离开。评估员更新报告，不反复去旧房间扫描。
5. **报告结案：**队伍向本队复述最新一条有效观察，或明确报告目标失去视线/已不再活跃，然后返回安全路线或继续随现场行动。语音沟通是玩家可听到的玩法结果；当前服务器不能据此机器判分。

### 4. 局势分支、队友与反制

| 局势 | 玩家处理 | 实际变化 |
|---|---|---|
| 目标被亲眼看见且仍活跃 | 报当前房间与时间；一人保持视线，其他人选择入口或拉开距离 | 同队获得真实、时效有限的现场情报，路线选择改变。 |
| 目标离开视线、已死亡或房间现状不符 | 说清最后观察时间，不沿旧坐标追踪；改观察下一条实际通路或撤出 | 旧信息降级为 last-known；不生成新证据。 |
| Foundation / SCP 重新控制现场或拒绝 GOC 接近 | 停止接近，不因 GOC 身份制造攻击/羁押规则 | 评估结束或未解决；双方按原版关系继续。 |

**分工：**一人目视、一人报位、一人看另一通路；可自由交换，不固定职业。
**非击杀反制：**切断视线、改变位置、主动驱赶观察员、关闭真实门；Foundation 可以重新收容目标或让 GOC 撤离。
**动作边界：**这不是“杀光 SCP 才成功”；本提案未赋予 GOC 普遍致命武力或进入权限。

### 5. Success / Failure、Lifecycle 与 Anti-Stall

- **候选任务完成：**同队实际收到一条第一手、有地点和时间的可用报告，并确认目标当前状态；这改变玩家掌握的信息与路线决定，不改变 Winner。
- **无报告 / 未解决：**无人目视确认、目标失去视线、信息被纠正、报告接收渠道不可用；不以三次扫描补进度。
- **World Impact 限制：**当前只有队伍内信息与行动路线变化，没有已批准的后续接收组织、真实物件或设施变化。按 EVENT_GAMEPLAY_DESIGN 的 World Impact 标准，独立价值仍 PARTIAL / WORLD IMPACT WEAK；如果必须机器结算，这张独立事件暂不能成立。
- **异常生命周期：**目标死亡/换角/离开视线时将报告标记过期；所有参与者死亡、断线、重生或 M02 新 Wave 不改变原版状态。Round End 到来时立即结束，不能等报告完成。
- **Anti-Stall：**不重复扫描或等待“第三个线索”。新观察必须改变信息或路线；目标不再可见即报告 last-known / 撤出。需要有限 Event TTL 才能注册，时限未批准前不能部署。

### 6. 身份、锚点、相似性与十问验收

- **Primary Gameplay Verb：**Observe。**Secondary：**Assess、Report。
- **Signature Mechanic：**把第一手可见事实与过期状态分开，并让报告改变本队下一段路线，而非累计房间扫描数。
- **Similarity：**与 Alpha-4 / Delta-5 共用事实标记生命周期，不共用载荷 custody；与 UIU/Iota-10 共用证据结构不共用案件权限；与 GOC Facility Assault 不共用核弹/区域夺权目标。
- **SL Anchors：**VANILLA STATE：活跃 SCP、Room、Door、视线和语音通讯；PENDING PROVIDER：具名派遣原因、评估目标与合法报告受众；CUSTOM OBJECT PROPOSAL：无新扫描对象。GOC 自定义队伍与关系目前没有可用 Event Pack Contract。
- **Lore：**SOURCE-DERIVED：GOC 组织身份概述；PROJECT ADAPTATION：一个 SCP:SL 现场观察任务；INFERENCE：第一手报告能形成有意义的后续选择。Phase 8 没有证明这就是常规 GOC 操作。
- **暂定评分：**SL Fit 4；Lore Fit 3；Gameplay Value 2–3（依赖实际决策变化）；Novelty 3；复杂度 STANDARD。尚未通过 Gate A/B。
- **失败风险：**若语音报告不能改变后续玩家选择，或没有真实后续动作，本卡退回 Mission Profile / RECONCEPT，而不能另造终端。

| 玩家流程问题 | 状态 | 说明 |
|---|---|---|
| 为什么本局派 GOC | FAIL | 没有具名 threat / 人类风险 fact 与授权人。 |
| 第一行动明确吗 | PASS | 去真实可观察路线，不进随机房间读条。 |
| 信息如何产生/过期 | PARTIAL | 直观观察清楚；部署 Brief 与 report receiver 未接线。 |
| 玩家具体操作吗 | PASS | 到现场观察、报真实房间/时间、更新路线。 |
| 对手能做什么 | PASS | 离开视线、封门、驱赶、重新控制现场。 |
| 两种以上分支可理解吗 | PASS | 可视目标 / 失去视线 / 现场被他人控制。 |
| 有真实回合影响吗 | PARTIAL | 队内信息会变；机器结果、下游决策与世界对象尚缺，存在弱影响风险。 |
| 目标/人员异常有结案吗 | PARTIAL | 过期/离队规则已写，接口不存在。 |
| M02 / 原版关系与胜负清楚吗 | PARTIAL | 不重写关系，但 GOI 自定义队伍和 Tutorial 结束仍待定。 |
| 能否避免长期等待 | PARTIAL | 不重复扫描；有限 TTL 和结案状态待实现。 |

## Part B — Runtime Mapping

| 映射 | 候选语义 / 状态 |
|---|---|
| Event ID / Historical Header | GOI_GOC_ASSESSMENT 保留；历史 L3 / GOI 或 CON OR 条件不自动采用。 |
| Category / Source | 历史 Source=Goi；Category / Support vs NonSupport 未批。RequiredCrisisTags 仅 AND，不能把旧的“L3 OR GOI/CON”偷换为 [GOI, CON]。 |
| Mission Facts / M05 | 活跃 SCP 可作为原生状态，但不是 GOC 派遣理由；需具名本轮人类风险事实、Authorizer、target ID、接收方和有效期。均 PENDING_PROVIDER / OWNER DECISION REQUIRED。 |
| M02 / Participants | 自定义 GOC 玩家来源、是否用 Tutorial、ParticipantLease、死亡/释放未实现；不延迟 M02 或 Round End。 |
| Relations | 不默认 GOC 对 Foundation 友好或敌对，不自动把 SCP 设成好友/敌人。任何 Relation Matrix 是 OWNER DECISION + 未实现 Runtime Contract。 |
| Objective / Information | 无记录器和房间扫描状态；现阶段报告是玩家语音。若将来增加结构化报告 HUD，须绑定 EventInstance owner、限定受众与过期规则，不显示穿墙实体位置。 |
| Outcome / Cleanup | Assessment 状态、Event Completed/Aborted/Expired、Participant、Vanilla Outcome 分离（DD-06）。Round End 不能被观察任务阻止。 |
| Runtime / Live Blockers | Event Pack 不存在；Fact Provider、GOC faction lifecycle、Tutorial Round End、报告受众、Shared HUD 和观察范围验证均未做。实服目标版、可读性、语音互扰、盲测均未执行。 |

## Content Treatment / Traceability

- **Content Treatment：**REWORK；**Framework Strategy：**SHARED reconnaissance / evidence；**Frequency：**PENDING。
- **Source-derived：**P8-LORE-002 支持 GOC parent 以人类保护、Veil 与 parathreat 为页面级身份描述；它是协作型 SCP canon Hub 概述，不是唯一正史。
- **Research input：**Phase 8 建议让信息改变下一步选择、不得凭空制造差异线索；同时记载无直接调查玩家耐受数据。把可见观察放进 Site-02 是 DESIGN INFERENCE。
- **Approved Decision：**DD-06 保持事件目标与 Vanilla Winner/Round End 分开；不修改 DD-01 至 DD-07。

## Legacy Difference

| 正式旧卡内容 | v2 提案 | 仍待解决 |
|---|---|---|
| 随机三房、重复扫描计数、未知记录器与下游 GOC 任务、默认 Foundation 关系及固定装备表 | 一名可观察目标、一次报告；关系与接收方须经批准 | 部署人类风险事实、report audience 和报告的可行动后果均未定 |

## Design Change Log

| Change ID | 调整 | 依据 | 剩余风险 |
|---|---|---|---|
| GOC-01 | 将任务收窄为一条直接观察与报告链 | Phase 9 Inputs | 部署事实与报告接收方未实现 |
| GOC-02 | 删除重复定时扫描 | Phase 7 Audit | 真实回合影响仍未证明 |
| GOC-03 | 不假设与 Foundation 的固定关系 | Project / Runtime Boundary | 关系与授权需 Owner 决策 |

## Research Gaps / Owner Decision Dependencies

1. **OWNER DECISION REQUIRED：**哪个具名事实构成 GOC 需要评估的人类风险，谁授权，谁收到报告；活跃 SCP count 本身不足。
2. **PENDING PROVIDER：**同轮目标 ID、现场最后观察、当前状态和 report audience。
3. **Lore gap：**目前证据是 Hub-level；没有此类 GOC 现场评估的具体原著例子或社区/服务器完整游玩证据。
4. **Gameplay gap：**如果语音报告不能改变后续玩家选择，或没有真实后续动作，本卡应退回 Mission Profile / RECONCEPT，而不能另造终端。
5. **实服：**路线、视线可读性、语音广播互扰、目标失去可见时玩家是否懂得停止，均未测。
