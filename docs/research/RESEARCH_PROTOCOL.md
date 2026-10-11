# Emergency Events 研究协议

## 1. 目的与边界

本协议定义 Emergency Events 如何调研设计问题、记录证据、处理冲突，并把研究结论转成可审查的玩法调整。它服务于 [玩法设计规范](../events/standards/EVENT_GAMEPLAY_DESIGN.md)、[使命身份](../events/catalog/MISSION_IDENTITY.md)、[五张样板](../events/samples/EVENT_GAMEPLAY_SAMPLES.md) 与完整 [事件设计](../events/catalog/EVENT_DESIGN.md)。运行时所有权和代码事实仍以 [事件包开发规范](../events/standards/EVENT_PACK_DEVELOPMENT.md)、[架构总览](../current/ARCHITECTURE.md)、[运行时契约](../current/RUNTIME_CONTRACTS.md) 及当前源码为准。

研究须回答：事件放进 SCP:SL 是否合理；单位/组织职责是否匹配来源材料；类似玩法怎样清楚、有选择、有反制、不拖局且会改变回合。允许证据支持当前设计，也允许建议调整、大改、合并、降为 Rare 或删除。研究不得预设事件必须保留，也不得用技术上“做得到”替代玩法判断。

Phase 4 首批仅研究 E11 Sweep、Beta-7 BIO、Nu-7 CBRN、UIU Investigation、设施 Blackout 与其必要身份/机制。逐卡结论只作研究建议，不替代 EVENT_GAMEPLAY_DESIGN 的 KEEP / REWORK / MERGE_FRAMEWORK / RARE / CUT 审核，也不是 M05 ProductionReady。样板的评分量表与风险按现有文档沿用，本协议不另建一套质量分数。

本协议建立时没有执行任何外部研究。已有仓库文本仅作为项目内 研究问题 / 仓库依据；所有外部 证据 字段继续为 `NOT RESEARCHED`。

## 2. 研究原则与分类

每条重要主张分开记录证据类型，至少选一个：

| 主张类型 | 用法 |
|---|---|
| `FACT` | 来源可直接确认的机制、版本、文本或实现事实。写清事实适用版本和原文范围。 |
| `COMMUNITY SENTIMENT` | 玩家表达的偏好、抱怨或体验。只代表被检索到的作者/讨论，不能直接推广到全体玩家。 |
| `SERVER PRACTICE` | 可观察的服务器规则、配置或运行方式。说明谁采用、何时采用及可观察效果；采用本身不等于最佳实践。 |
| `DESIGN INFERENCE` | 根据若干证据对 EE 流程、身份或风险的判断。逐条引用支撑它的 证据 ID，说明推理步骤与替代解释。 |
| `OPEN QUESTION` | 证据不足、无法访问或冲突尚未解决的问题。说明还缺什么、由谁决定。 |

不得把社区意见写成机制事实；不得把单服务器做法写成行业标准；不得把推论伪装成来源原话。事实、意见和推论发生冲突时并列呈现，注明版本、样本与适用范围，不用投票平均掉差异。

### 2.1 可研究性

每个 研究问题 先标注解决途径：

- `RESEARCHABLE`：可由外部事实或经验回答，如当前 Generator 规则、玩家对长站点的报告。
- `PARTIALLY RESEARCHABLE`：证据能约束选项，但项目仍须决定，如 Beta-7 与 Nu-7 CBRN 的最终边界。
- `设计决策`：属于 EE 的目标/权限/价值取舍；研究提供输入，不能代替项目决定，如 UIU 的最终执法权限。
- `运行时决策`：取决于当前代码契约、资源所有权或 API，可由技术审查决定，不应冒充社区偏好。

可同时标两个类别。例如 UIU 证据来源是 Researchable，是否授予拘束权是 Design 决定，读取授权记录的 Provider 是 运行时 决定。外部资料不能单独决定项目规则。

## 3. 五类研究域

每张 样板 依据问题选择相关领域；不适用时写 `N/A` 和理由。

