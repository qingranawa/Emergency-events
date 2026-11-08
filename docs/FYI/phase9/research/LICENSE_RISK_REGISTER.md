# Phase 9 第三方与 SCP 内容许可证风险清单

核验日期：2026-10-11。目的：为后续开发保留“原创程序代码以 MIT 发布”的目标，并避免把 SCP Wiki 内容、第三方插件代码、预编译 DLL、地图示意图、音乐和游戏资产混成一个许可证判断。

**本清单不是法律意见，也不决定项目最终许可证。**SCP Wiki 自己的 [Licensing Guide](https://scp-wiki.wikidot.com/licensing-guide/noredirect/dummy) 明确建议 offsite 使用者在有疑问时联系该站 Licensing 队伍，而不要自行扮演许可判定者。此表用于建立审核问题和停止条件。

## 1. 先看当前项目状态

当前核验的 `D:\project\emergency-events` checkout 与 HEAD 根目录没有 LICENSE、COPYING 或 NOTICE 文件。负责人的“MIT 发布目标”目前尚未通过仓库根许可证文件表达。**本轮没有新增或改变许可证，也不宣称整个项目当前已是 MIT。**

未来若新增 MIT 文件，需要先清点项目内容，而不是把 MIT 标签贴到整份仓库后忽略 SCP 派生内容或第三方资源。

## 2. SCP Wiki 内容与程序代码要分层

SCP Wiki 的[许可指南](https://scp-wiki.wikidot.com/licensing-guide/noredirect/dummy)要求派生作品标明源站与具体文章/作者，并以 CC BY-SA 3.0 发布；该指南也说明 share-alike 允许他人按相同条件分享/改编。Wiki 的[图像使用政策](https://scp-wiki.wikidot.com/image-use-policy)说明站内默认 CC BY-SA 3.0，但图像/媒体还要看各自授权及来源。

本项目风险对象不只是一段直接复制的 SCP 条目文本，还包括：

- SCP-106/008/096/079 单篇文章的程序、设定、角色/实体名称与直接改编出的叙事描述。
- MTF、GOI、Site-02 等 SCP 宇宙表达及基于个别条目构造的任务/对话/Briefing。
- SCP Wiki 文章图片、角色立绘、图标、音频或其他第三方媒体。单篇图片可能有不同作者、来源和许可。
- SCP-CN 翻译文本。引用译文时除原作作者/文章外，还要查看翻译页面的作者归属，不要把译文当作无作者的通用文本。

**MIT 目标的研究处理建议：**技术代码与 SCP 叙事/资源分别清点、分别许可；若一份程序文件本身内嵌了明显 SCP 叙事表达、原文、翻译或资源，则不能只以“代码文件”名义自动归入 MIT。项目可讨论按文件/目录双许可或拆分独立数据包，但该结构是否满足 CC BY-SA 对派生作品的要求需要权利/许可审查，不能由本研究定案。仅引用链接并自行概括机制，风险远低于复制大段正文，但实际分发设计仍应留出处。

Wiki 来源：[Licensing Guide](https://scp-wiki.wikidot.com/licensing-guide/noredirect/dummy)、[Image Use 策略](https://scp-wiki.wikidot.com/image-use-policy)、[About the SCP Foundation](https://scp-wiki.wikidot.com/about-the-scp-foundation)、[Contact Staff / Licensing 队伍](https://scp-wiki.wikidot.com/contact-staff)。

## 3. 参考插件许可证与可用边界

仓库状态从 GitHub 仓库信息、当前默认分支 README/代码树、LICENSE 文件、release endpoint 核验。最后推送时间只描述 2026-10-11 当天可见的远程状态，未来会变更。

| 项目 | 2026-10-11 可见状态 | 许可证 / 风险 | 安全的研究用法 | 不应默认 |
|---|---|---|---|---|
| [AutoEvent](https://github.com/MedveMarci/AutoEvent) | main；最新 release 10.1.3；最后推送 2026-06-27；仓库含源码、README 列 26 个小游戏。 | LICENSE 标 MIT。仓库 README 另列 Harmony、LabApiExtensions、ProjectMER、SecretLabNAudio、Music 等依赖/文件；依赖及媒体不能因主插件 MIT 而默认同许可。其 README 说发布包含 ProjectMER.dll，但 ProjectMER 当前仓库未声明许可证。 | 研究独立模块/投票的产品结构；若未来复用代码，记录 commit SHA、保留 MIT notice 并逐项核对包内依赖和资源。 | 不整包复制 DLL、Music.zip、schematic 或第三方依赖到 EE release，再用 AutoEvent 主 LICENSE 覆盖。 |
| [AutoEvent_5KMode](https://github.com/SL-114514NM/AutoEvent_5KMode) | master；最新 release API 未返回 release；最后推送 2026-09-25；公开 69 个 C# 文件。README 中部分结局明确写成“计划”。 | GitHub 检测到 GPL-3.0，文件为 LICENSE.txt。复制/改写其代码并入同一分发物会引入强 copyleft/NOTICE/source 提供义务，可能与整个原创程序 MIT 目标冲突。其阵营、角色概念和程序代码也应分开审查。 | 只借鉴抽象设计问题，如目标并列、阵营愿景如何让玩家理解；重新独立实现，不复制文字/代码/图标。 | 不因仓库可读、没有 release 或代码由个人作者写就视为无许可/可 MIT。 |
| [RXSupportPlatform](https://github.com/RexlynYS/SCPSLPlugin-RXSupportPlatform) | main；最新 release 标签显示 “bata”；最后推送 2026-04-09；仓库只公开 README.md 与 RXSupportPlatform.dll，无源文件。README 标为 Beta 并称未来正式版公开源码。 | GitHub 未检测到 LICENSE；只有 DLL 不代表授予复制、改造、嵌入、再分发权。其 README 还使用 Anaxiar 制作的 schematic，并要求外部 AudioPlayer/ProjectMER 等依赖；每项分别有许可证。 | 只把文档当作插件维护者的部署声明样本。若考虑服务器端使用，应先询问作者授权并逐项核对地图、音乐和依赖许可。 | 不反编译/仿制二进制、复制其 ZYPT schematic、把提示语/音效带入 MIT 包，或把计划公开源码视为当前许可。 |
| [UncomplicatedCustomRoles](https://github.com/UncomplicatedCustomServer/UncomplicatedCustomRoles) | labapi；release v9.6.0；最后推送 2026-10-04；源码与 LICENSE 可见。 | LICENSE 为 AGPL-3.0。若复制或衍生其实现并分发，需按 AGPL 条款处理相应作品/源代码义务；整个项目继续用 MIT 的计划需先做兼容性分析。纯运行时依赖/插件交互是否形成衍生作品需由法律/许可负责人判断，不能在本文断定。 | 从文档学习角色配置、spawn lifecycle、validating 和 escape flow；保留“可配置能力”而独立设计。 | 不把 UCR 源码文件或其修改直接并入 Emergency 事件 MIT 源码，不把“插件 API 可调用”当许可证豁免。 |
| [UncomplicatedCustomTeams](https://github.com/UncomplicatedCustomServer/UncomplicatedCustomTeams) | main；release v2.1.1；最后推送 2026-08-07；源码与 LICENSE 可见。 | LICENSE 为 GPL-3.0。复制其 team-spawn 代码可能触发 GPL 分发义务；其执行目标还会替换 SCP:SL 默认 respawn teams，与 EE 保留原版 M02 波次的设计边界冲突。 | 可研究候选评估、spawn wave 配置和队伍读写模型；用它说明为什么“能替换波次”不等于本项目应该替换。 | 不复制源码进 EE；不把它接入目标服后声称仍保持 M02 原版阵营/选择/计时语义。 |
| [ProjectMER](https://github.com/Michal78900/ProjectMER) | master；release 2026.7.6.1；最后推送 2026-07-05；源码树有对象/示意图生成器，没有根 LICENSE 文件。README 声明 WIP。 | 没有显式许可时，默认不能假定有重用或分发权。公开可见源码、GitHub public 状态、已有 DLL/Release 均不自动等于 MIT/开源许可证。 | 只观察其公开页面/代码结构，或向作者取得明示许可；任何 schematic/map/纹理/音频另行清点作者与授权。 | 不复制源文件、API 实现、DLL、schematic、地图或资源到本项目分发。 |

官方 SCP:SL LabAPI 仓库本身公开显示 LGPL-3.0；官方 社区 服务器 Guidelines 还规定服务器修改需按要求报告 modded 状态、不能分发 Northwood Patreon 专属内容、不得暗示与 Northwood 的特殊关系。它们不是上述第三方仓库许可证的替代物，若未来分发插件或内容，应额外核对该时点的 SCP:SL EULA、社区 服务器 Guidelines 和对应依赖许可。[LabAPI](https://github.com/northwood-studios/LabAPI)、[社区 服务器 Guidelines](https://scpslgame.com/community-server-guidelines)、[SCP:SL EULA](https://scpslgame.com/EULA.pdf)

## 4. 许可证清点表建议

Phase 9 后续若选择代码/资产作为实现依赖，应维护单独资产登记，不要把第三方代码、游戏资产与 SCP 叙事内容混成“项目文件”：

| 字段 | 每个依赖/资产要记录 |
|---|---|
| 身份 | 名称、作者/维护者、来源 URL、精确 commit/tag/文件 hash。 |
| 用途 | 仅研究、服务器依赖、打包分发、截图/视频、程序代码、音频、地图/schematic、角色图像或叙事文字。 |
| 许可证证据 | LICENSE / 具体资产页面 / 作者书面许可；若无则标“未授许可”，而不是 待解决。 |
| 与 MIT 目标的关系 | 不使用、运行时依赖、单独分发、复制修改、派生嵌入；不确定时交许可审查。 |
| 归属与通知 | 原作者、源链接、许可证全文/notice、SCP 单篇作者和翻译作者、第三方媒体署名。 |
| 审核结果 | 可用于研究/运行/再发行/修改中的哪一种；批准者与核验日期。 |

## 5. 当前停止线与建议

- 本轮只链接、概括机制、核对公开许可元信息，没有复制第三方源码、DLL、地图、音频、SCP 原文或游戏资源。
- 参考某插件的抽象玩法，不等于复用其代码；若以 AutoEvent MIT 源码为候选，也需先处理其 bundled ProjectMER DLL、音乐和各依赖的独立许可。
- 当前仓库没有根 LICENSE，因此“原创程序 MIT”是目标而非可验证的当前发布状态；下一次许可证工作应先确定代码/叙事/资源边界，不在这份 Phase 9 研究里擅自新增许可证。
- SCP Wiki 指南对具体外部作品许可问题建议直接询问 Licensing 队伍；尤其是完整游戏插件/玩法数据与 MIT 二进制分发如何拆分，本文不作法律结论。

## 来源清单

- SCP：[Licensing Guide](https://scp-wiki.wikidot.com/licensing-guide/noredirect/dummy)、[Image Use 策略](https://scp-wiki.wikidot.com/image-use-policy)、[Contact Staff](https://scp-wiki.wikidot.com/contact-staff)。
- Northwood：[SCP:SL EULA](https://scpslgame.com/EULA.pdf)、[社区 服务器 Guidelines](https://scpslgame.com/community-server-guidelines)、[LabAPI](https://github.com/northwood-studios/LabAPI)。
- 插件：[AutoEvent LICENSE](https://github.com/MedveMarci/AutoEvent/blob/main/LICENSE)、[AutoEvent_5KMode LICENSE](https://github.com/SL-114514NM/AutoEvent_5KMode/blob/master/LICENSE.txt)、[RXSupportPlatform](https://github.com/RexlynYS/SCPSLPlugin-RXSupportPlatform)、[UCR LICENSE](https://github.com/UncomplicatedCustomServer/UncomplicatedCustomRoles/blob/labapi/LICENSE)、[UCT LICENSE](https://github.com/UncomplicatedCustomServer/UncomplicatedCustomTeams/blob/main/LICENSE)、[ProjectMER](https://github.com/Michal78900/ProjectMER)。
