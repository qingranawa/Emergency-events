# Phase 9 Wave 2A — 首批 v2 事件设计审查

**状态：文档级审核；非 Owner Approval、真人试玩、实服验证或 Runtime 准入。**
**日期：2026-10-11｜范围：Alpha-4 Courier、ARI Lights、Eta-10 Visual、Delta-5 Sweep。**

本审查承接 [Wave 1B Review](WAVE1B_REVIEW.md)，只新增四张 v2 草稿。Git 整合已单独推送；本 Wave 2A 文档仍为本地提交，不推送。正式 47 张事件卡、Phase 5 五张样板、研究档案、DD-01 至 DD-07、MISSION_IDENTITY 原始评分、生产代码、测试与配置均未在本轮修改。

## 1. 四张草稿结论

| Event ID | v2 方向 | 当前文档验收 | 核心状态 |
|---|---|---|---|
| `FOUNDATION_ALPHA4_COURIER` | 追踪有来源的现存异常运输载荷，交回真实获授权接收方 | PARTIAL；十问中物件识别/交接仍 FAIL | **DESIGN BLOCKED**：当前回合无已指定载荷、来源、身份 Provider 或接收授权 |
| `SYSTEM_ARI_LIGHTS` | 单一已批准 Room 的短时局部灯光扰动，玩家可自行绕行/等待 | PARTIAL；ARI 全称与可运行触发无法回答 | **RUNTIME / LIVE BLOCKED**：事故事实、Room Light Lease、SCP-079 仲裁、scope 测试未完成 |
| `FOUNDATION_ETA10_VISUAL` | 将 096 与 173 拆成互斥、依赖原版机制的响应分支 | PARTIAL；分支流程清楚，独立使命仍需验证 | **DRAFT / REWORK**：没有视觉免疫/特殊伤害；陌生玩家与当前服 LOS 未测 |
| `FOUNDATION_DELTA5_SWEEP` | 把 Sweep 重概念为截断一项已开始的敌对 GOI 回收行动 | PARTIAL；Provider 来源问 FAIL | **RECONCEPT REQUIRED / DESIGN BLOCKED**：当前没有可观察的 rival intent、目标 custody 与 receiver 事实 |

这些判断描述 v2 文档，不更改 Phase 7 正式卡 Verdict，不授予 `GAMEPLAY COMPLETE`、`DESIGN REVIEWED`、`RUNTIME SPEC READY` 或 `PRODUCTION READY`。

## 2. 横向对照：使命差异与共用部分

| 维度 | Alpha-4 Courier | ARI Lights | Eta-10 Visual | Delta-5 Sweep 候选 |
|---|---|---|---|---|
| 部署理由 | 已进入运输链的异常货物需要追踪与交接；不能仅因有物品就派遣 | 有事实支持的一次设施局部照明事故 | 单一 096 或 173 视觉机制需要专业观察流程 | 对手已启动可验证的目标回收，需要被抢先打断 |
| 独立使命 | 恢复载荷物流 custody chain | 改变局部可视性并保留路线选择，无派遣单位 | 按真实威胁管理观察/视线；不泛化为清敌 | 让敌对 GOI 既有回收交接失去先手 |
| 玩家行为 | 依据 last-known 跟踪一件具体物品、拦截并交给授权 receiver | 看到区域变暗后自行通行、绕路、等候 | 096 避免非计划 provocation；173 轮换保持真实视线 | 抢先取得未持有目标，或跟随/截断真实持有者 |
| 目标对象 | 有运输 provenance 的原生 Pickup | 一项精确 Room light resource | 当前活跃的一个原版 SCP 角色 | 对手正在回收的同一原生目标物 |
| 信息流 | 来源 Provider、持有状态、报告时间、receiver | 房间内真实灯光状态；可选局部提示 | 原版视听线索、分支简报、队友口头报告 | 对手 intent/阶段、目标 custody、时间戳与 handoff |
| 反制 | 携带者改路、争夺、抢拾、通道交战 | 玩家选路线；079 保留控制优先权 | SCP 原生机制、门/队形与观察员受压 | rival 改路、转手、护送或先交接 |
| 成功影响 | 同一载荷 custody 交给授权接收人 | 本实例灯光扰动在 lease 内自然到期 | 目标 SCP 原版角色被重新收容 | Foundation receiver 先于 rival 取得 custody |
| 可共享 Framework | 目标 identity、drop/recover/handoff、custody/outcome | Event 生命周期、Room resource lease、自然 expiry | participant lifecycle、brief / HUD owner | 可与 Alpha-4 共用 custody API，但不共用任务资格/结果 |
| 复杂度 / 技术可行性 | 高；事实和 Pickup tracking 均未实现 | 中；没有 Light lease / 079 arbitration | 中；分支 Provider、participant、presentation 待接线 | 高；额外依赖 rival intent 与 handoff 事实 |

