# FOUNDATION_BETA7_BIO — 环境危害现场处置

**Draft status：MISSION VIABILITY BLOCKED（Gameplay proposal only）· NOT APPROVED · NOT RUNTIME READY · NOT PRODUCTION READY**
**Content Treatment：REWORK（proposal）** · **Framework Strategy：SHARED（WorldEffect / participant / HUD primitives）** · **Deployment Frequency：SPECIALIST（proposal; Director eligibility pending）**

本稿重构正式卡的玩法方向，尚未替换 EVENT_DESIGN 中的 47 张卡。本文把候选玩家操作写到可评审的程度，但完整 Beta-7 响应当前为 **MISSION VIABILITY BLOCKED**：没有到场时间样本、可靠目标呈现、可用的事件玩家输入，也没有安全的逐实例 Cleanse 契约。完整任务只在真实、仍有效、可处理且能够被玩家识别的环境危害存在时成立。049 或 049-2 的数量、M04 BIO Crisis 和环境危害实例是不同事实。

## 1. 设计摘要

### Event Overview / Situation

SCP-049 能在房间建立由 M07 表示的、带有 Biohazard、Contamination 和 Cleanseable 标签的 WorldEffect。该效果会影响房间中的符合条件的人类角色；它不是 SCP:SL 原生的房间污染，也不是由 049-2 数量推算出来的污染。效果可能在响应队伍到场前自行到期。

本事件要解决的是一个仍然存在的局部环境危害实例。若当前只有活动的 SCP-049 / 049-2，而没有满足资格条件的 Environmental Hazard，Beta-7 完整净化任务不成立；原版战斗照常继续，不为 Beta-7 另造污染。

**SOURCE FACT：**当前唯一已登记的污染 producer 是 SCP-049 的 M07 能力。污染是 room-scoped；当前配置默认持续 45 秒，但可配置，具体服务器值与真实到场窗口未验证。[SL-008, SL-009; RoleVariantConfig.cs](../../RoleVariants/RoleVariantConfig.cs)；[ScpAugmentationRuntimeService.cs](../../RoleVariants/Runtime/ScpAugmentationRuntimeService.cs)

### Deployment Reason / Why Beta-7

**SOURCE FACT：**Phase 4 使用的 Task Forces Hub 将 Beta-7 描述为收容极端生物、化学和放射危害并处理受影响区域的单位。该来源支持环境危害职责，不支持把 Beta-7 定义为 SCP-049 专队。[LORE-001; Beta-7 Research Dossier §3]

**DESIGN PROPOSAL：**Beta-7 的具体任务是确认并清除一处有效的房间危害效果。E11 可以压制人物威胁、继续普通设施响应，但不能用击杀或清扫代替环境效果的处置。

**Why not E11?**如果只有普通角色威胁，E11 或原版 Foundation 波次足以参战；Beta-7 的完整资格来自另一个需要专业处置的环境实例。

**Why not Nu-7 CBRN?**当前只讨论局部环境危害的识别与处置。DD-01 已暂停 Nu-7 CBRN 独立事件；它保留为 Nu-7 Mission Profile，不是可自动替换本任务的已实现单位配置。[DD-01]

### Mission Doctrine

- **Priority：**确认环境效果在当前房间仍有效、可处理，再决定是否进入和发起短处理动作。
- **Avoid：**把 049、049-2 或 BIO Crisis 单独当成污染证据；为满足事件资格延长、复制或转移 WorldEffect。
- **Escalate When：**效果仍有效但房间入口受真实敌对玩家压制；队伍可以争取短暂入口窗口，也可以中止本次处理。
- **Withdraw When：**目标已自然到期、房间不可达、没有匹配效果或队伍无法继续。未解决不等于成功；人员仍按原版回合状态行动。

## 2. Mission 与资格边界

| 概念 | 本事件中的含义 | 不可替代的概念 |
|---|---|---|
| M04 Crisis BIO | M04 对当前局势形成的生物危机事实 | 不证明某房间当前有可处理污染 |
| Role Threat | SCP-049、049-2 等实际角色及其原版威胁 | 不表示环境危害仍 active |
| Environmental Hazard | 当前 RoundId、具体房间内仍 active、包含本任务所需标签且 IsCleanseable 的 WorldEffect 实例 | 不由角色数量或事件需要推断 |
| Mission Eligibility | 该事件自己的声明式资格：Crisis condition AND 本任务所需事实 | 不由 Event Pack 重算 M04 Crisis，也不等同 RequiredCrisisTags |

**资格提案：**完整 Beta-7 任务要求 M04 BIO 条件和至少一个独立有效 Environmental Hazard 事实同时成立；危害需在启动/提交阶段重新确认。该表述落实 DD-04 的声明式方向，但不是 M05 已有表达能力。

该资格仅是本卡的设计提案，不是全项目 BIO 事件的统一规则。其他 BIO 事件必须各自声明所需的 Crisis condition 与 mission facts，不得机械套用 Beta-7 的环境危害门槛。

若只有大量 049-2、没有污染效果，则不派遣完整 Beta-7 污染任务。若污染已自然结束，不能把到场或结束事件记录成 Cleanse 成功。该事件不提供“低配 Beta-7 清扫僵尸”的后备分支。

### Mission Fact 的三次验证

