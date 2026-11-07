# Emergency Events 文档入口

本目录包含现行实现契约、正式事件卡、负责人批准决定、设计研究、历史审计和未批准提案。文档所在位置及其状态说明共同决定用途；研究、审计和草稿不会因归档或被引用而自动成为批准决定。

## 先看哪里

不需要从头读完所有文件。先按要解决的问题选择入口，需要查证具体细节时再查下面的完整目录。

| 想了解什么 | 建议先看 | 文件的作用 |
|---|---|---|
| 插件现在实现了什么 | [当前文档索引](current/README.md)、[模块索引](current/modules/README.md) | 按模块说明现有行为、配置和验证边界；实际实现仍以源码为准。 |
| 事件有哪些、怎么玩 | [正式事件目录](events/catalog/EVENT_DESIGN.md) | 汇总现有 46 张事件设计卡；它们还没有注册为生产事件。 |
| 某个事件如何接入代码 | [事件技术规格](events/catalog/EVENT_TECHNICAL_SPEC.md)、[事件包开发规范](events/standards/EVENT_PACK_DEVELOPMENT.md) | 前者记录逐卡字段，后者说明开发约束与尚缺的运行时契约。 |
| 已批准什么、还有什么没定 | [负责人决定](events/catalog/EVENT_DESIGN_DECISIONS.md)、[路线图](current/ROADMAP.md)、[未来计划](plans/README.md) | 区分已批准的设计边界、待决问题和未来方向。 |
| 为什么提出某个设计 | [研究档案](research/README.md)、[Phase 9 草稿](events/phase9/README.md) | 查来源、证据、候选方案和不确定性；研究与草稿不等于批准。 |
| 过去的设计和审查是什么 | [历史档案](archive/README.md) | 保留旧版快照和历史审计，供追溯，不作为现行规则。 |

目录中的主要分工如下：

| 目录 | 用途 | 文件数 |
|---|---|---:|
| `current/` | 当前架构、运行时契约、模块、测试与平衡 | 21 |
| `events/` | 正式事件目录、设计规范、候选草稿与样板 | 27 |
| `plans/` | 未来工作方向与 M08 预留计划 | 2 |
| `research/` | 研究方法、资料来源、阶段分析和模拟数据 | 34 |
| `archive/` | 历史设计快照与审计记录 | 4 |

以上加上本索引共 89 个文件，数量为 2026-11-07 的工作区盘点；研究目录中的 CSV 也是文件。历史资料中涉及原有 47 张卡的数字表示当时的范围；E11 事件已从现行目录删除。

## 快速入口

| 要查找的内容 | 入口 |
|---|---|
| 当前 M01–M07 架构、模块契约、API、验证方法与待决事项 | [现行文档索引](current/README.md) |
| 46 张正式事件卡、DD-01～07、事件设计标准 | [事件文档索引](events/README.md) |
| M01–M07 模块技术规格 | [模块文档索引](current/modules/README.md) |
| 近期优先事项、长期预留、暂停方向及 M08 计划 | [未来开发计划](plans/README.md) |
| Phase 1、4、8、9 研究及研究方法 | [研究档案索引](research/README.md) |
| Phase 7 / 7.5 历史审计 | [历史档案索引](archive/README.md) |
| Phase 9 Wave、v2 草稿、联合设计提案及跨 Wave 关系 | [Phase 9 工作索引](events/phase9/README.md) |

## 完整目录索引

下表逐项列出 `docs/` 中的现行文档、研究档案、数据文件与历史快照。各子目录索引仍负责说明本领域的阅读顺序与状态；此处提供全仓文档定位。

### 当前实现与运营

