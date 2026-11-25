#pragma warning disable CS1591

namespace AWIroh.Metrics;

/// <summary>
/// Metrics collected by address lookup.
/// </summary>
/// <remarks>
/// <para>
/// A lookup is one call to <c>AddressLookupServices::resolve</c> and queries all configured services at once. Each service can yield several results and errors per lookup; those are counted in the <c>service_*</c> counters, labeled by the service's provenance (e.g. <c>dns</c>, <c>pkarr</c>).
/// </para>
/// </remarks>
public unsafe partial struct AddressLookupMetrics
{
    internal IrohSys.iroh_metrics_AddressLookupMetrics inner;

    internal AddressLookupMetrics(IrohSys.iroh_metrics_AddressLookupMetrics inner)
    {
        this.inner = inner;
    }

    /// <summary>
    /// Lookups started.
    /// </summary>
    public ulong Lookups
    {
        readonly get { return inner.lookups; }
        set { inner.lookups = value; }
    }

    /// <summary>
    /// Lookups that ended without a single result.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Includes lookups with no services configured. Lookups abandoned early (e.g. once a connection is established) are not counted.
    /// </para>
    /// </remarks>
    public ulong LookupsFailed
    {
        readonly get { return inner.lookups_failed; }
        set { inner.lookups_failed = value; }
    }

    public static unsafe global::AWIroh.Metrics.AddressLookupMetrics Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_metrics_AddressLookupMetrics_default();
        IrohSys.CheckPanic();
        return new global::AWIroh.Metrics.AddressLookupMetrics(__r);
    }
}

/// <summary>
/// Enum of metrics for the module
/// </summary>
public unsafe partial struct NetReportMetrics
{
    internal IrohSys.iroh_metrics_NetReportMetrics inner;

    internal NetReportMetrics(IrohSys.iroh_metrics_NetReportMetrics inner)
    {
        this.inner = inner;
    }

    /// <summary>
    /// Number of reports executed by net_report, including full reports.
    /// </summary>
    public ulong Reports
    {
        readonly get { return inner.reports; }
        set { inner.reports = value; }
    }

    /// <summary>
    /// Number of full reports executed by net_report
    /// </summary>
    public ulong ReportsFull
    {
        readonly get { return inner.reports_full; }
        set { inner.reports_full = value; }
    }

    /// <summary>
    /// Number of port mapping attempts.
    /// </summary>
    public ulong PortmapAttempts
    {
        readonly get { return inner.portmap_attempts; }
        set { inner.portmap_attempts = value; }
    }

    /// <summary>
    /// Number of times an external address was obtained via port mapping.
    /// </summary>
    public ulong PortmapExternalAddressUpdated
    {
        readonly get { return inner.portmap_external_address_updated; }
        set { inner.portmap_external_address_updated = value; }
    }

    public static unsafe global::AWIroh.Metrics.NetReportMetrics Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_metrics_NetReportMetrics_default();
        IrohSys.CheckPanic();
        return new global::AWIroh.Metrics.NetReportMetrics(__r);
    }
}

/// <summary>
/// Metrics collected by the iroh socket.
/// </summary>
public unsafe partial struct SocketMetrics
{
    internal IrohSys.iroh_metrics_SocketMetrics inner;

}