| 阶段 | 必须重新验证的事实 | 无效时处理 |
|---|---|---|
| Candidate / 选择 | 同一 `RoundId` 下 M04 BIO 条件成立，且至少一个目标 WorldEffect 实例 active、未过期、完整具备所需 tags、可净化；Presentation 与参与者来源也有可用契约。不得从 049/049-2 数量反推效果。 | 不把完整 Beta-7 放进候选；普通角色威胁交由原版响应。 |
| 部署确认 / Start | 重读 M04 与目标实例；检查剩余有效窗口、房间仍可定位、目标仍可净化，并确认出生/参加者方案。不能复用候选阶段的快照。 | 拒绝 Start，清理自己的短期 reservation；不得续期/复制污染。 |
| 玩家实际出生 / Commit | 在角色交给玩家前最后一次核对同轮、同一目标准确实例仍 active，出生后能给玩家可辨认的范围提示，且剩余预算仍足以完成到场与操作。 | 不生成或不保留 Beta-7 参与者；失败回滚 Event-owned reservation/提示，原版 M02 波次与 Round 状态不变。 |

上述 Candidate/Start/Commit fact snapshot、原子重新验证和失败回滚 contract 均 **PENDING**。当前 M05 `EventDefinition` 只有声明式 `RequiredCrisisTags`，`DirectorContext` 不含 WorldEffect facts；不得由 Event Pack 重算上游 Crisis 或以旧快照冒充当前事实。

### 到场可行性时间预算

设 `t` 为各阶段本次验证时刻，`T_expiry` 为该具体 WorldEffect 的到期时刻：

```text
T_remaining(t) = T_expiry - t
T_required(t) = T_deploy + T_spawn_transition + T_travel + T_interact + T_safety_margin
只在 T_remaining(t) >= T_required(t) 时保留完整任务候选；每个阶段都用剩余阶段重新计算。
```

`T_deploy` 是 Start 决策与出生提交前的耗时，`T_spawn_transition` 是实际角色/地图过渡时间，`T_travel` 是该地图与出生点到目标房间的实走时间，`T_interact` 是抵达房间后识别 cue、进入经验证的操作范围、tap 与服务器提交所需时间，`T_safety_margin` 覆盖配置/网络/战斗中断与测量波动。每项需按当前服务器配置、地图、人口、延迟和未来实服观察获得；本文不给任何未经测量的秒数，也不把默认时长当成保证。

当前 M07 默认污染时长为可配置的 45 秒，且 WorldEffect 可在 Beta-7 到场前已消耗一部分生命周期。现在没有上述分布和时间测量，也没有操作入口，因此无法证明 `T_remaining >= T_required`；本稿结论从泛称 **MISSION VIABILITY RISK** 收紧为 **MISSION VIABILITY BLOCKED**。不通过延长 M07 时长、在 Start 重置 expiry、生成第二种污染或给同一任务复制目标来绕过。

| 失效时点 | 任务处理 | Objective / WorldEffect |
|---|---|---|
| 已消失后才准备选择 | 不选择完整 Beta-7 净化事件。 | 自然到期不是 Cleanse；效果保持其真实到期结果。 |
| 部署确认期间消失 | Start 重验证失败，取消部署。若 reservation 已存在，只释放 Event 自有 reservation。 | 不生成目标、不报成功。 |
| 玩家出生/提交期间消失 | Commit 再检查失败；不得留下一个已无目标的完整任务参与者。 | Event 记为 Aborted/Expired（依失效时点契约），Objective 未成功。 |
| 玩家赶路途中消失 | 立即撤下目标提示并结束该目标为 Expired/No Target；玩家沿原版状态继续回合。 | 不追逐旧房间，不延时或重建效果。 |
| 交互请求到达时已消失 | 服务拒绝目标请求；显示“目标已自然消退/当前不存在”，结果不是净化成功。 | 无效果可清除，不增加成功计数。 |
| 到场窗口普遍不足 | 保留 `MISSION VIABILITY BLOCKED`；没有有效输入/时间数据前不注册完整 Beta-7 候选。 | 不以高失败率、免费续时或另造危害换取形式上的可启动。 |

## 3. Brief 与 Information Flow

### Player Brief 示例

> **报告：发现一处房间级生物环境效果。目标只在本轮、报告房间和有效期内成立；到场后仍须看到本地危害提示才能尝试处理。049 / 049-2 是另外的角色威胁。提示缺失、效果已消失或房间不可达时，停止净化并按现场情况继续原版战斗。**

这段 Brief 只有在未来 Mission Fact Provider 提供同轮目标实例、房间映射、ObservedAt 与 Expiry 后才可发送；目前 Provider 与玩家提示都未实现，不能拿这段文字伪装成当前生产报告。它不公开 SCP-049 精确位置，也不能单独证明目标到场后仍 active。

| 时点 | 玩家知道 | 玩家不知道 | 信息来源 / 设计状态 |
|---|---|---|---|
| 刷新/出生 | 自己承担环境危害响应；仅当结构化报告有效时显示目标房间与“报告时间”。 | 049/049-2 位置；出生后危害仍否 active；目标入口是否安全。 | Brief 需要 EventInstance、同轮 Mission Fact 和上游来源；当前缺 Provider/ParticipantLease。 |
| 靠近目标 | 真实门、走廊、当前敌我与队友报告；房间报告是 last-known。 | 目标是否自然消失、清除是否仍安全。 | 原版现场观察；报告时间需可读；不显示 SCP 雷达。 |
| 到达房间 | 若 future Presentation 可用，应显示局部房间范围、危害标签/可处理状态与交互提示，不显示源头玩家坐标。 | 目标具体效果实例 ID、其他同房间效果及 producer 私有数据。 | 玩家只看简洁描述；服务端以精确实例 ID 绑定。M07 RoomVisualLease 可能关闭/申请失败且当前没有可靠 cue，故此状态 Pending。 |
| 输入前/结果后 | 一次输入可获得“已净化”“已自然消退/目标不存在”或“暂不可处理”的不同反馈。 | 不应把自然到期或其他玩家先完成显示为自己成功。 | 未来 Event action 与 M07 逐实例结果桥接；当前无玩家输入/结果 adapter。 |