| 文件 | 内容 |
|---|---|
| [current/README.md](current/README.md) | 当前实现与运营文档入口 |
| [current/ARCHITECTURE.md](current/ARCHITECTURE.md) | 系统架构与模块关系 |
| [current/RUNTIME_CONTRACTS.md](current/RUNTIME_CONTRACTS.md) | 运行时模块契约、状态所有权与清理边界 |
| [current/API_REFERENCE.md](current/API_REFERENCE.md) | 当前公开 API、类型与字段 |
| [current/TESTING.md](current/TESTING.md) | 验证方法、命令与证据边界 |
| [current/ROADMAP.md](current/ROADMAP.md) | 待办、延期与待决事项 |
| [current/OPEN_BALANCE_ISSUES.md](current/OPEN_BALANCE_ISSUES.md) | 待审平衡问题 |
| [current/BALANCE_TELEMETRY.md](current/BALANCE_TELEMETRY.md) | 平衡遥测格式与用途 |
| [current/O4_PANEL.md](current/O4_PANEL.md) | O4 面板实现与使用说明 |
| [current/modules/README.md](current/modules/README.md) | M01–M07 模块技术文档索引 |
| [current/modules/M01_ROUND_CORE.md](current/modules/M01_ROUND_CORE.md) | M01 回合核心、开局编制与人口暂停 |
| [current/modules/M02_REINFORCEMENT.md](current/modules/M02_REINFORCEMENT.md) | M02 原版增援边界、主波记录、cap 与计时扩展 |
| [current/modules/M03_DLRC_EVALUATION.md](current/modules/M03_DLRC_EVALUATION.md) | M03 D-LRC 采样、评分公式、控制上限与校准缺口 |
| [current/modules/M04_CRISIS.md](current/modules/M04_CRISIS.md) | M04 Crisis Detector、Episode 与配置边界 |
| [current/modules/M04_5_FDI.md](current/modules/M04_5_FDI.md) | M04.5 FDI 增量、存量、恢复与配置 |
| [current/modules/M05_EVENT_DIRECTOR.md](current/modules/M05_EVENT_DIRECTOR.md) | M05 候选筛选、仲裁、生命周期和未接线边界 |
| [current/modules/M06_O4_PANEL.md](current/modules/M06_O4_PANEL.md) | M06 O4 Hint、客户端投票与 M05 协议 |
| [current/modules/M07_ROLE_VARIANTS.md](current/modules/M07_ROLE_VARIANTS.md) | M07 分配、主动技能入口、Badge/HUD 与效果所有权 |
| [current/modules/M07/HUMAN_VARIANTS.md](current/modules/M07/HUMAN_VARIANTS.md) | D-Class 与 Scientist 变体技能 |
| [current/modules/M07/SCP_VARIANTS.md](current/modules/M07/SCP_VARIANTS.md) | SCP-939 变体、标准 SCP augmentation 与污染 WorldEffect |
| [current/modules/M07/RUNTIME_AND_CONFIGURATION.md](current/modules/M07/RUNTIME_AND_CONFIGURATION.md) | M07 生命周期、效果所有权与全部 RoleVariantConfig 字段 |

### 未来开发计划

| 文件 | 内容 |
|---|---|
| [plans/README.md](plans/README.md) | 未来方向的唯一计划总索引：优先级、长期预留、暂停事项及已进入现行模块的能力 |
| [plans/M08_SPAWN_PRESENTATION.md](plans/M08_SPAWN_PRESENTATION.md) | M08 Spawn Presentation 的待批准边界、候选接口、验收草案和负责人待决问题 |

### 正式事件、规范与设计材料

| 文件 | 内容 |
|---|---|
| [events/README.md](events/README.md) | 事件设计与决定索引，说明正式卡、技术规格与其他设计材料的权威边界 |
| [events/catalog/EVENT_DESIGN.md](events/catalog/EVENT_DESIGN.md) | 46 张正式事件卡、玩法时间线、人数装备及待审边界 |
| [events/catalog/EVENT_TECHNICAL_SPEC.md](events/catalog/EVENT_TECHNICAL_SPEC.md) | 共通与逐卡技术规格、CASSIE 原文、运行和清理字段 |
| [events/catalog/EVENT_DESIGN_DECISIONS.md](events/catalog/EVENT_DESIGN_DECISIONS.md) | DD-01～07 负责人批准决定 |
| [events/catalog/MISSION_IDENTITY.md](events/catalog/MISSION_IDENTITY.md) | MTF / GOI 使命身份与部署理由工作矩阵 |
| [events/catalog/CASSIE_ASSET_AUDIT.md](events/catalog/CASSIE_ASSET_AUDIT.md) | 47 张事件广播资产逐卡核查与历史恢复记录 |
| [events/standards/EVENT_GAMEPLAY_DESIGN.md](events/standards/EVENT_GAMEPLAY_DESIGN.md) | 事件可玩性设计与流程审查标准 |
| [events/standards/EVENT_PACK_DEVELOPMENT.md](events/standards/EVENT_PACK_DEVELOPMENT.md) | 事件包开发、技术映射与接线规范 |
| [events/samples/EVENT_GAMEPLAY_SAMPLES.md](events/samples/EVENT_GAMEPLAY_SAMPLES.md) | 五张事件玩法研究样板 |

