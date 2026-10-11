# SYSTEM_ARI_LIGHTS — ARI 局部灯光事故 v2

> **状态：DRAFT；触发事实、ARI 全称、灯光资源仲裁 BLOCKED；不是批准的调度或生产机制。**
> **Content Treatment：REWORK｜Framework Strategy：SHARED facility light lease｜Deployment Frequency：PENDING**
> 日期：2026-10-11。保留正式 Event ID；本稿不修改正式卡。

## 1. Gameplay Design

### ARI 身份、局势与部署理由

在本轮检查的项目文档与源码中，`ARI` 被用作正式卡的标签“ARI 安全系统”，广播还提到 `AR-500` 协议；没有找到 ARI 的正式全称、独立组织身份、权限说明或原版 SCP:SL 机制。因此本稿保留 `ARI` 这个项目称呼，**不猜测其英文展开，也不把它写成已存在的原版系统**。完整称呼和 AR-500 是否保留属于负责人决策。

候选前提不是“SYS Crisis 自动等于停电”，也不是普通电力故障。它要求当前 `RoundId` 中一个获准的设施灯光事故事实，明确哪一个真实房间的灯光应发生何种变化、来源与有效期。仅有 `SYS` 标签、房间变暗、Generator 可操作或管理员随口调用都不足以证明该事实。

### 玩家体验与第一分钟

- **独立使命：**在不派遣人员、不赋予阵营能力的情况下，发生一项有界、可观察、可自然结束的局部照明扰动；它改变该房间的可视风险和路线选择，不要求玩家修复设施。
- **范围提案：**一项事件仅影响负责人批准、地图验证过的单个真实 Room light resource；首批范围排除 Surface/Gate/Escape 出口、关键门、Warhead/Decontamination 目标间与其它正在执行事件的目标房间。未审核安全出口前不选房间；不设全设施 fallback。具体房间名称、是否有安全替代路径和亮度表现仍待地图/服验证。
- **第一分钟：**受影响房间内的玩家直接看到灯光变化；提案可向该范围参与者展示一条清楚说明“照明异常，不要求响应”的短提示。提示 adapter 当前未实现。房间外的玩家不被强迫转场或加入任务。
- 玩家可继续原目标、携带原本已有的手电穿越、走真实的相邻替代路线，或暂时等待自然恢复。没有新的发电机按钮、维修道具、站点计时或强制集合点。
- **信息来源：**实际 Room 灯光与可选的受众限定提示。不能显示虚构电网读数、故障原因、剩余秒数或 079 责任归属。

### 玩家决策、阵营影响与分支

| 观察到的局势 | 玩家能做什么 | 对局势的影响/边界 |
|---|---|---|
| 玩家处于受影响房间且有可用照明工具/安全路线 | 自行比较携带手电通过或沿真实通路绕行 | 只改变个人选择，不产生事件胜负或恢复权限；是否有手电取决于当前库存 |
| SCP-079 正在控制同一 Room light resource | 事件不得抢写；未开始则拒绝，已开始则放弃该资源并结束本实例 | 079 的原版灯光行为优先；Event cleanup 不强行开灯，也不清除 079 状态 |
| Warhead、Decontamination、Escape 或其他事件已开始 | 玩家按原版事实处理这些事情；本事件不锁路、不重置、不等待其完成 | 事件不得阻止 Round End 或“保护”已不可逆的原版状态 |

没有敌对任务方：Chaos、Foundation 与 SCP 都可能利用或避开黑暗；不设阵营关系、得分或“胜利方”。SCP-079 仍使用原版控制；其他 SCP 只受到真实照明带来的环境影响，不获得额外能力。

### 结果、恢复与失败行为