| 领域 | 核心问题 | 主要材料与边界 |
|---|---|---|
| `A — SCP:SL Official / Native Mechanics` | 当前游戏真实有哪些角色、物件、规则和事件顺序？设计是否基于错误机制理解？ | 官方说明、当前版本游戏内可复现行为、版本对应 Wiki/API。核实 Generator、079、Door、Warhead、Decontamination、Escape、Respawn、Spectator、SCP death、Room/Zone、Pickup、队伍、回合 End 等。Wiki 与游戏版本对不上时不称当前事实。 |
| `B — SCP Lore / Source Material` | 单位/组织/SCP 在来源材料中的职责、任务类型、规模和关系是什么？ | SCP Wiki 原始条目与明确引用来源。分开原著主张、适配空间、项目设定改编；不得仅由名称或玩家惯例推断 正典。 |
| `C — Player Community` | 玩家怎样描述清晰、乏味、拖局、喜爱、反感或不公平？ | Reddit、Steam、YouTube、Bilibili、公开论坛/Discord、GitHub 讨论等。记录样本、平台偏差、意见，不将其当普遍民意。 |
| `D — Server / Modded Ecosystem` | 成熟服务器怎样运营类似机制，怎样沟通、反制、避免卡局？ | 不同地区、规模、模组强度和社区风格的公开规则、配置、说明或直接实践。服务器先例是实践，不自动是最佳设计。 |
| `E — 插件与技术先例` | 公开插件/服务器实现怎样跟踪任务对象、角色、HUD、门灯、关系、清理和防卡局？ | EXILED、LabAPI 官方文档/源码、公开插件/服务器实现、维护者 Issue/Discussion。只说明 `TECHNICAL PRECEDENT EXISTS`；当前 EE 能否安全实现必须另做 运行时/Code 审查。 |

同一材料可支持不同域中的不同主张，但须拆分 主张类型。例如插件说明可以证明某接口存在，不能证明玩家喜欢其玩法。无法分清一手与转述时降低来源等级并记局限。

## 4. 来源类别与证据权重

来源类型和证据权重是两个独立字段。来源类别 描述来源与主张的关系；证据 Weight 描述当前这项主张被支持到什么程度。不得把 S1 自动写成所有主张的 A，也不得把大量互相转载的页面当独立来源。

### 4.1 来源类别

| 级别 | 定义 / 示例 | 使用边界 |
|---|---|---|
| `S1 — First-party / Primary` | Northwood 官方公告/文档/更新日志；SCP Wiki 原始条目及其引用来源；插件官方仓库/API/发布说明；服务器自有规则/文档/配置。 | 最适合确认该发布者直接控制的事实。SCP Wiki 条目中的引文要追到原始来源，若只有 Wiki 编辑文本则注明。 |
| `S2 — Direct Practitioner 证据` | 服务器管理员/开发者的具体实践说明、插件作者文档、公开配置、维护者对 Issue/Discussion 的解释。 | 支持运营和实现案例；作者说明不能自动证明实际服内效果。 |
| `S3 — Repeated Community 证据` | 多个相互独立的玩家讨论、视频/评论或不同公开社区中反复出现的相似体验。 | 只支持“检索样本中重复出现的观点”，不代表随机、代表性或总体调查。 |
| `S4 — Individual Experience` | 一篇详细长评、一名玩家的完整视频/实战记录、一个服务器玩家反馈。 | 发现失败模式与形成假设；不可单独概括社区趋势。 |
| `S5 — Weak / Unverified` | 无来源转贴、搜索摘要、模型记忆、无法确认版本/作者的二手说法、孤立短评。 | 只作查找线索，不作为正式结论证据。 |

页面的身份按具体主张判定：例如官方 Wiki 是机制说明的近一手参考，但非游戏内复现；公开服务器配置是该服如何配置的直接证据，不是玩家接受度证据。标明这一区别。

### 4.2 证据权重

| 权重 | 含义 |
|---|---|
| `A` | 直接且适用的一手/原始证据，明确回答该主张；若事实版本相关，版本对应。 |
| `B` | 多个独立成熟实践或高质量直接来源相互印证；样本并非重复转述。 |
| `C` | 多个独立社区材料呈现同方向趋势，但样本范围、代表性或直接性有限。 |
| `D` | 单一高质量案例/个体体验，适合发现问题或解释案例。 |
| `E` | 弱、二手、版本未知或尚未核实；只能作 Lead。 |

权重针对单条 Claim，不给整篇文章打总分。若同级证据互相矛盾，记录各自权重与适用条件，将结论标 `CONFLICTING EVIDENCE`，不可用平均值掩盖冲突。

## 5. 证据记录与来源审计

所有改变设计判断的重要主张都要有 证据 ID，并能从 研究档案 追溯原始来源。研究档案 可另存链接与资料；事件正文不需复制长引文。摘录只保留理解主张所需的短句/摘要，注意来源许可。

### 证据记录字段

