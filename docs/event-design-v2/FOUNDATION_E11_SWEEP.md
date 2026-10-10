# FOUNDATION_E11_SWEEP — Site emergency response

**Draft status：GAMEPLAY COMPLETE（设计候选）· NOT APPROVED · NOT RUNTIME READY · NOT PRODUCTION READY**
**Content Treatment：REWORK（proposal; formal Phase 7 verdict remains REWORK）** · **Framework Strategy：SHARED（spawn / brief / participant primitives）** · **Deployment Frequency：STANDARD（proposal; M05/Owner pending）**

本稿只提议 E11 事件的玩家体验。它不覆盖正式卡，不把 E11 定义成普通巡逻队，也不代表新的 M05 条件或 Event Pack 已实现。

## 1. 设计摘要

### Event Overview / Situation

Site-02 有多个收容风险，标准流程不足以处理当下的设施威胁。E11 被派入设施，作为一支有组织的紧急响应队伍，从真实入口进入、判断当前局部局势、处理挡住行动的直接威胁，并继续当前 Foundation 响应。它不需要先找到一个插件创造的终端，也不需要全图清零 SCP 才能宣布行动完成。

本稿 walkthrough 使用一个代表性局面：E11 从 Surface 进入设施时，一条可观察的门/走廊通路附近仍有活动威胁；沿途可能遇到仍在行动的 Scientist 或 Facility Guard，也可能什么都没遇到。此局面是 **DESIGN PROPOSAL**，不是实际自动资格条件。

### Deployment Reason / Why E11

**SOURCE FACT：**Phase 8 索引的 Task Forces Hub 将 Epsilon-11 描述为内部站点安保支援，在标准协议失效、多重 breach 风险下部署，并受更高层行动安全约束。它支持“设施应急响应”，不支持把 E11 说成无条件承担所有特殊任务的普通增援。[P8-LORE-001]

**DESIGN PROPOSAL：**E11 的价值是组织化地进入受损设施，获取本地态势并恢复一条可用行动路线。它不负责专业危害净化、证据管辖争议、异常网络或拓扑异常。普通 MTF 的原版战斗本身已经有目标；E11 的事件方向只给当前应急响应一个简短起点，不把玩家锁进新的任务系统。

**为什么不是 QRT：**QRT 当前没有已确认的独立部署事实或与 E11 不同的行动目标；不能靠“快速”名称证明它应替代本响应。详见 [QRT Review](FOUNDATION_QRT_REVIEW.md)。

**为什么不是 Nu-7：**当前局面只是多重收容风险下的局部进入与清扫，不是已证明需要营级力量的跨区设施失控；Nu-7 CBRN 独立事件按 DD-01 仍暂停。[P8-LORE-001; DD-01]

### Mission Doctrine

- **Priority：**进入可用路线、通过现场观察确认威胁、处理直接阻路的威胁，并把确认结果告诉同行 Foundation 玩家。
- **Avoid：**追逐没有当前线索的最后一只 SCP；把每名玩家都绑到一个额外 Objective；替任何单位制定 D-Class 处置政策。
- **Escalate When：**当前路线被实际敌对力量重新占据，队伍可继续交战、绕行或报告无法通过。
- **Withdraw When：**局部响应已结束、队伍无法继续或本次目标不再成立。活着的 E11 仍留在原版回合中，不会因为事件完成而被移除。

### Primary Mission / Scope

**Primary Mission：**进入设施并加入现场 Foundation 响应；清除或绕开队伍选择路线上的即时威胁，使队伍能实际通过该段路线。这里的“恢复局部控制”指真实玩家能否通行、门后是否仍被敌人控制，不是占领百分比或全图安全标记。

**Secondary Mission：**遇到愿意同行的 Scientist 或 Facility Guard 时，提供保护并协助其继续原生行动/使用已有路线。是否接应完全可选。

**Out of Scope：**全图 SCP 清零；长时间守点；强制撤离；污染 Cleanse；D-Class 接应、处决、拘留、关系或权限规则；替原版 Round Outcome 宣布赢家。

## 2. 玩家简报与信息流

### Player Brief 示例

> **Site-02 多处收容风险仍在。经安全入口进入，接上当前 Foundation 响应；只处理你们实际遇到的直接威胁。对受损通路和人员情况以现场观察为准。**