如果没有可靠本地提示与清晰失效反馈，玩家无法辨认目标就不得收到 Cleanse 动作或完整派遣。不得用只有服务器看得到的 WorldEffect、房间号/标签数值，或失败后才出现的提示让玩家猜目标。提示只能由 Event 自己的 HUD/world cue owner 撤下。

## 4. Gameplay Walkthrough

以下为玩家操作提案，不是已有输入或提示功能。时间预算使用上节变量；当前到场可行性状态保持 **MISSION VIABILITY BLOCKED**。

### Deployment → First Minute — 先核实目标，再看真实路线

1. Candidate/Start/Commit 每阶段都按上一节重验 Crisis 与同一 WorldEffect 事实。任一阶段没有够用的剩余窗口，则不派遣/撤销提交，不刷新 Effect expiry。
2. 玩家出生后收到带报告房间和观察时间的短提示（仅在未来 Provider 可供给时）。出生点和房间间路线仍按目标服务器逐图核对；不预设必定安全或可及时到达。
3. 玩家通过原生门、走廊和现场敌情接近目标。目标房间信息是 last-known，不代表到场时仍 active。049、049-2 坐标不随危害报告发送。
4. 到达房间外后先看本地明确的可处理提示；无提示、提示过期、房间不匹配或有实战封锁时，不发起净化。队伍可先处理真实角色威胁、换可走路线或放弃。

### Cleanse 玩家操作 — 一次本地、原子提交

这是候选的完整玩家动作契约。它使用原生 Interact 输入作为入口，但因 WorldEffect 没有对应的 SCP:SL 原生门/物件，需要插件拦截本事件输入并调用服务器效果服务；这个输入钩子和玩家 presentation 都尚未实现或验证。**操作是一次 tap，不是读条，也不要求站着等进度。**

该动作没有玩家可见的持续工作时长：按键发出一次服务器请求，服务端立即验证并返回结果；不存在需填写的进度条秒数。`T_interact` 仍需实测从 cue 可识别到服务端结果反馈的端到端延迟/接近耗时，不能用“瞬时”假设把它从任务预算中删掉。

| 步骤 | 触发 → 行动 → 目标/范围 | 资格与中断 | 玩家反馈 / 结果 |
|---|---|---|---|
| 1. 识别 | 玩家看到只在目标房间本地显示的清晰危害提示；提示说明房间、可处理状态和报告时间，不显示源头玩家/精确坐标。 | 提示必须对应当前 `RoundId + EventInstanceId + EffectInstanceId`；目标变化或 expiry 后立即失效。当前 RoomVisualLease 可能不可用，不能当作可靠提示。 | 若本地 cue 未就绪，则不显示操作提示、不允许启动完整任务。 |
| 2. 选择操作员 | 当前 Beta-7 EventInstance 中一个存活、已提交、身份/资格仍有效的参与者靠近该提示。 | 只允许当前实例参与者；同一 RoundId、同一 room scope、目标仍 active/cleanseable、在服务端验证范围内。具体距离/视线规则只能在支持的输入 API 核实后冻结。 | 队友可口头协助或守门，但不需要固定岗位/职业。 |
| 3. 发起 | 操作员在受影响房间内对本地提示按一次原生 Interact 键。 | 服务端收到请求时重新验证参与者身份、RoundId、EventInstanceId、RoomId、完整所需 tags、目标 expiry、IsActive/IsCleanseable 与输入范围；任一不符直接拒绝。 | 尚无已有客户端/服务器动作；候选需要一条 Event-owned input adapter，不能调用命令或假想终端。 |
| 4. 战术接触 | 操作员可进入、退出、移动、开原版门、战斗；队友可观察入口与交火。没有读条期间。 | 房间被敌方占据可阻止接近/按键；玩家死亡、断线、离开房间或在服务端提交前失去参与资格，拒绝请求。由于动作原子提交，成功后受伤不回滚已清效果。 | 敌人用封门、占房、攻击操作员、迫使撤退来阻止。不会因遭攻击套用当前不存在的额外 channel 中断规则。 |
| 5. 唯一提交 | 服务器针对一个精确目标 EffectInstance 执行一次原子 consume/cleanse；同房间的其它 Effect 不在本次范围。 | 多人同时按时只允许第一笔有效提交成功。后续请求返回目标已解决/无匹配；重复按键不能清除下一种效果。要求未来服务端串行化/compare-and-remove 合约。 | 当前 `TryCleanse(CleanseRequest)` 按 room + allowed tag 任意交集匹配，可能清除多个效果，且无精确实例/事件 owner 字段；它不能单独实现此步骤。 |
| 6. 结果 | 仅在本目标实例由本次请求真实从 active 变为已清除时结算 Success。 | 自然 expiry、RoundId 不符、目标不 cleanseable、角色资格失效、实例已被队友清除或服务失败都不得映射成 Success。 | 成功提示“本房间目标效果已清除”；自然到期提示“目标自然消退/已不存在”；服务失败提示“未解决/撤离”，不能混成一句“净化完成”。 |