| 状态 | 事件语义 |
|---|---|
| `Success` | 仅当批准的局部灯光 lease 完整运行至自然 expiry，且仲裁确认本实例仍是有效 owner 时，标记本环境 profile 正常完成；不要求玩家参与。 |
| `Failure` | 目标范围无法安全应用、灯光接口不支持精确范围、会影响禁区/关键出口，或必需 lease 申请失败；效果不应用。 |
| `Aborted` | SYS/事故事实、RoundId 或安全范围在 Commit 前失效，立即回滚本实例准备状态。 |
| `Expired` | 已应用效果到自然 expiry、原版 Round End、Facility Destroyed，或 079/另一合法 owner 接管资源；后两种只停止本实例，不覆盖新状态。 |

本稿的“恢复”只意味着仲裁释放后自然状态符合当前有效 owner。不得保存全局快照再强制覆盖：如果无法证明灯光状态仍归本实例控制，事件只能释放并报告不确定性，不能自行恢复。当前没有 EventResourceOwnership 或 079/Light Arbitration 服务，无法安全运行该提案。

**世界与原版边界：**只写指定 Room light resource；不修改 Door、Generator / Emergency Power Station、Tesla、Elevator、Warhead、Decontamination、Escape 或玩家身份。不声称黑暗不会改变战斗/路线，只保证 Event 不直接改动这些对象或原版胜负（DD-05、DD-06）。不把 Generator 当作供电恢复装置。

## 2. Runtime Mapping（全部为依赖提案）

| 领域 | 当前契约与提案边界 |
|---|---|
| ARI 命名 | 正式卡只有 `ARI` / `AR-500` 文案，无全称或 lore/provider；保留标签是临时内容决策，不证明真实机制。 |
| M05 / 触发 | 现有 `SYS` tag 可作为一个必要条件，但不能独立证明房间事故；还需同轮灯光事故事实。`RequiredCrisisTags` 是 AND，不能把 SYS、Generator Cascade、Manual Trigger 拼成未支持的 AnyOf。Manual Trigger contract 本身 Pending。 |
| Generator | 原版 Emergency Power Station 属于 SCP-079 收容序列，不是通用楼宇供电开关；不作为 trigger、目标或恢复步骤。 |
| Scope / 资源 | 精确 Room identity、批准范围、初始有效 owner、exclusive Light lease、可取消/自然 expiry 与安全出口验证均未实现。无精确 lease 时拒绝启动。 |
| SCP-079 | 需要原版控制与 Event owner 原子仲裁。提案规定同资源 079 优先，事件不能模拟 079、压掉 079 或 cleanup 恢复快照；当前无实现契约。 |
| 玩家信息 | 直接光照变化是主 cue。局部说明如需使用 Shared HUD，必须按 room audience 与 EventInstance owner 合成；当前 Event Pack presentation 未实现。 |
| 时长 / M05 | 不填未经测量的秒数；自然 expiry 数值、slot/concurrency、Source/Priority/Weight、启动 gate 留待负责人批准与实现。Event 不新增 Director 类别或 scheduler。 |
| Outcome / Cleanup | 仅释放本实例取得的 Room lease 与自有提示/回调；Round End 不被延后。设施进入 Destroyed 状态或本实例 ownership 不可证明时，不强制复原。 |

**Runtime Status：BLOCKED。**在 ARI 身份决策、SYS/事故事实 Provider、精确 Room light owner、079 仲裁、natural expiry 和安全地图范围实现前，不启用、不做全局熄灯 fallback。

## 3. Legacy Difference 与证据

| 正式旧卡 | v2 提案 | 保留的未决内容 |
|---|---|---|
| SYS、Generator Cascade 或 Manual Trigger；指定区域或灯光接口失败时允许全设施 `Map.TurnOffAllLights`。 | 只接受指定局部 Room 事实；删除全设施 fallback，不操作 Generator。 | SYS AND 事实组合、Manual Trigger 授权入口和 exact-room adapter 未接线。 |
| 文案称 ARI 安全系统用 AR-500 接管设施电力。 | 保留 ARI 作为未展开的项目标签；游戏内只影响指定灯光，不声称接管全电力。 | ARI / AR-500 来源与全称未核实，需负责人确认是否保留。 |
| 所有效果持续到计时结束并恢复灯光。 | 仅在 owner lease 仍有效时自然 expiry；被 079/新 owner 接管时不写回快照。 | expiry 数值与灯光优先级需要决定和实服验证。 |

