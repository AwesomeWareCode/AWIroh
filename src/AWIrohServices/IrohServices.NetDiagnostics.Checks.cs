using IrohSys = global::AWIrohServices.IrohServicesSys;

#pragma warning disable CS1591

namespace AWIrohServices.NetDiagnostics.Checks;

public static unsafe partial class Module
{
    /// <summary>
    /// Run full network diagnostics on an existing endpoint. 10s timeout.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Every probe has a timeout and a fallback, so this always produces a report; probes that did not complete leave their field empty.
    /// </para>
    /// </remarks>
    public static unsafe global::System.Threading.Tasks.Task<global::AWIrohServices.NetDiagnostics.DiagnosticsReport> RunDiagnostics(global::AWIroh.Endpoint.Endpoint @endpoint, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIrohServices.NetDiagnostics.DiagnosticsReport>(static __r =>
        {
            ref var __v = ref *(IrohSys.iroh_services_net_diagnostics_DiagnosticsReport*)__r;
            return global::AWIrohServices.NetDiagnostics.DiagnosticsReport.Take(ref __v);
        }, cancellationToken);
        __op.Start(IrohSys.iroh_services_net_diagnostics_checks_run_diagnostics(__op.Keep(@endpoint).Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }
}
