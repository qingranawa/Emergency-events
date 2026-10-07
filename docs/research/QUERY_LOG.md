# Phase 4 — Research Query Log

研究日：2026-10-07。只保留能回答五张 Sample 问题的查询方向。Google/Bing/站内 search snippets 仅用于发现原始页面；正式 Evidence 均尽量打开原始页面，见 [EVIDENCE_INDEX.md](EVIDENCE_INDEX.md)。

| Query ID | Research Question / Intent | Platform / Domain | Query / Search Direction | Useful? | Evidence IDs |
|---|---|---|---|---|---|
| QL-001 | 确认当前官方版本基线，识别 Wiki 延迟 | Northwood Steam / 官方 Wiki | `SCP Secret Laboratory 14.2.7 official release 2026`; 对比官方 Updates 索引 | 是；发现 14.2.7 公告与 Wiki 索引停在 14.2.5 | SL-001, SL-002 |
| QL-002 | 复活波次、Spectator 与等待成本 | SCP:SL Official Wiki | `Spawning Mechanics`, `Mini-Waves`, `Spectator`, `Mobile Task Force` | 是；确认原版队列及 config 敏感性 | SL-003, SL-004 |
| QL-003 | 五张样板依赖的区域、跑图和撤离窗口 | SCP:SL Official Wiki | `LCZ`, `HCZ`, `Entrance Zone`, `Surface Zone`, `Decontamination Process` | 是；布局有变化，不能静态推算 2–6 人移动时长 | SL-005 |
| QL-004 | Generator 与 079、黑障的关系 | SCP:SL Official Wiki | `SCP-079 recontainment Emergency Power Station 125 seconds`; `SCP-079 zone blackout` | 是；Generator 的原生作用是 079 收容链路 | SL-006, SL-007 |
| QL-005 | 区分原版 049/049-2 角色事实和事件污染 | SCP:SL Official Wiki | `SCP-049 resurrection`, `SCP-049-2 role`, `Victory Conditions` | 是；角色威胁和 M07 环境 WorldEffect 是不同层 | SL-008, SL-009, SL-014 |
| QL-006 | 验证目标物易手、调查点和门资源边界 | SCP:SL Official Wiki | `Inventory Mechanics throw`, `Workstation usage`, `Door Mechanics outdated` | 是；物件可投掷，Workstation 只是配件台，门页自承可能过时 | SL-010, SL-011, SL-012 |
| QL-007 | Tutorial 是否能被视为正常参战/不影响 Round End | SCP:SL Official Wiki | `Tutorial unused class`, `Victory Conditions` | 部分；确认 unused/RA spawn 和原版胜负条件，但自定义队/round-end 精确关系仍待源码/实服 | SL-013, SL-014 |
| QL-008 | E11/Beta-7/Nu-7 的原著职责与尺度 | SCP Wiki | `Task Forces Epsilon-11 Beta-7 Nu-7 mission CBRN` | 是；单一 MTF hub 明确给出可比任务描述；协作式 Canon 限制已记录 | LORE-001 |
| QL-009 | UIU 是调查单位还是武装入侵队 | SCP Wiki | `Unusual Incidents Unit Hub FBI paranormal cases`; `Groups of Interest UIU`; 个别 UIU file | 是；支持 paranormal casework 和特定合作场景，未找到默认 Site-02 管辖 | LORE-002, LORE-003, LORE-004 |
| QL-010 | 服务器是否做特殊队伍/事件，以及实际公开流程 | Server docs / public GitHub / server listing | `SCP:SL custom MTF event server plugin respawn waves`; 搜公开 readme、配置和服务器规则 | 部分；找到 mini-game、custom faction、old UIU replacement 和中文重度 mod server 声明，缺运营效果/时长数据 | SERVER-001..003, TECH-002, TECH-005..009 |
| QL-011 | 感染/生化机制怎样实装，是否有 Cleanse 先例 | GitHub plugin source | `SCP:SL LabAPI infection plugin 049-2 cure`; 检查 SCP-008-X | 部分；找到感染/治疗插件，但非 room contamination / interruptible cleansing 玩法 | TECH-008 |
| QL-012 | 黑障的支持性证据 | Steam / Reddit | `SCP SL blackout horror atmosphere zone blackout fun`; 查 079 blackout 讨论 | 是，但混合；有人希望更强恐怖感 | COMM-006, COMM-007 |
| QL-013 | 黑障的失败/反证搜索 | Steam / Reddit / plugin issue | `SCP SL blackout too dark annoying generator event early game`; `blackout inconvenience` | 是；找到过暗/不方便/缺 flashlight 会限制探索的反馈；历史版本为主 | COMM-006..008 |
| QL-014 | E11 目标指引是否能解决后期无目标感 | Reddit / Steam | `SCP SL MTF boring late game objective respawn`; `don't understand objective MTF` | 是，但样本弱；有“无计划冲锋”和“新人不懂阵营目标”个例，也有人认为入局未知更沉浸 | COMM-001..004 |
| QL-015 | 任务化可能带来的反面：原版就应保持自由/非竞技 | Reddit | `SCP Secret Laboratory event rounds don't fit base game`; `first phase only MTF drag` | 是；至少出现“事件应留给 modded server”与“MTF/CI 阶段拖沓”两类反对表达 | COMM-004, COMM-005 |
| QL-016 | 额外增援会不会加剧 SCP 无间歇承压 | Reddit | `SCP SL respawn problem SCP continuous waves mini wave pressure` | 是；一位 vanilla 25-player 玩家把 Mini-wave 体验描述为持续压力 | COMM-009 |
| QL-017 | 中文玩家社区对自定义 MTF、5K、事件的实际体验 | Bilibili、中文网页、公开服主资料 | `SCP秘密实验室 自定义MTF 特殊事件 服务器 评论`; `SCP:SL 5K 梦时镜服 MTF 广播`; `自创MTF 特殊刷新` | 部分；找到中文 5K 服务器视频页/频道和公开服主站，但原视频页抓取内部错误，无法观察完整对局/评论；不将搜索结果摘要入证据 | COVERAGE GAP；SERVER-003 仅 server listing |
| QL-018 | 中文公开服务器规则/运营范围 | scpslgame.cn / 中文公开服务器目录 | `SCP秘密实验室 服务器 插件 特殊事件 规则`; 检查服主频道与服务器条目 | 部分；找到中文服主频道及 Dream Cherry 服务器名录，但事件玩法细节仍 UNKNOWN | SERVER-003 |
| QL-019 | UIU Gameplay / Generic Gunmen 的技术先例 | GitHub plugin repos | `SCP SL UIU plugin investigation` / `UIU rescue squad EXILED` | 部分；只找到历史 NTF 替代支援队，不是调查事件；这也构成“UIU 可被轻易做成换皮 NTF”的反证 | TECH-009 |
| QL-020 | Door/light 共享资源和当前 API 风险 | GitHub / official Wiki | `SCP SL EXILED lights blackout lockdown plugin`; `Door Mechanics outdated` | 是；旧 Lights 插件可分别写灯/门，作者写“Works weird”；正式实现需租约/实服验证 | SL-012, TECH-003, TECH-004 |
| QL-021 | Counter-search：原版任务方向越明确是否一定越好 | Reddit / native baseline | 对照 late-game 求目标帖、新人目标困惑、phase-only 偏好、非竞技回复 | 形成反证：可增加 briefing，但不能自动把自由战斗改成必做清单 | COMM-001..005 |
| QL-022 | Counter-search：净化/危害目标可能站点化或挤压原版节奏 | GitHub / native / player reports | 对照短时可交互的 WorldEffect、感染插件和 respawn pressure；主动搜 `cleanup objective boring camping` | 未找到可作为普遍结论的同类社区样本；只得到设计风险推论 | TECH-008, COMM-009; INSUFFICIENT EVIDENCE |
| QL-023 | Counter-search：Nu-7 CBRN 是否自然不同于 Beta-7 | SCP Wiki / server practice | 同时检索 Beta-7 生化/化学/辐射范围与 Nu-7 battalion CBRN platoon / catastrophe remit | 是；找到职责重叠，独立 profile 边界不能用“更重装备”证明 | LORE-001 |
| QL-024 | Counter-search：UIU 是否具有 Site-02 扣押/取证权限 | SCP Wiki / event/plugin precedent | UIU Hub、GOI 页面、个案与 UIU 插件公开资料；反查 explicit jurisdiction | 部分；Lore 有 paranormal investigation 与具体合作场景，无普遍授权；插件只做 NTF replacement | LORE-002..004, TECH-009 |
| QL-025 | Counter-search：Blackout 全设施/Generator 修复可能误导或劫持玩家 | Native mechanics / technical / player feedback | 核对 Generator=079 recontain；黑暗支持与反对帖；旧 blackout plugin 依赖三台 Generator | 是；形成强事实反证与方向相反的玩家意见，不能复用“发电机恢复电力”语义 | SL-006..007, COMM-006..008, TECH-004 |
| QL-026 | 049-2/感染体验是否有角色玩家正反反馈 | Reddit / SCP-049-2 | `SCP Secret Laboratory zombies boring 049-2 fun kill themselves`; 打开“Zombies are boring”原讨论 | 是；同一帖内有玩法单调/自杀退出投诉，也有僵尸 Horde 有效且好玩的反对意见；不能据此估算退出率 | COMM-010 |
| QL-027 | YouTube 对 custom MTF、049 infection 与 blackout 的视频案例 | YouTube / international video | `SCP Secret Laboratory custom MTF event server`; `049 infection server event`; `blackout server event` | 原站结果页被在线抓取限流，未能打开视频/描述/评论；搜索结果未作为正式证据 | ACCESS LIMITATION; no Evidence ID |

## Access Limits

- Bilibili 搜索可发现中文 SCP:SL 5K、自创阵营及特殊事件材料，但打开多个原始视频页均返回内部错误；无法观看全片或读取完整评论。搜索页/snippet 未进入 Evidence Index。
- YouTube 的原站搜索结果页被在线抓取限流，未能验证视频、描述或评论；搜索摘要未进入 Evidence Index。
- Steam 一条 079 blackout 讨论页反复返回 Internal Error；未用它作证据。另有已可访问的 Steam 黑暗/全黑提案讨论，仅用于历史单帖反馈。
- Discord 只检查公开页面/说明，没有访问私人服务器或需登录频道。
- 未找到可核验的现代服务器运行时长、样本量、玩家满意度、失败/滥用日志；服务器实践证据低置信。
