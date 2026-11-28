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

    public override int GetHashCode()
    {
        return 0;
    }
}

/// <summary>
/// A net_report report.
/// </summary>
public sealed unsafe partial record NetReport
{
    /// <summary>
    /// A QAD IPv4 round trip completed.
    /// </summary>
    public required bool UdpV4 { get; init; }

    /// <summary>
    /// A QAD IPv6 round trip completed.
    /// </summary>
    public required bool UdpV6 { get; init; }

    /// <summary>
    /// Whether the reported public address differs when probing different servers (on IPv4).
    /// </summary>
    public required bool? MappingVariesByDestIpv4 { get; init; }

    /// <summary>
    /// Whether the reported public address differs when probing different servers (on IPv6).
    /// </summary>
    public required bool? MappingVariesByDestIpv6 { get; init; }

    /// <summary>
    /// The relay server with the lowest latency, if any.
    /// </summary>
    public required global::AWIroh.RelayUrl? PreferredRelay { get; init; }

    /// <summary>
    /// The measured latency to each relay, keyed by relay URL.
    /// </summary>
    public required global::AWIroh.UnstableNetReport.RelayLatencies RelayLatency { get; init; }

    /// <summary>
    /// The discovered global IPv4 address and port, if any.
    /// </summary>
    public required global::System.Net.IPEndPoint? GlobalV4 { get; init; }

    /// <summary>
    /// The discovered global IPv6 address and port, if any.
    /// </summary>
    public required global::System.Net.IPEndPoint? GlobalV6 { get; init; }

    /// <summary>
    /// CaptivePortal is set when we think there's a captive portal that is intercepting HTTP traffic.
    /// </summary>
    public required bool? CaptivePortal { get; init; }

    internal static global::AWIroh.UnstableNetReport.NetReport Take(ref IrohSys.iroh_unstable_net_report_NetReport s)
    {
        return new global::AWIroh.UnstableNetReport.NetReport
        {
            UdpV4 = s.udp_v4,
            UdpV6 = s.udp_v6,
            MappingVariesByDestIpv4 = IrohSys.Take_awiroh_Option_bool(ref s.mapping_varies_by_dest_ipv4),
            MappingVariesByDestIpv6 = IrohSys.Take_awiroh_Option_bool(ref s.mapping_varies_by_dest_ipv6),
            PreferredRelay = (s.preferred_relay == null ? null : global::AWIroh.RelayUrl.Take(ref s.preferred_relay)),
            RelayLatency = global::AWIroh.UnstableNetReport.RelayLatencies.Take(ref s.relay_latency),
            GlobalV4 = IrohSys.Take_awiroh_Option_std_net_SocketAddrV4(ref s.global_v4),
            GlobalV6 = IrohSys.Take_awiroh_Option_std_net_SocketAddrV6(ref s.global_v6),
            CaptivePortal = IrohSys.Take_awiroh_Option_bool(ref s.captive_portal),
        };
    }

    internal IrohSys.iroh_unstable_net_report_NetReport ToSys(IrohSys.Arena a)
    {
        var r = new IrohSys.iroh_unstable_net_report_NetReport
        {
            udp_v4 = UdpV4,
            udp_v6 = UdpV6,
            mapping_varies_by_dest_ipv4 = IrohSys.ToSys_awiroh_Option_bool(MappingVariesByDestIpv4, a),
            mapping_varies_by_dest_ipv6 = IrohSys.ToSys_awiroh_Option_bool(MappingVariesByDestIpv6, a),
            preferred_relay = (PreferredRelay == null ? null : a.Keep(PreferredRelay).Ptr),
            relay_latency = a.Keep(RelayLatency).Ptr,
            global_v4 = IrohSys.ToSys_awiroh_Option_std_net_SocketAddrV4(GlobalV4, a),
            global_v6 = IrohSys.ToSys_awiroh_Option_std_net_SocketAddrV6(GlobalV6, a),
            captive_portal = IrohSys.ToSys_awiroh_Option_bool(CaptivePortal, a),
        };
        return r;
    }

    /// <summary>
    /// Do we have any indication that UDP is working?
    /// </summary>
    public unsafe bool HasUdp()
    {
        using var __a = new IrohSys.Arena();
        var __self = ToSys(__a);
        var __r = IrohSys.iroh_unstable_net_report_NetReport_has_udp(&__self);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Whether the reported public address differs when probing different servers.
    /// </summary>
    public unsafe bool? MappingVariesByDest()
    {
        using var __a = new IrohSys.Arena();
        var __self = ToSys(__a);
        var __r = IrohSys.iroh_unstable_net_report_NetReport_mapping_varies_by_dest(&__self);
        IrohSys.CheckPanic();
        return IrohSys.Take_awiroh_Option_bool(ref __r);
    }

    public static unsafe global::AWIroh.UnstableNetReport.NetReport Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_unstable_net_report_NetReport_default();
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.UnstableNetReport.NetReport.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_unstable_net_report_NetReport(&__r);
        }
    }

    public override unsafe string ToString()
    {
        using var __a = new IrohSys.Arena();
        var __self = ToSys(__a);
        var __r = IrohSys.iroh_unstable_net_report_NetReport_to_string(&__self);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.ToManagedString(__r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_String(&__r);
        }
    }
}

/// <summary>
/// The protocol used to time an endpoint's latency.
/// </summary>
public enum Probe : uint
{
    /// <summary>
    /// HTTPS
    /// </summary>
    Https = IrohSys.iroh_unstable_net_report_Probe.Https,
    /// <summary>
    /// QUIC Address Discovery Ipv4
    /// </summary>
    QadIpv4 = IrohSys.iroh_unstable_net_report_Probe.QadIpv4,
    /// <summary>
    /// QUIC Address Discovery Ipv6
    /// </summary>
    QadIpv6 = IrohSys.iroh_unstable_net_report_Probe.QadIpv6,
}

public static unsafe partial class ProbeImpl
{
    public static unsafe string ToDisplayString(this global::AWIroh.UnstableNetReport.Probe self)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_unstable_net_report_Probe_to_string((IrohSys.iroh_unstable_net_report_Probe)self);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.ToManagedString(__r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_String(&__r);
        }
    }
}
