# Phase 9 Wave 1B — 设计验收与 Wave 2 准备

**日期：2026-10-11**
**范围：**只细化现有 E11 / Beta-7 v2 Gameplay Design 并准备下一批候选。本文是文档审查，不是 Owner Approval、陌生玩家测试、实服验证或 Runtime 准入。

## 1. 前置核验与边界

- 当前分支是 `main`，开工前工作树干净。起始 HEAD 为 `e0ee18443da1888905f795e4a0ca21bef39fc52f`，当时的 `origin/main` 跟踪点相同。
- [`EVENT_DESIGN_DECISIONS.md`](../EVENT_DESIGN_DECISIONS.md) 的 DD-07 已归档并为 `APPROVED`：暂停 QRT 独立事件、保留 Event ID 与单位身份；Response Profile 只是未批准的未来候选。
- Wave 1A 的 `caf96c7` 已被 `e0ee184` 包含；只读查询时 GitHub `main` 已前进到 `acf3273374fedbc89eb369782f2aea64681065e5`，其父提交是起始 HEAD，内容仅删除 13 个 `docs/superpowers/` 规划/规格文件，与本轮范围无重叠。因此此前 Wave 1A 已在 GitHub `main`；本地分支现在落后该远端提交一条，按用户指示不合并、变基或推送。
- 本轮允许修改的两张 v2 草稿、目录 README 和本审查文件之外，没有变更正式 47 张卡、Phase 5 Samples、研究档案、DD、源码、配置或测试。
- 权威约束仍按 DD-03 / DD-04 / DD-06 / DD-07 与 [`RUNTIME_CONTRACTS.md`](../RUNTIME_CONTRACTS.md)、[`EVENT_PACK_DEVELOPMENT.md`](../EVENT_PACK_DEVELOPMENT.md) 执行；不得由 Event Pack 重算 M01–M04.5 事实。

## 2. E11 — 文档级验收

完整设计见 [`FOUNDATION_E11_SWEEP.md`](FOUNDATION_E11_SWEEP.md)。本轮删除会被误读成真实局势的“Site-02 多处风险/安全入口”前提，改为：只有 M05 按同轮真实上游 Foundation 应急事实选中后才部署。仓库目前没有冻结的 E11 专属部署事实，因此资格仍 Pending，不会由 E11 自己生成事故。

玩家出生后第一分钟只需看真实出口、门、交火和队友，按原版路线进入/战斗。无有效局部情报时 Brief 不提供位置。没有插件控制进度、路线完成提交、全图扫描或全清目标。Scientist / Facility Guard 可以自愿同行；拒绝/离开不判任务失败。两条 walkthrough 分别覆盖“入口有交火且遇到自愿同行者”与“旧报告失效、路线受阻且 M02 原版 Wave 到来”。

| 第一次阅读问题 | 状态 | 依据 |
|---|---|---|
| 玩家知道为何被派遣、扮演什么角色 | PARTIAL | 角色与短 Brief 清楚；具体 M05 应急事实/eligibility 尚未批准或提供。 |
| 出生后知道第一步做什么 | PASS（文档流程） | 观察实际出口与交火，然后加入普通 Foundation 战斗；没有可选目标也可继续。 |
| 信息能否支持玩家行动且不过度承诺 | PASS（玩家层） / PARTIAL（系统层） | 直接观察与有时间的队友报告可用；结构化局部报告 Provider 未实现。 |
| 阻路、目标/报告消失、人员拒绝如何处理 | PASS（设计规则） | 可交战、绕行或放弃；撤掉失效提示，不追旧位置、不强制同行。 |
| 目标成功/失败能否与回合结果分开 | PASS（设计边界） | 没有 Event-scored 主目标；DD-06 不变更原版结果。 |
| 能否声称普通玩家测试或地图路线已验证 | FAIL（无此证据） | 未做盲测/实服走测；出生安全、地图路线与读者理解仍待验证。 |

