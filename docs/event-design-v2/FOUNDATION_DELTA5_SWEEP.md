# FOUNDATION_DELTA5_SWEEP — Delta-5 对手回收拦截 v2

> **状态：RECONCEPT REQUIRED / DESIGN BLOCKED。** 当前正式卡的“Sweep”描述不能证明 Delta-5 的深度掩护使命；以下是有界候选，不是已成立玩法、Owner Approval 或 Runtime Ready。
> **Content Treatment：RECONCEPT｜Framework Strategy：SHARED custody/recovery，独立竞争任务｜Deployment Frequency：SPECIALIST（提案）**
> 日期：2026-10-11。保留 Event ID，不更改正式事件卡。

## 1. Gameplay Design — 候选重概念

### Round Situation / 为什么现在需要 Delta-5

只在当前回合存在一项**可验证、正在进行的敌对 GOI 回收行动**时，Delta-5 才有独立部署理由。需要同一回合的事实同时说明：具体对手/行动来源、已有物理目标、对手的当前 custody/转运阶段、其真实交付方向或可以确认的先手窗口。仅有 `GOI Active`、一个敌对玩家或一件 SCP 物品都不能证明敌方正在回收。

这些事实目前全为 `PENDING_PROVIDER`。如果没有对手行动事实，结论是**不部署**，不是把任务降级为一般清场或随机目标搜索。

### Mission / 与 Alpha-4 的必要区别

- **候选使命：**截断一个真实敌对 GOI 已经开始的回收过程，在其既有交接发生前取得同一目标的 custody。
- **为什么不是 E11：**E11 处理现场直接威胁；Delta-5 的成功条件应是改变一项可见的竞争性回收结果，而非杀敌、清区或守门。
- **与 Alpha-4 的边界：**Alpha-4 追踪有来源/目的地的异常物流链并把货交还给指定合法 receiver；Delta-5 只因对手正在执行一项可验证回收才出现，其目标是先于对方交接而打断对方行动。二者可共享 item identity、drop/recover、custody 和 handoff API，但触发、Brief、对手、先后条件与胜利意义不同。
- **“深度掩护”不是隐形：**不得暗示角色伪装、免疫识别或免费情报。它在此只是一项避免无关交火、优先观察已知竞争事实的行动原则。
- **不负责：**清扫区域、普通物资搜集、追杀所有 GOI、取任意包裹送到任意地表点，或靠武器/人数/护甲加成挽救使命。

### 玩家简报与第一分钟

只有当 Provider 能给出可读且未过期的竞争事实时才可生成候选简报：目标的真实身份/外观、对手身份依据、最后确认 custody、报告时间、对手已确认的交接方向，以及 Delta-5 获准的接收对象。任何一项缺失就不刷人。

1. **部署：**在地图审核过的 Foundation 入口进入；不使用未核实的随机安全房间。Brief 说明对手行动及其时间，不提供猜测坐标。
2. **第一次行动：**小队核验目标仍存在及最近一次 custody 信息有效，选择“赶在无人持有时先取”或“跟随已看见的敌对持有者”两种计划。不会搜遍房间找一个后台目标。
3. **拦截：**发现目标后，回收员对同一现存物件使用原版拾取；队友观察通路和敌方交接路线。遭遇交战时可撤退、改道或放弃，不因“深度掩护”获得脚本隐身。
4. **交付：**先于敌对 GOI 把同一物件交给本回合事实明确授权的 Foundation receiver。成功改变当前 custody，并将敌方既有交接标记为被打断；不要求全员到达地表。

### 对抗分支与失败规则

| 已证实的局势 | Delta-5 决策 | 对手反制 | 结果含义 |
|---|---|---|---|
| 对手已声明/开始回收，但目标仍在公开可达位置且尚无人持有 | 先到目标处取得同一物件，再走可实际到达的另一条路线去 receiver | 对方提前抵达、在目标处防守、抢先拾取或堵截 | Delta-5 赢得“先拿到目标”的窗口，仍须真实完成 receiver handoff |
| 目标已由具名敌对持有者携带，且交接尚未完成 | 通过近期现场观察沿其真实可达路线拦截；选择交战、改道或放弃 | 对手可改路线、护送持有者、转手或先交付；击杀 Delta-5 不是唯一反制 | 只有目标实际掉落且仍可识别时才可继续争夺 |
| 目标已隐藏/毁坏/离场、敌方先交接或报告已过期 | 结束争夺，不对随机物件搜查，不沿过时标记追人 | 对方完成真实交付即取得先手结果 | 任务 Failure 或 Expired；原版回合继续 |

