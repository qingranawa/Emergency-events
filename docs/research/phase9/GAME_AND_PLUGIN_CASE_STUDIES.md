# Phase 9 跨游戏与插件案例研究

研究日期：2026-10-11。状态：**来源审查与设计转译；没有声称进行游戏内游玩或目标服测试**。

本文件把公开官方页面、开发者说明、仓库 README、可见源码结构和社区文档分成不同证据等级。商店宣传和 README 说明“开发者宣称了什么”；源码结构说明“仓库存在什么实现”；两者都不自动证明当前服务器安装、该功能在最新版本可运行，或玩家认为它好玩。

## 1. 证据等级与版本口径

| 等级 | 含义 | 本轮使用方式 |
|---|---|---|
| A | 原著页面、游戏开发者/官方公告、官方 Wiki、官方授权模组 API 文档。 | 支持设定与公开机制，不等于实际游玩观察。 |
| B | 公开仓库中的 README、版本页、源码树、可读实现代码。 | README 是维护者声明；实际代码只能证明当前分支中存在实现结构，不能证明目标服务器运行或质量。 |
| C | 社区 Wiki、服务器玩法指南、Steam 社区玩家页。 | 证明特定社区/服务器有该玩法样例；不代表标准或全体玩家体验。 |
| D | 本项目当前仓库契约。 | 仅用于项目自身事实边界。 |
| R | 本研究的设计推论。 | 供后续 Wave 比较，不能直接当作批准结论。 |

游戏版本：SCP:SL 采用 14.2.7 稳定公告，Warhead / DMS 细节结合 14.2.3 补丁和 14.2.6 官方 Wiki；SCP:CB 官方下载页列 1.3.11；SCP: Nine-Tailed Fox 的官方开发日志称 0.2.10 已修复若干单人/多人问题，0.3.0 仍在开发；SCP:CB Multiplayer 和 SCP:5K 以当前 Steam 页面产品描述为准，均不把商店介绍当源代码审查。GTFO 与 L4D2 没有在本轮绑定特定服务器/模组版本。

## 2. 游戏玩法参考：可借鉴什么，不应复制什么

