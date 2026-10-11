# FOUNDATION_E11_SWEEP — Site emergency response

**Draft status：GAMEPLAY COMPLETE（文档候选）· NOT APPROVED · NOT RUNTIME READY · NOT PRODUCTION READY**
**Content Treatment：REWORK（proposal; formal Phase 7 verdict remains REWORK）** · **Framework Strategy：SHARED（spawn / brief / participant primitives）** · **Deployment Frequency：STANDARD（proposal; M05/Owner pending）**

本稿只提议 E11 事件的玩家体验。它不覆盖正式卡，不把 E11 定义成普通巡逻队，也不代表新的 M05 条件或 Event Pack 已实现。Gameplay Complete 只表示玩家流程可按本文复述；部署事实、出生安全、M02 参与者契约与玩家可读性仍未验证。

## 1. 设计摘要

### Event Overview / Situation

E11 只在 M05 根据真实上游局势选定一个已批准的 Foundation 应急响应时才有部署理由。事件不得自行生成 breach、危险、敌人、受阻通路或人员求援；目前仓库没有冻结 E11 专属的 M05 响应事实或完整 eligibility provider，因此该前提仍为 **PENDING**，不能据本稿自动排程。

玩家出现后加入这一局本来就存在的 Foundation 战斗。E11 不创建全图搜索目标；没有可信的局部情报时，玩家靠实际门、走廊、交火、目视与同阵营报告判断如何推进。局部通路没有事件级“控制进度”，只有当前是否实际可走。

### Deployment Reason / Why E11

**SOURCE FACT：**Phase 8 索引的 Task Forces Hub 将 Epsilon-11 描述为内部站点安保支援，在标准协议失效、多重 breach 风险下部署，并受更高层行动安全约束。它支持“设施应急响应”，不支持把 E11 说成无条件承担所有特殊任务的普通增援。[P8-LORE-001]

**DESIGN PROPOSAL：**E11 的价值是以短 Brief 将增援直接接入当前 Foundation 战斗。若玩家在真实交火中解除了一段路线上的即时阻碍，可以继续沿该路行动；这只是玩家实际经历，不是插件计量的“局部控制”或额外胜利目标。E11 不负责专业危害净化、证据管辖争议、异常网络或拓扑异常。普通 MTF 原版战斗始终是主线。

**为什么不是 QRT：**DD-07 已批准暂停 QRT 独立事件，保留 Event ID 与单位身份；未来 Response Profile 仍未批准。E11 不吸收或重写 QRT，也不把“快速”名称当成当前事件的部署依据。详见 [QRT Review](FOUNDATION_QRT_REVIEW.md)。

**为什么不是 Nu-7 Infantry：**本提案只把 E11 写作接入一场现有 Foundation 响应的有限入场与战斗，不声称承担设施级行动规模。规模/火力不能单独证明玩法区分；Nu-7 Infantry 自身仍需按正式卡和实际 M05 条件审查。Nu-7 CBRN 独立事件依 DD-01 仍暂停。[P8-LORE-001; DD-01]

### Mission Doctrine

- **Priority：**与当前 Foundation 队友会合并参加原版战斗；按现场危险选择一条真实可行路线。
- **Avoid：**追逐没有当前线索的最后一只 SCP；把每名玩家绑进额外 Objective；声称某区域已被插件控制；替任何单位制定 D-Class 处置政策。
- **Escalate When：**敌对玩家实际压住通路或重新进入已通过的路线；玩家可交战、绕行或暂缓推进。
- **Withdraw When：**无安全可走路线、原部署前提失效或队员无法继续。退出事件任务只结束事件 Brief/临时资源；活着的 E11 仍留在原版回合中。

### Primary Mission / Scope

**Primary Mission：**加入现场 Foundation 响应并参加正常收容战斗。玩家可选择从真实可走路线进入、观察门后、交战或绕行；没有事件级必做 Objective、路线控制计量或“通行成功”提交动作。