### Phase 9 提案与 Wave 草稿

| 文件 | 内容 |
|---|---|
| [events/phase9/README.md](events/phase9/README.md) | Phase 9 联合研究与正式卡之间的关系 |
| [events/phase9/PHASE9_JOINT_GAME_DESIGN_PROPOSAL.md](events/phase9/PHASE9_JOINT_GAME_DESIGN_PROPOSAL.md) | 联合游戏设计提案；未批准方向须服从最新决定 |
| [events/phase9/v2/README.md](events/phase9/v2/README.md) | v2 草稿、Wave 审查、状态与跨事件关系索引 |
| [events/phase9/v2/WAVE1B_REVIEW.md](events/phase9/v2/WAVE1B_REVIEW.md) | Wave 1B 候选复核 |
| [events/phase9/v2/WAVE2A_REVIEW.md](events/phase9/v2/WAVE2A_REVIEW.md) | Wave 2A 候选复核 |
| [events/phase9/v2/WAVE2B_REVIEW.md](events/phase9/v2/WAVE2B_REVIEW.md) | Wave 2B 候选复核 |
| [events/phase9/v2/FOUNDATION_E11_SWEEP.md](events/phase9/v2/FOUNDATION_E11_SWEEP.md) | E11 常规响应历史草稿（事件已删除） |
| [events/phase9/v2/FOUNDATION_BETA7_BIO.md](events/phase9/v2/FOUNDATION_BETA7_BIO.md) | Beta-7 环境危害响应草稿 |
| [events/phase9/v2/FOUNDATION_ALPHA4_COURIER.md](events/phase9/v2/FOUNDATION_ALPHA4_COURIER.md) | Alpha-4 运输回收草稿 |
| [events/phase9/v2/FOUNDATION_DELTA5_SWEEP.md](events/phase9/v2/FOUNDATION_DELTA5_SWEEP.md) | Delta-5 深度掩护回收草稿 |
| [events/phase9/v2/FOUNDATION_ETA10_VISUAL.md](events/phase9/v2/FOUNDATION_ETA10_VISUAL.md) | Eta-10 视觉响应提案（当前暂缓） |
| [events/phase9/v2/FOUNDATION_NU7_INFANTRY_ASSAULT.md](events/phase9/v2/FOUNDATION_NU7_INFANTRY_ASSAULT.md) | Nu-7 步兵设施响应草稿 |
| [events/phase9/v2/FOUNDATION_ALPHA1_COMMAND.md](events/phase9/v2/FOUNDATION_ALPHA1_COMMAND.md) | Alpha-1 指挥资产护送草稿 |
| [events/phase9/v2/FOUNDATION_QRT_REVIEW.md](events/phase9/v2/FOUNDATION_QRT_REVIEW.md) | QRT 独立事件审查（受 DD-07 暂停） |
| [events/phase9/v2/GOI_GOC_ASSESSMENT.md](events/phase9/v2/GOI_GOC_ASSESSMENT.md) | GOC 评估行动草稿 |
| [events/phase9/v2/GOI_CHAOS_SABOTAGE_CELL.md](events/phase9/v2/GOI_CHAOS_SABOTAGE_CELL.md) | 混沌破坏小组草稿 |
| [events/phase9/v2/GOI_SERPENTS_HAND_RESCUE.md](events/phase9/v2/GOI_SERPENTS_HAND_RESCUE.md) | 蛇之手救援草稿 |
| [events/phase9/v2/SYSTEM_ARI_LIGHTS.md](events/phase9/v2/SYSTEM_ARI_LIGHTS.md) | ARI 局部灯光异常提案 |