**为何不用原生 Door/道具交互：**效果实例没有可操作的原生世界物件；虚构仪器/任务道具会引入新的玩法对象，且当前没有可复用的客户端入口。候选只复用原生 Interact 输入，目标识别与安全提交仍需插件支持。若服务器 API 不支持稳定识别该输入/局部 cue，则该候选操作维持 blocked，不改成盲按或站桩。

### Result 与继续战斗

- **Objective Success：**精确、仍有效的目标 EffectInstance 被一次授权 Cleanse 实际移除。其 `IsActive`/查询状态随 WorldEffect 服务变化；049/049-2、M04 Episode、门、玩家伤亡均不随之改变。
- **Objective Failure / No Target：**目标自然消失、实例不匹配或服务拒绝都不是净化成功。目标自然消退记录 Expired/No Target；战斗失败、队员撤出或总窗口不足记录 Unresolved/Aborted，Effect 按自己的剩余生命周期运行。
- **后续参与者行动：**事件目标结束后，存活队员继续普通 Foundation 战斗；不强制退回 Spectator、不移除角色、不清除其装备，也不因残存 049/049-2 扣留玩家。
- **真实状态保留：**Event 只释放自己的 Brief/操作提示/实例 reservation；不清除别的 owner 的效果，不复活玩家、不恢复已发生的战斗状态、不重置 expiry。

结果规则严格依 DD-06；Cleanse 成功只改变其目标房间 WorldEffect，不直接决定 Vanilla Winner 或 Round End。[APPROVED PROJECT DECISION：DD-06]

## 5. 分支与反制

| 当前局势 | Beta-7 的处理 |
|---|---|
| 049 存活，目标效果仍 active | 角色威胁和环境效果并行存在。队伍判断能否取得短处理窗口；049 可继续原版行动，Event 不追踪其位置。 |
| 049 已死亡，效果仍 active | 仍可执行环境任务；Effect 生命周期不由“049 已死”推断。 |
| 049-2 活跃且目标效果仍 active | 049-2 是原版威胁，可攻击操作员或封住房间入口；可以先交战、换路、放弃。数量本身不增加目标。 |
| 049-2 数量很多但没有有效效果 | 不满足完整事件资格；按普通角色威胁处理，不创建 Cleanse 目标。 |
| 危害已在选择前自然结束 | 不选择完整事件；不给玩家 Beta-7 净化任务。 |
| 危害在部署、出生、赶路或交互到达前自然结束 | 相应阶段重验证失败或把目标记为 Expired/No Target；不报告成功、不续时、不生成替代目标。玩家继续原版战斗。 |
| 危害在交互提交期间自然结束 | 服务端提交前必须核对 active/expiry；到期优先则拒绝请求。若 Cleanse 原子提交先成功，则只清除该 EffectInstance。序列化/竞态顺序需 Runtime 合约实现。 |
| 操作员死亡、断线、离开房间或身份变化 | 服务端提交前失去存活/参与者/范围资格即拒绝本次请求并清理该玩家自己的 pending input。其他已提交队员可在目标仍有效、窗口预算够用时接替；当前没有 reservation/接替契约。 |
| 全队死亡、断线或退出参与者资格 | Event 记 Unresolved/Aborted，释放 Event-owned Brief/reservation；WorldEffect 仍按原 expiry 运行，M02/原版不获额外复活或重试。 |
| 房间暂时不可达或被敌方控制 | 选择另一条真实可走路径、等战术窗口或放弃；不得传送、改门或把任务永久挂起。 |
| 处理成功但仍有 049 / 049-2 | 环境目标完成，角色威胁继续存在；成员回到本地/原版战斗或按原版状态行动。 |
| 处理提示不可见 | 玩家无法可靠识别目标时，不允许设计靠猜测完成；标记 Presentation blocker 并停止该次交互。 |

**非击杀反制：**敌方占据入口、迫使换道或抢占短暂处理窗口；049-2 可直接威胁操作员。它们不需要夺走虚构任务物。Beta-7 可因现场压力放弃，环境效果仍按自身生命周期继续。
**Escalation：**只来自尚存的真实角色威胁和活动环境效果；不自动扩散、不增生污染、不生成第二目标。
**Anti-Stall：**目标自然到期、不可达或失去可处理状态时，任务以未解决/过期结束；不无限等最后一个僵尸、不自动成功、不延长效果、不强迫全员留在房间。

## 6. Outcome、参与者与回合状态

