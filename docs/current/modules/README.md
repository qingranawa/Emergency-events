# Emergency Events - 模块技术文档

这些文档按运行时职责说明 M01–M07。系统关系见[架构总览](../ARCHITECTURE.md)，跨模块状态边界见[运行时契约](../RUNTIME_CONTRACTS.md)，字段与接口见[API 参考](../API_REFERENCE.md)，验证方法见[测试与验证](../TESTING.md)。模块页补充源码行为；测试结果和实服表现仍按各自证据记录。

状态采用 `IMPLEMENTED`、`PARTIAL`、`PLANNED`、`BLOCKED`、`UNVERIFIED`。当某项在逻辑层完成但运行时链路、第三方 API 或真人验证尚不完整时，按实际边界标记，不以最乐观状态概括整个模块。

| 模块 | 文档 | 当前结论 |
|---|---|---|
| M01 | [Round Core](M01_ROUND_CORE.md) | `IMPLEMENTED`；16–45 人表内开局接管，表外保留原版开局 |
| M02 | [Reinforcement](M02_REINFORCEMENT.md) | `IMPLEMENTED`；接入原版主波，Mini-Wave、人数 cap 和计时扩展按配置执行 |
| M03 | [D-LRC Evaluation](M03_DLRC_EVALUATION.md) | `IMPLEMENTED`；默认参数仍有平衡校准缺口 |
| M04 | [Crisis](M04_CRISIS.md) | `PARTIAL`；六个可用 Detector，WAR 默认关闭，GOI 输入仍为 provisional |
| M04.5 | [Facility Disorder Index](M04_5_FDI.md) | `IMPLEMENTED`；临时平衡参数需真人数据校准 |
| M05 | [Event Director](M05_EVENT_DIRECTOR.md) | `PARTIAL`；声明式框架存在，生产事件表为空，自动调度和事件执行器未接通 |
| M06 | [O4 Panel](M06_O4_PANEL.md) | `PARTIAL`；Hint/命令投票核心存在，客户端体验仍待实服验证 |
| M07 | [Role Variants](M07_ROLE_VARIANTS.md) | `PARTIAL`；分配、身份与多项技能已实现，若干 API/实服能力受限 |

M07 细节拆分为[人类角色技能](M07/HUMAN_VARIANTS.md)、[SCP 变体与增强](M07/SCP_VARIANTS.md)和[身份呈现、生命周期与配置](M07/RUNTIME_AND_CONFIGURATION.md)。后续改动应先核对对应模块文档及其源码链接，再同步必要的共通运行时契约。
