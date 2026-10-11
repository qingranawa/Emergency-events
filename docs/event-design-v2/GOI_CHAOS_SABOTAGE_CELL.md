# GOI_CHAOS_SABOTAGE_CELL — Chaos 单门通路破坏 v2

**Draft Status：CONDITIONAL GAMEPLAY CANDIDATE；DESIGN BLOCKED（目标门与实际部署事实未证）**
**Content Treatment：REWORK（提案）｜Framework Strategy：SHARED Objective Interaction / Door lease｜Deployment Frequency：PENDING**
**范围：**保留正式 Event ID。提案用一项有后果的目标区分事件与原版 Chaos Primary Wave；不另造 Respawn，不把 Generator 当普通电网。

## Part A — Gameplay Design

### 1. 事件前提与目标存在核对

唯一候选目标是一扇已存在、具名、其状态确实影响本局路线的 SCP:SL Door。旧卡的 Generator、Intercom、HCZ_NUKE 控制台和多个随机门池不可互换；Door 关着或能被卡片开并不等于设施遭到威胁或 Chaos 有派遣理由。

| 事实 / 对象 | 分类 | 当前状态 |
|---|---|---|
| 具名 Door 与其开 / 关 / 锁状态 | VANILLA STATE | 门和实际路线存在；本局关键性、map key 与写入权限未逐图验证。 |
| 本局有理由削弱该处 Foundation 控制 | UNSUPPORTED PREMISE / PENDING PROVIDER | GOI Crisis 或普通 Chaos Wave 不自动代表需要在此处破坏。 |
| 可见、可拾取、可被打断的安装设备 | CUSTOM OBJECT PROPOSAL | 它是执行工具，不是资格事实；只有门事实已核实且负责人批准后才讨论。 |
| Original Emergency Power Station | VANILLA STATE | 属于 SCP-079 收容流程；不作为通用发电 / 照明目标。[P8-SL-003/004] |

没有唯一 Door、路线作用和本局战术目的就不部署。缺目标时不能随机挑一扇门。

### 2. 独立使命、玩家简报与第一分钟

**候选使命：**在对手可阻止的窗口内，把一个可见破坏设备安到具名 Door，让它在本局剩余时间保持被迫通行，真实改变 Chaos 与其他玩家之间的路线。成功只意味着道路被破坏，不代表 Chaos 赢、Foundation 违法或 SCP-079 失去其他门灯控制权。

**条件式 Brief：**“目标：Door X。该门状态与本局路线作用由来源 Y 于时间 Z 确认。拿起本队设备，沿可验证路线接近；若 SCP-079、原版或其他 owner 已接管同一资源，停止并报告冲突。”

第一分钟查看门名、采集时间、实际走廊和设备是否还在本队，然后选择接近或放弃；不先搜索全设施。玩家知道任务对象及时间戳；不知道该门之后是否仍安全、对手正在何处或资源能否申请成功。

### 3. 时间顺序 Gameplay Walkthrough

设备是唯一一件明显标识的 EE 破坏装置（CUSTOM OBJECT PROPOSAL）；不会伪装成普通关键道具。对手能直接看见它。

1. **取件：**破坏员到 Brief 标出的位置拾取该实例；队友观察外门。若物品已丢失且不可直接辨认，不生成替代件。
2. **接近：**沿真实 Room / Door 路线前往目标门。对手可关其他门、埋伏或拦截持有者。SCP-079 或其他 resource owner 若持有目标 Door，装置不得写入。
3. **安装：**破坏员在门旁按住 Interact 完成一次有限操作；离开、受击、物品易手、Door identity 改变或对手拆除都会中断。精确操作时长须经实服平衡，本文不冻结秒数。
4. **结果：**只有 Door adapter 真正批准 Event lease、并让同一扇门无法正常闭锁且通路可见改变时才记成功。只有“安装完成”提示或倒计时不算成功。
5. **结束：**参与者继续原版回合。清理释放本事件句柄和提示，不把已提交的 Door 状态快照恢复；Door 保持通行到本轮结束是需负责人批准的设计提案。

### 4. 局势分支、队友与反制

