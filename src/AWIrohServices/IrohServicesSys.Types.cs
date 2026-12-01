using IrohSys = global::AWIrohServices.IrohServicesSys;

using System.Runtime.InteropServices;

namespace AWIrohServices;

#pragma warning disable CA1707
#pragma warning disable CS1591
#pragma warning disable IDE1006

public abstract unsafe partial class IrohServicesSys
{
    /// <summary>
    /// The secret material used to connect your services.iroh.computer project. The value of these should be treated like any other API key: guard them carefully.
    /// </summary>
    public struct iroh_services_api_secret_ApiSecret { }

    /// <summary>
    /// Capabilities accepted by iroh-services.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Construct a capability set with one of the provided methods. The underlying wire representation is private to this crate.
    /// </para>
    /// </remarks>
    public struct iroh_services_caps_Caps { }

    /// <summary>
    /// Error returned when a PEM string is not an unencrypted OpenSSH ed25519 private key.
    /// </summary>
    public struct iroh_services_caps_OpenSshKeyError { }

    /// <summary>
    /// Protocol handler for cloud-to-endpoint connections.
    /// </summary>
    public struct iroh_services_ClientHost { }

    /// <summary>
    /// An opaque capability token issued by iroh-services.
    /// </summary>
    public struct iroh_services_ApiToken { }

    /// <summary>
    /// Client is the main handle for interacting with iroh-services. It communicates with iroh-services entirely through an iroh endpoint, and is configured through a builder. Client requires either an Ssh Key or <c>ApiSecret</c>
    /// </summary>
    /// <remarks>
    /// <code>
    /// use iroh::{Endpoint, endpoint::presets};
    /// use iroh_services::Client;
    ///
    /// async fn build_client() -&gt; anyhow::Result&lt;()&gt; {
    ///     let endpoint = Endpoint::bind(presets::N0).await?;
    ///
    ///     // needs IROH_SERVICES_API_SECRET set to an environment variable
    ///     // client will now push endpoint metrics to iroh-services.
    ///     let client = Client::builder(&amp;endpoint)
    ///         .api_secret_from_str("MY_API_SECRET")?
    ///         .build()
    ///         .await;
    ///
    ///     Ok(())
    /// }
    /// </code>
    /// </remarks>
    public struct iroh_services_Client { }

    /// <summary>
    /// ClientBuilder provides configures and builds a iroh-services client, typically created with <c>Client.Builder</c>
    /// </summary>
    public struct iroh_services_ClientBuilder { }

    /// <summary>
    /// An iroh endpoint preset configured for iroh-services. Build one with <c>preset</c> or <c>IrohServicesPreset.Builder</c>, then pass it to <c>Endpoint.Builder</c>.
    /// </summary>
    public struct iroh_services_IrohServicesPreset { }

    /// <summary>
    /// Fluent builder for <see cref="AWIrohServices.IrohServicesPreset"/>. Construct one through <c>preset</c> or <c>IrohServicesPreset.Builder</c>.
    /// </summary>
    public struct iroh_services_PresetBuilder { }

    /// <summary>
    /// Port mapping protocol availability on the LAN.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_services_net_diagnostics_PortMapProbe
    {
        public bool upnp;
        public bool pcp;
        public bool nat_pmp;
    }

    /// <summary>
    /// A response to <c>Client.Ping</c>.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_services_Pong
    {
        public fixed byte req_id[16];
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_services_net_diagnostics_DiagnosticsReport
    {
        public iroh_PublicKey endpoint_id;
        public awiroh_Option_iroh_unstable_net_report_NetReport net_report;
        public awiroh_Vec_std_net_SocketAddr direct_addrs;
        public awiroh_Option_iroh_services_net_diagnostics_PortMapProbe portmap_probe;
        public awiroh_String iroh_version;
        public awiroh_String iroh_services_version;
    }

    public enum iroh_services_PresetError_Tag : uint
    {
        InvalidRelayUrl,
        ApiSecretEnv,
        ApiSecretParse,
        MissingApiSecret,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_services_PresetError_InvalidRelayUrl_Body
    {
        public awiroh_String url;
        public iroh_RelayUrlParseError* source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_services_PresetError_ApiSecretEnv_Body
    {
        public iroh_services_api_secret_FromEnvError source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_services_PresetError_ApiSecretParse_Body
    {
        public awiroh_String source;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_services_PresetError_Union
    {
        [FieldOffset(0)] public iroh_services_PresetError_InvalidRelayUrl_Body InvalidRelayUrl;
        [FieldOffset(0)] public iroh_services_PresetError_ApiSecretEnv_Body ApiSecretEnv;
        [FieldOffset(0)] public iroh_services_PresetError_ApiSecretParse_Body ApiSecretParse;
    }

    /// <summary>
    /// Error returned by <see cref="AWIrohServices.PresetBuilder"/>.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_services_PresetError
    {
        public iroh_services_PresetError_Tag tag;
        public iroh_services_PresetError_Union u;
    }

    public enum iroh_services_BuildError_Tag : uint
    {
        MissingRemote,
        MissingCapability,
        Unauthorized,
        Remote,
        InvalidName,
        InvalidGroup,
        InvalidAttributes,
        ApiSecretEnv,
        ApiSecretParse,
        SshKey,
        SshKeyFile,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_services_BuildError_Remote_Body
    {
        public iroh_services_RemoteError source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_services_BuildError_InvalidName_Body
    {
        public iroh_services_ValidateNameError source;
    }

}
