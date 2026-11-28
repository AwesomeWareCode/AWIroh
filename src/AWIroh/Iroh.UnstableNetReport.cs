#pragma warning disable CS1591

namespace AWIroh.UnstableNetReport;

/// <summary>
/// Latencies per relay endpoint.
/// </summary>
public sealed unsafe partial class RelayLatencies : global::System.IDisposable, global::System.IEquatable<global::AWIroh.UnstableNetReport.RelayLatencies>
{
    private nint handle;
    private bool borrowed;

    internal RelayLatencies(IrohSys.iroh_unstable_net_report_RelayLatencies* handle)
    {
        this.handle = (nint)handle;
    }

    ~RelayLatencies()
    {
        Free();
    }

    public void Dispose()
    {
        Free();
        global::System.GC.SuppressFinalize(this);
    }

    private void Free()
    {
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h != 0 && !borrowed)
            IrohSys.iroh_unstable_net_report_RelayLatencies_free((IrohSys.iroh_unstable_net_report_RelayLatencies*)h);
    }

    internal IrohSys.iroh_unstable_net_report_RelayLatencies* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(RelayLatencies));
            return (IrohSys.iroh_unstable_net_report_RelayLatencies*)h;
        }
    }

    internal IrohSys.iroh_unstable_net_report_RelayLatencies* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This RelayLatencies is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(RelayLatencies));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_unstable_net_report_RelayLatencies*)h;
    }

    internal static global::AWIroh.UnstableNetReport.RelayLatencies Take(ref IrohSys.iroh_unstable_net_report_RelayLatencies* p)
    {
        var r = new global::AWIroh.UnstableNetReport.RelayLatencies(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.UnstableNetReport.RelayLatencies Borrow(IrohSys.iroh_unstable_net_report_RelayLatencies* p)
    {
        var r = new global::AWIroh.UnstableNetReport.RelayLatencies(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Returns an iterator over all the relays and their latencies.
    /// </summary>
    public unsafe (global::AWIroh.UnstableNetReport.Probe, global::AWIroh.RelayUrl, global::System.TimeSpan)[] Iter()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_unstable_net_report_RelayLatencies_iter(Ptr);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Vec_awiroh_Tuple3_iroh_unstable_net_report_Probe_iroh_RelayUrl_ptr_std_time_Duration(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Vec_awiroh_Tuple3_iroh_unstable_net_report_Probe_iroh_RelayUrl_ptr_std_time_Duration(&__r);
        }
    }

    public static unsafe global::AWIroh.UnstableNetReport.RelayLatencies Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_unstable_net_report_RelayLatencies_default();
        IrohSys.CheckPanic();
        return global::AWIroh.UnstableNetReport.RelayLatencies.Take(ref __r);
    }

    public bool Equals(global::AWIroh.UnstableNetReport.RelayLatencies? other)
    {
        return other is not null && EqualsCore(other);
    }

    private unsafe bool EqualsCore(global::AWIroh.UnstableNetReport.RelayLatencies @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_unstable_net_report_RelayLatencies_eq(Ptr, __a.Keep(@other).Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    public unsafe global::AWIroh.UnstableNetReport.RelayLatencies Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_unstable_net_report_RelayLatencies_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.UnstableNetReport.RelayLatencies.Take(ref __r);
    }

    public override bool Equals(object? obj)
    {
        return obj is global::AWIroh.UnstableNetReport.RelayLatencies other && Equals(other);
    }

    public static bool operator ==(global::AWIroh.UnstableNetReport.RelayLatencies? left, global::AWIroh.UnstableNetReport.RelayLatencies? right)
    {
        return left is null ? right is null : right is not null && left.Equals(right);
    }

    public static bool operator !=(global::AWIroh.UnstableNetReport.RelayLatencies? left, global::AWIroh.UnstableNetReport.RelayLatencies? right)
    {
        return !(left == right);
    }

}