| 局势 | Chaos 玩家能做什么 | 对手如何反制 / 结果 |
|---|---|---|
| 尚未安装 | 掩护持有者；持有者可改路线，也可把设备交给自愿队友 | Foundation / 其他对手可夺物、击倒携带者或抢先封路。 |
| 安装被中断 | 从地面看见并夺回同一件设备后，在获批窗口内重试一次；否则放弃 | 不按 last-known 自动召回；藏匿、毁损可以导致失败。 |
| Door resource owner 冲突 | 离开目标门，不强行覆盖 | SCP-079 / 原版状态保持优先；本次事件未解决结束。 |
| Door 已被破坏 | 利用实际开放路线继续正常战斗或撤离 | 对手可控制新路线、埋伏或从其他路线反击；插件不会替门复位。 |

队友可担任安装者和掩护者，低人数时一人完成，岗位可交换。反制不只击杀：抢设备、封路、打断交互、079 争夺同一门资源。已提交的改变是世界状态；后续战斗仍可发生，事件不锁门以外的其他路线。

### 5. Outcome、异常生命周期与 Anti-Stall

- **候选成功：**目标 Door lease 被批准，实际门状态 / 通行产生指定变化；不要求守 90 秒、清空 Foundation 或成员撤离。
- **失败 / 未解决：**设备失去且身份不可确认、门冲突、事实过期、安装被中断后窗口关闭、参与者全灭或有限 Event TTL 到期。没有获批 TTL 前不部署。
- **世界影响：**同一扇 Door 本局持续可通行；已发生的门状态变化不由 Event Cleanup 撤销。它间接改变玩家路线，不提交 Vanilla Winner 或强制 Round End（DD-06）。
- **生命周期：**事件状态绑定 RoundId、EventInstanceId、Door identity。轮次变化 / Door 重建时取消自有挂起动作。未提交设备按 owner 规则回滚；已提交结果不恢复旧快照。
- **Anti-Stall：**只有一门一物件，禁止多目标池、循环部署、全图寻物；物品身份丢失或 door conflict 即结案。有限安装窗口和全事件上限需获批，不能无限站点或延长回合。

### 6. 身份、相似性、锚点与十问验收

- **Primary Gameplay Verb：**Sabotage。**Secondary：**Interdict、Recover。
- **Signature Mechanic：**争夺同一设施 Door 的实际通路状态，且已提交的改变不由 Cleanup 擦除。
- **SL Anchors：**VANILLA STATE：真实 Door、Pickup、Room、Chaos / Foundation / SCP-079 角色及原版 RoundEnd；CUSTOM OBJECT PROPOSAL：一件明亮可识别设备；PENDING PROVIDER：目标门的本局任务价值、owner 和权限。
- **Lore：**SOURCE-DERIVED：Chaos Insurgency 与 Foundation 目标对立、不同作品中组织形式会变化；PROJECT ADAPTATION：单点通路破坏；INFERENCE：改变路线比增加枪械更能体现 sabotage。
- **暂定评分：**SL Fit 4；Lore Fit 3；Gameplay Value 4（目标事实和 Door adapter 成立时）；Novelty 4；复杂度 STANDARD。以上不是 Gate 通过。
- **相似性：**可共享 Nu-7 Engineer / ARI Door / Blackout 的资源 owner 与短交互，但玩家动词、方向和结果不同；排除 Generator 原生语义。

| 玩家流程问题 | 状态 | 说明 |
|---|---|---|
| 为什么本局派 Chaos | FAIL | 没有具名破坏目的 / Door 事实。 |
| 第一行动明确吗 | PASS | 确认唯一设备与目标门。 |
| 目标信息来源可靠吗 | PARTIAL | Door 原生存在；战略意义 / 权限 Provider 缺失。 |
| 玩家操作具体吗 | PASS | 拾取、推进、Interact 安装、受到干扰会中断。 |
| 对手能做什么 | PASS | 抢设备、封路、打断、079 资源冲突。 |
| 分支改变结果吗 | PASS | 装置易手 / Door 状态改变。 |
| 实际世界状态变化明确吗 | PARTIAL | 需要真实 Door adapter 与资源 owner；当前不存在。 |
| 消失 / 死亡 / 换角色可结案吗 | PARTIAL | 语义已列，Pickup API 无支持。 |
| M02 / Winner / Round End 安全吗 | PASS | 不造 Wave 或 Winner，不碰 Warhead。 |
| 能否避免拖局 | PARTIAL | 单门单物件；有限 TTL / 安装时间未批。 |

## Part B — Runtime Mapping

