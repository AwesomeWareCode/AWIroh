using IrohSys = global::AWIrohServices.IrohServicesSys;

namespace AWIrohServices;

#pragma warning disable CA1707
#pragma warning disable CA2211
#pragma warning disable CS1591
#pragma warning disable IDE1006

public abstract unsafe partial class IrohServicesSys
{
    /// <summary>
    /// The environment variable name this crate checks in builders for an API secret.
    /// </summary>
    public const string iroh_services_api_secret_API_SECRET_ENV_VAR_NAME = "IROH_SERVICES_API_SECRET";

    /// <summary>
    /// Version of this crate.
    /// </summary>
    public const string iroh_services_IROH_SERVICES_VERSION = "2.0.0";

    /// <summary>
    /// The main ALPN for connecting from the client to the cloud node.
    /// </summary>
    public static global::System.ReadOnlySpan<byte> iroh_services_ALPN => new byte[] { 0x2f, 0x69, 0x72, 0x6f, 0x68, 0x2f, 0x6e, 0x30, 0x64, 0x65, 0x73, 0x2f, 0x31 };

    /// <summary>
    /// The ALPN for cloud-to-endpoint network diagnostics connections.
    /// </summary>
    public static global::System.ReadOnlySpan<byte> iroh_services_CLIENT_HOST_ALPN => new byte[] { 0x6e, 0x30, 0x2f, 0x6e, 0x30, 0x64, 0x65, 0x73, 0x2d, 0x63, 0x6c, 0x69, 0x65, 0x6e, 0x74, 0x2d, 0x68, 0x6f, 0x73, 0x74, 0x2f, 0x31 };
}
