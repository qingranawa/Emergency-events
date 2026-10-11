# SCP:SL 实际回合循环与 Emergency 事件 接入边界

研究日期：2026-10-11。官方 Wiki 与服务器设置会随版本更新。

## 1. 研究结论

SCP:SL 的核心不是“基金会刷出一支队伍，然后做完任务”，而是**不对称 PvPvE 战斗、有限的重生波次、阵营目标冲突、空间路线竞争，以及原版规则逐步压缩回合空间**。专业 MTF 如果只换装备、广播或身份名，通常仍是 E11 已做的工作。真正改变体验的设计必须改变某方的选择、对抗方的应对方式，或玩家可获得/失去的信息。

原版的“收容应急”与游戏的“回合节奏”并不等价。基金会设定允许逐级评估和调度；游戏必须让 SCP、Chaos、MTF、Scientist、D-Class 都有行动窗口，并保留正常撤离与结算。项目不能因为设定上响应合理，就冻结玩家已经掌握的原版选择。

## 2. 可核实的回合骨架

| 阶段 | 原版/项目事实 | 设计含义 |
|---|---|---|
| 开局与设施探索 | SCP 与人类从不同区域开始。玩家拿卡、找装备、使用门/电梯/检查站，并沿随机或配置产生的路线探索。SCP-914 是高价值但会让玩家聚集和暴露的物品转换点。 | 事件不要要求所有人停下来围着插件交互点；房间和路线不能仅按一张固定地图推断。 |
| 早期冲突 | SCP、人类与设施控制能力在主要重生波前争夺路线、物资和控制点；个体遭遇可能比“目标任务”更有即时价值。 | 小人口时参与者死亡成本高，长时间站点任务会稀释正常 PvP。 |
| 主要 Respawn Wave | 官方 14.2.0 说明将默认主波间隔从 300 秒调到 330 秒、默认出生比例由 75% 降到 65%；MTF 队内军衔按比例分布。官方说明称这是为避免对 SCP 队伍造成过强波次压力。实际值受服务器配置影响。 | 这是核心阵营节奏。EE 不应增加计划人数、改换原版候选、职业、装备或出生流程。 |
| 中盘 | MTF/Chaos 主波加入，战场人数和枪战强度变化；SCP 可能争取击退一波、拖延或抢占出口，人类需要协作、补给、转线并决定是否撤离。官方胜负条件依生还阵营与逃脱结果判定。 | 主波不是 事件 参与者池。不要留人、抽走整波，或让插件覆盖胜负事实。 |
| 地下空间压缩 | LCZ 净化程序按时间关闭区域；核弹可摧毁地下区域并迫使玩家撤往地表。它们是原版回合时钟，不是任意可逆插件计时器。 | 事件必须承认区域消失和路线改变；不能用“清理”把已发生的原版事实还原。 |
| 地表残局 | Surface 同时承担 MTF/CI 出生、科学家与 D-Class 逃脱、核弹控制和队伍遭遇。它是核爆后唯一仍开放的区域。 | 全面封锁地表会切断出生、逃脱和残局战斗，影响明显大于单一房间门禁。 |
| 无重生残局 | SCP:SL 14.2.3 补丁将 DMS 默认进度设为 240 秒；取得新重生波时进度重置为 210 秒，Mini-Wave 会增加 60 秒进度。最终核弹倒数开始后，重生暂停且该倒数不可停止。 | DMS 是反拖局机制。必须与人工启动区分，任何保护窗口不得延后、取消或重置它。目标服值仍需按服务器版本/配置确认。 |