| 状态轴 | 本事件语义 |
|---|---|
| Objective Success / Failure | 成功仅为有效 Cleanse 实际移除本任务允许的环境效果；自然过期、目标丢失、失败请求均非成功。 |
| Event Completed / Aborted / Expired | 成功 Cleanse 后事件目标 Completed；Candidate/Start/出生重验失败为 Aborted/Expired；到场不可达、队员全灭或服务失败为 Unresolved/Aborted。上述状态只影响 EventInstance，具体枚举/时间仍需 lifecycle contract。 |
| Participant Survival / Withdrawal | 死亡、断线、离开参与者身份或转角色时，本次尚未提交的输入取消；存活队员可在重验有效后接手。Event Completed 不自动清除参与者/装备、不替换阵营、不强制退出原版回合。 |
| Vanilla Round Victory / Round End | 不指定赢家、不阻止或强制触发 Round End；M02 的 wave time、Influence、Respawn Token、玩家选择及选人均保持原版。原版结果继续读取真实玩家/游戏状态。[APPROVED PROJECT DECISION：DD-06] |
| Temporary Resource Release | 仅清理同一 `RoundId + EventInstanceId + owner` 的提示、输入挂起态及未来 reservation；M02 reservation 接口未实现前不能先自行锁玩家。 |
| Mission Fact / Target Loss | 派遣前的 M04 BIO 与 hazard facts 在 Candidate、Start、Commit 重验；Commit 后本地动作继续要求同一 hazard instance active。事实撤销/目标消失不回滚已发生 Cleanse/伤亡，不会自动创建另一个任务。 |

**World Impact：**成功改变一个真实 M07 房间效果的活动状态；这不是改变 SCP-049、049-2、房门或原版胜负。失败不恢复已发生的真实游戏事实。
**Spectator Value：**只从经批准且不会侵占 M02 Primary Wave 的参与者来源选择专业响应人员；死亡后如何回归普通 Spectator 依赖尚未实现的 ParticipantLease。

**原版 Primary Wave 分支：**新 M02 Wave 照原生时序与选人进行；事件不得保留/抢占其候选 Spectator，也不延长其计时。若候选参与者发生竞争，Event reservation 失败并释放自身状态。Event 成功、自然失败或全队死亡都不增加/扣除 Wave 人数或 Respawn Token。

## 7. 身份、锚点与暂定评分

- **Primary Mission：**识别并处理一个现实存在、仍有效的房间环境危害实例。
- **Primary Gameplay Verb：**Cleanse。**Secondary Verbs：**Assess、Contain、Secure。
- **Signature Mechanic：**环境危害与角色威胁分线处置；不是个人技能或伤害 Buff。
- **Difference From Similar Events：**E11 清除其所选路线上的即时威胁并继续原版响应；Beta-7 只有在真实环境效果存在时才有专业任务。它不是“更强的 E11”，也不是“049 专队”。
- **SL Anchors：**NATIVE SL FACT：049、049-2、Room、Door、玩家战斗。CURRENT EE FACT：房间范围 WorldEffect、typed tags、expiry、Cleanse request/result。PLUGIN REQUIREMENT：让玩家发现/发起处理的可见提示和交互；没有把虚构装置当原版对象。
- **Lore Anchors：**Source-derived：Beta-7 的极端生物/化学/放射危害收容与受影响区域处理。[LORE-001] Project Adaptation：将危害响应压缩成一局中的房间级操作。当前没有新增事故或报告地点事实。

| 维度 | 暂定评分 | 边界 |
|---|---:|---|
| SL Fit | 4/5 | 原生角色和房间承载冲突；污染效果是插件扩展，玩家动作入口未实现。 |
| Lore Fit | 4/5 | 与已索引的 Beta-7 hazard remit 一致；不代表唯一 Canon 判决。 |
| Gameplay Value | 3/5 | 目标与反制清楚，但交互体验无玩家验证。 |
| Novelty | 3/5 | 局部 room effect 与角色威胁分线，尚无相似服务器实践证明其独特性。 |
| Mission Identity Strength | 4/5 | 只有环境危害事实成立时才有区别。 |
| SL Integration Strength | 2/5 | 依赖当前 M07 WorldEffect，但资格 Provider、玩家入口、cue 与逐实例 Cleanse 缺失；当前不可部署。 |

**Lore Confidence：MEDIUM；Research Confidence：LOW–MEDIUM。**沿用 Phase 4 研究，不代表新增研究、真人盲测或实服结果。[Beta-7 Research Dossier §§2–11; SL-003, SL-005, SL-008, SL-009, LORE-001, TECH-008, COMM-010]

## 8. Runtime Mapping

