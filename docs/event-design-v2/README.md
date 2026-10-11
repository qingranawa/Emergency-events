# EVENT_DESIGN v2 — Wave 0 / Wave 1A / Wave 1B / Wave 2A / Wave 2B 草稿

**状态：DESIGN PROPOSAL · NOT APPROVED · NOT RUNTIME READY · NOT PRODUCTION READY**
**整理日期：2026-10-11**

本目录保存 Phase 9 Wave 0 / Wave 1A / Wave 1B / Wave 2A / Wave 2B 的独立 v2 设计草稿。Wave 2A 为 Alpha-4、ARI Lights、Eta-10 与 Delta-5 建立候选流程和单卡验收；Wave 2B 审查 Nu-7 Infantry、Alpha-1 Command、GOC Assessment、Chaos Sabotage Cell 与 Serpent’s Hand Rescue。草稿不改变正式事件卡、M05 注册定义、运行时接口或生产准入决定。

## 文档范围

| 文档 | 用途 | 本轮结论状态 |
|---|---|---|
| [FOUNDATION_E11_SWEEP](FOUNDATION_E11_SWEEP.md) | 建立 E11 的有限、低任务负担设施应急响应基线 | Content Treatment REWORK；文档候选完成两条局势 walkthrough；M05 部署事实、Runtime 与实服验证未通过 |
| [FOUNDATION_BETA7_BIO](FOUNDATION_BETA7_BIO.md) | 设计以真实环境危害为目标的专业响应流程 | Content Treatment REWORK；Gameplay proposal 细化；MISSION VIABILITY BLOCKED；Runtime 与实服验证未通过 |
| [FOUNDATION_QRT_REVIEW](FOUNDATION_QRT_REVIEW.md) | 归档 QRT 独立事件暂停决定，并保留身份/历史审查 | DD-07 已批准暂停独立事件设计；保留 Event ID；Response Profile 仅为未批准的未来候选 |
| [WAVE1B_REVIEW](WAVE1B_REVIEW.md) | Wave 1B 文档验收、剩余阻塞和 Wave 2 建议顺序 | 文档审查；非陌生玩家测试、实服结果或 Owner 批准 |
| [FOUNDATION_ALPHA4_COURIER](FOUNDATION_ALPHA4_COURIER.md) | 有来源的异常载荷 custody 与交接候选 | DESIGN BLOCKED；当前载荷、来源 Provider 与接收方未指定 |
| [SYSTEM_ARI_LIGHTS](SYSTEM_ARI_LIGHTS.md) | 有界局部灯光 incident 候选 | Runtime / Live Blocked；ARI 全称、触发事实、Light Lease 与 079 仲裁未定 |
| [FOUNDATION_ETA10_VISUAL](FOUNDATION_ETA10_VISUAL.md) | 单一 SCP-096 或 SCP-173 视觉响应分支 | 文档 PARTIAL / REWORK；身份与目标服验证未通过 |
| [FOUNDATION_DELTA5_SWEEP](FOUNDATION_DELTA5_SWEEP.md) | 截断敌对 GOI 真实回收过程的重概念候选 | RECONCEPT REQUIRED / DESIGN BLOCKED；rival intent 与 custody Provider 缺失 |
| [WAVE2A_REVIEW](WAVE2A_REVIEW.md) | Wave 2A 质量验收、横向对比、Owner 决策与缺口 | 文档审查；非 Owner Approval、真人试玩或实服结果 |
| [FOUNDATION_NU7_INFANTRY_ASSAULT](FOUNDATION_NU7_INFANTRY_ASSAULT.md) | Nu-7 Infantry 多区设施夺回候选 | DESIGN BLOCKED；同轮多区占据与通路失控事实未证 |
| [FOUNDATION_ALPHA1_COMMAND](FOUNDATION_ALPHA1_COMMAND.md) | Alpha-1 命令资产 custody 护送候选 | DESIGN BLOCKED；命令资产意义、实例身份与授权未批 |
| [GOI_GOC_ASSESSMENT](GOI_GOC_ASSESSMENT.md) | GOC 单目标现场威胁评估候选 | DESIGN BLOCKED；部署事实、报告接收方和决策影响缺失 |
| [GOI_CHAOS_SABOTAGE_CELL](GOI_CHAOS_SABOTAGE_CELL.md) | Chaos 单门通路破坏候选 | DESIGN BLOCKED；指定 Door、破坏目的与 Provider 未证 |
| [GOI_SERPENTS_HAND_RESCUE](GOI_SERPENTS_HAND_RESCUE.md) | Serpent’s Hand 自愿异常撤出重概念 | RECONCEPT REQUIRED / DESIGN BLOCKED；目标、同意和关系契约未证 |
| [WAVE2B_REVIEW](WAVE2B_REVIEW.md) | Wave 2B 文档验收、差异审查、Owner 决策与 Runtime 缺口 | 文档审查；非 Owner Approval、真人盲测或实服验证 |

