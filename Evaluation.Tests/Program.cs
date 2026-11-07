using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using EmergencyEvents.Crisis;
using EmergencyEvents.Crisis.Detectors;
using EmergencyEvents.Director;
using EmergencyEvents.Director.TestEvents;
using EmergencyEvents.Disorder;
using EmergencyEvents.Evaluation;
using EmergencyEvents.O4;
using EmergencyEvents.RemoteAdminCommands;
using EmergencyEvents.Reinforcement;
using EmergencyEvents.RoundCore;
using EmergencyEvents.Runtime;
using EmergencyEvents.Telemetry;

namespace EmergencyEvents.Evaluation.Tests;

internal static class Program
{
    private static int Main(string[] args)
    {
        if (args.Length == 1 && args[0] == "--hud-samples") { HudSamples.Write(); return 0; }
        if (args.Length == 1 && args[0] == "--badge-samples") { HudSamples.WriteBadges(); return 0; }
        (string Name, Action Body)[] tests =
        {
            ("事件预留冲突不产生部分分配", EventParticipantReservationTests.BatchConflictIsAtomic),
            ("M05 启动时拒绝其他回合的有效上下文", DirectorStartRejectsOtherRoundContext),
            ("M05 提交时拒绝其他回合的有效上下文", DirectorCommitRejectsOtherRoundContext),
            ("事件预留过期后旧所有者不能释放新预留", EventParticipantReservationTests.ExpiryAndStaleOwnerCannotReleaseNewLease),
            ("事件预留按会话与生命身份失效", EventParticipantReservationTests.SessionInvalidationAndLifeIdentity),
            ("事件实例拒绝失效数据和非法状态转换", EventParticipantReservationTests.LifecycleRejectsStaleAndInvalidTransitions),
            ("事件预留回合结束拒绝迟到回调", EventParticipantReservationTests.RoundCleanupBlocksLateCallbacks),
            ("准备阶段成员失效取消整批预留", EventParticipantReservationTests.LostParticipantCancelsPreparingBatch),
            ("活动事件成员保留至显式释放", EventParticipantReservationTests.ActiveReservationPersistsUntilExplicitRelease),
            ("并发预留同一参与者只有一个获胜", EventParticipantReservationTests.ConcurrentRequestsHaveOneWinner),
            ("RoundSnapshot 保留锁定回合起始状态", RoundSnapshotRetainsLockedStartState),
            ("EvaluationOptions 暴露固定默认值和五组阈值", DefaultOptionsExposeFixedValues),
            ("非法 PopulationTier 会被理论等级解析器拒绝", InvalidPopulationTierIsRejected),
            ("非法阈值数组回退到默认六项契约", InvalidThresholdArraysFallBackToDefaults),
            ("快照集合会复制输入并保持只读", SnapshotsDefensivelyCopyCollections),
            ("负值和空值回退到安全默认值", InvalidInputsUseSafeDefaults),
            ("理论等级覆盖五档六级阈值上下边界", TheoreticalLevelsRespectAllTierThresholdBoundaries),
            ("SCP Presence 按开局数量计算并限制范围", ScpPresenceUsesStartingCount),
            ("SCP Health 只计算有效主要 SCP", ScpHealthUsesValidMainScpData),
            ("SCP Health 覆盖死亡、Hume 和零最大值", ScpHealthHandlesDeadAndZeroMaximum),
            ("049-2 压力按满压数量计算并封顶", ZombiePressureUsesConfiguredFullPressure),
            ("049-2 压力覆盖每个数量点", ZombiePressureCoversEveryCount),
            ("SCP-079 压力按等级映射", Scp079PressureUsesTierMapping),
            ("非法 SCP-079 等级采用安全 Clamp 策略", InvalidScp079TierIsClampedSafely),
            ("Foundation Combat 压力覆盖精确占比边界", FoundationCombatPressureUsesExactShareBoundaries),
            ("SCP Combat Equivalent 使用浮点僵尸折算", ScpCombatEquivalentUsesFloatingPoint),
            ("Spectator 压力覆盖精确比例边界", SpectatorPressureUsesExactRatioBoundaries),
            ("支援失败按已完成波次和严格存活率边界计算", ReinforcementFailureUsesCompletedWavesAndStrictBoundaries),
            ("连续两次高失败波次增加 Bonus", ReinforcementFailureAddsConsecutiveFailureBonus),
            ("未成熟波次不遮蔽最近成熟波次", ImmatureWaveDoesNotOverrideMatureWave),
            ("时间压力覆盖全部精确时间边界", TimePressureUsesExactBoundaries),
            ("战略风险只计算核弹取消次数", StrategicHazardCountsOnlyCancellations),
            ("总分限制范围且不重复计算持久调整", ResponseScoreClampsAndPreservesPersistentAdjustment),
            ("Threat Trend 覆盖历史不足和全部边界", ThreatTrendUsesHistoryBoundaries),
            ("Foundation Strength 覆盖全部占比边界", FoundationStrengthUsesExactBoundaries),
            ("Wave Performance 覆盖表现和团灭优先级", WavePerformanceUsesCompletedWaveBoundaries),
            ("Recent Battlefield Momentum 覆盖正负和一比零", BattlefieldMomentumUsesRecentLossBoundaries),
            ("Control State 覆盖六个固定场景", ControlStateUsesFixedScenarios),
            ("Collapse B 可独立命中且不依赖 A/C", CollapseConditionBIsTriggeredInIsolation),
            ("Collapse B 需要满足 Natural Score 条件", CollapseBRequiresNaturalScore),
            ("Threat Improving 时阻止 Collapse C", ImprovingThreatBlocksCollapseC),
            ("高分结果受 Control 上限限制", HighScoresRespectControlCaps),
            ("低理论等级不会被 Collapse 抬高", LowTheoreticalLevelIsNotRaisedByCollapse),
            ("连续评估不产生等级滞后", SequentialEvaluationHasNoLevelLag),
            ("EvaluationHistory 保持 Ring Buffer 和只读集合", EvaluationHistoryMaintainsRingBufferContract),
            ("EvaluationHistory 容量 20 且 25 次后仍可查询", EvaluationHistoryRetainsExactlyTwentyEntries),
            ("评估结果不会偷偷写入历史", EvaluationDoesNotPublishToHistory),
            ("结果代码使用锁定档位且不带危机标签", ResultCodeUsesLockedTierWithoutCrisisTag),
            ("D-LRC 调度从 391 秒开始并使用 30 秒步长", EvaluationScheduleUses391SecondStart),
            ("战场动量只保留窗口内死亡并支持清理", BattlefieldMomentumTracksWindowAndCleanup),
            ("评估日志包含最终代码和核心分数", EvaluationLogContainsCodeAndScore),
            ("异常数值不会污染 Response Score", InvalidHealthCannotPoisonScore),
            ("详细日志包含人工复算所需的分项和原始数据", EvaluationLogContainsEveryRecalculationComponent),
            ("死亡清除 Badge 后不再保留旧玩家映射", BadgeRegistryRemovesBadgeAfterDeath),
            ("SCP-939 最多两只且其他 SCP 不重复", ScpRolePolicyLimits939AndDeduplicatesOthers),
            ("强制重启按顺序清理全部回合状态", RoundRestartResetsAllRoundState),
            ("Primary Wave 五档人数上限符合规格", PrimaryWaveCapsMatchSpecification),
            ("Primary Wave 上限只能截断原版人数", PrimaryWaveCapsNeverExpandVanillaWave),
            ("Primary Wave 始终使用开局锁定档位", PrimaryWaveUsesLockedPopulationTier),
            ("仅在配置启用时取消 Mini-Wave", MiniWaveCancellationRespectsConfiguration),
            ("Mini-Wave 只在刷新边界取消以避免原版重试", MiniWaveCancellationUsesRespawningBoundary),
            ("Late Join 依旧保留在原版选中的名单内", PrimaryWaveCapPreservesVanillaSelection),
            ("Major Wave History 轮转、去重与清理正确", MajorWaveHistoryRollsOverDeduplicatesAndCleansUp),
            ("Primary Wave 按刷新阵营使用 60/15 计时器增量", PrimaryWaveTimerExtensionMapsSpawningAndOpposingTimers),
            ("Foundation Wave 使用动态原版计时器", FoundationWaveUsesDynamicVanillaTimers),
            ("Chaos Wave 使用动态原版计时器", ChaosWaveUsesDynamicVanillaTimers),
            ("原版 Timer Passed 归零才视为 Reset 完成", VanillaResetRequiresFreshTimer),
            ("Primary Wave Timer Extension 为零时不修改计时器", DisabledPrimaryWaveTimerExtensionDoesNotApply),
            ("Mini-Wave 不应用 Timer Extension", MiniWaveDoesNotApplyTimerExtension),
            ("零人 Primary Wave 不应用 Timer Extension", ZeroSpawnPrimaryWaveDoesNotApplyTimerExtension),
            ("未完成 Primary Wave 不应用 Timer Extension", IncompletePrimaryWaveDoesNotApplyTimerExtension),
            ("同一波次不得重复应用 Timer Extension", DuplicateWaveDoesNotApplyTimerExtension),
            ("MTF Primary Wave 被识别为 Timer Extension 目标", NtfPrimaryWaveIsTimerExtensionTarget),
            ("CI Primary Wave 被识别为 Timer Extension 目标", ChaosPrimaryWaveIsTimerExtensionTarget),
            ("Timer Extension 不产生第二次 POST_MAJOR_WAVE", TimerExtensionDoesNotDuplicatePostMajorWave),
            ("非法 Timer Extension 配置回退到安全默认值", InvalidTimerExtensionConfigurationFallsBackSafely),
            ("刷新方和对方可以独立禁用计时器增量", TimerExtensionSidesCanBeDisabledIndependently),
            ("Timer Extension 不保存跨波次累计增量", TimerExtensionDoesNotAccumulateAcrossWaves),
            ("特殊人员事件不应用 Timer Extension", SpecialPersonnelEventDoesNotApplyTimerExtension),
            ("Evaluator 忙碌时只保留一个补算队列项", BusyEvaluatorCoalescesPostMajorWaveQueue),
            ("原版候选只有成功出生玩家才计入实际人数", ActualSpawnedPlayerRequiresSuccessfulNativeRole),
            ("Module 04 发布危机公共契约", CrisisContractsArePublished),
            ("Module 04 发布四个无状态危机判定器", StatelessCrisisDetectorsArePublished),
            ("WAR 按可靠核弹事实判定生命周期", WarUsesReliableWarheadFacts),
            ("WAR 默认不进入正式 Crisis 聚合", WarIsDisabledForRuntimeByDefault),
            ("BIO 使用各档默认僵尸阈值且不依赖 049 本体", BioUsesTierAwareZombieThresholds),
            ("SYS 与 SEC 只按其自身事实判定", StatelessDetectorsUseOwnFacts),
            ("SEC 覆盖全部人口档位且保留 E 档特殊 L3", SecurityUsesTierAwareThresholds),
            ("CON、END 与地表事实快照契约已发布", StatefulCrisisContractsArePublished),
            ("CON 跟随第二个实际大波并按五分钟检查升级", ContainmentUsesSecondMajorWaveCheckpoints),
            ("CON 的首个检查点从实际大波完成时刻起算", ContainmentUsesActualWaveCompletionTime),
            ("CON 基准使用第二波完成时的客观事实", ContainmentUsesCompletionFactBaseline),
            ("END 仅在核爆后连续地表僵持时升级", EndgameRequiresContinuousSurfaceStalemate),
            ("END 仅接受可靠的 DetonatedAt 事实", EndRequiresReliableDetonationFact),
            ("GOI 只使用未来注册钩子与基金会劣势条件", GoiRequiresRegisteredHostileThirdParty),
            ("CrisisManager 与 Module03 完成事件契约已发布", CrisisManagerContractsArePublished),
            ("CrisisManager 固定排序且保持 Global D-LRC 独立", CrisisManagerBuildsStableAssessment),
            ("CrisisManager 拒绝不属于当前回合的评估", CrisisManagerRejectsStaleRound),
            ("M04 低人口暂停清空危机并拒绝迟到评估", CrisisManagerSuspensionRejectsLateEvaluation),
            ("RA 命令语法精确识别 D-LRC 子命令", EmergencyEventsCommandSyntaxRecognizesDlrcEvaluate),
            ("RA 状态报告包含人口、响应、危机与积分", DlrcStateReportContainsRequiredFacts),
            ("低人口暂停在本回合不可逆并在下一局重新判定", LowPopulationSuspensionIsRoundLocked),
            ("管理员启停不会在进行中的回合重跑 Round Core", EnableDisableDefersRoundActivation),
            ("命令守卫在低人口暂停时保留查询并拒绝真实评估", CommandGuardPreservesQueriesDuringSuspension),
            ("RA 根命令树精确识别支持的诊断和测试请求", EmergencyEventsCommandSyntaxRecognizesCommandTree),
            ("RA 命令树支持 WaveId 详情与 D-LRC 战局展示模式", EmergencyEventsCommandSyntaxRecognizesWaveIdAndStageModes),
            ("危机诊断复用正式 Detector 且不写入真实评估状态", CrisisDiagnosticsAreReadOnly),
            ("危机 Dry Run 快照只覆盖指定输入而不修改原快照", CrisisDiagnosticSnapshotFactoryPreservesSource),
            ("D-LRC 标准战局报告使用中文字段且不泄漏内部值", DlrcStageReportUsesChineseFields),
            ("完整 D-LRC 代码只接受同一次危机评估", DlrcDisplayCodeRequiresSynchronizedAssessment),
            ("CON 快速检查默认只读而 commit 才推进正式状态", ContainmentDiagnosticCommitIsExplicit),
            ("END 快速模拟使用正式 Detector 且不改变真实时间", EndDiagnosticSimulationUsesIsolatedState),
            ("RA 语法接受 round state 作为 round 查询别名", EmergencyEventsCommandSyntaxRecognizesRoundStateAlias),
            ("FDI 首次结算使用 120 秒回看窗口", FdiInitialSettlementUsesLookbackWindow),
            ("FDI 后续结算只处理上次结算之后的新事件", FdiIncrementalSettlementUsesLastProcessedBoundary),
            ("FDI MTF 变化事件去重且不重复计当前人数", FdiMtfChangesDoNotRepeat),
            ("FDI 战斗方向事件保留正负方向", FdiCombatDirectionIsPreserved),
            ("FDI 危机转换事件进入下一次周期结算", FdiCrisisTransitionsAreSettled),
            ("FDI POST 和 MANUAL 评估只读", FdiSpecialEvaluationsAreReadOnly),
            ("FDI 分数限制范围并正确映射区间", FdiScoreClampsAndMapsBands),
            ("FDI 清理会清除事件、状态和窗口", FdiCleanupClearsRoundState),
            ("FDI 低人口开局与中途降人口不可逆暂停", FdiLowPopulationSuspensionIsRoundLocked),
            ("FDI 默认权重全部可配置且标记为临时平衡值", FdiConfigurationIsExplicit),
            ("FDI RA 支持 disorder/fdi 查询和 dry-run 事件", FdiCommandSyntaxRecognizesCommands),
            ("FDI 06:31 当前 MTF 存量只计算一次", FdiInitialStockIncludesMtfWithoutDoubleCounting),
            ("FDI 06:31 当前 079 与 SYS 不重复计算", FdiInitial079AndSysDoNotDoubleCount),
            ("FDI 06:31 WAR 与核弹状态不重复计算", FdiInitialWarAndWarheadDoNotDoubleCount),
            ("FDI 06:31 当前危机存量只计算一次", FdiInitialCrisisStockIsIncluded),
            ("FDI 首次结算后只应用新事件增量", FdiPostInitializationUsesPureIncrement),
            ("FDI 无效危机评估不推进结算窗口", FdiInvalidCrisisAssessmentDoesNotAdvanceWindow),
            ("FDI RoundId 不一致不推进结算窗口", FdiRoundIdMismatchDoesNotAdvanceWindow),
            ("FDI 无效 Evaluation 不消费事件", FdiInvalidEvaluationDoesNotConsumeEvents),
            ("FDI 失败周期后的下一次成功周期补处理事件", FdiSuccessfulPeriodicProcessesFailedWindow),
            ("FDI FactionAdvantageChanged 默认 Delta 为零", FdiFactionAdvantageDefaultDeltaIsZero),
            ("FDI 资源边界保留未结算事件并限制历史", FdiResourceBoundsPreservePendingEvents),
            ("FDI 1000 次 Periodic 后历史和事件容器有界且不重复消费", FdiResourceBoundsRemainStableAfterThousandPeriodics),
            ("FDI 首次存量过滤 ForceChanged 但后续仍计增量", FdiInitialForceStockFilterIsInitializationOnly),
            ("FDI 首次存量过滤 CrisisTransition 但后续仍计增量", FdiInitialCrisisTransitionFilterIsInitializationOnly),
            ("FDI 近期 Combat Transient 不被当前 MTF 存量吞掉", FdiRecentCombatTransientSurvivesCurrentStock),
            ("FDI 079 SYS 升级链只保留一个非零 Delta", Fdi079SysUpgradeChainHasOneNonZeroDelta),
            ("FDI 079 SYS 移除链只保留一个非零 Delta", Fdi079SysRemovalChainHasOneNonZeroDelta),
            ("FDI Order Recovery 按静默窗口和 Band 计算", FdiOrderRecoveryUsesQuietWindowAndBands),
            ("FDI Order Recovery 被正向事件重置", FdiOrderRecoveryResetsAfterPositiveEvent),
            ("FDI Order Recovery 被危机和强敌状态阻断", FdiOrderRecoveryRespectsStateGates),
            ("FDI Order Recovery 与普通负 Delta 不叠加", FdiOrderRecoveryDoesNotStackWithOrdinaryDelta),
            ("FDI Order Recovery Round cleanup 清除时间状态", FdiOrderRecoveryCleanupClearsState),
            ("FDI 管理员禁用在正常人口下也会停止回合状态", FdiDisableStopsAtNormalPopulation),
            ("FDI 生命周期突发只保留一个待执行回调并保留强请求", FdiLifecycleBurstCoalescesIntoOnePendingWork),
            ("Balance Telemetry 只记录官方结果并输出 JSONL", BalanceTelemetryWritesOfficialEvaluation),
            ("Balance Telemetry 关闭评估记录仍统计回合摘要", BalanceTelemetrySummaryWithoutEvaluationRecords),
            ("Balance Telemetry 2000 次评估后保持有界", BalanceTelemetryRemainsBoundedAfterLongRun),
            ("Balance Telemetry 指标样本保持有界", BalanceTelemetryMetricSamplesRemainBounded),
            ("Balance Telemetry 正确转义 JSON 控制字符", BalanceTelemetryEscapesJsonControlCharacters),
            ("Balance Telemetry 记录波次 120 秒成熟事实", BalanceTelemetryRecordsWaveMaturity),
            ("Balance Telemetry 遵守回合结束写入开关", BalanceTelemetryHonorsRoundEndFlushOption),
            ("M05 EventDefinition 只声明一个 L0-L5 响应等级", DirectorDefinitionDeclaresOneResponseLevel),
            ("M05 多危机标签按 AND 条件保存", DirectorDefinitionPreservesCrisisAndRequirements),
            ("M05 人员计划按人口档位可读", DirectorDefinitionExposesTierPersonnelPlan),
            ("M05 DirectorContext 保留官方上下游事实", DirectorContextPreservesOfficialFacts),
            ("M05 临时配置默认关闭并使用 SKIP", DirectorConfigUsesSafeProvisionalDefaults),
            ("M05 EventRegistry 拒绝重复并保持确定顺序", DirectorRegistryRejectsDuplicateAndSorts),
            ("M05 Fake Event Definitions 默认关闭且覆盖测试矩阵", DirectorFakeDefinitionsAreDisabledAndComplete),
            ("M05 拒绝提交非当前槽位", DirectorRejectsWrongSlotCommit),
            ("M05 无效新评估撤销旧上下文", DirectorInvalidEvaluationInvalidatesContext),
            ("M05 正式启动和提交需要最新上下文", DirectorRequiresLatestContext),
            ("M06 O4 会话身份不复用", O4IdentityIsBoundToConnection),
            ("M07 能力注册异常执行回滚", VariantRegistrationFailureRollsBack),
            ("M05 同一评估允许更新动态人员事实", DirectorAllowsFreshPersonnel),
            ("M05 完成时刻不得早于提交", DirectorCompletionAfterCommit),
            ("M05 第二槽不得早于首槽提交", DirectorSecondSlotAfterCommit),
            ("M05 第二槽位不能回填启动时间", DirectorRejectsBackdatedSecondSlot),
            ("M05 新回合重置 Director 状态", DirectorNewRoundResetsState),
            ("M05 执行时刻不得早于事实", DirectorRejectsBackdatedExecution),
            ("M05 运行时新评估阻止旧快照提交", DirectorRejectsRuntimeStaleContext),
            ("M05 拒绝回放更早上下文", DirectorRejectsOlderContext),
            ("M05 拒绝错轮危机评估", DirectorRejectsMismatchedAssessment),
            ("M05 错槽调用不回滚周期", DirectorWrongSlotPreservesCycle),
            ("M06 多次断线不耗尽身份容量", O4IdentityCapacityRecovers),
            ("M05 两个周期间危机重建可再次响应", DirectorEpisodeAcrossCycles),
            ("M05 Episode 缺失或倒序时安全拒绝", DirectorEpisodeRejectsInvalidData),
            ("M05 识别未观察解除的官方 Episode", DirectorUsesOfficialEpisodes),
            ("M05 第二槽位失效不取消首槽", DirectorInvalidSecondDoesNotAbortFirst),
            ("M05 专业响应按 Episode 和 ResponseLevel 去重", DirectorProfessionalResponseTracksEpisodes),
            ("M05 危机完全解除后重新建立 Episode", DirectorProfessionalResponseStartsNewEpisodeAfterResolve),
            ("M05 专业响应使用 D-LRC 等级与 Active Crisis Tag", DirectorEligibilityUsesActiveCrisisAndResponseLevel),
            ("M05 多危机标签必须全部满足", DirectorEligibilityRequiresAllCrisisTags),
            ("M05 人员不足拒绝且可用人数只能缩减目标", DirectorEligibilityScalesPersonnelWithoutExpansion),
            ("M05 DESTROYED 过滤地下事件", DirectorEligibilityFiltersDestroyedFacility),
            ("M05 GOI 事件不默认要求 GOI 危机", DirectorEligibilityDoesNotRequireImplicitGoiCrisis),
            ("M05 专业危机响应优先于普通来源仲裁", DirectorProfessionalCandidateHasPriority),
            ("M05 拒绝无效来源组合", DirectorRejectsInvalidSources),
            ("M05 没有合法候选的 Chaos 来源被移除", DirectorArbitrationRemovesIllegalSource),
            ("M05 单一普通候选直接选择", DirectorSingleCandidateSelectsDirectly),
            ("M05 Foundation 多候选要求 O4 且禁止自动替代", DirectorFoundationSelectionRequiresO4WithFallback),
            ("M05 Chaos 和 GOI 候选自动选择", DirectorChaosAndGoiSelectAutomatically),
            ("M05 FDI 只影响普通 SUPPORT 来源仲裁", DirectorFdiOnlyInfluencesSupportArbitration),
            ("M05 NON_SUPPORT 不读取 FDI", DirectorNonSupportIgnoresFdi),
            ("M05 第一事件成功后第二槽位使用真实启动时间加 60 秒", DirectorSecondSlotUsesActualStartTime),
            ("M05 两分钟全局事件间隔跨周期并严格遵守边界", DirectorGlobalEventCooldownAppliesAcrossCycles),
            ("M05 第二槽位冷却期间保留 DueAt 并在两分钟后启动", DirectorSecondSlotWaitsForGlobalEventCooldown),
            ("M05 专业响应提交后第二槽位仍可启动", DirectorSecondSlotStartsAfterProfessionalResponse),
            ("M05 冷却期间仍观察危机结束和重新激活", DirectorGlobalCooldownObservesCrisisChanges),
            ("M05 第一事件延迟启动不使用计划时间", DirectorDelayedStartUsesActualStart),
            ("M05 第一事件失败时 SKIP 且不伪造启动时间", DirectorFailedFirstEventSkipsSecondSlot),
            ("M05 Scheduler 重复触发只保留一个第二槽位", DirectorSchedulerCoalescesDuplicateTrigger),
            ("M05 忙碌保护拒绝重复周期", DirectorBusyProtectionRejectsDuplicateCycle),
            ("M05 Event Cost 只在成功提交后记录", DirectorCostIsRecordedOnlyAfterCommit),
            ("M05 专业响应在准备或启动失败时不消费", DirectorProfessionalResponseNotConsumedOnFailure),
            ("M05 生命周期清理取消全部 Director 状态", DirectorCleanupClearsAllState),
            ("M05 生命周期状态按顺序推进", DirectorLifecycleAdvancesInOrder),
            ("M05 RuntimeContext 只读取 M01-M04.5 官方事实", DirectorRuntimeReadsOfficialFacts),
            ("M05 POST_MAJOR_WAVE 不额外驱动 M03 评估", DirectorPostMajorWaveDoesNotReevaluateDlrc),
            ("M05 MANUAL_RA 不创建 Director 周期", DirectorManualRaDoesNotCreateCycle),
            ("M05 Round End/Restart/Waiting 清理 Director 生命周期", DirectorRuntimeCleansLifecycleBoundaries),
            ("M05 低人口暂停不可逆", DirectorRuntimeLowPopulationSuspensionIsIrreversible),
             ("M05 第二槽位严格使用 NON_SUPPORT", DirectorSecondSlotIsStrictlyNonSupport),
             ("M05 候选拒绝和生命周期均生成诊断日志", DirectorLogsContainRejectAndLifecycleEvidence),
             ("M05 PERIODIC/POST/MANUAL 只更新 Context 不创建周期", DirectorEvaluationTriggersOnlyUpdateContext),
             ("M05 显式测试触发只创建一个周期", DirectorExplicitTriggerCreatesOneCycle),
             ("M05 完成周期后允许下一周期且日志有界", DirectorCompletedCyclesHaveBoundedHistory),
             ("M05 完成带第二槽位周期时清理旧调度", DirectorCompletedSupportCycleClearsSecondSlot),
             ("M05 多危机专业选择标记临时策略", DirectorProfessionalSelectionIsProvisional),
             ("M05 DueAt 取消后永不迟到执行", DirectorDueAtCancellationIsIrreversible),
             ("M05 第二槽位到期只执行一次", DirectorSecondSlotExecutesOnlyOnce),
             ("M05 来源仲裁 Seed 可重复", DirectorSeededSourceSelectionIsReproducible),
             ("M05 来源权重非法值安全回退", DirectorInvalidSourceWeightsUseStableFallback),
             ("M05 Professional Commit 成本失败不得消费响应", DirectorProfessionalCommitFailureDoesNotConsume),
             ("M05 Professional Commit 缺少最新 Context 时拒绝", DirectorProfessionalCommitRequiresLatestContext),
             ("M04/M03 Chaos 波次不应计入 Foundation 收容失败", ChaosWaveDoesNotCountAsFoundationFailure),
             ("M05 Rollback 后必须释放忙状态", DirectorRollbackReleasesBusyState),
            ("M06 配置值被安全限制且不伪造 Anchor", M06ConfigSanitizesValues),
            ("M06 只允许在线 Spectator/Overwatch", M06EligibilityUsesRoleAndConnection),
            ("M06 普通面板读取官方 D-LRC 事实", M06NormalPanelUsesOfficialFacts),
            ("M06 无危机和 FDI 三档展示正确", M06NormalPanelUsesCrisisAndFdiMapping),
            ("M06 面板显示开关实际生效", M06PanelDisplayOptionsAreHonored),
            ("M06 面板隐藏原始分数和危机 Severity", M06PanelHidesInternalScoreAndSeverity),
            ("M06 选择面板只展示 M05 候选字段", M06SelectionPanelUsesCandidateFields),
            ("M06 Vote Session 绑定回合周期和会话", M06VoteSessionBindsRuntimeIdentity),
            ("M06 多数票选择唯一候选", M06VoteSessionResolvesMajority),
            ("M06 平票交回 M05 系统裁决", M06VoteSessionTieReturnsTiedCandidates),
            ("M06 零票立即结束且不伪造选择", M06VoteSessionNoVoteEndsWithoutSelection),
            ("M06 无 O4 跳过 O4 支援机会", M06NoO4SkipsSupportOpportunity),
            ("M06 单一候选不创建投票", M06SingleCandidateSkipsVote),
            ("M06 投票后禁止改票", M06VoteChangeIsRejected),
            ("M06 重复投票被拒绝且不增加计数", M06RepeatedVoteIsRejected),
            ("M06 非 O4 被拒绝且新 O4 可加入当前会话", M06RejectsNonO4AndAllowsNewJoiner),
            ("M06 过期会话拒绝投票", M06ExpiredSessionRejectsVote),
            ("M06 超时迟到票不得覆盖截止前有效票", M06LateVoteKeepsAcceptedVote),
            ("M06 超时迟到票保留截止前平票结果", M06LateVotePreservesTie),
            ("M06 SelectionResult 校验回合周期会话", M06SelectionResultRejectsStaleBinding),
            ("M06 失去资格的投票不计入最终结果", M06DisconnectedVoteIsIgnored),
            ("M06 清理会话只产生一次取消结果", M06CleanupCancelsSessionOnce),
            ("M06 RA 语法只提供 O4 状态查询", M06RaSyntaxRecognizesStatus),
            ("M06 M05 多候选只请求一次 Selector", M06M05RequestsSelectorOnce),
            ("M06 平票由 M05 在候选集合内裁决", M06M05ResolvesTieAmongCandidates),
            ("M06 M05 清理会取消未决选择", M06M05CleanupCancelsPendingSelection),
            ("M06 过期 Selector 结果不会污染当前周期", M06M05IgnoresStaleSelection),
            ("M06 选择结果后 M05 仍执行最终重验证", M06M05RevalidatesAfterSelection),
             ("M06 Selector 不可用时跳过 O4 支援机会", M06M05SkipsSupportWhenUnavailable),
             ("M06 O4 取消不得隐式回退 Support", M06CancellationDoesNotFallbackSupport),
            ("M06 专业响应投票不提前消费", M06ProfessionalVoteDoesNotConsume),
            ("M06 长运行会话结果保持有界", M06LongRunHistoryRemainsBounded),
            ("M06 首次评估前显示未评估和首次倒计时", M06PendingPanelShowsFirstEvaluationCountdown),
            ("M06 暂停和错误面板保持单块输出", M06SuspendedAndUnavailablePanelsAreCompact),
        };
        tests = tests.Concat(RoleVariantTests.GetCases()).ToArray();
        tests = tests.Concat(M07RepairTests.GetCases()).ToArray();
        tests = tests.Concat(M07BatchBTests.GetCases()).Concat(M07ValidationTests.GetCases()).ToArray();
        tests = tests.Concat(WorldEffectTests.GetCases()).ToArray();
        tests = tests.Concat(ScpAugmentationTests.GetCases()).ToArray();

        string requestedModule = args.Length == 0 ? "ALL" : args[0].ToUpperInvariant();
        int total = 0;
        int failed = 0;

        for (int index = 0; index < tests.Length; index++)
        {
            string module = tests[index].Name.StartsWith("M07", StringComparison.Ordinal)
                ? "M07"
                : tests[index].Name.StartsWith("M06", StringComparison.Ordinal)
                ? "M06"
                : tests[index].Name.StartsWith("M05", StringComparison.Ordinal)
                ? "M05"
                : tests[index].Name.StartsWith("FDI", StringComparison.Ordinal)
                ? "FDI"
                : index < 43 ? "M03" : index < 46 ? "M01" : index < 71 ? "M02" : "M04";
            bool isRaTest = tests[index].Name.StartsWith("RA ", StringComparison.Ordinal)
                || tests[index].Name.StartsWith("FDI RA", StringComparison.Ordinal);
            if (requestedModule == "RA" && isRaTest)
            {
                module = "RA";
            }

            if (requestedModule != "ALL" && requestedModule != module)
            {
                continue;
            }

            total++;
            failed += RunTest(module, tests[index].Name, tests[index].Body);
        }

        if (total == 0)
        {
            Console.WriteLine($"Unknown module: {requestedModule}");
            return 2;
        }

        Console.WriteLine($"Total: {total}");
        Console.WriteLine($"Failed: {failed}");
        return failed == 0 ? 0 : 1;
    }

    private static int RunTest(string module, string name, Action body)
    {
        try
        {
            body();
            Console.WriteLine($"[PASS][{module}] {name}");
            return 0;
        }
        catch (Exception exception)
        {
            Console.WriteLine($"[FAIL][{module}] {name}: {exception.Message}");
            return 1;
        }
    }

    private static void CrisisContractsArePublished()
    {
        Type assemblyType = typeof(DlrcEvaluator);
        AssertTrue(
            assemblyType.Assembly.GetType("EmergencyEvents.Crisis.CrisisTag") is not null,
            "Module 04 必须公开 CrisisTag 契约");
        AssertTrue(
            assemblyType.Assembly.GetType("EmergencyEvents.Crisis.CrisisAssessment") is not null,
            "Module 04 必须公开 CrisisAssessment 契约");
    }

    private static void StatelessCrisisDetectorsArePublished()
    {
        Type assemblyType = typeof(DlrcEvaluator);
        string[] contractNames =
        {
            "EmergencyEvents.Crisis.CrisisOptions",
            "EmergencyEvents.Crisis.ICrisisDetector",
            "EmergencyEvents.Crisis.Detectors.BioCrisisDetector",
            "EmergencyEvents.Crisis.Detectors.SysCrisisDetector",
            "EmergencyEvents.Crisis.Detectors.SecCrisisDetector",
            "EmergencyEvents.Crisis.Detectors.GoiCrisisDetector",
            "EmergencyEvents.Crisis.Detectors.WarCrisisDetector",
        };

        foreach (string contractName in contractNames)
        {
            AssertTrue(
                assemblyType.Assembly.GetType(contractName) is not null,
                $"Module 04 必须公开 {contractName} 契约");
        }
    }

    private static void BioUsesTierAwareZombieThresholds()
    {
        (PopulationTier Tier, int BelowL3, int L3, int L4, int L5)[] cases =
        {
            (PopulationTier.E, 2, 3, 5, 7),
            (PopulationTier.D, 2, 3, 6, 8),
            (PopulationTier.C, 3, 4, 7, 10),
            (PopulationTier.B, 3, 4, 8, 12),
            (PopulationTier.A, 4, 5, 9, 14),
        };
        BioCrisisDetector detector = new BioCrisisDetector();

        foreach ((PopulationTier tier, int belowL3, int level3, int level4, int level5) in cases)
        {
            AssertTrue(!Detect(detector, CreateSnapshot(populationTier: tier, scp0492Count: belowL3)).IsActive, $"{tier} 档 BIO 阈值下方不应激活");
            AssertTrue(Detect(detector, CreateSnapshot(populationTier: tier, scp0492Count: level3)).IsActive, $"{tier} 档 BIO 达到阈值必须激活");
            AssertTrue(Detect(detector, CreateSnapshot(populationTier: tier, scp0492Count: level4)).IsActive, $"{tier} 档 BIO 更高事实仍应激活");
            AssertTrue(Detect(detector, CreateSnapshot(populationTier: tier, scp0492Count: level5)).IsActive, $"{tier} 档 BIO 更高事实仍应激活");
        }
    }

    private static void StatelessDetectorsUseOwnFacts()
    {
        SysCrisisDetector sys = new SysCrisisDetector();
        AssertTrue(!Detect(sys, CreateSnapshot(scp079Present: false, scp079Tier: 5)).IsActive, "079 不存在时 SYS 必须关闭");
        AssertTrue(!Detect(sys, CreateSnapshot(scp079Present: true, scp079Tier: 2)).IsActive, "079 Tier2 不得触发 SYS");
        AssertTrue(Detect(sys, CreateSnapshot(scp079Present: true, scp079Tier: 3)).IsActive, "079 Tier3 必须激活 SYS");
        AssertTrue(Detect(sys, CreateSnapshot(scp079Present: true, scp079Tier: 4)).IsActive, "079 Tier4 必须保持 SYS 激活");
        AssertTrue(Detect(sys, CreateSnapshot(scp079Present: true, scp079Tier: 5)).IsActive, "079 Tier5 必须保持 SYS 激活");
        AssertTrue(!Detect(sys, CreateSnapshot(scp079Present: true, scp079Tier: 6)).IsActive, "非法 079 Tier 不得误判为 SYS");

        SecCrisisDetector sec = new SecCrisisDetector();
        AssertTrue(!Detect(sec, CreateSnapshot(populationTier: PopulationTier.C, foundationCombatants: 0)).IsActive, "没有敌对威胁时 SEC 必须关闭");
        AssertTrue(Detect(sec, CreateSnapshot(populationTier: PopulationTier.C, foundationCombatants: 2, mainScpAlive: 1)).IsActive, "C 档基金会两人且存在 SCP 应激活 SEC");
        AssertTrue(Detect(sec, CreateSnapshot(populationTier: PopulationTier.C, foundationCombatants: 1, mainScpAlive: 1)).IsActive, "C 档基金会一人且存在 SCP 应保持 SEC 激活");
        AssertTrue(Detect(sec, CreateSnapshot(populationTier: PopulationTier.C, foundationCombatants: 0, mainScpAlive: 1)).IsActive, "基金会为零且存在 SCP 时 SEC 必须激活");

    }

    private static void WarUsesReliableWarheadFacts()
    {
        WarCrisisDetector detector = new WarCrisisDetector();
        DateTime timestamp = new DateTime(2026, 8, 24, 16, 0, 0, DateTimeKind.Utc);

        AssertTrue(!Detect(detector, CreateSnapshot(timestamp: timestamp, warheadUnlocked: false)).IsActive, "Locked 核弹必须保持 WAR inactive");
        AssertTrue(Detect(detector, CreateSnapshot(timestamp: timestamp, warheadUnlocked: true)).IsActive, "Unlocked 核弹必须为 WAR active");
        CrisisDetectionResult active = Detect(
            detector,
            CreateSnapshot(timestamp: timestamp, warheadUnlocked: true, warheadActive: true));
        AssertTrue(active.IsActive, "Countdown Active 核弹必须为 WAR active");
        AssertTrue(!
            Detect(
                detector,
                CreateSnapshot(
                    timestamp: timestamp,
                    warheadUnlocked: true,
                    warheadActive: true,
                    warheadDetonated: true)).IsActive,
            "Detonated 后 WAR 必须 inactive");
    }

    private static void SecurityUsesTierAwareThresholds()
    {
        (PopulationTier Tier, int L3Foundation, int L4Foundation)[] cases =
        {
            (PopulationTier.E, 1, 1),
            (PopulationTier.D, 2, 1),
            (PopulationTier.C, 2, 1),
            (PopulationTier.B, 4, 2),
            (PopulationTier.A, 5, 2),
        };
        SecCrisisDetector detector = new SecCrisisDetector();

        foreach ((PopulationTier tier, int level3Foundation, int level4Foundation) in cases)
        {
            AssertTrue(
                Detect(detector, CreateSnapshot(populationTier: tier, foundationCombatants: level3Foundation, chaosCombatants: 1)).IsActive,
                $"{tier} 档 SEC 激活边界错误");
            if (tier != PopulationTier.E)
            {
                AssertTrue(
                    Detect(detector, CreateSnapshot(populationTier: tier, foundationCombatants: level4Foundation, chaosCombatants: 1)).IsActive,
                    $"{tier} 档 SEC 激活边界错误");
            }

            AssertTrue(
                Detect(detector, CreateSnapshot(populationTier: tier, foundationCombatants: 0, chaosCombatants: 1)).IsActive,
                $"{tier} 档 SEC 激活边界错误");
        }
    }

    private static CrisisDetectionResult Detect(ICrisisDetector detector, RoundSnapshot snapshot)
    {
        return detector.Detect(
            snapshot,
            CreateResult(snapshot),
            new CrisisState(),
            new CrisisContext());
    }

    private static void StatefulCrisisContractsArePublished()
    {
        Type assemblyType = typeof(DlrcEvaluator);
        string[] typeNames =
        {
            "EmergencyEvents.Crisis.Detectors.ConCrisisDetector",
            "EmergencyEvents.Crisis.Detectors.EndCrisisDetector",
        };
        string[] snapshotProperties =
        {
            "HostileThirdPartyActive",
            "HostileThirdPartyCombatants",
            "SurfaceFoundationCombatants",
            "SurfaceChaosCombatants",
            "SurfaceMainScp",
            "SurfaceOtherHostiles",
        };

        foreach (string typeName in typeNames)
        {
            AssertTrue(assemblyType.Assembly.GetType(typeName) is not null, $"缺少 {typeName}");
        }

        AssertTrue(typeof(CrisisAssessment).GetProperty("Code") is not null, "CrisisAssessment 必须公开最终代码");
        AssertTrue(typeof(CrisisAssessment).GetProperty("ActiveTags") is not null, "CrisisAssessment 必须公开激活标签");
        AssertTrue(typeof(CrisisAssessment).GetMethod("IsActive") is not null, "CrisisAssessment 必须支持标签查询");

        foreach (string propertyName in snapshotProperties)
        {
            AssertTrue(typeof(RoundSnapshot).GetProperty(propertyName) is not null, $"RoundSnapshot 缺少事实字段 {propertyName}");
        }

        AssertTrue(typeof(MajorWaveSnapshot).GetProperty("CompletedAt") is not null, "MajorWaveSnapshot 必须保留实际波次完成时刻");
    }

    private static void ContainmentUsesSecondMajorWaveCheckpoints()
    {
        DateTime secondWaveAt = new DateTime(2026, 8, 24, 14, 0, 0, DateTimeKind.Utc);
        MajorWaveSnapshot[] waves =
        {
            CreateWave(6, 6, false, 0d, secondWaveAt.AddMinutes(-5), scpCombatEquivalentAtCompletion: 13d / 3d),
            CreateWave(6, 6, false, 0d, secondWaveAt, scpCombatEquivalentAtCompletion: 13d / 3d),
        };
        ConCrisisDetector detector = new ConCrisisDetector();
        CrisisState state = new CrisisState();

        AssertTrue(!Detect(detector, CreateSnapshot(timestamp: secondWaveAt, mainScpAlive: 3, scp0492Count: 4, majorWaveHistory: waves), state).IsActive, "第二波刚结束不能触发 CON");
        AssertTrue(!Detect(detector, CreateSnapshot(timestamp: secondWaveAt.AddMinutes(4).AddSeconds(59), mainScpAlive: 3, scp0492Count: 4, majorWaveHistory: waves), state).IsActive, "CON 五分钟前不能触发");
        AssertTrue(!Detect(detector, CreateSnapshot(timestamp: secondWaveAt.AddMinutes(5), mainScpAlive: 3, scp0492Count: 0, majorWaveHistory: waves), state).IsActive, "SCP 当量下降时 CON 必须解除");
        AssertTrue(Detect(detector, CreateSnapshot(timestamp: secondWaveAt.AddMinutes(10), mainScpAlive: 3, scp0492Count: 0, majorWaveHistory: waves), state).IsActive, "第一次收容失败必须激活 CON");
        AssertTrue(Detect(detector, CreateSnapshot(timestamp: secondWaveAt.AddMinutes(15), mainScpAlive: 3, scp0492Count: 0, majorWaveHistory: waves), state).IsActive, "第二次连续收容失败必须保持 CON 激活");
        AssertTrue(Detect(detector, CreateSnapshot(timestamp: secondWaveAt.AddMinutes(20), mainScpAlive: 3, scp0492Count: 0, majorWaveHistory: waves), state).IsActive, "第三次连续收容失败必须保持 CON 激活");
    }

    private static void ContainmentUsesActualWaveCompletionTime()
    {
        DateTime secondWaveStartedAt = new DateTime(2026, 8, 24, 15, 0, 0, DateTimeKind.Utc);
        DateTime secondWaveCompletedAt = secondWaveStartedAt.AddMinutes(2);
        MajorWaveSnapshot[] waves =
        {
            CreateWave(6, 6, false, 0d, secondWaveStartedAt.AddMinutes(-5), scpCombatEquivalentAtCompletion: 3d),
            CreateWave(6, 6, false, 0d, secondWaveStartedAt, completedAt: secondWaveCompletedAt, scpCombatEquivalentAtCompletion: 3d),
        };
        ConCrisisDetector detector = new ConCrisisDetector();
        CrisisState state = new CrisisState();

        Detect(detector, CreateSnapshot(timestamp: secondWaveCompletedAt, mainScpAlive: 3, scp0492Count: 0, majorWaveHistory: waves), state);
        AssertTrue(!Detect(detector, CreateSnapshot(timestamp: secondWaveCompletedAt.AddMinutes(4).AddSeconds(59), mainScpAlive: 3, scp0492Count: 0, majorWaveHistory: waves), state).IsActive, "CON 不得从波次开始时刻提前计算");
        AssertTrue(Detect(detector, CreateSnapshot(timestamp: secondWaveCompletedAt.AddMinutes(5), mainScpAlive: 3, scp0492Count: 0, majorWaveHistory: waves), state).IsActive, "CON 必须从实际波次完成五分钟后执行第一次检查");
    }

    private static void ContainmentUsesCompletionFactBaseline()
    {
        DateTime secondWaveCompletedAt = new DateTime(2026, 8, 24, 15, 30, 0, DateTimeKind.Utc);
        MajorWaveSnapshot[] waves =
        {
            CreateWave(6, 6, false, 0d, secondWaveCompletedAt.AddMinutes(-5), scpCombatEquivalentAtCompletion: 8d),
            CreateWave(6, 6, false, 0d, secondWaveCompletedAt, scpCombatEquivalentAtCompletion: 10d),
        };
        ConCrisisDetector detector = new ConCrisisDetector();
        CrisisState state = new CrisisState();

        AssertTrue(!
            Detect(
                detector,
                CreateSnapshot(
                    timestamp: secondWaveCompletedAt,
                    mainScpAlive: 1,
                    majorWaveHistory: waves),
                state).IsActive,
            "第二波完成时的 baseline 必须来自波次事实，而不是第一次 Detector 快照");

        AssertTrue(!
            Detect(
                detector,
                CreateSnapshot(
                    timestamp: secondWaveCompletedAt.AddMinutes(5),
                    mainScpAlive: 8,
                    majorWaveHistory: waves),
                state).IsActive,
            "CON 首次检查必须继续使用第二波完成时保存的 baseline");
    }

    private static void EndgameRequiresContinuousSurfaceStalemate()
    {
        DateTime detonationAt = new DateTime(2026, 8, 24, 14, 30, 0, DateTimeKind.Utc);
        EndCrisisDetector detector = new EndCrisisDetector();
        CrisisState state = new CrisisState();

        AssertTrue(!Detect(detector, CreateSnapshot(timestamp: detonationAt, warheadDetonated: true), state).IsActive, "核爆后没有地表敌对共存时 END 必须关闭");
        AssertTrue(!Detect(detector, CreateSnapshot(timestamp: detonationAt, warheadDetonated: true, surfaceFoundationCombatants: 1, surfaceChaosCombatants: 1), state).IsActive, "地表僵持刚开始时 END 必须关闭");
        AssertTrue(!Detect(detector, CreateSnapshot(timestamp: detonationAt.AddMinutes(4).AddSeconds(59), warheadDetonated: true, surfaceFoundationCombatants: 1, surfaceChaosCombatants: 1), state).IsActive, "END 4:59 必须关闭");
        AssertTrue(Detect(detector, CreateSnapshot(timestamp: detonationAt.AddMinutes(5), warheadDetonated: true, surfaceFoundationCombatants: 1, surfaceChaosCombatants: 1), state).IsActive, "END 5:00 必须激活");
        AssertTrue(Detect(detector, CreateSnapshot(timestamp: detonationAt.AddMinutes(8), warheadDetonated: true, surfaceFoundationCombatants: 1, surfaceChaosCombatants: 1), state).IsActive, "END 8:00 必须保持激活");
        AssertTrue(Detect(detector, CreateSnapshot(timestamp: detonationAt.AddMinutes(12), warheadDetonated: true, surfaceFoundationCombatants: 1, surfaceChaosCombatants: 1), state).IsActive, "END 12:00 必须保持激活");
        AssertTrue(!Detect(detector, CreateSnapshot(timestamp: detonationAt.AddMinutes(13), warheadDetonated: true), state).IsActive, "地表僵持消失时 END 必须重置");
        AssertTrue(!Detect(detector, CreateSnapshot(timestamp: detonationAt.AddMinutes(18), warheadDetonated: true, surfaceFoundationCombatants: 1, surfaceChaosCombatants: 1), state).IsActive, "僵持重新开始时不得沿用旧 END 计时");
    }

    private static void EndRequiresReliableDetonationFact()
    {
        DateTime timestamp = new DateTime(2026, 8, 24, 14, 30, 0, DateTimeKind.Utc);
        RoundSnapshot snapshotWithoutFact = new RoundSnapshot(
            roundId: 1,
            timestamp: timestamp.AddMinutes(5),
            roundElapsedTime: TimeSpan.Zero,
            populationTier: PopulationTier.C,
            roundStartPopulation: 20,
            startingScpCount: 2,
            warheadDetonated: true,
            surfaceFoundationCombatants: 1,
            surfaceChaosCombatants: 1);
        EndCrisisDetector detector = new EndCrisisDetector();

        AssertTrue(!
            Detect(detector, snapshotWithoutFact).IsActive,
            "没有可靠 DetonatedAt 时不得把第一次观察时间冒充真实核爆时间");
    }

    private static void GoiRequiresRegisteredHostileThirdParty()
    {
        GoiCrisisDetector detector = new GoiCrisisDetector();
        RoundSnapshot inactiveSnapshot = CreateSnapshot(hostileThirdPartyActive: false, hostileThirdPartyCombatants: 3);
        AssertTrue(!Detect(detector, inactiveSnapshot, CreateCrisisResult(inactiveSnapshot, 5, FoundationStrength.CRITICAL)).IsActive, "没有注册敌对第三方时 GOI 必须关闭");

        RoundSnapshot lowLevelSnapshot = CreateSnapshot(hostileThirdPartyActive: true, hostileThirdPartyCombatants: 3);
        AssertTrue(!Detect(detector, lowLevelSnapshot, CreateCrisisResult(lowLevelSnapshot, 2, FoundationStrength.CRITICAL)).IsActive, "Global Level 低于 3 时 GOI 必须关闭");

        RoundSnapshot adequateSnapshot = CreateSnapshot(hostileThirdPartyActive: true, hostileThirdPartyCombatants: 3);
        AssertTrue(!Detect(detector, adequateSnapshot, CreateCrisisResult(adequateSnapshot, 3, FoundationStrength.ADEQUATE)).IsActive, "基金会并非明显劣势时 GOI 必须关闭");

        RoundSnapshot activeSnapshot = CreateSnapshot(hostileThirdPartyActive: true, hostileThirdPartyCombatants: 3);
        AssertTrue(Detect(detector, activeSnapshot, CreateCrisisResult(activeSnapshot, 3, FoundationStrength.WEAK)).IsActive, "敌对第三方、Global L3 与基金会劣势同时存在时 GOI 应激活");
    }

    private static CrisisDetectionResult Detect(ICrisisDetector detector, RoundSnapshot snapshot, DlrcEvaluationResult result)
    {
        return detector.Detect(snapshot, result, new CrisisState(), new CrisisContext());
    }

    private static void CrisisManagerContractsArePublished()
    {
        Type assemblyType = typeof(DlrcEvaluator);
        string[] typeNames =
        {
            "EmergencyEvents.Crisis.CrisisManager",
            "EmergencyEvents.Crisis.DlrcEvaluationCompletedEvent",
            "EmergencyEvents.Crisis.DlrcEvaluationTrigger",
        };

        foreach (string typeName in typeNames)
        {
            AssertTrue(assemblyType.Assembly.GetType(typeName) is not null, $"缺少 {typeName}");
        }
    }

    private static void CrisisManagerBuildsStableAssessment()
    {
        RoundSnapshot snapshot = CreateSnapshot(
            populationTier: PopulationTier.C,
            scp0492Count: 4,
            scp079Present: true,
            scp079Tier: 4,
            warheadUnlocked: true,
            warheadActive: true);
        DlrcEvaluationResult result = CreateCrisisResult(snapshot, 4, FoundationStrength.WEAK);
        CrisisManager manager = new CrisisManager();
        CrisisAssessment assessment = manager.Evaluate(new DlrcEvaluationCompletedEvent(
            1001,
            DlrcEvaluationTrigger.PERIODIC,
            snapshot,
            result))
            ?? throw new InvalidOperationException("成功的 D-LRC 评估必须产生 CrisisAssessment");
        AssertEqual("DLRC-C4-BIO+SYS+WAR", assessment.Code, "完整 D-LRC Code 必须包含 WAR 标签");
        AssertSequence(
            new[] { CrisisTag.BIO, CrisisTag.SYS, CrisisTag.WAR },
            assessment.ActiveTags,
            "危机标签顺序错误");
        AssertTrue(assessment.IsActive(CrisisTag.BIO), "BIO 必须激活");
        AssertTrue(assessment.IsActive(CrisisTag.SYS), "SYS 必须激活");
        AssertTrue(assessment.IsActive(CrisisTag.WAR), "WAR 必须激活");

        CrisisAssessment? retained = manager.Evaluate(new DlrcEvaluationCompletedEvent(
            1002,
            DlrcEvaluationTrigger.POST_MAJOR_WAVE,
            snapshot,
            CreateInvalidResult(result)));
        AssertTrue(ReferenceEquals(assessment, retained), "上游无效评估不得覆盖上一份有效 CrisisAssessment");
        manager.CleanupRound();
        AssertTrue(manager.CurrentCrisisAssessment is null, "Round Cleanup 必须清空 CrisisAssessment");
    }

    private static void WarIsDisabledForRuntimeByDefault()
    {
        RoundSnapshot snapshot = CreateSnapshot(
            roundId: 731,
            warheadUnlocked: true,
            warheadActive: false,
            warheadDetonated: false);
        CrisisManager manager = new CrisisManager(warEnabled: false);
        CrisisAssessment assessment = manager.Evaluate(new DlrcEvaluationCompletedEvent(
            731,
            DlrcEvaluationTrigger.PERIODIC,
            snapshot,
            CreateResult(snapshot)))
            ?? throw new InvalidOperationException("WAR 关闭时仍必须生成其他危机的 CrisisAssessment");

        AssertTrue(!assessment.ActiveTags.Contains(CrisisTag.WAR), "WAR 默认关闭时不得进入正式危机标签");
        AssertTrue(!manager.TryDiagnose(CrisisTag.WAR, snapshot, CreateResult(snapshot), out _), "WAR 默认关闭时不得从正式 Manager 提供诊断");
    }

    private static void CrisisManagerRejectsStaleRound()
    {
        CrisisManager manager = new CrisisManager();
        manager.StartRound(92001);
        RoundSnapshot staleSnapshot = CreateSnapshot(roundId: 92002);
        DlrcEvaluationResult staleResult = CreateCrisisResult(staleSnapshot, 0, FoundationStrength.STRONG);
        CrisisAssessment? staleAssessment = manager.Evaluate(new DlrcEvaluationCompletedEvent(
            1,
            DlrcEvaluationTrigger.PERIODIC,
            staleSnapshot,
            staleResult));

        AssertTrue(staleAssessment is null, "当前回合之外的评估不得污染 CrisisManager");
        manager.StartRound(92002);
        CrisisAssessment? currentAssessment = manager.Evaluate(new DlrcEvaluationCompletedEvent(
            1,
            DlrcEvaluationTrigger.PERIODIC,
            staleSnapshot,
            staleResult));
        AssertTrue(currentAssessment is not null, "切换到对应回合后评估必须可以正常处理");
    }

    private static void CrisisManagerSuspensionRejectsLateEvaluation()
    {
        const long roundId = 92003;
        CrisisManager manager = new CrisisManager(warEnabled: false);
        manager.StartRound(roundId);
        RoundSnapshot snapshot = CreateSnapshot(
            roundId: roundId,
            populationTier: PopulationTier.E,
            scp0492Count: 3);
        DlrcEvaluationResult result = CreateCrisisResult(snapshot, 0, FoundationStrength.STRONG);
        CrisisAssessment? activeAssessment = manager.Evaluate(new DlrcEvaluationCompletedEvent(
            1,
            DlrcEvaluationTrigger.PERIODIC,
            snapshot,
            result));
        AssertTrue(activeAssessment?.IsActive(CrisisTag.BIO) == true, "暂停前应存在活动危机用于复现旧状态残留");

        System.Reflection.MethodInfo? suspendRound = typeof(CrisisManager).GetMethod(
            "SuspendRound",
            Type.EmptyTypes);
        AssertTrue(suspendRound is not null, "低人口暂停必须有明确的 M04 生命周期入口");
        suspendRound!.Invoke(manager, null);

        AssertTrue(manager.CurrentCrisisAssessment is null, "暂停后不应继续报告旧 CrisisAssessment");
        AssertTrue(manager.PreviousCrisisAssessment is null, "暂停后不应继续保留旧危机差异状态");
        CrisisAssessment? lateAssessment = manager.Evaluate(new DlrcEvaluationCompletedEvent(
            2,
            DlrcEvaluationTrigger.PERIODIC,
            snapshot,
            result));
        AssertTrue(lateAssessment is null, "暂停后的迟到评估不得重新激活 M04");

        long nextRoundId = roundId + 1;
        manager.StartRound(nextRoundId);
        RoundSnapshot nextSnapshot = CreateSnapshot(
            roundId: nextRoundId,
            populationTier: PopulationTier.E,
            scp0492Count: 3);
        CrisisAssessment? nextAssessment = manager.Evaluate(new DlrcEvaluationCompletedEvent(
            1,
            DlrcEvaluationTrigger.PERIODIC,
            nextSnapshot,
            CreateCrisisResult(nextSnapshot, 0, FoundationStrength.STRONG)));
        AssertTrue(nextAssessment?.IsActive(CrisisTag.BIO) == true, "新回合开始后 M04 必须恢复评估");
    }

    private static void EmergencyEventsCommandSyntaxRecognizesDlrcEvaluate()
    {
        Type? syntaxType = typeof(DlrcEvaluator).Assembly.GetType(
            "EmergencyEvents.RemoteAdminCommands.EmergencyEventsCommandSyntax");
        AssertTrue(syntaxType is not null, "必须提供 EmergencyEvents RA 命令语法解析器");

        System.Reflection.MethodInfo? isDlrcEvaluate = syntaxType!.GetMethod(
            "IsDlrcEvaluate",
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
        AssertTrue(isDlrcEvaluate is not null, "RA 命令语法解析器必须提供 IsDlrcEvaluate");

        AssertTrue(
                (bool)isDlrcEvaluate!.Invoke(null, new object[] { new[] { "dlrc", "evaluate" } })!,
            "dlrc evaluate 必须被识别为立即评估命令");
        AssertTrue(
                !(bool)isDlrcEvaluate!.Invoke(null, new object[] { new[] { "dlrc" } })!,
            "不完整的 dlrc 命令不得执行");
        AssertTrue(
                !(bool)isDlrcEvaluate!.Invoke(null, new object[] { new[] { "dlrc", "status" } })!,
            "未知 dlrc 子命令不得执行");

        System.Reflection.MethodInfo? isDlrcState = syntaxType.GetMethod(
            "IsDlrcState",
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
        AssertTrue(isDlrcState is not null, "RA 命令语法解析器必须提供 IsDlrcState");
        AssertTrue(
            (bool)isDlrcState!.Invoke(null, new object[] { new[] { "dlrc", "state" } })!,
            "dlrc state 必须被识别为状态查询命令");
        AssertTrue(
            !(bool)isDlrcState.Invoke(null, new object[] { new[] { "dlrc", "evaluate", "now" } })!,
            "状态查询命令不得接受额外参数");
    }

    private static void DlrcStateReportContainsRequiredFacts()
    {
        Type? formatterType = typeof(DlrcEvaluator).Assembly.GetType(
            "EmergencyEvents.RemoteAdminCommands.DlrcStateReportFormatter");
        AssertTrue(formatterType is not null, "必须提供 D-LRC 状态报告格式化器");

        System.Reflection.MethodInfo? format = formatterType!.GetMethod(
            "Format",
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
        AssertTrue(format is not null, "状态报告格式化器必须提供 Format");

        RoundSnapshot snapshot = CreateSnapshot(
            populationTier: PopulationTier.C,
            roundStartPopulation: 33,
            currentOnlinePlayers: 30,
            foundationCombatants: 11,
            chaosCombatants: 4,
            mainScpAlive: 2,
            startingScpCount: 3,
            scp0492Count: 5,
            scp079Present: true,
            scp079Tier: 4);
        DlrcEvaluationResult result = CreateResult(snapshot);
        CrisisAssessment assessment = new CrisisAssessment(
            7,
            DlrcEvaluationTrigger.MANUAL,
            snapshot,
            result,
            new[]
            {
                new CrisisDetectionResult(
                    CrisisTag.BIO,
                    true,
                    "Zombie pressure",
                    new Dictionary<string, double> { ["ZombieCount"] = 5d }),
                new CrisisDetectionResult(
                    CrisisTag.WAR,
                    true,
                    "Countdown active",
                    new Dictionary<string, double>()),
            });
        string report = (string)format!.Invoke(null, new object?[] { snapshot, result, assessment })!;

        string[] requiredTokens =
        {
            "PopulationTier=C",
            "RoundStartPopulation=33",
            "CurrentOnlinePlayers=30",
            "ResponseCode=",
            "NaturalResponseScore=",
            "EffectiveResponseScore=",
            "ScpPresence=",
            "FoundationCombatShare=",
            "CrisisCode=",
            "BIO=Active:True",
            "WAR=Active:True",
        };
        foreach (string token in requiredTokens)
        {
            AssertTrue(report.Contains(token, StringComparison.Ordinal), $"状态报告缺少 {token}");
        }
    }

    private static void LowPopulationSuspensionIsRoundLocked()
    {
        PluginRuntimeCoordinator coordinator = new PluginRuntimeCoordinator(isEnabledForNextRound: true, minimumPlayers: 16);

        coordinator.BeginRound(15);
        AssertEqual(PluginRuntimeState.STANDBY, coordinator.State, "15 人开局必须保持 STANDBY");
        AssertTrue(!coordinator.IsEmergencyEventsActiveForRound, "15 人开局不得激活 EmergencyEvents");

        coordinator.BeginRound(16);
        AssertEqual(PluginRuntimeState.ACTIVE, coordinator.State, "16 人开局必须激活 EmergencyEvents");
        AssertTrue(coordinator.IsEmergencyEventsActiveForRound, "16 人开局必须标记为有效 EE 回合");

        coordinator.ObservePopulation(15);
        AssertEqual(PluginRuntimeState.LOW_POPULATION_SUSPENDED, coordinator.State, "有效 EE 回合掉至 15 人必须暂停");
        AssertTrue(!coordinator.IsEmergencyEventsActiveForRound, "低人口暂停后不得继续 EE 干预");

        coordinator.ObservePopulation(18);
        AssertEqual(PluginRuntimeState.LOW_POPULATION_SUSPENDED, coordinator.State, "本回合人口恢复后不得重新激活");

        coordinator.EndRound();
        coordinator.BeginRound(16);
        AssertEqual(PluginRuntimeState.ACTIVE, coordinator.State, "下一局必须重新按开局人数判定");
    }

    private static void EnableDisableDefersRoundActivation()
    {
        PluginRuntimeCoordinator coordinator = new PluginRuntimeCoordinator(isEnabledForNextRound: true, minimumPlayers: 16);
        coordinator.BeginRound(20);
        AssertEqual(PluginRuntimeState.ACTIVE, coordinator.State, "有效回合应先启动");

        coordinator.Disable();
        AssertEqual(PluginRuntimeState.DISABLED, coordinator.State, "disable 必须立即停止本局干预");
        AssertTrue(!coordinator.IsEnabledForNextRound, "disable 必须关闭下一局启用标记");

        bool activatedImmediately = coordinator.Enable(isRoundInProgress: true);
        AssertTrue(!activatedImmediately, "进行中的回合 enable 不得重新执行 Round Core");
        AssertEqual(PluginRuntimeState.DISABLED, coordinator.State, "进行中的回合 enable 必须保持本局 DISABLED");
        AssertTrue(coordinator.IsEnabledForNextRound, "enable 必须为下一局恢复启用标记");

        coordinator.EndRound();
        coordinator.BeginRound(20);
        AssertEqual(PluginRuntimeState.ACTIVE, coordinator.State, "下一局必须按新的启用标记激活");
    }

    private static void CommandGuardPreservesQueriesDuringSuspension()
    {
        AssertTrue(
            EmergencyEventsCommandGuard.IsAllowed(
                EmergencyEventsCommandKind.Status,
                PluginRuntimeState.LOW_POPULATION_SUSPENDED),
            "低人口暂停时 status 必须仍可查询");
        AssertTrue(
            EmergencyEventsCommandGuard.IsAllowed(
                EmergencyEventsCommandKind.Round,
                PluginRuntimeState.STANDBY),
            "STANDBY 时 round 必须仍可查询");
        AssertTrue(
            !EmergencyEventsCommandGuard.IsAllowed(
                EmergencyEventsCommandKind.DlrcEvaluate,
                PluginRuntimeState.LOW_POPULATION_SUSPENDED),
            "低人口暂停时不得运行真实 D-LRC 评估");
        AssertTrue(
            !EmergencyEventsCommandGuard.IsAllowed(
                EmergencyEventsCommandKind.CrisisCheck,
                PluginRuntimeState.DISABLED),
            "DISABLED 时不得运行真实危机检查");
        AssertTrue(
            EmergencyEventsCommandGuard.IsAllowed(
                EmergencyEventsCommandKind.TestCrisisEndSimulate,
                PluginRuntimeState.DISABLED),
            "纯 Dry Run 测试可在 DISABLED 时运行");
    }

    private static void EmergencyEventsCommandSyntaxRecognizesCommandTree()
    {
        (string[] Arguments, EmergencyEventsCommandKind Expected)[] supported =
        {
            (Array.Empty<string>(), EmergencyEventsCommandKind.Help),
            (new[] { "status" }, EmergencyEventsCommandKind.Status),
            (new[] { "modules" }, EmergencyEventsCommandKind.Modules),
            (new[] { "module", "dlrc" }, EmergencyEventsCommandKind.ModuleDetail),
            (new[] { "round" }, EmergencyEventsCommandKind.Round),
            (new[] { "wave", "history", "10" }, EmergencyEventsCommandKind.WaveHistory),
            (new[] { "dlrc", "breakdown" }, EmergencyEventsCommandKind.DlrcBreakdown),
            (new[] { "crisis", "check", "bio" }, EmergencyEventsCommandKind.CrisisCheck),
            (new[] { "test", "crisis", "end", "simulate", "720" }, EmergencyEventsCommandKind.TestCrisisEndSimulate),
            (new[] { "test", "crisis", "con", "checkpoint", "commit" }, EmergencyEventsCommandKind.TestCrisisConCheckpointCommit),
            (new[] { "cleanup" }, EmergencyEventsCommandKind.Cleanup),
        };

        foreach ((string[] arguments, EmergencyEventsCommandKind expected) in supported)
        {
            AssertTrue(
                EmergencyEventsCommandSyntax.TryParse(arguments, out EmergencyEventsCommandRequest request),
                $"命令 {string.Join(" ", arguments)} 必须被识别");
            AssertEqual(expected, request.Kind, $"命令 {string.Join(" ", arguments)} 的类型错误");
        }

        AssertTrue(
            !EmergencyEventsCommandSyntax.TryParse(new[] { "module", "disable", "dlrc" }, out _),
            "第一版不得接受单模块运行时禁用");
        AssertTrue(
            !EmergencyEventsCommandSyntax.TryParse(new[] { "crisis", "force", "bio" }, out _),
            "第一版不得接受直接伪造真实危机");
    }

    private static void EmergencyEventsCommandSyntaxRecognizesWaveIdAndStageModes()
    {
        AssertTrue(
            EmergencyEventsCommandSyntax.TryParse(
                new[] { "wave", "history", "1-MW-001", "detail" },
                out EmergencyEventsCommandRequest waveDetail),
            "WaveId 详情查询必须接受实际格式的字符串标识");
        AssertEqual(
            EmergencyEventsCommandKind.WaveHistoryDetail,
            waveDetail.Kind,
            "WaveId 详情查询必须归类为 WaveHistoryDetail");
        AssertEqual("1-mw-001", waveDetail.Target, "WaveId 必须被保留为请求目标");

        (string[] Arguments, string ExpectedKind)[] stageCommands =
        {
            (new[] { "dlrc", "stage" }, "DlrcStage"),
            (new[] { "dlrc", "stage", "full" }, "DlrcStageFull"),
            (new[] { "dlrc", "stage", "raw" }, "DlrcStageRaw"),
            (new[] { "help", "dlrc" }, "Help"),
        };

        foreach ((string[] arguments, string expectedKind) in stageCommands)
        {
            AssertTrue(
                EmergencyEventsCommandSyntax.TryParse(arguments, out EmergencyEventsCommandRequest request),
                $"命令 {string.Join(" ", arguments)} 必须被识别");
            AssertEqual(expectedKind, request.Kind.ToString(), $"命令 {string.Join(" ", arguments)} 的类型错误");
        }
    }

    private static void CrisisDiagnosticsAreReadOnly()
    {
        RoundSnapshot snapshot = CreateSnapshot(
            populationTier: PopulationTier.C,
            scp0492Count: 7);
        DlrcEvaluationResult result = CreateResult(snapshot);
        CrisisManager manager = new CrisisManager();

        AssertTrue(
            manager.TryDiagnose(CrisisTag.BIO, snapshot, result, out CrisisDetectionResult? detection),
            "BIO 手动诊断必须调用正式 Detector");
        AssertTrue(detection is not null, "BIO 手动诊断必须返回检测结果");
        AssertTrue(detection!.IsActive, "BIO 手动诊断必须保留正式阈值判定");
        AssertTrue(manager.CurrentCrisisAssessment is null, "手动诊断不得写入真实 CrisisAssessment");

        AssertTrue(
            manager.TryDiagnose(CrisisTag.WAR, snapshot, result, out CrisisDetectionResult? war),
            "WAR 必须复用正式 Detector 提供诊断");
        AssertTrue(!war!.IsActive, "Locked WAR 诊断必须 inactive");
    }

    private static void CrisisDiagnosticSnapshotFactoryPreservesSource()
    {
        RoundSnapshot source = CreateSnapshot(
            scp0492Count: 4,
            scp079Present: true,
            scp079Tier: 2,
            foundationCombatants: 8,
            chaosCombatants: 3,
            warheadUnlocked: false,
            warheadActive: false,
            warheadDetonated: false);

        RoundSnapshot zombieSimulation = CrisisDiagnosticSnapshotFactory.WithZombieCount(source, 10);
        RoundSnapshot sysSimulation = CrisisDiagnosticSnapshotFactory.WithScp079Tier(source, 5);
        RoundSnapshot securitySimulation = CrisisDiagnosticSnapshotFactory.WithSecurityFacts(source, 1, true);
        RoundSnapshot warSimulation = CrisisDiagnosticSnapshotFactory.WithWarheadState(source, "detonated");

        AssertEqual(4, source.Scp0492Count, "Dry Run 不得改写真实僵尸数量");
        AssertEqual(2, source.Scp079Tier, "Dry Run 不得改写真实 079 等级");
        AssertEqual(8, source.FoundationCombatants, "Dry Run 不得改写真实基金会人数");
        AssertTrue(!source.WarheadDetonated, "Dry Run 不得改写真实核弹状态");
        AssertEqual(10, zombieSimulation.Scp0492Count, "BIO Dry Run 必须仅覆盖僵尸数量");
        AssertEqual(5, sysSimulation.Scp079Tier, "SYS Dry Run 必须仅覆盖 079 等级");
        AssertEqual(1, securitySimulation.FoundationCombatants, "SEC Dry Run 必须覆盖基金会人数");
        AssertEqual(3, securitySimulation.ChaosCombatants, "SEC Dry Run 必须保留原有敌对人数");
        AssertTrue(warSimulation.WarheadDetonated, "WAR Dry Run 必须构造目标核弹事实");
    }

    private static void DlrcStageReportUsesChineseFields()
    {
        RoundSnapshot snapshot = CreateSnapshot(
            populationTier: PopulationTier.C,
            roundStartPopulation: 33,
            currentOnlinePlayers: 30,
            foundationCombatants: 11,
            chaosCombatants: 4,
            mainScpAlive: 2,
            startingScpCount: 3,
            scp0492Count: 5,
            scp079Present: true,
            scp079Tier: 4,
            warheadDetonated: false);
        DlrcEvaluationResult result = CreateResult(snapshot);
        CrisisAssessment assessment = new CrisisAssessment(
            11,
            DlrcEvaluationTrigger.MANUAL_RA,
            snapshot,
            result,
            new[]
            {
                new CrisisDetectionResult(CrisisTag.BIO, true, "ZombieCount >= ActivationThreshold"),
            });

        string report = DlrcStageReportFormatter.FormatStandard(snapshot, result, assessment);
        string[] requiredTokens =
        {
            "【D-LRC 当前战局快照】",
            "人口编制：C",
            "基金会战斗人员：11",
            "核弹已爆炸：否",
            "生化危机（BIO）：激活",
        };
        foreach (string token in requiredTokens)
        {
            AssertTrue(report.Contains(token, StringComparison.Ordinal), $"标准战局报告缺少 {token}");
        }

        string[] forbiddenTokens = { "FoundationCombatants", "EligibleSpectators", "True", "False", "null" };
        foreach (string token in forbiddenTokens)
        {
            AssertTrue(!report.Contains(token, StringComparison.Ordinal), $"标准战局报告不得泄漏 {token}");
        }
    }

    private static void DlrcDisplayCodeRequiresSynchronizedAssessment()
    {
        RoundSnapshot snapshot = CreateSnapshot(populationTier: PopulationTier.B, scp0492Count: 4);
        DlrcEvaluationResult result = CreateResult(snapshot);
        CrisisAssessment matching = new CrisisAssessment(
            19,
            DlrcEvaluationTrigger.MANUAL_RA,
            snapshot,
            result,
            new[] { new CrisisDetectionResult(CrisisTag.BIO, true, "Active") });
        CrisisAssessment stale = new CrisisAssessment(
            18,
            DlrcEvaluationTrigger.PERIODIC,
            snapshot,
            result,
            Array.Empty<CrisisDetectionResult>());

        AssertTrue(
            DlrcDisplayCodeFormatter.TryFormat(result, 19, matching, out string code, out _),
            "同一次评估的 CrisisAssessment 必须能生成完整代码");
        AssertEqual($"{result.Code}-BIO", code, "完整代码必须使用正式危机标签");
        AssertTrue(
            !DlrcDisplayCodeFormatter.TryFormat(result, 19, stale, out _, out string reason),
            "不同评估编号的 CrisisAssessment 不得被拼接到当前结果");
        AssertTrue(reason.Contains("不同步", StringComparison.Ordinal), "不同步结果必须明确提示，而非伪造无危机");
    }

    private static void ContainmentDiagnosticCommitIsExplicit()
    {
        DateTime secondWaveAt = new DateTime(2026, 8, 24, 17, 0, 0, DateTimeKind.Utc);
        MajorWaveSnapshot[] waves =
        {
            CreateWave(6, 6, false, 0d, secondWaveAt.AddMinutes(-5), scpCombatEquivalentAtCompletion: 13d / 3d),
            CreateWave(6, 6, false, 0d, secondWaveAt, scpCombatEquivalentAtCompletion: 13d / 3d),
        };
        RoundSnapshot baseline = CreateSnapshot(
            timestamp: secondWaveAt,
            mainScpAlive: 3,
            scp0492Count: 4,
            majorWaveHistory: waves);
        DlrcEvaluationResult baselineResult = CreateResult(baseline);
        CrisisManager manager = new CrisisManager();
        manager.Evaluate(new DlrcEvaluationCompletedEvent(1, DlrcEvaluationTrigger.PERIODIC, baseline, baselineResult));

        RoundSnapshot checkpoint = CreateSnapshot(
            timestamp: secondWaveAt.AddMinutes(1),
            mainScpAlive: 3,
            scp0492Count: 4,
            majorWaveHistory: waves);
        DlrcEvaluationResult checkpointResult = CreateResult(checkpoint);
        AssertTrue(
            manager.TryRunContainmentCheckpoint(checkpoint, checkpointResult, commit: false, out CrisisDetectionResult? dryRun),
            "CON Dry Run 必须在已有正式基线时执行");
        AssertTrue(dryRun!.IsActive, "CON Dry Run 必须按正式 Detector 预测失败结果");

        AssertTrue(
            manager.TryDiagnose(CrisisTag.CON, checkpoint, checkpointResult, out CrisisDetectionResult? afterDryRun),
            "CON 诊断必须可查询");
        AssertTrue(!afterDryRun!.IsActive, "CON Dry Run 不得推进真实 FailureStreak");

        AssertTrue(
            manager.TryRunContainmentCheckpoint(checkpoint, checkpointResult, commit: true, out CrisisDetectionResult? committed),
            "CON commit 必须在已有正式基线时执行");
        AssertTrue(committed!.IsActive, "CON commit 必须推进一次正式失败状态");
        AssertTrue(
            manager.TryDiagnose(CrisisTag.CON, checkpoint, checkpointResult, out CrisisDetectionResult? afterCommit),
            "CON commit 后仍必须可诊断");
        AssertTrue(afterCommit!.IsActive, "CON commit 后正式 FailureStreak 必须保留");
    }

    private static void EndDiagnosticSimulationUsesIsolatedState()
    {
        RoundSnapshot source = CreateSnapshot(
            timestamp: new DateTime(2026, 8, 24, 18, 0, 0, DateTimeKind.Utc),
            warheadDetonated: false,
            surfaceFoundationCombatants: 0,
            surfaceChaosCombatants: 0);
        DlrcEvaluationResult sourceResult = CreateResult(source);
        CrisisManager manager = new CrisisManager();
        RoundSnapshot simulated = CrisisDiagnosticSnapshotFactory.WithEndStalemate(source);
        DlrcEvaluationResult simulatedResult = CreateResult(simulated);

        AssertTrue(
            manager.TryDiagnoseEndSimulation(simulated, simulatedResult, 480, out CrisisDetectionResult? detection),
            "END 快速模拟必须使用正式 END Detector");
        AssertTrue(detection!.IsActive, "480 秒地表僵持必须激活 END");
        AssertTrue(!source.WarheadDetonated, "END 模拟不得改写真实核弹事实");
        AssertEqual(0, source.SurfaceFoundationCombatants, "END 模拟不得改写真实地表人数");
    }

    private static void EmergencyEventsCommandSyntaxRecognizesRoundStateAlias()
    {
        AssertTrue(
            EmergencyEventsCommandSyntax.TryParse(new[] { "round", "state" }, out EmergencyEventsCommandRequest request),
            "round state 必须被识别为回合状态查询");
        AssertEqual(EmergencyEventsCommandKind.Round, request.Kind, "round state 必须与 round 使用同一查询处理器");
    }

    private static void FdiInitialSettlementUsesLookbackWindow()
    {
        FacilityDisorderConfig config = new FacilityDisorderConfig { InitialBase = 50d, InitialLookbackSeconds = 120 };
        FacilityDisorderService service = new FacilityDisorderService(config);
        DateTime at = Utc(6, 31);
        service.StartRound(Utc(4, 0), 16);
        service.Record(new DisorderEvent("old", at.AddSeconds(-121), DisorderEventCategory.CombatDeath, 20d));
        service.Record(new DisorderEvent("inside", at.AddSeconds(-120), DisorderEventCategory.CombatDeath, 3d));
        service.Record(new DisorderEvent("latest", at.AddSeconds(-1), DisorderEventCategory.MtfForceChanged, -2d));

        FacilityDisorderSettlement? settlement = SettleFdi(service, at);
        AssertTrue(settlement is not null, "首次 PERIODIC 必须初始化并结算");
        AssertNear(51d, service.State.CurrentFacilityDisorder, "首次 FDI 必须使用 InitialBase 加回看窗口事件");
        AssertEqual(at, service.State.LastProcessedAt, "首次结算必须记录实际周期时间");
        AssertEqual(2, settlement!.ProcessedEvents.Count, "窗口外事件不得进入首次结算");
    }

    private static void FdiIncrementalSettlementUsesLastProcessedBoundary()
    {
        FacilityDisorderService service = NewFdiService();
        DateTime first = Utc(6, 31);
        DateTime second = first.AddSeconds(30);
        service.StartRound(first.AddMinutes(-10), 16);
        service.Record(new DisorderEvent("first", first, DisorderEventCategory.CombatDeath, 4d));
        SettleFdi(service, first);
        service.Record(new DisorderEvent("boundary", first, DisorderEventCategory.CombatDeath, 100d));
        service.Record(new DisorderEvent("second", second, DisorderEventCategory.CombatDeath, 5d));

        SettleFdi(service, second);
        AssertNear(59d, service.State.CurrentFacilityDisorder, "后续周期只能处理 LastProcessedAt 之后的新事件");
        AssertEqual(1, service.State.LastSettlement!.ProcessedEvents.Count, "后续窗口不得重复计算边界事件");
    }

    private static void FdiMtfChangesDoNotRepeat()
    {
        FacilityDisorderService service = NewFdiService();
        DateTime at = Utc(6, 31);
        service.StartRound(at.AddMinutes(-5), 16);
        service.Record(new DisorderEvent("wave-mtf", at, DisorderEventCategory.MtfForceChanged, -6d));
        service.Record(new DisorderEvent("wave-mtf", at, DisorderEventCategory.MtfForceChanged, -6d));
        SettleFdi(service, at);
        AssertNear(44d, service.State.CurrentFacilityDisorder, "MTF 增援应降低 FDI 且重复 source id 只能计一次");
        AssertEqual(1, service.State.LastSettlement!.ProcessedEvents.Count, "MTF 事件不得重复计入");
    }

    private static void FdiCombatDirectionIsPreserved()
    {
        FacilityDisorderService service = NewFdiService();
        DateTime at = Utc(6, 31);
        service.StartRound(at.AddMinutes(-5), 16);
        service.Record(new DisorderEvent("scp-kills-foundation", at, DisorderEventCategory.CombatDeath, 3d));
        service.Record(new DisorderEvent("foundation-kills-chaos", at, DisorderEventCategory.CombatDeath, -2d));
        service.Record(new DisorderEvent("scp-eliminated", at, DisorderEventCategory.ScpEliminated, -3d));
        SettleFdi(service, at);
        AssertNear(48d, service.State.CurrentFacilityDisorder, "战斗事件必须按方向累加正负变化");
    }

    private static void FdiCrisisTransitionsAreSettled()
    {
        FacilityDisorderService service = NewFdiService();
        DateTime at = Utc(6, 31);
        service.StartRound(at.AddMinutes(-5), 16);
        service.Record(new DisorderEvent("bio-l3", at, DisorderEventCategory.CrisisTransition, 3d));
        service.Record(new DisorderEvent("bio-l4", at, DisorderEventCategory.CrisisTransition, 4d));
        service.Record(new DisorderEvent("bio-resolved", at, DisorderEventCategory.CrisisTransition, -4d));
        SettleFdi(service, at);
        AssertNear(53d, service.State.CurrentFacilityDisorder, "危机状态转换应只通过事件影响 FDI");
    }

    private static void FdiSpecialEvaluationsAreReadOnly()
    {
        FacilityDisorderService service = NewFdiService();
        DateTime periodic = Utc(6, 31);
        service.StartRound(periodic.AddMinutes(-5), 16);
        service.Record(new DisorderEvent("periodic", periodic, DisorderEventCategory.CombatDeath, 2d));
        SettleFdi(service, periodic);
        DateTime before = service.State.LastProcessedAt!.Value;
        double score = service.State.CurrentFacilityDisorder;
        service.Record(new DisorderEvent("post", periodic.AddSeconds(10), DisorderEventCategory.CombatDeath, 20d));
        AssertTrue(service.ObserveEvaluation(periodic.AddSeconds(10), DlrcEvaluationTrigger.POST_MAJOR_WAVE), "POST 必须被识别为只读评估");
        AssertTrue(service.ObserveEvaluation(periodic.AddSeconds(20), DlrcEvaluationTrigger.MANUAL_RA), "MANUAL_RA 必须被识别为只读评估");
        AssertEqual(before, service.State.LastProcessedAt, "特殊评估不得推进 FDI 时间窗口");
        AssertNear(score, service.State.CurrentFacilityDisorder, "特殊评估不得改变 FDI 分数");
        SettleFdi(service, periodic.AddSeconds(30));
        AssertNear(72d, service.State.CurrentFacilityDisorder, "特殊评估观察到的事实应留给后续 PERIODIC 结算");
    }

    private static void FdiScoreClampsAndMapsBands()
    {
        FacilityDisorderService service = NewFdiService();
        DateTime at = Utc(6, 31);
        service.StartRound(at.AddMinutes(-5), 16);
        service.Record(new DisorderEvent("high", at, DisorderEventCategory.WarheadChanged, 1000d));
        SettleFdi(service, at);
        AssertNear(100d, service.State.CurrentFacilityDisorder, "FDI 必须封顶 100");
        AssertEqual(FacilityDisorderBand.HIGH, service.State.DisorderBand, "60-100 必须映射 HIGH");
        service.Record(new DisorderEvent("low", at.AddSeconds(30), DisorderEventCategory.WarheadChanged, -1000d));
        SettleFdi(service, at.AddSeconds(30));
        AssertNear(0d, service.State.CurrentFacilityDisorder, "FDI 必须封底 0");
        AssertEqual(FacilityDisorderBand.LOW, service.State.DisorderBand, "0-29 必须映射 LOW");
    }

    private static void FdiCleanupClearsRoundState()
    {
        FacilityDisorderService service = NewFdiService();
        DateTime at = Utc(6, 31);
        service.StartRound(at.AddMinutes(-5), 16);
        service.Record(new DisorderEvent("cleanup", at, DisorderEventCategory.CombatDeath, 2d));
        SettleFdi(service, at);
        service.CleanupRound();
        AssertTrue(!service.State.IsActive && !service.State.IsInitialized, "清理后 FDI 必须失活且未初始化");
        AssertEqual(0, service.EventCount, "清理后不得残留事件历史");
        AssertTrue(SettleFdi(service, at.AddMinutes(1)) is null, "清理后不得继续结算上一局");
    }

    private static void FdiLowPopulationSuspensionIsRoundLocked()
    {
        FacilityDisorderService service = NewFdiService();
        DateTime at = Utc(6, 31);
        service.StartRound(at.AddMinutes(-5), 15);
        AssertTrue(!service.State.IsActive, "不足 16 人开局时 FDI 必须完全不启动");
        service.StartRound(at.AddMinutes(-5), 16);
        service.ObservePopulation(15);
        AssertTrue(service.State.IsSuspended, "活动回合降到 15 人必须暂停 FDI");
        service.ObservePopulation(20);
        AssertTrue(service.State.IsSuspended && !service.State.IsActive, "本回合暂停必须不可逆");
    }

    private static void FdiConfigurationIsExplicit()
    {
        FacilityDisorderConfig config = new FacilityDisorderConfig();
        AssertTrue(config.IsProvisionalBalance, "默认 FDI 权重必须明确标记为临时平衡值");
        AssertEqual(50d, config.InitialBase, "默认 InitialBase 必须为 50");
        AssertEqual(120, config.InitialLookbackSeconds, "默认首次回看必须为 120 秒");
        AssertEqual(256, config.SettlementHistoryCapacity, "默认结算历史容量必须为最近 256 条");
        AssertEqual(512, config.EventHistoryCapacity, "默认事件历史容量必须为最近 512 条");
        AssertTrue(config.MtfLossPerCombatant > 0d && config.MtfGainPerCombatant < 0d, "MTF 增减方向必须可配置");
        AssertTrue(config.LowMaximum > config.LowMinimum && config.HighMinimum > config.MediumMaximum, "FDI 区间边界必须可配置");
    }

    private static void FdiDisableStopsAtNormalPopulation()
    {
        FacilityDisorderService service = new FacilityDisorderService();
        service.StartRound(Utc(6, 30), 16, 96001);
        AssertTrue(service.State.IsActive, "正常人口开局的 FDI 必须先处于 active");
        AssertTrue(service.Record(new DisorderEvent(
            "disable-test-event",
            Utc(6, 31),
            DisorderEventCategory.CombatDeath,
            2d)), "禁用前测试事件必须能够记录");

        service.DisableForRound();

        AssertTrue(!service.State.IsActive, "管理员禁用必须停止 FDI active 状态");
        AssertTrue(!service.State.IsInitialized, "管理员禁用必须清除 FDI 初始化状态");
        AssertEqual(0, service.Events.Count, "管理员禁用不得保留本回合 FDI 事件");
        AssertEqual(0, service.History.Count, "管理员禁用不得保留本回合 FDI 历史");
    }

    private static void FdiLifecycleBurstCoalescesIntoOnePendingWork()
    {
        CoalescedWorkState reconcileWork = new CoalescedWorkState();
        string[] lifecycleSources = { "joined", "left", "died", "changing-role", "respawned-team" };
        int scheduledCallbacks = 0;

        foreach (string source in lifecycleSources)
        {
            bool recordChanges = source is "changing-role" or "respawned-team";
            if (reconcileWork.Request(recordChanges))
            {
                scheduledCallbacks++;
            }
        }

        for (int index = 0; index < 10000; index++)
        {
            if (reconcileWork.Request(index % 2 == 0))
            {
                scheduledCallbacks++;
            }
        }

        AssertEqual(1, scheduledCallbacks, "玩家生命周期突发只能创建一个待执行回调");
        AssertEqual(1, reconcileWork.PendingCount, "FDI 待执行工作上限必须为一个合并项");
        AssertTrue(reconcileWork.IsDirty, "突发事件必须标记合并工作为 dirty");
        AssertTrue(reconcileWork.TryTake(out bool recordChangesAfterBurst), "合并回调必须能够消费待执行工作");
        AssertTrue(recordChangesAfterBurst, "049-2/RespawnedTeam 的强请求不能被普通生命周期事件覆盖");
        AssertEqual(0, reconcileWork.PendingCount, "回调消费后不得残留待执行工作");
        AssertTrue(reconcileWork.Request(), "消费后的下一个等待窗口必须允许重新排程");
        AssertTrue(reconcileWork.TryTake(out bool nextWindowRecordChanges), "下一个等待窗口必须能够独立消费");
        AssertTrue(!nextWindowRecordChanges, "上一个窗口的强请求不得泄漏到下一个窗口");

        CoalescedWorkState populationWork = new CoalescedWorkState();
        int populationCallbacks = 0;
        for (int index = 0; index < 10000; index++)
        {
            if (populationWork.Request())
            {
                populationCallbacks++;
            }
        }

        AssertEqual(1, populationCallbacks, "人口突发只能创建一个延迟评估回调");
        AssertEqual(1, populationWork.PendingCount, "人口延迟评估必须保持有界");
        AssertTrue(populationWork.TryTake(out bool populationRecordChanges), "人口评估回调必须能够消费合并项");
        AssertTrue(!populationRecordChanges, "人口评估不应携带 FDI force change 标志");

        AssertTrue(reconcileWork.Request(true), "消费后的新回合事件必须允许重新排程");
        reconcileWork.Clear();
        AssertEqual(0, reconcileWork.PendingCount, "清理必须取消合并项");
        AssertTrue(!reconcileWork.TryTake(out _), "清理后不得执行已取消的合并回调");
    }

    private static void FdiCommandSyntaxRecognizesCommands()
    {
        (string[] Arguments, EmergencyEventsCommandKind Expected)[] commands =
        {
            (new[] { "disorder" }, EmergencyEventsCommandKind.DisorderState),
            (new[] { "fdi", "events" }, EmergencyEventsCommandKind.DisorderEvents),
            (new[] { "disorder", "history", "10" }, EmergencyEventsCommandKind.DisorderHistory),
            (new[] { "test", "disorder", "event", "mtf-loss", "3" }, EmergencyEventsCommandKind.TestDisorderEvent),
        };

        foreach ((string[] arguments, EmergencyEventsCommandKind expected) in commands)
        {
            AssertTrue(EmergencyEventsCommandSyntax.TryParse(arguments, out EmergencyEventsCommandRequest request), $"FDI RA 语法未识别：{string.Join(" ", arguments)}");
            AssertEqual(expected, request.Kind, $"FDI RA 命令类型错误：{string.Join(" ", arguments)}");
        }
    }

    private static void FdiInitialStockIncludesMtfWithoutDoubleCounting()
    {
        FacilityDisorderConfig config = new FacilityDisorderConfig { InitialBase = 50d };
        FacilityDisorderService service = new FacilityDisorderService(config);
        DateTime at = Utc(6, 31);
        service.StartRound(at.AddMinutes(-5), 16, 11);
        service.Record(new DisorderEvent("mtf-wave", at.AddMinutes(-151), DisorderEventCategory.MtfForceChanged, -6d, "04:00 MTF 0->6;仍存活", isRepresentedByCurrentStock: true));

        FacilityDisorderSettlement? settlement = SettleFdi(
            service,
            at,
            new FacilityDisorderStockSnapshot(mtfCount: 6, chaosCount: 0, zombieCount: 0, currentHostileForce: 0, scp079Present: false, scp079Tier: 0, crisisAssessment: null, warheadUnlocked: false, warheadActive: false, warheadDetonated: false),
            roundId: 11);

        AssertTrue(settlement is not null, "有效的首次 PERIODIC 必须结算");
        AssertNear(44d, service.State.CurrentFacilityDisorder, "MTF 存量应只通过 CurrentStockAdjustment 计算一次");
        AssertNear(-6d, settlement!.CurrentStockAdjustment, "MTF 当前存量调整错误");
        AssertNear(0d, settlement.RecentTransientDelta, "已由当前存量表达的 MTF 变化不得再次进入窗口 Delta");
    }

    private static void FdiInitial079AndSysDoNotDoubleCount()
    {
        FacilityDisorderConfig config = new FacilityDisorderConfig { InitialBase = 50d, CurrentScp079Tier = 2d, CurrentCrisisPerActive = 1d };
        FacilityDisorderService service = new FacilityDisorderService(config);
        DateTime at = Utc(6, 31);
        service.StartRound(at.AddMinutes(-5), 16, 12);
        service.Record(new DisorderEvent("079-established", at.AddMinutes(-151), DisorderEventCategory.Scp079TierChanged, 2d, "04:00 Tier3;仍为Tier3", isRepresentedByCurrentStock: true));
        service.Record(new DisorderEvent("079-upgrade", at.AddMinutes(-61), DisorderEventCategory.Scp079TierChanged, 2d, "05:30 T2->T3;ExpressedBySYS", isRepresentedByCurrentStock: true));
        RoundSnapshot snapshot = CreateSnapshot(roundId: 12, timestamp: at, scp079Present: true, scp079Tier: 3);
        CrisisAssessment assessment = CreateCrisisAssessment(snapshot, CrisisTag.SYS);

        FacilityDisorderSettlement? settlement = SettleFdi(service, at, CreateStock(snapshot, assessment), 12, assessment);

        AssertTrue(settlement is not null, "SYS 存量测试必须结算");
        AssertNear(51d, service.State.CurrentFacilityDisorder, "SYS 已表达 079 Tier3 时不得再叠加 079 Tier Delta");
        AssertNear(1d, settlement!.CurrentStockAdjustment, "SYS 当前存量调整错误");
        AssertNear(0d, settlement.RecentTransientDelta, "已由 SYS 表达的 079 变化不得重复进入首次窗口");
    }

    private static void FdiInitialWarAndWarheadDoNotDoubleCount()
    {
        FacilityDisorderConfig config = new FacilityDisorderConfig { InitialBase = 50d, CurrentCrisisPerActive = 1d };
        FacilityDisorderService service = new FacilityDisorderService(config);
        DateTime at = Utc(6, 31);
        service.StartRound(at.AddMinutes(-5), 16, 13);
        RoundSnapshot snapshot = CreateSnapshot(roundId: 13, timestamp: at, warheadUnlocked: true, warheadActive: true);
        CrisisAssessment assessment = CreateCrisisAssessment(snapshot, CrisisTag.WAR);
        FacilityDisorderSettlement? settlement = SettleFdi(service, at, CreateStock(snapshot, assessment), 13, assessment);

        AssertTrue(settlement is not null, "WAR 存量测试必须结算");
        AssertNear(51d, service.State.CurrentFacilityDisorder, "WAR 危机已表达核弹状态时不得重复计算 Unlock/Countdown");
        AssertNear(1d, settlement!.CurrentStockAdjustment, "WAR 当前存量调整错误");
    }

    private static void FdiInitialCrisisStockIsIncluded()
    {
        FacilityDisorderConfig config = new FacilityDisorderConfig { InitialBase = 50d, CurrentCrisisPerActive = 1d };
        FacilityDisorderService service = new FacilityDisorderService(config);
        DateTime at = Utc(6, 31);
        service.StartRound(at.AddMinutes(-5), 16, 14);
        RoundSnapshot snapshot = CreateSnapshot(roundId: 14, timestamp: at);
        CrisisAssessment assessment = CreateCrisisAssessment(snapshot, CrisisTag.BIO);
        service.Record(new DisorderEvent("sys-active", at.AddMinutes(-151), DisorderEventCategory.CrisisTransition, 3d, "04:00 SYS active;仍为Active", isRepresentedByCurrentStock: true));
        FacilityDisorderSettlement? settlement = SettleFdi(service, at, CreateStock(snapshot, assessment), 14, assessment);

        AssertTrue(settlement is not null, "危机存量测试必须结算");
        AssertNear(51d, service.State.CurrentFacilityDisorder, "06:31 当前危机状态必须进入 InitialFDI");
    }

    private static void FdiPostInitializationUsesPureIncrement()
    {
        FacilityDisorderService service = NewFdiService();
        DateTime first = Utc(6, 31);
        service.StartRound(first.AddMinutes(-5), 16, 20);
        SettleFdi(service, first, new FacilityDisorderStockSnapshot(6, 0, 0, 0, false, 0, null, false, false, false), roundId: 20);
        service.Record(new DisorderEvent("new-event", first.AddSeconds(30), DisorderEventCategory.CombatDeath, 5d));

        FacilityDisorderSettlement? second = SettleFdi(
            service,
            first.AddSeconds(30),
            new FacilityDisorderStockSnapshot(0, 0, 0, 0, false, 0, null, true, true, false),
            evaluationId: 21,
            roundId: 20);

        AssertTrue(second is not null, "首次结算后的 PERIODIC 必须继续结算");
        AssertNear(0d, second!.CurrentStockAdjustment, "后续纯增量结算不得重新应用 CurrentStockAdjustment");
        AssertNear(5d, second.RecentTransientDelta, "后续周期必须只处理新事件增量");
        AssertNear(49d, service.State.CurrentFacilityDisorder, "后续周期应保持首次存量结果并只加新事件");
    }

    private static void FdiInvalidCrisisAssessmentDoesNotAdvanceWindow()
    {
        FacilityDisorderService service = NewFdiService();
        DateTime at = Utc(6, 31);
        service.StartRound(at.AddMinutes(-5), 16, 15);
        service.Record(new DisorderEvent("pending", at, DisorderEventCategory.CombatDeath, 5d));
        RoundSnapshot snapshot = CreateSnapshot(roundId: 15, timestamp: at);
        DlrcEvaluationCompletedEvent evaluation = CreateEvaluation(snapshot, 15);

        AssertTrue(service.SettlePeriodic(new FacilityDisorderEvaluationContext(evaluation, null), CreateStock(snapshot, null)) is null, "无效 CrisisAssessment 不得结算");
        AssertTrue(!service.State.LastProcessedAt.HasValue && !service.State.LastSettlementAt.HasValue, "无效 CrisisAssessment 不得推进窗口");
        AssertEqual(1, service.EventCount, "无效 CrisisAssessment 不得消费事件");
    }

    private static void FdiRoundIdMismatchDoesNotAdvanceWindow()
    {
        FacilityDisorderService service = NewFdiService();
        DateTime at = Utc(6, 31);
        service.StartRound(at.AddMinutes(-5), 16, 16);
        RoundSnapshot snapshot = CreateSnapshot(roundId: 17, timestamp: at);
        DlrcEvaluationCompletedEvent evaluation = CreateEvaluation(snapshot, 17);
        CrisisAssessment assessment = CreateCrisisAssessment(snapshot);

        AssertTrue(service.SettlePeriodic(new FacilityDisorderEvaluationContext(evaluation, assessment), CreateStock(snapshot, assessment)) is null, "RoundId 不一致不得结算");
        AssertTrue(!service.State.LastProcessedAt.HasValue && !service.State.LastSettlementAt.HasValue, "RoundId 不一致不得推进窗口");
    }

    private static void FdiInvalidEvaluationDoesNotConsumeEvents()
    {
        FacilityDisorderService service = NewFdiService();
        DateTime at = Utc(6, 31);
        service.StartRound(at.AddMinutes(-5), 16, 18);
        service.Record(new DisorderEvent("invalid-evaluation-event", at, DisorderEventCategory.CombatDeath, 7d));
        RoundSnapshot snapshot = CreateSnapshot(roundId: 18, timestamp: at);
        DlrcEvaluationResult invalidResult = CreateInvalidResult(CreateResult(snapshot));
        DlrcEvaluationCompletedEvent evaluation = new DlrcEvaluationCompletedEvent(18, DlrcEvaluationTrigger.PERIODIC, snapshot, invalidResult);
        CrisisAssessment assessment = new CrisisAssessment(18, DlrcEvaluationTrigger.PERIODIC, snapshot, invalidResult, Array.Empty<CrisisDetectionResult>());

        AssertTrue(service.SettlePeriodic(new FacilityDisorderEvaluationContext(evaluation, assessment), CreateStock(snapshot, assessment)) is null, "无效 Evaluation 不得结算");
        AssertTrue(!service.State.LastProcessedAt.HasValue && !service.State.LastSettlementAt.HasValue, "无效 Evaluation 不得推进时间状态");
        AssertEqual(1, service.EventCount, "无效 Evaluation 不得消费事件");
    }

    private static void FdiSuccessfulPeriodicProcessesFailedWindow()
    {
        FacilityDisorderService service = NewFdiService();
        DateTime failedAt = Utc(6, 31);
        DateTime successAt = failedAt.AddMinutes(1);
        service.StartRound(failedAt.AddMinutes(-5), 16, 19);
        service.Record(new DisorderEvent("after-failure", failedAt.AddSeconds(10), DisorderEventCategory.CombatDeath, 6d));
        RoundSnapshot failedSnapshot = CreateSnapshot(roundId: 19, timestamp: failedAt);
        DlrcEvaluationResult invalidResult = CreateInvalidResult(CreateResult(failedSnapshot));
        DlrcEvaluationCompletedEvent failedEvaluation = new DlrcEvaluationCompletedEvent(19, DlrcEvaluationTrigger.PERIODIC, failedSnapshot, invalidResult);
        CrisisAssessment failedAssessment = new CrisisAssessment(19, DlrcEvaluationTrigger.PERIODIC, failedSnapshot, invalidResult, Array.Empty<CrisisDetectionResult>());
        AssertTrue(service.SettlePeriodic(new FacilityDisorderEvaluationContext(failedEvaluation, failedAssessment), CreateStock(failedSnapshot, failedAssessment)) is null, "失败周期不得结算");

        RoundSnapshot successSnapshot = CreateSnapshot(roundId: 19, timestamp: successAt);
        FacilityDisorderSettlement? settlement = SettleFdi(service, successAt, CreateStock(successSnapshot, null), 20, null, roundId: 19);
        AssertTrue(settlement is not null, "下一次成功 PERIODIC 必须补处理失败窗口");
        AssertNear(56d, service.State.CurrentFacilityDisorder, "失败周期留下的事件必须在下一次成功周期结算");
        AssertEqual(successAt, service.State.LastProcessedAt, "成功周期才可推进 LastProcessedAt");
    }

    private static void FdiFactionAdvantageDefaultDeltaIsZero()
    {
        FacilityDisorderConfig config = new FacilityDisorderConfig();
        AssertNear(0d, config.FactionAdvantageChanged, "FactionAdvantageChanged 默认只记录事实，不应产生 Delta");
        DisorderEvent eventFact = new DisorderEvent("advantage", Utc(6, 31), DisorderEventCategory.FactionAdvantageChanged, config.FactionAdvantageChanged, "history-only");
        AssertNear(0d, eventFact.Delta, "FactionAdvantageChanged 事件默认 Delta 必须为零");
    }

    private static void FdiResourceBoundsPreservePendingEvents()
    {
        FacilityDisorderService service = NewFdiService();
        DateTime first = Utc(6, 31);
        DateTime pendingAt = first.AddSeconds(1);
        service.StartRound(first.AddMinutes(-5), 16);
        service.Record(new DisorderEvent("pending", pendingAt, DisorderEventCategory.CombatDeath, 7d));

        SettleFdi(service, first);
        AssertEqual(1, service.EventCount, "尚未到结算窗口的事件不得被容量淘汰");

        SettleFdi(service, pendingAt.AddSeconds(1), evaluationId: 2);
        AssertNear(57d, service.State.CurrentFacilityDisorder, "保留的未结算事件必须在下一次窗口正常结算");
    }

    private static void FdiResourceBoundsRemainStableAfterThousandPeriodics()
    {
        FacilityDisorderService service = NewFdiService();
        DateTime first = Utc(6, 31);
        service.StartRound(first.AddMinutes(-5), 16);

        for (int index = 0; index < 1000; index++)
        {
            DateTime timestamp = first.AddSeconds(index);
            service.Record(new DisorderEvent($"bounded-{index}", timestamp, DisorderEventCategory.CombatDeath, 1d));
            SettleFdi(service, timestamp, evaluationId: index + 1);
        }

        AssertEqual(256, service.History.Count, "结算历史必须限制为最近 256 条");
        AssertTrue(service.EventCount <= 512, "已结算事件和 dedup 集合必须限制在最近 512 条以内");
        AssertNear(100d, service.State.CurrentFacilityDisorder, "1000 次 Periodic 后 FDI 结果必须保持封顶正确");
        AssertTrue(service.State.LastSettlement is not null, "历史淘汰后最近一次结算详情必须保留");

        DateTime duplicateAt = first.AddSeconds(1001);
        service.Record(new DisorderEvent("bounded-0", first, DisorderEventCategory.CombatDeath, 1000d));
        double beforeDuplicate = service.State.CurrentFacilityDisorder;
        FacilityDisorderSettlement? duplicateSettlement = SettleFdi(service, duplicateAt, evaluationId: 1001);
        AssertNear(beforeDuplicate, service.State.CurrentFacilityDisorder, "淘汰旧 dedup ID 后旧时间戳事件不得重新结算");
        AssertEqual(0, duplicateSettlement!.ProcessedEvents.Count, "旧重复事件不得进入新结算");
    }

    private static void FdiInitialForceStockFilterIsInitializationOnly()
    {
        FacilityDisorderService service = NewFdiService();
        DateTime initialAt = Utc(6, 31);
        service.StartRound(initialAt.AddMinutes(-5), 16, 31);
        service.Record(new DisorderEvent("mtf-wave", initialAt.AddSeconds(-30), DisorderEventCategory.MtfForceChanged, -6d, "MTF 0->6; current stock expresses this", isRepresentedByCurrentStock: true));
        FacilityDisorderSettlement? initial = SettleFdi(service, initialAt, new FacilityDisorderStockSnapshot(6, 0, 0, 0, false, 0, null, false, false, false), evaluationId: 31, roundId: 31);
        AssertNear(44d, service.State.CurrentFacilityDisorder, "首次结算必须只使用 MTF 当前存量");
        AssertNear(0d, initial!.RecentTransientDelta, "首次结算不得重复使用存量 ForceChanged");
        service.Record(new DisorderEvent("mtf-loss-after-init", initialAt.AddSeconds(30), DisorderEventCategory.MtfForceChanged, 2d, "07:01 MTF 6->5; post-initial increment", isRepresentedByCurrentStock: true));
        FacilityDisorderSettlement? next = SettleFdi(service, initialAt.AddSeconds(30), new FacilityDisorderStockSnapshot(5, 0, 0, 0, false, 0, null, false, false, false), evaluationId: 32, roundId: 31);
        AssertNear(2d, next!.RecentTransientDelta, "首次结算后 ForceChanged 必须作为正常增量");
        AssertNear(46d, service.State.CurrentFacilityDisorder, "后续 ForceChanged 增量结果错误");
    }

    private static void FdiInitialCrisisTransitionFilterIsInitializationOnly()
    {
        FacilityDisorderService service = NewFdiService();
        DateTime initialAt = Utc(6, 31);
        service.StartRound(initialAt.AddMinutes(-5), 16, 33);
        service.Record(new DisorderEvent("sys-transition", initialAt.AddSeconds(-30), DisorderEventCategory.CrisisTransition, 3d, "SYS OFF->L3; current stock expresses final state", isRepresentedByCurrentStock: true));
        RoundSnapshot initialSnapshot = CreateSnapshot(roundId: 33, timestamp: initialAt);
        CrisisAssessment initialAssessment = CreateCrisisAssessment(initialSnapshot, CrisisTag.SYS);
        FacilityDisorderSettlement? initial = SettleFdi(service, initialAt, CreateStock(initialSnapshot, initialAssessment), evaluationId: 33, roundId: 33, assessment: initialAssessment);
        AssertNear(51d, service.State.CurrentFacilityDisorder, "首次结算必须只使用 SYS 当前存量");
        AssertNear(0d, initial!.RecentTransientDelta, "首次结算不得重复使用 SYS Transition");
        service.Record(new DisorderEvent("sys-escalation-after-init", initialAt.AddSeconds(30), DisorderEventCategory.CrisisTransition, 4d, "SYS L3->L4; post-initial increment", isRepresentedByCurrentStock: true));
        FacilityDisorderSettlement? next = SettleFdi(service, initialAt.AddSeconds(30), new FacilityDisorderStockSnapshot(0, 0, 0, 0, false, 0, null, false, false, false), evaluationId: 34, roundId: 33);
        AssertNear(4d, next!.RecentTransientDelta, "首次结算后 CrisisTransition 必须作为正常增量");
        AssertNear(55d, service.State.CurrentFacilityDisorder, "后续 CrisisTransition 增量结果错误");
    }

    private static void FdiRecentCombatTransientSurvivesCurrentStock()
    {
        FacilityDisorderService service = NewFdiService();
        DateTime initialAt = Utc(6, 31);
        service.StartRound(initialAt.AddMinutes(-5), 16, 35);
        service.Record(new DisorderEvent("combat-transient", initialAt.AddSeconds(-30), DisorderEventCategory.CombatDeath, 3d, "Foundation 被 SCP 击杀; independent transient", isRepresentedByCurrentStock: false));
        FacilityDisorderSettlement? settlement = SettleFdi(service, initialAt, new FacilityDisorderStockSnapshot(5, 0, 0, 0, false, 0, null, false, false, false), evaluationId: 35, roundId: 35);
        AssertNear(-5d, settlement!.CurrentStockAdjustment, "MTF 当前存量调整错误");
        AssertNear(3d, settlement.RecentTransientDelta, "近期 Combat Transient 不得被当前存量过滤");
        AssertNear(48d, service.State.CurrentFacilityDisorder, "存量与近期战斗瞬时量必须同时生效");
    }

    private static void Fdi079SysUpgradeChainHasOneNonZeroDelta()
    {
        FacilityDisorderService service = NewFdiService();
        DateTime initialAt = Utc(6, 31);
        service.StartRound(initialAt.AddMinutes(-5), 16, 36);
        RoundSnapshot initialSnapshot = CreateSnapshot(roundId: 36, timestamp: initialAt, scp079Present: true, scp079Tier: 2);
        CrisisAssessment initialAssessment = CreateCrisisAssessment(initialSnapshot, CrisisTag.SYS);
        SettleFdi(service, initialAt, CreateStock(initialSnapshot, initialAssessment), evaluationId: 36, roundId: 36, assessment: initialAssessment);
        DateTime nextAt = initialAt.AddSeconds(30);
        service.Record(new DisorderEvent("079-upgrade", nextAt, DisorderEventCategory.Scp079TierChanged, 0d, "T2->T3; ExpressedBySYS", isRepresentedByCurrentStock: true));
        service.Record(new DisorderEvent("sys-escalation", nextAt, DisorderEventCategory.CrisisTransition, 4d, "SYS L3->L4", isRepresentedByCurrentStock: true));
        RoundSnapshot nextSnapshot = CreateSnapshot(roundId: 36, timestamp: nextAt, scp079Present: true, scp079Tier: 3);
        DlrcEvaluationResult nextResult = CreateResult(nextSnapshot);
        CrisisAssessment nextAssessment = new CrisisAssessment(37, DlrcEvaluationTrigger.PERIODIC, nextSnapshot, nextResult, new[] { new CrisisDetectionResult(CrisisTag.SYS, true, "test") });
        FacilityDisorderSettlement? settlement = SettleFdi(service, nextAt, CreateStock(nextSnapshot, nextAssessment), evaluationId: 37, roundId: 36, assessment: nextAssessment);
        AssertNear(4d, settlement!.RecentTransientDelta, "079/SYS 升级链只能保留 SYS 非零 Delta");
    }

    private static void Fdi079SysRemovalChainHasOneNonZeroDelta()
    {
        FacilityDisorderService service = NewFdiService();
        DateTime initialAt = Utc(6, 31);
        service.StartRound(initialAt.AddMinutes(-5), 16, 38);
        RoundSnapshot initialSnapshot = CreateSnapshot(roundId: 38, timestamp: initialAt, scp079Present: true, scp079Tier: 3);
        CrisisAssessment initialAssessment = CreateCrisisAssessment(initialSnapshot, CrisisTag.SYS);
        SettleFdi(service, initialAt, CreateStock(initialSnapshot, initialAssessment), evaluationId: 38, roundId: 38, assessment: initialAssessment);
        DateTime nextAt = initialAt.AddSeconds(30);
        service.Record(new DisorderEvent("079-removed", nextAt, DisorderEventCategory.Scp079TierChanged, 0d, "T3->Removed; ExpressedBySYS", isRepresentedByCurrentStock: true));
        service.Record(new DisorderEvent("sys-resolved", nextAt, DisorderEventCategory.CrisisTransition, -4d, "SYS L3->OFF", isRepresentedByCurrentStock: true));
        FacilityDisorderSettlement? settlement = SettleFdi(service, nextAt, new FacilityDisorderStockSnapshot(0, 0, 0, 0, false, 0, null, false, false, false), evaluationId: 39, roundId: 38);
        AssertNear(-4d, settlement!.RecentTransientDelta, "079/SYS 移除链只能保留 SYS 非零 Delta");
    }

    private static void FdiOrderRecoveryUsesQuietWindowAndBands()
    {
        FacilityDisorderConfig config = new FacilityDisorderConfig { InitialBase = 80d, OrderRecoveryQuietWindowSeconds = 90 };
        FacilityDisorderService service = new FacilityDisorderService(config);
        DateTime initial = Utc(6, 31);
        service.StartRound(initial.AddMinutes(-5), 16);
        SettleFdi(service, initial, new FacilityDisorderStockSnapshot(0, 0, 0, 0, false, 0, null, false, false, false));
        FacilityDisorderSettlement? first = SettleFdi(service, initial.AddSeconds(90), evaluationId: 2);
        AssertNear(-2d, first!.OrderRecoveryDelta, "HIGH band 90 秒静默应恢复 -2");
        FacilityDisorderSettlement? second = SettleFdi(service, initial.AddSeconds(120), evaluationId: 3);
        AssertNear(0d, second!.OrderRecoveryDelta, "一次恢复后未满新窗口不得再次恢复");
        FacilityDisorderSettlement? third = SettleFdi(service, initial.AddSeconds(180), evaluationId: 4);
        AssertNear(-2d, third!.OrderRecoveryDelta, "新的 90 秒静默窗口应允许第二次恢复");
    }

    private static void FdiOrderRecoveryResetsAfterPositiveEvent()
    {
        FacilityDisorderConfig config = new FacilityDisorderConfig { InitialBase = 80d, OrderRecoveryQuietWindowSeconds = 90 };
        FacilityDisorderService service = new FacilityDisorderService(config);
        DateTime initial = Utc(6, 31);
        service.StartRound(initial.AddMinutes(-5), 16);
        SettleFdi(service, initial);
        service.Record(new DisorderEvent("positive", initial.AddSeconds(80), DisorderEventCategory.CombatDeath, 3d));
        FacilityDisorderSettlement? settlement = SettleFdi(service, initial.AddSeconds(90), evaluationId: 2);
        AssertNear(0d, settlement!.OrderRecoveryDelta, "正向事件后仅 10 秒不得恢复");
        AssertEqual(initial.AddSeconds(80), service.State.LastPositiveDisorderAt, "正向事件应重置静默起点");
    }

    private static void FdiOrderRecoveryRespectsStateGates()
    {
        FacilityDisorderConfig config = new FacilityDisorderConfig { InitialBase = 80d, OrderRecoveryQuietWindowSeconds = 90 };
        FacilityDisorderService service = new FacilityDisorderService(config);
        DateTime initial = Utc(6, 31);
        service.StartRound(initial.AddMinutes(-5), 16);
        SettleFdi(service, initial);
        DateTime next = initial.AddSeconds(90);
        RoundSnapshot snapshot = CreateSnapshot(roundId: 2, timestamp: next);
        CrisisAssessment assessment = CreateCrisisAssessment(snapshot, CrisisTag.BIO);
        FacilityDisorderSettlement? crisis = SettleFdi(service, next, CreateStock(snapshot, assessment), 2, assessment, roundId: 0);
        AssertNear(0d, crisis!.OrderRecoveryDelta, "Active Crisis 必须阻断恢复");
        FacilityDisorderStockSnapshot hostile = new FacilityDisorderStockSnapshot(3, 4, 0, 7, false, 0, null, false, false, false);
        FacilityDisorderSettlement? chaos = SettleFdi(service, next.AddSeconds(90), hostile, 3);
        AssertNear(0d, chaos!.OrderRecoveryDelta, "明显 Chaos 优势必须阻断恢复");
        FacilityDisorderStockSnapshot destroyed = new FacilityDisorderStockSnapshot(0, 0, 0, 0, false, 0, null, false, false, true);
        FacilityDisorderSettlement? end = SettleFdi(service, next.AddSeconds(180), destroyed, 4);
        AssertNear(0d, end!.OrderRecoveryDelta, "设施核毁时必须阻断恢复");
    }

    private static void FdiOrderRecoveryDoesNotStackWithOrdinaryDelta()
    {
        FacilityDisorderConfig config = new FacilityDisorderConfig { InitialBase = 80d, OrderRecoveryQuietWindowSeconds = 90 };
        FacilityDisorderService service = new FacilityDisorderService(config);
        DateTime initial = Utc(6, 31);
        service.StartRound(initial.AddMinutes(-5), 16);
        SettleFdi(service, initial);
        service.Record(new DisorderEvent("ordinary-negative", initial.AddSeconds(90), DisorderEventCategory.CrisisTransition, -4d));
        FacilityDisorderSettlement? settlement = SettleFdi(service, initial.AddSeconds(90), evaluationId: 2);
        AssertNear(-4d, settlement!.RecentTransientDelta, "普通负事件应正常结算");
        AssertNear(0d, settlement.OrderRecoveryDelta, "普通负事件同周期不得叠加 Recovery");
    }

    private static void FdiOrderRecoveryCleanupClearsState()
    {
        FacilityDisorderConfig config = new FacilityDisorderConfig { InitialBase = 80d };
        FacilityDisorderService service = new FacilityDisorderService(config);
        DateTime initial = Utc(6, 31);
        service.StartRound(initial.AddMinutes(-5), 16);
        SettleFdi(service, initial);
        service.Record(new DisorderEvent("positive", initial.AddSeconds(10), DisorderEventCategory.CombatDeath, 1d));
        AssertTrue(service.State.QuietWindowStart.HasValue, "Recovery timeline 应已建立");
        service.CleanupRound();
        AssertTrue(!service.State.QuietWindowStart.HasValue && !service.State.LastRecoveryAt.HasValue && !service.State.LastPositiveDisorderAt.HasValue, "Round cleanup 必须清理 Recovery 状态");
    }

    private static void BalanceTelemetrySummaryWithoutEvaluationRecords()
    {
        string directory = Path.Combine(Path.GetTempPath(), "EmergencyEventsTelemetrySummary-" + Guid.NewGuid().ToString("N"));
        BalanceTelemetryService telemetry = new BalanceTelemetryService(new BalanceTelemetryConfig { WriteEvaluationRecords = false }, directory);
        DateTime start = Utc(6, 31);
        RoundSnapshot snapshot = CreateSnapshot(roundId: 900, timestamp: start, currentOnlinePlayers: 21);
        DlrcEvaluationResult result = CreateCrisisResult(snapshot, 3, FoundationStrength.STRONG);
        telemetry.StartRound(900, start, 16);
        telemetry.RecordEvaluation(new DlrcEvaluationCompletedEvent(1, DlrcEvaluationTrigger.PERIODIC, snapshot, result), null, 42d, FacilityDisorderBand.MEDIUM, "NORMAL");
        AssertEqual(0, telemetry.CurrentEvaluationSamples, "关闭逐条评估记录后不得写入评估记录");
        telemetry.CompleteRound(900, start.AddSeconds(30), "C", 16);
        string line = File.ReadAllLines(Directory.GetFiles(directory, "round-summary-*.jsonl").Single()).Single();
        AssertTrue(line.Contains("\"evaluationSamples\":\"1\"", StringComparison.Ordinal), "关闭逐条记录后摘要仍须统计有效评估次数");
        AssertTrue(line.Contains("\"peakOnline\":\"21\"", StringComparison.Ordinal), "摘要必须保留在线人数峰值");
        AssertTrue(line.Contains("\"maxFinalLevel\":\"3\"", StringComparison.Ordinal), "摘要必须保留最高等级");
        AssertTrue(line.Contains("\"initialFdi\":\"42\"", StringComparison.Ordinal), "摘要必须保留 FDI");
        AssertTrue(line.Contains("\"l3Seconds\":\"30\"", StringComparison.Ordinal), "摘要必须保留等级持续时间");
        telemetry.StartRound(901, start.AddMinutes(1), 16);
        telemetry.CompleteRound(901, start.AddMinutes(2), "C", 16);
        string[] summaries = File.ReadAllLines(Directory.GetFiles(directory, "round-summary-*.jsonl").Single());
        AssertTrue(summaries[1].Contains("\"evaluationSamples\":\"0\"", StringComparison.Ordinal), "新回合必须清空评估次数");
    }

    private static void BalanceTelemetryWritesOfficialEvaluation()
    {
        string directory = Path.Combine(Path.GetTempPath(), "EmergencyEventsTelemetry-" + Guid.NewGuid().ToString("N"));
        BalanceTelemetryService telemetry = new BalanceTelemetryService(new BalanceTelemetryConfig(), directory);
        RoundSnapshot snapshot = CreateSnapshot(roundId: 901, timestamp: Utc(6, 31));
        DlrcEvaluationResult result = CreateResult(snapshot);
        DlrcEvaluationCompletedEvent evaluation = new DlrcEvaluationCompletedEvent(1, DlrcEvaluationTrigger.PERIODIC, snapshot, result);
        CrisisAssessment assessment = new CrisisAssessment(1, DlrcEvaluationTrigger.PERIODIC, snapshot, result, Array.Empty<CrisisDetectionResult>());
        telemetry.StartRound(901, snapshot.Timestamp, 16);
        telemetry.RecordEvaluation(evaluation, assessment, 42d, FacilityDisorderBand.MEDIUM, "PROVISIONAL_NORMAL");
        string[] files = Directory.GetFiles(directory, "balance-*.jsonl");
        AssertEqual(1, files.Length, "Telemetry 应创建 balance JSONL");
        string line = File.ReadAllLines(files[0])[0];
        AssertTrue(line.Contains("DLRC_EVALUATION", StringComparison.Ordinal) && line.Contains("\"fdi\":\"42", StringComparison.Ordinal), "Telemetry 应读取官方评估并记录 FDI");
        AssertTrue(!line.Contains("SteamId", StringComparison.OrdinalIgnoreCase) && !line.Contains("Nickname", StringComparison.OrdinalIgnoreCase), "Telemetry 不得写入玩家标识");
    }

    private static void BalanceTelemetryRemainsBoundedAfterLongRun()
    {
        string directory = Path.Combine(Path.GetTempPath(), "EmergencyEventsTelemetryLong-" + Guid.NewGuid().ToString("N"));
        BalanceTelemetryService telemetry = new BalanceTelemetryService(new BalanceTelemetryConfig { RecentRecordCapacity = 64 }, directory);
        telemetry.StartRound(902, Utc(6, 31), 16);
        for (int index = 0; index < 2000; index++)
        {
            DateTime timestamp = Utc(6, 31).AddSeconds(index);
            RoundSnapshot snapshot = CreateSnapshot(roundId: 902, timestamp: timestamp);
            DlrcEvaluationResult result = CreateResult(snapshot);
            telemetry.RecordEvaluation(new DlrcEvaluationCompletedEvent(index + 1, DlrcEvaluationTrigger.PERIODIC, snapshot, result), null, index % 101, FacilityDisorderBand.LOW, "PROVISIONAL_NORMAL");
        }
        AssertEqual(64, telemetry.CurrentRecordCount, "Telemetry 最近记录必须有界");
        AssertEqual(64, telemetry.CurrentEvaluationSamples, "Telemetry 内存样本计数也必须有界");
        telemetry.CompleteRound(902, Utc(6, 31).AddSeconds(2000), "C", 16);
        string summary = File.ReadAllLines(Directory.GetFiles(directory, "round-summary-*.jsonl").Single()).Single();
        AssertTrue(summary.Contains("\"evaluationSamples\":\"2000\"", StringComparison.Ordinal), "摘要评估次数不得受最近记录容量限制");
    }

    private static void BalanceTelemetryMetricSamplesRemainBounded()
    {
        string directory = Path.Combine(Path.GetTempPath(), "EmergencyEventsTelemetryMetrics-" + Guid.NewGuid().ToString("N"));
        BalanceTelemetryService telemetry = new BalanceTelemetryService(
            new BalanceTelemetryConfig { RecentRecordCapacity = 64 },
            directory);
        telemetry.StartRound(903, Utc(6, 31), 16);

        for (int index = 0; index < 256; index++)
        {
            DateTime timestamp = Utc(6, 31).AddSeconds(index);
            RoundSnapshot snapshot = CreateSnapshot(roundId: 903, timestamp: timestamp);
            DlrcEvaluationResult result = CreateResult(snapshot);
            CrisisAssessment assessment = CreateDirectorAssessment(snapshot, result);
            telemetry.RecordEvaluation(
                new DlrcEvaluationCompletedEvent(index + 1, DlrcEvaluationTrigger.PERIODIC, snapshot, result),
                assessment,
                index % 100,
                FacilityDisorderBand.MEDIUM,
                "PROVISIONAL_NORMAL");
            telemetry.RecordSpectatorWait(903, "S-01", index, "Foundation", isCensored: false);
        }

        AssertEqual(64, telemetry.CurrentFdiSampleCount, "FDI 指标样本必须使用最近记录容量限制");
        AssertEqual(64, telemetry.CurrentSpectatorWaitSamples, "Spectator wait 样本必须使用最近记录容量限制");
    }

    private static void BalanceTelemetryEscapesJsonControlCharacters()
    {
        string directory = Path.Combine(Path.GetTempPath(), "EmergencyEventsTelemetryEscape-" + Guid.NewGuid().ToString("N"));
        BalanceTelemetryService telemetry = new BalanceTelemetryService(
            new BalanceTelemetryConfig(),
            directory);
        telemetry.StartRound(904, Utc(6, 31), 16);
        telemetry.RecordSpectatorWait(904, "S-01", 3d, "source\tvalue\b\f", isCensored: false);

        string file = Directory.GetFiles(directory, "balance-*.jsonl").Single();
        string line = File.ReadAllLines(file).Single();
        AssertTrue(!line.Contains('\t'), "JSONL 不得保留未转义的 Tab 控制字符");
        AssertTrue(line.Contains("\\t", StringComparison.Ordinal) && line.Contains("\\b", StringComparison.Ordinal) && line.Contains("\\f", StringComparison.Ordinal), "JSONL 必须转义完整控制字符");
    }

    private static void BalanceTelemetryRecordsWaveMaturity()
    {
        string directory = Path.Combine(Path.GetTempPath(), "EmergencyEventsTelemetryWave-" + Guid.NewGuid().ToString("N"));
        BalanceTelemetryService telemetry = new BalanceTelemetryService(new BalanceTelemetryConfig(), directory);
        DateTime completedAt = Utc(6, 40);
        MajorWaveRecord record = new MajorWaveRecord(
            "905-MW-001",
            "NtfWave",
            PopulationTier.E,
            6,
            new[] { 1, 2, 3, 4, 5, 6 },
            completedAt.AddSeconds(-8),
            completedAt);
        AssertTrue(record.TryCompleteSurvivalObservation(2, completedAt.AddSeconds(120)), "测试波次必须先完成 120 秒观察");

        telemetry.RecordWaveMaturity(905, record);

        string file = Directory.GetFiles(directory, "balance-*.jsonl").Single();
        string line = File.ReadAllLines(file).Single();
        AssertTrue(line.Contains("PRIMARY_WAVE_MATURED", StringComparison.Ordinal), "Telemetry 必须记录波次成熟事件");
        AssertTrue(line.Contains("\"survivalCount120s\":\"2\"", StringComparison.Ordinal), "Telemetry 必须记录 120 秒实际存活人数");
        AssertTrue(line.Contains("matureAt", StringComparison.Ordinal), "Telemetry 必须记录 120 秒成熟时间");
    }

    private static void BalanceTelemetryHonorsRoundEndFlushOption()
    {
        string directory = Path.Combine(Path.GetTempPath(), "EmergencyEventsTelemetryFlush-" + Guid.NewGuid().ToString("N"));
        BalanceTelemetryService telemetry = new BalanceTelemetryService(
            new BalanceTelemetryConfig { FlushOnRoundEnd = false },
            directory);
        telemetry.StartRound(906, Utc(6, 31), 16);
        telemetry.CompleteRound(906, Utc(6, 32), "E", 16);

        AssertTrue(!Directory.Exists(directory) || Directory.GetFiles(directory, "round-summary-*.jsonl").Length == 0, "FlushOnRoundEnd=false 时不得写入回合摘要");
    }

    private static DlrcEvaluationCompletedEvent CreateEvaluation(RoundSnapshot snapshot, long evaluationId)
    {
        return new DlrcEvaluationCompletedEvent(evaluationId, DlrcEvaluationTrigger.PERIODIC, snapshot, CreateResult(snapshot));
    }

    private static CrisisAssessment CreateCrisisAssessment(
        RoundSnapshot snapshot,
        params CrisisTag[] activeTags)
    {
        DlrcEvaluationResult result = CreateResult(snapshot);
        List<CrisisDetectionResult> detections = new List<CrisisDetectionResult>();
        foreach (CrisisTag tag in activeTags)
        {
            detections.Add(new CrisisDetectionResult(tag, true, "test"));
        }
        return new CrisisAssessment(snapshot.RoundId, DlrcEvaluationTrigger.PERIODIC, snapshot, result, detections);
    }

    private static CrisisAssessment CreateDirectorAssessment(
        RoundSnapshot snapshot,
        DlrcEvaluationResult result,
        params CrisisTag[] activeTags)
    {
        List<CrisisDetectionResult> detections = new List<CrisisDetectionResult>();
        foreach (CrisisTag tag in activeTags)
        {
            detections.Add(new CrisisDetectionResult(tag, true, "director-test"));
        }

        return new CrisisAssessment(snapshot.RoundId, DlrcEvaluationTrigger.PERIODIC, snapshot, result, detections, activeTags.Distinct().ToDictionary(tag => tag, tag => (long)tag + 1));
    }

    private static DirectorContext CreateDirectorContext(
        DlrcEvaluationResult result,
        CrisisAssessment? assessment,
        int foundationAvailable = 6,
        int chaosAvailable = 6,
        int goiAvailable = 6,
        int eligibleSpectators = 6,
        FacilityState facilityState = FacilityState.Normal,
        FacilityDisorderBand facilityDisorderBand = FacilityDisorderBand.LOW)
    {
        return new DirectorContext(
            result.RoundId,
            result.Timestamp,
            result.PopulationTier,
            result,
            assessment,
            null,
            null,
            null,
            null,
            new DirectorPersonnelFacts(
                foundationAvailable,
                chaosAvailable,
                goiAvailable,
                eligibleSpectators,
                overwatchCount: 0,
                totalOnline: 20),
            facilityState,
            hasO4Selector: true,
            facilityDisorderBand);
    }

    private static EventDefinition CreateDirectorDefinitionWithCrisis(
        string eventId,
        EventResponseLevel level,
        IReadOnlyList<CrisisTag> tags,
        EventSource source,
        bool requiresUndergroundFacility = false)
    {
        return new EventDefinition(
            eventId,
            eventId,
            EventCategory.Support,
            source,
            level,
            tags,
            TierPersonnelPlan.Uniform(6),
            TierPersonnelPlan.Uniform(2),
            isEnabled: true,
            priority: 10,
            weight: 1d,
            requiresUndergroundFacility);
    }

    private static FacilityDisorderStockSnapshot CreateStock(RoundSnapshot snapshot, CrisisAssessment? assessment)
    {
        return new FacilityDisorderStockSnapshot(
            snapshot.FoundationCombatants,
            snapshot.ChaosCombatants,
            snapshot.Scp0492Count,
            snapshot.MainScpAlive + snapshot.OtherHostileCombatants + snapshot.HostileThirdPartyCombatants,
            snapshot.Scp079Present,
            snapshot.Scp079Tier,
            assessment,
            snapshot.WarheadUnlocked,
            snapshot.WarheadActive,
            snapshot.WarheadDetonated);
    }

    private static FacilityDisorderSettlement? SettleFdi(
        FacilityDisorderService service,
        DateTime timestamp,
        FacilityDisorderStockSnapshot? stock = null,
        long evaluationId = 1,
        CrisisAssessment? assessment = null,
        DlrcEvaluationTrigger trigger = DlrcEvaluationTrigger.PERIODIC,
        long roundId = 0)
    {
        long resolvedRoundId = roundId == 0 ? evaluationId : roundId;
        RoundSnapshot snapshot = CreateSnapshot(roundId: resolvedRoundId, timestamp: timestamp);
        DlrcEvaluationCompletedEvent evaluation = new DlrcEvaluationCompletedEvent(evaluationId, trigger, snapshot, CreateResult(snapshot));
        CrisisAssessment resolvedAssessment = assessment ?? new CrisisAssessment(evaluationId, trigger, snapshot, evaluation.Result, Array.Empty<CrisisDetectionResult>());
        return service.SettlePeriodic(
            new FacilityDisorderEvaluationContext(evaluation, resolvedAssessment),
            stock ?? CreateStock(snapshot, resolvedAssessment));
    }

    private static FacilityDisorderService NewFdiService()
    {
        return new FacilityDisorderService(new FacilityDisorderConfig { InitialBase = 50d, InitialLookbackSeconds = 120 });
    }

    private static DateTime Utc(int minute, int second)
    {
        return new DateTime(2026, 8, 25, 6, minute, second, DateTimeKind.Utc);
    }

    private static CrisisDetectionResult Detect(ICrisisDetector detector, RoundSnapshot snapshot, CrisisState state)
    {
        return detector.Detect(snapshot, CreateResult(snapshot), state, new CrisisContext());
    }

    private static void DirectorDefinitionDeclaresOneResponseLevel()
    {
        EventDefinition definition = new EventDefinition(
            "test-bio-l3",
            "Test BIO L3",
            EventCategory.Support,
            EventSource.ProfessionalCrisisResponse,
            EventResponseLevel.L3,
            new[] { CrisisTag.BIO },
            TierPersonnelPlan.Uniform(4),
            TierPersonnelPlan.Uniform(2),
            isEnabled: true,
            priority: 10,
            weight: 1d,
            requiresUndergroundFacility: false);

        AssertEqual(EventResponseLevel.L3, definition.RequiredResponseLevel, "事件必须声明唯一的 L3 响应等级");
        AssertEqual(EventCategory.Support, definition.Category, "事件类别必须保留为 SUPPORT");
        AssertEqual(EventSource.ProfessionalCrisisResponse, definition.Source, "专业响应来源必须保留");
    }

    private static void DirectorDefinitionPreservesCrisisAndRequirements()
    {
        EventDefinition definition = new EventDefinition(
            "test-bio-sys",
            "Test BIO SYS",
            EventCategory.Support,
            EventSource.ProfessionalCrisisResponse,
            EventResponseLevel.L4,
            new[] { CrisisTag.BIO, CrisisTag.SYS },
            TierPersonnelPlan.Uniform(4),
            TierPersonnelPlan.Uniform(2),
            isEnabled: true,
            priority: 10,
            weight: 1d,
            requiresUndergroundFacility: false);

        AssertSequence(new[] { CrisisTag.BIO, CrisisTag.SYS }, definition.RequiredCrisisTags, "多危机标签必须完整保留，后续资格判断才可以执行 AND");
        AssertEqual(EventResponseLevel.L4, definition.RequiredResponseLevel, "事件必须保留 D-LRC 响应等级");
    }

    private static void DirectorDefinitionExposesTierPersonnelPlan()
    {
        EventDefinition definition = new EventDefinition(
            "test-tier-plan",
            "Test Tier Plan",
            EventCategory.Support,
            EventSource.Foundation,
            EventResponseLevel.L2,
            Array.Empty<CrisisTag>(),
            new TierPersonnelPlan(2, 3, 4, 5, 6),
            new TierPersonnelPlan(1, 1, 2, 2, 3),
            isEnabled: true,
            priority: 1,
            weight: 1d,
            requiresUndergroundFacility: false);

        AssertEqual(6, definition.GetTargetPersonnel(PopulationTier.A), "A 档 target 必须可读");
        AssertEqual(1, definition.GetMinimumPersonnel(PopulationTier.D), "D 档 minimum 必须可读");
        AssertTrue(definition.GetTargetPersonnel(PopulationTier.C) >= definition.GetMinimumPersonnel(PopulationTier.C), "每档 target 不得低于 minimum");
    }

    private static void DirectorContextPreservesOfficialFacts()
    {
        DirectorPersonnelFacts personnel = new DirectorPersonnelFacts(6, 4, 2, 8, 1, 12);
        DirectorContext context = new DirectorContext(
            roundId: 77,
            timestamp: Utc(6, 31),
            populationTier: PopulationTier.D,
            dlrcResult: null,
            crisisAssessment: null,
            facilityDisorder: null,
            currentWave: null,
            lastMajorWave: null,
            previousMajorWave: null,
            personnel: personnel,
            facilityState: FacilityState.Lockdown,
            hasO4Selector: true);

        AssertEqual(77L, context.RoundId, "DirectorContext 必须保留 RoundId");
        AssertEqual(PopulationTier.D, context.PopulationTier, "DirectorContext 必须保留锁定人口档位");
        AssertEqual(6, context.Personnel.FoundationAvailable, "DirectorContext 必须保留 Foundation 人员事实");
        AssertEqual(FacilityState.Lockdown, context.FacilityState, "DirectorContext 必须保留 FacilityState");
        AssertTrue(context.HasO4Selector, "DirectorContext 必须保留 O4 边界能力");
    }

    private static void DirectorConfigUsesSafeProvisionalDefaults()
    {
        EventDirectorConfig config = new EventDirectorConfig();

        AssertTrue(!config.Enabled, "Module 05 默认不得自动启动尚未存在的生产事件");
        AssertEqual(SecondSlotWithoutSuccessfulFirstEventPolicy.Skip, config.SecondSlotFailurePolicy, "第二槽位默认必须 SKIP");
        AssertEqual(60, config.SecondSlotDelaySeconds, "第二槽位临时默认延迟必须是 60 秒");
        AssertTrue(config.FoundationWeight > 0d && config.ChaosWeight > 0d && config.GoiWeight > 0d, "来源仲裁临时权重必须是正数");
    }

    private static void DirectorRegistryRejectsDuplicateAndSorts()
    {
        EventRegistry registry = new EventRegistry();
        EventDefinition high = CreateDirectorDefinition("z-test", EventCategory.Support, EventSource.Foundation, EventResponseLevel.L2, 2);
        EventDefinition low = CreateDirectorDefinition("a-test", EventCategory.NonSupport, EventSource.Internal, EventResponseLevel.L1, 1);

        AssertTrue(registry.Register(high), "首次注册必须成功");
        AssertTrue(registry.Register(low), "不同 ID 注册必须成功");
        AssertTrue(!registry.Register(high), "重复 EventId 必须被拒绝");
        AssertSequence(new[] { "a-test", "z-test" }, registry.All.Select(definition => definition.EventId).ToArray(), "注册表输出必须按 EventId 确定排序");
    }

    private static void DirectorFakeDefinitionsAreDisabledAndComplete()
    {
        IReadOnlyList<EventDefinition> definitions = TestEventDefinitions.CreateDefaults();

        AssertTrue(definitions.Count >= 8, "Fake Definitions 必须覆盖专业 BIO、Foundation、Chaos、GOI 与 NON_SUPPORT");
        AssertTrue(definitions.All(definition => !definition.IsEnabled), "Phase 1 Fake Definitions 默认必须关闭");
        AssertTrue(definitions.Any(definition => definition.Source == EventSource.ProfessionalCrisisResponse && definition.RequiredResponseLevel == EventResponseLevel.L3 && definition.RequiredCrisisTags.Contains(CrisisTag.BIO)), "必须存在 BIO L3 专业响应定义");
        AssertTrue(definitions.Any(definition => definition.Category == EventCategory.NonSupport), "必须存在 NON_SUPPORT 测试定义");
        AssertEqual(definitions.Count, definitions.Select(definition => definition.EventId).Distinct(StringComparer.Ordinal).Count(), "Fake Definitions 的 EventId 必须唯一");
    }

    private static void VariantRegistrationFailureRollsBack()
    {
        bool ownedResource = false;
        bool rolledBack = false;
        bool assigned = EmergencyEvents.RoleVariants.AssignmentTransaction.Register(
            () => { ownedResource = true; throw new InvalidOperationException("injected"); },
            _ => { ownedResource = false; rolledBack = true; });
        AssertTrue(!assigned && rolledBack && !ownedResource, "注册失败必须回滚并返回失败");
    }

    private static void O4IdentityIsBoundToConnection()
    {
        var identities = new O4ConnectionIdentities(128);
        object first = new object();
        object replacement = new object();
        string? original = identities.GetOrAssign(first, 7);
        AssertEqual(original, identities.GetOrAssign(first, 7), "同一连接编号稳定");
        AssertTrue(original != identities.GetOrAssign(replacement, 7), "相同数值 ID 的新连接不得继承身份");
        identities.Remove(first, 7);
        AssertTrue(original != identities.GetOrAssign(new object(), 7), "断线后身份不得复用");
        identities.Clear();
        AssertEqual("O4-01", identities.GetOrAssign(new object(), 7), "新回合重置编号");
    }

    private static void DirectorRequiresLatestContext()
    {
        var director = CreateDirectorForLifecycle(CreateDirectorDefinition("context-required", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L0, 1));
        var cycle = SelectDirectorCycle(director, 993, Utc(10, 0));
        AdvanceDirectorToPrepared(director);
        AssertTrue(!director.Advance(EventLifecycleState.Started, true, Utc(10, 1)), "直接推进 Started 必须拒绝");
        var snapshot = CreateSnapshot(roundId: 993, timestamp: Utc(10, 1));
        var context = CreateDirectorContext(CreateCrisisResult(snapshot, 3, FoundationStrength.STRONG), null);
        AssertTrue(director.TryStart(context, Utc(10, 1)), "最新上下文允许启动");
        AssertTrue(!director.Commit(cycle.SelectedSupport!, DirectorSlot.Support, Utc(10, 2)), "普通事件缺少最新上下文不得提交");
        var destroyed = CreateDirectorContext(CreateCrisisResult(snapshot, 3, FoundationStrength.STRONG), null, chaosAvailable: 0);
        AssertTrue(!director.Commit(cycle.SelectedSupport!, DirectorSlot.Support, Utc(10, 3), destroyed), "可用人员不足后不得提交");
    }

    private static void DirectorInvalidEvaluationInvalidatesContext()
    {
        var director = CreateDirectorForLifecycle(CreateDirectorDefinition("stale-context", EventCategory.NonSupport, EventSource.Internal, EventResponseLevel.L0, 1));
        var runtime = new EventDirectorRuntimeManager(director, 1);
        var snapshot = CreateSnapshot(roundId: 992, timestamp: Utc(10, 0));
        var result = CreateCrisisResult(snapshot, 0, FoundationStrength.STRONG);
        var personnel = new DirectorPersonnelFacts(0, 0, 0, 4, 0, 20);
        runtime.StartRound(992, PopulationTier.E);
        runtime.HandleEvaluation(new DlrcEvaluationCompletedEvent(10, DlrcEvaluationTrigger.PERIODIC, snapshot, result), new CrisisAssessment(10, DlrcEvaluationTrigger.PERIODIC, snapshot, result, Array.Empty<CrisisDetectionResult>()), null, Array.Empty<MajorWaveRecord>(), personnel, FacilityState.Normal, false);
        AssertTrue(runtime.LastContext is not null, "有效评估建立上下文");
        runtime.HandleEvaluation(new DlrcEvaluationCompletedEvent(11, DlrcEvaluationTrigger.PERIODIC, snapshot, result), new CrisisAssessment(10, DlrcEvaluationTrigger.PERIODIC, snapshot, result, Array.Empty<CrisisDetectionResult>()), null, Array.Empty<MajorWaveRecord>(), personnel, FacilityState.Normal, false);
        AssertTrue(runtime.LastContext is null, "新的无效评估必须撤销旧上下文");
        runtime.HandleEvaluation(new DlrcEvaluationCompletedEvent(10, DlrcEvaluationTrigger.PERIODIC, snapshot, result), new CrisisAssessment(10, DlrcEvaluationTrigger.PERIODIC, snapshot, result, Array.Empty<CrisisDetectionResult>()), null, Array.Empty<MajorWaveRecord>(), personnel, FacilityState.Normal, false);
        AssertTrue(!runtime.TryCreateExplicitCycle(), "迟到的旧评估不得恢复失效上下文");
        var newerSnapshot = CreateSnapshot(roundId: 992, timestamp: Utc(10, 2));
        var newerResult = CreateCrisisResult(newerSnapshot, 0, FoundationStrength.STRONG);
        runtime.HandleEvaluation(new DlrcEvaluationCompletedEvent(12, DlrcEvaluationTrigger.PERIODIC, newerSnapshot, newerResult), new CrisisAssessment(12, DlrcEvaluationTrigger.PERIODIC, newerSnapshot, newerResult, Array.Empty<CrisisDetectionResult>()), null, Array.Empty<MajorWaveRecord>(), personnel, FacilityState.Normal, false);
        AssertTrue(runtime.LastContext is not null && runtime.LastContext.Timestamp == newerSnapshot.Timestamp, "更新有效评估恢复上下文");
        runtime.HandleEvaluation(new DlrcEvaluationCompletedEvent(13, DlrcEvaluationTrigger.PERIODIC, snapshot, result), new CrisisAssessment(13, DlrcEvaluationTrigger.PERIODIC, snapshot, result, Array.Empty<CrisisDetectionResult>()), null, Array.Empty<MajorWaveRecord>(), personnel, FacilityState.Normal, false);
        AssertTrue(runtime.LastContext is not null && runtime.LastContext.Timestamp == newerSnapshot.Timestamp, "时间倒退不得覆盖有效上下文");
    }

    private static void DirectorRejectsWrongSlotCommit()
    {
        EventDefinition support = CreateDirectorDefinition("slot-first", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L0, 10);
        EventDefinition nonSupport = CreateDirectorDefinition("slot-second", EventCategory.NonSupport, EventSource.Internal, EventResponseLevel.L0, 10);
        EventDirector director = CreateDirectorForLifecycle(new[] { support, nonSupport });
        DirectorCycle cycle = SelectDirectorCycle(director, 990, Utc(20, 0));
        AdvanceDirectorToPrepared(director);
        StartDirectorForTest(director, Utc(20, 1));
        AssertTrue(!director.Commit(cycle.SelectedNonSupport!, DirectorSlot.NonSupport, Utc(20, 2), DirectorTestContext(director)), "第一槽位启动后不得提交第二槽位");
        AssertEqual(EventLifecycleState.Started, cycle.State, "错误提交不得改变状态");
    }

    private static void DirectorAllowsFreshPersonnel()
    {
        var director = CreateDirectorForLifecycle(CreateDirectorDefinition("runtime-fresh", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L0, 1));
        var runtime = new EventDirectorRuntimeManager(director, 1);
        var snapshot = CreateSnapshot(roundId: 80113, timestamp: Utc(10, 0));
        var result = CreateCrisisResult(snapshot, 0, FoundationStrength.STRONG);
        var assessment = new CrisisAssessment(1, DlrcEvaluationTrigger.PERIODIC, snapshot, result, Array.Empty<CrisisDetectionResult>());
        runtime.StartRound(80113, PopulationTier.E);
        runtime.HandleEvaluation(new DlrcEvaluationCompletedEvent(1, DlrcEvaluationTrigger.PERIODIC, snapshot, result), assessment, null, Array.Empty<MajorWaveRecord>(), new DirectorPersonnelFacts(0, 4, 0, 4, 0, 20), FacilityState.Normal, false);
        AssertTrue(runtime.TryCreateExplicitCycle(), "创建周期");
        AdvanceDirectorToPrepared(director);
        var fresh = CreateDirectorContext(result, assessment, chaosAvailable: 0);
        AssertTrue(!director.TryStart(fresh, Utc(10, 1)), "当前人员不足必须触发资格回滚");
        AssertTrue(!director.IsBusy, "同一官方评估的新动态事实必须被处理");
    }

    private static void DirectorCompletionAfterCommit()
    {
        var director = CreateDirectorForLifecycle(CreateDirectorDefinition("completion-time", EventCategory.NonSupport, EventSource.Internal, EventResponseLevel.L0, 1));
        var snapshot = CreateSnapshot(roundId: 80116, timestamp: Utc(10, 0));
        var context = CreateDirectorContext(CreateCrisisResult(snapshot, 0, FoundationStrength.STRONG), null);
        var cycle = director.SelectCycle(context)!;
        AdvanceDirectorToPrepared(director);
        AssertTrue(director.TryStart(context, context.Timestamp), "启动");
        AssertTrue(director.Commit(cycle.SelectedNonSupport!, DirectorSlot.NonSupport, context.Timestamp.AddSeconds(5), context), "提交");
        AssertTrue(!director.Advance(EventLifecycleState.Completed, true, context.Timestamp.AddSeconds(4)), "完成不得早于提交");
        AssertTrue(director.Advance(EventLifecycleState.Completed, true, context.Timestamp.AddSeconds(5)), "提交后允许完成");
    }

    private static void DirectorSecondSlotAfterCommit()
    {
        var support = CreateDirectorDefinition("commit-time-a", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L0, 1);
        var second = CreateDirectorDefinition("commit-time-b", EventCategory.NonSupport, EventSource.Internal, EventResponseLevel.L0, 1);
        var director = CreateDirectorForLifecycle(new[] { support, second });
        var snapshot = CreateSnapshot(roundId: 80115, timestamp: Utc(10, 0));
        var context = CreateDirectorContext(CreateCrisisResult(snapshot, 3, FoundationStrength.STRONG), null);
        var cycle = director.SelectCycle(context)!;
        AdvanceDirectorToPrepared(director);
        AssertTrue(director.TryStart(context, context.Timestamp), "首槽启动");
        AssertTrue(director.Commit(cycle.SelectedSupport!, DirectorSlot.Support, context.Timestamp.AddSeconds(300), context), "首槽延迟提交");
        AssertTrue(!director.TryBeginSecondSlot(context.Timestamp.AddSeconds(120)), "第二槽不得早于首槽提交");
        AssertTrue(director.TryBeginSecondSlot(context.Timestamp.AddSeconds(300)), "提交后可以开始第二槽");
    }

    private static void DirectorRejectsBackdatedSecondSlot()
    {
        var support = CreateDirectorDefinition("time-a", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L0, 1);
        var second = CreateDirectorDefinition("time-b", EventCategory.NonSupport, EventSource.Internal, EventResponseLevel.L0, 1);
        var director = CreateDirectorForLifecycle(new[] { support, second });
        var snapshot = CreateSnapshot(roundId: 80114, timestamp: Utc(10, 0));
        var context = CreateDirectorContext(CreateCrisisResult(snapshot, 3, FoundationStrength.STRONG), null);
        var cycle = director.SelectCycle(context)!;
        AdvanceDirectorToPrepared(director);
        AssertTrue(director.TryStart(context, context.Timestamp), "首槽启动");
        AssertTrue(director.Commit(cycle.SelectedSupport!, DirectorSlot.Support, context.Timestamp, context), "首槽提交");
        AssertTrue(director.TryBeginSecondSlot(context.Timestamp.AddSeconds(600)), "第二槽进入选择");
        AdvanceDirectorToPrepared(director);
        AssertTrue(!director.TryStart(context, context.Timestamp.AddSeconds(120)), "不得早于第二槽实际选择时刻");
    }

    private static void DirectorNewRoundResetsState()
    {
        var director = CreateDirectorForLifecycle(CreateDirectorDefinition("round-reset", EventCategory.NonSupport, EventSource.Internal, EventResponseLevel.L0, 1));
        var runtime = new EventDirectorRuntimeManager(director, 1);
        runtime.StartRound(80110, PopulationTier.E);
        var snapshot = CreateSnapshot(roundId: 80110, timestamp: Utc(10, 0));
        AssertTrue(director.SelectCycle(CreateDirectorContext(CreateCrisisResult(snapshot, 0, FoundationStrength.STRONG), null)) is not null, "首回合周期");
        runtime.StartRound(80111, PopulationTier.E);
        AssertTrue(!director.IsBusy && director.CurrentCycle is null, "新回合清理旧周期");
    }

    private static void DirectorRejectsBackdatedExecution()
    {
        var director = CreateDirectorForLifecycle(CreateDirectorDefinition("backdated", EventCategory.NonSupport, EventSource.Internal, EventResponseLevel.L0, 1));
        var snapshot = CreateSnapshot(roundId: 80112, timestamp: Utc(10, 1));
        var context = CreateDirectorContext(CreateCrisisResult(snapshot, 0, FoundationStrength.STRONG), null);
        var cycle = director.SelectCycle(context)!;
        AdvanceDirectorToPrepared(director);
        AssertTrue(!director.TryStart(context, Utc(10, 0)), "启动时间不得早于评估");
        AssertTrue(director.TryStart(context, Utc(10, 1)), "相同时刻可启动");
        AssertTrue(!director.Commit(cycle.SelectedNonSupport!, DirectorSlot.NonSupport, Utc(10, 0), context), "提交时间不得早于启动");
    }

    private static void DirectorRejectsRuntimeStaleContext()
    {
        var director = CreateDirectorForLifecycle(CreateDirectorDefinition("runtime-stale", EventCategory.NonSupport, EventSource.Internal, EventResponseLevel.L0, 1));
        var runtime = new EventDirectorRuntimeManager(director, 1);
        var snapshot = CreateSnapshot(roundId: 80109, timestamp: Utc(10, 0));
        var result = CreateCrisisResult(snapshot, 0, FoundationStrength.STRONG);
        var facts = new DirectorPersonnelFacts(0, 0, 0, 4, 0, 20);
        runtime.StartRound(80109, PopulationTier.E);
        runtime.HandleEvaluation(new DlrcEvaluationCompletedEvent(1, DlrcEvaluationTrigger.PERIODIC, snapshot, result), new CrisisAssessment(1, DlrcEvaluationTrigger.PERIODIC, snapshot, result, Array.Empty<CrisisDetectionResult>()), null, Array.Empty<MajorWaveRecord>(), facts, FacilityState.Normal, false);
        DirectorContext old = runtime.LastContext!;
        AssertTrue(runtime.TryCreateExplicitCycle(), "创建周期");
        AdvanceDirectorToPrepared(director);
        AssertTrue(director.TryStart(old, Utc(10, 0)), "首个有效上下文可启动");
        var cycle = director.CurrentCycle!;
        var later = CreateSnapshot(roundId: 80109, timestamp: Utc(10, 1));
        var newResult = CreateCrisisResult(later, 0, FoundationStrength.STRONG);
        runtime.HandleEvaluation(new DlrcEvaluationCompletedEvent(2, DlrcEvaluationTrigger.PERIODIC, later, newResult), new CrisisAssessment(2, DlrcEvaluationTrigger.PERIODIC, later, newResult, Array.Empty<CrisisDetectionResult>()), null, Array.Empty<MajorWaveRecord>(), facts, FacilityState.Normal, false);
        AssertTrue(!director.Commit(cycle.SelectedNonSupport!, DirectorSlot.NonSupport, Utc(10, 2), old), "新评估后旧上下文不得提交");
    }

    private static void DirectorRejectsOlderContext()
    {
        var director = CreateDirectorForLifecycle(CreateDirectorDefinition("context-order", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L0, 1));
        var first = CreateSnapshot(roundId: 80106, timestamp: Utc(10, 0));
        var next = CreateSnapshot(roundId: 80106, timestamp: Utc(10, 1));
        var oldContext = CreateDirectorContext(CreateCrisisResult(first, 3, FoundationStrength.STRONG), null);
        var newContext = CreateDirectorContext(CreateCrisisResult(next, 3, FoundationStrength.STRONG), null);
        var cycle = director.SelectCycle(oldContext)!;
        AdvanceDirectorToPrepared(director);
        AssertTrue(director.TryStart(newContext, Utc(10, 1)), "新评估启动");
        AssertTrue(!director.Commit(cycle.SelectedSupport!, DirectorSlot.Support, Utc(10, 2), oldContext), "不得用更早快照提交");
    }

    private static void DirectorRejectsMismatchedAssessment()
    {
        var snapshot = CreateSnapshot(roundId: 80103, timestamp: Utc(10, 0));
        var result = CreateCrisisResult(snapshot, 4, FoundationStrength.STRONG);
        var other = CreateSnapshot(roundId: 80104, timestamp: Utc(10, 0));
        var assessment = CreateDirectorAssessment(other, CreateCrisisResult(other, 4, FoundationStrength.STRONG), CrisisTag.BIO);
        var definition = CreateDirectorDefinitionWithCrisis("cross-round", EventResponseLevel.L3, new[] { CrisisTag.BIO }, EventSource.ProfessionalCrisisResponse);
        var director = CreateDirectorForLifecycle(definition);
        AssertTrue(director.SelectCycle(CreateDirectorContext(result, assessment)) is null, "错轮评估必须拒绝");
    }

    private static void DirectorWrongSlotPreservesCycle()
    {
        var support = CreateDirectorDefinition("slot-a", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L0, 1);
        var second = CreateDirectorDefinition("slot-b", EventCategory.NonSupport, EventSource.Internal, EventResponseLevel.L0, 1);
        var director = CreateDirectorForLifecycle(new[] { support, second });
        var snapshot = CreateSnapshot(roundId: 80105, timestamp: Utc(10, 0));
        var result = CreateCrisisResult(snapshot, 3, FoundationStrength.STRONG);
        var valid = CreateDirectorContext(result, null);
        var cycle = director.SelectCycle(valid)!;
        AdvanceDirectorToPrepared(director);
        AssertTrue(director.TryStart(valid, Utc(10, 0)), "首槽启动");
        var invalid = CreateDirectorContext(result, null, chaosAvailable: 0);
        AssertTrue(!director.Commit(cycle.SelectedNonSupport!, DirectorSlot.NonSupport, Utc(10, 1), invalid), "错槽拒绝");
        AssertTrue(director.CurrentCycle == cycle && cycle.State == EventLifecycleState.Started, "错槽不得终止当前周期");
    }

    private static void O4IdentityCapacityRecovers()
    {
        var identities = new O4ConnectionIdentities(2);
        object first = new object(), second = new object(), third = new object();
        string? oldId = identities.GetOrAssign(first, 1);
        AssertTrue(identities.GetOrAssign(second, 2) is not null, "并发身份可分配");
        identities.Remove(first, 1);
        string? next = identities.GetOrAssign(third, 1);
        AssertTrue(next is not null && next != oldId, "断线释放并发容量但不复用投票身份");
    }

    private static void DirectorEpisodeAcrossCycles()
    {
        var definition = CreateDirectorDefinitionWithCrisis("bio-across-cycles", EventResponseLevel.L3, new[] { CrisisTag.BIO }, EventSource.ProfessionalCrisisResponse);
        var director = CreateDirectorForLifecycle(definition);
        DirectorContext Context(int seconds, long evaluation, long episode)
        {
            var snapshot = CreateSnapshot(roundId: 80108, timestamp: Utc(10, 0).AddSeconds(seconds));
            var result = CreateCrisisResult(snapshot, 3, FoundationStrength.STRONG);
            var assessment = new CrisisAssessment(evaluation, DlrcEvaluationTrigger.PERIODIC, snapshot, result,
                new[] { new CrisisDetectionResult(CrisisTag.BIO, true, "test") }, new Dictionary<CrisisTag, long> { [CrisisTag.BIO] = episode });
            return CreateDirectorContext(result, assessment);
        }
        var first = Context(0, 1, 1);
        var cycle = director.SelectCycle(first)!;
        AdvanceDirectorToPrepared(director);
        AssertTrue(director.TryStart(first, first.Timestamp), "首 Episode 启动");
        AssertTrue(director.Commit(cycle.SelectedSupport!, DirectorSlot.Support, first.Timestamp, first), "首 Episode 提交");
        AssertTrue(director.Advance(EventLifecycleState.Completed, true, first.Timestamp), "首周期结束");
        var next = Context(120, 3, 2);
        AssertTrue(director.SelectCycle(next) is not null, "未观察到解除仍必须允许新 Episode");
    }

    private static void DirectorEpisodeRejectsInvalidData()
    {
        var snapshot = CreateSnapshot(roundId: 80107);
        var result = CreateCrisisResult(snapshot, 4, FoundationStrength.STRONG);
        CrisisAssessment Make(long eval, long? id) => new CrisisAssessment(eval, DlrcEvaluationTrigger.PERIODIC, snapshot, result,
            new[] { new CrisisDetectionResult(CrisisTag.BIO, true, "test") },
            id.HasValue ? new Dictionary<CrisisTag, long> { [CrisisTag.BIO] = id.Value } : null);
        var tracker = new ProfessionalResponseTracker();
        tracker.Observe(Make(1, null));
        AssertTrue(!tracker.CanConsume(CrisisTag.BIO, EventResponseLevel.L3), "缺失 ID 必须拒绝");
        tracker.Observe(Make(2, 0));
        AssertTrue(!tracker.CanConsume(CrisisTag.BIO, EventResponseLevel.L3), "非正 ID 必须拒绝");
        tracker.Observe(Make(3, 8));
        AssertTrue(tracker.Consume(CrisisTag.BIO, EventResponseLevel.L3, "a"), "有效 ID 可消费");
        tracker.Observe(Make(4, 9));
        tracker.Observe(Make(3, 8));
        AssertTrue(tracker.CanConsume(CrisisTag.BIO, EventResponseLevel.L3), "迟到旧评估不得覆盖当前 Episode");
        tracker.Observe(Make(5, 8));
        AssertTrue(!tracker.CanConsume(CrisisTag.BIO, EventResponseLevel.L3), "Episode ID 倒退时必须拒绝");
    }

    private static void DirectorUsesOfficialEpisodes()
    {
        var snapshot = CreateSnapshot(roundId: 80101);
        var result = CreateCrisisResult(snapshot, 4, FoundationStrength.STRONG);
        CrisisAssessment Assessment(long bio, long sys) => new CrisisAssessment(1, DlrcEvaluationTrigger.PERIODIC, snapshot, result,
            new[] { new CrisisDetectionResult(CrisisTag.BIO, true, "test"), new CrisisDetectionResult(CrisisTag.SYS, true, "test") },
            new Dictionary<CrisisTag, long> { [CrisisTag.BIO] = bio, [CrisisTag.SYS] = sys });
        var tracker = new ProfessionalResponseTracker();
        tracker.Observe(Assessment(10, 20));
        AssertTrue(tracker.Consume(CrisisTag.BIO, EventResponseLevel.L3, "cycle"), "首次消费成功");
        AssertTrue(tracker.Consume(CrisisTag.SYS, EventResponseLevel.L3, "cycle"), "另一标签独立消费");
        AssertTrue(!tracker.Observe(Assessment(11, 20)), "同一评估 ID 不得更换 Episode");
        CrisisAssessment newer = new CrisisAssessment(2, DlrcEvaluationTrigger.PERIODIC, snapshot, result,
            new[] { new CrisisDetectionResult(CrisisTag.BIO, true, "test"), new CrisisDetectionResult(CrisisTag.SYS, true, "test") },
            new Dictionary<CrisisTag, long> { [CrisisTag.BIO] = 11, [CrisisTag.SYS] = 20 });
        tracker.Observe(newer);
        AssertTrue(tracker.CanConsume(CrisisTag.BIO, EventResponseLevel.L3), "官方 ID 变化必须开启新 Episode");
        AssertTrue(!tracker.CanConsume(CrisisTag.SYS, EventResponseLevel.L3), "其他标签的同一 Episode 仍被去重");
        AssertTrue(tracker.Consume(CrisisTag.BIO, EventResponseLevel.L3, "cycle-2"), "新 Episode 可消费");
        AssertTrue(!tracker.CanConsume(CrisisTag.BIO, EventResponseLevel.L3) && tracker.CanConsume(CrisisTag.BIO, EventResponseLevel.L4), "同等级去重但不同等级独立");
        tracker.Reset(); tracker.Observe(Assessment(10, 20));
        AssertTrue(tracker.CanConsume(CrisisTag.BIO, EventResponseLevel.L3), "跨回合重置消费");
    }

    private static void DirectorInvalidSecondDoesNotAbortFirst()
    {
        var support = CreateDirectorDefinition("valid-support", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L0, 10);
        var second = new EventDefinition("fragile-second", "fragile-second", EventCategory.NonSupport, EventSource.Internal, EventResponseLevel.L0,
            Array.Empty<CrisisTag>(), TierPersonnelPlan.Uniform(4), TierPersonnelPlan.Uniform(1), isEnabled: true, priority: 10, weight: 1d, requiresUndergroundFacility: true);
        var director = CreateDirectorForLifecycle(new[] { support, second });
        var snapshot = CreateSnapshot(roundId: 80102, timestamp: Utc(10, 0));
        var result = CreateCrisisResult(snapshot, 3, FoundationStrength.STRONG);
        var valid = CreateDirectorContext(result, null);
        var destroyed = CreateDirectorContext(result, null, facilityState: FacilityState.Destroyed);
        var cycle = director.SelectCycle(valid)!;
        AdvanceDirectorToPrepared(director);
        AssertTrue(director.TryStart(destroyed, Utc(10, 1)), "第二槽位失效不能阻止首槽启动");
        AssertTrue(director.Commit(cycle.SelectedSupport!, DirectorSlot.Support, Utc(10, 2), destroyed), "第二槽位失效不能阻止首槽提交");
        AssertTrue(!director.TryBeginSecondSlot(Utc(10, 2)), "全局冷却期间不可开始第二槽位");
        AssertTrue(director.TryBeginSecondSlot(Utc(10, 1).AddSeconds(120)), "冷却到期后第二槽位进入选择");
        AdvanceDirectorToPrepared(director);
        AssertTrue(!director.TryStart(destroyed, Utc(10, 1).AddSeconds(120)), "第二槽位实际开始前必须独立拒绝失效候选");
        AssertTrue(!director.IsBusy && cycle.State == EventLifecycleState.RolledBack, "第二槽位失效必须释放周期");
    }

    private static void DirectorProfessionalResponseTracksEpisodes()
    {
        RoundSnapshot snapshot = CreateSnapshot(roundId: 501);
        ProfessionalResponseTracker tracker = new ProfessionalResponseTracker();
        tracker.Observe(CreateDirectorAssessment(snapshot, CreateCrisisResult(snapshot, 4, FoundationStrength.STRONG), CrisisTag.BIO));

        AssertTrue(tracker.CanConsume(CrisisTag.BIO, EventResponseLevel.L3), "新 BIO Episode 的 L3 必须可消费");
        AssertTrue(tracker.Consume(CrisisTag.BIO, EventResponseLevel.L3, "cycle-1"), "成功提交后必须消费 L3");
        AssertTrue(!tracker.CanConsume(CrisisTag.BIO, EventResponseLevel.L3), "同一 Episode 同一响应等级不得重复消费");

        tracker.Observe(CreateDirectorAssessment(snapshot, CreateCrisisResult(snapshot, 4, FoundationStrength.STRONG), CrisisTag.BIO));
        AssertTrue(tracker.CanConsume(CrisisTag.BIO, EventResponseLevel.L4), "同一 Episode 的升级 L4 必须独立可消费");
    }

    private static void DirectorProfessionalResponseStartsNewEpisodeAfterResolve()
    {
        RoundSnapshot snapshot = CreateSnapshot(roundId: 502);
        ProfessionalResponseTracker tracker = new ProfessionalResponseTracker();
        tracker.Observe(CreateDirectorAssessment(snapshot, CreateCrisisResult(snapshot, 3, FoundationStrength.STRONG), CrisisTag.BIO));
        AssertTrue(tracker.Consume(CrisisTag.BIO, EventResponseLevel.L3, "cycle-1"), "首个 Episode 必须可消费");

        tracker.Observe(CreateDirectorAssessment(snapshot, CreateCrisisResult(snapshot, 1, FoundationStrength.STRONG)));
        tracker.Observe(new CrisisAssessment(503, DlrcEvaluationTrigger.PERIODIC, snapshot, CreateCrisisResult(snapshot, 3, FoundationStrength.STRONG), new[] { new CrisisDetectionResult(CrisisTag.BIO, true, "test") }, new Dictionary<CrisisTag, long> { [CrisisTag.BIO] = 99 }));

        AssertTrue(tracker.CanConsume(CrisisTag.BIO, EventResponseLevel.L3), "完全解除后再次激活必须建立新 Episode");
        AssertTrue(tracker.EpisodeId >= 2, "新 Episode 必须具有新的序号");
    }

    private static void DirectorEligibilityUsesActiveCrisisAndResponseLevel()
    {
        RoundSnapshot snapshot = CreateSnapshot(roundId: 503);
        DlrcEvaluationResult result = CreateCrisisResult(snapshot, 5, FoundationStrength.STRONG);
        CrisisAssessment assessment = CreateDirectorAssessment(snapshot, result, CrisisTag.BIO);
        DirectorContext context = CreateDirectorContext(result, assessment, foundationAvailable: 6);
        ProfessionalResponseTracker tracker = new ProfessionalResponseTracker();
        tracker.Observe(assessment);

        EventCandidate candidate = new EventEligibilityService().Evaluate(
            context,
            CreateDirectorDefinitionWithCrisis("bio-l4", EventResponseLevel.L4, new[] { CrisisTag.BIO }, EventSource.ProfessionalCrisisResponse),
            tracker);

        AssertTrue(candidate.IsLegal, "专业响应资格应由 D-LRC 响应等级和 Active Crisis Tag 决定");
    }

    private static void DirectorEligibilityRequiresAllCrisisTags()
    {
        RoundSnapshot snapshot = CreateSnapshot(roundId: 504);
        DlrcEvaluationResult result = CreateCrisisResult(snapshot, 5, FoundationStrength.STRONG);
        CrisisAssessment assessment = CreateDirectorAssessment(snapshot, result, CrisisTag.BIO);
        DirectorContext context = CreateDirectorContext(result, assessment, foundationAvailable: 6);
        ProfessionalResponseTracker tracker = new ProfessionalResponseTracker();
        tracker.Observe(assessment);

        EventCandidate candidate = new EventEligibilityService().Evaluate(
            context,
            CreateDirectorDefinitionWithCrisis("bio-sys", EventResponseLevel.L3, new[] { CrisisTag.BIO, CrisisTag.SYS }, EventSource.ProfessionalCrisisResponse),
            tracker);

        AssertTrue(!candidate.IsLegal, "BIO+SYS 事件缺少 SYS 时必须拒绝，而不是按 OR 通过");
    }

    private static void DirectorEligibilityScalesPersonnelWithoutExpansion()
    {
        RoundSnapshot snapshot = CreateSnapshot(roundId: 505);
        DlrcEvaluationResult result = CreateCrisisResult(snapshot, 3, FoundationStrength.STRONG);
        DirectorContext context = CreateDirectorContext(result, null, foundationAvailable: 3);
        EventDefinition definition = new EventDefinition(
            "foundation-scale",
            "Foundation Scale",
            EventCategory.Support,
            EventSource.Foundation,
            EventResponseLevel.L2,
            Array.Empty<CrisisTag>(),
            TierPersonnelPlan.Uniform(6),
            TierPersonnelPlan.Uniform(2),
            isEnabled: true,
            priority: 1,
            weight: 1d,
            requiresUndergroundFacility: false);

        EventCandidate candidate = new EventEligibilityService().Evaluate(context, definition, new ProfessionalResponseTracker());

        AssertTrue(candidate.IsLegal, "最低人数满足时事件必须合法");
        AssertEqual(3, candidate.PlannedPersonnel, "可用人数不足 target 时只能缩减到可用人数");
        AssertTrue(candidate.PlannedPersonnel <= candidate.RequestedPersonnel, "Director 不得扩充原生可用名单");
    }

    private static void DirectorEligibilityFiltersDestroyedFacility()
    {
        RoundSnapshot snapshot = CreateSnapshot(roundId: 506);
        DlrcEvaluationResult result = CreateCrisisResult(snapshot, 3, FoundationStrength.STRONG);
        DirectorContext context = CreateDirectorContext(result, null, facilityState: FacilityState.Destroyed, foundationAvailable: 6);
        EventDefinition definition = CreateDirectorDefinitionWithCrisis("underground", EventResponseLevel.L2, Array.Empty<CrisisTag>(), EventSource.Foundation, requiresUndergroundFacility: true);

        EventCandidate candidate = new EventEligibilityService().Evaluate(context, definition, new ProfessionalResponseTracker());

        AssertTrue(!candidate.IsLegal, "DESTROYED 设施不得选择要求地下设施的事件");
    }

    private static void DirectorEligibilityDoesNotRequireImplicitGoiCrisis()
    {
        RoundSnapshot snapshot = CreateSnapshot(roundId: 507);
        DlrcEvaluationResult result = CreateCrisisResult(snapshot, 3, FoundationStrength.STRONG);
        DirectorContext context = CreateDirectorContext(result, null, goiAvailable: 3);
        EventDefinition definition = CreateDirectorDefinitionWithCrisis("goi-normal", EventResponseLevel.L2, Array.Empty<CrisisTag>(), EventSource.Goi);

        EventCandidate candidate = new EventEligibilityService().Evaluate(context, definition, new ProfessionalResponseTracker());

        AssertTrue(candidate.IsLegal, "定义未声明 GOI 危机时，GOI 危机不得成为隐含前置条件");
    }

    private static void DirectorProfessionalCandidateHasPriority()
    {
        RoundSnapshot snapshot = CreateSnapshot(roundId: 508);
        DlrcEvaluationResult result = CreateCrisisResult(snapshot, 4, FoundationStrength.STRONG);
        CrisisAssessment assessment = CreateDirectorAssessment(snapshot, result, CrisisTag.BIO);
        DirectorContext context = CreateDirectorContext(result, assessment);
        ProfessionalResponseTracker tracker = new ProfessionalResponseTracker();
        tracker.Observe(assessment);
        EventCandidate professional = new EventEligibilityService().Evaluate(context, CreateDirectorDefinitionWithCrisis("professional", EventResponseLevel.L3, new[] { CrisisTag.BIO }, EventSource.ProfessionalCrisisResponse), tracker);
        EventCandidate ordinary = new EventEligibilityService().Evaluate(context, CreateDirectorDefinition("ordinary", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L2, 1), tracker);

        SelectionDecision? decision = new EventSelectionService(new SupportSourceArbitrator(new EventDirectorConfig())).SelectSupport(context, new[] { professional, ordinary }, tracker);

        AssertTrue(decision is not null && decision.Candidate == professional, "合法专业响应必须先于普通来源仲裁");
    }

    private static void DirectorRejectsInvalidSources()
    {
        var definition = CreateDirectorDefinition("internal-support", EventCategory.Support, EventSource.Internal, EventResponseLevel.L0, 1);
        var context = CreateDirectorContext(CreateCrisisResult(CreateSnapshot(roundId: 991), 0, FoundationStrength.STRONG), null);
        var candidate = new EventEligibilityService().Evaluate(context, definition, new ProfessionalResponseTracker());
        var arbitrator = new SupportSourceArbitrator(new EventDirectorConfig());
        AssertTrue(!arbitrator.GetEligibleSources(context, new[] { candidate }).Contains(EventSource.Internal), "Internal 不得参与普通支援来源仲裁");
        AssertTrue(arbitrator.SelectOrdinarySource(context, new[] { candidate }) is null, "Internal 不得被抽中");
        var registry = new EventRegistry();
        AssertTrue(!registry.Register(definition), "Internal 不得注册为 Support");
        AssertTrue(!registry.Register(CreateDirectorDefinition("invalid-category", (EventCategory)99, EventSource.Internal, EventResponseLevel.L0, 1)), "拒绝非法类别");
        AssertTrue(!registry.Register(CreateDirectorDefinition("invalid-source", EventCategory.Support, (EventSource)99, EventResponseLevel.L0, 1)), "拒绝非法来源");
    }

    private static void DirectorArbitrationRemovesIllegalSource()
    {
        RoundSnapshot snapshot = CreateSnapshot(roundId: 509);
        DlrcEvaluationResult result = CreateCrisisResult(snapshot, 3, FoundationStrength.STRONG);
        DirectorContext context = CreateDirectorContext(result, null, chaosAvailable: 0, foundationAvailable: 4);
        EventEligibilityService eligibility = new EventEligibilityService();
        EventCandidate illegalChaos = eligibility.Evaluate(context, CreateDirectorDefinition("chaos", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L2, 5), new ProfessionalResponseTracker());
        EventCandidate foundation = eligibility.Evaluate(context, CreateDirectorDefinition("foundation", EventCategory.Support, EventSource.Foundation, EventResponseLevel.L2, 1), new ProfessionalResponseTracker());

        IReadOnlyList<EventSource> sources = new SupportSourceArbitrator(new EventDirectorConfig()).GetEligibleSources(context, new[] { illegalChaos, foundation });

        AssertTrue(!sources.Contains(EventSource.Chaos), "没有合法 Chaos 候选时必须移除 Chaos 来源");
        AssertTrue(sources.Contains(EventSource.Foundation), "仍有合法候选的 Foundation 来源必须保留");
    }

    private static void DirectorSingleCandidateSelectsDirectly()
    {
        RoundSnapshot snapshot = CreateSnapshot(roundId: 510);
        DlrcEvaluationResult result = CreateCrisisResult(snapshot, 3, FoundationStrength.STRONG);
        DirectorContext context = CreateDirectorContext(result, null, chaosAvailable: 4);
        EventCandidate candidate = new EventEligibilityService().Evaluate(context, CreateDirectorDefinition("chaos-only", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L2, 1), new ProfessionalResponseTracker());

        SelectionDecision? decision = new EventSelectionService(new SupportSourceArbitrator(new EventDirectorConfig())).SelectSupport(context, new[] { candidate }, new ProfessionalResponseTracker());

        AssertTrue(decision is not null && decision.Candidate == candidate, "单一合法候选必须直接选中");
        AssertTrue(!decision!.O4SelectionRequired, "单一候选不得要求 O4");
    }

    private static void DirectorFoundationSelectionRequiresO4WithFallback()
    {
        RoundSnapshot snapshot = CreateSnapshot(roundId: 511);
        DlrcEvaluationResult result = CreateCrisisResult(snapshot, 3, FoundationStrength.STRONG);
        DirectorContext context = CreateDirectorContext(result, null, foundationAvailable: 6);
        EventEligibilityService eligibility = new EventEligibilityService();
        EventCandidate first = eligibility.Evaluate(context, CreateDirectorDefinition("foundation-a", EventCategory.Support, EventSource.Foundation, EventResponseLevel.L2, 10), new ProfessionalResponseTracker());
        EventCandidate second = eligibility.Evaluate(context, CreateDirectorDefinition("foundation-b", EventCategory.Support, EventSource.Foundation, EventResponseLevel.L2, 5), new ProfessionalResponseTracker());

        SelectionDecision? decision = new EventSelectionService(new SupportSourceArbitrator(new EventDirectorConfig())).SelectSupport(context, new[] { first, second }, new ProfessionalResponseTracker());

        AssertTrue(decision is not null && decision.O4SelectionRequired, "Foundation 多候选必须标记 O4SelectionRequired");
        AssertTrue(!decision!.HasFallback && decision.Candidate == first, "Foundation 多候选必须交给 O4 选择且不得携带自动替代回退");
    }

    private static void DirectorChaosAndGoiSelectAutomatically()
    {
        RoundSnapshot snapshot = CreateSnapshot(roundId: 512);
        DlrcEvaluationResult result = CreateCrisisResult(snapshot, 3, FoundationStrength.STRONG);
        DirectorContext context = CreateDirectorContext(result, null, chaosAvailable: 6, goiAvailable: 6);
        EventEligibilityService eligibility = new EventEligibilityService();
        EventCandidate chaos = eligibility.Evaluate(context, CreateDirectorDefinition("chaos-auto", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L2, 10), new ProfessionalResponseTracker());
        EventCandidate goi = eligibility.Evaluate(context, CreateDirectorDefinition("goi-auto", EventCategory.Support, EventSource.Goi, EventResponseLevel.L2, 1), new ProfessionalResponseTracker());

        SelectionDecision? decision = new EventSelectionService(new SupportSourceArbitrator(new EventDirectorConfig())).SelectSupport(context, new[] { chaos, goi }, new ProfessionalResponseTracker());

        AssertTrue(decision is not null && !decision.O4SelectionRequired && decision.HasFallback, "Chaos/GOI 必须自动选择且保留确定性回退");
    }

    private static void DirectorFdiOnlyInfluencesSupportArbitration()
    {
        RoundSnapshot snapshot = CreateSnapshot(roundId: 513);
        DlrcEvaluationResult result = CreateCrisisResult(snapshot, 3, FoundationStrength.STRONG);
        DirectorContext lowDisorder = CreateDirectorContext(result, null, foundationAvailable: 6, chaosAvailable: 6, facilityDisorderBand: FacilityDisorderBand.LOW);
        DirectorContext highDisorder = CreateDirectorContext(result, null, foundationAvailable: 6, chaosAvailable: 6, facilityDisorderBand: FacilityDisorderBand.HIGH);
        EventEligibilityService eligibility = new EventEligibilityService();
        EventCandidate foundationLow = eligibility.Evaluate(lowDisorder, CreateDirectorDefinition("foundation", EventCategory.Support, EventSource.Foundation, EventResponseLevel.L2, 1), new ProfessionalResponseTracker());
        EventCandidate chaosLow = eligibility.Evaluate(lowDisorder, CreateDirectorDefinition("chaos", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L2, 1), new ProfessionalResponseTracker());
        EventCandidate foundationHigh = eligibility.Evaluate(highDisorder, CreateDirectorDefinition("foundation", EventCategory.Support, EventSource.Foundation, EventResponseLevel.L2, 1), new ProfessionalResponseTracker());
        EventCandidate chaosHigh = eligibility.Evaluate(highDisorder, CreateDirectorDefinition("chaos", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L2, 1), new ProfessionalResponseTracker());
        SupportSourceArbitrator arbitrator = new SupportSourceArbitrator(new EventDirectorConfig(), new DeterministicRandomSource(0.5d));

        EventSource? lowSource = arbitrator.SelectOrdinarySource(lowDisorder, new[] { foundationLow, chaosLow });
        EventSource? highSource = arbitrator.SelectOrdinarySource(highDisorder, new[] { foundationHigh, chaosHigh });

        AssertEqual(EventSource.Chaos, lowSource, "LOW FDI 的临时仲裁权重应偏向 Chaos");
        AssertEqual(EventSource.Foundation, highSource, "HIGH FDI 的临时仲裁权重应偏向 Foundation");
    }

    private static void DirectorNonSupportIgnoresFdi()
    {
        RoundSnapshot snapshot = CreateSnapshot(roundId: 514);
        DlrcEvaluationResult result = CreateCrisisResult(snapshot, 3, FoundationStrength.STRONG);
        DirectorContext low = CreateDirectorContext(result, null, facilityDisorderBand: FacilityDisorderBand.LOW);
        DirectorContext high = CreateDirectorContext(result, null, facilityDisorderBand: FacilityDisorderBand.HIGH);
        EventEligibilityService eligibility = new EventEligibilityService();
        EventCandidate lowCandidate = eligibility.Evaluate(low, CreateDirectorDefinition("non-support", EventCategory.NonSupport, EventSource.Internal, EventResponseLevel.L2, 1), new ProfessionalResponseTracker());
        EventCandidate highCandidate = eligibility.Evaluate(high, CreateDirectorDefinition("non-support", EventCategory.NonSupport, EventSource.Internal, EventResponseLevel.L2, 1), new ProfessionalResponseTracker());
        EventSelectionService selection = new EventSelectionService(new SupportSourceArbitrator(new EventDirectorConfig()));

        SelectionDecision? lowDecision = selection.SelectNonSupport(low, new[] { lowCandidate });
        SelectionDecision? highDecision = selection.SelectNonSupport(high, new[] { highCandidate });

        AssertTrue(lowDecision is not null && highDecision is not null, "NON_SUPPORT 合法候选必须可选择");
        AssertEqual(lowDecision!.Candidate.Definition.EventId, highDecision!.Candidate.Definition.EventId, "NON_SUPPORT 选择不得因 FDI 改变");
    }

    private static void DirectorSecondSlotUsesActualStartTime()
    {
        DateTime planned = Utc(10, 0);
        DateTime actualStart = planned.AddSeconds(17);
        EventDirector director = CreateDirectorForLifecycle(CreateDirectorDefinition("first", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L2, 1));
        DirectorCycle cycle = SelectDirectorCycle(director, 601, planned);
        AdvanceDirectorToPrepared(director);

        AssertTrue(StartDirectorForTest(director, actualStart), "第一事件必须进入 Started");
        AssertTrue(director.Commit(cycle.SelectedSupport!, DirectorSlot.Support, actualStart.AddSeconds(4), DirectorTestContext(director)), "第一事件提交必须成功");
        AssertEqual(actualStart.AddSeconds(60), cycle.SecondSlotDueAt, "第二槽位必须基于真实启动时间而不是计划时间");
    }

    private static void DirectorGlobalEventCooldownAppliesAcrossCycles()
    {
        const long roundId = 6011;
        DateTime firstStartedAt = Utc(10, 0);
        EventDefinition bioEvent = CreateDirectorDefinitionWithCrisis("cooldown-bio", EventResponseLevel.L3, new[] { CrisisTag.BIO }, EventSource.ProfessionalCrisisResponse);
        EventDefinition sysEvent = CreateDirectorDefinitionWithCrisis("cooldown-sys", EventResponseLevel.L3, new[] { CrisisTag.SYS }, EventSource.ProfessionalCrisisResponse);
        EventDirector director = CreateDirectorForLifecycle(new[] { bioEvent, sysEvent });
        RoundSnapshot firstSnapshot = CreateSnapshot(roundId: roundId, timestamp: firstStartedAt);
        DlrcEvaluationResult firstResult = CreateCrisisResult(firstSnapshot, 3, FoundationStrength.STRONG);
        CrisisAssessment firstAssessment = CreateDirectorAssessment(firstSnapshot, firstResult, CrisisTag.BIO, CrisisTag.SYS);
        DirectorContext firstContext = CreateDirectorContext(firstResult, firstAssessment);
        DirectorCycle? firstCycle = director.SelectCycle(firstContext);
        AssertTrue(firstCycle is not null, "同时满足的首个危机必须能选出事件");
        string firstEventId = firstCycle!.SelectedSupport!.Definition.EventId;
        AdvanceDirectorToPrepared(director);

        AssertTrue(director.TryStart(firstContext, firstStartedAt), "首个事件必须成功启动");
        AssertTrue(director.Commit(firstCycle.SelectedSupport!, DirectorSlot.Support, firstStartedAt, firstContext), "首个事件必须成功提交");
        AssertTrue(director.Advance(EventLifecycleState.Completed, true, firstStartedAt.AddSeconds(1)), "首个事件必须能够完成并释放周期");

        RoundSnapshot earlySnapshot = CreateSnapshot(roundId: roundId, timestamp: firstStartedAt.AddSeconds(119));
        DlrcEvaluationResult earlyResult = CreateCrisisResult(earlySnapshot, 3, FoundationStrength.STRONG);
        CrisisAssessment earlyAssessment = new CrisisAssessment(roundId + 1, DlrcEvaluationTrigger.PERIODIC, earlySnapshot, earlyResult, new[] { new CrisisDetectionResult(CrisisTag.BIO, true, "test"), new CrisisDetectionResult(CrisisTag.SYS, true, "test") }, new Dictionary<CrisisTag, long> { [CrisisTag.BIO] = 1, [CrisisTag.SYS] = 2 });
        DirectorContext earlyContext = CreateDirectorContext(earlyResult, earlyAssessment);
        AssertTrue(director.SelectCycle(earlyContext) is null, "另一个同时满足的危机也必须受同一两分钟间隔限制");

        RoundSnapshot boundarySnapshot = CreateSnapshot(roundId: roundId, timestamp: firstStartedAt.AddSeconds(120));
        DlrcEvaluationResult boundaryResult = CreateCrisisResult(boundarySnapshot, 3, FoundationStrength.STRONG);
        DirectorContext boundaryContext = CreateDirectorContext(
            boundaryResult,
            new CrisisAssessment(roundId + 2, DlrcEvaluationTrigger.PERIODIC, boundarySnapshot, boundaryResult, new[] { new CrisisDetectionResult(CrisisTag.BIO, true, "test"), new CrisisDetectionResult(CrisisTag.SYS, true, "test") }, new Dictionary<CrisisTag, long> { [CrisisTag.BIO] = 1, [CrisisTag.SYS] = 2 }));
        DirectorCycle? boundaryCycle = director.SelectCycle(boundaryContext);
        AssertTrue(boundaryCycle is not null, "达到 120 秒边界后必须允许新周期");
        AssertTrue(boundaryCycle!.SelectedSupport!.Definition.EventId != firstEventId, "间隔解除后未消费的另一危机必须可以被选择");
        AssertTrue(director.Advance(EventLifecycleState.Prepared, true), "边界周期必须能够进入 Prepared");
        AssertTrue(director.TryStart(boundaryContext, firstStartedAt.AddSeconds(120)), "达到 120 秒边界后必须允许实际启动");
    }

    private static void DirectorSecondSlotStartsAfterProfessionalResponse()
    {
        DateTime firstStartedAt = Utc(10, 30);
        EventDefinition support = CreateDirectorDefinitionWithCrisis("professional-first", EventResponseLevel.L3, new[] { CrisisTag.BIO }, EventSource.ProfessionalCrisisResponse);
        EventDefinition nonSupport = CreateDirectorDefinition("ordinary-second", EventCategory.NonSupport, EventSource.Internal, EventResponseLevel.L0, 10);
        EventDirector director = CreateDirectorForLifecycle(new[] { support, nonSupport });
        RoundSnapshot snapshot = CreateSnapshot(roundId: 6016, timestamp: firstStartedAt);
        DlrcEvaluationResult result = CreateCrisisResult(snapshot, 3, FoundationStrength.STRONG);
        DirectorContext context = CreateDirectorContext(result, CreateDirectorAssessment(snapshot, result, CrisisTag.BIO));
        DirectorCycle cycle = director.SelectCycle(context)!;
        AdvanceDirectorToPrepared(director);
        AssertTrue(director.TryStart(context, firstStartedAt), "专业响应必须能够启动");
        AssertTrue(director.Commit(cycle.SelectedSupport!, DirectorSlot.Support, firstStartedAt, context), "专业响应必须能够提交");
        AssertTrue(director.TryBeginSecondSlot(firstStartedAt.AddSeconds(120)), "第二槽位必须到期");
        AdvanceDirectorToPrepared(director);
        AssertTrue(director.TryStart(context, firstStartedAt.AddSeconds(120)), "已消费的专业响应不得阻止第二槽位启动");
        AssertTrue(director.Commit(cycle.SelectedNonSupport!, DirectorSlot.NonSupport, firstStartedAt.AddSeconds(120), context), "第二槽位必须能够提交");
    }

    private static void DirectorSecondSlotWaitsForGlobalEventCooldown()
    {
        EventDefinition support = CreateDirectorDefinition("cooldown-support", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L0, 10);
        EventDefinition nonSupport = CreateDirectorDefinition("cooldown-nonsupport", EventCategory.NonSupport, EventSource.Internal, EventResponseLevel.L0, 10);
        EventDirector director = CreateDirectorForLifecycle(new[] { support, nonSupport });
        DateTime firstStartedAt = Utc(10, 30);
        DirectorCycle cycle = SelectDirectorCycle(director, 6014, firstStartedAt);
        AdvanceDirectorToPrepared(director);
        AssertTrue(StartDirectorForTest(director, firstStartedAt), "第一槽位必须成功启动");
        AssertTrue(director.Commit(cycle.SelectedSupport!, DirectorSlot.Support, firstStartedAt, DirectorTestContext(director)), "第一槽位必须成功提交");

        AssertTrue(!director.TryBeginSecondSlot(firstStartedAt.AddSeconds(60)), "默认 60 秒时不得开始第二个特殊事件");
        AssertEqual(firstStartedAt.AddSeconds(60), director.Scheduler.SecondSlotDueAt, "冷却拒绝不得消费第二槽位 DueAt");
        AssertTrue(!director.TryBeginSecondSlot(firstStartedAt.AddSeconds(119)), "120 秒前第二槽位仍不得开始");
        AssertTrue(director.TryBeginSecondSlot(firstStartedAt.AddSeconds(120)), "达到全局冷却边界后应可开始第二槽位");
        AssertTrue(director.Advance(EventLifecycleState.Prepared, true), "第二槽位必须能够进入 Prepared");
        AssertTrue(StartDirectorForTest(director, firstStartedAt.AddSeconds(120)), "达到冷却边界后第二槽位必须能够实际启动");
    }

    private static void DirectorGlobalCooldownObservesCrisisChanges()
    {
        const long roundId = 6015;
        DateTime firstStartedAt = Utc(10, 45);
        EventDefinition bioEvent = CreateDirectorDefinitionWithCrisis(
            "cooldown-bio-episode",
            EventResponseLevel.L3,
            new[] { CrisisTag.BIO },
            EventSource.ProfessionalCrisisResponse);
        EventDirector director = CreateDirectorForLifecycle(bioEvent);
        RoundSnapshot firstSnapshot = CreateSnapshot(roundId: roundId, timestamp: firstStartedAt);
        DlrcEvaluationResult firstResult = CreateCrisisResult(firstSnapshot, 3, FoundationStrength.STRONG);
        CrisisAssessment firstAssessment = CreateDirectorAssessment(firstSnapshot, firstResult, CrisisTag.BIO);
        DirectorContext firstContext = CreateDirectorContext(firstResult, firstAssessment);
        DirectorCycle cycle = director.SelectCycle(firstContext)!;
        AdvanceDirectorToPrepared(director);
        AssertTrue(director.TryStart(firstContext, firstStartedAt), "首个 BIO 响应必须启动");
        AssertTrue(director.Commit(cycle.SelectedSupport!, DirectorSlot.Support, firstStartedAt, firstContext), "首个 BIO 响应必须提交");
        AssertTrue(director.Advance(EventLifecycleState.Completed, true, firstStartedAt.AddSeconds(1)), "首个 BIO 响应必须完成");

        RoundSnapshot resolvedSnapshot = CreateSnapshot(roundId: roundId, timestamp: firstStartedAt.AddSeconds(60));
        DlrcEvaluationResult resolvedResult = CreateCrisisResult(resolvedSnapshot, 3, FoundationStrength.STRONG);
        DirectorContext resolvedContext = CreateDirectorContext(
            resolvedResult,
            CreateDirectorAssessment(resolvedSnapshot, resolvedResult));
        AssertTrue(director.SelectCycle(resolvedContext) is null, "危机解除时仍必须遵守全局冷却");

        RoundSnapshot reactivatedSnapshot = CreateSnapshot(roundId: roundId, timestamp: firstStartedAt.AddSeconds(90));
        DlrcEvaluationResult reactivatedResult = CreateCrisisResult(reactivatedSnapshot, 3, FoundationStrength.STRONG);
        DirectorContext reactivatedContext = CreateDirectorContext(
            reactivatedResult,
            new CrisisAssessment(roundId + 1, DlrcEvaluationTrigger.PERIODIC, reactivatedSnapshot, reactivatedResult, new[] { new CrisisDetectionResult(CrisisTag.BIO, true, "test") }, new Dictionary<CrisisTag, long> { [CrisisTag.BIO] = 99 }));
        AssertTrue(director.SelectCycle(reactivatedContext) is null, "新 Episode 在间隔结束前仍不得启动事件");
        AssertTrue(director.Tracker.CanConsume(CrisisTag.BIO, EventResponseLevel.L3), "冷却期间必须观察到新 BIO Episode，避免保留旧消费状态");

        RoundSnapshot boundarySnapshot = CreateSnapshot(roundId: roundId, timestamp: firstStartedAt.AddSeconds(120));
        DlrcEvaluationResult boundaryResult = CreateCrisisResult(boundarySnapshot, 3, FoundationStrength.STRONG);
        DirectorCycle? boundaryCycle = director.SelectCycle(CreateDirectorContext(
            boundaryResult,
            new CrisisAssessment(roundId + 2, DlrcEvaluationTrigger.PERIODIC, boundarySnapshot, boundaryResult, new[] { new CrisisDetectionResult(CrisisTag.BIO, true, "test") }, new Dictionary<CrisisTag, long> { [CrisisTag.BIO] = 99 })));
        AssertTrue(boundaryCycle is not null, "冷却结束后新的 BIO Episode 必须可以响应");
    }

    private static void DirectorDelayedStartUsesActualStart()
    {
        DateTime planned = Utc(11, 0);
        DateTime actualStart = planned.AddMinutes(2);
        EventDirector director = CreateDirectorForLifecycle(CreateDirectorDefinition("delayed", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L2, 1));
        DirectorCycle cycle = SelectDirectorCycle(director, 602, planned);
        AdvanceDirectorToPrepared(director);

        AssertTrue(StartDirectorForTest(director, actualStart), "延迟事件必须记录真实 Started");
        AssertTrue(director.Commit(cycle.SelectedSupport!, DirectorSlot.Support, actualStart, DirectorTestContext(director)), "延迟事件提交必须成功");
        AssertEqual(actualStart.AddSeconds(60), cycle.SecondSlotDueAt, "延迟启动不得沿用 ScheduledAt");
    }

    private static void DirectorFailedFirstEventSkipsSecondSlot()
    {
        EventDefinition definition = CreateDirectorDefinition("failed", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L2, 1);
        EventDirector director = CreateDirectorForLifecycle(definition);
        DirectorCycle cycle = SelectDirectorCycle(director, 603, Utc(12, 0));

        AssertTrue(director.Advance(EventLifecycleState.Prepared, false), "Prepare 失败必须进入失败状态");
        AssertEqual(EventLifecycleState.Failed, cycle.State, "失败事件状态必须是 Failed");
        AssertTrue(!cycle.ActualFirstSlotStartedAt.HasValue, "失败事件不得伪造实际启动时间");
        AssertTrue(!cycle.SecondSlotDueAt.HasValue, "第一事件失败时默认 SKIP，不得安排第二槽位");
        AssertTrue(director.Advance(EventLifecycleState.RolledBack, true), "失败后必须允许显式 Rollback");
        AssertEqual(EventLifecycleState.RolledBack, cycle.State, "显式回滚后状态必须是 RolledBack");

        DirectorCycle retry = SelectDirectorCycle(director, 6031, Utc(12, 1));
        AdvanceDirectorToPrepared(director);
        AssertTrue(StartDirectorForTest(director, Utc(12, 1)), "Started 之前失败不得消耗全局冷却");
        AssertTrue(director.Commit(retry.SelectedSupport!, DirectorSlot.Support, Utc(12, 1), DirectorTestContext(director)), "立即重试的事件必须能够提交");
    }

    private static void DirectorSchedulerCoalescesDuplicateTrigger()
    {
        EventDirectorScheduler scheduler = new EventDirectorScheduler(new EventDirectorConfig());
        DateTime start = Utc(13, 0);

        AssertTrue(scheduler.ScheduleSecondSlot(604, start), "首次第二槽位调度必须成功");
        AssertTrue(!scheduler.ScheduleSecondSlot(604, start.AddSeconds(10)), "同一周期重复调度必须被合并");
        AssertEqual(start.AddSeconds(60), scheduler.SecondSlotDueAt, "重复触发不得覆盖原有 due time");
        AssertTrue(scheduler.TryConsumeDueSlot(start.AddSeconds(60)), "到期后必须只消费一次");
        AssertTrue(!scheduler.TryConsumeDueSlot(start.AddSeconds(60)), "第二次到期触发不得再次消费");
    }

    private static void DirectorBusyProtectionRejectsDuplicateCycle()
    {
        EventDirector director = CreateDirectorForLifecycle(CreateDirectorDefinition("busy", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L2, 1));
        DirectorContext context = CreateDirectorContext(CreateCrisisResult(CreateSnapshot(roundId: 605), 3, FoundationStrength.STRONG), null);

        AssertTrue(director.SelectCycle(context) is not null, "首个周期必须可创建");
        AssertTrue(director.SelectCycle(context) is null, "周期未完成时重复 Select 必须被 busy guard 拒绝");
    }

    private static void DirectorStartRejectsOtherRoundContext()
    {
        var director = CreateDirectorForLifecycle(CreateDirectorDefinition("cross-round-start", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L0, 1));
        DirectorCycle cycle = SelectDirectorCycle(director, 60501, Utc(13, 0));
        AdvanceDirectorToPrepared(director);
        DirectorContext other = CreateDirectorContext(CreateCrisisResult(CreateSnapshot(roundId: 60502), 3, FoundationStrength.STRONG), null);
        AssertTrue(!director.TryStart(other, Utc(13, 1)), "其他回合的有效评估不能启动当前周期");
        AssertEqual(EventLifecycleState.RolledBack, cycle.State, "跨回合必须回滚");
        AssertTrue(!director.IsBusy, "回滚后应释放周期");
    }

    private static void DirectorCommitRejectsOtherRoundContext()
    {
        var cost = new RecordingEventCostBoundary();
        var director = CreateDirectorForLifecycle(CreateDirectorDefinition("cross-round-commit", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L0, 1), cost);
        DirectorCycle cycle = SelectDirectorCycle(director, 60503, Utc(13, 0));
        AdvanceDirectorToPrepared(director);
        DirectorContext current = CreateDirectorContext(CreateCrisisResult(CreateSnapshot(roundId: 60503, timestamp: Utc(13, 0)), 3, FoundationStrength.STRONG), null);
        AssertTrue(director.TryStart(current, Utc(13, 1)), "同回合应正常启动");
        DirectorContext other = CreateDirectorContext(CreateCrisisResult(CreateSnapshot(roundId: 60504), 3, FoundationStrength.STRONG), null);
        AssertTrue(!director.Commit(cycle.SelectedSupport!, DirectorSlot.Support, Utc(13, 2), other), "其他回合的有效评估不能提交当前周期");
        AssertEqual(0, cost.Count, "跨回合不得记录成本");
        AssertEqual(EventLifecycleState.RolledBack, cycle.State, "跨回合必须回滚");
    }

    private static void DirectorCostIsRecordedOnlyAfterCommit()
    {
        RecordingEventCostBoundary cost = new RecordingEventCostBoundary();
        EventDirector director = CreateDirectorForLifecycle(CreateDirectorDefinition("cost", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L2, 1), cost);
        DirectorCycle cycle = SelectDirectorCycle(director, 606, Utc(14, 0));
        AdvanceDirectorToPrepared(director);

        AssertEqual(0, cost.Count, "Scheduled/Selected/Prepared 阶段不得记录成本");
        StartDirectorForTest(director, Utc(14, 10));
        AssertEqual(0, cost.Count, "Started 尚未 Commit 时不得记录成本");
        AssertTrue(director.Commit(cycle.SelectedSupport!, DirectorSlot.Support, Utc(14, 11), DirectorTestContext(director)), "Commit 必须成功");
        AssertEqual(1, cost.Count, "成功 Commit 后必须只记录一次成本");
        AssertTrue(!director.Commit(cycle.SelectedSupport!, DirectorSlot.Support, Utc(14, 12), DirectorTestContext(director)), "重复 Commit 不得重复记录成本");
        AssertEqual(1, cost.Count, "重复 Commit 不得重复成本");
    }

    private static void DirectorProfessionalResponseNotConsumedOnFailure()
    {
        RoundSnapshot snapshot = CreateSnapshot(roundId: 607);
        DlrcEvaluationResult result = CreateCrisisResult(snapshot, 4, FoundationStrength.STRONG);
        CrisisAssessment assessment = CreateDirectorAssessment(snapshot, result, CrisisTag.BIO);
        EventDefinition definition = CreateDirectorDefinitionWithCrisis("professional-fail", EventResponseLevel.L3, new[] { CrisisTag.BIO }, EventSource.ProfessionalCrisisResponse);
        EventDirector director = CreateDirectorForLifecycle(definition);
        DirectorCycle cycle = director.SelectCycle(CreateDirectorContext(result, assessment))!;

        AssertTrue(director.Advance(EventLifecycleState.Prepared, false), "专业事件 Prepare 失败必须进入 Failed");
        AssertTrue(director.Tracker.CanConsume(CrisisTag.BIO, EventResponseLevel.L3), "Prepare 失败不得消费专业响应");
        AssertTrue(cycle.SelectedSupport is not null, "失败前仍应保留候选诊断信息");
    }

    private static void DirectorCleanupClearsAllState()
    {
        EventDirector director = CreateDirectorForLifecycle(CreateDirectorDefinition("cleanup", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L2, 1));
        DirectorCycle cycle = SelectDirectorCycle(director, 608, Utc(15, 0));
        AdvanceDirectorToPrepared(director);
        StartDirectorForTest(director, Utc(15, 5));
        director.Commit(cycle.SelectedSupport!, DirectorSlot.Support, Utc(15, 6), DirectorTestContext(director));

        director.CleanupRound();

        AssertTrue(!director.IsBusy, "Round cleanup 必须清除 busy 状态");
        AssertTrue(director.CurrentCycle is null, "Round cleanup 必须清除当前周期");
        AssertTrue(!director.Scheduler.SecondSlotDueAt.HasValue, "Round cleanup 必须取消第二槽位");
        AssertEqual(0L, director.Tracker.EpisodeId, "Round cleanup 必须清除专业 Episode");

        DirectorCycle nextRoundCycle = SelectDirectorCycle(director, 6081, Utc(15, 7));
        AdvanceDirectorToPrepared(director);
        AssertTrue(StartDirectorForTest(director, Utc(15, 7)), "新回合清理后必须重置全局事件冷却");
        AssertTrue(director.Commit(nextRoundCycle.SelectedSupport!, DirectorSlot.Support, Utc(15, 7), DirectorTestContext(director)), "新回合事件必须可提交");
    }

    private static void DirectorLifecycleAdvancesInOrder()
    {
        EventDirector director = CreateDirectorForLifecycle(CreateDirectorDefinition("lifecycle", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L2, 1));
        DirectorCycle cycle = SelectDirectorCycle(director, 609, Utc(16, 0));

        AssertEqual(EventLifecycleState.Selected, cycle.State, "选择完成后必须是 Selected");
        AssertTrue(director.Advance(EventLifecycleState.Prepared, true), "Selected -> Prepared 必须成功");
        AssertTrue(StartDirectorForTest(director, Utc(16, 5)), "Prepared -> Started 必须成功");
        AssertEqual(EventLifecycleState.Started, cycle.State, "启动后必须是 Started");
        AssertTrue(director.Commit(cycle.SelectedSupport!, DirectorSlot.Support, Utc(16, 6), DirectorTestContext(director)), "Started -> Committed 必须成功");
        AssertEqual(EventLifecycleState.Committed, cycle.State, "提交后必须是 Committed");
    }

    private static void DirectorRuntimeReadsOfficialFacts()
    {
        RoundSnapshot snapshot = CreateSnapshot(roundId: 610, populationTier: PopulationTier.D, timestamp: Utc(17, 0));
        DlrcEvaluationResult result = CreateCrisisResult(snapshot, 3, FoundationStrength.STRONG);
        CrisisAssessment assessment = CreateDirectorAssessment(snapshot, result, CrisisTag.BIO);
        MajorWaveHistory history = new MajorWaveHistory();
        MajorWaveRecord wave = history.Record("runtime-wave", "Chaos", PopulationTier.D, 4, new[] { 1, 2, 3, 4 }, snapshot.Timestamp, snapshot.Timestamp.AddSeconds(5));
        FacilityDisorderState fdi = new FacilityDisorderState();
        EventDirector director = new EventDirector(Array.Empty<EventDefinition>(), new EventDirectorConfig { Enabled = true });
        EventDirectorRuntimeManager runtime = new EventDirectorRuntimeManager(director, minimumPlayers: 16);
        runtime.StartRound(snapshot.RoundId, snapshot.PopulationTier);

        runtime.HandleEvaluation(
            new DlrcEvaluationCompletedEvent(610, DlrcEvaluationTrigger.PERIODIC, snapshot, result),
            assessment,
            fdi,
            history.Records,
            new DirectorPersonnelFacts(6, 4, 1, 8, 0, 20),
            FacilityState.Lockdown,
            hasO4Selector: true);

        AssertTrue(runtime.LastContext is not null, "Runtime adapter 必须保存本次官方事实上下文");
        AssertTrue(ReferenceEquals(result, runtime.LastContext!.DlrcResult), "DirectorContext 必须直接读取官方 D-LRC 结果");
        AssertTrue(ReferenceEquals(assessment, runtime.LastContext.CrisisAssessment), "DirectorContext 必须直接读取官方危机评估");
        AssertTrue(ReferenceEquals(wave, runtime.LastContext.LastMajorWave), "DirectorContext 必须读取 M02 波次事实");
        AssertEqual(FacilityState.Lockdown, runtime.LastContext.FacilityState, "DirectorContext 必须读取设施事实");
    }

    private static void DirectorPostMajorWaveDoesNotReevaluateDlrc()
    {
        RoundSnapshot snapshot = CreateSnapshot(roundId: 611, timestamp: Utc(18, 0));
        DlrcEvaluationResult result = CreateCrisisResult(snapshot, 3, FoundationStrength.STRONG);
        EventDirectorRuntimeManager runtime = new EventDirectorRuntimeManager(
            new EventDirector(Array.Empty<EventDefinition>(), new EventDirectorConfig { Enabled = true }),
            minimumPlayers: 16);
        runtime.StartRound(snapshot.RoundId, snapshot.PopulationTier);
        CrisisAssessment assessment = CreateDirectorAssessment(snapshot, result);

        runtime.HandleEvaluation(new DlrcEvaluationCompletedEvent(611, DlrcEvaluationTrigger.POST_MAJOR_WAVE, snapshot, result), assessment, null, Array.Empty<MajorWaveRecord>(), new DirectorPersonnelFacts(1, 1, 0, 4, 0, 20), FacilityState.Normal, false);

        AssertEqual(1, runtime.ObservedEvaluationCount, "POST_MAJOR_WAVE 只能消费已经完成的评估事件，不得再调用 M03");
        AssertEqual(0, runtime.CreatedCycleCount, "没有生产定义时 POST_MAJOR_WAVE 不应凭空创建 Director 事件");
    }

    private static void DirectorManualRaDoesNotCreateCycle()
    {
        RoundSnapshot snapshot = CreateSnapshot(roundId: 612, timestamp: Utc(19, 0));
        DlrcEvaluationResult result = CreateCrisisResult(snapshot, 3, FoundationStrength.STRONG);
        EventDefinition definition = CreateDirectorDefinition("manual-block", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L2, 1);
        EventDirectorRuntimeManager runtime = new EventDirectorRuntimeManager(
            new EventDirector(new[] { definition }, new EventDirectorConfig { Enabled = true }),
            minimumPlayers: 16);
        runtime.StartRound(snapshot.RoundId, snapshot.PopulationTier);
        CrisisAssessment assessment = CreateDirectorAssessment(snapshot, result);

        runtime.HandleEvaluation(new DlrcEvaluationCompletedEvent(612, DlrcEvaluationTrigger.MANUAL_RA, snapshot, result), assessment, null, Array.Empty<MajorWaveRecord>(), new DirectorPersonnelFacts(1, 1, 0, 4, 0, 20), FacilityState.Normal, false);

        AssertEqual(0, runtime.CreatedCycleCount, "MANUAL_RA D-LRC 评估不得创建 Director 周期");
    }

    private static void DirectorRuntimeCleansLifecycleBoundaries()
    {
        EventDirectorRuntimeManager runtime = new EventDirectorRuntimeManager(
            new EventDirector(Array.Empty<EventDefinition>(), new EventDirectorConfig { Enabled = true }),
            minimumPlayers: 16);
        runtime.StartRound(613, PopulationTier.E);
        runtime.SuspendForRound("test");
        runtime.CleanupRound();

        AssertTrue(!runtime.IsActive && !runtime.IsSuspended, "Round cleanup 必须清除 active/suspended 状态");
        AssertTrue(runtime.LastContext is null, "Round cleanup 必须清除 Context");
        AssertEqual(0, runtime.ObservedEvaluationCount, "Round cleanup 必须清除评估计数");
    }

    private static void DirectorRuntimeLowPopulationSuspensionIsIrreversible()
    {
        EventDirectorRuntimeManager runtime = new EventDirectorRuntimeManager(
            new EventDirector(Array.Empty<EventDefinition>(), new EventDirectorConfig { Enabled = true }),
            minimumPlayers: 16);
        runtime.StartRound(614, PopulationTier.E);

        AssertTrue(runtime.ObservePopulation(15), "低人口必须触发本回合暂停");
        AssertTrue(runtime.IsSuspended, "低人口后必须进入不可逆暂停");
        runtime.ObservePopulation(30);
        runtime.StartRound(614, PopulationTier.E);
        AssertTrue(runtime.IsSuspended && !runtime.IsActive, "人口恢复不得重新激活当前回合");
    }

    private static void DirectorSecondSlotIsStrictlyNonSupport()
    {
        EventDefinition support = CreateDirectorDefinition("slot-support", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L0, 10);
        EventDefinition nonSupport = CreateDirectorDefinition("slot-nonsupport", EventCategory.NonSupport, EventSource.Internal, EventResponseLevel.L0, 10);
        EventDirector director = CreateDirectorForLifecycle(new[] { support, nonSupport });
        DirectorCycle cycle = SelectDirectorCycle(director, 615, Utc(20, 0));

        AssertTrue(cycle.SelectedSupport is not null, "第一槽位必须选择 SUPPORT");
        AssertTrue(cycle.SelectedNonSupport is not null, "第二槽位必须选择 NON_SUPPORT");
        AssertEqual(EventCategory.NonSupport, cycle.SelectedNonSupport!.Category, "第二槽位不得承载 SUPPORT 候选");
        AdvanceDirectorToPrepared(director);
        DateTime startedAt = Utc(20, 5);
        StartDirectorForTest(director, startedAt);
        director.Commit(cycle.SelectedSupport!, DirectorSlot.Support, startedAt, DirectorTestContext(director));
        AssertTrue(director.TryBeginSecondSlot(startedAt.AddSeconds(120)), "第二槽位必须等待全局两分钟冷却后再启动");
        AssertTrue(director.Advance(EventLifecycleState.Prepared, true), "第二槽位必须进入 Prepared");
        AssertTrue(StartDirectorForTest(director, startedAt.AddSeconds(120)), "第二槽位必须在冷却边界进入 Started");
        AssertTrue(director.Commit(cycle.SelectedNonSupport!, DirectorSlot.NonSupport, startedAt.AddSeconds(121), DirectorTestContext(director)), "第二槽位提交必须成功");
        AssertTrue(!director.Scheduler.SecondSlotDueAt.HasValue, "第二槽位消费后不得留下调度项");
    }

    private static void DirectorLogsContainRejectAndLifecycleEvidence()
    {
        EventDefinition disabled = new EventDefinition(
            "disabled-log",
            "disabled-log",
            EventCategory.Support,
            EventSource.Foundation,
            EventResponseLevel.L0,
            Array.Empty<CrisisTag>(),
            TierPersonnelPlan.Uniform(2),
            TierPersonnelPlan.Uniform(1),
            isEnabled: false,
            priority: 1,
            weight: 1d,
            requiresUndergroundFacility: false);
        EventDirector director = CreateDirectorForLifecycle(disabled);
        DirectorContext context = CreateDirectorContext(CreateCrisisResult(CreateSnapshot(roundId: 616), 0, FoundationStrength.STRONG), null);

        AssertTrue(director.SelectCycle(context) is null, "没有合法候选时不得创建空周期");
        AssertTrue(director.Logs.Any(entry => !entry.IsLegal && entry.Reason.Contains("Disabled", StringComparison.OrdinalIgnoreCase)), "候选拒绝日志必须保留具体原因");

        EventDefinition enabled = CreateDirectorDefinition("lifecycle-log", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L0, 1);
        EventDirector lifecycle = CreateDirectorForLifecycle(enabled);
        DirectorCycle cycle = SelectDirectorCycle(lifecycle, 617, Utc(21, 0));
        AdvanceDirectorToPrepared(lifecycle);
        StartDirectorForTest(lifecycle, Utc(21, 1));
        lifecycle.Commit(cycle.SelectedSupport!, DirectorSlot.Support, Utc(21, 2), DirectorTestContext(lifecycle));
        AssertTrue(lifecycle.Logs.Any(entry => entry.State == EventLifecycleState.Committed && entry.IsLegal), "成功提交必须产生生命周期日志");
    }

    private static void DirectorEvaluationTriggersOnlyUpdateContext()
    {
        EventDefinition definition = CreateDirectorDefinition("periodic-no-cycle", EventCategory.NonSupport, EventSource.Internal, EventResponseLevel.L0, 1);
        EventDirectorRuntimeManager runtime = new EventDirectorRuntimeManager(
            new EventDirector(new[] { definition }, new EventDirectorConfig { Enabled = true, CadenceSeconds = 0 }),
            minimumPlayers: 16);
        RoundSnapshot snapshot = CreateSnapshot(roundId: 701, timestamp: Utc(22, 0));
        DlrcEvaluationResult result = CreateCrisisResult(snapshot, 0, FoundationStrength.STRONG);
        CrisisAssessment assessment = CreateDirectorAssessment(snapshot, result);
        runtime.StartRound(701, PopulationTier.E);

        AssertTrue(!runtime.HandleEvaluation(
            new DlrcEvaluationCompletedEvent(701, DlrcEvaluationTrigger.PERIODIC, snapshot, result),
            assessment,
            null,
            Array.Empty<MajorWaveRecord>(),
            new DirectorPersonnelFacts(0, 0, 0, 4, 0, 20),
            FacilityState.Normal,
            hasO4Selector: false), "PERIODIC 不得创建 Director 周期");
        AssertTrue(!runtime.HandleEvaluation(
            new DlrcEvaluationCompletedEvent(702, DlrcEvaluationTrigger.POST_MAJOR_WAVE, snapshot, result),
            new CrisisAssessment(702, DlrcEvaluationTrigger.POST_MAJOR_WAVE, snapshot, result, Array.Empty<CrisisDetectionResult>()),
            null,
            Array.Empty<MajorWaveRecord>(),
            new DirectorPersonnelFacts(0, 0, 0, 4, 0, 20),
            FacilityState.Normal,
            hasO4Selector: false), "POST_MAJOR_WAVE 不得创建 Director 周期");
        AssertTrue(!runtime.HandleEvaluation(
            new DlrcEvaluationCompletedEvent(703, DlrcEvaluationTrigger.MANUAL_RA, snapshot, result),
            new CrisisAssessment(703, DlrcEvaluationTrigger.MANUAL_RA, snapshot, result, Array.Empty<CrisisDetectionResult>()),
            null,
            Array.Empty<MajorWaveRecord>(),
            new DirectorPersonnelFacts(0, 0, 0, 4, 0, 20),
            FacilityState.Normal,
            hasO4Selector: false), "MANUAL_RA 不得创建 Director 周期");
        AssertEqual(0, runtime.CreatedCycleCount, "D-LRC 触发路径不得创建生产周期");
        AssertEqual(3, runtime.ObservedEvaluationCount, "三类评估都必须更新观察计数");
        AssertTrue(runtime.LastContext is not null, "评估触发仍必须更新 Context");
    }

    private static void DirectorExplicitTriggerCreatesOneCycle()
    {
        EventDefinition definition = CreateDirectorDefinition("explicit-cycle", EventCategory.NonSupport, EventSource.Internal, EventResponseLevel.L0, 1);
        EventDirectorRuntimeManager runtime = new EventDirectorRuntimeManager(
            new EventDirector(new[] { definition }, new EventDirectorConfig { Enabled = true, CadenceSeconds = 0 }),
            minimumPlayers: 16);
        RoundSnapshot snapshot = CreateSnapshot(roundId: 704, timestamp: Utc(22, 10));
        DlrcEvaluationResult result = CreateCrisisResult(snapshot, 0, FoundationStrength.STRONG);
        runtime.StartRound(704, PopulationTier.E);
        runtime.HandleEvaluation(
            new DlrcEvaluationCompletedEvent(704, DlrcEvaluationTrigger.PERIODIC, snapshot, result),
            CreateDirectorAssessment(snapshot, result),
            null,
            Array.Empty<MajorWaveRecord>(),
            new DirectorPersonnelFacts(0, 0, 0, 4, 0, 20),
            FacilityState.Normal,
            hasO4Selector: false);

        AssertTrue(runtime.TryCreateExplicitCycle(), "显式测试触发必须创建周期");
        AssertTrue(!runtime.TryCreateExplicitCycle(), "同一忙碌周期不得重复创建");
        AssertEqual(1, runtime.CreatedCycleCount, "显式测试触发只能创建一个周期");
    }

    private static void DirectorCompletedCyclesHaveBoundedHistory()
    {
        EventDefinition definition = CreateDirectorDefinition("bounded-cycle", EventCategory.NonSupport, EventSource.Internal, EventResponseLevel.L0, 1);
        EventDirector director = CreateDirectorForLifecycle(definition);
        for (int index = 0; index < 1000; index++)
        {
            DateTime startedAt = Utc(23, 0).AddSeconds(index * EventDirector.GlobalSpecialEventCooldownSeconds);
            DirectorCycle cycle = SelectDirectorCycle(director, 705, startedAt);
            AssertTrue(director.Advance(EventLifecycleState.Prepared, true), "周期必须进入 Prepared");
            AssertTrue(StartDirectorForTest(director, startedAt), "周期必须进入 Started");
            AssertTrue(director.Commit(cycle.SelectedNonSupport!, DirectorSlot.NonSupport, startedAt, DirectorTestContext(director)), "周期必须提交");
            AssertTrue(director.Advance(EventLifecycleState.Completed, true, startedAt), "周期必须完成并释放 busy");
        }

        AssertTrue(!director.IsBusy, "完成周期后不得永久保持 busy");
        AssertTrue(director.Logs.Count <= 256, "Director 日志必须有界");
    }

    private static void DirectorCompletedSupportCycleClearsSecondSlot()
    {
        EventDefinition support = CreateDirectorDefinition("completed-support", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L0, 2);
        EventDefinition nonSupport = CreateDirectorDefinition("completed-nonsupport", EventCategory.NonSupport, EventSource.Internal, EventResponseLevel.L0, 1);
        EventDirector director = CreateDirectorForLifecycle(new[] { support, nonSupport });
        DirectorCycle cycle = SelectDirectorCycle(director, 7051, Utc(23, 5));
        DateTime startedAt = Utc(23, 5).AddSeconds(10);

        AdvanceDirectorToPrepared(director);
        AssertTrue(StartDirectorForTest(director, startedAt), "Support 周期必须进入 Started");
        AssertTrue(director.Commit(cycle.SelectedSupport!, DirectorSlot.Support, startedAt, DirectorTestContext(director)), "Support 周期必须成功 Commit");
        AssertTrue(cycle.SecondSlotDueAt.HasValue, "Support Commit 后必须建立第二槽位");

        AssertTrue(director.Advance(EventLifecycleState.Completed, true, startedAt.AddSeconds(1)), "完成周期必须允许进入 Completed");
        AssertTrue(!director.IsBusy, "Completed 后不得保持 busy");
        AssertTrue(director.CurrentCycle is null, "Completed 后必须清理 CurrentCycle");
        AssertTrue(!director.Scheduler.SecondSlotDueAt.HasValue, "Completed 后不得保留旧 Event2 DueAt");
    }

    private static void DirectorProfessionalSelectionIsProvisional()
    {
        EventDefinition bio = CreateDirectorDefinitionWithCrisis("professional-bio", EventResponseLevel.L3, new[] { CrisisTag.BIO }, EventSource.ProfessionalCrisisResponse);
        EventDefinition sys = CreateDirectorDefinitionWithCrisis("professional-sys", EventResponseLevel.L3, new[] { CrisisTag.SYS }, EventSource.ProfessionalCrisisResponse);
        EventDirector director = CreateDirectorForLifecycle(new[] { bio, sys });
        RoundSnapshot snapshot = CreateSnapshot(roundId: 706);
        DlrcEvaluationResult result = CreateCrisisResult(snapshot, 3, FoundationStrength.STRONG);
        CrisisAssessment assessment = CreateDirectorAssessment(snapshot, result, CrisisTag.BIO, CrisisTag.SYS);

        DirectorCycle? cycle = director.SelectCycle(CreateDirectorContext(result, assessment));

        AssertTrue(cycle is not null, "同时存在多个专业危机时必须选择一个候选");
        AssertTrue(director.Logs.Any(entry => entry.Reason.Contains("PROVISIONAL", StringComparison.Ordinal)), "未定的专业危机优先级必须标记 PROVISIONAL");
    }

    private static void DirectorDueAtCancellationIsIrreversible()
    {
        DateTime dueAt = Utc(23, 30).AddSeconds(60);
        string[] cancellationNames = { "RoundEnd", "Restart", "LowPopulation", "Disable", "RuntimeCleanup" };
        foreach (string cancellationName in cancellationNames)
        {
            EventDirector director = CreateDirectorForLifecycle(CreateDirectorDefinition("cancel-" + cancellationName, EventCategory.Support, EventSource.Chaos, EventResponseLevel.L0, 1));
            EventDirectorRuntimeManager runtime = new EventDirectorRuntimeManager(director, 16);
            runtime.StartRound(800 + Array.IndexOf(cancellationNames, cancellationName), PopulationTier.E);
            AssertTrue(director.Scheduler.ScheduleSecondSlot(800, dueAt.AddSeconds(-60)), cancellationName + " 必须先建立 Pending Event2");

            if (cancellationName == "LowPopulation")
            {
                runtime.SuspendForRound(cancellationName);
            }
            else
            {
                director.CleanupRound();
            }

            AssertTrue(!director.TryBeginSecondSlot(dueAt.AddSeconds(1)), cancellationName + " 后 Event2 不得迟到执行");
            AssertTrue(!director.Scheduler.SecondSlotDueAt.HasValue, cancellationName + " 后 DueAt 必须被清除");
        }
    }


    private static void DirectorSecondSlotExecutesOnlyOnce()
    {
        EventDirectorScheduler scheduler = new EventDirectorScheduler(new EventDirectorConfig());
        DateTime start = Utc(23, 40);
        AssertTrue(scheduler.ScheduleSecondSlot(801, start), "第二槽位必须成功建立");
        AssertTrue(scheduler.TryConsumeDueSlot(start.AddSeconds(60)), "第一次到期轮询必须消费");
        AssertTrue(!scheduler.TryConsumeDueSlot(start.AddSeconds(61)), "第二次到期轮询不得重复消费");
        AssertTrue(!scheduler.TryConsumeDueSlot(start.AddSeconds(120)), "第三次到期轮询不得重复消费");
    }

    private static void DirectorSeededSourceSelectionIsReproducible()
    {
        DirectorContext context = CreateDirectorContext(
            CreateCrisisResult(CreateSnapshot(roundId: 802), 3, FoundationStrength.STRONG),
            null,
            foundationAvailable: 6,
            chaosAvailable: 6,
            goiAvailable: 6);
        EventEligibilityService eligibility = new EventEligibilityService();
        EventCandidate foundation = eligibility.Evaluate(context, CreateDirectorDefinition("seed-foundation", EventCategory.Support, EventSource.Foundation, EventResponseLevel.L0, 1), new ProfessionalResponseTracker());
        EventCandidate chaos = eligibility.Evaluate(context, CreateDirectorDefinition("seed-chaos", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L0, 1), new ProfessionalResponseTracker());
        EventCandidate goi = eligibility.Evaluate(context, CreateDirectorDefinition("seed-goi", EventCategory.Support, EventSource.Goi, EventResponseLevel.L0, 1), new ProfessionalResponseTracker());
        EventCandidate[] candidates = { foundation, chaos, goi };
        SupportSourceArbitrator first = new SupportSourceArbitrator(new EventDirectorConfig(), new SeededRandomSource(12345));
        SupportSourceArbitrator second = new SupportSourceArbitrator(new EventDirectorConfig(), new SeededRandomSource(12345));
        EventSource?[] firstResults = Enumerable.Range(0, 20).Select(_ => first.SelectOrdinarySource(context, candidates)).ToArray();
        EventSource?[] secondResults = Enumerable.Range(0, 20).Select(_ => second.SelectOrdinarySource(context, candidates)).ToArray();

        AssertSequence(firstResults, secondResults, "相同 Seed、Context、候选和权重必须产生相同来源序列");
        AssertTrue(firstResults.All(source => source is EventSource.Foundation or EventSource.Chaos or EventSource.Goi), "Seed 抽取结果必须始终来自合法来源");
    }

    private static void DirectorInvalidSourceWeightsUseStableFallback()
    {
        EventDirectorConfig config = new EventDirectorConfig
        {
            FoundationWeight = -1d,
            ChaosWeight = double.NaN,
            GoiWeight = double.PositiveInfinity,
        }.Normalize();
        AssertEqual(0d, config.FoundationWeight, "负 Foundation 权重必须归零");
        AssertEqual(0d, config.ChaosWeight, "NaN Chaos 权重必须归零");
        AssertEqual(0d, config.GoiWeight, "Infinity GOI 权重必须归零");

        DirectorContext context = CreateDirectorContext(
            CreateCrisisResult(CreateSnapshot(roundId: 803), 3, FoundationStrength.STRONG),
            null,
            foundationAvailable: 6,
            chaosAvailable: 6,
            goiAvailable: 6);
        EventEligibilityService eligibility = new EventEligibilityService();
        EventCandidate foundation = eligibility.Evaluate(context, CreateDirectorDefinitionWithWeight("zero-foundation", EventSource.Foundation, 0d), new ProfessionalResponseTracker());
        EventCandidate chaos = eligibility.Evaluate(context, CreateDirectorDefinitionWithWeight("zero-chaos", EventSource.Chaos, 0d), new ProfessionalResponseTracker());
        EventSource? selected = new SupportSourceArbitrator(config, new SeededRandomSource(9)).SelectOrdinarySource(context, new[] { foundation, chaos });

        AssertEqual(EventSource.Foundation, selected, "总权重为零时必须按稳定 Foundation -> Chaos -> GOI 顺序回退");
    }

    private static void DirectorProfessionalCommitFailureDoesNotConsume()
    {
        ThrowingEventCostBoundary cost = new ThrowingEventCostBoundary();
        EventDefinition definition = CreateDirectorDefinitionWithCrisis(
            "professional-cost-failure",
            EventResponseLevel.L3,
            new[] { CrisisTag.BIO },
            EventSource.ProfessionalCrisisResponse);
        EventDirector director = CreateDirectorForLifecycle(definition, cost);
        RoundSnapshot snapshot = CreateSnapshot(roundId: 6071);
        DlrcEvaluationResult result = CreateCrisisResult(snapshot, 4, FoundationStrength.STRONG);
        CrisisAssessment assessment = CreateDirectorAssessment(snapshot, result, CrisisTag.BIO);
        DirectorCycle cycle = director.SelectCycle(CreateDirectorContext(result, assessment))!;
        AdvanceDirectorToPrepared(director);
        AssertTrue(director.TryStart(CreateDirectorContext(result, assessment), Utc(14, 20)), "专业周期必须进入 Started");

        bool committed = director.Commit(
            cycle.SelectedSupport!,
            DirectorSlot.Support,
            Utc(14, 21),
            CreateDirectorContext(result, assessment));

        AssertTrue(!committed, "成本边界失败时 Commit 必须拒绝");
        AssertTrue(director.Tracker.CanConsume(CrisisTag.BIO, EventResponseLevel.L3), "成本失败不得消费 Professional Response");
        AssertEqual(EventLifecycleState.Started, cycle.State, "成本失败不得伪造 Committed 状态");
    }

    private static void DirectorProfessionalCommitRequiresLatestContext()
    {
        EventDefinition definition = CreateDirectorDefinitionWithCrisis(
            "professional-context-required",
            EventResponseLevel.L3,
            new[] { CrisisTag.BIO },
            EventSource.ProfessionalCrisisResponse);
        EventDirector director = CreateDirectorForLifecycle(definition);
        RoundSnapshot snapshot = CreateSnapshot(roundId: 6072);
        DlrcEvaluationResult result = CreateCrisisResult(snapshot, 4, FoundationStrength.STRONG);
        CrisisAssessment assessment = CreateDirectorAssessment(snapshot, result, CrisisTag.BIO);
        DirectorCycle cycle = director.SelectCycle(CreateDirectorContext(result, assessment))!;
        AdvanceDirectorToPrepared(director);
        AssertTrue(director.TryStart(CreateDirectorContext(result, assessment), Utc(14, 22)), "专业周期必须进入 Started");

        AssertTrue(!director.Commit(cycle.SelectedSupport!, DirectorSlot.Support, Utc(14, 23)), "Professional Commit 缺少最新 Context 时必须拒绝");
        AssertTrue(director.Tracker.CanConsume(CrisisTag.BIO, EventResponseLevel.L3), "缺少最新 Context 不得消费 Professional Response");
    }

    private static void M06ConfigSanitizesValues()
    {
        O4PanelConfig config = new O4PanelConfig
        {
            RefreshIntervalSeconds = 0.1d,
            HintDurationSeconds = 8d,
            VoteDurationSeconds = 2,
            MaxCandidates = 8,
            HistoryCapacity = 0,
        }.Normalize();

        AssertNear(0.5d, config.RefreshIntervalSeconds, "面板刷新间隔必须限制为至少 0.5 秒");
        AssertNear(5d, config.HintDurationSeconds, "Hint 时长必须限制为最多 5 秒");
        AssertEqual(5, config.VoteDurationSeconds, "投票时长必须限制为至少 5 秒");
        AssertEqual(2, config.MaxCandidates, "M06 最大候选数必须限制为两项");
        AssertEqual(256, config.HistoryCapacity, "M06 会话历史必须有界");
        AssertTrue(typeof(O4PanelConfig).GetProperty("AllowVoteChange") is null, "投票改票配置必须移除，避免暴露不会生效的选项");
        AssertTrue(typeof(O4PanelConfig).GetProperty("PanelVerticalOffset") is null, "EXILED Hint API 不支持时不得伪造 Anchor 配置");
    }

    private static void M06EligibilityUsesRoleAndConnection()
    {
        AssertTrue(O4EligibilityPolicy.IsEligible(new O4PlayerSnapshot("O4-01", true, O4RoleState.Spectator)), "在线 Spectator 必须是 O4");
        AssertTrue(O4EligibilityPolicy.IsEligible(new O4PlayerSnapshot("O4-02", true, O4RoleState.Overwatch)), "在线 Overwatch 必须是 O4");
        AssertTrue(!O4EligibilityPolicy.IsEligible(new O4PlayerSnapshot("O4-03", false, O4RoleState.Spectator)), "断开连接的 Spectator 不得是 O4");
        AssertTrue(!O4EligibilityPolicy.IsEligible(new O4PlayerSnapshot("O4-04", true, O4RoleState.Alive)), "存活玩家不得是 O4");
    }

    private static void M06NormalPanelUsesOfficialFacts()
    {
        DateTime now = Utc(6, 31);
        O4PanelViewModel model = new O4PanelViewModel(
            "DLRC-C4-BIO+SYS",
            4,
            ControlState.UNCONTROLLED,
            new[] { CrisisTag.BIO, CrisisTag.SYS },
            FacilityDisorderBand.MEDIUM,
            now,
            now.AddSeconds(27));

        string panel = new O4PanelRenderer().RenderNormal(model, now);

        AssertTrue(panel.Contains("#8CBBCB", StringComparison.Ordinal) && panel.Contains("<b>O4 COMMAND</b>", StringComparison.Ordinal), "O4 指挥面板使用统一视觉主题");
        AssertTrue(panel.Contains("DLRC-C4-BIO+SYS", StringComparison.Ordinal), "面板必须显示官方完整 D-LRC Code");
        AssertTrue(panel.Contains("响应 L4", StringComparison.Ordinal), "面板必须显示官方响应等级");
        AssertTrue(panel.Contains("失控", StringComparison.Ordinal), "面板必须显示 ControlState 中文映射");
        AssertTrue(panel.Contains("FDI 中", StringComparison.Ordinal), "面板必须显示 FDI 档位");
        AssertTrue(panel.Contains("BIO · SYS", StringComparison.Ordinal), "面板必须显示活动危机标签");
        AssertTrue(panel.Contains("下次评估 00:27", StringComparison.Ordinal), "面板必须显示 M03 官方下一次评估倒计时");
    }

    private static void M06NormalPanelUsesCrisisAndFdiMapping()
    {
        DateTime now = Utc(7, 0);
        O4PanelRenderer renderer = new O4PanelRenderer();
        string none = renderer.RenderNormal(new O4PanelViewModel("DLRC-E1", 1, ControlState.CONTROLLED, Array.Empty<CrisisTag>(), FacilityDisorderBand.LOW, now, null), now);
        string medium = renderer.RenderNormal(new O4PanelViewModel("DLRC-C2", 2, ControlState.CONTROLLED, null, FacilityDisorderBand.MEDIUM, now, null), now);
        string high = renderer.RenderNormal(new O4PanelViewModel("DLRC-A5", 5, ControlState.ADVANTAGE, null, FacilityDisorderBand.HIGH, now, null), now);

        AssertTrue(none.Contains("危机 无", StringComparison.Ordinal), "无活动危机必须显示无");
        AssertTrue(none.Contains("FDI 低", StringComparison.Ordinal), "LOW 必须映射为低");
        AssertTrue(medium.Contains("FDI 中", StringComparison.Ordinal), "MEDIUM 必须映射为中");
        AssertTrue(high.Contains("FDI 高", StringComparison.Ordinal), "HIGH 必须映射为高");
        AssertTrue(high.Contains("下次评估 --", StringComparison.Ordinal), "缺少官方下一次评估时间时不得伪造倒计时");
    }

    private static void M06PanelDisplayOptionsAreHonored()
    {
        O4PanelConfig config = new O4PanelConfig
        {
            ShowFdi = false,
            ShowCrisis = false,
            ShowNextEvaluation = false,
            ShowControlState = false,
        }.Normalize();
        O4PanelRenderer renderer = new O4PanelRenderer(config);
        DateTime now = Utc(7, 7);
        O4PanelViewModel model = new O4PanelViewModel(
            "DLRC-C4-BIO",
            4,
            ControlState.UNCONTROLLED,
            new[] { CrisisTag.BIO },
            FacilityDisorderBand.HIGH,
            now,
            now.AddSeconds(30));
        string normal = renderer.RenderNormal(model, now);
        string selection = renderer.RenderSelection(model, CreateO4Request(9010, 1, "o4-options").Candidates, 20, 0, 2);

        AssertTrue(normal.Contains("状态已隐藏", StringComparison.Ordinal), "关闭 FDI 与危机后普通面板必须显示隐藏状态");
        AssertTrue(normal.Contains("下次评估 已隐藏", StringComparison.Ordinal), "关闭下次评估后普通面板必须隐藏倒计时");
        AssertTrue(!normal.Contains("失控", StringComparison.Ordinal), "关闭控制状态后普通面板不得显示控制状态");
        AssertTrue(!normal.Contains("FDI 高", StringComparison.Ordinal) && !normal.Contains("危机 BIO", StringComparison.Ordinal), "关闭状态字段后普通面板不得泄漏字段");
        AssertTrue(!selection.Contains("FDI 高", StringComparison.Ordinal), "关闭 FDI 后选择面板不得显示 FDI");
    }

    private static void M06PanelHidesInternalScoreAndSeverity()
    {
        DateTime now = Utc(7, 1);
        string panel = new O4PanelRenderer().RenderNormal(
            new O4PanelViewModel("DLRC-C4-BIO+SYS", 4, ControlState.UNCONTROLLED, new[] { CrisisTag.BIO, CrisisTag.SYS }, FacilityDisorderBand.HIGH, now, null),
            now);

        AssertTrue(!panel.Contains("Response Score", StringComparison.OrdinalIgnoreCase), "面板不得显示内部 Response Score 字段");
        AssertTrue(!panel.Contains("58/100", StringComparison.Ordinal), "面板不得显示原始分数");
        AssertTrue(!panel.Contains("BIO L", StringComparison.Ordinal), "危机标签不得携带旧 Severity");
        AssertTrue(!panel.Contains("SYS L", StringComparison.Ordinal), "危机标签不得携带旧 Severity");
    }

    private static void M06SelectionPanelUsesCandidateFields()
    {
        DateTime now = Utc(7, 2);
        O4PanelViewModel model = new O4PanelViewModel("DLRC-C4-BIO", 4, ControlState.UNCONTROLLED, new[] { CrisisTag.BIO }, FacilityDisorderBand.HIGH, now, now.AddSeconds(30));
        O4CandidateView[] candidates =
        {
            new O4CandidateView("event-alpha", "Alpha display", EventCategory.Support, EventSource.Foundation, false),
            new O4CandidateView("event-beta", "Beta display", EventCategory.Support, EventSource.Foundation, true),
        };

        string panel = new O4PanelRenderer().RenderSelection(model, candidates, 14, 2, 5);

        AssertTrue(panel.Contains("EVENT SELECTION", StringComparison.Ordinal), "选择面板必须进入事件选择模式");
        AssertTrue(panel.Contains("<color=#8CBBCB>", StringComparison.Ordinal), "候选编号使用指挥主题色");
        AssertTrue(panel.Contains("Alpha display", StringComparison.Ordinal), "选择面板必须使用 EventDefinition.DisplayName");
        AssertTrue(panel.Contains("event-beta", StringComparison.Ordinal), "选择面板必须保留 EventId 回退字段");
        AssertTrue(panel.Contains("已投 2", StringComparison.Ordinal), "选择面板必须显示当前已投票数量");
        AssertTrue(panel.Contains("剩余 14 秒", StringComparison.Ordinal), "选择面板必须显示投票剩余时间");
    }

    private static void M06VoteSessionBindsRuntimeIdentity()
    {
        DateTime start = Utc(7, 3);
        O4SelectionRequest request = CreateO4Request(901, 1, "o4-session-1");
        O4VoteSession session = new O4VoteSession(
            request,
            start,
            start.AddSeconds(20));

        AssertEqual(901L, session.RoundId, "Vote Session 必须绑定 RoundId");
        AssertEqual(1L, session.CycleId, "Vote Session 必须绑定 Director CycleId");
        AssertEqual("o4-session-1", session.SessionId, "Vote Session 必须绑定 SessionId");
        AssertTrue(typeof(O4VoteSession).GetProperty("EligibleO4Ids") is null, "会话不得暴露固定选民白名单");
        AssertEqual(O4VoteSessionState.CREATED, session.State, "会话必须先处于 CREATED");
        AssertTrue(session.TryOpen(), "合法会话必须可以打开");
        AssertEqual(O4VoteSessionState.OPEN, session.State, "打开后会话必须处于 OPEN");
    }

    private static void M06VoteSessionResolvesMajority()
    {
        DateTime start = Utc(7, 4);
        O4SelectionRequest request = CreateO4Request(902, 2, "o4-session-2");
        O4PlayerSnapshot[] voters = CreateO4Players(5);
        O4VoteSession session = OpenO4Session(request, voters, start);
        CastO4Vote(session, "O4-01", 1, start.AddSeconds(1));
        CastO4Vote(session, "O4-02", 1, start.AddSeconds(1));
        CastO4Vote(session, "O4-03", 1, start.AddSeconds(1));
        CastO4Vote(session, "O4-04", 2, start.AddSeconds(1));
        CastO4Vote(session, "O4-05", 2, start.AddSeconds(1));

        O4SelectionResult result = session.Resolve(start.AddSeconds(20), voters);

        AssertEqual(O4SelectionOutcome.EXPLICIT_WINNER, result.Outcome, "唯一最高票必须产生显式赢家");
        AssertEqual("event-alpha", result.SelectedEventId, "多数票必须选择候选 1");
        AssertEqual(O4VoteSessionState.RESOLVED, session.State, "显式赢家必须结束为 RESOLVED");
        AssertEqual(5, result.EligibleVotes, "最终计票必须包含当前仍有资格的投票");
    }

    private static void M06VoteSessionTieReturnsTiedCandidates()
    {
        DateTime start = Utc(7, 5);
        O4SelectionRequest request = CreateO4Request(903, 3, "o4-session-3");
        O4PlayerSnapshot[] voters = CreateO4Players(4);
        O4VoteSession session = OpenO4Session(request, voters, start);
        CastO4Vote(session, "O4-01", 1, start.AddSeconds(1));
        CastO4Vote(session, "O4-02", 1, start.AddSeconds(1));
        CastO4Vote(session, "O4-03", 2, start.AddSeconds(1));
        CastO4Vote(session, "O4-04", 2, start.AddSeconds(1));

        O4SelectionResult result = session.Resolve(start.AddSeconds(20), voters);

        AssertEqual(O4SelectionOutcome.TIE, result.Outcome, "平票必须作为明确 TIE 结果交回 M05");
        AssertEqual("TIE", result.Reason, "平票必须记录 TIE 原因");
        AssertTrue(string.IsNullOrEmpty(result.SelectedEventId), "平票不得伪造赢家");
        AssertSequence(new[] { "event-alpha", "event-beta" }, result.TiedCandidateIds, "平票必须只返回最高票候选集合");
        AssertEqual(O4VoteSessionState.RESOLVED, session.State, "平票结果产生后会话必须结束为 RESOLVED");
    }

    private static void M06VoteSessionNoVoteEndsWithoutSelection()
    {
        DateTime start = Utc(7, 6);
        O4VoteSession session = OpenO4Session(CreateO4Request(904, 4, "o4-session-4"), CreateO4Players(3), start);
        O4SelectionResult result = session.Resolve(start.AddSeconds(20), CreateO4Players(3));

        AssertEqual(O4SelectionOutcome.FALLBACK, result.Outcome, "零票必须结束且不得伪造候选选择");
        AssertEqual("NO_VOTE", result.Reason, "零票必须记录 NO_VOTE 原因");
    }

    private static void M06NoO4SkipsSupportOpportunity()
    {
        DateTime now = Utc(7, 7);
        O4VoteService service = new O4VoteService(new O4PanelConfig());
        bool opened = service.TryOpenSession(CreateO4Request(905, 5, "o4-session-5"), Array.Empty<O4PlayerSnapshot>(), now, out O4SelectionResult immediate);

        AssertTrue(!opened, "没有 O4 时不得创建等待会话");
        AssertEqual(O4SelectionOutcome.SKIPPED, immediate.Outcome, "没有 O4 时必须跳过当前 O4 支援机会");
        AssertEqual("NO_O4_AVAILABLE", immediate.Reason, "没有 O4 必须记录明确原因");
        AssertTrue(service.ActiveSession is null, "没有 O4 时 ActiveSession 必须为空");
    }

    private static void M06SingleCandidateSkipsVote()
    {
        DateTime now = Utc(7, 8);
        O4VoteService service = new O4VoteService(new O4PanelConfig());
        bool opened = service.TryOpenSession(CreateO4Request(906, 6, "o4-session-6", 1), CreateO4Players(2), now, out O4SelectionResult immediate);

        AssertTrue(!opened, "单一候选不得创建投票会话");
        AssertEqual(O4SelectionOutcome.EXPLICIT_WINNER, immediate.Outcome, "单一候选必须直接返回");
        AssertEqual("event-alpha", immediate.SelectedEventId, "单一候选结果必须来自 M05 shortlist");
    }

    private static void M06VoteChangeIsRejected()
    {
        DateTime start = Utc(7, 9);
        O4VoteSession session = OpenO4Session(CreateO4Request(907, 7, "o4-session-7"), CreateO4Players(2), start);
        AssertTrue(session.TryCastVote("O4-01", 1, start.AddSeconds(1), true, out bool firstChanged, out _), "首次投票必须成功");
        AssertTrue(!firstChanged, "首次投票不是改票");
        AssertTrue(!session.TryCastVote("O4-01", 2, start.AddSeconds(2), true, out bool secondChanged, out string reason), "投票后再次提交必须被拒绝");
        AssertTrue(!secondChanged, "禁止改票时不得标记 ChangedVote");
        AssertEqual("ALREADY_VOTED", reason, "重复投票必须返回明确原因");
        AssertEqual(1, session.VoteCount, "改票不得增加投票人数");
        O4SelectionResult result = session.Resolve(start.AddSeconds(20), CreateO4Players(2));
        AssertEqual("event-alpha", result.SelectedEventId, "被拒绝的改票不得改变原始选择");
    }

    private static void M06RepeatedVoteIsRejected()
    {
        DateTime start = Utc(7, 10);
        O4VoteSession session = OpenO4Session(CreateO4Request(908, 8, "o4-session-8"), CreateO4Players(2), start);
        AssertTrue(session.TryCastVote("O4-01", 1, start.AddSeconds(1), true, out _, out _), "首次投票必须成功");
        AssertTrue(!session.TryCastVote("O4-01", 1, start.AddSeconds(2), true, out bool changed, out string reason), "重复同一选项也必须被拒绝");
        AssertTrue(!changed, "重复同一选项不得算作改票");
        AssertEqual("ALREADY_VOTED", reason, "重复同一选项必须返回已投票原因");
        AssertEqual(1, session.VoteCount, "重复同一选项不得增加投票人数");
    }

    private static void M06RejectsNonO4AndAllowsNewJoiner()
    {
        DateTime start = Utc(7, 11);
        O4VoteSession session = OpenO4Session(CreateO4Request(909, 9, "o4-session-9"), CreateO4Players(1), start);
        AssertTrue(!session.TryCastVote("alive-player", 1, start.AddSeconds(1), false, out _, out _), "非 O4 不得投票");
        AssertTrue(session.TryCastVote("O4-02", 1, start.AddSeconds(1), true, out _, out _), "投票进行期间新加入的 O4 必须可以投票");
        AssertTrue(!session.TryCastVote("O4-01", 1, start.AddSeconds(1), false, out _, out _), "当前失去 O4 资格的玩家不得投票");
    }

    private static void M06ExpiredSessionRejectsVote()
    {
        DateTime start = Utc(7, 12);
        O4VoteSession session = OpenO4Session(CreateO4Request(910, 10, "o4-session-10"), CreateO4Players(2), start);
        AssertTrue(!session.TryCastVote("O4-01", 1, start.AddSeconds(20), true, out _, out _), "到期时投票必须被拒绝");
        AssertEqual(O4VoteSessionState.EXPIRED, session.State, "到期投票必须把会话置为 EXPIRED");
    }

    private static void M06LateVoteKeepsAcceptedVote()
    {
        DateTime start = Utc(7, 16);
        O4VoteSession session = OpenO4Session(CreateO4Request(915, 15, "o4-session-15"), CreateO4Players(2), start);
        AssertTrue(session.TryCastVote("O4-01", 1, start.AddSeconds(19), true, out _, out _), "截止前投票必须成功");
        AssertTrue(!session.TryCastVote("O4-02", 2, start.AddSeconds(20), true, out _, out string reason), "截止时投票必须被拒绝");
        AssertEqual("EXPIRED", reason, "迟到票必须返回过期原因");

        O4SelectionResult result = session.Resolve(start.AddSeconds(20), CreateO4Players(2));
        AssertEqual(O4SelectionOutcome.EXPLICIT_WINNER, result.Outcome, "截止前的有效票必须正常结算");
        AssertEqual("event-alpha", result.SelectedEventId, "有效票选择的候选必须获胜");
        AssertEqual(1, result.EligibleVotes, "迟到票不得计入有效票数");
        AssertEqual(1, result.CandidateVoteCounts[0], "截止前候选票数必须保留");
        AssertEqual(0, result.CandidateVoteCounts[1], "截止后的候选不得增加票数");
    }

    private static void M06LateVotePreservesTie()
    {
        DateTime start = Utc(7, 17);
        O4VoteSession session = OpenO4Session(CreateO4Request(916, 16, "o4-session-16"), CreateO4Players(2), start);
        AssertTrue(session.TryCastVote("O4-01", 1, start.AddSeconds(1), true, out _, out _), "第一张截止前投票必须成功");
        AssertTrue(session.TryCastVote("O4-02", 2, start.AddSeconds(2), true, out _, out _), "第二张截止前投票必须成功");
        AssertTrue(!session.TryCastVote("O4-01", 1, start.AddSeconds(20), true, out _, out _), "截止时的重复投票仍必须被拒绝");

        O4SelectionResult result = session.Resolve(start.AddSeconds(20), CreateO4Players(2));
        AssertEqual(O4SelectionOutcome.TIE, result.Outcome, "截止前形成的平票必须保留");
        AssertEqual(2, result.EligibleVotes, "截止前两张有效票必须保留");
        AssertEqual(2, result.TiedCandidateIds.Count, "两个候选都必须保留在平票结果中");
    }

    private static void M06SelectionResultRejectsStaleBinding()
    {
        O4SelectionResult result = O4SelectionResult.ExplicitWinner(911, 11, "o4-session-11", "event-alpha", Utc(7, 13));

        AssertTrue(result.MatchesBinding(911, 11, "o4-session-11"), "匹配的 SelectionResult 必须通过绑定校验");
        AssertTrue(!result.MatchesBinding(911, 12, "o4-session-11"), "错误 CycleId 必须被识别为 stale");
        AssertTrue(!result.MatchesBinding(911, 11, "o4-session-old"), "错误 SessionId 必须被识别为 stale");
    }

    private static void M06DisconnectedVoteIsIgnored()
    {
        DateTime start = Utc(7, 14);
        O4PlayerSnapshot[] initial = CreateO4Players(2);
        O4VoteSession session = OpenO4Session(CreateO4Request(912, 12, "o4-session-12"), initial, start);
        CastO4Vote(session, "O4-01", 1, start.AddSeconds(1));
        CastO4Vote(session, "O4-02", 2, start.AddSeconds(1));
        O4PlayerSnapshot[] current =
        {
            new O4PlayerSnapshot("O4-01", false, O4RoleState.Spectator),
            new O4PlayerSnapshot("O4-02", true, O4RoleState.Spectator),
        };

        O4SelectionResult result = session.Resolve(start.AddSeconds(20), current);

        AssertEqual("event-beta", result.SelectedEventId, "断开连接的投票不得计入最终结果");
        AssertEqual(1, result.EligibleVotes, "最终有效投票数必须重新过滤在线资格");
    }

    private static void M06CleanupCancelsSessionOnce()
    {
        DateTime now = Utc(7, 15);
        O4VoteService service = new O4VoteService(new O4PanelConfig());
        AssertTrue(service.TryOpenSession(CreateO4Request(913, 13, "o4-session-13"), CreateO4Players(2), now, out _), "测试清理前必须建立会话");
        O4SelectionResult? cancelled = service.CancelActive("RoundEnd", now.AddSeconds(1));
        O4SelectionResult? repeated = service.CancelActive("RoundEnd", now.AddSeconds(2));

        AssertTrue(cancelled is not null, "首次清理必须产生取消结果");
        AssertEqual(O4SelectionOutcome.CANCELLED, cancelled!.Outcome, "清理结果必须是 CANCELLED");
        AssertTrue(repeated is null, "重复清理不得产生第二次取消结果");
        AssertTrue(service.ActiveSession is null, "清理后不得保留活动会话");
        AssertEqual(1, service.RecentResults.Count, "清理后只保留一次结果记录");
    }

    private static void M06RaSyntaxRecognizesStatus()
    {
        AssertTrue(EmergencyEventsCommandSyntax.TryParse(new[] { "o4" }, out EmergencyEventsCommandRequest root), "ee o4 必须可解析为状态查询");
        AssertEqual(EmergencyEventsCommandKind.O4Status, root.Kind, "ee o4 必须只返回 O4 状态查询");
        AssertTrue(EmergencyEventsCommandSyntax.TryParse(new[] { "o4", "status" }, out EmergencyEventsCommandRequest status), "ee o4 status 必须可解析");
        AssertEqual(EmergencyEventsCommandKind.O4Status, status.Kind, "ee o4 status 必须映射 O4Status");
        AssertTrue(!EmergencyEventsCommandSyntax.TryParse(new[] { "o4", "vote", "1" }, out _), "RA 命令不得伪装为玩家投票通道");
    }

    private static void M06M05RequestsSelectorOnce()
    {
        RecordingO4Selector selector = new RecordingO4Selector(isAvailable: true);
        EventDefinition first = CreateDirectorDefinition("m06-foundation-a", EventCategory.Support, EventSource.Foundation, EventResponseLevel.L0, 2);
        EventDefinition second = CreateDirectorDefinition("m06-foundation-b", EventCategory.Support, EventSource.Foundation, EventResponseLevel.L0, 1);
        EventDirector director = new EventDirector(new[] { first, second }, new EventDirectorConfig { Enabled = true }, o4Selector: selector);
        RoundSnapshot snapshot = CreateSnapshot(roundId: 914, timestamp: Utc(7, 16));
        DirectorCycle? cycle = director.SelectCycle(CreateDirectorContext(CreateCrisisResult(snapshot, 1, FoundationStrength.STRONG), null, foundationAvailable: 6));

        AssertTrue(cycle is not null, "Foundation 多候选必须创建 Director 周期");
        AssertEqual(1, selector.RequestCount, "M05 对同一周期只能请求一次 O4 Selector");
        AssertEqual(2, selector.LastRequest!.Candidates.Count, "M05 必须提供最多两个合法 shortlist 候选");
        AssertTrue(cycle!.IsAwaitingO4Selection, "等待 O4 时 M05 必须保持明确 pending 状态");
    }

    private static void M06M05ResolvesTieAmongCandidates()
    {
        RecordingO4Selector selector = new RecordingO4Selector(isAvailable: true);
        EventDefinition first = CreateDirectorDefinition("m06-tie-a", EventCategory.Support, EventSource.Foundation, EventResponseLevel.L0, 10);
        EventDefinition second = CreateDirectorDefinition("m06-tie-b", EventCategory.Support, EventSource.Foundation, EventResponseLevel.L0, 1);
        EventDirector director = new EventDirector(new[] { first, second }, new EventDirectorConfig { Enabled = true }, o4Selector: selector);
        RoundSnapshot snapshot = CreateSnapshot(roundId: 9142, timestamp: Utc(7, 16));
        DirectorCycle cycle = director.SelectCycle(CreateDirectorContext(CreateCrisisResult(snapshot, 1, FoundationStrength.STRONG), null, foundationAvailable: 6))!;
        O4SelectionRequest request = selector.LastRequest!;

        selector.Complete(O4SelectionResult.Tie(
            request.RoundId,
            request.CycleId,
            request.SessionId,
            Utc(7, 17),
            new[] { "m06-tie-a", "m06-tie-b" },
            new[] { 2, 2 },
            eligibleVotes: 4,
            votesReceived: 4));

        AssertTrue(!cycle.IsAwaitingO4Selection, "平票回传后不得继续保留 pending");
        AssertEqual("m06-tie-a", cycle.SelectedSupport!.Definition.EventId, "平票必须由 M05 既有排序规则在平票候选中裁决");
        AssertTrue(director.Logs.Any(entry => entry.Reason == "O4_SELECTION_TIE_M05_RESOLVED"), "平票的 M05 裁决必须有明确日志");
    }

    private static void M06M05CleanupCancelsPendingSelection()
    {
        RecordingO4Selector selector = new RecordingO4Selector(isAvailable: true);
        EventDefinition first = CreateDirectorDefinition("m06-cleanup-a", EventCategory.Support, EventSource.Foundation, EventResponseLevel.L0, 2);
        EventDefinition second = CreateDirectorDefinition("m06-cleanup-b", EventCategory.Support, EventSource.Foundation, EventResponseLevel.L0, 1);
        EventDirector director = new EventDirector(new[] { first, second }, new EventDirectorConfig { Enabled = true }, o4Selector: selector);
        RoundSnapshot snapshot = CreateSnapshot(roundId: 9141, timestamp: Utc(7, 16));
        DirectorCycle cycle = director.SelectCycle(CreateDirectorContext(CreateCrisisResult(snapshot, 1, FoundationStrength.STRONG), null, foundationAvailable: 6))!;

        director.CleanupRound();

        AssertTrue(cycle.IsAwaitingO4Selection == false, "清理必须解除未决 O4 选择");
        AssertEqual(1, selector.CancelCount, "M05 清理必须恰好取消一次 Selector 会话");
        AssertTrue(!director.IsBusy && director.CurrentCycle is null, "清理不得遗留 Director busy 或周期状态");
    }

    private static void M06M05IgnoresStaleSelection()
    {
        RecordingO4Selector selector = new RecordingO4Selector(isAvailable: true);
        EventDefinition first = CreateDirectorDefinition("m06-stale-a", EventCategory.Support, EventSource.Foundation, EventResponseLevel.L0, 2);
        EventDefinition second = CreateDirectorDefinition("m06-stale-b", EventCategory.Support, EventSource.Foundation, EventResponseLevel.L0, 1);
        EventDirector director = new EventDirector(new[] { first, second }, new EventDirectorConfig { Enabled = true }, o4Selector: selector);
        RoundSnapshot snapshot = CreateSnapshot(roundId: 915, timestamp: Utc(7, 17));
        DirectorCycle cycle = director.SelectCycle(CreateDirectorContext(CreateCrisisResult(snapshot, 1, FoundationStrength.STRONG), null, foundationAvailable: 6))!;
        O4SelectionRequest request = selector.LastRequest!;
        selector.Complete(O4SelectionResult.ExplicitWinner(request.RoundId, request.CycleId + 1, request.SessionId, "m06-stale-b", Utc(7, 18)));

        AssertTrue(cycle.IsAwaitingO4Selection, "stale 结果不得解除当前周期 pending");
        AssertEqual("m06-stale-a", director.CurrentCycle!.SelectedSupport!.Definition.EventId, "stale 结果不得污染当前候选");
        AssertTrue(director.Logs.Any(entry => entry.Reason.Contains("STALE", StringComparison.OrdinalIgnoreCase)), "stale 结果必须有诊断日志");
    }

    private static void M06M05RevalidatesAfterSelection()
    {
        RecordingO4Selector selector = new RecordingO4Selector(isAvailable: true);
        EventDefinition first = CreateDirectorDefinition("m06-revalidate-a", EventCategory.Support, EventSource.Foundation, EventResponseLevel.L0, 2);
        EventDefinition second = CreateDirectorDefinition("m06-revalidate-b", EventCategory.Support, EventSource.Foundation, EventResponseLevel.L0, 1);
        EventDirector director = new EventDirector(new[] { first, second }, new EventDirectorConfig { Enabled = true }, o4Selector: selector);
        RoundSnapshot snapshot = CreateSnapshot(roundId: 916, timestamp: Utc(7, 19));
        DlrcEvaluationResult result = CreateCrisisResult(snapshot, 1, FoundationStrength.STRONG);
        DirectorCycle cycle = director.SelectCycle(CreateDirectorContext(result, null, foundationAvailable: 6))!;
        O4SelectionRequest request = selector.LastRequest!;
        selector.Complete(O4SelectionResult.ExplicitWinner(request.RoundId, request.CycleId, request.SessionId, "m06-revalidate-b", Utc(7, 20)));
        AssertTrue(director.Advance(EventLifecycleState.Prepared, true), "选择结果后周期必须仍可进入 Prepared");

        DirectorContext invalidContext = CreateDirectorContext(result, null, foundationAvailable: 0);
        AssertTrue(!director.TryStart(invalidContext, Utc(7, 21)), "O4 选择后候选失效必须被 M05 最终重验证拒绝");
        AssertEqual(EventLifecycleState.RolledBack, cycle.State, "最终重验证失败必须回滚周期");
    }

    private static void M06M05SkipsSupportWhenUnavailable()
    {
        RecordingO4Selector selector = new RecordingO4Selector(isAvailable: false);
        EventDefinition first = CreateDirectorDefinition("m06-fallback-a", EventCategory.Support, EventSource.Foundation, EventResponseLevel.L0, 2);
        EventDefinition second = CreateDirectorDefinition("m06-fallback-b", EventCategory.Support, EventSource.Foundation, EventResponseLevel.L0, 1);
        EventDefinition nonSupport = CreateDirectorDefinition("m06-fallback-ns", EventCategory.NonSupport, EventSource.Internal, EventResponseLevel.L0, 1);
        EventDirector director = new EventDirector(new[] { first, second, nonSupport }, new EventDirectorConfig { Enabled = true }, o4Selector: selector);
        RoundSnapshot snapshot = CreateSnapshot(roundId: 917, timestamp: Utc(7, 22));
        DirectorCycle? cycle = director.SelectCycle(CreateDirectorContext(CreateCrisisResult(snapshot, 1, FoundationStrength.STRONG), null, foundationAvailable: 6));

        AssertTrue(cycle is not null, "Selector 不可用时仍应允许独立的 NON_SUPPORT 周期继续运行");
        AssertEqual(0, selector.RequestCount, "Selector 不可用时不得请求选择");
        AssertTrue(cycle!.SelectedSupport is null, "Selector 不可用时必须跳过 O4 支援候选");
        AssertEqual("m06-fallback-ns", cycle.SelectedNonSupport!.Definition.EventId, "跳过支援后必须保留独立 NON_SUPPORT 候选");
        AssertTrue(director.IsBusy && director.CurrentCycle is not null, "独立 NON_SUPPORT 周期必须保持正常生命周期");
    }

    private static void M06CancellationDoesNotFallbackSupport()
    {
        RecordingO4Selector selector = new RecordingO4Selector(isAvailable: true);
        EventDefinition first = CreateDirectorDefinition("m06-cancel-a", EventCategory.Support, EventSource.Foundation, EventResponseLevel.L0, 2);
        EventDefinition second = CreateDirectorDefinition("m06-cancel-b", EventCategory.Support, EventSource.Foundation, EventResponseLevel.L0, 1);
        EventDirector director = new EventDirector(new[] { first, second }, new EventDirectorConfig { Enabled = true }, o4Selector: selector);
        RoundSnapshot snapshot = CreateSnapshot(roundId: 9171, timestamp: Utc(7, 22));
        DirectorCycle cycle = director.SelectCycle(CreateDirectorContext(CreateCrisisResult(snapshot, 1, FoundationStrength.STRONG), null, foundationAvailable: 6))!;
        O4SelectionRequest request = selector.LastRequest!;

        selector.Complete(O4SelectionResult.Cancelled(
            request.RoundId,
            request.CycleId,
            request.SessionId,
            "INVALIDATED",
            Utc(7, 23)));

        AssertTrue(cycle.State == EventLifecycleState.RolledBack, "O4 取消后不得保留待选择周期");
        AssertTrue(director.CurrentCycle is null && !director.IsBusy, "O4 取消后必须释放 M05 周期和 busy 状态");
    }

    private static void M06ProfessionalVoteDoesNotConsume()
    {
        EventDefinition definition = CreateDirectorDefinitionWithCrisis("m06-professional", EventResponseLevel.L3, new[] { CrisisTag.BIO }, EventSource.ProfessionalCrisisResponse);
        EventDirector director = CreateDirectorForLifecycle(definition);
        RoundSnapshot snapshot = CreateSnapshot(roundId: 918, timestamp: Utc(7, 23));
        DlrcEvaluationResult result = CreateCrisisResult(snapshot, 3, FoundationStrength.STRONG);
        CrisisAssessment assessment = CreateDirectorAssessment(snapshot, result, CrisisTag.BIO);
        DirectorCycle? cycle = director.SelectCycle(CreateDirectorContext(result, assessment));

        AssertTrue(cycle is not null, "专业响应候选必须可以被 M05 选中");
        AssertTrue(director.Tracker.CanConsume(CrisisTag.BIO, EventResponseLevel.L3), "M06 选择阶段不得消费专业响应资格");
    }

    private static void M06LongRunHistoryRemainsBounded()
    {
        O4PanelConfig config = new O4PanelConfig { HistoryCapacity = 256 }.Normalize();
        O4VoteService service = new O4VoteService(config);
        O4PlayerSnapshot[] voters = CreateO4Players(2);
        DateTime start = Utc(7, 24);
        O4PanelRenderer renderer = new O4PanelRenderer();
        O4PanelViewModel panel = new O4PanelViewModel(
            "DLRC-C3-BIO",
            3,
            ControlState.CONTROLLED,
            new[] { CrisisTag.BIO },
            FacilityDisorderBand.MEDIUM,
            start,
            start.AddSeconds(30));
        for (int index = 0; index < 1000; index++)
        {
            string normal = renderer.RenderNormal(panel, start.AddSeconds(index));
            AssertTrue(normal.Contains("DLRC-C3-BIO", StringComparison.Ordinal), "长运行普通面板必须持续可渲染");
            O4SelectionRequest request = CreateO4Request(919, index + 1, "o4-long-" + index);
            AssertTrue(service.TryOpenSession(request, voters, start.AddSeconds(index * 21), out _), "长运行每一轮必须只建立一个活动会话");
            AssertTrue(service.TryCastVote(request.SessionId, "O4-01", 1, start.AddSeconds(index * 21 + 1), true, out _, out _), "长运行投票必须成功");
            O4SelectionResult result = service.ResolveActive(start.AddSeconds(index * 21 + 20), voters)!;
            AssertEqual(O4SelectionOutcome.EXPLICIT_WINNER, result.Outcome, "长运行每个会话必须只产生显式结果");
        }

        AssertTrue(service.ActiveSession is null, "长运行结束不得泄漏活动会话");
        AssertEqual(256, service.RecentResults.Count, "长运行结果必须限制为最近 256 条");
        AssertEqual("o4-long-999", service.RecentResults[255].SessionId, "有界历史必须保留最新结果");
    }

    private static void M06PendingPanelShowsFirstEvaluationCountdown()
    {
        O4PanelRenderer renderer = new O4PanelRenderer();
        DateTime firstEvaluationAt = Utc(6, 31);
        string pending = renderer.RenderPendingEvaluation(
            firstEvaluationAt,
            firstEvaluationAt.AddSeconds(-91));
        string due = renderer.RenderPendingEvaluation(firstEvaluationAt, firstEvaluationAt);

        AssertTrue(pending.Contains("未评估", StringComparison.Ordinal), "首次评估前面板必须明确显示未评估");
        AssertTrue(pending.Contains("距离首次评估 01:31", StringComparison.Ordinal), "首次评估前面板必须显示准确倒计时");
        AssertTrue(due.Contains("距离首次评估 00:00", StringComparison.Ordinal), "首次评估到期时倒计时必须归零");
        AssertTrue(!pending.Contains("SYSTEM UNAVAILABLE", StringComparison.Ordinal), "正常等待首次评估不得显示系统不可用");
    }

    private static void M06SuspendedAndUnavailablePanelsAreCompact()
    {
        O4PanelRenderer renderer = new O4PanelRenderer();
        string suspended = renderer.RenderSuspended();
        string unavailable = renderer.RenderUnavailable();

        AssertTrue(suspended.Contains("系统已暂停", StringComparison.Ordinal), "暂停面板必须明确提示系统已暂停");
        AssertTrue(unavailable.Contains("SYSTEM UNAVAILABLE", StringComparison.Ordinal), "错误面板必须明确提示不可用");
        AssertTrue(suspended.Split('\n').Length <= 2, "暂停面板必须保持单块紧凑输出");
        AssertTrue(unavailable.Split('\n').Length <= 2, "错误面板必须保持单块紧凑输出");
    }

    private static O4SelectionRequest CreateO4Request(long roundId, long cycleId, string sessionId, int candidateCount = 2)
    {
        O4CandidateView[] candidates =
        {
            new O4CandidateView("event-alpha", "Alpha display", EventCategory.Support, EventSource.Foundation, false),
            new O4CandidateView("event-beta", "Beta display", EventCategory.Support, EventSource.Foundation, false),
        };
        return new O4SelectionRequest(
            roundId,
            cycleId,
            sessionId,
            Utc(7, 30),
            candidates.Take(candidateCount).ToArray());
    }

    private static O4PlayerSnapshot[] CreateO4Players(int count)
    {
        return Enumerable.Range(1, count)
            .Select(number => new O4PlayerSnapshot("O4-" + number.ToString("00"), true, O4RoleState.Spectator))
            .ToArray();
    }

    private static O4VoteSession OpenO4Session(O4SelectionRequest request, IReadOnlyList<O4PlayerSnapshot> voters, DateTime start)
    {
        O4VoteSession session = new O4VoteSession(request, start, start.AddSeconds(20));
        AssertTrue(session.TryOpen(), "测试 Vote Session 必须打开");
        return session;
    }

    private static void CastO4Vote(O4VoteSession session, string voterId, int candidateIndex, DateTime at)
    {
        AssertTrue(session.TryCastVote(voterId, candidateIndex, at, true, out _, out _), "测试投票必须成功");
    }

    private sealed class RecordingO4Selector : IO4EventSelector
    {
        private readonly bool isAvailable;
        private Action<O4SelectionResult>? completed;

        public RecordingO4Selector(bool isAvailable)
        {
            this.isAvailable = isAvailable;
        }

        public bool IsAvailable => isAvailable;

        public int RequestCount { get; private set; }

        public int CancelCount { get; private set; }

        public O4SelectionRequest? LastRequest { get; private set; }

        public void RequestSelection(O4SelectionRequest request, Action<O4SelectionResult> completed)
        {
            RequestCount++;
            LastRequest = request;
            this.completed = completed;
        }

        public void CancelAll(string reason)
        {
            CancelCount++;
            completed = null;
        }

        public void Complete(O4SelectionResult result)
        {
            Action<O4SelectionResult>? callback = completed;
            completed = null;
            callback?.Invoke(result);
        }
    }

    private static DirectorCycle SelectDirectorCycle(EventDirector director, long roundId, DateTime timestamp)
    {
        RoundSnapshot snapshot = CreateSnapshot(roundId: roundId, timestamp: timestamp);
        DirectorCycle? cycle = director.SelectCycle(CreateDirectorContext(CreateCrisisResult(snapshot, 3, FoundationStrength.STRONG), null));
        AssertTrue(cycle is not null, "测试 Director 周期必须创建");
        return cycle!;
    }

    private static DirectorContext DirectorTestContext(EventDirector director)
    {
        DirectorCycle cycle = director.CurrentCycle!;
        var snapshot = CreateSnapshot(roundId: cycle.RoundId, timestamp: cycle.ScheduledAt);
        var result = CreateCrisisResult(snapshot, 4, FoundationStrength.STRONG);
        var tags = (cycle.SelectedSupport?.Definition.RequiredCrisisTags ?? Array.Empty<CrisisTag>()).ToArray();
        return CreateDirectorContext(result, tags.Length == 0 ? null : CreateDirectorAssessment(snapshot, result, tags));
    }

    private static bool StartDirectorForTest(EventDirector director, DateTime at)
        => director.TryStart(DirectorTestContext(director), at);

    private static void AdvanceDirectorToPrepared(EventDirector director)
    {
        AssertTrue(director.Advance(EventLifecycleState.Prepared, true), "测试周期必须进入 Prepared");
    }

    private static EventDirector CreateDirectorForLifecycle(EventDefinition definition, IEventCostBoundary? costBoundary = null)
    {
        return CreateDirectorForLifecycle(new[] { definition }, costBoundary);
    }

    private static EventDirector CreateDirectorForLifecycle(IEnumerable<EventDefinition> definitions, IEventCostBoundary? costBoundary = null)
    {
        EventDirectorConfig config = new EventDirectorConfig { Enabled = true };
        return new EventDirector(definitions, config, costBoundary);
    }

    private sealed class RecordingEventCostBoundary : IEventCostBoundary
    {
        public int Count { get; private set; }

        public void Record(EventCandidate candidate, string cycleId, DateTime committedAt)
        {
            Count++;
        }
    }

    private sealed class ThrowingEventCostBoundary : IEventCostBoundary
    {
        public void Record(EventCandidate candidate, string cycleId, DateTime committedAt)
        {
            throw new InvalidOperationException("Injected cost boundary failure");
        }
    }

    private static EventDefinition CreateDirectorDefinition(
        string eventId,
        EventCategory category,
        EventSource source,
        EventResponseLevel level,
        int priority)
    {
        return new EventDefinition(
            eventId,
            eventId,
            category,
            source,
            level,
            Array.Empty<CrisisTag>(),
            TierPersonnelPlan.Uniform(4),
            TierPersonnelPlan.Uniform(1),
            isEnabled: true,
            priority: priority,
            weight: 1d,
            requiresUndergroundFacility: false);
    }

    private static EventDefinition CreateDirectorDefinitionWithWeight(string eventId, EventSource source, double weight)
    {
        return new EventDefinition(
            eventId,
            eventId,
            EventCategory.Support,
            source,
            EventResponseLevel.L0,
            Array.Empty<CrisisTag>(),
            TierPersonnelPlan.Uniform(6),
            TierPersonnelPlan.Uniform(1),
            isEnabled: true,
            priority: 1,
            weight,
            requiresUndergroundFacility: false);
    }

    private static void BadgeRegistryRemovesBadgeAfterDeath()
    {
        BadgeRegistry registry = new BadgeRegistry();
        registry.Remember(12, "Dummy");

        AssertTrue(registry.TryGet(12, out string? originalBadge), "应能取回玩家原始 Badge");
        AssertEqual("Dummy", originalBadge, "原始 Badge 内容错误");

        registry.Remove(12);

        AssertTrue(!registry.TryGet(12, out _), "死亡恢复后不应继续保留玩家 Badge 映射");
    }

    private static void ScpRolePolicyLimits939AndDeduplicatesOthers()
    {
        string[] pool =
        {
            "Scp049",
            "Scp079",
            "Scp106",
            "Scp3114",
            "Scp939",
        };
        const int totalRounds = 10000;
        int double939Count = 0;
        Random random = new Random(939);
        for (int round = 0; round < totalRounds; round++)
        {
            List<string> roles = ScpRolePolicy.BuildRoles(3, pool, "Scp939", 2, random);
            AssertEqual(3, roles.Count, "每轮 SCP 角色数量必须等于请求数量");
            int scp939Count = 0;
            HashSet<string> non939Roles = new HashSet<string>();
            foreach (string role in roles)
            {
                AssertTrue(Array.IndexOf(pool, role) >= 0, "每个角色都必须来自合法 SCP 候选池");
                if (role == "Scp939")
                {
                    scp939Count++;
                }
                else
                {
                    AssertTrue(non939Roles.Add(role), $"非 939 SCP 不得重复: {role}");
                }
            }

            AssertTrue(scp939Count <= 2, "SCP-939 每轮最多允许两只");
            if (scp939Count >= 2)
            {
                double939Count++;
            }
        }

        AssertTrue(double939Count > 0, "固定随机模拟必须出现双 939 回合");
        AssertTrue(double939Count < totalRounds, "固定随机模拟不得保证每轮都是双 939");
        Console.WriteLine($"[INFO][M01] ScpRoleSimulation TotalRounds={totalRounds}; Double939Count={double939Count}; Max939PerRound=2; Non939Duplicates=0; TotalScpPerRound=3");
    }

    private static void PrimaryWaveCapsMatchSpecification()
    {
        PrimaryWaveCaps caps = new PrimaryWaveCaps();
        AssertEqual(6, caps.GetCap(PopulationTier.E), "E 档 Primary Wave 上限错误");
        AssertEqual(6, caps.GetCap(PopulationTier.D), "D 档 Primary Wave 上限错误");
        AssertEqual(8, caps.GetCap(PopulationTier.C), "C 档 Primary Wave 上限错误");
        AssertEqual(14, caps.GetCap(PopulationTier.B), "B 档 Primary Wave 上限错误");
        AssertEqual(18, caps.GetCap(PopulationTier.A), "A 档 Primary Wave 上限错误");
    }

    private static void PrimaryWaveCapsNeverExpandVanillaWave()
    {
        PrimaryWaveCaps caps = new PrimaryWaveCaps();
        AssertEqual(4, PrimaryWavePolicy.GetCappedMaximumRespawnAmount(4, PopulationTier.E, caps), "原版仅选四人时不得扩充到六人");
        AssertEqual(6, PrimaryWavePolicy.GetCappedMaximumRespawnAmount(12, PopulationTier.E, caps), "原版人数超过 E 档上限时应截断");
        AssertEqual(0, PrimaryWavePolicy.GetCappedMaximumRespawnAmount(0, PopulationTier.A, caps), "空原版波次不得被扩充");
    }

    private static void PrimaryWaveUsesLockedPopulationTier()
    {
        PrimaryWaveCaps caps = new PrimaryWaveCaps();
        int lockedTierCap = PrimaryWavePolicy.GetCappedMaximumRespawnAmount(18, PopulationTier.E, caps);
        AssertEqual(6, lockedTierCap, "开局 16 人锁定 E 档后，即使后来在线人数上升也必须继续使用 E 档上限");
    }

    private static void MiniWaveCancellationRespectsConfiguration()
    {
        AssertTrue(PrimaryWavePolicy.ShouldCancelMiniWave(true, true), "启用配置后必须取消 Mini-Wave");
        AssertTrue(!PrimaryWavePolicy.ShouldCancelMiniWave(false, true), "Primary Wave 不得被误取消");
        AssertTrue(!PrimaryWavePolicy.ShouldCancelMiniWave(true, false), "关闭配置后不得取消 Mini-Wave");
    }

    private static void MiniWaveCancellationUsesRespawningBoundary()
    {
        AssertTrue(
            !PrimaryWavePolicy.ShouldCancelMiniWaveAtBoundary(
                true,
                true,
                MiniWaveCancellationBoundary.SelectingRespawnTeam),
            "选择阶段不得取消 Mini-Wave，否则原版会重复进入选择事件");
        AssertTrue(
            PrimaryWavePolicy.ShouldCancelMiniWaveAtBoundary(
                true,
                true,
                MiniWaveCancellationBoundary.RespawningTeam),
            "真正刷新阶段必须取消 Mini-Wave");
        AssertTrue(
            !PrimaryWavePolicy.ShouldCancelMiniWaveAtBoundary(
                false,
                true,
                MiniWaveCancellationBoundary.RespawningTeam),
            "Primary Wave 在刷新阶段不得被当成 Mini-Wave 取消");
    }

    private static void PrimaryWaveCapPreservesVanillaSelection()
    {
        int[] vanillaSelection = { 10, 11, 101, 102, 103, 104, 105 };
        IReadOnlyList<int> capped = PrimaryWavePolicy.TruncateVanillaSelection(vanillaSelection, 6);
        AssertSequence(new[] { 10, 11, 101, 102, 103, 104 }, capped, "人数上限只能保留原版名单的前段，不得重新筛选或排除 Late Join");
        AssertEqual(7, vanillaSelection.Length, "原版选择名单不得被策略函数修改");
    }

    private static void MajorWaveHistoryRollsOverDeduplicatesAndCleansUp()
    {
        MajorWaveHistory history = new MajorWaveHistory();
        DateTime now = new DateTime(2026, 8, 24, 12, 0, 0, DateTimeKind.Utc);
        MajorWaveRecord first = history.Record("RW-1", "NtfWave", PopulationTier.E, 6, new[] { 1, 2, 3, 4, 5, 6 }, now, now.AddSeconds(8));
        MajorWaveRecord second = history.Record("RW-2", "ChaosWave", PopulationTier.E, 5, new[] { 7, 8, 9, 10, 11 }, now.AddMinutes(5), now.AddMinutes(5).AddSeconds(8));

        AssertEqual(second, history.CurrentWave, "最新波次应成为 CurrentWave");
        AssertEqual(second, history.LastMajorWave, "最新波次应成为 LastMajorWave");
        AssertEqual(first, history.PreviousMajorWave, "前一波应成为 PreviousMajorWave");
        AssertTrue(history.TryMarkPostMajorWavePublished(second), "首次 POST_MAJOR_WAVE 应发布");
        AssertTrue(!history.TryMarkPostMajorWavePublished(second), "同一波不得重复发布 POST_MAJOR_WAVE");
        AssertTrue(second.TryCompleteSurvivalObservation(3, now.AddMinutes(7)), "存活采样首次应完成");
        AssertTrue(!second.TryCompleteSurvivalObservation(2, now.AddMinutes(8)), "存活采样不得重复覆盖");
        AssertEqual(3, second.ToSnapshot().SurvivingCountAtEvaluation, "存活人数事实记录错误");
        AssertEqual(now.AddMinutes(5), second.ToSnapshot().StartedAt, "波次快照必须保留实际开始时间");

        history.Clear();
        AssertEqual(0, history.Count, "清理后历史必须为空");
        AssertEqual(null, history.CurrentWave, "清理后 CurrentWave 必须为空");
        AssertEqual(null, history.LastMajorWave, "清理后 LastMajorWave 必须为空");
        AssertEqual(null, history.PreviousMajorWave, "清理后 PreviousMajorWave 必须为空");
    }

    private static void PrimaryWaveTimerExtensionMapsSpawningAndOpposingTimers()
    {
        AssertTrue(
            PrimaryWaveTimerExtensionPolicy.ShouldApply("NtfWave", false, 6, true, 60, 15, false),
            "成功的 NTF Primary Wave 应应用 Timer Extension");
        AssertTrue(
            PrimaryWaveTimerExtensionPolicy.TryGetExtensions("NtfWave", 60, 15, out int foundation, out int chaos),
            "NTF Primary Wave 应生成 60/15 增量");
        AssertEqual(60, foundation, "Foundation 刷新方增量错误");
        AssertEqual(15, chaos, "Chaos 对方增量错误");

        AssertTrue(
            PrimaryWaveTimerExtensionPolicy.TryGetExtensions("ChaosWave", 60, 15, out foundation, out chaos),
            "Chaos Primary Wave 应生成 15/60 增量");
        AssertEqual(15, foundation, "Foundation 对方增量错误");
        AssertEqual(60, chaos, "Chaos 刷新方增量错误");
    }

    private static void FoundationWaveUsesDynamicVanillaTimers()
    {
        AssertTrue(
            PrimaryWaveTimerExtensionPolicy.TryGetExtensions("NtfWave", 60, 15, out int foundation, out int chaos),
            "Foundation Wave 应生成计时器增量");
        AssertNear(510d, PrimaryWaveTimerExtensionPolicy.AddExtensionSeconds(450d, foundation), "Foundation 450+60 错误");
        AssertNear(302d, PrimaryWaveTimerExtensionPolicy.AddExtensionSeconds(287d, chaos), "Chaos 287+15 错误");
        AssertNear(390d, PrimaryWaveTimerExtensionPolicy.AddExtensionSeconds(330d, foundation), "Foundation 330+60 错误");
        AssertNear(436d, PrimaryWaveTimerExtensionPolicy.AddExtensionSeconds(421d, chaos), "Chaos 421+15 错误");
    }

    private static void ChaosWaveUsesDynamicVanillaTimers()
    {
        AssertTrue(
            PrimaryWaveTimerExtensionPolicy.TryGetExtensions("ChaosWave", 60, 15, out int foundation, out int chaos),
            "Chaos Wave 应生成计时器增量");
        AssertNear(315d, PrimaryWaveTimerExtensionPolicy.AddExtensionSeconds(300d, foundation), "Foundation 300+15 错误");
        AssertNear(510d, PrimaryWaveTimerExtensionPolicy.AddExtensionSeconds(450d, chaos), "Chaos 450+60 错误");
    }

    private static void VanillaResetRequiresFreshTimer()
    {
        AssertTrue(
            PrimaryWaveTimerExtensionPolicy.IsVanillaResetDetected(0d),
            "TimePassed=0 应视为原版 Reset 已完成");
        AssertTrue(
            PrimaryWaveTimerExtensionPolicy.IsVanillaResetDetected(0.49d),
            "刚完成 Reset 的小幅 TimePassed 应视为已完成");
        AssertTrue(
            !PrimaryWaveTimerExtensionPolicy.IsVanillaResetDetected(0.51d),
            "过大的 TimePassed 不应误判为刚完成 Reset");
        AssertTrue(
            !PrimaryWaveTimerExtensionPolicy.IsVanillaResetDetected(-1d),
            "负 TimePassed 不应视为有效 Reset");
    }

    private static void DisabledPrimaryWaveTimerExtensionDoesNotApply()
    {
        AssertTrue(
            !PrimaryWaveTimerExtensionPolicy.ShouldApply("NtfWave", false, 6, true, 0, 0, false),
            "配置为 0 时不得修改计时器");
    }

    private static void MiniWaveDoesNotApplyTimerExtension()
    {
        AssertTrue(
            !PrimaryWaveTimerExtensionPolicy.ShouldApply("NtfMiniWave", true, 6, true, 60, 15, false),
            "Mini-Wave 不得应用 Timer Extension");
        AssertTrue(!PrimaryWaveTimerExtensionPolicy.IsPrimaryFaction("NtfMiniWave"), "Mini-Wave 不应被识别为 Primary 阵营");
    }

    private static void ZeroSpawnPrimaryWaveDoesNotApplyTimerExtension()
    {
        AssertTrue(
            !PrimaryWaveTimerExtensionPolicy.ShouldApply("NtfWave", false, 0, true, 60, 15, false),
            "零人 Primary Wave 不得应用 Timer Extension");
    }

    private static void IncompletePrimaryWaveDoesNotApplyTimerExtension()
    {
        AssertTrue(
            !PrimaryWaveTimerExtensionPolicy.ShouldApply("ChaosWave", false, 4, false, 60, 15, false),
            "未完成或取消的 Primary Wave 不得应用 Timer Extension");
    }

    private static void DuplicateWaveDoesNotApplyTimerExtension()
    {
        MajorWaveHistory history = new MajorWaveHistory();
        DateTime now = new DateTime(2026, 8, 24, 12, 0, 0, DateTimeKind.Utc);
        MajorWaveRecord record = history.Record("TW-DUP", "ChaosWave", PopulationTier.E, 4, new[] { 1, 2, 3, 4 }, now, now.AddSeconds(1));
        MajorWaveRecord duplicateRecord = history.Record("TW-DUP", "ChaosWave", PopulationTier.E, 4, new[] { 1, 2, 3, 4 }, now, now.AddSeconds(1));

        AssertEqual(record, duplicateRecord, "相同 WaveId 应复用已有记录");
        AssertEqual(1, history.Count, "相同 WaveId 不得重复入库");
        AssertTrue(record.TryMarkTimerExtensionProcessed(), "首次处理 Timer Extension 应成功");
        AssertTrue(!record.TryMarkTimerExtensionProcessed(), "同一 WaveId 的 Timer Extension 处理标记不得重复成功");
        AssertTrue(
            !PrimaryWaveTimerExtensionPolicy.ShouldApply("ChaosWave", false, record.ActualSpawnedCount, true, 60, 15, true),
            "同一 WaveId 已处理后不得再次应用 Timer Extension");
    }

    private static void NtfPrimaryWaveIsTimerExtensionTarget()
    {
        AssertTrue(PrimaryWaveTimerExtensionPolicy.IsPrimaryFaction("NtfWave"), "NtfWave 应是 Primary Wave");
    }

    private static void ChaosPrimaryWaveIsTimerExtensionTarget()
    {
        AssertTrue(PrimaryWaveTimerExtensionPolicy.IsPrimaryFaction("ChaosWave"), "ChaosWave 应是 Primary Wave");
    }

    private static void TimerExtensionDoesNotDuplicatePostMajorWave()
    {
        MajorWaveHistory history = new MajorWaveHistory();
        DateTime now = new DateTime(2026, 8, 24, 12, 0, 0, DateTimeKind.Utc);
        MajorWaveRecord record = history.Record("TW-1", "NtfWave", PopulationTier.E, 6, new[] { 1, 2, 3, 4, 5, 6 }, now, now.AddSeconds(1));

        AssertTrue(
            PrimaryWaveTimerExtensionPolicy.ShouldApply("NtfWave", false, record.ActualSpawnedCount, true, 60, 15, false),
            "正常波次应允许 Timer Extension");
        AssertTrue(history.TryMarkPostMajorWavePublished(record), "首次 POST_MAJOR_WAVE 应发布");
        AssertTrue(!history.TryMarkPostMajorWavePublished(record), "Timer Extension 不得产生第二次 POST_MAJOR_WAVE");
    }

    private static void InvalidTimerExtensionConfigurationFallsBackSafely()
    {
        AssertEqual(60, PrimaryWaveTimerExtensionPolicy.NormalizeConfiguredSeconds(-1, 60), "刷新方负数配置应回退到 60 秒");
        AssertEqual(15, PrimaryWaveTimerExtensionPolicy.NormalizeConfiguredSeconds(301, 15), "对方超限配置应回退到 15 秒");
        AssertEqual(0, PrimaryWaveTimerExtensionPolicy.NormalizeConfiguredSeconds(0, 60), "0 应保留为禁用配置");
        AssertEqual(60, PrimaryWaveTimerExtensionPolicy.DefaultSpawningFactionSeconds, "刷新方默认增量应为 60 秒");
        AssertEqual(15, PrimaryWaveTimerExtensionPolicy.DefaultOpposingFactionSeconds, "对方默认增量应为 15 秒");
        AssertEqual(300, PrimaryWaveTimerExtensionPolicy.NormalizeConfiguredSeconds(300, 60), "300 秒应是合法上界");
        AssertEqual(15, PrimaryWaveTimerExtensionPolicy.NormalizeConfiguredSeconds(15, 60), "合法 15 秒配置不应改变");
    }

    private static void TimerExtensionSidesCanBeDisabledIndependently()
    {
        AssertTrue(
            PrimaryWaveTimerExtensionPolicy.ShouldApply("NtfWave", false, 2, true, 0, 15, false),
            "刷新方禁用时，对方仍应可以单独应用");
        AssertTrue(
            PrimaryWaveTimerExtensionPolicy.ShouldApply("NtfWave", false, 2, true, 60, 0, false),
            "对方禁用时，刷新方仍应可以单独应用");
        AssertTrue(
            !PrimaryWaveTimerExtensionPolicy.ShouldApply("NtfWave", false, 2, true, 0, 0, false),
            "两边都禁用时不得应用");
    }

    private static void TimerExtensionDoesNotAccumulateAcrossWaves()
    {
        AssertTrue(
            PrimaryWaveTimerExtensionPolicy.TryGetExtensions("NtfWave", 60, 15, out int firstFoundation, out int firstChaos),
            "第一波应生成无状态增量");
        AssertTrue(
            PrimaryWaveTimerExtensionPolicy.TryGetExtensions("NtfWave", 60, 15, out int secondFoundation, out int secondChaos),
            "第二波应重新从原版值生成增量");
        AssertEqual(firstFoundation, secondFoundation, "刷新方增量不应跨波次累加");
        AssertEqual(firstChaos, secondChaos, "对方增量不应跨波次累加");
        double firstTimePassed = PrimaryWaveTimerExtensionPolicy.ApplyExtensionToTimePassed(0d, firstFoundation);
        double secondTimePassed = PrimaryWaveTimerExtensionPolicy.ApplyExtensionToTimePassed(0d, secondFoundation);
        AssertNear(firstTimePassed, secondTimePassed, "连续两波都必须从原版 reset 的 TimePassed=0 开始");
        AssertNear(390d, 330d - firstTimePassed, "第一波应只延长当前 timer 的剩余时间");
        AssertNear(390d, 330d - secondTimePassed, "第二波应重新得到相同的当前 timer 延长值");
    }

    private static void SpecialPersonnelEventDoesNotApplyTimerExtension()
    {
        AssertTrue(
            !PrimaryWaveTimerExtensionPolicy.IsPrimaryFaction("Beta7"),
            "Beta-7 不应被识别为 Primary Wave");
        AssertTrue(
            !PrimaryWaveTimerExtensionPolicy.ShouldApply("Beta7", false, 4, true, 60, 15, false),
            "特殊人员事件不得应用 Timer Extension");
        AssertTrue(
            !PrimaryWaveTimerExtensionPolicy.TryGetExtensions("Nu7", 60, 15, out _, out _),
            "Nu-7 不应生成 Foundation/Chaos 计时器增量");
    }

    private static void BusyEvaluatorCoalescesPostMajorWaveQueue()
    {
        AssertTrue(
            PostMajorWaveQueuePolicy.ShouldQueue(0),
            "没有补算时应允许排队");
        AssertTrue(
            !PostMajorWaveQueuePolicy.ShouldQueue(1),
            "已有补算时不得继续排队");
        AssertTrue(
            !PostMajorWaveQueuePolicy.ShouldQueue(9),
            "多个事件也只能保留一个补算");
    }

    private static void ActualSpawnedPlayerRequiresSuccessfulNativeRole()
    {
        AssertTrue(
            PrimaryWaveTimerExtensionPolicy.IsActualSpawnedPlayer(true, true, true),
            "连接、存活且阵营匹配的玩家才算实际出生");
        AssertTrue(
            !PrimaryWaveTimerExtensionPolicy.IsActualSpawnedPlayer(true, false, true),
            "角色设置失败而未存活的候选者不得计入实际出生");
        AssertTrue(
            !PrimaryWaveTimerExtensionPolicy.IsActualSpawnedPlayer(true, true, false),
            "阵营不匹配的候选者不得计入实际出生");
    }

    private static void RoundRestartResetsAllRoundState()
    {
        List<string> calls = new List<string>();

        RoundRestartResetter.Reset(
            reason => calls.Add("DLRC:" + reason),
            () => calls.Add("Reinforcement"),
            () => calls.Add("RoundCore"));

        AssertSequence(
            new[] { "DLRC:RestartingRound", "Reinforcement", "RoundCore" },
            calls,
            "强制重启必须按完整顺序清理上一局状态");
    }

    private static void RoundSnapshotRetainsLockedStartState()
    {
        DateTime timestamp = new DateTime(2026, 8, 23, 12, 0, 0, DateTimeKind.Utc);
        RoundSnapshot snapshot = new RoundSnapshot(
            roundId: 7,
            timestamp: timestamp,
            roundElapsedTime: TimeSpan.FromSeconds(391),
            populationTier: PopulationTier.C,
            roundStartPopulation: 42,
            startingScpCount: 2);

        AssertEqual(PopulationTier.C, snapshot.PopulationTier, "RoundSnapshot 应保留锁定人口档位");
        AssertEqual(42, snapshot.RoundStartPopulation, "RoundSnapshot 应保留开局人数");
        AssertEqual(2, snapshot.StartingScpCount, "RoundSnapshot 应保留开局 SCP 数量");
        AssertEqual(timestamp, snapshot.Timestamp, "RoundSnapshot 应保留评估时间");
        AssertEqual(TimeSpan.FromSeconds(391), snapshot.RoundElapsedTime, "RoundSnapshot 应保留回合时间");
    }

    private static void DefaultOptionsExposeFixedValues()
    {
        EvaluationOptions options = new EvaluationOptions();

        AssertEqual(6, options.ZombieFullPressureCount, "僵尸满压数量默认值错误");
        AssertEqual(300, options.ThreatTrendWindowSeconds, "威胁趋势窗口默认值错误");
        AssertEqual(120, options.MomentumWindowSeconds, "动量窗口默认值错误");
        AssertEqual(5d, options.WarheadCancelScore, "核弹取消单次分数默认值错误");
        AssertEqual(10d, options.WarheadCancelMaxScore, "核弹取消最高分默认值错误");
        AssertEqual(391, options.EvaluationStartTimeSeconds, "首次评估时间默认值错误");
        AssertEqual(30, options.EvaluationIntervalSeconds, "评估间隔默认值错误");
        AssertEqual(20, options.HistoryCapacity, "历史容量默认值错误");
        AssertSequence(new[] { 0d, 18d, 32d, 48d, 65d, 82d }, options.EThresholds, "E 档阈值错误");
        AssertSequence(new[] { 0d, 20d, 34d, 50d, 67d, 84d }, options.DThresholds, "D 档阈值错误");
        AssertSequence(new[] { 0d, 22d, 36d, 52d, 69d, 86d }, options.CThresholds, "C 档阈值错误");
        AssertSequence(new[] { 0d, 24d, 38d, 54d, 71d, 88d }, options.BThresholds, "B 档阈值错误");
        AssertSequence(new[] { 0d, 26d, 40d, 56d, 73d, 90d }, options.AThresholds, "A 档阈值错误");
    }

    private static void InvalidPopulationTierIsRejected()
    {
        EvaluationOptions options = new EvaluationOptions();
        foreach (PopulationTier invalidTier in new[] { (PopulationTier)(-1), (PopulationTier)999 })
        {
            ArgumentOutOfRangeException exception = AssertThrows<ArgumentOutOfRangeException>(
                () => LevelResolver.ResolveTheoreticalLevel(invalidTier, 22d, options),
                "非法 PopulationTier 应抛出 ArgumentOutOfRangeException");
            AssertEqual("tier", exception.ParamName, "非法 PopulationTier 的参数名错误");
        }
    }

    private static void InvalidThresholdArraysFallBackToDefaults()
    {
        EvaluationOptions options = new EvaluationOptions(
            eThresholds: new[] { 0d, 18d },
            dThresholds: new[] { 0d, 20d, 19d, 50d, 67d, 84d },
            cThresholds: new[] { 0d, 22d, double.NaN, 52d, 69d, 86d },
            bThresholds: new[] { 0d, 24d, 38d, 54d, 71d, double.PositiveInfinity },
            aThresholds: new[] { 0d, 26d, 40d, 56d, 73d, -1d });

        AssertSequence(new[] { 0d, 18d, 32d, 48d, 65d, 82d }, options.EThresholds, "非法 E 档阈值未回退");
        AssertSequence(new[] { 0d, 20d, 34d, 50d, 67d, 84d }, options.DThresholds, "非法 D 档阈值未回退");
        AssertSequence(new[] { 0d, 22d, 36d, 52d, 69d, 86d }, options.CThresholds, "非法 C 档阈值未回退");
        AssertSequence(new[] { 0d, 24d, 38d, 54d, 71d, 88d }, options.BThresholds, "非法 B 档阈值未回退");
        AssertSequence(new[] { 0d, 26d, 40d, 56d, 73d, 90d }, options.AThresholds, "非法 A 档阈值未回退");
    }

    private static void SnapshotsDefensivelyCopyCollections()
    {
        DateTime timestamp = new DateTime(2026, 8, 23, 12, 0, 0, DateTimeKind.Utc);
        ScpSnapshot scp = new ScpSnapshot("SCP-173", true, 100, 100, 0, 0);
        ScpSnapshot[] scpStates = { scp };
        MajorWaveSnapshot wave = new MajorWaveSnapshot(
            name: "NTF",
            startingCount: 3,
            survivingCountAtEvaluation: 2,
            isEvaluationComplete: true,
            baseFailureScore: 4,
            isCatastrophic: false,
            startedAt: timestamp,
            evaluatedAt: timestamp.AddSeconds(120),
            memberIds: new[] { 10, 11 });
        List<MajorWaveSnapshot> waves = new List<MajorWaveSnapshot> { wave };
        List<int> activePlayerIds = new List<int> { 1, 2 };

        RoundSnapshot snapshot = new RoundSnapshot(
            roundId: 7,
            timestamp: timestamp,
            roundElapsedTime: TimeSpan.FromSeconds(391),
            populationTier: PopulationTier.C,
            roundStartPopulation: 42,
            startingScpCount: 1,
            scpStates: scpStates,
            majorWaveHistory: waves,
            activePlayerIds: activePlayerIds);

        scpStates[0] = new ScpSnapshot("SCP-096", false, 0, 0, 0, 0);
        waves.Clear();
        activePlayerIds.Add(3);

        AssertEqual(1, snapshot.ScpStates.Count, "SCP 集合不应受调用者数组修改影响");
        AssertEqual("SCP-173", snapshot.ScpStates[0].RoleName, "SCP 快照副本内容错误");
        AssertEqual(1, snapshot.MajorWaveHistory.Count, "波次集合不应受调用者列表修改影响");
        AssertEqual(2, snapshot.ActivePlayerIds.Count, "在线玩家 ID 集合不应受调用者列表修改影响");
        AssertReadOnly(snapshot.ScpStates, "SCP 集合应为只读");
        AssertReadOnly(snapshot.MajorWaveHistory, "波次集合应为只读");
        AssertReadOnly(snapshot.ActivePlayerIds, "在线玩家 ID 集合应为只读");
        AssertReadOnly(snapshot.MajorWaveHistory[0].MemberIds, "波次成员集合应为只读");
        AssertReadOnly(new EvaluationOptions().EThresholds, "阈值集合应为只读");
    }

    private static void InvalidInputsUseSafeDefaults()
    {
        RoundSnapshot snapshot = new RoundSnapshot(
            roundId: -1,
            timestamp: DateTime.MinValue,
            roundElapsedTime: TimeSpan.FromSeconds(-1),
            populationTier: (PopulationTier)999,
            roundStartPopulation: -10,
            startingScpCount: -2,
            currentOnlinePlayers: -3,
            foundationCombatants: -4,
            chaosCombatants: -5,
            otherHostileCombatants: -6,
            classDAlive: -7,
            scientistsAlive: -8,
            eligibleSpectators: -9,
            overwatchCount: -10,
            mainScpAlive: -11,
            scp0492Count: -12,
            scp079Present: false,
            scp079Tier: 5,
            warheadCancellationCount: -13,
            scpStates: null,
            majorWaveHistory: null,
            activePlayerIds: null);

        AssertEqual(0L, snapshot.RoundId, "负回合 ID 应回退为零");
        AssertEqual(TimeSpan.Zero, snapshot.RoundElapsedTime, "负回合时间应回退为零");
        AssertEqual(PopulationTier.E, snapshot.PopulationTier, "非法人口档位应回退为 E");
        AssertEqual(0, snapshot.RoundStartPopulation, "负开局人数应回退为零");
        AssertEqual(0, snapshot.StartingScpCount, "负开局 SCP 数量应回退为零");
        AssertEqual(0, snapshot.CurrentOnlinePlayers, "负在线人数应回退为零");
        AssertEqual(0, snapshot.Scp079Tier, "不存在的 SCP-079 等级应回退为零");
        AssertEqual(0, snapshot.ScpStates.Count, "空 SCP 集合应变为空只读集合");
        AssertEqual(0, snapshot.MajorWaveHistory.Count, "空波次集合应变为空只读集合");
        AssertEqual(0, snapshot.ActivePlayerIds.Count, "空玩家集合应变为空只读集合");

        ScpSnapshot invalidScp = new ScpSnapshot(
            roleName: null,
            isAlive: true,
            currentHealth: -1,
            maxHealth: -2,
            currentHume: double.NaN,
            maxHume: double.PositiveInfinity,
            isScp079: true);
        AssertEqual(string.Empty, invalidScp.RoleName, "空 SCP 角色名应回退为空字符串");
        AssertEqual(0d, invalidScp.CurrentHealth, "负 SCP 生命值应回退为零");
        AssertTrue(invalidScp.IsHealthDataUnavailable, "异常生命值应标记为不可用");

        EvaluationOptions options = new EvaluationOptions(
            zombieFullPressureCount: -1,
            threatTrendWindowSeconds: -2,
            momentumWindowSeconds: -3,
            warheadCancelScore: -4,
            warheadCancelMaxScore: -5,
            evaluationStartTimeSeconds: -6,
            evaluationIntervalSeconds: -7,
            historyCapacity: -8,
            eThresholds: null,
            dThresholds: null,
            cThresholds: null,
            bThresholds: null,
            aThresholds: null);
        AssertEqual(6, options.ZombieFullPressureCount, "负僵尸数量应回退到默认值");
        AssertEqual(300, options.ThreatTrendWindowSeconds, "负趋势窗口应回退到默认值");
        AssertEqual(120, options.MomentumWindowSeconds, "负动量窗口应回退到默认值");
        AssertEqual(5d, options.WarheadCancelScore, "负核弹取消分数应回退到默认值");
        AssertEqual(10d, options.WarheadCancelMaxScore, "负核弹最高分应回退到默认值");
        AssertEqual(391, options.EvaluationStartTimeSeconds, "负首次评估时间应回退到默认值");
        AssertEqual(30, options.EvaluationIntervalSeconds, "负评估间隔应回退到默认值");
        AssertEqual(20, options.HistoryCapacity, "负历史容量应回退到默认值");
    }

    private static void TheoreticalLevelsRespectAllTierThresholdBoundaries()
    {
        EvaluationOptions options = new EvaluationOptions();
        PopulationTier[] tiers =
        {
            PopulationTier.A,
            PopulationTier.B,
            PopulationTier.C,
            PopulationTier.D,
            PopulationTier.E,
        };

        foreach (PopulationTier tier in tiers)
        {
            IReadOnlyList<double> thresholds = options.GetThresholds(tier);
            for (int level = 0; level < thresholds.Count; level++)
            {
                double threshold = thresholds[level];
                AssertEqual(
                    level,
                    LevelResolver.ResolveTheoreticalLevel(tier, threshold, options),
                    $"{tier} 档达到 L{level} 阈值时等级错误");

                double belowThreshold = level == 0 ? -0.01d : threshold - 0.01d;
                int expectedBelowLevel = level == 0 ? 0 : level - 1;
                AssertEqual(
                    expectedBelowLevel,
                    LevelResolver.ResolveTheoreticalLevel(tier, belowThreshold, options),
                    $"{tier} 档低于 L{level} 阈值时等级错误");
            }
        }
    }

    private static void ScpPresenceUsesStartingCount()
    {
        (int Alive, double Expected)[] cases =
        {
            (4, 20d),
            (3, 15d),
            (2, 10d),
            (1, 5d),
            (0, 0d),
        };

        foreach ((int alive, double expected) in cases)
        {
            ResponseBreakdown breakdown = CalculateBreakdown(
                CreateSnapshot(startingScpCount: 4, mainScpAlive: alive));
            AssertNear(expected, breakdown.ScpPresence, "SCP Presence 分数错误");
        }

        ResponseBreakdown zeroStart = CalculateBreakdown(
            CreateSnapshot(startingScpCount: 0, mainScpAlive: 4));
        AssertNear(0d, zeroStart.ScpPresence, "开局 SCP 数为零时 Presence 应为零");
    }

    private static void ScpHealthUsesValidMainScpData()
    {
        ResponseBreakdown full = CalculateBreakdown(CreateSnapshot(
            startingScpCount: 1,
            mainScpAlive: 1,
            scpStates: new[] { new ScpSnapshot("SCP-173", true, 100, 100) }));
        AssertNear(10d, full.ScpHealth, "满血 SCP Health 应为满分");

        ResponseBreakdown half = CalculateBreakdown(CreateSnapshot(
            startingScpCount: 1,
            mainScpAlive: 1,
            scpStates: new[] { new ScpSnapshot("SCP-096", true, 50, 100) }));
        AssertNear(5d, half.ScpHealth, "半血 SCP Health 分数错误");

        ResponseBreakdown critical = CalculateBreakdown(CreateSnapshot(
            startingScpCount: 1,
            mainScpAlive: 1,
            scpStates: new[] { new ScpSnapshot("SCP-049", true, 1, 100) }));
        AssertNear(0.1d, critical.ScpHealth, "极残 SCP Health 分数错误");

        ResponseBreakdown hume = CalculateBreakdown(CreateSnapshot(
            startingScpCount: 1,
            mainScpAlive: 1,
            scpStates: new[] { new ScpSnapshot("SCP-939", true, 50, 100, 25, 50) }));
        AssertNear(5d, hume.ScpHealth, "Hume 应计入 SCP Health");

        ResponseBreakdown excludes079 = CalculateBreakdown(CreateSnapshot(
            startingScpCount: 2,
            mainScpAlive: 2,
            scpStates: new[]
            {
                new ScpSnapshot("SCP-173", true, 100, 100),
                new ScpSnapshot("SCP-079", true, 100, 100, isScp079: true, healthDataUnavailable: false),
            }));
        AssertNear(5d, excludes079.ScpHealth, "SCP-079 不应计入普通 Health");

        ResponseBreakdown skipsInvalidEntries = CalculateBreakdown(CreateSnapshot(
            startingScpCount: 3,
            mainScpAlive: 3,
            scpStates: new[]
            {
                new ScpSnapshot("SCP-173", true, 100, 100),
                new ScpSnapshot("SCP-096", true, 100, 0, 0, 0),
                new ScpSnapshot("SCP-049", true, 100, 100, healthDataUnavailable: true),
            }));
        AssertNear(10d / 3d, skipsInvalidEntries.ScpHealth, "无效或不可用 Health 数据应跳过单项");
    }

    private static void ScpHealthHandlesDeadAndZeroMaximum()
    {
        ResponseBreakdown deadScp = CalculateBreakdown(CreateSnapshot(
            startingScpCount: 4,
            mainScpAlive: 3,
            scpStates: new[]
            {
                new ScpSnapshot("SCP-173", false, 100d, 100d),
                new ScpSnapshot("SCP-096", true, 100d, 100d),
                new ScpSnapshot("SCP-049", true, 100d, 100d),
                new ScpSnapshot("SCP-939", true, 100d, 100d),
            }));
        AssertNear(7.5d, deadScp.ScpHealth, "已死亡 SCP 不应继续贡献 Health 分数");

        ResponseBreakdown hpOnly = CalculateBreakdown(CreateSnapshot(
            startingScpCount: 1,
            mainScpAlive: 1,
            scpStates: new[]
            {
                new ScpSnapshot("SCP-173", true, 100d, 100d, 0d, 0d),
            }));
        AssertNear(10d, hpOnly.ScpHealth, "Hume 为零时 HP 应正常参与 Health 计算");

        ResponseBreakdown zeroMaximum = CalculateBreakdown(CreateSnapshot(
            startingScpCount: 2,
            mainScpAlive: 2,
            scpStates: new[]
            {
                new ScpSnapshot("SCP-173", true, 0d, 0d, 0d, 0d, healthDataUnavailable: true),
                new ScpSnapshot("SCP-096", true, 100d, 100d),
            }));
        AssertNear(5d, zeroMaximum.ScpHealth, "最大生命和 Hume 均为零的实体应跳过且不除零");
        AssertFinite(zeroMaximum.ScpHealth, "零最大值不能产生 NaN 或 Infinity");
    }

    private static void ZombiePressureUsesConfiguredFullPressure()
    {
        (int Count, double Expected)[] cases =
        {
            (0, 0d),
            (3, 2d),
            (6, 4d),
            (12, 4d),
        };

        foreach ((int count, double expected) in cases)
        {
            ResponseBreakdown breakdown = CalculateBreakdown(
                CreateSnapshot(scp0492Count: count));
            AssertNear(expected, breakdown.ZombiePressure, "049-2 压力分数错误");
        }
    }

    private static void ZombiePressureCoversEveryCount()
    {
        double[] expected =
        {
            0d,
            2d / 3d,
            4d / 3d,
            2d,
            8d / 3d,
            10d / 3d,
            4d,
            4d,
            4d,
            4d,
            4d,
            4d,
            4d,
        };

        for (int count = 0; count < expected.Length; count++)
        {
            ResponseBreakdown breakdown = CalculateBreakdown(CreateSnapshot(scp0492Count: count));
            AssertNear(expected[count], breakdown.ZombiePressure, $"049-2 数量 {count} 的压力分数错误");
        }
    }

    private static void Scp079PressureUsesTierMapping()
    {
        (bool Present, int Tier, double Expected)[] cases =
        {
            (false, 0, 0d),
            (true, 1, 0d),
            (true, 2, 1.5d),
            (true, 3, 3d),
            (true, 4, 4.5d),
            (true, 5, 6d),
        };

        foreach ((bool present, int tier, double expected) in cases)
        {
            ResponseBreakdown breakdown = CalculateBreakdown(CreateSnapshot(
                scp079Present: present,
                scp079Tier: tier));
            AssertNear(expected, breakdown.Scp079Pressure, "SCP-079 压力分数错误");
        }
    }

    private static void InvalidScp079TierIsClampedSafely()
    {
        RoundSnapshot highTier = CreateSnapshot(
            scp079Present: true,
            scp079Tier: 99);
        ResponseBreakdown highTierScore = CalculateBreakdown(highTier);
        AssertEqual(5, highTier.Scp079Tier, "超过 5 的 SCP-079 Tier 应 Clamp 到 5");
        AssertNear(6d, highTierScore.Scp079Pressure, "Clamp 到 5 后 SCP-079 压力应为 6");

        RoundSnapshot lowTier = CreateSnapshot(
            scp079Present: true,
            scp079Tier: -1);
        ResponseBreakdown lowTierScore = CalculateBreakdown(lowTier);
        AssertEqual(0, lowTier.Scp079Tier, "低于 0 的 SCP-079 Tier 应 Clamp 到 0");
        AssertNear(0d, lowTierScore.Scp079Pressure, "Clamp 到 0 的 SCP-079 压力应为零");
    }

    private static void FoundationCombatPressureUsesExactShareBoundaries()
    {
        (int Foundation, int Hostile, double ExpectedShare, double ExpectedPressure)[] cases =
        {
            (5000, 5000, 0.5d, 0d),
            (4999, 5001, 0.4999d, 3d),
            (4000, 6000, 0.4d, 3d),
            (3999, 6001, 0.3999d, 6d),
            (3000, 7000, 0.3d, 6d),
            (2999, 7001, 0.2999d, 10d),
            (2000, 8000, 0.2d, 10d),
            (1999, 8001, 0.1999d, 12d),
            (1000, 9000, 0.1d, 12d),
            (999, 9001, 0.0999d, 14d),
        };

        foreach ((int foundation, int hostile, double expectedShare, double expectedPressure) in cases)
        {
            ResponseBreakdown breakdown = CalculateBreakdown(CreateSnapshot(
                foundationCombatants: foundation,
                chaosCombatants: hostile));
            AssertNear(expectedShare, breakdown.FoundationCombatShare, "Foundation Combat 占比错误");
            AssertNear(expectedPressure, breakdown.CombatPressure, "Foundation Combat 压力边界错误");
        }

        ResponseBreakdown noCombat = CalculateBreakdown(CreateSnapshot());
        AssertNear(1d, noCombat.FoundationCombatShare, "无 Combatant 时 Foundation 占比应按一处理");
        AssertNear(0d, noCombat.CombatPressure, "无 Combatant 时 Combat 压力应为零");
    }

    private static void ScpCombatEquivalentUsesFloatingPoint()
    {
        (int MainScp, int Zombies, double Expected)[] cases =
        {
            (3, 0, 3d),
            (3, 3, 4d),
            (3, 6, 5d),
            (2, 4, 2d + 4d / 3d),
        };

        foreach ((int mainScp, int zombies, double expected) in cases)
        {
            ResponseBreakdown breakdown = CalculateBreakdown(CreateSnapshot(
                mainScpAlive: mainScp,
                scp0492Count: zombies));
            AssertNear(expected, breakdown.ScpCombatEquivalent, "SCP Combat Equivalent 浮点折算错误");
        }
    }

    private static void SpectatorPressureUsesExactRatioBoundaries()
    {
        (int Eligible, int Online, double ExpectedRatio, double ExpectedPressure)[] cases =
        {
            (999, 10000, 0.0999d, 0d),
            (1, 10, 0.1d, 1d),
            (1999, 10000, 0.1999d, 1d),
            (1, 5, 0.2d, 2d),
            (2999, 10000, 0.2999d, 2d),
            (3, 10, 0.3d, 3d),
            (3999, 10000, 0.3999d, 3d),
            (2, 5, 0.4d, 4d),
            (4999, 10000, 0.4999d, 4d),
            (1, 2, 0.5d, 6d),
        };

        foreach ((int eligible, int online, double expectedRatio, double expectedPressure) in cases)
        {
            ResponseBreakdown breakdown = CalculateBreakdown(CreateSnapshot(
                currentOnlinePlayers: online,
                eligibleSpectators: eligible));
            AssertNear(expectedRatio, breakdown.SpectatorRatio, "Spectator 比例错误");
            AssertNear(expectedPressure, breakdown.SpectatorPressure, "Spectator 压力边界错误");
        }

        ResponseBreakdown noOnline = CalculateBreakdown(CreateSnapshot(eligibleSpectators: 5));
        AssertNear(0d, noOnline.SpectatorRatio, "在线人数为零时 Spectator 比例应为零");
    }

    private static void ReinforcementFailureUsesCompletedWavesAndStrictBoundaries()
    {
        (int Surviving, double Expected)[] cases =
        {
            (100, 0d),
            (76, 0d),
            (75, 4d),
            (51, 4d),
            (50, 8d),
            (26, 8d),
            (25, 12d),
            (1, 12d),
            (0, 15d),
        };

        foreach ((int surviving, double expected) in cases)
        {
            MajorWaveSnapshot wave = CreateWave(
                startingCount: 100,
                survivingCount: surviving,
                isEvaluationComplete: true,
                baseFailureScore: 20d);
            ResponseBreakdown breakdown = CalculateBreakdown(CreateSnapshot(
                majorWaveHistory: new[] { wave }));
            AssertNear(expected, breakdown.ReinforcementFailure, "波次存活率基础失败分数错误");
        }

        MajorWaveSnapshot incompleteWave = CreateWave(
            startingCount: 100,
            survivingCount: 0,
            isEvaluationComplete: false,
            baseFailureScore: 20d);
        ResponseBreakdown incomplete = CalculateBreakdown(CreateSnapshot(
            majorWaveHistory: new[] { incompleteWave }));
        AssertNear(0d, incomplete.ReinforcementFailure, "未完成波次不得提前计入失败分");

        MajorWaveSnapshot zeroStartingWave = CreateWave(
            startingCount: 0,
            survivingCount: 0,
            isEvaluationComplete: true,
            baseFailureScore: 20d);
        ResponseBreakdown noAvailableWave = CalculateBreakdown(CreateSnapshot(
            majorWaveHistory: new[] { zeroStartingWave }));
        AssertNear(0d, noAvailableWave.ReinforcementFailure, "无有效起始人数波次应视为不可用");
    }

    private static void ChaosWaveDoesNotCountAsFoundationFailure()
    {
        MajorWaveSnapshot chaosWave = CreateWave(
            startingCount: 6,
            survivingCount: 0,
            isEvaluationComplete: true,
            baseFailureScore: 0d,
            faction: "ChaosWave");
        ResponseBreakdown breakdown = CalculateBreakdown(CreateSnapshot(
            majorWaveHistory: new[] { chaosWave }));
        AssertNear(0d, breakdown.ReinforcementFailure, "Chaos 波次不得贡献 Foundation Reinforcement Failure");

        ConCrisisDetector detector = new ConCrisisDetector();
        RoundSnapshot snapshot = CreateSnapshot(majorWaveHistory: new[]
        {
            CreateWave(6, 6, true, 0d, faction: "NtfWave"),
            chaosWave,
        });
        DlrcEvaluationResult result = CreateResult(snapshot);
        CrisisState state = new CrisisState();
        detector.Detect(snapshot, result, state, new CrisisContext());
        AssertTrue(!state.ContainmentBaselineEquivalent.HasValue, "Chaos 波次不得建立 CON Foundation baseline");
    }

    private static void DirectorRollbackReleasesBusyState()
    {
        EventDirector director = CreateDirectorForLifecycle(
            CreateDirectorDefinition("rollback-release", EventCategory.Support, EventSource.Chaos, EventResponseLevel.L2, 1));
        DirectorCycle cycle = SelectDirectorCycle(director, 901, Utc(22, 0));

        AssertTrue(director.Advance(EventLifecycleState.Prepared, false), "Prepare 失败必须进入 Failed");
        AssertTrue(director.Advance(EventLifecycleState.RolledBack, true), "失败周期必须允许回滚");
        AssertTrue(!director.IsBusy, "Rollback 后必须释放 IsBusy");
        AssertTrue(director.CurrentCycle is null, "Rollback 后必须释放 CurrentCycle");
        AssertTrue(director.SelectCycle(CreateDirectorContext(
            CreateCrisisResult(CreateSnapshot(roundId: 902), 3, FoundationStrength.STRONG),
            null)) is not null, "Rollback 后下一周期必须可以创建");
        _ = cycle;
    }

    private static void ReinforcementFailureAddsConsecutiveFailureBonus()
    {
        DateTime start = new DateTime(2026, 8, 23, 12, 0, 0, DateTimeKind.Utc);
        MajorWaveSnapshot previous = CreateWave(
            startingCount: 100,
            survivingCount: 25,
            isEvaluationComplete: true,
            baseFailureScore: 0d,
            startedAt: start,
            evaluatedAt: start.AddSeconds(120));
        MajorWaveSnapshot current = CreateWave(
            startingCount: 100,
            survivingCount: 50,
            isEvaluationComplete: true,
            baseFailureScore: 0d,
            startedAt: start.AddMinutes(2),
            evaluatedAt: start.AddMinutes(4));

        ResponseBreakdown breakdown = CalculateBreakdown(CreateSnapshot(
            majorWaveHistory: new[] { current, previous }));
        AssertNear(13d, breakdown.ReinforcementFailure, "连续高失败波次 Bonus 应加到当前基础失败分");
        AssertNear(0.5d, breakdown.EvaluatedWaveSurvivalRatio!.Value, "当前波次存活率审计字段错误");
        AssertNear(8d, breakdown.EvaluatedWaveBaseFailure!.Value, "当前波次基础失败审计字段错误");
        AssertNear(12d, breakdown.PreviousEvaluatedWaveBaseFailure!.Value, "上一波基础失败审计字段错误");
        AssertEqual(100, breakdown.EvaluatedWaveStartingCount!.Value, "当前波次起始人数审计字段错误");
        AssertEqual(50, breakdown.EvaluatedWaveSurvivingCount!.Value, "当前波次存活人数审计字段错误");

        MajorWaveSnapshot catastrophicPrevious = CreateWave(
            startingCount: 100,
            survivingCount: 0,
            isEvaluationComplete: true,
            baseFailureScore: 0d,
            startedAt: start,
            evaluatedAt: start.AddSeconds(120));
        MajorWaveSnapshot catastrophicCurrent = CreateWave(
            startingCount: 100,
            survivingCount: 0,
            isEvaluationComplete: true,
            baseFailureScore: 0d,
            startedAt: start.AddMinutes(2),
            evaluatedAt: start.AddMinutes(4));
        ResponseBreakdown capped = CalculateBreakdown(CreateSnapshot(
            majorWaveHistory: new[] { catastrophicPrevious, catastrophicCurrent }));
        AssertNear(20d, capped.ReinforcementFailure, "连续团灭失败分应封顶到 20");
    }

    private static void ImmatureWaveDoesNotOverrideMatureWave()
    {
        DateTime now = new DateTime(2026, 8, 23, 12, 0, 0, DateTimeKind.Utc);
        MajorWaveSnapshot matureWave = CreateWave(
            startingCount: 100,
            survivingCount: 100,
            isEvaluationComplete: true,
            baseFailureScore: 0d,
            startedAt: now.AddMinutes(-4),
            evaluatedAt: now.AddMinutes(-2));
        MajorWaveSnapshot immatureWave = CreateWave(
            startingCount: 100,
            survivingCount: 0,
            isEvaluationComplete: false,
            baseFailureScore: 15d,
            startedAt: now.AddMinutes(-1));

        ResponseBreakdown breakdown = CalculateBreakdown(CreateSnapshot(
            timestamp: now,
            majorWaveHistory: new[] { matureWave, immatureWave }));
        AssertNear(0d, breakdown.ReinforcementFailure, "未成熟波次不得覆盖最近已成熟波次");
        AssertEqual(100, breakdown.EvaluatedWaveStartingCount!.Value, "应使用成熟波次的起始人数");
        AssertEqual(100, breakdown.EvaluatedWaveSurvivingCount!.Value, "应使用成熟波次的存活人数");
    }

    private static void TimePressureUsesExactBoundaries()
    {
        (int Seconds, double Expected)[] cases =
        {
            (9 * 60 + 59, 0d),
            (10 * 60, 2d),
            (15 * 60 - 1, 2d),
            (15 * 60, 4d),
            (20 * 60 - 1, 4d),
            (20 * 60, 6d),
            (25 * 60 - 1, 6d),
            (25 * 60, 8d),
            (30 * 60 - 1, 8d),
            (30 * 60, 10d),
        };

        foreach ((int seconds, double expected) in cases)
        {
            ResponseBreakdown breakdown = CalculateBreakdown(CreateSnapshot(
                roundElapsedTime: TimeSpan.FromSeconds(seconds)));
            AssertNear(expected, breakdown.TimePressure, "时间压力边界错误");
        }
    }

    private static void StrategicHazardCountsOnlyCancellations()
    {
        (int Cancellations, double Expected)[] cases =
        {
            (0, 0d),
            (1, 5d),
            (2, 10d),
        };

        foreach ((int cancellations, double expected) in cases)
        {
            ResponseBreakdown breakdown = CalculateBreakdown(CreateSnapshot(
                warheadUnlocked: true,
                warheadActive: true,
                warheadDetonated: true,
                warheadCancellationCount: cancellations));
            AssertNear(expected, breakdown.StrategicHazard, "核弹战略风险分数错误");
        }
    }

    private static void ResponseScoreClampsAndPreservesPersistentAdjustment()
    {
        MajorWaveSnapshot previous = CreateWave(
            startingCount: 100,
            survivingCount: 0,
            isEvaluationComplete: true,
            baseFailureScore: 0d,
            startedAt: new DateTime(2026, 8, 23, 12, 0, 0, DateTimeKind.Utc),
            evaluatedAt: new DateTime(2026, 8, 23, 12, 2, 0, DateTimeKind.Utc));
        MajorWaveSnapshot current = CreateWave(
            startingCount: 100,
            survivingCount: 0,
            isEvaluationComplete: true,
            baseFailureScore: 0d,
            startedAt: new DateTime(2026, 8, 23, 12, 2, 0, DateTimeKind.Utc),
            evaluatedAt: new DateTime(2026, 8, 23, 12, 4, 0, DateTimeKind.Utc));
        RoundSnapshot maximumSnapshot = CreateSnapshot(
            startingScpCount: 1,
            mainScpAlive: 1,
            scpStates: new[] { new ScpSnapshot("SCP-173", true, 100, 100) },
            scp0492Count: 6,
            scp079Present: true,
            scp079Tier: 5,
            currentOnlinePlayers: 2,
            eligibleSpectators: 1,
            roundElapsedTime: TimeSpan.FromMinutes(30),
            warheadCancellationCount: 2,
            majorWaveHistory: new[] { previous, current });

        ResponseScoreResult aboveMaximum = ResponseScoreCalculator.Calculate(
            maximumSnapshot,
            new EvaluationOptions(),
            persistentAdjustment: 25d);
        AssertNear(100d, aboveMaximum.NaturalResponseScore, "最大场景 Natural 总分应为 100");
        AssertNear(25d, aboveMaximum.PersistentAdjustment, "结果应保留原始持久调整值");
        AssertNear(100d, aboveMaximum.EffectiveResponseScore, "有效总分应封顶到 100");
        AssertNear(100d, aboveMaximum.Breakdown.NaturalTotal, "Breakdown NaturalTotal 应与结果一致");
        AssertNear(25d, aboveMaximum.Breakdown.PersistentAdjustment, "Breakdown 调整值应与结果一致");
        AssertNear(100d, aboveMaximum.Breakdown.EffectiveTotal, "Breakdown EffectiveTotal 应与结果一致");

        ResponseScoreResult belowMinimum = ResponseScoreCalculator.Calculate(
            maximumSnapshot,
            new EvaluationOptions(),
            persistentAdjustment: -200d);
        AssertNear(0d, belowMinimum.EffectiveResponseScore, "有效总分应封底到 0");

        ResponseScoreResult noDoubleAdjustment = ResponseScoreCalculator.Calculate(
            CreateSnapshot(roundElapsedTime: TimeSpan.FromMinutes(10)),
            new EvaluationOptions(),
            persistentAdjustment: 3d);
        AssertNear(2d, noDoubleAdjustment.NaturalResponseScore, "基础总分错误");
        AssertNear(3d, noDoubleAdjustment.PersistentAdjustment, "持久调整原始值错误");
        AssertNear(5d, noDoubleAdjustment.EffectiveResponseScore, "持久调整不应被重复相加");
    }

    private static void ThreatTrendUsesHistoryBoundaries()
    {
        EvaluationOptions options = new EvaluationOptions();
        DateTime now = new DateTime(2026, 8, 23, 12, 10, 0, DateTimeKind.Utc);
        DateTime target = now.AddSeconds(-options.ThreatTrendWindowSeconds);

        ControlAssessment insufficient = AssessControl(
            CreateThreatSnapshot(now, 0d),
            new EvaluationHistory(),
            options);
        AssertEqual(ThreatTrend.INSUFFICIENT, insufficient.ThreatTrend, "历史不足时 Threat Trend 错误");
        AssertEqual(null, insufficient.FiveMinutesAgoThreat, "历史不足时旧 Threat 应为空");
        AssertNear(0d, insufficient.ThreatDelta, "历史不足时 Threat Delta 应为零");

        ControlAssessment improving = AssessThreatTrend(now, target, 0d, 50d);
        AssertEqual(ThreatTrend.IMPROVING, improving.ThreatTrend, "delta=-5 边界应为 IMPROVING");
        AssertNear(-5d, improving.ThreatDelta, "IMPROVING 的 Threat Delta 错误");

        ControlAssessment worsening = AssessThreatTrend(now, target, 50d, 0d);
        AssertEqual(ThreatTrend.WORSENING, worsening.ThreatTrend, "delta=+5 边界应为 WORSENING");
        AssertNear(5d, worsening.ThreatDelta, "WORSENING 的 Threat Delta 错误");

        ControlAssessment stalledHigh = AssessThreatTrend(now, target, 100d, 60d);
        AssertEqual(ThreatTrend.STALLED_HIGH, stalledHigh.ThreatTrend, "高 Threat 且小幅变化应为 STALLED_HIGH");

        ControlAssessment stable = AssessThreatTrend(now, target, 0d, 0d);
        AssertEqual(ThreatTrend.STABLE, stable.ThreatTrend, "小幅低 Threat 变化应为 STABLE");
    }

    private static void FoundationStrengthUsesExactBoundaries()
    {
        (int Foundation, int Hostile, FoundationStrength Expected)[] cases =
        {
            (45, 55, FoundationStrength.STRONG),
            (4499, 5501, FoundationStrength.ADEQUATE),
            (30, 70, FoundationStrength.ADEQUATE),
            (2999, 7001, FoundationStrength.WEAK),
            (15, 85, FoundationStrength.WEAK),
            (1499, 8501, FoundationStrength.CRITICAL),
        };

        foreach ((int foundation, int hostile, FoundationStrength expected) in cases)
        {
            RoundSnapshot snapshot = CreateSnapshot(
                foundationCombatants: foundation,
                chaosCombatants: hostile);
            ControlAssessment assessment = AssessControl(snapshot);
            AssertEqual(expected, assessment.FoundationStrength, "Foundation Strength 占比边界错误");
        }
    }

    private static void WavePerformanceUsesCompletedWaveBoundaries()
    {
        DateTime now = new DateTime(2026, 8, 23, 12, 0, 0, DateTimeKind.Utc);
        (MajorWaveSnapshot Wave, WavePerformance Expected)[] cases =
        {
            (CreateWave(100, 100, true, 0d, now), WavePerformance.GOOD),
            (CreateWave(100, 50, true, 8d, now), WavePerformance.NEUTRAL),
            (CreateWave(100, 25, true, 12d, now), WavePerformance.POOR),
            (CreateWave(100, 80, true, 0d, now, isCatastrophic: true), WavePerformance.CATASTROPHIC),
            (CreateWave(100, 0, true, 15d, now, isCatastrophic: false), WavePerformance.CATASTROPHIC),
        };

        foreach ((MajorWaveSnapshot wave, WavePerformance expected) in cases)
        {
            ControlAssessment assessment = AssessControl(CreateSnapshot(
                majorWaveHistory: new[] { wave }));
            AssertEqual(expected, assessment.WavePerformance, "Wave Performance 边界错误");
        }

        ControlAssessment noCompletedWave = AssessControl(CreateSnapshot(
            majorWaveHistory: new[] { CreateWave(100, 0, false, 15d, now) }));
        AssertEqual(WavePerformance.NEUTRAL, noCompletedWave.WavePerformance, "无已完成波次应为 NEUTRAL");
    }

    private static void BattlefieldMomentumUsesRecentLossBoundaries()
    {
        ControlAssessment positive = AssessControl(CreateSnapshot(
            recentFoundationDeaths120s: 1,
            recentHostileDeaths120s: 3));
        AssertEqual(
            BattlefieldMomentum.FOUNDATION_POSITIVE,
            positive.BattlefieldMomentum,
            "敌方损失达到 3 且领先 2 时应为正面动量");

        ControlAssessment negative = AssessControl(CreateSnapshot(
            recentFoundationDeaths120s: 3,
            recentHostileDeaths120s: 1));
        AssertEqual(
            BattlefieldMomentum.FOUNDATION_NEGATIVE,
            negative.BattlefieldMomentum,
            "Foundation 损失达到 3 且领先 2 时应为负面动量");

        ControlAssessment oneToZero = AssessControl(CreateSnapshot(
            recentFoundationDeaths120s: 0,
            recentHostileDeaths120s: 1));
        AssertEqual(
            BattlefieldMomentum.NEUTRAL,
            oneToZero.BattlefieldMomentum,
            "1 比 0 不得产生正面动量");
    }

    private static void ControlStateUsesFixedScenarios()
    {
        DateTime now = new DateTime(2026, 8, 23, 12, 10, 0, DateTimeKind.Utc);
        EvaluationOptions options = new EvaluationOptions();
        DateTime target = now.AddSeconds(-options.ThreatTrendWindowSeconds);

        EvaluationHistory advantageHistory = new EvaluationHistory();
        advantageHistory.Add(CreateResult(CreateThreatSnapshot(target, 100d)));
        ControlAssessment advantage = AssessControl(
            CreateSnapshot(
                timestamp: now,
                startingScpCount: 1,
                mainScpAlive: 1,
                scpStates: new[] { new ScpSnapshot("SCP-173", true, 0d, 100d) },
                foundationCombatants: 45,
                chaosCombatants: 54,
                recentFoundationDeaths120s: 1,
                recentHostileDeaths120s: 3,
                majorWaveHistory: new[] { CreateWave(100, 100, true, 0d, now.AddSeconds(-1)) }),
            advantageHistory,
            options);
        AssertEqual(ControlState.ADVANTAGE, advantage.ControlState, "明显优势场景应为 ADVANTAGE");
        AssertEqual(4, advantage.PositiveSignals, "明显优势场景正面信号数量错误");
        AssertEqual(0, advantage.NegativeSignals, "明显优势场景不应有负面信号");
        AssertEqual(2, advantage.ControlLevelCap, "ADVANTAGE 上限错误");

        ControlAssessment controlled = AssessControl(CreateSnapshot(
            foundationCombatants: 40,
            chaosCombatants: 60));
        AssertEqual(ControlState.CONTROLLED, controlled.ControlState, "普通拉锯场景应为 CONTROLLED");
        AssertEqual(0, controlled.PositiveSignals, "普通拉锯场景正面信号数量错误");
        AssertEqual(0, controlled.NegativeSignals, "普通拉锯场景负面信号数量错误");

        ControlAssessment uncontrolled = AssessControl(CreateSnapshot(
            foundationCombatants: 20,
            chaosCombatants: 80,
            majorWaveHistory: new[] { CreateWave(100, 25, true, 12d, now) }));
        AssertEqual(ControlState.UNCONTROLLED, uncontrolled.ControlState, "开始失控场景应为 UNCONTROLLED");
        AssertEqual(2, uncontrolled.NegativeSignals, "开始失控场景负面信号数量错误");

        EvaluationHistory severeHistory = new EvaluationHistory();
        severeHistory.Add(CreateResult(CreateSnapshot(
            timestamp: target,
            startingScpCount: 2,
            mainScpAlive: 1)));
        ControlAssessment severe = AssessControl(CreateSnapshot(
            timestamp: now,
            startingScpCount: 2,
            mainScpAlive: 2,
            foundationCombatants: 9,
            chaosCombatants: 91,
            majorWaveHistory: new[] { CreateWave(100, 25, true, 12d, now) }), severeHistory, options);
        AssertEqual(ControlState.UNCONTROLLED, severe.ControlState, "严重失控但未满足硬条件时仍应为 UNCONTROLLED");
        AssertTrue(!severe.CollapseConditionA, "严重失控场景不应满足 Collapse A");
        AssertTrue(!severe.CollapseConditionB, "Natural Score 不足时不应满足 Collapse B");
        AssertTrue(!severe.CollapseConditionC, "单次失败波次不应满足 Collapse C");

        ControlAssessment noFoundation = AssessControl(CreateSnapshot(
            startingScpCount: 1,
            mainScpAlive: 1));
        AssertEqual(ControlState.COLLAPSE, noFoundation.ControlState, "Foundation=0 且 Threat>0 应为 COLLAPSE");
        AssertTrue(noFoundation.CollapseConditionA, "Foundation=0 且 Threat>0 应命中 Collapse A");

        ControlAssessment consecutiveCatastrophic = AssessControl(CreateSnapshot(
            foundationCombatants: 50,
            chaosCombatants: 50,
            majorWaveHistory: new[]
            {
                CreateWave(100, 0, true, 15d, now.AddMinutes(-4)),
                CreateWave(100, 0, true, 15d, now.AddMinutes(-2)),
            }));
        AssertEqual(ControlState.COLLAPSE, consecutiveCatastrophic.ControlState, "连续两波团灭且 Threat 非改善应为 COLLAPSE");
        AssertTrue(consecutiveCatastrophic.CollapseConditionC, "连续两波团灭应命中 Collapse C");
    }

    private static void CollapseConditionBIsTriggeredInIsolation()
    {
        EvaluationOptions options = new EvaluationOptions();
        DateTime now = new DateTime(2026, 8, 23, 12, 10, 0, DateTimeKind.Utc);
        DateTime target = now.AddSeconds(-options.ThreatTrendWindowSeconds);
        EvaluationHistory history = new EvaluationHistory();
        history.Add(CreateResult(CreateSnapshot(
            timestamp: target,
            startingScpCount: 1,
            mainScpAlive: 1,
            scpStates: new[] { new ScpSnapshot("SCP-173", true, 100d, 100d) },
            foundationCombatants: 1,
            chaosCombatants: 10)));

        RoundSnapshot snapshot = CreateSnapshot(
            timestamp: now,
            startingScpCount: 1,
            mainScpAlive: 1,
            scpStates: new[] { new ScpSnapshot("SCP-173", true, 100d, 100d) },
            scp0492Count: 6,
            scp079Present: true,
            scp079Tier: 5,
            roundElapsedTime: TimeSpan.FromMinutes(30),
            foundationCombatants: 1,
            chaosCombatants: 10,
            warheadCancellationCount: 2,
            majorWaveHistory: new[] { CreateWave(100, 0, true, 15d, now) });
        ResponseScoreResult score = ResponseScoreCalculator.Calculate(snapshot, options);
        ControlAssessment assessment = ControlEvaluator.Assess(snapshot, score, history, options);

        AssertTrue(snapshot.FoundationCombatants > 0, "Collapse B 回归场景必须让 Collapse A 失效");
        AssertTrue(score.Breakdown.FoundationCombatShare < 0.10d, "Collapse B 回归场景 Foundation 占比应低于 10%");
        AssertTrue(score.NaturalResponseScore >= 65d, "Collapse B 回归场景 Natural Score 应达到 65");
        AssertEqual(ThreatTrend.WORSENING, assessment.ThreatTrend, "Collapse B 回归场景应为 WORSENING");
        AssertTrue(!assessment.CollapseConditionA, "Collapse B 回归场景不得命中 Collapse A");
        AssertTrue(assessment.CollapseConditionB, "Collapse B 回归场景必须命中 Collapse B");
        AssertTrue(!assessment.CollapseConditionC, "Collapse B 回归场景不得命中 Collapse C");
        AssertEqual(ControlState.COLLAPSE, assessment.ControlState, "Collapse B 回归场景应为 COLLAPSE");
    }

    private static void CollapseBRequiresNaturalScore()
    {
        EvaluationOptions options = new EvaluationOptions();
        DateTime now = new DateTime(2026, 8, 23, 12, 10, 0, DateTimeKind.Utc);
        DateTime target = now.AddSeconds(-options.ThreatTrendWindowSeconds);
        EvaluationHistory history = new EvaluationHistory();
        history.Add(CreateResult(CreateSnapshot(
            timestamp: target,
            foundationCombatants: 10,
            chaosCombatants: 0)));

        ResponseScoreResult score = CreateSyntheticScore(
            naturalScore: 60d,
            effectiveScore: 60d,
            scpThreatTotal: 10d,
            foundationCombatShare: 0.09d);
        ControlAssessment assessment = ControlEvaluator.Assess(
            CreateSnapshot(
                timestamp: now,
                foundationCombatants: 1,
                chaosCombatants: 10),
            score,
            history,
            options);

        AssertEqual(ThreatTrend.WORSENING, assessment.ThreatTrend, "低 Foundation 回归场景应为 WORSENING");
        AssertTrue(!assessment.CollapseConditionA, "Foundation 非零时不得命中 Collapse A");
        AssertTrue(!assessment.CollapseConditionB, "Natural Score 低于 65 时不得命中 Collapse B");
        AssertTrue(assessment.ControlState != ControlState.COLLAPSE, "低 Natural Score 不得单凭 Foundation 低判定 COLLAPSE");
    }

    private static void ImprovingThreatBlocksCollapseC()
    {
        EvaluationOptions options = new EvaluationOptions();
        DateTime now = new DateTime(2026, 8, 23, 12, 10, 0, DateTimeKind.Utc);
        DateTime target = now.AddSeconds(-options.ThreatTrendWindowSeconds);
        EvaluationHistory history = new EvaluationHistory();
        DlrcEvaluationResult previous = DlrcEvaluator.EvaluateWithScore(
            CreateSnapshot(
                timestamp: target,
                foundationCombatants: 50,
                chaosCombatants: 50),
            new EvaluationHistory(),
            options,
            CreateSyntheticScore(10d, 10d, 10d, 0.50d));
        history.Add(previous);

        ControlAssessment assessment = ControlEvaluator.Assess(
            CreateSnapshot(
                timestamp: now,
                foundationCombatants: 50,
                chaosCombatants: 50,
                majorWaveHistory: new[]
                {
                    CreateWave(100, 0, true, 15d, now.AddMinutes(-4)),
                    CreateWave(100, 0, true, 15d, now.AddMinutes(-2)),
                }),
            CreateSyntheticScore(10d, 10d, 0d, 0.50d),
            history,
            options);

        AssertEqual(ThreatTrend.IMPROVING, assessment.ThreatTrend, "Threat 下降至少 5 时应为 IMPROVING");
        AssertTrue(!assessment.CollapseConditionC, "Threat Improving 时不得用 Collapse C 判定崩溃");
        AssertTrue(assessment.ControlState != ControlState.COLLAPSE, "Threat Improving 应阻止 Collapse C 造成崩溃");
    }

    private static void HighScoresRespectControlCaps()
    {
        EvaluationOptions options = new EvaluationOptions();
        ResponseScoreResult controlledScore = CreateSyntheticScore(95d, 95d, 0d, 0.50d);
        RoundSnapshot controlledSnapshot = CreateSnapshot(
            foundationCombatants: 50,
            chaosCombatants: 50);
        DlrcEvaluationResult controlled = DlrcEvaluator.EvaluateWithScore(
            controlledSnapshot,
            new EvaluationHistory(),
            options,
            controlledScore);
        AssertNear(95d, controlled.NaturalResponseScore, "Controlled 高分场景 NaturalScore 错误");
        AssertEqual(ControlState.CONTROLLED, controlled.ControlState, "高分 Controlled 场景状态错误");
        AssertEqual(3, controlled.FinalLevel, "Theoretical=5 且 CONTROLLED 时 Final 应为 L3");

        DateTime now = controlledSnapshot.Timestamp;
        DateTime target = now.AddSeconds(-options.ThreatTrendWindowSeconds);
        EvaluationHistory advantageHistory = new EvaluationHistory();
        advantageHistory.Add(DlrcEvaluator.EvaluateWithScore(
            CreateSnapshot(timestamp: target, foundationCombatants: 50, chaosCombatants: 50),
            new EvaluationHistory(),
            options,
            CreateSyntheticScore(10d, 10d, 10d, 0.50d)));
        ResponseScoreResult advantageScore = CreateSyntheticScore(95d, 95d, 0d, 0.50d);
        DlrcEvaluationResult advantage = DlrcEvaluator.EvaluateWithScore(
            CreateSnapshot(
                timestamp: now,
                foundationCombatants: 50,
                chaosCombatants: 50,
                recentFoundationDeaths120s: 1,
                recentHostileDeaths120s: 3),
            advantageHistory,
            options,
            advantageScore);
        AssertNear(95d, advantage.NaturalResponseScore, "Advantage 高分场景 NaturalScore 错误");
        AssertEqual(ControlState.ADVANTAGE, advantage.ControlState, "高分 Advantage 场景状态错误");
        AssertEqual(2, advantage.FinalLevel, "Theoretical=5 且 ADVANTAGE 时 Final 应为 L2");

        RoundSnapshot uncontrolledSnapshot = CreateSnapshot(
            foundationCombatants: 10,
            chaosCombatants: 90,
            majorWaveHistory: new[] { CreateWave(100, 25, true, 12d, now) });
        DlrcEvaluationResult uncontrolled = DlrcEvaluator.EvaluateWithScore(
            uncontrolledSnapshot,
            new EvaluationHistory(),
            options,
            CreateSyntheticScore(95d, 95d, 0d, 0.10d));
        AssertEqual(ControlState.UNCONTROLLED, uncontrolled.ControlState, "高分失控场景状态错误");
        AssertEqual(4, uncontrolled.FinalLevel, "Theoretical=5 且 UNCONTROLLED 时 Final 应为 L4");

        DlrcEvaluationResult collapse = DlrcEvaluator.EvaluateWithScore(
            CreateSnapshot(foundationCombatants: 0),
            new EvaluationHistory(),
            options,
            CreateSyntheticScore(95d, 95d, 10d, 0.50d));
        AssertEqual(ControlState.COLLAPSE, collapse.ControlState, "高分崩溃场景状态错误");
        AssertEqual(5, collapse.FinalLevel, "Theoretical=5 且 COLLAPSE 时 Final 应为 L5");

        DlrcEvaluationResult lowUncontrolled = DlrcEvaluator.EvaluateWithScore(
            uncontrolledSnapshot,
            new EvaluationHistory(),
            options,
            CreateSyntheticScore(22d, 22d, 0d, 0.10d));
        AssertEqual(1, lowUncontrolled.TheoreticalLevel, "Effective=22 的 C 档理论等级应为 L1");
        AssertEqual(1, lowUncontrolled.FinalLevel, "Theoretical=1 且 UNCONTROLLED 时 Final 应仍为 L1");
    }

    private static void LowTheoreticalLevelIsNotRaisedByCollapse()
    {
        DlrcEvaluationResult result = DlrcEvaluator.Evaluate(
            CreateSnapshot(
                startingScpCount: 1,
                mainScpAlive: 1,
                roundElapsedTime: TimeSpan.FromMinutes(15)),
            new EvaluationHistory(),
            new EvaluationOptions());

        AssertEqual(2, result.TheoreticalLevel, "低分 Collapse 场景理论等级应为 L2");
        AssertEqual(ControlState.COLLAPSE, result.ControlState, "低分场景应仍为 COLLAPSE");
        AssertEqual(2, result.FinalLevel, "Control 不得抬高低理论等级");
    }

    private static void SequentialEvaluationHasNoLevelLag()
    {
        EvaluationOptions options = new EvaluationOptions();
        DateTime firstTimestamp = new DateTime(2026, 8, 23, 12, 0, 0, DateTimeKind.Utc);
        EvaluationHistory history = new EvaluationHistory();
        DlrcEvaluationResult first = DlrcEvaluator.EvaluateWithScore(
            CreateSnapshot(
                timestamp: firstTimestamp,
                foundationCombatants: 10,
                chaosCombatants: 90,
                majorWaveHistory: new[] { CreateWave(100, 25, true, 12d, firstTimestamp) }),
            history,
            options,
            CreateSyntheticScore(75d, 75d, 0d, 0.10d));
        history.Add(first);

        DlrcEvaluationResult second = DlrcEvaluator.EvaluateWithScore(
            CreateSnapshot(
                timestamp: firstTimestamp.AddSeconds(30),
                foundationCombatants: 40,
                chaosCombatants: 60),
            history,
            options,
            CreateSyntheticScore(50d, 50d, 0d, 0.50d));

        AssertEqual("DLRC-C4", first.Code, "第一次评估应得到 C4");
        AssertEqual(ControlState.UNCONTROLLED, first.ControlState, "第一次评估应为 UNCONTROLLED");
        AssertEqual("DLRC-C2", second.Code, "第二次评估应直接从 C4 降到 C2");
        AssertEqual(2, second.FinalLevel, "第二次评估不得插入等级滞后");
    }

    private static void EvaluationHistoryMaintainsRingBufferContract()
    {
        DateTime start = new DateTime(2026, 8, 23, 12, 0, 0, DateTimeKind.Utc);
        EvaluationHistory history = new EvaluationHistory(2);
        history.Add(CreateResult(CreateSnapshot(roundId: 1, timestamp: start)));
        history.Add(CreateResult(CreateSnapshot(roundId: 2, timestamp: start.AddMinutes(1))));
        history.Add(CreateResult(CreateSnapshot(roundId: 3, timestamp: start.AddMinutes(2))));

        AssertEqual(2, history.Count, "Ring Buffer 超容量后 Count 错误");
        AssertEqual(2L, history.Items[0].RoundId, "Ring Buffer 未淘汰最旧结果");
        AssertEqual(3L, history.Items[1].RoundId, "Ring Buffer 最新结果顺序错误");
        AssertEqual(3L, history.LatestValid!.RoundId, "LatestValid 未返回最新有效结果");
        AssertReadOnly(history.Items, "EvaluationHistory.Items 应为只读集合");

        DlrcEvaluationResult? selected;
        AssertTrue(
            history.TryGetThreatAtOrBefore(start.AddMinutes(1).AddSeconds(30), out selected),
            "历史应能查询目标时间之前的最近结果");
        AssertTrue(selected is not null, "历史查询成功时结果不得为空");
        AssertEqual(2L, selected!.RoundId, "历史时间查询返回了错误结果");

        EvaluationHistory fallbackCapacity = new EvaluationHistory(0);
        for (int index = 0; index < 21; index++)
        {
            fallbackCapacity.Add(CreateResult(CreateSnapshot(
                roundId: index + 1,
                timestamp: start.AddSeconds(index))));
        }

        AssertEqual(20, fallbackCapacity.Count, "capacity<=0 时应回退到 20");
        history.Clear();
        AssertEqual(0, history.Count, "Clear 后 Count 应为零");
        AssertEqual(0, history.Items.Count, "Clear 后 Items 应为空");
        AssertEqual(null, history.LatestValid, "Clear 后 LatestValid 应为空");

        EvaluationHistory invalidOnly = new EvaluationHistory();
        DlrcEvaluationResult valid = CreateResult(CreateSnapshot());
        invalidOnly.Add(CreateInvalidResult(valid));
        AssertEqual(0, invalidOnly.Count, "失败结果不得发布到历史");
        invalidOnly.Add(valid);
        invalidOnly.Add(CreateInvalidResult(valid));
        AssertEqual(1, invalidOnly.Count, "失败结果不得覆盖有效历史");
    }

    private static void EvaluationHistoryRetainsExactlyTwentyEntries()
    {
        DateTime start = new DateTime(2026, 8, 23, 12, 0, 0, DateTimeKind.Utc);
        EvaluationHistory history = new EvaluationHistory(20);
        for (int index = 0; index < 25; index++)
        {
            history.Add(CreateResult(CreateSnapshot(
                roundId: index + 1,
                timestamp: start.AddSeconds(index * 30))));
        }

        AssertEqual(20, history.Count, "连续 25 次评估后历史必须保持 20 条");
        AssertEqual(6L, history.Items[0].RoundId, "Ring Buffer 应移除最老的 5 条记录");
        AssertEqual(25L, history.Items[19].RoundId, "Ring Buffer 应保留最新记录");

        DlrcEvaluationResult? selected;
        AssertTrue(
            history.TryGetThreatAtOrBefore(start.AddMinutes(5), out selected),
            "保留的历史应能查询五分钟附近记录");
        AssertTrue(selected is not null, "五分钟附近查询结果不得为空");
        AssertEqual(11L, selected!.RoundId, "五分钟查询应返回最近且不晚于目标时间的记录");
    }

    private static void EvaluationDoesNotPublishToHistory()
    {
        EvaluationHistory history = new EvaluationHistory();
        DlrcEvaluationResult result = DlrcEvaluator.Evaluate(
            CreateSnapshot(),
            history,
            new EvaluationOptions());

        AssertTrue(result.IsValid, "正常评估结果应标记为有效");
        AssertEqual(0, history.Count, "纯逻辑 Evaluate 不得偷偷写入 history");
    }

    private static void ResultCodeUsesLockedTierWithoutCrisisTag()
    {
        DlrcEvaluationResult result = DlrcEvaluator.Evaluate(
            CreateSnapshot(
                populationTier: PopulationTier.B,
                roundStartPopulation: 999),
            new EvaluationHistory(),
            new EvaluationOptions());

        AssertEqual("DLRC-B0", result.Code, "结果代码格式或锁定 PopulationTier 错误");
        AssertEqual(PopulationTier.B, result.PopulationTier, "结果未使用 Round Core 锁定档位");
        AssertEqual(7, result.Code.Length, "结果代码长度错误");
        AssertTrue(!result.Code.Contains("-BIO", StringComparison.Ordinal), "结果代码不得带危机标签");
    }

    private static void EvaluationScheduleUses391SecondStart()
    {
        AssertNear(1d, EvaluationSchedule.GetInitialDelaySeconds(TimeSpan.FromSeconds(390), 391), "390 秒时应等待 1 秒");
        AssertNear(0d, EvaluationSchedule.GetInitialDelaySeconds(TimeSpan.FromSeconds(391), 391), "391 秒时应立即评估");
        AssertNear(30d, EvaluationSchedule.GetIntervalSeconds(30), "评估间隔应保持 30 秒");
        AssertTrue(EvaluationSchedule.IsDue(TimeSpan.FromSeconds(391), 391), "391 秒应达到首次评估时间");
        AssertTrue(!EvaluationSchedule.IsDue(TimeSpan.FromSeconds(390.99), 391), "390.99 秒不应提前评估");
        AssertNear(30d, EvaluationSchedule.GetNextDelaySeconds(TimeSpan.FromSeconds(391), 391, 30), "391 秒后的下一次目标应为 421 秒");
        AssertNear(29.8d, EvaluationSchedule.GetNextDelaySeconds(TimeSpan.FromSeconds(421.2), 391, 30), "评估耗时不应把后续目标整体向后漂移");
        AssertNear(30d, EvaluationSchedule.GetNextDelaySeconds(TimeSpan.FromSeconds(451), 391, 30), "451 秒后的下一次目标应为 481 秒");
    }

    private static void BattlefieldMomentumTracksWindowAndCleanup()
    {
        DateTime now = new DateTime(2026, 8, 23, 12, 0, 0, DateTimeKind.Utc);
        BattlefieldMomentumTracker tracker = new BattlefieldMomentumTracker();
        tracker.RecordDeath(now.AddSeconds(-121), BattlefieldDeathCategory.Foundation);
        tracker.RecordDeath(now.AddSeconds(-120), BattlefieldDeathCategory.Foundation);
        tracker.RecordDeath(now.AddSeconds(-30), BattlefieldDeathCategory.HostileHuman);
        tracker.RecordDeath(now.AddSeconds(-10), BattlefieldDeathCategory.MainScp);

        BattlefieldMomentumSnapshot snapshot = tracker.GetSnapshot(now, 120);
        AssertEqual(1, snapshot.FoundationDeaths, "窗口外 Foundation 死亡不应计入");
        AssertEqual(1, snapshot.HostileHumanDeaths, "窗口内敌对人类死亡数量错误");
        AssertEqual(1, snapshot.MainScpDeaths, "窗口内主要 SCP 死亡数量错误");

        tracker.Clear();
        BattlefieldMomentumSnapshot cleared = tracker.GetSnapshot(now, 120);
        AssertEqual(0, cleared.FoundationDeaths, "清理后 Foundation 动量应为空");
        AssertEqual(0, cleared.HostileHumanDeaths, "清理后敌对人类动量应为空");
        AssertEqual(0, cleared.MainScpDeaths, "清理后 SCP 动量应为空");
    }

    private static void EvaluationLogContainsCodeAndScore()
    {
        DlrcEvaluationResult result = CreateResult(CreateSnapshot());
        string log = EvaluationLogFormatter.FormatDetailed(result, result.RoundId);
        AssertTrue(log.Contains(result.Code, StringComparison.Ordinal), "详细日志应包含最终代码");
        AssertTrue(log.Contains("EffectiveResponseScore", StringComparison.Ordinal), "详细日志应包含有效分数字段");
        AssertTrue(log.Contains("ControlState", StringComparison.Ordinal), "详细日志应包含控制状态字段");

        string activation = EvaluationLogFormatter.FormatActivation(391, 30, 0d);
        AssertTrue(activation.Contains("D-LRC EVALUATOR ACTIVATED", StringComparison.Ordinal), "启动日志必须包含验收要求的激活标记");
    }

    private static void InvalidHealthCannotPoisonScore()
    {
        ResponseScoreResult score = ResponseScoreCalculator.Calculate(CreateSnapshot(
            startingScpCount: 2,
            mainScpAlive: 2,
            scpStates: new[]
            {
                new ScpSnapshot("SCP-173", true, double.PositiveInfinity, double.PositiveInfinity),
                new ScpSnapshot("SCP-096", true, 50d, 100d),
            }), new EvaluationOptions());

        AssertNear(2.5d, score.Breakdown.ScpHealth, "异常 Health 数据应被跳过而保留有效实体分数");
        AssertFinite(score.NaturalResponseScore, "Natural Response Score 不得为 NaN 或 Infinity");
        AssertFinite(score.EffectiveResponseScore, "Effective Response Score 不得为 NaN 或 Infinity");
        AssertFinite(score.Breakdown.ScpThreatTotal, "SCP Threat 不得为 NaN 或 Infinity");
        AssertFinite(score.Breakdown.FoundationPressureTotal, "Foundation Pressure 不得为 NaN 或 Infinity");
    }

    private static void EvaluationLogContainsEveryRecalculationComponent()
    {
        DateTime timestamp = new DateTime(2026, 8, 23, 12, 10, 0, DateTimeKind.Utc);
        RoundSnapshot snapshot = CreateSnapshot(
            roundId: 7,
            timestamp: timestamp,
            roundElapsedTime: TimeSpan.FromMinutes(20),
            startingScpCount: 1,
            mainScpAlive: 1,
            scpStates: new[]
            {
                new ScpSnapshot("SCP-173", true, 80d, 100d, 20d, 50d),
            },
            scp0492Count: 3,
            scp079Present: true,
            scp079Tier: 4,
            currentOnlinePlayers: 10,
            foundationCombatants: 4,
            chaosCombatants: 3,
            otherHostileCombatants: 1,
            eligibleSpectators: 2,
            warheadCancellationCount: 1,
            majorWaveHistory: new[]
            {
                CreateWave(10, 8, true, 4d, timestamp.AddMinutes(-2), timestamp),
            },
            recentFoundationDeaths120s: 1,
            recentHostileDeaths120s: 3);
        DlrcEvaluationResult result = CreateResult(snapshot);
        string snapshotLog = EvaluationLogFormatter.FormatSnapshot(snapshot);
        string detailedLog = EvaluationLogFormatter.FormatDetailed(result, result.RoundId);

        string[] snapshotTokens =
        {
            "ScpStates=",
            "CurrentHP=80",
            "MaxHP=100",
            "CurrentHume=20",
            "MaxHume=50",
            "Scp079Tier=4",
            "MajorWaveHistory=",
            "StartingCount=10",
            "SurvivingCount=8",
            "WarheadCancellationCount=1",
        };
        foreach (string token in snapshotTokens)
        {
            AssertTrue(snapshotLog.Contains(token, StringComparison.Ordinal), $"Snapshot 日志缺少 {token}");
        }

        string[] detailedTokens =
        {
            "ScpPresence=",
            "ScpHealth=",
            "ZombiePressure=",
            "Scp079Pressure=",
            "ScpThreatTotal=",
            "FoundationCombatShare=",
            "ScpCombatEquivalent=",
            "CombatTotal=",
            "CombatPressure=",
            "SpectatorRatio=",
            "SpectatorPressure=",
            "FoundationPressureTotal=",
            "ReinforcementFailure=",
            "EvaluatedWaveSurvivalRatio=",
            "EvaluatedWaveBaseFailure=",
            "PreviousEvaluatedWaveBaseFailure=",
            "TimePressure=",
            "StrategicHazard=",
            "NaturalTotal=",
            "PersistentAdjustment=",
            "EffectiveTotal=",
            "ThreatTrend=",
            "ThreatDelta=",
            "FoundationStrength=",
            "WavePerformance=",
            "BattlefieldMomentum=",
            "PositiveSignals=",
            "NegativeSignals=",
            "CollapseConditionA=",
            "CollapseConditionB=",
            "CollapseConditionC=",
            "TheoreticalLevel=",
            "ControlLevelCap=",
            "FinalLevel=",
        };
        foreach (string token in detailedTokens)
        {
            AssertTrue(detailedLog.Contains(token, StringComparison.Ordinal), $"详细日志缺少 {token}");
        }
    }

    private static ControlAssessment AssessControl(
        RoundSnapshot snapshot,
        EvaluationHistory? history = null,
        EvaluationOptions? options = null)
    {
        EvaluationOptions actualOptions = options ?? new EvaluationOptions();
        ResponseScoreResult score = ResponseScoreCalculator.Calculate(snapshot, actualOptions);
        return ControlEvaluator.Assess(
            snapshot,
            score,
            history ?? new EvaluationHistory(),
            actualOptions);
    }

    private static ControlAssessment AssessThreatTrend(
        DateTime now,
        DateTime target,
        double currentHealth,
        double previousHealth)
    {
        EvaluationHistory history = new EvaluationHistory();
        history.Add(CreateResult(CreateThreatSnapshot(target, previousHealth)));
        return AssessControl(
            CreateThreatSnapshot(now, currentHealth),
            history);
    }

    private static RoundSnapshot CreateThreatSnapshot(DateTime timestamp, double health)
    {
        return CreateSnapshot(
            timestamp: timestamp,
            startingScpCount: 1,
            mainScpAlive: 1,
            scpStates: new[] { new ScpSnapshot("SCP-173", true, health, 100d) });
    }

    private static DlrcEvaluationResult CreateResult(
        RoundSnapshot snapshot,
        EvaluationHistory? history = null,
        EvaluationOptions? options = null,
        double persistentAdjustment = 0d)
    {
        return DlrcEvaluator.Evaluate(
            snapshot,
            history ?? new EvaluationHistory(),
            options ?? new EvaluationOptions(),
            persistentAdjustment);
    }

    private static ResponseScoreResult CreateSyntheticScore(
        double naturalScore,
        double effectiveScore,
        double scpThreatTotal,
        double foundationCombatShare)
    {
        ResponseBreakdown breakdown = new ResponseBreakdown(
            scpPresence: 0d,
            scpHealth: 0d,
            zombiePressure: 0d,
            scp079Pressure: 0d,
            scpThreatTotal: scpThreatTotal,
            foundationCombatShare: foundationCombatShare,
            scpCombatEquivalent: 0d,
            combatTotal: 100d,
            combatPressure: 0d,
            spectatorRatio: 0d,
            spectatorPressure: 0d,
            foundationPressureTotal: 0d,
            reinforcementFailure: 0d,
            timePressure: 0d,
            strategicHazard: 0d,
            naturalTotal: naturalScore,
            persistentAdjustment: 0d,
            effectiveTotal: effectiveScore,
            evaluatedWaveSurvivalRatio: null,
            evaluatedWaveBaseFailure: null,
            previousEvaluatedWaveBaseFailure: null,
            evaluatedWaveStartingCount: null,
            evaluatedWaveSurvivingCount: null);
        return new ResponseScoreResult(
            breakdown,
            naturalScore,
            0d,
            effectiveScore);
    }

    private static DlrcEvaluationResult CreateInvalidResult(DlrcEvaluationResult source)
    {
        return new DlrcEvaluationResult(
            source.RoundId,
            source.Timestamp,
            source.PopulationTier,
            source.NaturalResponseScore,
            source.PersistentAdjustment,
            source.EffectiveResponseScore,
            source.ResponseBreakdown,
            source.TheoreticalLevel,
            source.ControlAssessment,
            source.ControlState,
            source.FinalLevel,
            isValid: false,
            source.Code);
    }

    private static DlrcEvaluationResult CreateCrisisResult(
        RoundSnapshot snapshot,
        int finalLevel,
        FoundationStrength foundationStrength)
    {
        DlrcEvaluationResult source = CreateResult(snapshot);
        ControlAssessment control = new ControlAssessment(
            ThreatTrend.STABLE,
            0d,
            null,
            foundationStrength,
            0d,
            WavePerformance.NEUTRAL,
            BattlefieldMomentum.NEUTRAL,
            0,
            0,
            false,
            false,
            false,
            ControlState.CONTROLLED,
            finalLevel);
        return new DlrcEvaluationResult(
            source.RoundId,
            source.Timestamp,
            source.PopulationTier,
            source.NaturalResponseScore,
            source.PersistentAdjustment,
            source.EffectiveResponseScore,
            source.ResponseBreakdown,
            finalLevel,
            control,
            ControlState.CONTROLLED,
            finalLevel,
            isValid: true,
            $"DLRC-{source.PopulationTier}{finalLevel}");
    }

    private static ResponseBreakdown CalculateBreakdown(
        RoundSnapshot snapshot,
        EvaluationOptions? options = null,
        double persistentAdjustment = 0d)
    {
        ResponseScoreResult result = ResponseScoreCalculator.Calculate(
            snapshot,
            options ?? new EvaluationOptions(),
            persistentAdjustment);
        return result.Breakdown;
    }

    private static RoundSnapshot CreateSnapshot(
        long roundId = 1,
        DateTime? timestamp = null,
        PopulationTier populationTier = PopulationTier.C,
        int roundStartPopulation = 100,
        int startingScpCount = 0,
        int mainScpAlive = 0,
        IEnumerable<ScpSnapshot>? scpStates = null,
        int scp0492Count = 0,
        bool scp079Present = false,
        int scp079Tier = 0,
        int currentOnlinePlayers = 0,
        int foundationCombatants = 0,
        int chaosCombatants = 0,
        int otherHostileCombatants = 0,
        int eligibleSpectators = 0,
        TimeSpan? roundElapsedTime = null,
        bool warheadUnlocked = false,
        bool warheadActive = false,
        bool warheadDetonated = false,
        int warheadCancellationCount = 0,
        IEnumerable<MajorWaveSnapshot>? majorWaveHistory = null,
        int recentFoundationDeaths120s = 0,
        int recentHostileDeaths120s = 0,
        int recentMainScpDeaths120s = 0,
        bool hostileThirdPartyActive = false,
        int hostileThirdPartyCombatants = 0,
        int surfaceFoundationCombatants = 0,
        int surfaceChaosCombatants = 0,
        int surfaceMainScp = 0,
        int surfaceOtherHostiles = 0,
        DateTime? warheadDetonatedAt = null)
    {
        DateTime resolvedTimestamp = timestamp ?? new DateTime(2026, 8, 23, 12, 0, 0, DateTimeKind.Utc);
        return new RoundSnapshot(
            roundId: roundId,
            timestamp: resolvedTimestamp,
            roundElapsedTime: roundElapsedTime ?? TimeSpan.Zero,
            populationTier: populationTier,
            roundStartPopulation: roundStartPopulation,
            startingScpCount: startingScpCount,
            currentOnlinePlayers: currentOnlinePlayers,
            foundationCombatants: foundationCombatants,
            chaosCombatants: chaosCombatants,
            otherHostileCombatants: otherHostileCombatants,
            eligibleSpectators: eligibleSpectators,
            mainScpAlive: mainScpAlive,
            scpStates: scpStates,
            scp0492Count: scp0492Count,
            scp079Present: scp079Present,
            scp079Tier: scp079Tier,
            warheadUnlocked: warheadUnlocked,
            warheadActive: warheadActive,
            warheadDetonated: warheadDetonated,
            warheadCancellationCount: warheadCancellationCount,
            majorWaveHistory: majorWaveHistory,
            recentFoundationDeaths120s: recentFoundationDeaths120s,
            recentHostileDeaths120s: recentHostileDeaths120s,
            recentMainScpDeaths120s: recentMainScpDeaths120s,
            hostileThirdPartyActive: hostileThirdPartyActive,
            hostileThirdPartyCombatants: hostileThirdPartyCombatants,
            surfaceFoundationCombatants: surfaceFoundationCombatants,
            surfaceChaosCombatants: surfaceChaosCombatants,
            surfaceMainScp: surfaceMainScp,
            surfaceOtherHostiles: surfaceOtherHostiles,
            warheadDetonatedAt: warheadDetonatedAt ?? (warheadDetonated ? resolvedTimestamp : null));
    }

    private static MajorWaveSnapshot CreateWave(
        int startingCount,
        int survivingCount,
        bool isEvaluationComplete,
        double baseFailureScore,
        DateTime? startedAt = null,
        DateTime? evaluatedAt = null,
        bool? isCatastrophic = null,
        DateTime? completedAt = null,
        double? scpCombatEquivalentAtCompletion = null,
        string faction = "NTF")
    {
        DateTime start = startedAt ?? new DateTime(2026, 8, 23, 12, 0, 0, DateTimeKind.Utc);
        return new MajorWaveSnapshot(
            name: faction,
            startingCount: startingCount,
            survivingCountAtEvaluation: survivingCount,
            isEvaluationComplete: isEvaluationComplete,
            baseFailureScore: baseFailureScore,
            isCatastrophic: isCatastrophic ?? survivingCount == 0,
            startedAt: start,
            evaluatedAt: evaluatedAt,
            completedAt: completedAt,
            scpCombatEquivalentAtCompletion: scpCombatEquivalentAtCompletion ?? startingCount,
            faction: faction);
    }

    private static void AssertReadOnly<T>(IReadOnlyList<T> values, string message)
    {
        if (values is not IList<T> list || !list.IsReadOnly)
        {
            throw new InvalidOperationException(message);
        }

        try
        {
            list.Add(default!);
            throw new InvalidOperationException($"{message}；实际允许修改");
        }
        catch (NotSupportedException)
        {
        }
    }

    private static void AssertSequence<T>(IReadOnlyList<T> expected, IReadOnlyList<T> actual, string message)
    {
        AssertEqual(expected.Count, actual.Count, message);
        for (int index = 0; index < expected.Count; index++)
        {
            AssertEqual(expected[index], actual[index], message);
        }
    }

    private static void AssertTrue(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    private static TException AssertThrows<TException>(Action action, string message)
        where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException exception)
        {
            return exception;
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                $"{message}；实际抛出 {exception.GetType().Name}");
        }

        throw new InvalidOperationException($"{message}；实际未抛出异常");
    }

    private static void AssertNear(double expected, double actual, string message, double tolerance = 1e-9)
    {
        if (double.IsNaN(actual) || Math.Abs(expected - actual) > tolerance)
        {
            throw new InvalidOperationException($"{message}；期望 {expected}，实际 {actual}");
        }
    }

    private static void AssertFinite(double actual, string message)
    {
        if (double.IsNaN(actual) || double.IsInfinity(actual))
        {
            throw new InvalidOperationException($"{message}；实际 {actual}");
        }
    }

    private static void AssertEqual<T>(T expected, T actual, string message)
    {
        if (!Equals(expected, actual))
        {
            throw new InvalidOperationException($"{message}；期望 {expected}，实际 {actual}");
        }
    }
}