### 研究方法与阶段资料

| 文件 | 内容 |
|---|---|
| [research/README.md](research/README.md) | 研究档案总索引与阶段边界 |
| [research/RESEARCH_PROTOCOL.md](research/RESEARCH_PROTOCOL.md) | 来源、证据、冲突与结论记录方法 |
| [research/phase1/BALANCE_ANALYSIS_PHASE1.md](research/phase1/BALANCE_ANALYSIS_PHASE1.md) | Phase 1 离线平衡模拟分析 |
| [research/phase1/fdi-fixed-scenarios.csv](research/phase1/fdi-fixed-scenarios.csv) | 固定情境模拟数据 |
| [research/phase1/fdi-recovery-sweep.csv](research/phase1/fdi-recovery-sweep.csv) | 恢复参数扫描数据 |
| [research/phase1/distribution-summary.csv](research/phase1/distribution-summary.csv) | 模拟分布汇总数据 |
| [research/phase4/EVIDENCE_INDEX.md](research/phase4/EVIDENCE_INDEX.md) | Phase 4 证据索引 |
| [research/phase4/QUERY_LOG.md](research/phase4/QUERY_LOG.md) | Phase 4 查询记录 |
| [research/phase4/CROSS_SAMPLE_SYNTHESIS.md](research/phase4/CROSS_SAMPLE_SYNTHESIS.md) | 五张样板的跨事件综合分析 |
| [research/phase4/E11_SWEEP_RESEARCH.md](research/phase4/E11_SWEEP_RESEARCH.md) | E11 清扫研究 |
| [research/phase4/BETA7_BIO_RESEARCH.md](research/phase4/BETA7_BIO_RESEARCH.md) | Beta-7 生物危害研究 |
| [research/phase4/NU7_CBRN_RESEARCH.md](research/phase4/NU7_CBRN_RESEARCH.md) | Nu-7 CBRN 研究 |
| [research/phase4/UIU_INVESTIGATION_RESEARCH.md](research/phase4/UIU_INVESTIGATION_RESEARCH.md) | UIU 调查研究 |
| [research/phase4/FACILITY_BLACKOUT_RESEARCH.md](research/phase4/FACILITY_BLACKOUT_RESEARCH.md) | 设施黑障研究 |
| [research/phase8/EVIDENCE_INDEX.md](research/phase8/EVIDENCE_INDEX.md) | Phase 8 证据索引 |
| [research/phase8/QUERY_LOG.md](research/phase8/QUERY_LOG.md) | Phase 8 查询记录 |
| [research/phase8/EVENT_RESEARCH_MATRIX.md](research/phase8/EVENT_RESEARCH_MATRIX.md) | 47 张事件的研究矩阵 |
| [research/phase8/CROSS_EVENT_FINDINGS.md](research/phase8/CROSS_EVENT_FINDINGS.md) | 跨事件研究发现 |
| [research/phase8/RESEARCH_GAPS.md](research/phase8/RESEARCH_GAPS.md) | 研究缺口与待核实问题 |
| [research/phase8/PHASE9_DESIGN_INPUTS.md](research/phase8/PHASE9_DESIGN_INPUTS.md) | Phase 8 对 Phase 9 的设计输入 |
| [research/phase8/MTF_GOI_LORE.md](research/phase8/MTF_GOI_LORE.md) | MTF / GOI 设定资料与来源边界 |
| [research/phase8/COMMUNITY_SERVER_GAMEPLAY.md](research/phase8/COMMUNITY_SERVER_GAMEPLAY.md) | 社区服务器玩法材料 |
| [research/phase8/FACILITY_SYSTEM_EVENTS.md](research/phase8/FACILITY_SYSTEM_EVENTS.md) | 设施系统事件研究 |
| [research/phase8/RARE_HIGH_CONCEPT.md](research/phase8/RARE_HIGH_CONCEPT.md) | 低频高概念事件研究 |
| [research/phase9/README.md](research/phase9/README.md) | Phase 9 联合研究索引与证据限制 |
| [research/phase9/SCP_SL_ROUND_LOOP.md](research/phase9/SCP_SL_ROUND_LOOP.md) | SCP:SL 回合与设施流程研究 |
| [research/phase9/MTF_MISSION_AND_SKILL_RESEARCH.md](research/phase9/MTF_MISSION_AND_SKILL_RESEARCH.md) | MTF 使命与专业技能研究 |
| [research/phase9/CROSS_GAME_MECHANIC_TRANSLATION.md](research/phase9/CROSS_GAME_MECHANIC_TRANSLATION.md) | 跨游戏机制转译研究 |
| [research/phase9/LOCKDOWN_RESPONSE_AND_TEMPO.md](research/phase9/LOCKDOWN_RESPONSE_AND_TEMPO.md) | 封锁响应与游戏节奏研究 |
| [research/phase9/SITE02_RESPONSE_MODEL_AND_PACING.md](research/phase9/SITE02_RESPONSE_MODEL_AND_PACING.md) | Site-02 响应模型与节奏研究 |
| [research/phase9/GAME_AND_PLUGIN_CASE_STUDIES.md](research/phase9/GAME_AND_PLUGIN_CASE_STUDIES.md) | 游戏与插件案例研究 |
| [research/phase9/LICENSE_RISK_REGISTER.md](research/phase9/LICENSE_RISK_REGISTER.md) | 许可证风险登记 |
| [research/phase9/WAVE_INPUTS.md](research/phase9/WAVE_INPUTS.md) | 后续 Wave 研究输入 |
| [research/phase9/V1_MTF_ROSTER_REVIEW.md](research/phase9/V1_MTF_ROSTER_REVIEW.md) | V1 MTF 阵容精简审查建议；不替负责人批准最终名单 |