**E11 文档自检：PARTIAL。**玩家可读的普通战斗流程完整；部署 Provider、M02 ParticipantLease、出生点、Event-owned Brief 生命周期和实服验证仍阻止 Runtime Ready。E11 与 QRT 的边界遵守 DD-07，QRT Profile 不视为已批准；与 Nu-7 Infantry 只比较任务范围，不以规模/火力冒充身份证明；Nu-7 CBRN 按 DD-01 暂停。

## 3. Beta-7 — 文档级验收与到场窗口

完整设计见 [`FOUNDATION_BETA7_BIO.md`](FOUNDATION_BETA7_BIO.md)。其完整净化任务必须同时具有：

1. M04 提供的 BIO Crisis 条件；
2. 同一 `RoundId` 内真实、active、未过期、含完整所需 tags 且可清除的 Environment Hazard 实例；
3. 能向玩家可靠呈现目标房间并有足够时间完成操作。

049 / 049-2 是 Role Threat，不替代环境事实；M04 BIO 也不等于房间效果。Candidate 选择、Start 部署确认与玩家出生 Commit 都必须重读事实、目标实例与剩余窗口。当前 M05 `RequiredCrisisTags` 维持 AND；没有 WorldEffect Mission Fact Provider，不由 Pack 重算 Crisis。

预算按未来观测值计算，不设置未经验证的秒数：

```text
T_remaining(t) = T_expiry - t
T_required(t) = T_deploy + T_spawn_transition + T_travel + T_interact + T_safety_margin
只有剩余时长覆盖当前阶段以后的所有成本，才可继续完整任务候选。
```

45 秒只是 M07 当前默认且可配置的持续时间；Effect 到候选时已可能运行一段时间。尚无目标服配置分布、选择/出生/行走/交互耗时和余量数据，因而**不能证明任务可完成**。消失于选择前不部署；消失于部署/出生时取消并回滚自有 reservation；消失于赶路/输入时 Expired/No Target；自然到期从不算 Cleanse。不给 Effect 续期、不复制污染、不增建第二系统。结论为 `MISSION VIABILITY BLOCKED`。

### Cleanse 候选操作

候选操作是操作员在目标房间看到 room-local 危害 cue 后，按一次原生 Interact；服务端验证当前存活参与者、EventInstance、RoundId、房间、精确 EffectInstance、标签、expiry 和作用范围，再原子提交一次清除。它不读条、不站桩；敌方通过占房、封门、攻击/迫退操作员阻止。死亡、断线、离开房间或身份失效发生在提交前时拒绝该次操作；多人重复提交只有首个有效操作成功。结果明确区分“已清除”与“自然消退/目标已不存在/未解决”，队员之后继续原版战斗。

这仍是设计契约而不是当前能力：M07 没有玩家输入和可靠 cue；`TryCleanse(CleanseRequest)` 目前按房间与 allowed tags 的交集匹配，可能清除同房间多个效果，没有精确目标实例或 Event owner 仲裁。需新的输入/presentation adapter 与精确实例原子服务；在此之前不能启用。

| 第一次阅读问题 | 状态 | 依据 |
|---|---|---|
| 玩家为什么是 Beta-7，环境目标是什么 | PARTIAL | BIO AND 有效 hazard 边界明确；M05 Provider/资格映射缺失，当前不能真实派遣。 |
| 玩家知道去哪、怎样识别目标 | PARTIAL | 设计要求报告房间/时间和本地 cue；Provider、房间映射与可靠提示未实现。 |
| 操作员到场后如何行动、队友/敌人做什么 | PASS（候选流程） | 一次 Interact tap、入口掩护、占房/攻击反制、目标原子提交与差异反馈均有定义。 |
| 多人、死亡、自然 expiry 与失败如何处理 | PASS（规则层） / PARTIAL（Runtime） | 首次有效提交、失格拒绝、自然过期不成功已写明；服务 API、生命周期尚未支持。 |
| 玩家现在能否在生产服执行 | FAIL（当前能力） | 没有目标事实、cue、输入 adapter、精确实例 Cleanse 和 ParticipantLease。 |
| 任务可否在 Effect 有效期内完成 | FAIL（证据不足） | 无到场/交互时间样本；45 秒默认值不能证明窗口充足。 |

