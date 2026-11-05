#pragma warning disable CS1591

namespace AWIroh.Defaults;

public static unsafe partial class Module
{
    /// <summary>
    /// The default QUIC port used by the Relay server to accept QUIC connections for QUIC address discovery
    /// </summary>
    /// <remarks>
    /// <para>
    /// The port is "QUIC" typed on a phone keypad.
    /// </para>
    /// </remarks>
    public const ushort DefaultRelayQuicPort = IrohSys.iroh_defaults_DEFAULT_RELAY_QUIC_PORT;

    /// <summary>
    /// The default HTTP port used by the Relay server.
    /// </summary>
    public const ushort DefaultHttpPort = IrohSys.iroh_defaults_DEFAULT_HTTP_PORT;

    /// <summary>
    /// The default HTTPS port used by the Relay server.
    /// </summary>
    public const ushort DefaultHttpsPort = IrohSys.iroh_defaults_DEFAULT_HTTPS_PORT;

    /// <summary>
    /// The default metrics port used by the Relay server.
    /// </summary>
    public const ushort DefaultMetricsPort = IrohSys.iroh_defaults_DEFAULT_METRICS_PORT;
}