对手行动必须来自同一回合可核验的事实；不能凭组织别称、当前持有普通武器、人数或地点推断其目标。被识别的对手争夺同一目标是其动机，普通 SCP/科研人员/设施警卫不会仅因挡路而自动变成目标。

### Success / Failure / Post-Event

| 状态 | 判定及真实变化 |
|---|---|
| `Success` | Delta-5 的授权 receiver 在对手确认交接前取得同一目标；custody 变为 Foundation receiver，竞争事实记录“本轮对手交接被拦截”。 |
| `Failure` | 对手先完成已证明的交接，或目标已被不可逆销毁；不把击杀人数当成功。 |
| `Aborted` | 对手行动/目标/provider 在出生前失效、参与者 reservation 或入口准备失败；不改派普通清扫。 |
| `Expired` | 目标失联、被隐藏至不可确认、对手交接窗口结束、Round End 或对手状态不能继续核实。 |

如果 Event 成员死亡，只有 Provider 实际确认原生物品仍可见、未被移交时队友才能再拾取；没有自动掉落/标记/追踪。全队失格时事件失败但不删除目标。成功改变目标 custody 和竞争结果，不直接指定原版 Winner、不结束回合、不延迟 M02 或改变玩家选波（DD-06）。清理仅删除本实例提示、reservation 与临时竞争 marker；不可回滚真实交接/死亡/物品移动。

## 2. Runtime Mapping（核心 Provider 缺失）

| 领域 | 依赖提案与限制 |
|---|---|
| Rival Recovery Fact | 新事实必须归属一个同轮、具名来源与有效期，证明 rival intent/当前阶段、真实目标和交接先后；不能从原生 GOI role 或目标物品名推导。当前 `PENDING_PROVIDER`。 |
| M05 Eligibility | 正式 `RequiredCrisisTags=[GOI]` 不能证明 GOI 正在回收。额外 rival/object predicate 没有 EventDefinition 字段；不添加新 Director 类别、不重算上游来源或 Crisis。 |
| 目标 custody | 需要精确 item identity、当前持有人/掉落、失联/损毁、receiver handoff 事件及原子 custody。项目没有已实现的通用 `Pickup Ownership`。 |
| Participant / Spawn | 使用未来 ParticipantLease；候选/Start/Commit 对 `RoundId`、目标、对手阶段、人员及入口安全重新核验。失败不得消费事件成本或专业响应。 |
| Loadout / Relations | 不批准超出标准可用性的新护甲、人数、武器或技能；精确装备和 Target/Minimum 等均 Pending。只与已证实的敌对目标方建立必要关系，需 relation lease 仲裁。 |
| HUD / Cleanup | 最近事实需受众范围、时间戳和过期处理；只清 EventInstance 自有状态，不删真实物件或其它 owner marker。 |
| Round End / Live | 不阻塞原版 RoundEnd；需目标服验证死亡掉落、搜寻/藏匿边界、接收竞态、地图路线及两边都能看懂交接先后。 |

**Runtime Status：BLOCKED。** 在负责人批准目标/对手事实、Provider 与真实 handoff 之前，不得用现有 GOI Crisis tag 启动，也不得把本稿改成生产 Event。

## 3. Legacy Difference 与研究依据

| 正式旧卡 | 候选重概念 | 未决事项 |
|---|---|---|
| 名为 Delta-5 Sweep；GOI Active 即可，并设 Gate A / 随机安全房，取得异常物后地表交接撤离。 | 去掉“Sweep 清区”和任意 GOI 触发；命名方向可改为“对手回收拦截”，围绕对手已启动的真实回收阶段。 | 标题和部署条件需 Owner 批准；正式卡保持原样。 |
| 胜利需先于 GOI 交接、成员撤离；以 ItemObjective 和深度掩护标记处理。 | 以接收方取得同一目标且 rival handoff 尚未完成为结果；移除“成员必须撤离”和无定义的隐身标记。 | 目标 Provider、竞争过程事实、交接边界全缺失。 |
| 含 SCP-1344、SCP-2176 等装备及分档护甲/人数。 | 本稿不借装备强度制造使命差异；不提交任何装备或人口参数。 | 任一未来配置仍需独立评审，不因本稿继承。 |