| 领域 | 当前真实能力 | 设计要求 / 缺口 |
|---|---|---|
| Event ID / Formal card | 正式 ID 为 FOUNDATION_BETA7_BIO；原卡本轮不变 | 保留 ID；本稿不冻结旧卡人口、Source、装备、阈值或 IsEnabled；不因 v2 内容注册完整任务 |
| Category / Source / Response Level | 当前 M05 有 Support/NonSupport、Foundation/Chaos/Goi/ProfessionalCrisisResponse/Internal 与 RequiredResponseLevel 等字段 | 本稿不提交新的 Director Header；正式 Source、Category、响应等级与 M05 eligibility 需后续逐项决定，不能由 Gameplay proposal 自动继承旧字段 |
| Crisis / Director | [EventDefinition.cs](../../Director/EventDefinition.cs) 声明 RequiredCrisisTags；[EventEligibilityService.cs](../../Director/EventEligibilityService.cs) 逐个检查 tag，因此当前是 AND；ProfessionalCrisisResponse 要求至少一个 Crisis tag | DD-04 允许把 Crisis Condition 与 mission facts 声明组合；M05 没有本任务 fact field/provider，不改现有 AND，也不由 Pack 重算 Crisis |
| Population / Participant Source | M05 有按人口档目标/最小人数定义；M02 拥有原版 Primary Wave 选择与时序 | 不冻结团队人数或是否使用 Spectator；Event participant 来源必须通过未来 ParticipantLease 与 M02 协调，不得调用 ForceWave 或占用正常 Primary Wave |
| Spawn / Loadout / Relation | 正式卡保留其旧配置；本轮不核定出生安全点、装备或关系变化 | 沿用什么既有配置需后续审计；本稿不发新武器、不设新 faction relation、不改角色权限 |
| Environmental Hazard | [IWorldEffectService.cs](../../RoleVariants/WorldEffects/IWorldEffectService.cs) 可查询当前轮次效果、房间、标签、IsActive/expiry，并有 TryCleanse | DirectorContext 无 WorldEffect facts；Event-facing fact/provider、Candidate/Start/Commit 重验证及分阶段预算 gate 缺失 |
| Tag / cleanse scope | SCP-049 当前效果带 Biohazard、Contamination、RoomPersistent、Scp049、Cleanseable；按房间唯一；默认时长配置 45s。[Scp049 effect registration](../../RoleVariants/Runtime/ScpAugmentationRuntimeService.cs) 中的 TryCleanse allowed tags 按相交匹配，可能清除房间内多个匹配效果 | eligibility 要求完整标签集合；清理范围、实例归属和未来多 producer 安全规则需设计 |
| Presentation | 当前可尝试 room visual lease；配置可关闭，获取失败时 gameplay effect 仍活动 | 对所有相关玩家可靠的目标提示、失败降级与“不可见则不启动”状态待定 |
| Player action | M07 有代码可调用的 [CleanseRequest](../../RoleVariants/WorldEffects/CleanseRequest.cs)、TryCleanse 与 [CleanseResult](../../RoleVariants/WorldEffects/CleanseResult.cs) | 没有 Beta-7 的玩家输入/提示/资格验证；本候选为一次原子 Interact tap，适配器、精确目标、owner 和反馈 contract 未实现 |
| Shared HUD / Resource Ownership | Shared HUD 与模块级 owner 能力有文档契约；Event Pack 适配尚无生产实现 | Brief 与局部提示须使用独立 owner/source；资源键绑定 RoundId/EventInstanceId；不得覆盖或清理其他模块的内容 |
| Outcome / Cleanup | M07 WorldEffect 有自身 owner 与 expiry；没有 Event Outcome adapter | Event 只清自己的临时提示/输入挂起态/reservation；不能误清其他 effect owner，不能回滚真实结果或影响原版胜负 |

### Runtime Blockers

1. M05 条件模型与 Environmental Hazard Fact Provider，以及 Candidate / Start / Commit 的一致、原子重验证和失败回滚。
2. Professional Crisis Response 的完整资格映射；不得把 BIO Crisis 自动等同于 hazard。
3. 真实到场/交互时间样本，以及每阶段检查 expiry 的 viability gate；当前 `MISSION VIABILITY BLOCKED`。
4. 玩家可读的 WorldEffect Presentation；视觉 lease 失败时必须安全取消派遣或交互。
5. Beta-7 Interact 输入、房间/距离规则及存活资格验证；当前 service 是程序接口，不是交互系统。
6. Cleanse 当前可能按 tag 交集清除同房间多个 effect；需要精确实例/owner 限制和多人原子仲裁。
7. ParticipantLease 与 M02 Primary Wave、死亡/断线/身份变化/失败恢复的生命周期。
8. Event-owned Shared HUD / outcome / cleanup contract。

## 9. Legacy Difference

| 正式旧卡 | v2 提案 | 未决边界 |
|---|---|---|
| 以 049-2 人数和 049 状态作为主要触发/胜利判断，并要求全图清除角色威胁。 | 完整资格改为独立有效环境危害；角色威胁单独记录；本地 Cleanse 成功不代表 049 收容或僵尸清零。 | Formal card 仍旧；没有迁移批准，也没有新增 Event registration。 |
| 提到 WorldEffect / Cleanse，但未说明玩家如何识别、操作、被中断。 | 用房间本地目标提示、存活参与者的一次 Interact、同房间目标复核和一次性结果反馈描述期望操作。 | 输入/cue/精确实例结果均属 Runtime proposal；未有生产交互 provider。 |
| 旧卡的固定时间/人数/Source 条件可被理解为完整资格。 | 45 秒仅是默认配置风险；写明剩余时长预算和选择、Start、出生重验证。 | 不改 M05、旧参数或污染时长；没有实服样本证明窗口够用，保持 Mission Viability Blocked。 |
| “清理成功”容易和原版胜负、事件失败、所有角色威胁混在一起。 | 依 DD-06 分开目标结果、事件生命周期、参与者状态、Vanilla outcome。 | 结果数据契约待 Runtime。 |

## 10. Design Change Log