```text
Evidence ID:
Domain: A | B | C | D | E
主张类型： FACT | COMMUNITY SENTIMENT | SERVER PRACTICE | DESIGN INFERENCE | OPEN QUESTION
来源类别： S1 | S2 | S3 | S4 | S5
标题：
URL / Stable Reference:
发布者 / 作者 / 社区：
发布日期 / 更新日期： UNKNOWN if unavailable
访问日期：
游戏版本 / 插件版本 / 服务器时期： UNKNOWN if unavailable
版本状态： CURRENT | RECENT BUT VERSION-SENSITIVE | HISTORICAL | VERSION UNKNOWN
平台 / 地区 / 服务器类型： N/A where irrelevant; UNKNOWN if unknown
相关引文或摘要： brief, faithful summary
支持或挑战的主张：
Evidence Weight: A | B | C | D | E
Independent Source Group: identify original post/video/release when mirrored
Limitations / Bias / Access 备注：
```

搜索结果摘要、AI 摘要和模型回答只用于发现来源。正式记录前尽量打开原始页面，核对上下文、作者、日期、版本及是否转述另一份资料；原页无法访问则记 `ACCESS LIMITATION`，不要按摘要补写。引用论坛观点时记录贴文上下文、回复链与讨论量（能确认时），不把点赞数当随机投票。

### 证据 与 发现 的分离

证据记录 记录来源本身。研究 发现 是一个可证伪主张，至少写 主张类型、发现、证据 ID、Weight/置信度、相反证据、适用范围、Design 影响。一个 发现 可引用多条 证据；一条 证据 也可能挑战而非支持当前设计。无可追溯 证据 ID 的重要事实保持 待解决 问题。

## 6. 版本、日期与时间窗口

检索时记录访问日期；源材料的发布日期/更新日期未知就写 `UNKNOWN`。机制、地图、SCP 能力、Respawn、Role、Item、API 和插件研究尽量同时记录 SCP:SL Game Version、EXILED/LabAPI/Plugin Version 与 服务器 Era。无从核对时标 `VERSION UNKNOWN`，不能把旧资料改写成当前事实。

版本状态统一使用：

- `CURRENT`：来源明确对应当期版本，或当期游戏/代码已复现。
- `RECENT BUT VERSION-SENSITIVE`：近 12–24 个月资料，但仍可能因热修/配置变化失效。
- `HISTORICAL`：早期机制或长期争议；解释其对当前设计仍有参考价值。
- `VERSION UNKNOWN`：原始版本无法确认。

Phase 4 玩家、服务器和插件资料优先最近 12–24 个月，并记录实际日期而非推算。原著可用更早来源；经典服务器经验、长周期社区争议与旧实现也可纳入，但说明为什么对当前问题仍有参考价值。若版本变化使结论不再可比，应拆为不同 发现。

## 7. 查询策略与 查询日志

先把问题写成中性、可证伪句，再设计搜索，不先找支持方案的关键词。重要问题至少考虑：初始搜索、反向/失败搜索、替代表述搜索；需要时增加具体服务器、中文社区、国际社区查询。此为防偏差的检查方向，不要求机械重复无价值搜索。

每个核心玩法机制均需 `Support Search` 与 `Failure Search`。例如调查黑障可分别找“玩法如何运作/何时有效”和“过暗、camping、无聊、拖局、看不懂、妨碍逃生”等反面案例。当前样板的 40 个 研究问题 全部逐题保留并解决，不得只查支持性问题。

### 查询日志 字段

```text
Query ID:
研究问题 / Claim:
检索意图： INITIAL | COUNTER | ALTERNATIVE WORDING | SERVER-SPECIFIC | CHINESE COMMUNITY | INTERNATIONAL COMMUNITY
研究领域 / 平台 / 网站：
Query:
检索日期：
是否有用： YES | NO | PARTIAL
产生的证据 ID：
备注： 重要的无结果/访问限制/检索范围
```

记录能说明研究覆盖范围、出现关键证据或揭示缺口的查询即可，不保存无用搜索流水。没有搜到资料不证明不存在；若合理搜索仍无来源，记录 `INSUFFICIENT EVIDENCE` 和已覆盖范围。

## 8. 分领域研究方法

### 8.1 SCP:SL 原版机制基线

对每张 样板 建立 原生 Mechanic 基线：列出直接依赖的原版机制、相关版本、已确认事实、未知顺序/服务器差异。优先官方当前资料并在关键事实上交叉核对当前游戏/源码/API。重点核实 Generator/079、Door、Warhead、Decontamination、Escape、SCP death、Respawn、Spectator、Room/Zone、Pickup、Surface、Faction 与 回合 End。

