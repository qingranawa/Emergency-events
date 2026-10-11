# Phase 9 联合研究索引

日期：2026-10-11。状态：**研究输入；未批准、未实现、未实服验证**。

本目录整理 Phase 9 的游戏机制、MTF 使命、跨游戏转译、后续 Wave 输入，以及新增的《封锁程序》/回合节奏专题。它们供后续 Wave 使用，不替代最终 审查，也不修改 47 张正式事件卡、11 张 v2 草稿、已批准 DD-01～07 或任何生产模块。

## 文件

| 文件 | 用途 |
|---|---|
| [SCP_SL_ROUND_LOOP.md](SCP_SL_ROUND_LOOP.md) | 以当前公开版本为基准梳理阵营、回合阶段、设施机制和 M01～M05 边界 |
| [MTF_MISSION_AND_SKILL_RESEARCH.md](MTF_MISSION_AND_SKILL_RESEARCH.md) | 用 E11 替代测试检查 MTF 的独立使命与技能价值 |
| [CROSS_GAME_MECHANIC_TRANSLATION.md](CROSS_GAME_MECHANIC_TRANSLATION.md) | 比较 SCP:CB、SCP:5K、GTFO 与原著特遣队，只转译机制 |
| [LOCKDOWN_RESPONSE_AND_TEMPO.md](LOCKDOWN_RESPONSE_AND_TEMPO.md) | 对照 LRC、O4、封锁等级、ARI、MTF/AMTF、撤离/重收容与项目调度，并比较软窗口、人工核弹仲裁、局部门禁和全局封锁风险 |
| [SITE02_RESPONSE_MODEL_AND_PACING.md](SITE02_RESPONSE_MODEL_AND_PACING.md) | 重建 Site-02 分阶段响应流程，对比 SCP-106/008/096/079 专属程序，并评估 M01–M05、人口档与回合节奏 |
| [GAME_AND_PLUGIN_CASE_STUDIES.md](GAME_AND_PLUGIN_CASE_STUDIES.md) | 核对所列 SCP 游戏、多人模式、GTFO/L4D2 与六个插件的公开功能、实现证据和限制 |
| [LICENSE_RISK_REGISTER.md](LICENSE_RISK_REGISTER.md) | 登记 SCP 内容、第三方代码/资源与原创程序 MIT 发布目标的许可证风险 |
| [WAVE_INPUTS.md](WAVE_INPUTS.md) | 将研究结论变成后续 Wave 可执行的验证问题和停止条件 |

## 证据标签

- **官方游戏机制**：SCP:SL 官方 Wiki、Northwood 补丁说明或项目现有源码/契约。版本、服务器配置可能改变数值。
- **原著资料**：SCP Wiki 文章对其自身设定负责；SCP Wiki 是多作者、多 canon 创作，不将单篇文章说成整个 SCP 宇宙的唯一规范。
- **社区经验**：个别玩家或帖子/录像。仅作体验信号，不称作玩家总体共识。
- **项目事实**：当前仓库源码、正式契约和设计文档。接口存在不代表已有生产事件接入，更不代表功能已在服务器验证。
- **设计推论/原创提案**：由上述证据推导的玩法假设，均标为待负责人决定、待原型或待实服验证。

## 版本与证据限制

截至本研究日期，Steam 公告列出的最新稳定版为 14.2.7（2026-05-30）；官方 Wiki 首页仍显示 14.2.6，个别机制页也可能滞后。主波人数与间隔采用 14.2.0 补丁说明作公开默认值参考；DMS 数值采用 14.2.3 补丁说明校准，并以目标服务器实际配置为准。不要把项目 M02 cap 或计时扩展误当作原版默认。此前 Phase 9 研究中记录的 DMS 2.5 分钟/40 秒数值已在对应文件更正。

没有取得目标服务器近期、完整且未剪辑的整局录像，也没有项目服务器回放或行为遥测。本轮不声称做过现场体验或游戏内验证。社区讨论只用于定位争议，不用于计算发生率。所有插件侧建议均需 API 检查、地图核验与真实对局验证。

主要项目基线见 [ARCHITECTURE.md](../../current/ARCHITECTURE.md)、[RUNTIME_CONTRACTS.md](../../current/RUNTIME_CONTRACTS.md)、[Phase 8 研究](../phase8/PHASE9_DESIGN_INPUTS.md) 与 [现有联合设计提案](../../events/phase9/PHASE9_JOINT_GAME_DESIGN_PROPOSAL.md)。提案文件是既有未批准文档，本轮未修改。

**边界冲突记录：**既有未批准联合提案曾建议将 Eta-10 光学方案作为优先方向；Phase 9 当前明确要求 Eta-10 继续暂停（包括光学隔离），本轮研究以当前明确边界为准，不沿用该推荐、不重开设计，也未改写既有提案文件。

仓库的 `MISSION_IDENTITY.md` 把 22 个 MTF 身份都标为 `NOT RESEARCHED`，其中已有的使命摘要/分数是项目内部暂定整理，不作为原著事实。本轮引用外部 MTF 资料时只支持页面实际写出的任务描述。
