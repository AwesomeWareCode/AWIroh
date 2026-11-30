#pragma warning disable CS1591

namespace AWIroh.Defaults.Staging;

public static unsafe partial class Module
{
    /// <summary>
    /// Hostname of the default NA relay.
    /// </summary>
    public const string NaEastRelayHostname = IrohSys.iroh_defaults_staging_NA_EAST_RELAY_HOSTNAME;

    /// <summary>
    /// Hostname of the default EU relay.
    /// </summary>
    public const string EuRelayHostname = IrohSys.iroh_defaults_staging_EU_RELAY_HOSTNAME;

    /// <summary>
    /// Get the default <see cref="AWIroh.RelayMap"/>.
    /// </summary>
    public static unsafe global::AWIroh.RelayMap DefaultRelayMap()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_defaults_staging_default_relay_map();
        IrohSys.CheckPanic();
        return global::AWIroh.RelayMap.Take(ref __r);
    }

    /// <summary>
    /// Get the default <see cref="AWIroh.RelayConfig"/> for NA east.
    /// </summary>
    public static unsafe global::AWIroh.RelayConfig DefaultNaEastRelay()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_defaults_staging_default_na_east_relay();
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.RelayConfig.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_RelayConfig(&__r);
        }
    }

    /// <summary>
    /// Get the default <see cref="AWIroh.RelayConfig"/> for EU.
    /// </summary>
    public static unsafe global::AWIroh.RelayConfig DefaultEuRelay()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_defaults_staging_default_eu_relay();
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.RelayConfig.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_RelayConfig(&__r);
        }
    }
}
