namespace EmergencyEvents.Runtime;

/// <summary>
/// 将同一时间窗口内的重复延迟工作折叠为一个待执行项，并保留更强的工作标志。
/// </summary>
public sealed class CoalescedWorkState
{
    private bool isPending;
    private bool isDirty;
    private bool recordChanges;

    public bool IsPending => isPending;

    public bool IsDirty => isDirty;

    public int PendingCount => isPending ? 1 : 0;

    /// <summary>
    /// 请求一次延迟工作。只有从空闲变为 pending 时才需要创建新的回调。
    /// </summary>
    public bool Request(bool recordChanges = false)
    {
        bool shouldSchedule = !isPending;
        isPending = true;
        isDirty = true;
        this.recordChanges |= recordChanges;
        return shouldSchedule;
    }

    /// <summary>
    /// 消费当前合并项，并返回突发期间是否出现过需要记录 force 变化的请求。
    /// </summary>
    public bool TryTake(out bool recordChanges)
    {
        if (!isPending)
        {
            recordChanges = false;
            return false;
        }

        recordChanges = this.recordChanges;
        isPending = false;
        isDirty = false;
        this.recordChanges = false;
        return true;
    }

    public void Clear()
    {
        isPending = false;
        isDirty = false;
        recordChanges = false;
    }
}