该 Brief 不给实时敌人坐标、不承诺指定通路仍然安全、不下达 D-Class 命令。若 M05/Event Pack 无可靠最新局势摘要，就只发以上通用状态，不填造“最后报告房间”。

### 玩家知道与不知道的内容

| 刷新时已知 | 刷新时未知 | 获取方式 |
|---|---|---|
| 自己是 E11 Foundation responder；当前设施状态仍要求应急响应；原版 MTF 地表入口在哪里。 | SCP/敌对玩家精确位置；入口是否安全；哪个门刚刚被重新占据；是否有人员愿意同行。 | 目视门和走廊、听声、交火、询问/聆听同阵营玩家的现场报告、实际尝试通行。 |

信息按现场观察更新。队伍可以用当前无线电/语音描述“哪一区、哪条路、何时看到”；过时报告只作 last-known，不升级为追踪标记。Shared HUD 若承载 Brief，只显示本队初始使命和必要的状态，不做任务日志、房间扫描列表或坐标雷达。

## 3. Gameplay Walkthrough

以下时间只是 walkthrough 顺序，**不是**刷新时限、停留计时或任务倒计时。各地图的实际通路、加载点和通过时间须实服走测。

### Deployment — Surface 集结

**DESIGN PROPOSAL：**沿旧卡的 `MTF_SURFACE` 入口提案部署。玩家出现后先检查现有装备，确认队友人数与实际入口状况；没有要求玩家等待集齐一个固定编制，也不在安全出生点外自动传送到地下。

所有人看到同一短 Brief。小队自行决定谁先探路、谁观察后方；人数不够时不假设存在固定“医疗员/扫描员/封锁员”职业。目标是加入 Foundation 响应，不是先读完一串子目标。

### First Minute — 选入口并进入

队伍面向真实 Surface/Entrance 路线，先观察是否有交火、倒地玩家、开闭门状态或同阵营的当前报告。若入口正在交火，队伍可以掩护、等一次交火空档或暂缓推进；若入口没有可见敌情，就以正常 MTF 队形进入，不会因为没有脚本提示而卡住。

玩家第一步是**进入设施并与现场状态接触**。Brief 没有给精确敌人位置，因此队伍必须自己看路、听声、问同阵营玩家或选择当下更安全的入口。

### Approach — 根据真实路线调整

进入后，持有可用门禁的人操作原版 Door；其他队员观察门后和交叉口。队伍没有扫描道具、固定控制点或自动门权限。若所选门打不开、走廊被敌人占据或当前路线已被原版设施状态关闭，可以退回、交战或寻找实际可走的替代路线。

“恢复局部设施控制”在本候选稿中的可验证含义是：E11 和愿意跟随的 Foundation 人员能够实际通过一段先前受阻、当前已没有即时敌人压制的路段。队伍不需要长时间站在房间里，也不需向插件声明全区百分比。

### Contact — 直接威胁与同行分支

遇见 SCP 或敌对武装时，E11 以普通团队战斗推进。战斗目的在于解除当前路段威胁；敌人撤离视线、锁住可通门或改占另一条路时，E11 可以改变路线。E11 不会自动获得“最后一名 SCP”坐标，也不为一个没有线索的目标无限追击。

若沿途遇到 Scientist 或 Facility Guard：队员可以告知当前可走路线、提供掩护并等待对方自行跟随。对方拒绝、停留或离开时，不造成 E11 失败，不自动改变其身份，也不触发强制传送。队伍不因这个分支制定 D-Class 政策。[APPROVED PROJECT DECISION：DD-03]

### State Change / Resolution — 回到原版行动

路线已可通行时，E11 沿此路继续当前 Foundation combat/containment 玩法；若路段不可通或小队伤亡，就报告现场状态、退到可用路线或按原版回合行动。没有第二条强制 Objective，也不等待全图 SCP 归零。一次短提示完成后清除自己的提示，参与者保持原版角色、阵营、物品、可受伤和死亡状态。

## 4. 对抗、分支与结果

### Opposition / Counterplay

非击杀反制来自真实设施与玩家选择：敌人可占据门后、重占刚清过的走廊、切断队伍观察线、迫使队伍绕行；危险也可能让原本愿意同行的人员改变主意。Foundation 队伍可反过来以另一条实际通路避免正面交火。反方不需要生成专属道具，E11 也不能对拒绝接应者施加惩罚。