| 映射 | 候选语义 / 状态 |
|---|---|
| Event ID / Legacy | GOI_CHAOS_SABOTAGE_CELL 保留；旧双目标、90 秒、Generator/Intercom 池及快照复原不采用。 |
| Category / Source | 历史 Source=Chaos；Category、Support/NonSupport、D-LRC 和 Crisis 条件需准入另审。旧 SYS/SEC/GOI OR 不能放入 AND-only RequiredCrisisTags。 |
| Eligibility / Provider | M05 没有 Door purpose、owner、路线影响或 sabotage need predicate。需要有来源的同轮 Provider 提供唯一 Door、RouteKey、ObservedAt 和 validity；缺失即 no-candidate。 |
| M02 / Participants | 不另造 Chaos Respawn，也不替代 Primary Wave；Source 与 ParticipantLease 未接线。 |
| Relation | 不从 Event 名推导对其他 GOI 的关系。Chaos 与 Foundation 的关系、Tutorial faction 和 SCP 关系需 Owner/Runtime 明确。 |
| Objective / Resource Owner | 需要唯一设备 identity、Door stable identity、owner-scoped Door lease。目标门受 SCP-079、原版或其他 owner 管理时拒绝，不强制覆盖。 |
| Information | Brief 只向参与者显示授权的目标门名 / 时间；设备可被双方直接看到。Shared HUD owner 仍缺。 |
| Outcome / Cleanup | 成功为本局实际通路变化；失败不改门。Cleanup 只清本实例未提交设备、HUD、句柄和 Reservation，不复位已提交门状态。DD-06 不直接判 Winner / RoundEnd。 |
| Runtime / Live Blockers | Event Pack、Door adapter、EventResourceOwnership、079 仲裁、设备拾取/安装/抢夺/拆除接口、M05 Provider、ParticipantLease、稳定 MapKey、安全路线测试均未完成。 |

## Content / Traceability

- **Content Treatment：**REWORK；**Framework Strategy：**SHARED Door / Objective Interaction；**Frequency：**PENDING。
- **Source-derived：**Phase8 Lore 将 Chaos 记录为与 Foundation 目标对立、组织形态随作品不同而变化；具体设施 sabotage 属 Project Adaptation。[P8-LORE-002；MTF_GOI_LORE.md]
- **SCP:SL facts：**P8-SL-003 / 004 将 Emergency Power Station 纳入 SCP-079 收容链，并记 079 具有 Door/Light 能力；Generator 不能改称一般供电维修站。
- **Decision：**DD-06 允许真实世界变化间接影响回合但不直接指定 Winner；Cleanup 不回滚已提交变化。DD-05 不批准新增 Director 类别。
- **Design Inference：**用可见设备争夺真实单门可体现 sabotage；缺目标 Provider 时仍只是提案。

## Legacy Difference

| 正式旧卡内容 | v2 提案 | 仍待解决 |
|---|---|---|
| 多个目标、Generator 泛化、两个站点、90 秒虚拟倒计时和快照恢复 | 一个真实 Door、一件明确设备；只在真实状态提交后结案，不回滚 | 破坏目的、目标门资格、Door 与设备 owner 未定义 |

## Design Change Log

| Change ID | 调整 | 依据 | 剩余风险 |
|---|---|---|---|
| CHAOS-01 | 只保留一扇目标门 | Phase 8 research matrix | 目标选择 Provider 未实现 |
| CHAOS-02 | 移除 Generator 的泛化供电语义 | P8-SL-003 | 指定门的设施意义仍待证 |
| CHAOS-03 | 不恢复已提交的真实世界变化 | DD-06 | Door commit / owner contract 未实现 |
| CHAOS-04 | SCP-079 资源冲突时 fail-closed | P8-SL-004 | 079 arbitration 与 live 行为未验证 |

## Research Gaps / Owner Decision Dependencies

1. **OWNER DECISION REQUIRED：**什么本局态势足以派 sabotage cell；目标 Door 本轮保持通行是否可接受；哪些路线不可影响。
2. **PENDING PROVIDER：**Door stable identity、路线意义、当前状态、owner、round freshness 与对手目的。
3. **Runtime：**Door / Light / SCP-079 优先级、设备 identity、原子 commit、owner cleanup、有限 TTL。
4. **Research / Live：**无完整 Chaos sabotage 玩家样本；逐图路线、079 active/inactive、安装中断和玩家理解未测。
5. 若目标仅剩任意开门操作，独立身份失败；保留 Event ID 并提出 RECONCEPT，不退化为更强 Chaos Wave。