### 玩法重叠检查

- 四项没有都变成“刷新 → 搜索 → 交互 → 守点 → 撤离”。ARI 不刷玩家也没有交互点；Eta-10 围绕原版观察/通行和 SCP 结果；Alpha-4 与 Delta-5 不设搜房池、静态守点或全员撤离。
- Alpha-4 与 Delta-5 **确实共享物品转移动作外壳**，并应共享身份、掉落、恢复与交接基础设施。差别只能由可验证事实与结果建立：Alpha-4 追踪异常物流来源与接收链；Delta-5 只在 rival recovery 已发生时争先截断其交接。若两张最后都只剩“拿物品送地表”，身份仍然不成立。
- E11 的首要动作是加入现场 Foundation 战斗；Beta-7 必须找到一项真实有效环境危害并执行精确 Cleanse。Eta-10 不能变成另一张“更强的 E11”，Alpha-4 / Delta-5 也不能以物流词汇替代实际目标 Provider；ARI 不强制全设施参与。
- 共用 spawn、participant、HUD、M05 lifecycle 或 custody API 只表示实现复用，不能自动合并 Event ID 或把一次框架交互当作不同使命证据。

### 与 E11 / Beta-7 的维度对照

| 维度 | E11 / Beta-7 基线 | Alpha-4 | ARI Lights | Eta-10 | Delta-5 候选 |
|---|---|---|---|---|---|
| 部署理由 | E11：有限现场直接威胁；Beta-7：BIO 条件与同轮有效环境危害同时成立 | 有来源的异常运输链需恢复 custody | 有真实、获准的局部照明事故事实 | 单一活跃 SCP 的观察规则构成风险 | Rival GOI 已开始可验证的回收行动 |
| 独立使命 | E11 加入原版战斗；Beta-7 对精确环境 effect Cleanse | 追踪来源与合法收货链 | 玩家无需成为参与者，处理可视性变化 | 管理具体 096/173 观察流程 | 截断对手的既有目标 handoff |
| 玩家行为 | E11 观察并加入战斗；Beta-7 确认房间并尝试精确 Cleanse | 识别一件载荷、沿报告追踪、物理交接 | 绕行、用已有照明、等待自然到期 | 096 分支减少意外触发；173 分支接力保持真实视线 | 抢先拾取或沿真实对手路线拦截 |
| 目标对象 | 局部真实威胁 vs 可清除 WorldEffect | Provenance 明确的原生 Pickup | Room light resource | 一个真实 SCP 角色与其原版视觉状态 | 有真实 rival intent 的同一 Pickup |
| 信息流 | 现场观察/队友报告 vs hazard room/time/cue Provider | 载荷身份、custody、last-known、receiver Provider | 房间灯光直接变化；可选局部提示 | 角色分支、原版视听 cue 与口头报告 | 对手行动、目标 custody、交接时间 Provider |
| 反制 | E11 为自然敌对战斗；Beta-7 可占房、封路、中断 Cleanse | 持有者改路、抢拾、阻挡 receiver | 玩家路线选择；079 对自身灯光资源保留控制 | SCP 原生视线/攻击、门与队形改变 | 对手改路、转手、护送、先交接 |
| 世界结果 | E11 不需事件级胜利；Beta-7 改变精确 effect 状态 | 指定物件 custody 改变 | 局部灯光 lease 自然释放 | 原版目标 SCP 不再活跃 | rival transfer 被抢先改变 |
| 共用 Framework | E11/Beta-7 共享 participant、提示与生命周期；不共用任务 | 可共享 Alpha-4/Delta-5 custody 基建 | 可与 Blackout 共用 Light lease/lifecycle | 可共享 MTF spawn/HUD，但分支不合并 | 可共享 custody 基建，不共用 Alpha-4 任务资格 |
| 复杂度 | E11 低；Beta-7 中高且依赖效期/精确 Cleanse | 高，目标/provider/receiver 缺失 | 中，灯光 owner/079/地图验证缺失 | 中，分支本身较小，LOS 与参与者待测 | 高，rival intent/目标/handoff 同时缺失 |
| 技术可行性 | E11 participant/reporting 未就绪；Beta-7 Cleanse 目标接口不够精确 | 当前不具备可靠 item custody | 当前无 Event Light Lease/079 arbitration | 角色事实有来源；Event Branch、HUD、Outcome 尚未接线 | 当前无 Rival Recovery Provider 或 Pickup Ownership |

对照结果：Eta-10 的玩家动词与目标明显不同于 E11/Beta-7，但独立单位价值仍需验证；ARI 不复制 E11/Beta-7 的派遣/清理流程。Alpha-4 和 Delta-5 与 Beta-7 都可能共享 Runtime 生命周期，却不共享目标对象或使命。两张物流卡是否能在读者眼中保持差别，取决于未来真实 Provider 是否提供所需的不同来源事实。

