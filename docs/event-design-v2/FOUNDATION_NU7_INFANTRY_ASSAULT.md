# FOUNDATION_NU7_INFANTRY_ASSAULT — NU-7 多区设施夺回 v2

**Draft Status：CONDITIONAL GAMEPLAY CANDIDATE；DESIGN BLOCKED（部署事实未证）**
**Content Treatment：REWORK（提案）｜Framework Strategy：SHARED Zone Control｜Deployment Frequency：PENDING**
**范围：**保留正式 Event ID。此候选不改正式卡、单位身份评分、注册或源码；本文不是 Nu-7 CBRN 重开提案。

## Part A — Gameplay Design

### 1. 事件前提：本局到底发生了什么

**核心目标是否存在：尚未证实。**设想的回合事实是：一支真实、仍存活的武装敌对 GOI 力量同时占据至少两个相互连通、但分开的设施区域，导致 Foundation 普通响应无法恢复一条连续通路。当前游戏存在玩家、角色和房间；当前 M05 没有区域占有事实，正式卡里的 “capture marker” 也不是现存设施状态。

| 事实 / 对象 | 分类 | 当前边界 |
|---|---|---|
| 活跃的 GOI 人类角色及其生命状态 | VANILLA STATE | 存在不等于敌对意图、设施占领或 Nu-7 部署理由。 |
| 指定区域内的持械 GOI 人员与当前控制变化 | PENDING PROVIDER | 位置聚合、区域 owner、规模门槛及 RoundId 有效期均未接入 M05；不能用全局存活人数代替。 |
| “普通响应不足”的跨区设施失控 | UNSUPPORTED PREMISE | Phase 8 支持 Nu-7 的营级重型响应身份，但没有 Site-02 本局发生该种失控的证据。 |
| 房间/区域提示 | CUSTOM OBJECT PROPOSAL | 只可呈现已由 Provider 证实的现存区域；禁止随机生成占领点来补部署理由。 |

没有两处已证实的区域失控就不派遣，也不将普通 GOI 波次、单点交火或 SCP 收容事件扩写成战争。

### 2. 部署理由、使命与边界

**候选使命：**集中夺回一条被多区武装控制切断的设施通路，让 Foundation 队伍能重新通过该路线。Nu-7 Infantry 的分界是“同时恢复多区通路状态”，不是更强枪械、更多人、清除更多敌人或一个孤立 Capture Point。对一个房间的一场普通交火，E11 已足够，Nu-7 方案应不符合资格。

Phase 8 的 MTF Hub 摘要支持 Nu-7 的营级重型力量身份；“把 Site-02 的多区夺回做成可玩任务”是 Project Adaptation / DESIGN INFERENCE，不是原著规定的固定步兵连编制。[MTF_GOI_LORE.md；P8-LORE-001](../research/phase8/MTF_GOI_LORE.md) [Mission Identity §5](../MISSION_IDENTITY.md)

**Out of Scope：**Nu-7 CBRN 独立事件（DD-01）；无武装或中立人员；普通 SCP 搜索；所有 D-Class 处置；仅因 GOI Crisis 刷出；宣称插件凭空控制设施。

### 3. 出生、简报与第一分钟

**候选出生点：**旧卡的 MTF Surface 仅作历史参考，地图安全与路线未验证。
**条件式简报：**“你是 NU-7 Infantry。上游已确认区域 A、B 的武装 GOI 占领事实（观察时间：…）。恢复两区之间的通路；若状态已经变化，以现场为准。不得把无武装者视为目标。”

玩家初始知道区域名称、通路方向、事实时间和报告来源；不知道当前敌人数量、敌人是否仍在房间、备用路线是否安全。缺少精确、未过期 Provider 报告时，只能不给出地点，不能让玩家搜索整张地图。

第一分钟：集合并分配两个方向；先看真实门、交火和队友报告，选择进入哪一区；现场已无敌人时确认区域报告失效并停止追逐旧坐标。

### 4. 时间顺序 Gameplay Walkthrough

以下描述的是“如果两个区域事实真实存在”时的候选玩法，不是本局实测。

1. **部署与分工：**小队在通过安全出生验证后接收 A、B 两个区域及通路图。两名队员可看一条真实可走的入口，其他队员沿第二条入口接近；低人数时可以全队选同一路线，不因岗位分配锁玩家。
2. **接近 A：**前排沿实际门和掩体推进；队员报告看见的活跃敌人及所在房间。HUD 只显示上游事实的采集时间，不画墙后敌人。
3. **A 区争夺：**队员进入被明确命名的实际房间，交火并维持区域内的现场存在；区域 Provider 只有在确认武装 GOI 离开、Nu-7 实际进入且回合未变时才把该区标成已夺回。这个状态是新增任务事实，不冒充原生占领权。
4. **推进 B：**队员从真实连通路线前往 B。守门者可以退回 A、关门、从另一入口反扑；Nu-7 必须在无线电里决定增援 B、回 A 防反夺，或放弃任务。
5. **结案：**两处目标均失去有效敌对占据且至少一条原生路线实际可通行时，记录“区域任务完成”，队员仍按其 Foundation 身份继续原版回合。