横向差异、玩法模式矩阵与当前待批准问题见各卡后的 [Wave 1A 对照审查](#phase-9-wave-1a-对照审查)。

## Phase 9 Wave 1B 状态

- **E11：**第一行动是按现场观察加入当前 Foundation 战斗；没有可选协助目标也可正常继续。M05 的真实部署事实、ParticipantLease、出生安全及任何结构化报告 Provider 仍未实现。
- **Beta-7：**需 M04 BIO 与一个同轮、真实有效、可处理的 Environmental Hazard；选择、部署、玩家出生三阶段重验。默认 45 秒不能证明窗口够用；当前结论保持 `MISSION VIABILITY BLOCKED`，不延长或复制污染。
- **DD-07 / QRT：**已批准状态原样保留；本轮不再设计 QRT 独立事件，Response Profile 仍未批准。
- **Wave 2 建议顺序：**`FOUNDATION_ALPHA4_COURIER` → `SYSTEM_ARI_LIGHTS` → `FOUNDATION_ETA10_VISUAL` → `FOUNDATION_DELTA5_SWEEP`。具体证据、Runtime 依赖与限制见 [Wave 1B Review](WAVE1B_REVIEW.md#6-wave-2-candidates)。

## Phase 9 Wave 2A 状态

- **Alpha-4：**只能使用本回合真实且 provenance 可追溯的载荷；当前卡没有指定目标、Provider 或接收权限，保持 `DESIGN BLOCKED`。
- **ARI Lights：**项目资料只把 ARI 当作“ARI 安全系统”标签并提到 AR-500，未给正式全称；草稿不猜 acronym、不碰 Generator、不用全设施 fallback。Room Light Lease、SCP-079 仲裁与安全范围仍 `BLOCKED`。
- **Eta-10：**096 与 173 采用不同分支，不强制分发 SCP-1344 或声称视觉免疫。Wiki 机制核对只写在此提案中，没有修改现有研究档案；实际目标服和原著使命仍待验证。
- **Delta-5：**将 Sweep 作为待评审的对手回收拦截概念；没有可验证的 rival intent / target custody 就不部署，状态保持 `RECONCEPT REQUIRED`。
- **Wave 2A 验收：**每张草稿有十问文档自检、Gameplay 与 Runtime 分层、Legacy Difference、变更记录和现实缺口。自检不是盲测或实服测试。综合结论见 [Wave 2A Review](WAVE2A_REVIEW.md)。

## Phase 9 Wave 2B 状态

- **Nu-7 Infantry / Alpha-1 Command / GOC Assessment / Chaos Sabotage Cell：**分别保留多区通路夺回、命令资产护送、单次现场评估与单门设施破坏的候选身份；四张均为 `DESIGN BLOCKED`，关键本局事实、Owner 授权或 Runtime Provider 未成立。
- **Serpent’s Hand Rescue：**旧物件搬运与固定 Wormhole 不进入 v2 候选；自愿协助 SCP 使用原生路线的重概念仍为 `RECONCEPT REQUIRED / DESIGN BLOCKED`，求援/同意、关系与 RoundEnd 契约未证。
- **验收边界：**五张草案的作者十问自检合计 20 PASS / 24 PARTIAL / 6 FAIL；它只是文档内检查，不是陌生玩家盲测、Owner Approval、Runtime 或实服结果。没有因此批准 Wave 2C。
- **范围与依赖：**不改正式 47 卡、DD-01–07、研究档案或源码。M05 所需 Round Facts、M02 participant reservation、目标资源 ownership、有限 TTL 与生命周期仍需另行实现和验证。综合结论见 [Wave 2B Review](WAVE2B_REVIEW.md)。

## 与权威文档的关系

| 文档 | 权责 |
|---|---|
| [EVENT_DESIGN](../EVENT_DESIGN.md) | 当前正式的 47 张事件卡。它们在本轮保持原样。 |
| [EVENT_GAMEPLAY_SAMPLES](../EVENT_GAMEPLAY_SAMPLES.md) | Phase 5 证据修订样板；历史和状态仍保持原样。 |
| [EVENT_GAMEPLAY_DESIGN](../EVENT_GAMEPLAY_DESIGN.md) | Gameplay Design 的统一规则、评分、验收门槛与 Gate。 |
| [MISSION_IDENTITY](../MISSION_IDENTITY.md) | 单位使命、部署理由与已记录的身份风险。 |
| [EVENT_DESIGN_DECISIONS](../EVENT_DESIGN_DECISIONS.md) | 负责人批准的 DD-01–DD-06 及尚未关闭的 Runtime / Project 问题。 |
| [EVENT_RESEARCH_PROTOCOL](../EVENT_RESEARCH_PROTOCOL.md) | Research 方法。Wave 2A 只在 Eta-10 提案中补充官方 SCP:SL Wiki 的原生机制核对；不改写或扩充既有研究档案结论。 |
| [EVENT_PACK_DEVELOPMENT](../EVENT_PACK_DEVELOPMENT.md)、[ARCHITECTURE](../ARCHITECTURE.md)、[RUNTIME_CONTRACTS](../RUNTIME_CONTRACTS.md) | 当前源码契约与模块状态所有权。 |
| [Phase 4 / Phase 8 research archive](../research/) | 已完成研究的证据与结论；v2 只引用，不改写、不扩充。 |

冲突处理：负责人已批准的 DD-01–DD-06 优先；当前本地源码决定“已有能力”；可追溯研究只支持其明确覆盖的事实；Phase 5 样板、Phase 7/7.5 审计和原卡用于描述历史；本目录提出的玩法始终是提案。若要推翻批准决定，必须写明 `REOPEN DECISION` 并等待项目负责人批准。

## v2 卡片结构

每张卡先写玩家能读懂的 Gameplay Design，再写 Runtime Mapping。运行参数、API 和评分不能补足玩法流程。

- **Gameplay Design：** Situation、部署理由、使命原则、Brief、初始/未知信息、按玩家时间顺序展开的流程、实际动作、反制、分支、结果与参与者后续状态。
- **Runtime Mapping：** 现有事实、M05 eligibility、Participant Source、spawn/loadout、WorldEffect、HUD、资源所有权、cleanup、依赖与验证方法。缺失能力标为 Pending/Blocked，不写成已实现。
- **三种独立分类：** `Content Treatment`、`Framework Strategy`、`Deployment Frequency` 分开记录。它们是本目录的提案字段，不改 Phase 7 Verdict、M05 Category/Source 或任何代码枚举。
- **Legacy Difference：** 明示旧卡保留、修改、移除和未定内容；不覆盖旧卡。
- **Design Change Log：** 每项重要改动关联研究 Evidence ID、负责人批准决定或明示的设计推论。

### 可复用事件卡模板

以下是每张 v2 卡的最小结构。按事件复杂度展开需要的步骤；不要为了填满模板而添加阶段、对象或胜负条件。

| 顺序 | 必填内容 |
|---|---|
| Header | Event ID；Draft Status；Content Treatment；Framework Strategy；Deployment Frequency；研究/验证状态 |
| Part A — Gameplay Design | Event Overview / Situation；Deployment Reason；Mission Doctrine；Primary / Secondary Mission；Out of Scope；Player Brief；Initial Knowledge / Unknown Information；Information Flow；Spawn and Entry；按时间展开的 Gameplay Walkthrough；Player Actions；Opposition / Counterplay；Escalation / Branches；Success / Failure；Post-Event State；Signature Mechanic；Primary / Secondary Gameplay Verbs；SL Anchors；Lore / Identity Basis；Difference From Similar Events；Stall Risk / Anti-Stall；Spectator Value；Complexity Budget；Research Questions；Gameplay Acceptance |
| Part B — Runtime Mapping | Event ID；Category / Source / Response Level；D-LRC / Crisis / Mission Eligibility；Population；Participant Source / M02；Spawn / Loadout / Relations；Objective / WorldEffect；Shared HUD / Badge；Resource Ownership；Outcome / Cleanup；Runtime Dependencies；Live Validation |
| History and Traceability | Legacy Difference；Research Integration；Design Change Log（Change ID、旧设计、新提案、理由、证据/批准决定/推论、剩余风险） |

以上字段描述设计稿应回答的问题，不要求 Runtime 参数先于玩家流程，也不代表相关服务或 Provider 已经实现。

## 信息来源标记

| 标记 | 含义 |
|---|---|
| `SOURCE FACT` | 当前源码/仓库内容或已索引研究可直接支持的事实。所有外部研究主张保留 Evidence ID。 |
| `APPROVED PROJECT DECISION` | 已批准的 DD-01–DD-06，按原边界引用。 |
| `DESIGN PROPOSAL` | 本轮提出，尚未批准。读者不得据此假设生产行为。 |
| `RUNTIME / LIVE UNKNOWN` | API、接线、服务器配置、地图安全或玩家体验未确认。 |

Lore 依据限于 Phase 4/8 已索引页面及其所述范围；协作式 Canon 的页面摘要不等于全站唯一正史。项目为单局节奏所作的压缩均标 `Project Adaptation`。

## 设计成熟度与三维分类

`GAMEPLAY COMPLETE` 在此仅表示文档候选能描述可复述的玩法，不代表负责人批准、Research Gate 通过、Runtime Ready、玩家盲测或真实服务器测试。

| 字段 | 值 | 说明 |
|---|---|---|
| Content Treatment | KEEP / EXPAND / REWORK / RECONCEPT / CUT / PENDING | v2 对内容的建议，不是正式 Verdict |
| Framework Strategy | UNIQUE / SHARED / PENDING | 是否复用实现框架；SHARED 不等于合并身份 |
| Deployment Frequency | STANDARD / SPECIALIST / RARE / PENDING | 设计建议；不等于 M05 出现率或已批准调度策略 |
| Design Status | CONCEPT / DRAFT / GAMEPLAY COMPLETE / RESEARCH REQUIRED / DESIGN REVIEWED / RUNTIME SPEC READY / PRODUCTION READY | 依 [EVENT_GAMEPLAY_DESIGN](../EVENT_GAMEPLAY_DESIGN.md) 定义使用；本轮不授予 DESIGN REVIEWED、RUNTIME SPEC READY 或 PRODUCTION READY |

## Phase 9 Wave 1A 对照审查

### 三者差异

| 维度 | E11 | Beta-7 | QRT |
|---|---|---|---|
| 为什么部署 | 多重收容风险下的有限、标准化设施应急响应；这是 E11 的 Site emergency 适配，不表示普通巡逻职责。 | M04 生物危机条件与实际仍有效、可处理的环境危害同时成立时，处理环境危害本身。 | 当前仓库没有已确认的独立触发事实；“快速补位”仍不足以说明普通 Foundation wave 不够。 |
| 核心使命 | 进入、了解局部现场、处理直接阻路威胁，并继续原版 Foundation 响应。 | 确认并清除一个真实的 M07 环境效果；角色威胁另线处理。 | 尚无已证明的独立使命；唯一可信的重开方向是挂在一个已批准任务上的有限响应 Profile。 |
| 玩家初始信息 | 收到简短局势简报，不获得实时敌人坐标。 | 收到最后已知受影响区域和危害状态；不知道到场时效果是否仍存在，也不知道 049 精确位置。 | 当前卡没有确定触发信息、任务对象或“最需要支援方向”的事实来源。 |
| 主要行动 | 依真实地图移动、看门/走廊/战斗线索、清理自己选择路线上的即时威胁。 | 在真实房间识别危害；判断是否能安全进入；以一个短、可中断的本地操作提交 Cleanse。 | 若将来作为 Profile，则接入宿主响应、处理一个已确认的紧迫缺口；目前没有有效 Provider。 |
| 目标对象 | 真实的威胁、路线和愿意同行的 Foundation personnel。 | 当前 RoundId 内带有指定 tags 且仍 active/cleanseable 的 WorldEffect。 | 未定义。不能以“QRT”名称或 MTF wave 本身充当目标事实。 |
| 非击杀反制 | 对手占据/重占路线、切断接应路线、迫使改道；也可忽略可选接应。 | 049-2 冲击操作员或占住入口；049 可在其能力条件允许时制造别处污染。 | 当前无独立对抗环；profile 只共享宿主事件自然存在的对抗。 |
| 成功意义 | 局部路线实际可通行；可选接应只在对方自愿且原生逃脱/移动成功时改变该玩家状态。 | Cleanse 实际清除匹配 WorldEffect、停止该房间污染效果；不表示 049 收容或 049-2 清零。 | 没有独立胜利。若未来 profile 成立，只影响宿主任务中的实际行动结果。 |
| 与原版波次关系 | E11 参与者进入后继续原版玩法；必须解决 M02 reservation/lifecycle 再启用。 | 新增 Spectator 参与者不得占用或改写原版 Primary Wave；需要 ParticipantLease。 | 当前“快速”是否能超越或改变 M02 时序没有契约；不得调用未批准的 ForceWave 或改时钟。 |
| 独立事件价值 | 有限的 Foundation 紧急响应候选；主要价值是少量方向信息，不是另起胜利系统。 | 当环境危害确实存在时有专业身份；当前到场窗口造成显著可行性风险。 | 目前未证成；建议不按独立任务进入实现候选。 |

### E11 / QRT / Nu-7 Infantry 的边界

| 对照 | 当前项目卡能支持的区别 | 当前问题 |
|---|---|---|
| E11 vs QRT | E11 的候选前提是多重收容风险下的有限 Site emergency response；QRT 候选前提是一个已报告的即时局部增援缺口。 | QRT 的触发事实和 Provider 未定义；其护门/清路行为可以由 E11 替代，故边界仍为 PARTIAL。 |
| E11 vs Nu-7 Infantry | 项目卡把 E11 写作标准站点应急进入与局部清扫，把 Nu-7 Infantry 写作设施级武装行动。 | 这里仅比较项目设计，不重新核查 Nu-7 原著。Nu-7 独立部署阈值与玩家流程仍须逐卡审计；规模或火力本身不构成玩法边界。 |
| QRT vs Nu-7 Infantry | 条件式 QRT Profile 只会响应一个短时现场缺口；Nu-7 Infantry 卡意图覆盖更大设施行动。 | 目前没有 QRT 专属任务事实，也没有足以证明两者部署规模/结果不同的 Runtime Provider；不能据此认定区分已成立。 |

### M02 / Spectator 竞争风险

三种方案都可能从等待中的玩家选人，但任何 Event participant 都不是额外人口。当前没有 ParticipantLease 将 Event reservation 与 M02 Primary Wave 原子协调。若同一候选者同时符合 E11、Beta-7 或未来 QRT，Director/Runtime 必须有唯一 reservation owner；失败时按原版候选状态释放，不能拖延正常波次。这里是共享 Runtime 风险，不代表三个事件可同时启动，也不冻结候选人数。

### Gameplay Pattern Matrix

| 事件 | Primary Verb | 战斗 | 信息发现 | Cleanse | 区域控制 | 携运/护送 | Facility Interaction | Optionality | Custom Object Dependency | Counterplay | World Impact |
|---|---|---|---|---|---|---|---|---|---|---|---|
| E11 | Sweep | 核心但不强制全图清零 | 现场观察/队友报告 | 无 | 局部路线，不用抽象占领值 | 可选陪同，不强制搬运 | 原生 Door/Room/路线 | Brief/同行短提示可选；不做 mandatory checklist | 低；仅简报/可选状态展示 | 重占路线、逼迫改道、拒绝同行 | 真实敌我位置、可通行路线、原生角色/逃脱状态 |
| Beta-7 | Cleanse | 为保护处理窗口服务 | 环境提示、门口确认、Effect 状态复核 | 核心目标 | 只保护一间受影响房间的入口 | 无 | 真实 Room；事件交互尚未实现 | 仅在有效 Hazard 成立时运行；动作失败可放弃 | 中；可见提示与短交互需要插件 | 049-2冲击、封路、危害到期；不要求杀光角色 | 当前 Room WorldEffect 真正清除/过期 |
| QRT | Defend（未验证候选） | 目前与普通 Foundation response 无可证差异 | 缺少明确来源 | 无 | “填补缺口”尚未定义 | 不应默认有 | 宿主任务决定 | 不成立前不增加事件目标 | 未知；Profile attach 也未实现 | 只能复用宿主任务对抗 | 无独立结果定义 |

没有在三者中复用“刷新→找三个物品→长时间守点→强制撤离”模板。E11 的首要动作是加入自然战斗，Beta-7 的首要差异是处理真实房间效果，QRT 因缺少独立事实而不被硬写成第三种流程。

### 身份和质量审查

- **E11 与普通 MTF：** E11 的来源身份是标准协议失败/多重 breach 时的内部站点应急响应。设计把目标限制在有限现场，不宣称它是普通巡逻队。Gameplay Difference 仍主要是 brief 和响应范围，而非独占系统；Mission Identity 评为中等，需通过陌生读者验证。
- **Beta-7 与 E11：** E11 处理直接威胁和路线；Beta-7 必须在环境效果仍存在时判断并清除房间污染。只有 049/049-2 不满足 Beta-7 完整任务。Cleanse 当前缺少玩家交互入口，专业差异虽明确但可玩性仍待验证。
- **QRT 是否换皮：** 现有文案“补缺口/护门/协助人员”替换成普通 Foundation reinforcement 仍成立。Identity Weak 风险未解除；不通过装备或复杂 Objective 挽救它。
- **战斗与目标关系：** 三者都可能发生普通战斗，但只有 E11 以现场威胁清理为主要行为；Beta-7 战斗是进入污染房间的代价/反制；QRT 如无外部任务对象就只是增援。
- **相似行动：** 所有事件可共享基础 Spawn/Loadout/Relation/HUD 框架；共享不构成相同玩法。E11 不获得 Beta-7 Cleanse，Beta-7 不承担 E11 全站清扫，QRT 只有未来宿主 Profile 方案才适用。

### Player Walkthrough Acceptance（文档审查，不是真人测试）

问题按 [Phase 6 定向可读性验证问卷](../EVENT_DESIGN_DECISIONS.md#6-stranger-readability-validation) 复用。状态只表示本稿是否写出答案；没有真人盲测或实服数据。

| 问题 | E11 | Beta-7 | QRT |
|---|---|---|---|
| 为什么我刷成这个单位？ | PASS — 多重收容风险下的 Site emergency response；具体 M05 阈值留空。 | PARTIAL — 需 M04 BIO 与实际 Environment Hazard；M05 接线缺失。 | FAIL — 当前无能证明其独立于普通 MTF 的触发事实。 |
| 我的角色是什么？ | PASS — Foundation E11 应急响应成员。 | PASS — 环境危害识别/处置的专业响应员，不是 049 专队。 | PARTIAL — QRT 名称与 Profile 身份未决。 |
| 首要任务是什么？ | PASS — 加入现场 Foundation 响应，处理自己路线上的直接阻路威胁。 | PASS — 清除一个仍有效、可处理的房间污染效果。 | FAIL — 旧稿只说“补缺口”，未定义哪一个缺口。 |
| 第一步去哪？ | PARTIAL — Surface/MTF 入口是旧卡提案；实际安全入口须按地图验证。 | PARTIAL — 上一条有效报告区域；精确房间信息/provider 未落地。 | FAIL — 当前没有目标地点来源。 |
| 怎样知道目标在哪？ | PARTIAL — 现场观察、声音和 Foundation 队友报告；没有实时坐标。 | PARTIAL — M07 房间色调是可用线索，但视觉 lease 可能缺失；需可靠 cue。 | FAIL — 没有可验证的定位方式。 |
| 到达后做什么？ | PASS — 观察门/走廊、正常战斗、用真实路线进入；选择绕行或继续。 | PARTIAL — 进入危害 Room 后进行短本地 Cleanse；具体玩家输入未实现。 | FAIL — 没有独立操作。 |
| 队友做什么？ | PASS — 观察、掩护、报告；不设固定职业槽。 | PASS — 观察入口、压制即时威胁；不要求长时间站桩。 | PARTIAL — 只能复用宿主行动，尚无 profile contract。 |
| 敌人如何阻止？ | PASS — 占路、重占路线、交火或切断同行路线。 | PASS — 049-2冲击入口/操作员，049可能制造别处污染。 | FAIL — 无独立反制环。 |
| 什么算完成？ | PASS — 局部路线实际可通过；无额外全局胜利条件。 | PASS — CleanseResult 实际成功，匹配效果从房间结束。 | FAIL — 没有独立结果。 |
| 没完成会怎样？ | PASS — 正常战斗继续；不惩罚全服/不阻塞回合。 | PASS — 任务标未解决/过期，原 WorldEffect 按自身时限继续。 | PARTIAL — 建议 profile 不独立结算；当前无实现契约。 |

这张表不是“陌生玩家 Pass”：Phase 6 V01/V02 和后续读者测试仍未执行。

### Pending 项与批准边界

| 项目 | 当前状态 |
|---|---|
| E11 具体响应 Trigger、M05 条件与是否保留 Optional Objective | DESIGN PROPOSAL；M05 条件/事件事实未冻结 |
| Beta-7 `BIO AND active Environmental Hazard` 声明如何进入 M05 | DD-04 方向已批准；Fact Provider / Condition Model 未实现 |
| E11/Beta-7 参加者是否原子预留以及死亡/断线如何交还 M02 | RUNTIME BLOCKED |
| Beta-7 污染是否能及时到场、对玩家是否可见、短 Cleanse 是否可读 | LIVE VALIDATION REQUIRED |
| QRT 独立 Event 设计 | DD-07 APPROVED — 暂停当前独立事件；保留 Event ID 与历史规格 |
| QRT Response Profile | NOT APPROVED；仅为未来候选，宿主任务与 attach contract 未定义 |
| QRT 代表的具体响应缺口、`Why Not E11?` 和资格事实 | DESIGN OPEN；不得发明 Provider |
| 三卡正式 Director Header、人口、装备、频率、胜负映射 | 未在本目录冻结；正式卡保持不变 |

## 已批准决定检查

- **DD-03：** E11 不增加 D-Class 处置、救援、关系或胜负规则；本稿只针对现有 Foundation personnel 作可选同行提示，D-Class 不在 E11 Event 特殊目标中。
- **DD-04：** 将 M04 Crisis BIO、049/049-2 Role Threat、真实 Environmental Hazard 和任务资格分开；`RequiredCrisisTags` 不改变 AND 语义；Beta-7 只使用自己的 hazard eligibility，不泛化到其他 BIO 卡。
- **DD-06：** Objective result、Event lifecycle、参与者状态与 Vanilla Winner/Round End 分开；常规事件不直接指定 Winner、不强制结束回合，成功后不自动清除参与者。
- **DD-01/02/05：** 不重开 Nu-7 CBRN、UIU、Blackout 决定；三者只在差异矩阵中作为边界对照。

## 阅读与审批边界

本目录可供项目负责人评审玩法提案。任何正式同步进 `EVENT_DESIGN.md`、调整 QRT 身份/频率、定义 Beta-7 正式资格、改变 M05/参与者/胜负契约，均须先完成对应 Owner/Runtime 决策。Phase 9 Wave 1A 不覆盖原 47 张卡、Phase 5 样板、研究档案、源码、测试、事件注册或服务器配置。