**证据与结论：**Phase 8 将 Delta-5 的项目身份描述为敌对 GOI 抢先获取，并指出其对手行动不可观测、目标来源/receiver 待定；Phase 7.5 仅确认 Alpha-4 / Delta-5 在动作外壳上相似，要求保留“异常物流追踪”与“中断对手回收”的触发/胜利差别。Phase 8 对 Delta-5 原著仍非全面 Lore Dossier，本稿不扩写 canon。参见 [`EVENT_RESEARCH_MATRIX`](../research/phase8/EVENT_RESEARCH_MATRIX.md)、[`PHASE9_DESIGN_INPUTS`](../research/phase8/PHASE9_DESIGN_INPUTS.md)、[`CROSS_EVENT_FINDINGS`](../research/phase8/CROSS_EVENT_FINDINGS.md)、[`MTF_GOI_LORE`](../research/phase8/MTF_GOI_LORE.md)、[`EVENT_CONTENT_AUDIT`](../EVENT_CONTENT_AUDIT.md) 与 [`EVENT_AUDIT_QUALITY_REVIEW`](../EVENT_AUDIT_QUALITY_REVIEW.md)。

| Change ID | 旧设计 | 候选新方向 | 依据/类型 | 剩余风险 |
|---|---|---|---|---|
| D5-01 | GOI 在场可派 Delta-5 | 必须确认 rival recovery action 与目标 | Phase 8 Matrix / design input | Provider 未定义 |
| D5-02 | 目标像 Alpha-4：取物、送地表、撤离 | 使命结果是先于 rival handoff 改变目标 custody | Phase 7.5 差异审查；设计推论 | 物理流程仍共享，身份差异待读者评审 |
| D5-03 | Sweep、随机安全房与全队撤离 | 删清区目标，入口/撤离与实情、原版回合分离 | Phase 7 审计、DD-06 | Map/receiver/ParticipantLease 未验证 |
| D5-04 | 以装备负载区分 Delta-5 | 不增加武器、人数、护甲或特殊技能 | 用户设计边界 | 如果仅靠任务事实仍无法区分，应停止该 Event 概念 |

### 十问流程复述验收（文档自检；非真人或实服测试）

| 问题 | 状态 | 依据 |
|---|---|---|
| 为什么现在需要 Delta-5？ | PARTIAL | 仅限已确认敌对回收过程；当前无事实 Provider。 |
| 刷新后一分内先做什么？ | PARTIAL | 简报定义核验、抢先/跟随两策略；当前目标数据不可提供。 |
| 信息从哪里来，怎样判过期？ | FAIL | Provider、对手阶段、last-known 与时间均不存在。 |
| 真实目标如何识别、领取、交接？ | PARTIAL | 规则要求同一实体与真实 receiver；相关 native identity/handler 未确认。 |
| 队友与非参与者分别做什么？ | PASS（提案） | 回收/观察/掩护自由分工；不参与者继续原版局势。 |
| 对手如何不靠杀光队员阻止任务？ | PARTIAL | 改路、转手、护送、先交付均具体；依赖其真实行动可见。 |
| 两种局势分支带来不同决策吗？ | PASS（候选） | 无人持有时抢先取得；敌方持有时跟随并截断。 |
| 死亡、隐藏、销毁和回合结束怎么处理？ | PASS（规则层） | 没有自动掉落/标记；无确认时失败或过期，不无限找。 |
| 成功后真正改变什么？ | PARTIAL | 目标 custody/竞争 handoff 状态拟改变，receiver 和 Provider 未定。 |
| 是否与 Alpha-4 / E11 真正不同且可运行？ | PARTIAL | 使命条件和胜利意义不同，但 current round facts、技术实现与独立可读性未证实。 |

**文档结论：RECONCEPT REQUIRED / DESIGN BLOCKED。**这是可供负责人讨论的唯一候选方向，不证明当前 Delta-5 Sweep 已符合单位身份。若未来事实无法显示对手正在执行哪项回收，或任务最终仍只剩“拿物并撤离”，应暂停该独立事件，而非再加武器或任务阶段。
