#pragma warning disable CS1591

namespace AWIroh.Defaults.Prod;

public static unsafe partial class Module
{
    /// <summary>
    /// Hostname of the default NA east relay.
    /// </summary>
    public const string NaEastRelayHostname = IrohSys.iroh_defaults_prod_NA_EAST_RELAY_HOSTNAME;

    /// <summary>
    /// Hostname of the default NA west relay.
    /// </summary>
    public const string NaWestRelayHostname = IrohSys.iroh_defaults_prod_NA_WEST_RELAY_HOSTNAME;

    /// <summary>
    /// Hostname of the default EU relay.
    /// </summary>
    public const string EuRelayHostname = IrohSys.iroh_defaults_prod_EU_RELAY_HOSTNAME;

    /// <summary>
    /// Hostname of the default Asia-Pacific relay.
    /// </summary>
    public const string ApRelayHostname = IrohSys.iroh_defaults_prod_AP_RELAY_HOSTNAME;

    /// <summary>
    /// Get the default <see cref="AWIroh.RelayMap"/>.
    /// </summary>
    public static unsafe global::AWIroh.RelayMap DefaultRelayMap()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_defaults_prod_default_relay_map();
        IrohSys.CheckPanic();
        return global::AWIroh.RelayMap.Take(ref __r);
    }

    /// <summary>
    /// Get the default <see cref="AWIroh.RelayConfig"/> for NA east.
    /// </summary>
    public static unsafe global::AWIroh.RelayConfig DefaultNaEastRelay()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_defaults_prod_default_na_east_relay();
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
    /// Get the default <see cref="AWIroh.RelayConfig"/> for NA west.
    /// </summary>
    public static unsafe global::AWIroh.RelayConfig DefaultNaWestRelay()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_defaults_prod_default_na_west_relay();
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
        var __r = IrohSys.iroh_defaults_prod_default_eu_relay();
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
    /// Get the default <see cref="AWIroh.RelayConfig"/> for Asia-Pacific.
    /// </summary>
    public static unsafe global::AWIroh.RelayConfig DefaultApRelay()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_defaults_prod_default_ap_relay();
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