### 历史审计与快照

| 文件 | 内容 |
|---|---|
| [archive/README.md](archive/README.md) | 历史审计与事件快照索引 |
| [archive/phase7/EVENT_CONTENT_AUDIT.md](archive/phase7/EVENT_CONTENT_AUDIT.md) | Phase 7 事件内容审计 |
| [archive/phase7/EVENT_AUDIT_QUALITY_REVIEW.md](archive/phase7/EVENT_AUDIT_QUALITY_REVIEW.md) | Phase 7.5 独立质量复核 |
| [archive/event-design/EVENT_DESIGN_PRE_TIMELINE_20261011.md](archive/event-design/EVENT_DESIGN_PRE_TIMELINE_20261011.md) | 2026-10-11 时间线重构前的完整设计快照 |

## 权威来源与冲突处理

不同资料回答不同问题，不能相互替代：

1. **实际实现情况：**以当前源码与测试为准。文档不能证明尚未接线或未验证的能力已经存在。
2. **模块行为、状态所有权与失败边界：**[RUNTIME_CONTRACTS.md](current/RUNTIME_CONTRACTS.md) 是规范性契约；[ARCHITECTURE.md](current/ARCHITECTURE.md) 提供系统总览；[API_REFERENCE.md](current/API_REFERENCE.md) 记录公开接口与字段。
3. **负责人批准内容：**[EVENT_DESIGN_DECISIONS.md](events/catalog/EVENT_DESIGN_DECISIONS.md) 是 DD-01～07 的唯一决定记录。批准的是方向与边界，不代表实现已经完成。
4. **正式事件卡内容：**[EVENT_DESIGN.md](events/catalog/EVENT_DESIGN.md) 是 46 个正式 Event ID 与玩家运行时间线的唯一目录；[EVENT_TECHNICAL_SPEC.md](events/catalog/EVENT_TECHNICAL_SPEC.md) 集中保存共通与逐卡技术字段。二者都不能覆盖已批准决定或运行时契约。
5. **新事件的审查、研究与接线：**分别遵循[玩法设计规范](events/standards/EVENT_GAMEPLAY_DESIGN.md)、[事件包开发规范](events/standards/EVENT_PACK_DEVELOPMENT.md)和[研究协议](research/RESEARCH_PROTOCOL.md)。
6. **使命身份、平衡与待办事项：**[MISSION_IDENTITY.md](events/catalog/MISSION_IDENTITY.md) 是带有未研究标记的项目工作矩阵，不是 SCP 正典或已批准阵容。[ROADMAP.md](current/ROADMAP.md)记录待决和延期事项；审计、样板与研究文件都不是决定来源。