若原设计把机制理解错，先登记设计影响并回到 玩法设计；不要用调数值把错误前提盖住。客户端表现、网络时序和地图几何无法静态确认时，明确需要服端复现/RuntimeHarness。玩家 Wiki、旧指南只作版本敏感参考，除非当期确认。

### 8.2 原著设定基线

每个组织/异常角色先记录原著的 `Primary Function`、`Typical Threat / Mission Type`、`Operational Scale`、`Relationship to Foundation / GOI`、`Known Specialization`，每个主张绑定原文证据与范围。随后对照当前事件，分类：

- `SOURCE-DERIVED`：关键职责由来源直接支持。
- `REASONABLE ADAPTATION`：保留核心使命，压缩时长/人数/设备以适配 SL，并写出 项目设定改编。
- `AGGRESSIVE ADAPTATION`：仍可解释，但偏离明显，必须说明取舍并接受审核。
- `WEAKLY RELATED`：只有名称/设备等弱连接，需重设单位或任务。
- `CONTRADICTORY`：与可靠来源直接冲突，先解决冲突再推进。

“设定 合适”不能自动保留不好玩的设计；玩法 强也不能掩盖明显职责错配，应考虑换单位、重设使命或明确适配。未知不能凭记忆填充；以 `NOT RESEARCHED` 或 `OPEN QUESTION` 记录。

### 8.3 玩家社区

逐个研究 Task Clarity、决策、反制、Downtime、Travel Time、Camping、Spectator Waiting、Role Confusion、特殊单位强弱、目标 Abuse、信息过载、CASSIE/HUD 负担、地图适配、回合时长、可重玩性、新鲜感衰减与强迫参与。除玩家自述外，也观察玩法结构：是否有选择、风险收益、双方交互、恢复路径、真实状态变化。

区分原帖作者、回复者、视频作者、画面实际显示和评论；不以单条高赞帖代表玩家整体。只有多个相互独立来源重复出现时，才可写“检索样本中反复出现”；建议给出 n、独立讨论数、平台和日期范围。即便如此也不称“社区普遍认为”。样本太窄即写 `INSUFFICIENT EVIDENCE`。

尽量同时查中文与国际社区，并至少尝试中文视频/讨论和国际 Reddit/Steam/YouTube 等公开来源。平台用户不同：Reddit 不代表中文玩家或全部 SL 玩家。某一侧材料不足就标 `COVERAGE GAP`，不可用另一侧代替。Discord 只用公开可访问或明确授权内容；私密社区不可访问时记录 `ACCESS LIMITATION`。

### 8.4 服务器与改造生态

尽量比较多个彼此独立社区，不以找到的一台服务器代表行业。按可获得材料覆盖并说明偏向：Vanilla+、Lightly Modded、Heavily Modded、事件-focused、Roleplay-heavy、High-population、Small-community；也记录地区差异。建议至少形成三个独立社区案例再写比较性总结；做不到就按已得案例描述，不泛化并标覆盖缺口。不同规则/模组强度的服务器不可仅凭名称当同类样本。

每个服务器案例尽量填写：

```text
Server / Community:
Region:
Approximate Scale:
Modding Style:
Relevant Feature:
How It Works:
Player Communication:
Counterplay:
Anti-Stall:
Respawn Interaction:
Observed Strength / Weakness:
Source / Accessed Date / Version:
Confidence:
```

未知字段写 `UNKNOWN`。明确该做法是否由公开规则、配置、开发者说明或有限录像证明；录像不能代表完整运营。提取可迁移的 Design Lesson（例如丢失目标须有恢复/结束方式），不复制服务器的名字、数值、代码或整张 事件。记录实际与原版波次、观察者等待、回合结束的关系。

### 8.5 插件与技术先例

检查官方文档/源码、公开插件、LabAPI/EXILED 项目和维护者讨论，记录它具体解决了什么、版本、owner/lifecycle、限制和已知失败。只报告 `TECHNICAL PRECEDENT EXISTS`，不得推导当前 Emergency Events 已可安全调用，也不得为设计问题暗中实现代码。是否满足当前 M01–M07/M05、Shared HUD、Badge、WorldEffect、cleanup、API 与服务器构建契约，属于独立 运行时/Code 审查。

## 9. 反向证据 与相反解释

