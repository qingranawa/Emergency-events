# GOI_SERPENTS_HAND_RESCUE — Serpent’s Hand 自愿异常撤出 v2

**Draft Status：RECONCEPT REQUIRED；DESIGN BLOCKED（没有已确认被困目标、同意信号或关系契约）**
**Content Treatment：RECONCEPT（提案）｜Framework Strategy：SHARED Escort / Participant lifecycle｜Deployment Frequency：PENDING**
**范围：**保留正式 Event ID。删除“救 SCP 或带两件物品”的双任务路径；不加 Wormhole、传送、异常能力或强迫联盟。

## Part A — Gameplay Design

### 1. 当前回合与救援主体

Phase 8 记录 Serpent’s Hand 是松散网络，成员/小队并非统一行动机器；不能假定它对所有 Foundation 敌对或和所有 SCP 结盟。[P8-LORE-002/003；MTF_GOI_LORE.md] “救援”必须包含目标的选择权。原版 SCP 角色可能已经可以自由移动；不能把“活着的 SCP”说成被关押。

| 事实 / 对象 | 分类 | 当前边界 |
|---|---|---|
| 一个仍存活、可自行移动的 SCP 玩家 | VANILLA STATE | 真实角色存在；存在不等于愿意撤出或可被认作被困。 |
| 该名玩家在当前回合明确请求 / 同意由 Hand 帮助撤出 | PENDING PROVIDER | 没有已批准的 opt-in 输入/事实来源。沉默不能视为同意。 |
| 一处真实门 / 路线阻断并造成其无法自行离开的局势 | VANILLA STATE（单项对象）+ UNSUPPORTED PREMISE（“被困”意义） | 不把普通封门或活跃 SCP 自动解释成 Foundation 囚禁。 |
| 两件 SCP 物品或新增异常通道 | 本稿不使用 | 删除旧方案双目标与 Wormhole，不创建物品/捷径填任务空白。 |

### 2. 条件式使命、Brief 与第一分钟

**候选使命：**应一个具名、活跃且明确同意的可移动 SCP 玩家请求，带其通过真实可走的现有 Surface 路线。更准确地说，这是“协助自愿撤出”，不是保证所有异常需被拯救。若项目坚持传统救援前提，需真实拘束 / 被困事实；当前没有。

**条件式 Brief：**“一名可移动异常主体请求协助离开 Site-02。请先在现场向本人确认。只有对方明确接受后才能陪同。目标路线使用原生通道；不获得控制其角色、生命、能力或目的地的权力。拒绝、无回应或身份变化即停止。”

第一分钟先确认一位目标及其当前意愿；只有现场确认后，队员才沿可观察路线接近。不能从名字、Tutorial、SCP 角色本身判定 Friendly / Hostile。目标及队员不知道的事包括路线是否开放，以及 Foundation 人员会如何回应。

### 3. 时间顺序 Gameplay Walkthrough

1. **接触与确认：**Hand 队员从获批入口接近目标最近可见区域；一名队员以语音向该 SCP 玩家提出一次可拒绝的护送提议。明确答应才进入流程。不得通过扣押、攻击、瞬移或替换角色取得“同意”。
2. **选路：**队员和目标一起观察最近原生出口。可走路线开放则沿既有门、走廊、电梯移动；路线被关，目标和队员选择地图上第二条实际存在的路线。不会因为任务创造临时传送点。
3. **护送与反制：**Hand 玩家在前后掩护但不阻挡目标控制；Foundation 玩家可以守门、要求离开、战斗或重新收容；Chaos 是否干预按真实玩家选择处理，不自动敌对/友好。
4. **成功分支：**目标本人到达 Surface 区域，系统只记录“Event Assisted Arrival”。角色仍是 SCP；不加 Escape 成功、不改原版 Winner、不替目标换阵营。
5. **中止分支：**目标拒绝、无回应、改变路线、死亡/离场，或所有原生 Surface 路线都不可通行；Hand 立即停止护送并正常撤走/继续原版状态。

### 4. 局势分支、队友、反制与结果