### Branches

1. **入口可用、路线无敌人：**E11 快速进入，加入最近可观察的 Foundation 行动；不生成空目标。
2. **入口/路线受压：**队伍观察、交战、等待或选真实替代路径；如果没有安全路径，标明本地响应未完成，不自动解锁原版门。
3. **遇到 Foundation personnel：**可自愿同行；可拒绝、分开或自然逃脱。D-Class 不属于此 Event 额外目标。
4. **简报已过时/目标失效：**以当前门、房间和玩家状态为准，放弃旧指示继续原版战斗，不去找已不存在的目标。
5. **新的原版 MTF Primary Wave 发生：**本 Event 不重写选人、计时或 Wave 状态；原版波次照常选择合格 Spectator。E11 参与者仍按原版角色存活、死亡和阵营状态行动，不从新波次预先扣人。若 Event 候选人与 M02 选人冲突，因当前没有 ParticipantLease，事件不能启动或必须回滚 reservation；不能让玩家等待额外一轮。
6. **没有值得做的可选任务：**应视为正常结果；E11 继续作为 Foundation 战斗力量，不因“任务空了”判失败或强制撤走。

### Success / Failure 与四种结果

| 轴 | E11 候选语义 |
|---|---|
| Objective Success / Failure | 主响应没有额外的全局胜利条件。局部“路线已通/仍受阻”是现场状态描述。可选同行分支只有在玩家实际到达原生目的地时才记为达成；遭遇死亡/拒绝则记为未完成或未选择，不影响主响应。 |
| Event Completed / Aborted / Expired | Event lifecycle 只覆盖安全部署和交付初始 Brief；部署失败按 M05 启动失败/回滚处理。具体数据 contract 尚不存在。 |
| Participant Survival / Withdrawal | E11 玩家照常存活、死亡、断线或继续战斗；Event 完成不移除参与者。自愿同行人员仍是其原生角色。 |
| Vanilla Round Victory / Round End | 不直接更改 Winner、Round End、Respawn timer/token 或 M02 波次。真实逃脱、死亡、击杀等原版事实仍由原版结算读取。[APPROVED PROJECT DECISION：DD-06] |

**World Impact：**清扫只改变真实玩家是否控制所经路线；自愿同行若最终完成原版逃脱，会自然改变该玩家的原版状态。Event 不保存可回滚的旧房间快照，也不把“任务文字完成”当作世界变化。

**Anti-Stall：**不追最后一名藏匿 SCP；路线不通可绕行或报告未完成；人员不同行也可结案；所有 optional prompt 有限，不阻止 Round End。持续事件时长和提示释放由 Event Pack 生命周期 contract 决定，当前未实现。

**Stall Risk：LOW–MEDIUM。**路线和地图差异会增加移动风险；没有固定任务物、长站点或无限追踪条件。Surface/Entrance 的路线安全仍需要目标服验证。

## 5. 身份、SL Anchors 与相似性

- **Signature Mechanic：**有限范围的态势感知与自适应清扫，不是新技能。
- **Primary Gameplay Verb：**Sweep。**Secondary Verbs：**Secure、Observe、Escort。
- **Difference From Similar Events：**E11 处理直接设施/路线威胁；Beta-7 处理环境危害实例；QRT 独立使命未成立；Nu-7 CBRN 继续暂停。
- **SL Anchors：**`NATIVE SL FACT`：MTF、Surface/Entrance、Room、Door、原生 SCP/敌对玩家、Scientist/Facility Guard、真实战斗与原版 Escape/回合结果。`PLUGIN REPRESENTATION`：短 E11 Brief、可选本队提示及其 owner-scoped 生命周期。`CUSTOM FICTION`：本地 Site-02 多重应急情境是 Project Adaptation，不引用新增原著事实。
- **Lore Anchors：**`Source-derived`：标准流程失效、多重 breach 下的 Epsilon-11 设施应急身份。[P8-LORE-001] `Project Adaptation`：将长时设施应急压缩成单局的入口、现场路线与普通战斗。`Original Fiction`：本卡的具体 Site-02 事故叙述和 Brief。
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
| SL Fit | PASS（暂定 4/5） | 主要依赖原生入口、Door、Room、角色和交战；Brief 是有限插件提示。 |
| Mission Identity | PARTIAL（暂定 3/5） | 与 E11 的来源应急职责匹配，但可见玩法与普通 Foundation response 接近。 |
| Gameplay Value | PARTIAL（暂定 3/5） | 路线选择和现场观察能提供方向；额外任务对玩家是否有价值尚未验证。 |
| Novelty | PARTIAL（暂定 2/5） | 主要是原版战斗的短简报与局部路线选择，不主张全新玩法。 |
| Counterplay | PASS | 对手可重新占路、切断观察线、迫使绕行；不靠新系统生成反制。 |
| World Impact | PASS | 只报告真实通行、伤亡和原版行动结果；没有凭提示制造胜利。 |
| Information Flow | PARTIAL | 短简报避免坐标追踪，但 last-known Provider 和地图路线尚未验证。 |
| Anti-Stall | PASS（设计层） | 不追最后一个敌人；目标失效、不可达或无人同行都允许结束并继续原版玩法。 |
| Round Integration | PARTIAL | 遵守 DD-06，不动原版 Winner/Respawn；ParticipantLease/M02 尚无契约。 |
| Research Integration | PASS | 保留 mixed player evidence 的两面性；路线与方向仍是待验证假设。 |