**Optional Assistance：**遇到愿意同行的 Scientist 或 Facility Guard 时，可提供掩护并一起走一条实际可用路线。同行者拒绝、离开、死亡或走向别处，都不影响 E11 参加战斗；本稿不把同行记成必做任务或由插件判定的结算条件。

**Out of Scope：**全图 SCP 清零；长时间守点；强制撤离；污染 Cleanse；D-Class 接应、处决、拘留、关系或权限规则；替原版 Round Outcome 宣布赢家。

## 2. 玩家简报与信息流

### Player Brief 示例

> **你已加入本轮 Foundation 响应。按现场可走路线进入设施并支援当前战斗。简报不提供经验证的敌人位置或安全路线；以现场观察和同阵营报告为准。可选协助不影响主线。**

该 Brief 只陈述玩家已被编入 Foundation 响应这一事实。它不声称 Site-02 正有多处 breach，也不提供未经验证的“安全入口”“最后报告房间”或实时敌人坐标。若响应来源、RoundId 或部署仍有效性无法验证，事件不得启动；若只是局部报告缺失，则省略报告，玩家仍按原版战斗行动。

### 信息来源、准确度与失效

| 来源 | 玩家可见内容 | 准确度与失效规则 |
|---|---|---|
| 事件 Brief | 自己是本轮 E11 Foundation responder；应加入当前 Foundation 战斗。 | 只在 M05 响应选择和玩家部署均通过同轮验证时显示。它不包含额外现场情报。 |
| 玩家直接观察 | 当前视线中的门、走廊、敌我、倒地者、交火和实际可走路线。 | 局部、当下；遮挡、门状态或玩家移动后需重新确认。观察不生成全图标记。 |
| 同阵营口头/无线电报告 | 报告者称看到的区域、路线、对象和报告时间。 | 属于队友报告而非插件确认；越过时应标为 last-known。没有位置或观察时间的报告不得转成地图目标。 |
| 上游结构化报告（未来） | 只有能给出同一 RoundId、事实来源、观察时间和有效期的 M05 上游事实才可被显示。 | 当前 E11 没有已实现的局部威胁报告 Provider。过期、轮次不符或上游明确撤销时，若玩家正在看到对应提示，发一条“上一条现场报告已失效；以现场为准”后撤下该提示；不得用旧坐标追踪目标。 |

队伍可描述“哪一区、哪条路、何时看到”。Shared HUD 若承载 Brief，只显示本队初始使命或报告原文和时间，不做任务日志、房间扫描列表、敌人雷达或虚构的通路状态。插件目前没有本事件情报 Provider；没有可信报告时不显示报告条目。

## 3. Gameplay Walkthrough

两条 walkthrough 是不同的设计局势，用来检查玩家下一步是否明确；不是 M05 触发条件、服务器事实或实测结果。出生点与 Surface/Entrance 路线仍须目标服逐图验证。

### Walkthrough A — 入口交火、路上遇到自愿同行者

1. **部署与简报：**在真实的 M05 Foundation 响应被选中、同轮事实仍有效且安全出生完成后，E11 收到上面的短 Brief。若当前系统不能证明响应理由，不生成任务实例；若没有局部报告，简报也不补造地点。
2. **出生后第一分钟：**玩家确认队友和现有装备，观察出生点周围实际门、交火和可走出口。入口附近听到/看到战斗时，队伍先从掩体观察，按原版武器和门的能力掩护、交战或退到另一条确实可走的路线。若无敌情，直接加入最近的 Foundation 战斗；没有必须点击的插件对象。
3. **路上接触：**若遇到仍在行动的 Scientist 或 Facility Guard，E11 可用语音说明自己要走的实际路线并提供掩护。对方自行决定跟随；队伍不等候强制集合、不传送、不建立 D-Class 命令。
4. **即时威胁：**遇到敌对角色就按原版战斗；敌人离开视线或路线受压时，队伍重新观察、换实际路线或继续交战。事件不显示追踪点，也不要求清理其他楼层。
5. **结束局部意图：**通过路线后继续原版收容战斗。即使同行者拒绝、离开或队伍没到达其目的地，也没有 Objective 失败或战斗禁令；团队仍以原版角色、装备、生命和阵营状态行动。