| 游戏 | 可以核实的实际系统 | 可转译给 Emergency 事件 的设计问题 | 不可直接类比 |
|---|---|---|---|
| SCP: Containment Breach | 官方页面当前提供 1.3.11；单人玩家在设施崩溃中以逃脱/生存为主要体验，Epsilon-11 的到来是幸存者面临的新威胁/情境节点。 | 让设施信息不完整、危险程序和撤离抉择塑造“这是什么事故”的读场感；MTF 到场可以改变信息与行动窗口。 | 单人玩家不能代表 SCP:SL 的多人阵营生态。CB 的 E11 作为剧情压力，与 SCP:SL 中玩家扮演的 E11 波次不能等价。 |
| SCP: Nine-Tailed Fox | Steam 页面定义玩家为 Foxtrot-1 队长，任务是重新收容失控异常；官方 2025-10 开发日志宣布 SCRAMBLE Gear，并说明当时版本 0.2.10；同时明确 0.3.0 仍在开发。Steam 页面标注 Early Access、Single-player/Online PvP/Online Co-op 等产品功能。 | 关注队长决策、程序化反馈、异常收容过程是否被玩家看懂。开发日志中“containment progress status bar 会在距离太远时中止”的 0.3.0 介绍是未来功能示例，不能倒写为 0.2.10 已上线。 | 单人队长对 AI 队友的命令权不能移植为真人 16–45 人服务器的队伍控制。 |
| SCP: Containment Breach Multiplayer | 当前 Steam 页面说明含合作/多人 CB、最多 64 人、独立 Breach 模式 可扮演人员/异常体；页面当前列 9 个可玩 SCP，并有随机站点生成与地图编辑工具。 | 研究“不同阵营如何获得彼此冲突但可理解的回合目标”；地图变体能改变路线与玩家知识。 | 页面功能声明不证明每个模式的活跃度或高质量；大地图生成与 64 人容量不是本项目稳定运行能力。 |
| SCP:5K | Steam 页面列 1–6 人 Discover Program、多人合作/任务模式、战术射击、探查环境线索、收集/报告情报与弹药/资源等机制；不同模式有各自人数范围。 | 战术价值可以来自观察、路径推进、战斗声响、资源投入与“报告哪条情报”，而不只是角色装备。把任务信息变成需要队友传递的选择，比加一个普通武器更能区分专业行动。 | 商店功能描述是开发者产品页，不是当前所有模式完整性、平衡或 SCP:SL 实服机制的验证；其 PvE 战术节奏不能直接套到双方均由真人驱动的 SCP:SL。 |
| GMod Breach / RXSEND Breach | GMod Breach 是社区服务器模式集合；RXSEND Wiki 明确说自己是 Garry’s Mod 的服务器网络和回合制 SCP 模式，允许 D-Class、Scientists、SCP、军队等角色并按各自阵营目标求生；Steam 社区玩家指南描述部分服务器根据人数引入不同增援阵营。 | 阵营身份只有当它改变目标、敌我识别、胜利关系或协作权限时才有意义。不同服务器可通过角色/波次/目标组合塑造长局。 | 社区模式的规则、人口门槛和阵营配置不统一；不能将一份玩家指南当作 GMod 标准实现，也不能假定这些服务器逻辑适配原版 M02。 |
| GTFO | 官方站点将其定位为四人硬核合作恐怖射击，强调潜行、策略、团队；社区官方 Wiki 记录工具/武器选择、噪声引怪、弹药/医疗/工具补给和防守操作。 | 用资源与噪声成本迫使队友分工；一次开火/失败动作会改变整个团队的风险预算；这比“每个角色一项永久增益”更能支撑使命动作。 | 四人 PvE 可用失败重开或团队 TPK；SCP:SL 的 PvPvE 不可假设全队同意冒险、失败重开或统一服从队长。 |
| Left 4 Dead 2 AI Director | Valve 的 L4D2 官方介绍称 AI Director 2.0 可按玩家表现调整敌人数量、效果和声音，并程序化改变天气、世界物件和路径；Mike Booth 的 Valve 研究材料讨论随时调整戏剧强度。 | 学“根据玩家表现安排强弱起伏、留出安静与紧张峰值”，不是让每分钟都有压力。Director 应给玩家一段发挥机会，并允许节奏变化。 | L4D 的 AI Director 控制 PvE NPC、掉落与关卡节奏；M05 当前是事件候选/周期机制，不是追踪所有真人表现的动态难度系统。不能因想仿 Director 就暗中增加事件、刷敌人或强迫 Spawn。 |