来源：[14.2.0 Respawn 补丁说明](https://en.scpslgame.com/index.php?title=Updates%2F14.2.0)、[14.2.3 DMS 数值修订](https://en.scpslgame.com/index.php?title=Updates%2F14.2.3)、[胜负条件](https://en.scpslgame.com/index.php?title=Victory_Conditions)、[净化流程](https://en.scpslgame.com/index.php?title=Decontamination_Process)、[Warhead / Dead Man’s Switch](https://en.scpslgame.com/index.php?title=Warhead_Detonation)、[Surface Zone](https://en.scpslgame.com/index.php?title=Surface_Zone)。最新稳定版公告：[SCP:SL 14.2.7](https://store.steampowered.com/oldnews/?appgroupname=SCP%3A+Secret+Laboratory&appids=700330&enddate=1793516400&feed=steam_community_announcements&headlines=1)。

## 3. 玩法锚点：原版已提供的风险与反制

- **079 的设施权力是双方可争夺的信息资源。** 079 借摄像头移动和观察，可锁门、黑灯并推进设施控制目标；玩家可在相应发电站中断其控制。玩家能听到/观察到部分能力线索。因而插件门禁若要共存，需要资源所有权与优先级规则，不能假设自己可以覆盖 079。
- **2176 是局部电子反制范例。** 它能影响区域电子设备并中断某些 079 门禁/断电行为。此处借鉴的是“能识别、能应对、代价明确”，不是把 2176 当成已经能解除插件门禁的通用 API。
- **1344 的侦察力有可见代价。** 透视能力会牺牲使用者视力并给对手线索。专业技能可以改变信息收益，但应让其他人能识别和反制。
- **SCP-914 的价值来自风险集中和物品取舍。** 玩家可以投入物品换取不确定结果；更新说明还特意调整配方，减少玩家在房间内长时间循环尝试的情况。
- **Warhead 既是空间迁移，也是残局推进。** 人工启动有明确控制点和可读广播；Dead Man’s Switch 则是重生耗尽后的自动终局保险。两者功能相似但权威和可中断性不同。

来源：[SCP-079](https://en.scpslgame.com/index.php?title=SCP-079)、[SCP-2176](https://en.scpslgame.com/index.php?stable=1&title=SCP-2176)、[SCP-1344](https://en.scpslgame.com/index.php?title=SCP-1344)、[SCP-914](https://en.scpslgame.com/index.php?stable=1&title=SCP-914)、[14.2.0 SCP-914 设计说明](https://en.scpslgame.com/index.php?title=Updates%2F14.2.0)。

## 4. 阵营体验的设计约束

官方 MTF 说明中，Epsilon-11 负责重收容或终止 SCP、营救剩余科学家，并处理其他威胁。人类侧还要考虑 D-Class 是否逃脱或被 Chaos 带走，SCP 侧要在持续增援下行动，Chaos 与基金会存在直接对抗。当前官方胜负条件不要求 MTF 事件完成某个插件任务。

因此建议用“选择差异”而非“任务名差异”检查专业单位：特殊能力至少要让玩家采取另一种路线/时机/风险方案，且对手需要作出可理解的反应。若把该队替换为普通 E11 后仍完全同样移动、射击、守门和撤离，则该卡应优先考虑改为 E11 的响应 配置 或暂停独立 事件。

官方资料：[MTF / Epsilon-11](https://en.scpslgame.com/index.php?title=Mobile_Task_Force)、[D-Class](https://en.scpslgame.com/index.php?title=Class-D)、[Scientist](https://en.scpslgame.com/index.php?title=Scientist)、[Chaos Insurgency](https://en.scpslgame.com/index.php?title=Chaos_Insurgency)、[胜负条件](https://en.scpslgame.com/index.php?title=Victory_Conditions)。

## 5. 项目映射与边界

- **M01** 锁定开局人口档位和开局编制；开局结构不能为 MTF 事件 腾出隐藏队伍槽。
- **M02** 保留原版 MTF/CI 阵营、Influence、Respawn Token、计时、玩家选择、职业/装备/出生；EE 当前可禁用 Mini-Wave、按锁定人口档截断人数（E/D/C/B/A cap=6/6/8/14/18）、记波次事实并在原版重置后施加一次性 Timer Extension。人数 cap 是“最多”，不是要求多刷人。M03 默认每 30 秒周期评估并可在 主要 Wave 后补算；这不是 M05 必须出事件的倒计时。
- **M03** 从快照计算 D-LRC Response Score、Control 和 FinalLevel；不要把它当作危机严重度或全局派遣命令。
- **M04** 发布独立 Active/Resolved Crisis Tags 与 Episode，没有通用 Severity 字段。
- **M04.5** FDI 只表示设施秩序扰动，当前用来影响普通 SUPPORT 仲裁；不是收容级别，不可替代危机。
- **M05** 在 M01–M04.5 事实之上筛选/选择声明式事件候选；专业响应依 Response Level、危机 Tag/Episode、人口/人员和 FacilityState。候选合格不代表会开始，更不代表每局必须出事件。
- **M07** 拥有角色能力、HUD、modifier/effect 生命周期。已存在能力可重用；新的 MTF 技能、门/光 lease、异常环境和事件执行都必须标“提案/待验证”。
- **M08** 保留为未来独立 Spawn Presentation 模块，本轮不开发；不属于设施控制或回合节奏机制。

与当前 M02、D-LRC、Crisis、M05 契约详见 [RUNTIME_CONTRACTS.md](../../current/RUNTIME_CONTRACTS.md) 与 [ARCHITECTURE.md](../../current/ARCHITECTURE.md)。设施正式数据来源尚不完整，见本目录的 [封锁响应专题](LOCKDOWN_RESPONSE_AND_TEMPO.md)。

## 6. 实证缺口

本轮没有找到可审查的目标服务器近期完整未剪辑对局，也没有目标服务器的波次存活率、事件接受率、退出率、DMS 触发时间或玩家等待时间数据。公开视频通常有剪辑、标题包装或版本不明；个别社区意见对“等待太久”“残局紧张”也相互冲突。因此本研究能够判断机制冲突与设计风险，不能声称方案已证明有趣或已适配目标服。