出现冲突时，已批准 DD 约束设计方向，运行时契约描述项目承诺的行为，源码和测试决定当前可验证的实现状态。正式卡、研究和草稿不得暗中改变这些来源。

## Phase 历史位置

- **Phase 1：**历史离线分析与 CSV 位于 [research/phase1](research/phase1/)，数据是当时的模拟分析，不是当前服务器实测。
- **Phase 2–3：**当前目录没有独立的阶段历史档案；实现行为记录在现行架构和 API 文档中，不据此补造历史决策。
- **Phase 4：**事件样板外部研究与证据目录位于 [research/phase4](research/phase4/)，保留原研究问题、证据和置信度。
- **Phase 5：**五张研究样板位于 [events/samples](events/samples/)，作为非最终设计输入，不替换正式卡。
- **Phase 6.1：**负责人批准的 DD-01～07 保存在[决定记录](events/catalog/EVENT_DESIGN_DECISIONS.md)。
- **Phase 7 / 7.5：**正式卡内容审计与独立质量复核位于 [archive/phase7](archive/phase7/)，作为历史审查意见保留。
- **Phase 8：**逐卡研究与后续 Wave 输入位于 [research/phase8](research/phase8/)。
- **Phase 9：**Wave 候选与审查位于 [events/phase9/v2](events/phase9/v2/)；共同设计提案与研究之间的关系见 [Phase 9 工作索引](events/phase9/README.md)及 [research/phase9](research/phase9/)。

当前没有独立的 Phase 0、2、3 审计或研究档案；其他文档提及的阶段名称保留原有语境，不重建缺失结论。

## 旧路径迁移对照

下表记录仓库内已移动文件的新位置。文件内容没有因迁移而删除；相对链接已随位置调整。

| 旧路径 | 新位置 |
|---|---|
| docs/ARCHITECTURE.md、RUNTIME_CONTRACTS.md、API_REFERENCE.md、TESTING.md | docs/current/ |
| docs/ROADMAP.md、BALANCE_TELEMETRY.md、O4_PANEL.md | docs/current/ |
| analysis/OPEN_BALANCE_ISSUES.md | docs/current/OPEN_BALANCE_ISSUES.md |
| docs/EVENT_DESIGN.md、EVENT_DESIGN_DECISIONS.md、MISSION_IDENTITY.md | docs/events/catalog/；EVENT_DESIGN 的共通与逐卡技术字段另见同目录 EVENT_TECHNICAL_SPEC.md |
| docs/EVENT_GAMEPLAY_DESIGN.md、EVENT_PACK_DEVELOPMENT.md | docs/events/standards/ |
| docs/EVENT_GAMEPLAY_SAMPLES.md | docs/events/samples/ |
| docs/EVENT_RESEARCH_PROTOCOL.md | docs/research/RESEARCH_PROTOCOL.md |
| docs/event-design-v2/ | docs/events/phase9/v2/ |
| docs/PHASE9_JOINT_GAME_DESIGN_PROPOSAL.md | docs/events/phase9/PHASE9_JOINT_GAME_DESIGN_PROPOSAL.md |
| docs/research 下的 Phase 4 研究档案、证据索引、查询日志与综合分析 | docs/research/phase4/ |
| analysis/BALANCE_ANALYSIS_PHASE1.md 与三个 CSV | docs/research/phase1/ |
| docs/EVENT_CONTENT_AUDIT.md、EVENT_AUDIT_QUALITY_REVIEW.md | docs/archive/phase7/ |