| Change ID | Old Design | New Proposal | Reason | Evidence / Decision / Inference | Remaining Risk |
|---|---|---|---|---|---|
| B7-V2-01 | 049/049-2 角色数量可作为主要污染/成功事实 | 环境效果是独立任务对象；Role Threat 单独处理 | 原版角色状态与 M07 effect 是不同事实；LORE-001 支持危害而非 049 专队 | SL-008/009; LORE-001; DD-04 | 资格 Provider 不存在 |
| B7-V2-02 | 资格可能只看 BIO Crisis 或角色阈值 | 提案为 Crisis condition AND 当前有效、可处理 hazard facts | DD-04 批准声明式专业资格，不批准 Pack 重算 M04 | DD-04; EventDefinition.cs; EventEligibilityService.cs | M05 无附加 Fact 字段/Provider |
| B7-V2-03 | 净化流程没有具体玩家动作，长站点风险未处理 | 描述一次短、本地、可中止 Interact 动作；不新增物件 | COMM-010 对角色战斗评价分歧；Cleanse 无直接玩家/服务器验证 | Beta-7 Research Dossier Q2/Q3/Q6; TECH-008 只作不同技术先例 | 动作时间、可读性、反制均待测试 |
| B7-V2-04 | 净化与 049 收容、全图 049-2 清零可能合并 | 只在 Cleanse 实际移除允许效果时成功 | DD-06 与实际 CleanseResult 边界 | DD-06; WorldEffectService.cs | Outcome bridge 尚未实现 |
| B7-V2-05 | 污染表现/持续期可被假设足以支撑任务 | 默认 45 秒只作为 viability risk；视觉 lease 可能缺失 | 当前源码和配置；Phase 4 没到场时间样本 | RoleVariantConfig.cs; ScpAugmentationRuntimeService.cs; SL-003/005 | 目标服配置和实测数据未知 |
| B7-V2-06 | 资格只写成 BIO Crisis AND hazard，未指明事实快照何时过期 | 在 Candidate、Start、玩家出生 Commit 三个阶段重验同轮、同一 EffectInstance 与剩余窗口 | M05 当前没有 hazard fact provider；只在选择时看一次会让派遣依据失效 | DD-04; EventDefinition.cs; DirectorContext.cs; EVENT_PACK_DEVELOPMENT.md | Fact schema、Provider、原子 reservation 与失败回滚未实现 |
| B7-V2-07 | 45 秒只标成风险，缺少可判断的到场预算与中途到期处理 | 写出剩余时长与部署/出生/行走/操作/安全余量预算；逐阶段收紧核验；明确各失效时点 | 没有实服样本，不能给固定到场秒数或把默认值当保证 | 当前 M07 配置/expiry；Dossier Q2；DD-04/06 | 实测前保持 MISSION VIABILITY BLOCKED；不延长或另造危害 |
| B7-V2-08 | Interact/“可中止”描述模糊；当前 TryCleanse 可能清同房间多个效果 | 定义一次 tap、参与者/同轮/同房间验证、死亡/离开拒绝、首个提交仲裁与差异化结果反馈 | 目标必须可识别且清理范围最小；当前 API 无输入、精确实例目标或 Event owner | CleanseRequest.cs; CleanseResult.cs; IWorldEffectService.cs; WorldEffectService.cs; DD-06 | 需输入/cue adapter 与精确实例原子服务；未实现/实服验证前不能启用 |

## 11. 文档验收与研究映射

### Player Walkthrough Acceptance

以下是设计稿自检，不是真人测试结果。

| 问题 | 状态 | 稿内答案 |
|---|---|---|
| 为什么我会刷成 Beta-7？ | PARTIAL | 玩家理由写清为 M04 BIO AND 真实有效 hazard；M05 fact provider / Source / qualification 尚缺，因此不能实际据此部署。 |
| 我的角色是什么？ | PASS | 环境危害识别/处置响应员，不是 049 专队。 |
| 我现在要做什么？ | PASS（提案流程） | 找到本地房间提示，确认仍有效后，对该实例按一次 Interact；目标信息缺失则不净化、继续原版战斗。 |
| 我第一步去哪？ | PARTIAL | 只有有效结构化报告才能提供报告房间；Fact Provider 与安全出生/路线仍缺。 |
| 怎样知道具体目标在哪？ | PARTIAL | 设计写明 room-local cue、房间和报告时间；当前没有对玩家可靠的提示实现。 |
| 到达后具体怎么操作？ | PARTIAL | 已描述一次 tap、服务端资格重验、目标锁定、竞态与反馈；输入 adapter、有效范围和精确实例 service 未实现。 |
| 队友在做什么？ | PASS | 观察入口、报告敌情、掩护进入/退出；无固定岗位或长时间站点。 |
| 敌方怎么阻止？ | PASS | 049-2 冲击操作员，敌人占门/通道迫使改道或撤出。 |
| 中间变化怎么办？ | PASS（规则层） | 目标在选择、部署、出生、赶路或提交前消失就取消/过期；049 死亡不抹除仍 active 效果；角色威胁独立。 |
| 什么算完成，失败后如何？ | PASS（语义层） / PARTIAL（Runtime） | 只有精确效果实例真实 Cleanse 才成功；自然消失、服务拒绝或全队退出为未解决；结果 adapter 未实现。 |
| 当前生产服玩家现在能否照此操作？ | FAIL（当前能力） | 没有 Beta-7 玩家输入/cue、事实 Provider、ParticipantLease 或精确实例 Cleanse；本文不是已部署玩法。 |

**文档级总判定：PARTIAL；设计状态：MISSION VIABILITY BLOCKED。**第一次阅读者能复述候选动作和失败规则，但不能在当前 Runtime 真实执行，且没有证据证明剩余时间够完成。

### 设计质量检查