### Walkthrough B — 旧报告失效、通路受阻且 M02 原版增援到来

1. **部署与简报：**玩家仍只收到已验证的 Foundation 响应身份，不因旧报告直接获得敌人位置。若未来 Provider 提供了带 RoundId 与观察时间的路线报告，它必须显式显示为“最后报告”而非当前坐标。
2. **出生后第一分钟：**队员按真实出口向设施推进，但发现所选门不可通或门后正在交火。报告与现场冲突时，现场优先；队伍不尝试完成一个已失效的事件 waypoint，改为守住掩体、交战、等待可行窗口或选一条当前确实能走的路线。
3. **新一轮原版增援：**M02 按原版计时、Influence、Respawn Token 与玩家选择处理 Primary Wave。E11 不提前锁定 Spectator、不扩大或延迟该波次，也不要求正在战斗的 E11 等增援。新生成的原版 MTF 可按原版状态加入；Event 不预先扣人或改变选人。
4. **目标/信息失效：**若上游报告撤销、轮次改变或超过其有效期，Owned Brief/报告提示撤下。队伍继续对付视野内威胁；没有新事实时不搜索旧坐标。
5. **结束：**局部路线无法打开时，只能记录为玩家未能通过/自行绕行；没有插件“控制度”可失败或回滚。E11 继续正常战斗，若本轮结束则由原版胜负与 Round End 决定。

### 玩家动作契约（设计层）

| 动作 | 触发 → 行动 → 对象/地点 | 时间与中断 | 玩家反馈 / 结果 |
|---|---|---|---|
| 观察并选路 | 出生或到达岔路 → 查看/聆听当前敌我、门和走廊 → 实际所在位置 | 即时、可随时转向；交火可迫使玩家停下或绕行 | 玩家按原版信息决定继续、交战或绕路；不向插件提交控制进度。 |
| 原版战斗 | 看到/遭遇真实敌对角色 → 使用现有装备交战 → 当前接触区域 | 由原版伤害、弹药和角色规则决定；死亡会自然停止该玩家行动 | 真实角色状态改变；不自动确认本层已安全。 |
| 可选同行 | 遇见愿意同行的 Foundation personnel → 口头报告当前路线并提供掩护 → 真实可走通路 | 随时可拒绝或离开；战斗、死亡、路线改变均可中止 | 同行只发生于玩家实际移动；不传送、不作任务失败、不改身份。 |

上述动作没有事件专属交互键、扫描器、长时间站点或全图搜索。若未来要显示路线提示，必须有来源、RoundId、观察时间和有效期；否则不给路线标记。

## 4. 对抗、分支与结果

### Opposition / Counterplay

非击杀反制来自真实设施与玩家选择：敌人可占据门后、重占刚清过的走廊、切断队伍观察线、迫使队伍绕行；危险也可能让原本愿意同行的人员改变主意。Foundation 队伍可反过来以另一条实际通路避免正面交火。反方不需要生成专属道具，E11 也不能对拒绝接应者施加惩罚。

### Branches

1. **入口可用、路线没有可见威胁：**直接进入并加入现场 Foundation 战斗；不得生成空 waypoint 或要求玩家找插件目标。
2. **入口/路线受压或门不可走：**现场观察、正常交战、等待窗口或走一条真实可达路线；不能自动开门，也不将路线失败记成可回滚的控制点失败。
3. **遇到 Foundation personnel：**可以自愿同行；对方可拒绝、分开、死亡或自然逃脱。D-Class 不属于 E11 额外目标，严格遵守 DD-03。
4. **Brief/报告过期或目标消失：**撤下对应 Event-owned 提示，玩家依当前视线行动；不追逐已失效目标，也不因此结束玩家的原版战斗。
5. **新的原版 MTF Primary Wave 到来：**M02 依原版选择与计时处理。E11 不预扣 Spectator、不扩大/延迟 Wave。若事件参与者选择与 M02 冲突，缺少 ParticipantLease 时 E11 不得开始或须失败回滚 reservation；不得拖延原版波次。
6. **没有可选协助对象或玩家不接应：**这是正常流程；E11 继续 Foundation 收容行动，没有失败惩罚或强制撤离。