**Beta-7 文档自检：PARTIAL；运行可行性：MISSION VIABILITY BLOCKED。**玩家操作已可评审，但“为何能赶到且认得出”不能靠文档回答。没有陌生玩家测试或实服验证。

## 4. outcome、生命周期与 M02 边界

| 项 | E11 | Beta-7 |
|---|---|---|
| Objective | 无事件级必做目标；同行和路线都不形成插件控制计数。 | 只有同一目标 EffectInstance 被 Cleanse 实际移除才成功。 |
| Event Completed / Aborted / Expired | Brief 发布完成后 Event 可完成；部署事实失效/回合切换则 Expired；reservation、spawn 或 Brief 发布失败则 Aborted。 | Cleanse 成功则目标 Completed；Candidate/Start/出生重验失败或自然到期按 Expired/Aborted；不可达/全队失格为 Unresolved。 |
| 玩家死亡/离开/换身份 | 按原版生命/角色状态；清理自己的提示，不移除存活 E11 或队友。 | 提交前失格则取消个人输入；其他有效参与者可按重验规则接替；不复活或改阵营。 |
| World / 临时资源 | 只清 Event 自己的提示/reservation；真实门、击杀、逃脱状态不回滚。 | 只清 Event 自己的提示/input pending/reservation；自然 expiry 仍属于 WorldEffect；不得误清其他 effect owner。 |
| 原版胜负与增援 | 不改 Winner、Round End、Influence、Respawn Token、计时、选人或 Primary Wave。 | 同左；新 M02 Wave 正常处理，事件不能先锁人/延迟/扩增 Wave。 |

ParticipantLease、`RoundId + EventInstanceId + owner` 资源归属、Mission Fact Provider、失败回滚、Event Outcome adapter 均为未实现契约。本轮不实现它们。

## 5. 仍为 DESIGN / RUNTIME BLOCKED 的内容

| 事件 | 阻塞项 |
|---|---|
| E11 | 真实且已批准的 M05 部署事实/阈值；安全出生与逐图路线；与 M02 原版 Wave 冲突时的原子 ParticipantLease；Shared HUD owner 与生命周期。 |
| Beta-7 | M04 + WorldEffect Mission Fact Provider；Candidate/Start/Commit 原子重验；真实到场窗口样本；稳定 room-local cue；原生 Interact 输入接线；精确 EffectInstance、owner-scoped Cleanse 与竞态仲裁；ParticipantLease 与 Outcome adapter。 |

**Live Validation Gaps：**E11 各地图出生/入口安全与低人数流程；普通玩家能否第一分钟按 Brief 加入战斗且不误解为强制任务；Beta-7 按服务器配置/地图/网络测量预算各项分布；玩家是否能识别 cue、理解自然到期与 Cleanse 区别；敌对角色是否能真实阻止且不形成站桩；死者/断线/新 M02 Wave 边界。当前全未实服验证。

## 6. Wave 2 Candidates

建议把 Wave 2 限在现有正式 Event ID，先做玩法提案和身份差异审查，不写正式卡或注册实现。证据基础来自 [`EVENT_RESEARCH_MATRIX.md`](../research/phase8/EVENT_RESEARCH_MATRIX.md)、[`PHASE9_DESIGN_INPUTS.md`](../research/phase8/PHASE9_DESIGN_INPUTS.md)、[`CROSS_EVENT_FINDINGS.md`](../research/phase8/CROSS_EVENT_FINDINGS.md)、[`EVENT_CONTENT_AUDIT.md`](../EVENT_CONTENT_AUDIT.md) 与既有 [`EVENT_AUDIT_QUALITY_REVIEW.md`](../EVENT_AUDIT_QUALITY_REVIEW.md)；本轮不新增大规模研究。