每个支持当前设计的重要 发现 都必须进行 反向证据 搜索。问：类似 MTF 什么时候显得过多、身份混乱、侵蚀普通增援价值？玩家何时厌烦其机制？能否找到失败案例、弃用实现、反向服务器选择、玩家反感或不同地区意见？同样给反方观点 来源类别、证据 Weight 与版本。

若按合理查询没有发现反例，写 `COUNTER-EVIDENCE SEARCHED, NONE FOUND`，列搜索范围与日期。这只表示在记录范围内未找到，不证明不存在。若反例适用于不同版本/文化/服型，应保留条件，不强行折衷。通过反证检查后也可能得到 待解决 问题。

## 10. 失败 模式 与 正向 模式 分类

在每个 研究档案 中只选有证据或有清楚结构依据的标签；不要为了标签数量强行打分。新问题可以新增标签并注明定义，不能静默改变既有标签含义。

### 失败模式分类

- `UNCLEAR_OBJECTIVE` — 玩家不知道目标/下一步。
- `EXCESSIVE_TRAVEL` — 行程吞掉有效任务时间。
- `STATIC_HOLD` — 长时间无决策守点/站读条。
- `NO_COUNTERPLAY` — 对手无法影响目标或选择。
- `ONLY_KILL_COUNTERPLAY` — 唯一反制是杀光任务方。
- `OBJECTIVE_HIDING` — 藏目标可无限阻塞。
- `TARGET_LOSS` — 目标丢失/销毁后没有合理结案。
- `ROLE_CONFUSION` — 玩家看不懂身份、权限或敌友。
- `RESPAWN_STARVATION` — 事件占用观察者/挤压正常重生机会。
- `ROUND_STALL` — 活动/条件拖住回合结束。
- `EVENT_HIJACKS_ROUND` — 强迫非参与者围绕事件行动。
- `OVERPOWERED_SPECIAL_UNIT` — 专属队伍过强或剥夺普通玩家玩法。
- `UNDERPOWERED_EVENT_UNIT` — 任务方缺乏行动能力/信息。
- `UI_OVERLOAD` — HUD/广播/提示相互淹没。
- `CASSIE_OVERUSE` — 广播频繁或疲劳。
- `RNG_DEPENDENCY` — 关键流程过度依赖随机/不可控条件。
- `CUSTOM_OBJECT_CONFUSION` — 定制物不清楚其用途/归属。
- `MAP_DEPENDENCY` — 只在少数地图/房型可执行。
- `ONE_SIDED_FUN` — 玩法只让一侧有决策或乐趣。
- `DEAD_PLAYER_DOWNTIME` — 死亡后长时间无可参与内容。
- `NOVELTY_ONLY` — 新鲜点不足以支撑重复体验。
- `LORE_NAME_ONLY` — 玩法与组织职责无关，只借用名称。

### 正向模式分类

- `CLEAR_SHORT_TERM_GOAL` — 玩家随时能说出当前目标。
- `MEANINGFUL_BRANCHING` — 信息/风险使不同选项改变行动。
- `VISIBLE_WORLD_CHANGE` — 行为造成玩家能察觉的真实状态变化。
- `NATURAL_SL_OBJECT` — 核心玩法使用真实 SL 角色/物件/地点。
- `MULTIPLE_SOLUTIONS` — 不同可理解策略均能推进或承担代价。
- `ACTIVE_COUNTERPLAY` — 对手能通过非纯击杀动作影响目标。
- `ROLE_SPECIALIZATION` — 单位使命改变行为而非只改数值。
- `INFORMATION_DISCOVERY` — 新信息改变路线、判断或目标。
- `AREA_CONTROL` — 争夺可理解、有边界的空间。
- `OBJECTIVE_RECOVERY` — 丢失目标有可观察的找回/结案方式。
- `ESCALATION` — 升级由玩家/真实状态触发，并有回应机会。
- `TEAM_COORDINATION` — 不同岗位互相支援且人数不足可降级。
- `OPTIONAL_PARTICIPATION` — 事件外玩家仍可继续原回合。
- `GOOD_SPECTATOR_REENTRY` — 参与/死亡/重生关系清晰且不饿死原版波次。
- `ROUND_STATE_REACTIVITY` — 玩法随本局真实状态适配，不假造事实。

## 11. 研究偏差与覆盖检查

每个 研究档案 结尾逐项看相关偏差，并写对结果的影响；适用项不确定时也可标 `POSSIBLE`。

