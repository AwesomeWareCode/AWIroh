using IrohSys = global::AWIrohServices.IrohServicesSys;

#pragma warning disable CS1591

namespace AWIrohServices.NetDiagnostics;

/// <summary>
/// Port mapping protocol availability on the LAN.
/// </summary>
public unsafe partial struct PortMapProbe
{
    internal IrohSys.iroh_services_net_diagnostics_PortMapProbe inner;

    internal PortMapProbe(IrohSys.iroh_services_net_diagnostics_PortMapProbe inner)
    {
        this.inner = inner;
    }

    public bool Upnp
    {
        readonly get { return inner.upnp; }
        set { inner.upnp = value; }
    }

    public bool Pcp
    {
        readonly get { return inner.pcp; }
        set { inner.pcp = value; }
    }

    public bool NatPmp
    {
        readonly get { return inner.nat_pmp; }
        set { inner.nat_pmp = value; }
    }
}

public sealed unsafe partial record DiagnosticsReport
{
    public required global::AWIroh.PublicKey EndpointId { get; init; }

    public required global::AWIroh.UnstableNetReport.NetReport? NetReport { get; init; }

    public required global::System.Net.IPEndPoint[] DirectAddrs { get; init; }

    public required global::AWIrohServices.NetDiagnostics.PortMapProbe? PortmapProbe { get; init; }

    public required string IrohVersion { get; init; }

    public required string IrohServicesVersion { get; init; }

    internal static global::AWIrohServices.NetDiagnostics.DiagnosticsReport Take(ref IrohSys.iroh_services_net_diagnostics_DiagnosticsReport s)
    {
        return new global::AWIrohServices.NetDiagnostics.DiagnosticsReport
        {
            EndpointId = new global::AWIroh.PublicKey(s.endpoint_id),
            NetReport = IrohSys.Take_awiroh_Option_iroh_unstable_net_report_NetReport(ref s.net_report),
            DirectAddrs = IrohSys.Take_awiroh_Vec_std_net_SocketAddr(ref s.direct_addrs),
            PortmapProbe = IrohSys.Take_awiroh_Option_iroh_services_net_diagnostics_PortMapProbe(ref s.portmap_probe),
            IrohVersion = IrohSys.ToManagedString(s.iroh_version),
            IrohServicesVersion = IrohSys.ToManagedString(s.iroh_services_version),
        };
    }

    internal IrohSys.iroh_services_net_diagnostics_DiagnosticsReport ToSys(IrohSys.Arena a)
    {
        var r = new IrohSys.iroh_services_net_diagnostics_DiagnosticsReport
        {
            endpoint_id = EndpointId.inner,
            net_report = IrohSys.ToSys_awiroh_Option_iroh_unstable_net_report_NetReport(NetReport, a),
            direct_addrs = IrohSys.ToSys_awiroh_Vec_std_net_SocketAddr(DirectAddrs, a),
            portmap_probe = IrohSys.ToSys_awiroh_Option_iroh_services_net_diagnostics_PortMapProbe(PortmapProbe, a),
            iroh_version = a.String(IrohVersion),
            iroh_services_version = a.String(IrohServicesVersion),
        };
        return r;
    }
}