| 检查 | 状态 | 边界 |
|---|---|---|
| SL Fit | PASS（暂定 4/5） | 原生角色/房间承载；环境危害为 EE 插件扩展。 |
| Mission Identity | PASS（暂定 4/5） | 有实际 hazard 才与 E11 区别。 |
| Gameplay Value | PARTIAL（3/5） | 候选流程具体；是否可在短 hazard window 中到场/识别/处理尚无数据。 |
| Novelty | PARTIAL（3/5） | 有事实分离，不证明社区中独特。 |
| Counterplay | PASS | 存在非纯击杀的占路/窗口反制。 |
| World Impact | PASS（预期语义） | 候选只改变指定 effect；当前 TryCleanse 范围不够精确，生产行为不能视作已安全实现。 |
| Information Flow | PARTIAL | 需要稳定 presentation 与最后报告 Provider。 |
| Anti-Stall | PASS（设计层） | 到期、不可达或人员全灭时快速结束目标为未解决，不等人、不自动成功；实际 Event cleanup 尚未接线。 |
| Round Integration | PARTIAL | 遵守 DD-06；参与者与 M02 lifecycle 未接线。 |
| Research Integration | PASS | 使用 Phase 4 结论并显式保留低置信度缺口；未扩展研究。 |

### Research Integration

| Finding | Evidence | Design Response |
|---|---|---|
| 049/049-2 和污染效果不是同一事实；原版 049 玩法本身不定义房间 Cleanse | SL-008, SL-009; LORE-001 | 保留环境目标与角色威胁分线，不建 049 专队目标 |
| 45 秒是配置/机会风险，资料没有证明通常能及时到场 | SL-003, SL-005; Beta-7 Dossier Q2 | 不承诺窗口、不续时；测试不到则取消本任务 |
| Cleanse 体验和时长无直接玩家证据；长站点可能造成静态玩法 | COMM-010; Dossier Q3; TECH-008 仅为不同技术先例 | 只提出短且易中止动作；不冻结数值，不称已证明好玩 |
| 任务物/新感染条没有必要 | TECH-008 的限制及 Phase 4 结论 | 不新建 Infection meter、工具或污染对象 |
| M05 Crisis tag 不能替代 mission fact | DD-04; EventDefinition.cs; EventEligibilityService.cs | 把资格拆为声明式 Crisis AND facts，标 Runtime gap |

### Research Question → Design Response

| Phase 4 问题 | 状态 | 设计响应 |
|---|---|---|
| Q1：原版 049/049-2 与污染是否同一机制？ | ANSWERED | 不同；本稿保留事实分离。NO CHANGE。 |
| Q2：到场能否赶上效果窗口？ | BLOCKED | 已定义逐阶段时间预算和失效处理；缺配置/地图/玩家/延迟样本，不能证明窗口够用，保持 MISSION VIABILITY BLOCKED。 |
| Q3：短交互是否有趣且可反制？ | PARTIALLY ANSWERED | 操作写成一次原子 tap，敌方以占房/攻击/封路阻止；实际输入、cue、范围和读者/实服体验未验证。 |
| Q4：是否把 Beta-7 过度收窄为 049 单位？ | PARTIALLY ANSWERED | 不把 049 作为资格；污染/其他 CBRN provider 不在本稿假设。 |
| Q5：危害提示会不会泄露源头位置？ | PARTIALLY ANSWERED | 候选只提供房间和报告时间，不提供 049 精确位置；稳定 room-local cue 未实现。 |
| Q6：是否另建感染系统？ | PARTIALLY ANSWERED | 不另建；复用 M07 WorldEffect/Cleanse。 |
| Q7：是否要求清零全部 049-2？ | ANSWERED | 删除全图清零作为环境任务结果；残留威胁继续原版战斗。 |
| Q8：Beta-7 与 Nu-7 CBRN 的分界是否成立？ | PARTIALLY ANSWERED | 局部危害处置与设施级武装响应是设计意图；Nu-7 独立事件暂停，边界不是两张已批准事件。 |

**Research Gate：PARTIAL。**核心事实边界有来源，玩家提示、到场、交互与服务器实践仍有缺口。该状态沿用 Phase 4/5，不授予 Runtime 或生产准入。
**设计结论：MISSION VIABILITY BLOCKED。**Gameplay 操作提案比 Wave 1A 更具体，但当前到场预算无法验证，交互不能由当前 API 安全执行；不授予 GAMEPLAY COMPLETE、DESIGN REVIEWED、RUNTIME SPEC READY 或 PRODUCTION READY。

## 12. 未验证事项

- 目标服务器真实 M07 expiry 配置/分布、事件选择到出生、出生到房间、Interact 到提交的耗时分布与安全余量；当前默认 45 秒下无数据，故 **MISSION VIABILITY BLOCKED**。
- room-local cue 在客户端是否稳定可见、可辨认，失败时能否在派遣前阻止启动。
- M05 是否能在 Candidate、Start、Commit 用同一个 RoundId/EffectInstance 一致验证 Crisis 条件与 hazard facts，并失败回滚 Event reservation。
- 服务器是否能可靠识别原生 Interact tap，及其房间/距离/视线语义；如不能，候选需继续 blocked。
- Cleanse 是否可准确、原子地只处理 Beta-7 授权的一个 EffectInstance，而不误清同房间其他 owner 的效果。
- 两人/低人数队伍的路线、战斗压力、操作员死亡/断线/身份转换与接替处理。
- M02 Primary Wave 同时发生时，ParticipantLease 如何不影响 Wave 玩家选择/计时/Influence/Respawn Token。
- 陌生玩家是否理解“049-2 可继续存活，但环境目标已完成”。
- 所有评分都是基于有限 Phase 4 证据的设计判断；没有新增外部研究或实服验证。