**证据边界：**Phase 7.5 与 Phase 8 都支持“短时、局部、可选的灯光扰动”作为设计假设，未证明最佳范围、时长或乐趣；SCP-079 原生控制门/blackout，Generator 是其收容设施的一部分。社区 blackout 反馈彼此相反，不能称为玩家共识。参见 [`EVENT_RESEARCH_MATRIX`](../research/phase8/EVENT_RESEARCH_MATRIX.md)、[`PHASE9_DESIGN_INPUTS`](../research/phase8/PHASE9_DESIGN_INPUTS.md)、[`FACILITY_SYSTEM_EVENTS`](../research/phase8/FACILITY_SYSTEM_EVENTS.md)、[P8-SL-003/004、P8-COMM-008/009](../research/phase8/EVIDENCE_INDEX.md) 与 [DD-05](../EVENT_DESIGN_DECISIONS.md)。本稿未改既有研究结论。

| Change ID | 旧设计 | 新提案 | 依据/类型 | 未解风险 |
|---|---|---|---|---|
| ARI-01 | 假定 ARI 是有明确全称与权限的安全系统 | 不扩写 acronym；标记为项目称呼并请求 Owner 决策 | 正式卡/仓库搜查；来源缺失 | 文案身份不完整 |
| ARI-02 | SYS / Generator / Admin 等宽泛入口 | 只接受真实、带来源的 SYS 灯光事故事实；Manual Trigger 单列待定 | M05 AND 语义、DD-05；设计提案 | Provider / AnyOf / Manual Trigger 缺失 |
| ARI-03 | 无法局部控制时允许全设施熄灯 | 无局部精确 lease 就不开始 | P8-SL-004、P8-COMM-008/009；风险控制 | 地图最小可玩范围未测 |
| ARI-04 | 以 Generator 表达电力恢复 | 完全移除 Generator 操作 | P8-SL-003；原版设施对象语义 | 灯光状态与其它插件资源争用 |

### 十问流程复述验收（文档自检；非真人或实服测试）

| 问题 | 状态 | 依据 |
|---|---|---|
| 为什么现在出现，ARI 是什么？ | PARTIAL | 只确认项目标签与 AR-500 文案；正式全称、事故来源未确定。 |
| 灯光变化后第一分钟玩家做什么？ | PASS（提案） | 看见局部灯变化后自选路线、手电或等待；无强制任务。 |
| 谁知道影响范围，信息来自哪里？ | PARTIAL | 直接观察可靠；局部提示 adapter 和精确 Room 列表待接线。 |
| 哪些房间和设施对象发生变化？ | PARTIAL | 限定单一 Room light resource；可安全的具体房间仍未审核。 |
| 基金会、Chaos、079、其他 SCP 会怎样？ | PASS（边界提案） | 只有可见性影响；无阵营/角色能力修改，079 原生优先。 |
| 玩家有哪些实际选择？ | PASS | 绕路、携带已有手电、等待；不要求 Generator 互动。 |
| 有无真实局势分支？ | PASS | 079 已持有资源则拒绝；之后接管则事件让出并结束。 |
| 效果如何恢复、被中断或结束？ | PARTIAL | owner-scoped 自然 expiry / Round End 已定义，lease 不存在。 |
| 是否影响核弹、净化、逃生或 Vanilla Winner？ | PASS（规则提案） | 不直接触碰且不阻塞 Round End；并发需要实测。 |
| 当前代码/服能否安全执行？ | FAIL | Room Light Lease、079 仲裁、trigger Provider、局部提示和地图测试均未完成。 |

**文档结论：PARTIAL；Runtime / Live：BLOCKED。**局部灯光体验有清楚选择，但当前没有足以启动它的设施事实或写入权。