### Success / Failure 与四种结果

| 轴 | E11 候选语义 |
|---|---|
| Objective Success / Failure | 没有 Event-scored 的必做 Objective，因此不会因没清完路线、没遇到对象或无人同行而判失败。路线通行是玩家直接观察到的当前状态，不是插件控制计数。 |
| Event Completed / Aborted / Expired | Event 的有限工作是验证部署并交付一次 Brief；Brief 已交付、其短期 owner-scoped 提示清理后即可 Completed，参与者继续原版战斗。事实失效/回合切换导致无法选择或出生为 Expired；reservation、出生或发布 Brief 失败为 Aborted 并释放仅属本 Event 的资源。具体实例生命周期 contract 尚不存在。 |
| Participant Survival / Withdrawal | 参与者死亡、断线、退出或转换身份均依原版/M02 状态处理；退出提示不移除仍活着的 E11，也不把其他队员一起判负。自愿同行人员保持其原生角色。 |
| Vanilla Round Victory / Round End | 不直接更改 Winner、Round End、Influence、Respawn Token、计时、玩家选择或 M02 波次。真实逃脱、死亡、击杀等仍由原版结算读取。[APPROVED PROJECT DECISION：DD-06] |
| Temporary Resources | Brief/可选报告只由自己的 `RoundId + EventInstanceId + owner` 清理；不能清其他 HUD/WorldEffect owner。部署或 Brief 失败释放自己的临时 reservation；ParticipantLease 未有契约前不能自行预留玩家。 |
| Target / Context Loss | 没有任务目标需“失败清理”；若部署事实或报告失效，只撤销相关提示/启动，不撤销门、击杀、逃脱或其他真实游戏状态。 |

**World Impact：**Event 不直接改写世界状态。玩家真实击杀、门状态与自愿同行者的原版逃脱继续由游戏规则处理；Event 不保存可回滚的旧房间快照，也不把“简报送达”当成世界变化。

**Anti-Stall：**无 waypoint、全图扫描、最后一名 SCP 搜索或持续驻点；局部路线不通可直接换路/继续战斗；人员不同行也完全可玩。Brief 不是待办事项，不能阻止 Round End。提示释放与 EventInstance 时序仍依未实现的 Event Pack lifecycle contract。

**Stall Risk：LOW–MEDIUM。**路线和地图差异会增加移动风险；没有固定任务物、长站点或无限追踪条件。Surface/Entrance 的路线安全仍需要目标服验证。

## 5. 身份、SL Anchors 与相似性

- **Signature Mechanic：**有限范围的态势感知与自适应清扫，不是新技能。
- **Primary Gameplay Verb：**Sweep。**Secondary Verbs：**Secure、Observe、Escort。
- **Difference From Similar Events：**E11 是加入当前 Foundation 战斗的有限站点应急方向；Beta-7 只在真实环境危害成立时处置房间效果；QRT 独立事件依 DD-07 暂停、Response Profile 未批准；Nu-7 Infantry 的设施级规模不由本稿复制，Nu-7 CBRN 依 DD-01 继续暂停。E11 不宣称拥有更快波次或更高火力。
- **SL Anchors：**`NATIVE SL FACT`：MTF、Surface/Entrance、Room、Door、原生 SCP/敌对玩家、Scientist/Facility Guard、真实战斗与原版 Escape/回合结果。`PLUGIN REPRESENTATION`：短 E11 Brief、可选本队提示及其 owner-scoped 生命周期，均未接线。`CUSTOM FICTION`：具体部署事实必须由获批的 M05 上游状态提供；本稿不编造 Site-02 事故经过。
- **Lore Anchors：**`Source-derived`：标准流程失效、多重 breach 下的 Epsilon-11 设施应急身份。[P8-LORE-001] `Project Adaptation`：将长时设施应急压缩成单局的短 Brief、入场与普通 Foundation 战斗。没有新增具体事故叙述或 Brief 事实。
- **Mission Identity：**符合 E11 的 Site emergency 方向；若删去任务身份后只剩普通 MTF 装备/交火，身份辨识仍有限，故不把“E11”视为自动成立的独特玩法。
- **Similarity Tags：**Combat、Sweep、Facility、Escort、OptionalParticipation。