- `Selection Bias`：被检索到/仍在线的服与帖子是否特殊？
- `Survivorship Bias`：只看仍在运营的服务器，忽略失败/弃用案例？
- `Platform Bias`：平台和内容格式排除了哪些玩家？
- `Region Bias`：中英文/地区覆盖是否失衡？
- `Version Bias`：引用旧地图、旧机制、旧 API？
- `Server Culture Bias`：RP、竞技、混合服习惯是否不同？
- `Vocal Minority Bias`：少数积极发言者是否被误当多数？
- `Confirmation Bias`：是否只搜支持当前样板的词？
- `Novelty Bias`：新鲜期的正面评价能否代表长期重玩？
- `Source Dependence`：多个结果是否重复同一原帖/视频/公告？
- `Access / Language Coverage`：不可访问社群或翻译损失是否改变样本？

总结主要样本偏向与无法覆盖的人群，不用“多样化”一词掩盖缺口。

## 12. 事件研究档案模板

每个 Phase 4 样板建立可追溯 研究档案。重要 证据、发现 与 问题 用稳定 ID 交叉引用；未使用章节注明 N/A 和理由。

```text
# 事件研究档案

## 1. 研究目标
Event ID:
当前设计状态 / 修订版本：
研究问题（含可研究性分类与优先级）：
范围 / 不在范围内：

## 2. SCP:SL 原版机制基线
相关原版机制：
游戏 / 地图 / API 版本与日期：
已确认事实［证据 ID］：
待解问题 / 实服核对：

## 3. 原著设定基线
相关单位 / GOI / SCP：
主要职责 / 威胁或任务 / 行动规模 / 关系 / 专业领域：
来源支持的职责［证据 ID］：
项目设定改编空间：
潜在冲突：
原著设定评估： SOURCE-DERIVED | REASONABLE ADAPTATION | AGGRESSIVE ADAPTATION | WEAKLY RELATED | CONTRADICTORY | OPEN

## 4. 社区证据
正面反馈［证据 ID］：
负面反馈［证据 ID］：
重复出现的顾虑 / 偏好（独立样本数、日期、平台）：
平台覆盖 / 覆盖缺口：

## 5. 服务器先例
可比较的服务器案例［案例 ID］：
样本构成 / 地区 / 规模 / 模组偏差：
可比较的机制 / 沟通 / 反制 / 防拖局措施：
观察到的取舍：

## 6. 插件与技术先例
实现案例［证据 ID］：
实现模式 / 版本 / 所有权 / 清理：
已知限制：
状态：仅作为技术先例；是否兼容当前 EE 仍需运行时审查。

## 7. 失败模式
适用标签：
证据 / 严重程度 / 受影响方 / 条件：

## 8. 有效设计模式
适用标签：
证据 / 模式有效的原因：

## 9. 反向证据
被挑战的初始主张：
查询 / 证据 ID：
其他解释：
已检索反向证据，但未找到（仅适用时填写）：

## 10. 设计发现
发现 ID / 主张类型 / 证据 ID / 权重 / 置信度：
看起来成立的内容：
看起来薄弱的内容：
需要重做的内容：

## 11. 研究问题结论
逐个研究问题 ID 填写：
Status: ANSWERED | PARTIALLY ANSWERED | CONFLICTING EVIDENCE | INSUFFICIENT EVIDENCE | NOT RESEARCHED
证据 ID：
发现：
设计影响：
剩余不确定性：

## 12. 设计影响
各项发现的建议： NO CHANGE | MINOR CHANGE | MAJOR REWORK | MISSION CHANGE | RARE CANDIDATE | CUT CANDIDATE
说明建议如何由证据得出，并区分研究建议与最终设计审查结论：

## 13. 置信度
HIGH | MEDIUM | LOW；填写依据、证据覆盖范围和限制：

## 14. 偏差与覆盖缺口
偏差检查结果：
覆盖缺口 / 无法访问的来源 / 后续工作：

## 附录：证据记录与查询日志
列出稳定的证据 ID 和查询 ID，并提供足以打开所有引用来源的信息。
```

### 研究问题结论

逐题只选：

- `ANSWERED`：足够适用证据支持有边界的结论。
- `PARTIALLY ANSWERED`：部分要点已确认，其余条件/样本未解决。
- `CONFLICTING EVIDENCE`：可靠材料相互冲突，需保留不同解释。
- `INSUFFICIENT EVIDENCE`：按合理检索仍无足够资料。
- `NOT RESEARCHED`：尚未执行。