## 3. 需要负责人批准的选择

| 事项 | 本稿建议 | 未获批准时的处理 |
|---|---|---|
| ARI 全称、AR-500 协议及“安全系统”是否属于项目设定 | 当前只保留正式卡中的 ARI / AR-500 字样，不扩写含义 | 名称待定；不得将 ARI 写成已证实原版实体 |
| ARI 的合法触发事实、作用房间、079 同资源优先级与自然 expiry | 只允许一个经过地图核验的精确 Room；提案让原版 079 保留优先权，ARI 冲突时让出；不设全局熄灯 fallback，不碰 Generator | 没有事故 Provider、局部 Light Lease 或负责人批准的 079 仲裁则保持 Blocked |
| Alpha-4 的本回合载荷、运输 provenance 与 receiver | 要求既有物件、当前 round source/custody 和现实授权接收方三者齐备 | 没有 provider/receiver 就不部署，不创建包裹 |
| Alpha-4 对手身份和可恢复/失物语义 | 只依据同一载荷的真实持有人/已证明争夺，未知就不给敌意权限 | 不从 GOI 标签推出目标意图 |
| Eta-10 的目标分支 | 一次事件只选一个真实活跃 SCP；两者都在场时必须显式选主目标 | 无法选择则不启动；不写 AnyOf 为 M05 Crisis AND |
| SCP-1344 在 Eta-10 中的用途 | 不强制发放；仅把 173 分支自愿侦察列为需目标服验证的 Project Adaptation | 未验证盲效、生成和观察交互前不依赖此道具 |
| Delta-5 标题、使命与继续独立成卡的门槛 | 把 `Sweep` 重新评为“对手回收拦截”；必须证明 rival intent 与目标 custody | 缺少 Provider 或最终只是普通运输时维持 `RECONCEPT REQUIRED` |
| 四张卡的 M05 Source/Category/ResponseLevel、人口档、Spawn、装备、Priority/Weight | 本轮不冻结这些字段；沿用正式卡只作历史参考 | 分别按正式准入流程另审，不从草稿自动继承或启用 |

## 4. Runtime 与 Live 缺口

| 缺口 | 涉及事件 | 需完成的独立工作 |
|---|---|---|
| 同轮任务事实 Provider、owner、expiry、Candidate/Start/Commit 重验证 | Alpha-4、Delta-5、ARI、Eta-10 | 先由负责人定义事实语义/生产者，再接入 M05；不由 Pack 重算 D-LRC、Crisis、FDI 或 Population |
| Event Pickup identity / custody / drop / recovery / handoff 原子观察 | Alpha-4、Delta-5 | 确认 native API 与藏匿/离场/死亡行为，按实体身份处理；当前无通用 Pickup Ownership |
| Room Light Lease、与 SCP-079 原生门灯的仲裁、安全恢复 | ARI | active 079 / no 079、每张地图的可视性与出口验证；不通过时拒绝应用 |
| ParticipantLease、角色、M02 Primary Wave 与 Round End 边界 | Alpha-4、Eta-10、Delta-5 | 不抢占或改写原版玩家选波、Token、Timer、Wave 与 Winner；死亡/断线/身份转换需一致处理 |
| Event-owned Shared HUD / 简报 / 局部提示与 cleanup | 全部 | 实现前确认 audience、过期信息、source owner 和回合清理；失败要安全降级 |
| 096/173 实际视线与网络延迟、1344 可用性/盲效 | Eta-10 | 对目标 server build 进行分支走测；仅官方 Wiki 与仓库源码不能替代服内行为证据 |
| 熟悉/不熟悉玩家阅读、交战和旁观体验 | 全部 | 盲读/玩家试玩与实服观察尚未进行；本轮表格是作者自检，不是用户研究 |
| M05 System profile slot/concurrency、时长和资源优先级 | ARI | DD-05 仅确认 M05 lifecycle / Gameplay Profile 边界；slot、并发和期限仍需单独决定 |

## 5. 十问验收结果摘要

四份单卡分别记录同一组十问，状态只表示文档是否写出可评审的答案。

| Event ID | PASS | PARTIAL | FAIL | 审核结论 |
|---|---:|---:|---:|---|
| Alpha-4 | 4 | 5 | 1 | 目标识别/交接未成立；设计阻塞 |
| ARI Lights | 5 | 4 | 1 | 选择流程可描述，触发/写入权阻塞 |
| Eta-10 | 7 | 3 | 0 | 分支可复述，独立身份与 Runtime 未通过 |
| Delta-5 | 3 | 6 | 1 | 对手信息来源失败；需重概念与 Provider |

上述统计是作者对十个文档问题逐项归纳。它不是测试结果、玩家偏好或通过生产 Gate 的证明。正式文件不更新 47 张卡或 MISSION_IDENTITY 评分；Wave 2B 和生产实现未开始。
