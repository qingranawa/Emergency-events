# Emergency Events 文档入口

本目录包含现行实现契约、正式事件卡、负责人批准决定、设计研究、历史审计和未批准提案。文档所在位置及其状态说明共同决定用途；研究、审计和草稿不会因归档或被引用而自动成为批准决定。

## 快速入口

| 要查找的内容 | 入口 |
|---|---|
| 当前 M01–M07 架构、模块契约、API、验证方法与待决事项 | [现行文档索引](current/README.md) |
| 47 张正式事件卡、DD-01～07、事件设计标准 | [事件文档索引](events/README.md) |
| Phase 1、4、8、9 研究及研究方法 | [研究档案索引](research/README.md) |
| Phase 7 / 7.5 历史审计 | [历史档案索引](archive/README.md) |
| Phase 9 Wave、v2 草稿、联合设计提案及跨 Wave 关系 | [Phase 9 工作索引](events/phase9/README.md) |

## 权威来源与冲突处理

不同资料回答不同问题，不能相互替代：

1. **实际实现情况：**以当前源码与测试为准。文档不能证明尚未接线或未验证的能力已经存在。
2. **模块行为、状态所有权与失败边界：**[RUNTIME_CONTRACTS.md](current/RUNTIME_CONTRACTS.md) 是规范性契约；[ARCHITECTURE.md](current/ARCHITECTURE.md) 提供系统总览；[API_REFERENCE.md](current/API_REFERENCE.md) 记录公开接口与字段。
3. **负责人批准内容：**[EVENT_DESIGN_DECISIONS.md](events/catalog/EVENT_DESIGN_DECISIONS.md) 是 DD-01～07 的唯一决定记录。批准的是方向与边界，不代表实现已经完成。
4. **正式事件卡内容：**[EVENT_DESIGN.md](events/catalog/EVENT_DESIGN.md) 是 47 个正式 Event ID 与玩家运行时间线的唯一目录；[EVENT_TECHNICAL_SPEC.md](events/catalog/EVENT_TECHNICAL_SPEC.md) 集中保存共通与逐卡技术字段。二者都不能覆盖已批准决定或运行时契约。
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