### 暂定评价（本轮候选设计，不是审批分数）

| 维度 | 分数 | 依据 / 主要失分点 |
|---|---:|---|
| SL Fit | 4/5 | 主要由真实地图、门、角色和战斗构成；Brief 与事件参与者仍需插件接线。 |
| Lore Fit | 4/5 | 适配已索引的 E11 站点应急身份；单一协作式 Hub 与 Site-02 流程压缩限制置信度。 |
| Gameplay Value | 3/5 | 局部路线选择和 optional contact 可形成行动方向；路线/接应是否增加乐趣尚无读者或实服数据。 |
| Novelty | 2/5 | 基础行为接近原版 MTF；价值在事件方向而非新机制。 |
| Mission Identity Strength | 3/5 | E11 的来源职责清晰，玩家可见的动作差异有限。 |
| SL Integration Strength | 4/5 | 无自定义对象；依赖 M02 participant 生命周期与安全出生实现。 |

Research Confidence 沿用 E11 Dossier：整体 MEDIUM；玩家偏好与地图路线 LOW。没有做新研究或真人盲测。[E11 Research Dossier Q1–Q8; P8-LORE-001; P8-COMM-001]

### Gameplay Design Acceptance

| 检查 | 状态 | 依据 / 未决项 |
|---|---|---|
| SL Fit | PASS（暂定 4/5） | 玩家动作完全可由原版观察、移动与战斗完成；部署与 Brief 接线未实现。 |
| Mission Identity | PARTIAL（暂定 3/5） | 与 E11 的来源应急职责相符，但进入普通 Foundation 战斗后的可见差异有限。 |
| Gameplay Value | PARTIAL（暂定 3/5） | 玩家可按现场路线行动且无附加负担；方向是否有价值尚未通过读者/实服验证。 |
| Novelty | PARTIAL（暂定 2/5） | 不主张新增机制；主要差异是经过批准的响应简报。 |
| Counterplay | PASS | 对手可重新占路、切断观察线、迫使绕行；不靠新系统生成反制。 |
| World Impact | PASS（设计边界） | 不创建控制进度；真实门、角色、伤亡和原版行动继续由游戏处理。 |
| Information Flow | PASS（玩家层） / PARTIAL（系统层） | Brief 不承诺未知地点；现场观察足以继续战斗。结构化报告 Provider 与可靠性接线缺失。 |
| Anti-Stall | PASS（设计层） | 不追最后一个敌人；不接应或没有可选对象都不阻止原版玩法。 |
| Round Integration | PARTIAL | 遵守 DD-06，不动原版 Winner/Respawn；ParticipantLease/M02 尚无契约。 |
| First-Minute Readability | PASS（文档自检） | 第一步是看现场并加入原版战斗；地图出生/路线安全仍未验证。 |
| Research Integration | PASS | 保留 mixed player evidence 的两面性；路线与方向仍是待验证假设。 |

状态是文档审查，不是真人阅读或实服结果。任何关键设计问题仍须通过下述 Runtime 与 Live Validation 项目。

## 6. Runtime Mapping（全部为设计依赖）