| 局势 | 玩家动作 | 结果 |
|---|---|---|
| 目标确认愿意离开，路线开放 | 目标自愿跟随，一名 Hand 观察路线、一名队员掩护；岗位可交换 | 真实玩家位置改变；目标到 Surface 后记独立任务完成。 |
| 目标拒绝或没有明确回应 | 一次明确询问后停止任务 | 不围堵、不惩罚目标；Objective Aborted。 |
| Foundation 封锁第一条路 | 识别闭门，选真实备用通道；没有备用通道则放弃 | 防守方用位置 / 门路阻止，不需杀光 Hand。 |
| SCP 被重新收容、死亡、换角或 Round End 已开始 | 停止追逐，显示目标已失效 | 未解决 / Expired；不复活、不延迟胜负，也不宣称其 escaped。 |

队友可以分别观察两条实际通路，也可以全队护卫一个目标。对手可封门、守电梯、迫使选择备选路线或重新取得目标。对手并不必然包括所有 Foundation 或 Chaos；关系必须先获准。

### 5. Anti-Stall 与生命周期风险

- 目标拒绝或没有回应即结束，不等待、不跟踪潜在玩家。
- 目标死亡、断线、角色变化、被重新收容、停止移动或脱离可行路线时，按未解决关闭任务；不强制该玩家恢复路线。
- Surface 是地图位置边界，不是 SCP 原版 Escape/胜利事件。本提案不会向 Vanilla Outcome 写 escaped。
- 事件只有一个活跃目标和一条默认/一条现存备用路线。无可走路线便中止，不挖 Wormhole、不要求堵住最后一支队伍。
- 需要有限 Event TTL、目标同意确认、Tutorial/GOI 参与者在 Vanilla Round End 之前如何释放的正式契约；未完成前禁止部署。

### 6. 身份、相似性、评分与十问

- **Primary Gameplay Verb：**Escort。**Secondary：**Evacuate、Defend。
- **Signature Mechanic：**救援主体是有控制权的活跃玩家；对方能接受、拒绝和自行选择路线，事件不替其决定行为。
- **SL Anchors：**VANILLA STATE：现存移动 SCP 玩家、Door、Room、Elevator、Surface；PENDING PROVIDER：请求/同意；CUSTOM OBJECT PROPOSAL：不创设救援目标或传送通道。没有 opt-in 表达方式时，语音协作是人际玩法且无法由服务器自动验收。
- **Lore：**SOURCE-DERIVED：Hand 去中心化和异常解放倾向的页面级摘要；PROJECT ADAPTATION：协助一位活跃 SCP 玩家离场；INFERENCE：自愿路线比无差别进攻更吻合救援动机。未做单篇故事研究。
- **暂定评分：**SL Fit 3；Lore Fit 3；Gameplay Value 3（需同意目标）；Novelty 4；复杂度 COMPLEX。没有目标/关系/生命周期契约，不通过 Gate A/D。
- **World Impact：**特定活跃 SCP 的实际位置改变、可被目击；没有 Vanilla Escape 或阵营胜负变化。是否足以支撑独立事件，仍待负责人和实服验证。

| 玩家流程问题 | 状态 | 说明 |
|---|---|---|
| 为什么本局 Hand 到场 | FAIL | 没有已确认的求援 / 被困事实。 |
| 第一行动明确吗 | PARTIAL | 联系一名目标可理解，入场前如何获知目标未解决。 |
| 信息来源 / 同意可识别吗 | FAIL | 没有真实 opt-in Provider；沉默不能作同意。 |
| 具体动作吗 | PASS | 接触、确认、同行、走原生路线。 |
| 对手能否阻止 | PASS | 关门、守路线、重新收容、逼改道。 |
| 分支是否真实 | PASS | 同意/拒绝、路通/被封、目标失效。 |
| 成败有真实变化吗 | PARTIAL | 位置会改变；不存在原版 SCP Escape。 |
| 死亡/离场/换角色/轮次结束 | PARTIAL | 规则明确，Tutorial / Participant 代码未验证。 |
| 阵营和 Vanilla RoundEnd 清楚吗 | PARTIAL | 不改 Winner；GOI Tutorial lifecycle 仍未知。 |
| Anti-Stall 可执行吗 | PARTIAL | 拒绝和无路会关闭；有限 TTL 与同意接口待定。 |

## Part B — Runtime Mapping

