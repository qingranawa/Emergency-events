# Emergency Events 未来开发计划

这里汇总近期优先审查、长期预留、明确暂停和已进入现行模块的工作方向。详细依据仍以[现行路线图](../current/ROADMAP.md)、[DD-01～07 决策登记](../events/catalog/EVENT_DESIGN_DECISIONS.md)和 Phase 9 研究索引为准；本页只提供状态与入口。

状态含义：`IMPLEMENTED` 表示源码已有对应能力；`PARTIAL` 表示有部分框架但未完成闭环；`PLANNED` 表示未来设计/任务入口，不代表获得开发授权；`BLOCKED` 表示有明确接口或安全阻塞；`UNVERIFIED` 表示实现存在但缺目标环境验证。

## 近期优先

| 方向 | 当前状态 | 入口与约束 |
|---|---|---|
| V1 MTF 部署阵容精简审查 | `IN_REVIEW`；尚无批准名单 | [V1 MTF Roster Review](../research/phase9/V1_MTF_ROSTER_REVIEW.md)。审查不必等 Phase 9 全部 Wave 完成；保留、合并、降级为 Profile 或暂停，仍待负责人决定。 |

## 长期预留 / 待负责人批准

| 方向 | 当前状态 | 入口与范围 |
|---|---|---|
| M08 Spawn Presentation | `PLANNED`，仅预留设计 | [M08 规划](M08_SPAWN_PRESENTATION.md)。只研究事件人员入场呈现、广播和提示衔接；本轮不开发。 |
| M05 正式 Event Pack | `PLANNED` | [Event Director 文档](../current/modules/M05_EVENT_DIRECTOR.md)及[ROADMAP](../current/ROADMAP.md)。必须先有获准玩法、完整注册/执行/清理和验证，不得把 47 张卡当作已注册。 |
| M04 GOI 正式事实 provider / Crisis debounce | `PENDING DESIGN` | [ROADMAP](../current/ROADMAP.md)。不在 M08 中实现，也不凭 provisional 输出来授权事件。 |
| D-LRC 参数与 FDI 恢复平衡校准 | `UNVERIFIED` | [ROADMAP](../current/ROADMAP.md)、[FDI 技术文档](../current/modules/M04_5_FDI.md)。需要真人数据，不先改成“最终平衡”。 |

## 暂停 / 暂缓

| 方向 | 当前边界 | 权威记录 |
|---|---|---|
| Eta-10“非礼勿视”原方案及 Phase 9 光学隔离提案 | 暂缓开发，不启动任何视觉/光学隔离实现 | [ROADMAP](../current/ROADMAP.md)、[正式事件卡](../events/catalog/EVENT_DESIGN.md)、[Phase 9 提案](../events/phase9/PHASE9_JOINT_GAME_DESIGN_PROPOSAL.md) |
| Nu-7 CBRN 独立事件 | 独立事件暂停，保留任务配置方向及历史记录 | [DD-01](../events/catalog/EVENT_DESIGN_DECISIONS.md) |
| UIU 独立调查事件 | 暂缓，具体 premise 与权限仍须另行批准 | [DD-02](../events/catalog/EVENT_DESIGN_DECISIONS.md) |
| QRT 独立事件 | 按 DD-07 暂停；保留 Event ID、身份和历史规格 | [DD-07](../events/catalog/EVENT_DESIGN_DECISIONS.md) |
| V2 新增 MTF | 当前部署阵容不纳入 | [Phase 9 索引](../events/phase9/README.md)和[ROADMAP](../current/ROADMAP.md) |

暂停只约束开发/部署，不删除历史资料、Event ID、CASSIE 资产或既有批准记录。DD-01～07 是决策权威；本计划索引不得静默改写。

## 已进入现行模块的能力

| 模块 | 状态 | 技术规格 |
|---|---|---|
| M01 Round Core | `IMPLEMENTED` | [模块文档](../current/modules/M01_ROUND_CORE.md) |
| M02 Reinforcement | `IMPLEMENTED` | [模块文档](../current/modules/M02_REINFORCEMENT.md) |
| M03 D-LRC | `IMPLEMENTED`；平衡未校准 | [模块文档](../current/modules/M03_DLRC_EVALUATION.md) |
| M04 Crisis | `PARTIAL` | [模块文档](../current/modules/M04_CRISIS.md) |
| M04.5 FDI | `IMPLEMENTED`；平衡未校准 | [模块文档](../current/modules/M04_5_FDI.md) |
| M05 Event Director | `PARTIAL`；生产注册表为空 | [模块文档](../current/modules/M05_EVENT_DIRECTOR.md) |
| M06 O4 Panel | `PARTIAL`；live validation pending | [模块文档](../current/modules/M06_O4_PANEL.md) |
| M07 Role Variants | `PARTIAL`；有 API/实服限制 | [模块文档](../current/modules/M07_ROLE_VARIANTS.md) |

## 维护规则

新增计划前，先查阅 `docs/current/ROADMAP.md`、`docs/events/phase9/` 和 `docs/research/` 中是否已有权威资料。索引只记录状态并提供入口；状态变更时同步更新原始文档和链接。文档完成不代表 Runtime Ready、Production Ready 或通过实服验证。