| 项目 | 当前真实状态 / 设计要求 |
|---|---|
| Event ID / Legacy | `FOUNDATION_E11_SWEEP` 保留；现有正式卡的 SpawnOnly/Objective、L2、Source、人数和装备本轮不改。 |
| M05 / eligibility | 旧卡列 `Support/Foundation/L2`，不等于已批准的实际部署触发。E11 需要一个来自 M01–M04.5 的真实、同轮 Foundation 应急理由，由 M05 选择并在部署前重验证；专属事实/组合当前 Pending。不得为了本 Event 造 breach，也不得由 executor 重算 D-LRC/Crisis/FDI。 |
| Population / M02 | 参与者来源若为 Spectator，须有 ParticipantLease 与 M02 Primary Wave 原子边界；当前无预留/死亡回归契约。不得扩大原版波次。 |
| Spawn / Loadout | `MTF_SURFACE` 是旧卡设计地点，不是本轮已验证安全 spawn。无新增特殊技能/装备；沿用何种 E11 loadout 需之后核对当前 ItemType 与 loadout profile。 |
| Relation / D-Class | 只沿用现有 Foundation/native relation。依据 DD-03，不由 E11 Event 更改 D-Class 的敌友、权限、救援或处置规则。 |
| Brief / HUD | 概念上由独立 Event source 使用 Shared HUD owner 发布一次性短 Brief 并只清理自身 fragment；当前 Event Pack 对接未实现。禁止直接长期 `ShowHint` 覆盖其他来源。 |
| Objective / Provider | 没有额外事件 Objective 或路线控制 Provider。局部战况以玩家直接观察为准；未来结构化报告必须带来源、RoundId、ObservedAt 与失效状态，否则不显示。 |
| Outcome / Cleanup | 服从 DD-06 的四轴区分。事件实例可在 Brief 完成后结束；提示/自身 reservation 清理，不动参与者原版角色或已发生的门、击杀、逃脱状态。 |

### Runtime Blockers

1. M02 原版 Primary Wave 与额外事件参与者的预约、死亡、断线和角色状态边界。
2. E11 真实部署事实、M05 eligibility 组合、来源/响应级别与人数配置；现存 Header 未冻结，不能以多重 breach 文案替代事实。
3. 安全 Surface/Entrance spawn 和不同地图的路线可达性。
4. Event-owned Shared HUD fragment 及 lifecycle；当前没有生产 Event Pack。
5. 若要结构化展示局部报告，必须有含来源、同轮身份、观察时间、有效期/撤销语义的 Provider；本候选不记录路线控制状态。
6. Event Outcome contract 未实现；不得直接改原版赢家或回合结束。

### Live Validation / Research Gaps

- 对目标服务器不同地图检查 Surface→Entrance 实际路线、受阻出口和交火风险。
- 2 人/低人数队伍能否有意义地进入，是否影响 M02 复活等待；人数和波次影响不在本文设定。
- 陌生玩家能否从两句简报说出第一行动；他们是否误以为有强制任务或 D-Class 命令。
- 可选同行是否会妨碍普通队伍目标；不愿同行是否清楚可拒绝。
- 社区证据对“更多 MTF 目标是否更好”互相矛盾，不能据此宣称该设计最受欢迎。[P8-COMM-001; P8-COMM-002/004]

## 7. Legacy Difference

| 正式旧卡内容 | v2 候选变化 | 边界 |
|---|---|---|
| 同时提到处理 D-Class、阻止 SCP 外逃、协助 Scientist 撤离；装备/人数表按档位展开。 | 主流程只写局部设施应急与直接威胁；可选接触限于 Foundation personnel。 | 不制定任何 D-Class 额外处置；旧卡需在正式审计迁移时按 DD-03 另行修正文案。 |
| 卡片允许 SpawnOnly/Objective 两种方案并由本次事件决定目标。 | 候选优先轻量 Spawn + 短 Brief；局部路线/人员接应不是全局胜负目标。 | 本轮不更改正式卡字段、Director Header、人数、装备或 `IsEnabled`。 |
| 旧文案称 E11 是最普通、最可靠的基金会清扫队。 | v2 限定为 EE 内标准 Foundation emergency response baseline；明确 E11 原著描述是站点应急，而非普通巡逻。 | 保留稳定 Event ID；不宣称 v2 已取代旧卡。 |
| 旧失败定义包含全灭/角色失败，清理范围笼统。 | 按 DD-06 区分 Event outcome、参与者状态与原版回合；死亡不强制删掉其他队员或改赢家。 | 需未来 Event Outcome 与 Participant lifecycle contract。 |