对每题填写 证据、发现、Design 影响；不能完成后只留链接。改写/合并问题须保留原 ID 和映射，避免问题消失。

## 13. 跨事件研究矩阵

五张 样板 各自 研究档案 完成后，建立一张横向比较矩阵。每格使用短结论或 `INSUFFICIENT EVIDENCE`，回链 发现 ID，不对五个分数求总分。

| 样板 | 社区 Familiarity | 新颖度 | 任务清晰度 | 反制方式 | 拖局风险 | 服务器先例 | 设定置信度 | SCP:SL 整合度 | 技术先例 | 研究置信度 |
|---|---|---|---|---|---|---|---|---|---|---|
| FOUNDATION_E11_SWEEP |  |  |  |  |  |  |  |  |  |  |
| FOUNDATION_BETA7_BIO |  |  |  |  |  |  |  |  |  |  |
| FOUNDATION_NU7_CBRN |  |  |  |  |  |  |  |  |  |  |
| GOI_UIU_INVESTIGATION |  |  |  |  |  |  |  |  |  |  |
| CHAIN_FACILITY_BLACKOUT |  |  |  |  |  |  |  |  |  |  |

横向分析 EE 内流程、对象、反制与结果的重复，也比较外部常见玩法。独立来源、平台与服务器类型不平衡时在矩阵结论注明；不得因单卡单看“可行”就忽略五卡组合后相似。

## 14. 发现对设计的反向作用

每个重要 发现 必须填写 Design 影响。可用：`NO CHANGE`、`MINOR CHANGE`、`MAJOR REWORK`、`MISSION CHANGE`、`RARE CANDIDATE`、`CUT CANDIDATE`，并说明如何从证据得出结果。例：若多个独立案例显示长时间静态站点容易 camping/拖局，可建议把单次长读条拆成有路线/中断决策的短交互；必须引用实际 证据 ID，不能把示例当作已发生调研结果。

研究建议不是最终 Design 审查 结论。若 设定契合度 高但玩法无聊、拖局或无法理解，仍可大改/合并/删除；若玩法有趣但组织职责错配，考虑更换单位或明确 项目设定改编。所有更改回到 [玩法设计规范](../events/standards/EVENT_GAMEPLAY_DESIGN.md)，保留版本和 研究档案 revision，更新受影响的 验收 Tests；运行时 Mapping 不能替代设计改写。

## 15. 研究停止条件与研究门槛

单个问题在以下任一条件成立时可停止搜索：

1. 高质量且版本适用的一手证据直接回答主张。
2. 多个独立来源形成稳定、限定范围的趋势，继续查询的边际价值低。
3. 来源持续冲突，已有足够材料明确写 `CONFLICTING EVIDENCE` 并解释差异。
4. 完成合理的 初始、反向和替代表述 搜索仍没有可靠材料，标 `INSUFFICIENT EVIDENCE` 和覆盖范围。

“还能继续搜”本身不是不停止的理由。若高优先级结论只有 E/D 级材料，需保持低 置信度 或 待解决 问题，不能靠堆数量升级。停止后仍可因游戏重大版本变化重开版本敏感问题。

一张 样板 通过 研究门槛 至少具备：

- 核心 原生 SL 机制和版本已核实，遗留差异标清。
- 核心 使命身份 有原著依据，或明确写出经接受的 项目设定改编。
- 核心玩法循环有相关社区/服务器证据；范围与样本偏差透明。
- 主要失败模式已主动搜索，支持性结论至少尝试一项反证。
- 核心 研究问题 已回答，或逐项说明冲突/证据不足及设计决策归属。
- Coverage Gaps、偏差、Design 影响 与 置信度 已总结。
- 每项重要结论可回溯 证据 ID，未把弱证据写成共识。

Gate 通过只代表 研究 阶段完成；不表示 玩法 审查、M05/运行时 契约、实现、构建或服务器验证通过。

## 16. Phase 4 执行顺序与范围

按顺序处理，避免先看社区评论再挑选支持资料：

1. **阶段 1 — SCP:SL 原版基线**：核对游戏对象、版本、事件时序和当前规则。
2. **阶段 2 — 原著设定依据**：核对单位/组织/异常职责及适配边界。
3. **阶段 3 — 服务器 / 插件先例**：观察不同服务器的运营实例和公开实现，分开实践与技术可行性。
4. **阶段 4 — 玩家社区**：同时查中英文玩家体验、偏好、失败与替代方案。
5. **阶段 5 — 反向证据**：主动挑战早期结论，检查版本、平台、样本和反例。
6. **阶段 6 — 综合分析**：逐题给状态、Design 影响、置信度、偏差与 Gate 建议。