状态是文档审查，不是真人阅读或实服结果。任何关键设计问题仍须通过下述 Runtime 与 Live Validation 项目。

## 6. Runtime Mapping（全部为设计依赖）

| 项目 | 当前真实状态 / 设计要求 |
|---|---|
| Event ID / Legacy | `FOUNDATION_E11_SWEEP` 保留；现有正式卡的 SpawnOnly/Objective、L2、Source、人数和装备本轮不改。 |
| M05 / eligibility | 旧卡列 `Support/Foundation/L2`，而 crisis/普通响应组合仍 pending。不要把旧卡字段当最终资格；M05 读取上游事实并重验证，不由 executor 计算 D-LRC/Crisis/FDI。 |
| Population / M02 | 参与者来源若为 Spectator，须有 ParticipantLease 与 M02 Primary Wave 原子边界；当前无预留/死亡回归契约。不得扩大原版波次。 |
| Spawn / Loadout | `MTF_SURFACE` 是旧卡设计地点，不是本轮已验证安全 spawn。无新增特殊技能/装备；沿用何种 E11 loadout 需之后核对当前 ItemType 与 loadout profile。 |
| Relation / D-Class | 只沿用现有 Foundation/native relation。依据 DD-03，不由 E11 Event 更改 D-Class 的敌友、权限、救援或处置规则。 |
| Brief / HUD | 概念上由独立 Event source 使用 Shared HUD owner 发布短 Brief 并只清理自身 fragment；当前 Event Pack 对接未实现。禁止直接长期 `ShowHint` 覆盖其他来源。 |
| Objective / Provider | 主响应依赖现场观察；如果未来要记录“路线通行”，需要定义轻量 Event-scoped 状态来源。无需为了它扫描全图或给敌方玩家打实时点。 |
| Outcome / Cleanup | 服从 DD-06 的四轴区分。事件临时 Brief/任务提示可清自身；已发生击杀、逃脱、门/玩家原版状态不回滚。 |

### Runtime Blockers

1. M02 原版 Primary Wave 与额外事件参与者的预约、死亡、断线和角色状态边界。
2. E11 来源/普通 Foundation response 的最终 M05 eligibility 与人数配置；现存 Header 未冻结。
3. 安全 Surface/Entrance spawn 和不同地图的路线可达性。
4. Event-owned Shared HUD fragment 及 lifecycle；当前没有生产 Event Pack。
5. 若要结构化记录路线状态，必须明定 Provider；本候选主要依靠现场行动，不推断该 Provider 已有。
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

## 9. 设计审查结论

- **设计状态：**GAMEPLAY COMPLETE（文本候选；非正式准入）。
- **Research Gate：**PARTIAL；沿用 Phase 4 结论，不重做研究。
- **Runtime：**BLOCKED / PENDING；不进入 Runtime Spec Ready。
- **真人可读性与实服：**未测试。上面的 Acceptance 是文档自检，不是玩家结果。
- **Phase 7 Verdict：**正式 `REWORK` 保持不变，本稿不替换审计记录。