来源： [SCP:CB 官方下载页](https://www.scpcbgame.com/index.html)、[SCP:NTF Steam 页面](https://store.steampowered.com/app/1304510/SCP_NineTailed_Fox/)、[SCP:NTF 官方开发日志](https://steamcommunity.com/app/1304510/announcements/)、[CB Multiplayer Steam 页面](https://store.steampowered.com/app/1782380/SCP_Containment_Breach_Multiplayer/)、[SCP:5K Steam 页面](https://store.steampowered.com/app/872670/SCP_5K/)、[RXSEND Breach Wiki](https://rxsendbreach.wiki.gg/)、[GMod Breach Steam Workshop](https://steamcommunity.com/workshop/filedetails/?id=862448114)、[RXSEND 社区指南](https://steamcommunity.com/sharedfiles/filedetails/?id=3256575768)、[GTFO 官方站](https://gtfothegame.com/)、[GTFO How to Play](https://gtfo.wiki.gg/wiki/How_to_play)、[Valve L4D2 AI Director 2.0 公告](https://www.l4d.com/blog/post.php?id=3729)、[Valve 研究出版物索引](https://www.valvesoftware.com/en/publications)。

## 3. 普通 E11 与专业 MTF 的功能边界

SCP:SL 原版 Epsilon-11 已是对 SCP 重收容/击杀、Scientist 救援、D-Class 处置/缴械押送、CI 战斗的广谱响应者。游戏自己还为 MTF 提供军衔、不同武器、身份信息和原生波次，所以单纯“更好的 MTF”会重复原版系统。

对照 SCP:5K 和 GTFO 之后，更有价值的专业差异不在于“枪更强”，而在于任务需要一种普通 E11 没理由具备的程序动作：判断污染能否接触、限制哪些路径、怎样保全情报、如何验证权限、目标是否已经失效、操作何时要让步给敌方反制。

| 专业使命形状 | 可能的玩家行为变化 | E11 替代失败条件 | 适合层级 |
|---|---|---|---|
| 危害隔离/清除 | 选择危险路径、隔开污染区、完成可中断清理并承担暴露风险。 | 没有真实污染事实或结果只统计 049-2 击杀时，E11 也能替代。 | 配置 + 一项 M07 技能；只有出现对手争夺目标时才升为 M05 事件。 |
| 证据与指挥链回收 | 追踪真实目标身份/现持有人，选择路线和交接对象。 | 没有稳定物品 identity / 保管权 provider 时只是跑去拿物品。 | 共享 Recovery 配置；若要多方争夺与核验才能独立 事件。 |
| 重型设施控制 | 同时面对多区、有武装人类对抗或设施资源被夺取，需要选定主攻/封控优先级。 | 只多几名同款枪手时，本质是增强版 E11 或额外波次。 | 任务配置；不凭名称新建独立事件或额外重生。 |
| 拓扑/现实异常 | 玩家要判断哪条路径可信、标注撤退路线、冒险探查异常连接。 | 若系统直接告诉真路、没有可读线索或敌方干扰，就只是导航收集。 | 高复杂度 事件，须先有可验证地图与稳定目标事实。 |
| 感知/信息危害 | 降低接触风险、报告有限线索、决定谁可以观察。 | 若技能等同全图透视/永久免疫或只是禁看屏幕，则没反制。 | 研究/暂停；Eta-10 仍由负责人暂缓。 |

项目当前 MISSION_IDENTITY 将 E11 作为标准响应基准，将 Beta-7、Nu-7、Alpha-1、Alpha-4、Delta-5、Zeta-9、Theta-90 等列为需研究的身份；该表自己标注全部为未研究身份，不能当作原著结论或正式阵容。DD-01 将 Nu-7 CBRN 独立事件改为 任务配置 方向；DD-07 暂停 QRT 独立事件；本研究均不重开这些决定。

## 4. 插件仓库：实现证据与定位

仓库元信息与公开 README/代码树在 2026-10-11 核验。下表“最后推送”和 release 取自 GitHub API 当日观察；未来会漂移。无源码/无许可证的事实仅限当前公开仓库，不推断作者未来是否发布。

| 项目 | 当日版本/分支/许可证 | 当前公开页面/代码能支持什么 | 证据限制与对本项目启发 |
|---|---|---|---|
| [AutoEvent](https://github.com/MedveMarci/AutoEvent) | main；latest release 10.1.3；最后推送 2026-06-27；MIT。 | README 将其定义为 LabAPI 小游戏插件并列 26 款模式，涵盖躲避、竞速、PvP、Nuke Run、感染等；仓库公开 200+ C# 文件。README 要求 ProjectMER、音频等依赖，并说发布包包括 ProjectMER.dll。 | 证明它擅长把标准回合改成可独立启动的小游戏，不证明适合“仍保留原版回合目标”的应急事件。可借鉴模块化加载/投票体验；不应照搬小玩法清单，也不能因主仓库 MIT 就认为每个地图/音乐/依赖都可 MIT 再发布。 |
| [AutoEvent_5KMode](https://github.com/SL-114514NM/AutoEvent_5KMode) | master；GitHub 未报告 latest release；最后推送 2026-09-25；GPL-3.0。 | README 声明这是用于大型服的 5K 模式，有多阵营、角色、物品、技能和多个结局；仓库存在事件回调、自定义角色、技能、物件/阵营代码。GOCDecryptHandler 和 SpatialRealityAnchoring 等源码文件可以定位实际实现方向。 | README 对某些结局明确写“打算”，文档自承角色/技能过强的缝合问题；没有 release 不等于代码不存在，也不证明所有结局稳定可玩。把它视为大型 faction sandbox 案例，而不是平衡或 lore 标准。不要复制 GPL 源码进 MIT 目标工程。 |
| [RXSupportPlatform](https://github.com/RexlynYS/SCPSLPlugin-RXSupportPlatform) | main；最后推送 2026-04-09；release tag 显示为 “bata”；无 GitHub 检测到的许可证。 | 当前仓库仅有 README 与 RXSupportPlatform.dll，无 C# 源码。README 标为 Beta，列出依赖、ProjectMER schematic 目录、出场音乐、传送倒计时/立即传送开关、平台范围等配置，并称未来正式版将公开源码。 | 只能确认维护者公开了这些安装与配置声明；不能独立审查碰撞、传送、安全区、死亡判定、cleanup、网络性能或许可。不要因拥有 DLL 就推定有复制/改造/再发行权。此插件定位接近入场/刷新展示，与本项目 M08 预留内容相邻；M08 不因此扩成设施封锁模块。 |
| [UncomplicatedCustomRoles](https://github.com/UncomplicatedCustomServer/UncomplicatedCustomRoles) | labapi；v9.6.0；最后推送 2026-10-04；AGPL-3.0。 | README 说明用 YAML 配置自定义角色；角色可调整生命、装备、阵营信息和能力，设置出生位置、概率、延时、上限、最低人口、可替换原版职业；还提供可逃脱及逃脱后角色转换。源码树有 SpawnBehaviour、EscapeController 等实现类型。 | 它解决的是“创建/调配自定义 Role”，不是任务设计；把特定 MTF 变成强度更高的 CustomRole 容易重复 E11、干扰 M02 选择或造成 stat-creep。使用其 API 也要单独审查运行时依赖与 AGPL 许可范围。 |
| [UncomplicatedCustomTeams](https://github.com/UncomplicatedCustomServer/UncomplicatedCustomTeams) | main；v2.1.1；最后推送 2026-08-07；GPL-3.0。 | README 定位为替换默认 respawn teams，可配置 custom squads、spawn waves/positions/roles、CASSIE/audio、spawn chance 和 player limits；TeamSpawner 源码包括候选队伍评估/随机/玩家选择/实例化流程。 | 能做自定义波次不意味着 Emergency 事件 可以替换或抢占原版波次。它与本项目 M02 保留原版队伍、Influence、Token、计时、选人、职业和出生边界直接冲突；只可学习配置分组，不可当作项目已有能力。 |
| [ProjectMER](https://github.com/Michal78900/ProjectMER) | master；release 2026.7.6.1；最后推送 2026-07-05；仓库未检测到 LICENSE 文件。 | README 将其称为 LabAPI 版 MapEditorReborn，允许生成/修改对象，能加载 Schematics/Maps；源码有 ObjectSpawner、SchematicObject、MapEditor events 等实现结构。 | README 自称 WIP。可用于研究新场景是否技术上有路径，但没有许可证就不能据“公开源码/有 release”推断允许代码或示意图再发布。其依赖资产、schematic 的作者/许可也要分开查。 |

上表的分支/提交与 release 是研究时点截图；仓库不会因为被列入本文件而成为 Emergency 事件 依赖。目标服兼容性、最新 LabAPI/EXILED 版本、插件冲突及服主使用情况没有在本轮实测。

## 5. 对 MTF / M07 / M05 组合的实际建议

不要让“每个 MTF 都有一个专属 事件”成为输出目标。较低复杂度、较能避免换皮的组合是：

| 条件 | 建议形式 | 真实玩法要求 |
|---|---|---|
| 只有一个角色/阵营/原生设施事实，但没有独立目标 | MTF 任务配置 或原版 E11 | 配置 改简报/行为边界/可选职责；不能另计胜负或抽走 M02 队伍。 |
| 任务有一个专业玩家操作，但目标仍由原版回合提供 | 配置 + 单项 M07 skill（未来接口提案） | 技能必须改变路线、时机或队友风险，并有代价、限时、可读反馈与反制。 |
| 目标是持续、能识别、会被双方争夺的独立现场事实，需要多人异步协作 | M05 事件 + 配置/Skill 组合 | M05 资格使用上游 Crisis AND mission fact；在 Candidate/Start/Commit 复核目标仍有效；对手能打断/绕行；清理自有资源后继续原版局。 |
| 目标不成立或 provider 不存在 | 不部署 / 只做普通 E11 | “没有这支队伍”是合法结果；不以事件卡数量或 roster 数量作为项目指标。 |

可能形成三条研究主线而不是三张模板 事件：

1. **污染应急：**Beta-7 配置 → 一项本地、可中断 Cleanse skill → 有且仅有实际 hazard 存在时才建立 M05 objective。M07 有的 Cleanse service 不是交互 UI；当前缺 M05 hazard provider 和 ParticipantLease。
2. **异常/情报回收：**Alpha-4 或 Delta-5 共享 Recovery/Interception 配置 → skill 用于短时标记、接收核验或交接窗口 → M05 只在目标保管权 事实真实且争夺存在时开任务。当前没有目标身份/保管 Provider，因此暂不形成生产卡。
3. **重型/拓扑响应：**Nu-7 或 Zeta-9/Theta-90 共享“区域/路线控制”配置 → skill 影响标记/撤离决策 → M05 只当地图真实改变/跨区威胁可观测时建 事件。该方向技术成本最高，地图事实与控制 lease 缺失，应晚于低成本档案验证。

这些组合均为 R 级设计推论；M07 当前范围不包含 MTF，M02 不提供波次 role override，M05 当前没有通用 任务 Fact 条件模型。要使用组合，必须先完成 负责人 对范围和 运行时 契约的评审。

## 6. 插件与跨游戏的总体判断

1. AutoEvent 证明“能做很多好玩的小游戏”与“能持续融入标准对局”是两个产品方向。本项目优先保留 SCP 的原生阵营/房间/胜负冲突，除非某个 事件 本身确实值得切到独立模式。
2. 5K、GTFO 的可借鉴处主要是决策和资源：报告什么、从哪个门走、何时开火、谁承担可中断交互。武器配置是次要的身份信号。
3. CB Multiplayer 与 GMod Breach 展示玩家可从异常、D-Class、Foundation、CI 多视角加入，但多阵营不自动产生公平目标；每个团队还需避免谁都能随时升级装备而制造过强新角色。
4. L4D2 的 Director 是“让玩家经历张弛节奏”的 AI 调度系统；M05 不能因此不断追踪战斗并补发事件。一个有效的响应机会可以自然跳过，回合仍应由原版推进。
5. UCR/UCT/ProjectMER 提供技术可能性样例，不提供本项目授权或契约。技术栈可实现不等于该玩法适合 16–45 人的 SCP:SL 回合。

## 来源清单

- 官方/游戏：[SCP:CB](https://www.scpcbgame.com/index.html)、[SCP:NTF](https://store.steampowered.com/app/1304510/SCP_NineTailed_Fox/)、[NTF 官方开发日志](https://steamcommunity.com/app/1304510/announcements/)、[CB Multiplayer](https://store.steampowered.com/app/1782380/SCP_Containment_Breach_Multiplayer/)、[SCP:5K](https://store.steampowered.com/app/872670/SCP_5K/)、[GTFO 官方站](https://gtfothegame.com/)、[GTFO How to Play](https://gtfo.wiki.gg/wiki/How_to_play)、[L4D2 AI Director 2.0](https://www.l4d.com/blog/post.php?id=3729)、[Valve Publications](https://www.valvesoftware.com/en/publications)。
- 社区模式：[RXSEND Breach Wiki](https://rxsendbreach.wiki.gg/)、[GMod Breach Workshop](https://steamcommunity.com/workshop/filedetails/?id=862448114)、[RXSEND 玩家指南](https://steamcommunity.com/sharedfiles/filedetails/?id=3256575768)。
- 插件：[AutoEvent](https://github.com/MedveMarci/AutoEvent)、[AutoEvent_5KMode](https://github.com/SL-114514NM/AutoEvent_5KMode)、[RXSupportPlatform](https://github.com/RexlynYS/SCPSLPlugin-RXSupportPlatform)、[UncomplicatedCustomRoles](https://github.com/UncomplicatedCustomServer/UncomplicatedCustomRoles)、[UncomplicatedCustomTeams](https://github.com/UncomplicatedCustomServer/UncomplicatedCustomTeams)、[ProjectMER](https://github.com/Michal78900/ProjectMER)。