### 5. 局势分支、反制与实际操作

| 局势 | 玩家能做什么 | 结果 |
|---|---|---|
| 目标仍被武装 GOI 占据 | 走真实路线、交战、相互掩护，随后留人在已进入的区域观察反扑 | Provider 可观察状态变化；不是击杀数达标。 |
| 敌人离开、报告过期或区域当前无人 | 核对时间戳，改走 B 或报告 A 已失去争夺意义 | 不追最后一名敌人；A 目标标记撤销。 |
| 对方夺回 A 或切断通路 | 选择回防、经已存在的第二路线绕行，或宣告任务未解决 | 不生成第三个随机房间继续拖回合。 |
| 原版 MTF Wave 到来 | 按原版 M02 计时和选人继续；Nu-7 可以在游戏中协同 | Event 不预占、扩增、延迟或替代 Primary Wave。 |

**队友分工：**路线观察、正面接战、回防可由玩家自由交换；人数不足时不虚构固定角色。
**非击杀反制：**敌方重返区域、从另一门绕入、封锁通路、迫使 Nu-7 分散。
**主要动作：**进入指定真实 Room、报告当下接触、占据区域、按真实路线移动；没有扫描、搬运或新技能。

### 6. 成败、生命周期与 Anti-Stall

- **候选成功：**两处指定区域在同一回合均从“有事实支持的敌对占据”变为“无敌对占据且可通行”。Event outcome 只记录该结果；原版玩家仍留在其角色与阵营。
- **失败 / 未解决：**队员全灭、两个区域中的必要事实被撤销、目标房间不可达，或有限任务窗口结束。精确窗口尚未获批/配置，未设时长前禁止部署。
- **世界变化：**现场敌我分布和该通路的实际可用状态改变；区域计数不是原生 Round Winner 条件。不得靠 Event Outcome 指定胜者。
- **人员与异常情况：**死亡/断线/换角色只更新参与者；不复活、不处罚现场人员。目标消失时撤掉旧报告并按未解决结束。轮次变化、原版 Round End 或插件禁用时立即清除本实例提示和 reservation。
- **Anti-Stall：**每个位置来自带时间的 Provider；撤销即停止追踪。禁止追击最后一人或随机补点。必须批准有限 Event TTL；TTL 缺失、区域长期无法进入、路线无可行入口时不部署/提前记未解决，不等待或延长原版回合。

### 7. 身份、相似性与暂定验收

- **Primary Gameplay Verb：**Secure。**Secondary：**Interdict、Defend。
- **Signature Mechanic：**以可观察的多区控制丢失为资格，恢复区域之间的连续通路；不是 E11 清扫或更强 E11。
- **与 E11 / Chaos Alpha：**E11 加入普通 Foundation 现场战斗；Chaos Alpha 的旧目标是开出自身通路；本候选要求 Foundation 夺回两处真实失控区域。若 Provider 不能证明两区控制状态，玩法退化为普通清场，应转为 Nu-7 Mission Profile / shared Area Control，而不是保留独立任务。
- **SL Anchors：**VANILLA STATE：角色、阵营、Door、Room、Surface、原版 Wave；EXISTING EE FACT：M05 有 D-LRC/Crisis/人口事实，但无位置或控制事实；CUSTOM OBJECT PROPOSAL：只呈现区域和采集时间的任务提示。
- **Lore：**SOURCE-DERIVED：Nu-7 营级重型响应身份；PROJECT ADAPTATION：两区 Site-02 夺回；INFERENCE：由跨区规模区分 E11。Lore Fit 暂定 4/5，不代表本地任务研究已完成。
- **暂定评分：**SL Fit 4；Lore Fit 4；Gameplay Value 3（仅条件成立后）；Novelty 3；复杂度 STANDARD。部署前置与区域状态未证，不能通过 Gate A/B。
- **Anti-Stall 风险：**MEDIUM；因 Event TTL、对手离开与目标无效分支尚待运行时实现，当前总体状态仍 BLOCKED。

### 8. 玩家流程十问自检（作者文档审查，非盲测）

| 问题 | 状态 | 说明 |
|---|---|---|
| 为什么派 Nu-7 | FAIL | 没有多区武装失控的本局 Provider。 |
| 第一行动明确吗 | PASS | 按事实时间检查两个命名区域及入口。 |
| 信息来自哪里 | PARTIAL | 描述了来源/时间要求，Provider 未实现。 |
| 玩家动作具体吗 | PASS | 真实路线、区域进入、交火、回防。 |
| 对手能否做击杀外反制 | PASS | 重返、换入口、切断路线。 |
| 至少两种分支可理解吗 | PASS | 目标仍在 / 撤销或反夺。 |
| 结果改变本局什么 | PARTIAL | 现场占区和通路可变，结构化 Area Control 未存在。 |
| 目标消失/人员退出可结案吗 | PARTIAL | 规则已写，Lifecycle 未接线。 |
| 原版 M02 / Round End 保持原样吗 | PASS | 不动选人、Wave、Winner。 |
| 能否避免长期等待 | PARTIAL | 禁追踪与 finite TTL 已要求，时限未决。 |