初始范围只有五张 样板 及必要机制/身份：E11、Beta-7、Nu-7、UIU、设施 Blackout。首先验证五张研究方法可用，再决定是否扩展其余事件；本协议不授权第一轮重查全部 47 张卡。每个核心主张做问题驱动的搜索，记录关键 查询 和证据而非堆无关链接。

## 17. 初始验证目标 — 当前 12 项风险

以下映射承接 [样板 风险登记表](../events/samples/EVENT_GAMEPLAY_SAMPLES.md)。研究领域指可提供证据的方向；标为 设计 / 运行时 的问题须另行由项目决定，不能让网络替代契约。

| ID | 当前风险 | 研究域与问题类型 | 需要形成的结果 |
|---|---|---|---|
| R01 | 默认约 45 秒污染，队伍可能到达前消退 | A：地图/移动与效果事实；C/D：跑图、目标 时长、等待体验 | 到达时间范围、有效操作窗与否；超时应适配任务，不假造污染扩散。 |
| R02 | 仅角色威胁的 Beta-7 分支可能像 E11 | B/C/D：职责、特殊 MTF 玩法、玩家辨识度；`PARTIALLY RESEARCHABLE` | 判断该分支能否成立；无法成立时由项目决定删除/改资格/改使命。 |
| R03 | 两人 Nu-7 任务可能退化成搬物 | C/D：小队规模、运输/护送实践、反制/拖局 | 比较缩减后的决策和互动是否足够；不以外服数值直接定人数。 |
| R04 | BIO 两卡事实、来源 与 AnyOf 未冻结 | A/E 提供事实与技术先例；`运行时决策` / `设计决策` | 确认污染/角色事实和版本；任务性质、资格组合与 M05 接线由项目明确，不假装社区可决定。 |
| R05 | UIU 批准来源与合法处置 事实提供器缺失 | B：单位/执法依据；C/D：证据任务与可读性；`运行时决策` | 区分身份设计问题和证据来源缺口；不得由外部案例替 EE 发明犯罪历史。 |
| R06 | UIU Tutorial 生命周期、回合 End 与抢装备风险 | A：角色/回合规则；D/E：自定义阵营与装备保护实践；`运行时决策` | 记录原版结局交互、服务器处理与滥用方式；Tutorial continuation/约束仍需项目契约。 |
| R07 | Generator 恢复关联可能误导 SCP-079 收容语义 | A：当前 Generator/079 官方机制、版本与可复现行为 | 核对本机理能否不改写原版目的；若不行，调整事件对象/流程。 |
| R08 | 门灯多 owner 仲裁与出口安全未知 | D/E：资源写入、并发与清理先例；地图/实服检查；`运行时决策` | 记录兼容失败和安全出口实践；由 运行时契约 定资源仲裁，不凭社区投票定 API。 |
| R09 | 样本/证据藏匿、标识与目标丢失风险 | C/D/E：Pickup 目标、追踪与 anti-stall 案例 | 评估可见性、可恢复性、失物结案；接口/序列所有权属于技术审查。 |
| R10 | 没有陌生读者、服务器或玩家验证 | C/D：外部可读性 验证 | 后续安排读者复述/小规模场景走测；公开资料不能代替本项目玩家测试。 |
| R11 | E11 原卡 D 级处置与救援口径冲突 | 当前文档一致性；需要时 C：可读性反馈；`设计决策` | 先由项目明确关系/权限，再决定是否需要外部证据；本协议不为 E11 授予伤害许可。 |
| R12 | 正式胜负与可选 目标 边界待冻结 | 当前设计/运行时 contract；`设计决策` / `运行时决策` | 明确 SpawnOnly 与 目标 完成/部分结果、不可逆原版结果及结案边界；外部研究只作参考。 |

12 项当前都没有本协议新增的 研究 证据；保留对应 样板 状态，不能把此映射报告成已研究。

## 18. 本轮状态

本协议定义将来的流程、记录和准入，不含外部来源采集。五张 样板 的 40 个问题与现有 12 项 RISK 仍待 Phase 4 处理；相关 研究 证据 仍是 `NOT RESEARCHED`。维护协议时只更新研究方法与模板；新证据必须写入 研究档案，结论必须能反向影响 玩法设计。