| 映射 | 候选语义 / 状态 |
|---|---|
| Event ID / Historic Header | GOI_SERPENTS_HAND_RESCUE 保留；原 SCP / 两件物品 OR 与 Wormhole 不采用。 |
| Category / Source / Eligibility | 历史 Source=Goi；Category、L3 与 M05 Crisis predicate 尚未批准。活跃 SCP fact 不等于求援/许可；M05 没有 subject-consent predicate。 |
| M02 / Participants | Hand 小队来源、Spectator reservation、角色恢复、Tutorial 参与者与死亡释放均未实现。任何原版 M02 Wave 按原计时和选人运行。 |
| Relations | 不自动指定 Hand 对所有 SCP Friendly、对 Foundation Hostile 或对 Chaos Neutral。方向性 Relation lease、priority、生命周期须负责人批准并由未实现的 relation adapter 持有。 |
| Objective / Subject | 单一同轮 mobile SCP player；需要 subject opt-in、状态变化及稳定 session/life ID。禁止用所有 SCP 物品作为替代路径。 |
| Path / Resources | 只用地图已存在路线、门、电梯和 Surface zone；不新建 Wormhole、传送能力或 checkpoint object。不可强制 Door owner、改开关或锁出口。 |
| Outcome / Cleanup | Objective success 只记 Assisted Arrival；Event Completed/Aborted/Expired 与 Participant State 分开；Vanilla Outcome 不增加 escaped、不判 Winner、不延迟 Round End（DD-06）。清理自有提示/关系 reservation，不移动/复活 SCP。 |
| Runtime Blockers | GOI role / Tutorial RoundEnd 合约、subject consent、RelationMatrix、M02 ParticipantLease、逃生路线状态、有限 TTL、HUD owner 和当前 SCP lifecycle 均未实现/验证。 |
| Live Validation | 逐图路线、Foundation 封路反制、SCP 接受流程、旁观者与自定义 faction 是否阻止回合结束均需目标服实测；尚未执行。 |

## Content / Traceability

- **Content Treatment：**RECONCEPT；**Framework Strategy：**SHARED Escort / Participant lifecycle；**Frequency：**PENDING。
- **Source-derived：**Phase 8 只支持组织呈分散网络、行动主体不自动统一；不能推出对所有 SCP 和 Foundation 的固定关系。[MTF_GOI_LORE.md；P8-LORE-002/003]
- **Research input：**Phase 9 Inputs 要求选一个有 agency 的救援对象和一条路线；旧卡两条主循环被删。AutoEvents 是一般 escort 先例，不证明 SCP consent / RoundEnd 已成立。[EVENT_RESEARCH_MATRIX；CROSS_EVENT_FINDINGS]
- **Design Inference：**自愿协助活跃 SCP 离场可能比虚构收容目标更诚实；尚未证明足以叫“Rescue”或值得单独 Event。
- **Decision：**遵守 DD-06；不使用 Tutorial 角色冒充原版 SCP 胜方，不延长 Vanilla RoundEnd。

## Legacy Difference

| 正式旧卡内容 | v2 提案 | 仍待解决 |
|---|---|---|
| SCP 与物品双运输路径、固定 Wormhole、预设组织关系 | 一个明确同意的移动主体和现有地图路线 | 求援/同意事实、关系和 Tutorial 生命周期没有契约 |

## Design Change Log

| Change ID | 调整 | 依据 | 剩余风险 |
|---|---|---|---|
| SH-01 | 移除物品运输分支 | Phase 8 research matrix | 单一救援前提本身未批 |
| SH-02 | 要求明确 opt-in，不把沉默当同意 | Phase 9 Inputs | 同意与撤销 Provider 不存在 |
| SH-03 | 移除固定 Wormhole | 无原生事实 / Runtime contract | 必须证明原生路线能支持目标 |
| SH-04 | 明确 Surface arrival 不等于 Escape | DD-06 | Tutorial / RoundEnd 行为未验证 |

## Research Gaps / Owner Decision Dependencies

1. **OWNER DECISION REQUIRED：**项目是否接受“应 SCP 玩家请求的自愿撤出”作为 Site-02 Serpent’s Hand premise；否则真实被困状态从哪里来？
2. **PENDING PROVIDER：**目标者如何在部署前请求、如何撤销同意、如何避免把沉默当许诺；目标身份与 session/life 如何绑定。
3. **关系 / 阵营：**Hand 与 Foundation、SCP、Chaos 的关系均未批准，不从 Lore 标签推出。
4. **Runtime / Live：**Tutorial Role 是否阻止 Round End、怎样回归 Spectator、SCP 位于 Surface 时胜者/回合总结如何表现，必须源码与实服验证。
5. **替代方向：**若本局没有请求者或真实被困主体，保持 RECONCEPT REQUIRED；不要用两件道具或新传送门填补。