## Part B — Runtime Mapping

| 映射 | 候选语义 / 状态 |
|---|---|
| Event ID / 旧 Header | FOUNDATION_NU7_INFANTRY_ASSAULT；正式 ID 保留。旧 L4、GOI AND、人口档不因本稿批准。 |
| M05 Category / Source | Category 与 Source 需另审；旧卡 Support/Foundation 仅为历史。若使用 crisis tag，当前 RequiredCrisisTags 只支持 AND，不能把区域事实塞进 Crisis。 |
| Eligibility / 事实 | 需要 GOI 状态 AND 至少两个已命名区域的有效占据记录；额外事实为 PENDING_PROVIDER。M05 DirectorContext 没有位置、持械、区域或 AreaControl 谓词。 |
| M02 / 参与者 | 原版 Wave 完全归 M02；自定义队员需来源、ParticipantLease、SpawnCoordinator、RoundId 和失败 rollback，目前都没有 Event Pack 实现。 |
| Relations | 不从 GOI 名称自动判敌。需确切阵营/目标事实、关系方向和 Owner Policy；不新增 D-Class 全局规则（DD-03 不授权跨事件政策）。 |
| Objective / Resource | 区域状态按 EventInstanceId 归属；不改写底层 Room/Door。Shared Area Control 可讨论，但 Provider、提示和并发 owner 未实现。 |
| 信息显示 | 仅给参与者显示来源、采集时间与失效；Shared HUD source owner 需 Event Pack adapter。Badge 不写 CustomInfo / Rank。 |
| Outcome / Cleanup | Objective=Success / Unresolved；Lifecycle=Completed / Aborted / Expired；Participant 与 Vanilla Winner / Round End 分开（DD-06）。只清本实例提示与临时区域状态，不恢复真实击杀或门状态。 |
| Runtime Dependencies | 区域占据 Provider、M05 附加 Fact/AND 模型、有限 TTL、ParticipantLease、EventInstance 生命周期、HUD ownership、并发区域仲裁。 |
| 实服验证 | 每张目标地图路线/出生安全；两区人数变化和夺回重入；锁门、活跃 079、Round End 与 M02 wave 竞争；这些都未执行。 |

## Legacy Difference

| 正式旧卡内容 | v2 提案 | 仍待解决 |
|---|---|---|
| GOI Active 且至少四名持械者或 capture marker，进入一个占领点 | 改为两个真实区域的同轮占据事实；明确不是全局人数阈值或虚构 marker | 区域名单、事实提供者、最低可玩规模未批准 |
| 清区后站点计时，默认按排级至连级解释 | 以区域互相支援和路线重夺体现多区需求，不以配装或计时定义连级 | 该使命是否能区别 E11 仍需关卡/读者验证 |
| 被夺回的地区对抗、清理临时标记 | 成功后不回滚本局玩家与设施状态 | Area Control 与实际通路的正式结果契约未实现 |

## Design Change Log

| 项 | 调整 | 来源 / 决策 / 推论 | 待办 |
|---|---|---|---|
| Infantry-01 | 移除“人数达到四人即属设施失控”的自动推断，要求多区、同轮事实 | PHASE9_DESIGN_INPUTS.md；P8-LORE-001；DESIGN INFERENCE | Provider 与门槛由 Owner/Runtime 评审 |
| Infantry-02 | 明确 Nu-7 vs E11 用任务规模而非武器区分 | MISSION_IDENTITY §5；CROSS_EVENT_FINDINGS；DESIGN INFERENCE | 证明 Site-02 的真实案例 |
| Infantry-03 | 不创建随机占领 marker，不把 Nu-7 CBRN 恢复为独立卡 | DD-01；本任务约束 | 无 |

## Research Gaps / Owner Decision Dependencies

- 缺少多区设施失控与武装 GOI 位置的 Phase 8 或当前回合事实；不能凭配置数值补齐。
- 负责人需决定是否存在“两个区域已被组织占据”这一可作独立派遣理由的项目概念，以及是否继续独立 Event 还是改为 Mission Profile。
- 需要 M05 Provider owner、Region schema、观察时效、最小规模、有限 Event TTL 与 Room/Door 交互策略。
- Nu-7 Infantry 对 E11 的替换测试、低人数分支、实服区域往返和 M02 干扰尚未验证。
- 若上述核心事实无法建立：DESIGN BLOCKED；备选为在将来已批准的 Foundation 任务内共享 Area Control，或暂停独立使命，不改 ID、不启动 Wave 2C。