| 顺序 | 真实 Event ID | 为什么适合 Wave 2 / 证据 | 与 E11 / Beta-7 的玩法差异 | 主要 Runtime 依赖 | 未批准决策 | 能否先完成 Gameplay Design |
|---:|---|---|---|---|---|---|
| 1 | `FOUNDATION_ALPHA4_COURIER` | Phase 8 把异常物流身份与现有原生物品/路线作为较强锚点；审计指出包裹来源/接收者仍含糊，缺少明确的持有/交接/丢失语义。 | 从“加入普通战斗 / 房间危害 Cleanse”转向一件已确认异常包裹的 custody、递送与对抗性回收；不能照搬 Delta-5 运送。 | 真实 item identity/source/recipient provider、同一回合 custody/持有者变化、死亡掉落/交接/到达记录、有效地点和 owner cleanup。 | 包裹来源、接收者、权限与失败结果未批准；不能造出正式卡未有的 provider。 | **可以，优先。**可先把拥有、携带、交接、丢失、到达写清；缺少可靠包裹事实时明确阻止启动。 |
| 2 | `SYSTEM_ARI_LIGHTS` | Phase 8 认为局部照明异常是可信可视主题；已有设施灯光原生锚点，但历史卡允许全设施关灯且与 SCP-079 blackout 有交叠，尚无局部体验数据。 | 环境可视性/灯光状态的决策与恢复，区别于 E11 的直接战斗、Beta-7 的房间效果处理。 | 受限灯区事实/范围、owner-scoped 灯光 lease/恢复、与 079 blackout 的优先级及 M05 profile attach；不能用全局恢复覆盖别的 owner。 | 具体作用范围、与 079 冲突时的行为未批准；严格服从 DD-05，不新增 scheduler/category 或改变现有 Blackout profile。 | **可以，第二。**可先写不依赖全局关灯的局部体验提案；若当前原生灯 API 无范围/lease 能力，保留 Runtime Blocked。 |
| 3 | `FOUNDATION_ETA10_VISUAL` | Phase 8/审计已有 096、173 与 SCP-1344 等原生机制锚点；资料明确两条 SCP 分支的玩家动作不同，需避免混成一套“视觉异常”操作。 | 以对不同视觉威胁作正确识别/反应为核心；不做一般战斗清扫或 WorldEffect Cleanse。 | SCP-096/173 的当前状态/视线事实、1344 使用/可见状态与客户端可读反馈；同一 Event ID 内明确分支与安全结算。 | 是否拆成明确分支、怎样避免误导/惩罚普通玩家、1344 的作用边界未批准。 | **可以，第三。**先分别描述两条原生分支和互斥条件，Runtime/可读性未证实处保持 Pending。 |
| 4 | `FOUNDATION_DELTA5_SWEEP` | Phase 8 指出对手争夺/运输过程有可复用的物流机制，但敌方行动意图不可观测；共享 custody 框架不能吞并 Alpha-4 身份。 | 围绕正在争夺的既存目标、先发/反制与实际交接；不复制 Alpha-4 的异常包裹来源和同一胜利条件。 | 可验证的 GOI/rival possession/目标状态 provider、custody transition、敌方意图/当前持有方信息、死亡掉落与回收语义。 | 对手目标/持有事实和先占规则尚未批准；没有 Provider 时不可伪造争夺态势。 | **可以，第四。**先按真实状态变更写可反制流程；Gameplay 可先提案，部署资格仍 blocked。 |

推荐顺序为 Alpha-4 → ARI Lights → Eta-10 → Delta-5：先做对象与身份来源最容易被具体化的物流卡，再做有明确系统锚点但须受 DD-05 限制的环境卡，随后拆分具有不同原生反应的分支，最后处理依赖敌方意图事实、与 Alpha-4 容易共享过头的争夺运输卡。此顺序是文档工作建议，不代表批准或开始 Wave 2。

## 7. 本轮审查结论

- E11：Gameplay 文档候选更可执行；整体文档审查 PARTIAL，真实 M05/Runtime 未通过。
- Beta-7：玩家流程已具体化，但实际到场/交互窗口无测量，结论 `MISSION VIABILITY BLOCKED`；不得升级为完整可部署设计。
- QRT：DD-07 状态保持；本轮仅在 E11 边界中引用，没有新的 QRT 设计。
- 正式事件、研究、Owner Decision、生产代码、配置与测试不在本轮变更范围内。
- Wave 2 仅列出候选与先后建议，本轮没有改写候选卡。