## 8. Design Change Log

| Change ID | Old Design | New Proposal | Reason | Evidence / Decision | Remaining Risk |
|---|---|---|---|---|---|
| E11-V2-01 | E11 被称作“最普通”并承担多类全站行为 | 将其定为 EE 内的低复杂度站点应急基线，不声称普通巡逻职责 | E11 来源身份是多重 breach 下的 Site response，且多任务会稀释职责 | P8-LORE-001；E11 Dossier §3/§9 | 单一 Lore Hub 的解释范围有限；行为差异仍接近原版 MTF |
| E11-V2-02 | D-Class 与 Scientist 接应混在一个任务表述里 | E11 Event 不发出 D-Class 命令；只保留可拒绝的 Foundation personnel 同行分支 | 不让角色/任务语言暗含被否决的政策 | DD-03（APPROVED）；P8-LORE-001 | 正式旧卡仍需后续迁移，跨事件 Faction Policy 未定义 |
| E11-V2-03 | 一局目标可能要求固定顺序、全图搜索或全清 | 用现场线路选择和实际通行作为局部方向，保留继续原版战斗 | 玩家对额外 wave 任务意见冲突，原版 MTF 已有基础行动 | P8-COMM-001；E11 Dossier Q1/Q3 | 地图和路线体验无实服数据 |
| E11-V2-04 | 事件成功、队伍全灭和原版胜负混为一谈 | 以 DD-06 四轴分开；不自动结束回合或清除参与者 | 事件状态不拥有原版胜利判定 | DD-06（APPROVED）；RUNTIME_CONTRACTS M02 | Outcome/ParticipantLease 未实现 |
| E11-V2-05 | 以“Site-02 多处收容风险”和“安全入口”作为仿佛已成立的部署/现场事实 | 部署前提改为 M05 根据同轮、真实上游 Foundation 响应事实选择；没有局部报告时只给身份简报 | 避免事件自己创造事故、威胁或路线情报 | DD-06；M01–M04.5 / RUNTIME_CONTRACTS；本轮源码核验 | E11 专属事实/eligibility 尚未批准或实现，不能 schedule |
| E11-V2-06 | “恢复局部控制”可能被理解成插件可验证进度，同行可能像强制目标 | 主线明确为原版 Foundation 战斗；不记录路线控制，不把同行计成 Objective；增加交火局势与 M02 新波次 walkthrough | 没有路线控制 Provider，且 DD-03/DD-06 保护角色与原版回合边界 | DD-03、DD-06；RUNTIME_CONTRACTS M02；本轮文档审查 | 出生点、路线安全与普通玩家可读性仍需目标服/读者验证 |

## 9. 设计审查结论

- **设计状态：**GAMEPLAY COMPLETE（文档候选；非正式准入；本轮补上两条具体局势 walkthrough）。
- **Research Gate：**PARTIAL；沿用 Phase 4 结论，不重做研究。
- **Runtime：**BLOCKED / PENDING；真实 M05 部署事实、ParticipantLease、出生和 Event Brief 接线未完成，不进入 Runtime Spec Ready。
- **真人可读性与实服：**未测试。第一分钟流程可在文档内执行，但地图安全、陌生读者理解与体验都没有玩家结果。
- **Phase 7 Verdict：**正式 `REWORK` 保持不变，本稿不替换审计记录。
