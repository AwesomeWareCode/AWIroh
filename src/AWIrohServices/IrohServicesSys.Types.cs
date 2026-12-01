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

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_services_BuildError_InvalidGroup_Body
    {
        public iroh_services_ValidateNameError source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_services_BuildError_InvalidAttributes_Body
    {
        public iroh_services_ValidateAttributesError source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_services_BuildError_ApiSecretEnv_Body
    {
        public iroh_services_api_secret_FromEnvError source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_services_BuildError_ApiSecretParse_Body
    {
        public awiroh_String source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_services_BuildError_SshKey_Body
    {
        public iroh_services_caps_OpenSshKeyError* source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_services_BuildError_SshKeyFile_Body
    {
        public awiroh_String source;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_services_BuildError_Union
    {
        [FieldOffset(0)] public iroh_services_BuildError_Remote_Body Remote;
        [FieldOffset(0)] public iroh_services_BuildError_InvalidName_Body InvalidName;
        [FieldOffset(0)] public iroh_services_BuildError_InvalidGroup_Body InvalidGroup;
        [FieldOffset(0)] public iroh_services_BuildError_InvalidAttributes_Body InvalidAttributes;
        [FieldOffset(0)] public iroh_services_BuildError_ApiSecretEnv_Body ApiSecretEnv;
        [FieldOffset(0)] public iroh_services_BuildError_ApiSecretParse_Body ApiSecretParse;
        [FieldOffset(0)] public iroh_services_BuildError_SshKey_Body SshKey;
        [FieldOffset(0)] public iroh_services_BuildError_SshKeyFile_Body SshKeyFile;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_services_BuildError
    {
        public iroh_services_BuildError_Tag tag;
        public iroh_services_BuildError_Union u;
    }

    public enum iroh_services_Error_Tag : uint
    {
        InvalidName,
        InvalidGroup,
        InvalidAttributes,
        Remote,
        Connect,
        Rpc,
        ActorStopped,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_services_Error_InvalidName_Body
    {
        public iroh_services_ValidateNameError source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_services_Error_InvalidGroup_Body
    {
        public iroh_services_ValidateNameError source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_services_Error_InvalidAttributes_Body
    {
        public iroh_services_ValidateAttributesError source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_services_Error_Remote_Body
    {
        public iroh_services_RemoteError source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_services_Error_Connect_Body
    {
        public iroh_endpoint_ConnectError source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_services_Error_Rpc_Body
    {
        public awiroh_String source;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_services_Error_Union
    {
        [FieldOffset(0)] public iroh_services_Error_InvalidName_Body InvalidName;
        [FieldOffset(0)] public iroh_services_Error_InvalidGroup_Body InvalidGroup;
        [FieldOffset(0)] public iroh_services_Error_InvalidAttributes_Body InvalidAttributes;
        [FieldOffset(0)] public iroh_services_Error_Remote_Body Remote;
        [FieldOffset(0)] public iroh_services_Error_Connect_Body Connect;
        [FieldOffset(0)] public iroh_services_Error_Rpc_Body Rpc;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_services_Error
    {
        public iroh_services_Error_Tag tag;
        public iroh_services_Error_Union u;
    }

    public enum iroh_services_ValidateNameError_Tag : uint
    {
        TooLong,
        TooShort,
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_services_ValidateNameError_Union
    {
    }

    /// <summary>
    /// Error returned when an endpoint name fails validation.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_services_ValidateNameError
    {
        public iroh_services_ValidateNameError_Tag tag;
    }

    public enum iroh_services_api_secret_FromEnvError_Tag : uint
    {
        /// <summary>
        /// The environment variable is not set, or set to the empty string.
        /// </summary>
        NotSet,
        /// <summary>
        /// The environment variable is set but does not hold an api secret.
        /// </summary>
        Invalid,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_services_api_secret_FromEnvError_Invalid_Body
    {
        public awiroh_String source;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_services_api_secret_FromEnvError_Union
    {
        [FieldOffset(0)] public iroh_services_api_secret_FromEnvError_Invalid_Body Invalid;
    }

    /// <summary>
    /// Error returned by <c>ApiSecret.FromEnvVar</c>.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_services_api_secret_FromEnvError
    {
        public iroh_services_api_secret_FromEnvError_Tag tag;
        public iroh_services_api_secret_FromEnvError_Union u;
    }

    public enum iroh_services_ValidateAttributesError_Tag : uint
    {
        TooManyEntries,
        InvalidKey,
        ValueTooLong,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_services_ValidateAttributesError_InvalidKey_Body
    {
        public iroh_services_ValidateNameError source;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_services_ValidateAttributesError_Union
    {
        [FieldOffset(0)] public iroh_services_ValidateAttributesError_InvalidKey_Body InvalidKey;
    }

    /// <summary>
    /// Error returned when an attributes map fails validation.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_services_ValidateAttributesError
    {
        public iroh_services_ValidateAttributesError_Tag tag;
        public iroh_services_ValidateAttributesError_Union u;
    }

    public enum iroh_services_RemoteError_Tag : uint
    {
        MissingCapability,
        AuthError,
        InternalServerError,
        InvalidInput,
        RateLimited,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_services_RemoteError_MissingCapability_Body
    {
        public iroh_services_caps_Caps* _0;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_services_RemoteError_AuthError_Body
    {
        public awiroh_String _0;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_services_RemoteError_InvalidInput_Body
    {
        public awiroh_String _0;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_services_RemoteError_Union
    {
        [FieldOffset(0)] public iroh_services_RemoteError_MissingCapability_Body MissingCapability;
        [FieldOffset(0)] public iroh_services_RemoteError_AuthError_Body AuthError;
        [FieldOffset(0)] public iroh_services_RemoteError_InvalidInput_Body InvalidInput;
    }

    /// <summary>
    /// An error returned by the remote iroh-services endpoint.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_services_RemoteError
    {
        public iroh_services_RemoteError_Tag tag;
        public iroh_services_RemoteError_Union u;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Option_iroh_services_net_diagnostics_PortMapProbe
    {
        public bool is_some;
        public iroh_services_net_diagnostics_PortMapProbe value;
    }

    internal static global::AWIrohServices.NetDiagnostics.PortMapProbe? Take_awiroh_Option_iroh_services_net_diagnostics_PortMapProbe(ref awiroh_Option_iroh_services_net_diagnostics_PortMapProbe o)
    {
        return o.is_some ? new global::AWIrohServices.NetDiagnostics.PortMapProbe(o.value) : null;
    }

    internal static awiroh_Option_iroh_services_net_diagnostics_PortMapProbe ToSys_awiroh_Option_iroh_services_net_diagnostics_PortMapProbe(global::AWIrohServices.NetDiagnostics.PortMapProbe? w, Arena a)
    {
        return w is { } v ? new awiroh_Option_iroh_services_net_diagnostics_PortMapProbe { is_some = true, value = v.inner } : default;
    }

    public enum awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_iroh_services_api_secret_FromEnvError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_iroh_services_api_secret_FromEnvError_Union
    {
        [FieldOffset(0)] public iroh_services_api_secret_ApiSecret* Ok;
        [FieldOffset(0)] public iroh_services_api_secret_FromEnvError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_iroh_services_api_secret_FromEnvError
    {
        public awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_iroh_services_api_secret_FromEnvError_Tag tag;
        public awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_iroh_services_api_secret_FromEnvError_Union u;
    }

    internal static global::AWIrohServices.ApiSecret.ApiSecret Take_awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_iroh_services_api_secret_FromEnvError(ref awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_iroh_services_api_secret_FromEnvError r)
    {
        if (r.tag == awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_iroh_services_api_secret_FromEnvError_Tag.Err)
        {
            var e = global::AWIrohServices.ApiSecret.FromEnvError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return global::AWIrohServices.ApiSecret.ApiSecret.Take(ref r.u.Ok);
    }

    public enum awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_awiroh_String_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_awiroh_String_Union
    {
        [FieldOffset(0)] public iroh_services_api_secret_ApiSecret* Ok;
        [FieldOffset(0)] public awiroh_String Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_awiroh_String
    {
        public awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_awiroh_String_Tag tag;
        public awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_awiroh_String_Union u;
    }

    internal static global::AWIrohServices.ApiSecret.ApiSecret Take_awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_awiroh_String(ref awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_awiroh_String r)
    {
        if (r.tag == awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_awiroh_String_Tag.Err)
        {
            var e = IrohSys.ToManagedString(r.u.Err);
            throw new global::AWIroh.IrohException(e);
        }
        return global::AWIrohServices.ApiSecret.ApiSecret.Take(ref r.u.Ok);
    }

    public enum awiroh_Result_awiroh_Option_awiroh_String_iroh_services_Error_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_awiroh_Option_awiroh_String_iroh_services_Error_Union
    {
        [FieldOffset(0)] public awiroh_Option_awiroh_String Ok;
        [FieldOffset(0)] public iroh_services_Error Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_awiroh_Option_awiroh_String_iroh_services_Error
    {
        public awiroh_Result_awiroh_Option_awiroh_String_iroh_services_Error_Tag tag;
        public awiroh_Result_awiroh_Option_awiroh_String_iroh_services_Error_Union u;
    }

    internal static string? Take_awiroh_Result_awiroh_Option_awiroh_String_iroh_services_Error(ref awiroh_Result_awiroh_Option_awiroh_String_iroh_services_Error r)
    {
        if (r.tag == awiroh_Result_awiroh_Option_awiroh_String_iroh_services_Error_Tag.Err)
        {
            var e = global::AWIrohServices.Error.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return IrohSys.Take_awiroh_Option_awiroh_String(ref r.u.Ok);
    }

    public enum awiroh_Result_awiroh_Unit_iroh_services_Error_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_awiroh_Unit_iroh_services_Error_Union
    {
        [FieldOffset(0)] public awiroh_Unit Ok;
        [FieldOffset(0)] public iroh_services_Error Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_awiroh_Unit_iroh_services_Error
    {
        public awiroh_Result_awiroh_Unit_iroh_services_Error_Tag tag;
        public awiroh_Result_awiroh_Unit_iroh_services_Error_Union u;
    }

    internal static void Take_awiroh_Result_awiroh_Unit_iroh_services_Error(ref awiroh_Result_awiroh_Unit_iroh_services_Error r)
    {
        if (r.tag == awiroh_Result_awiroh_Unit_iroh_services_Error_Tag.Err)
        {
            var e = global::AWIrohServices.Error.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
    }

    public enum awiroh_Result_iroh_services_Pong_iroh_services_Error_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_services_Pong_iroh_services_Error_Union
    {
        [FieldOffset(0)] public iroh_services_Pong Ok;
        [FieldOffset(0)] public iroh_services_Error Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_services_Pong_iroh_services_Error
    {
        public awiroh_Result_iroh_services_Pong_iroh_services_Error_Tag tag;
        public awiroh_Result_iroh_services_Pong_iroh_services_Error_Union u;
    }

    internal static global::AWIrohServices.Pong Take_awiroh_Result_iroh_services_Pong_iroh_services_Error(ref awiroh_Result_iroh_services_Pong_iroh_services_Error r)
    {
        if (r.tag == awiroh_Result_iroh_services_Pong_iroh_services_Error_Tag.Err)
        {
            var e = global::AWIrohServices.Error.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return global::AWIrohServices.Pong.Take(ref r.u.Ok);
    }

    public enum awiroh_Result_iroh_services_net_diagnostics_DiagnosticsReport_iroh_services_Error_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_services_net_diagnostics_DiagnosticsReport_iroh_services_Error_Union
    {
        [FieldOffset(0)] public iroh_services_net_diagnostics_DiagnosticsReport Ok;
        [FieldOffset(0)] public iroh_services_Error Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_services_net_diagnostics_DiagnosticsReport_iroh_services_Error
    {
        public awiroh_Result_iroh_services_net_diagnostics_DiagnosticsReport_iroh_services_Error_Tag tag;
        public awiroh_Result_iroh_services_net_diagnostics_DiagnosticsReport_iroh_services_Error_Union u;
    }

    internal static global::AWIrohServices.NetDiagnostics.DiagnosticsReport Take_awiroh_Result_iroh_services_net_diagnostics_DiagnosticsReport_iroh_services_Error(ref awiroh_Result_iroh_services_net_diagnostics_DiagnosticsReport_iroh_services_Error r)
    {
        if (r.tag == awiroh_Result_iroh_services_net_diagnostics_DiagnosticsReport_iroh_services_Error_Tag.Err)
        {
            var e = global::AWIrohServices.Error.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return global::AWIrohServices.NetDiagnostics.DiagnosticsReport.Take(ref r.u.Ok);
    }

    public enum awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError_Union
    {
        [FieldOffset(0)] public iroh_services_ClientBuilder* Ok;
        [FieldOffset(0)] public iroh_services_BuildError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError
    {
        public awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError_Tag tag;
        public awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError_Union u;
    }

    internal static global::AWIrohServices.ClientBuilder Take_awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError(ref awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError r)
    {
        if (r.tag == awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError_Tag.Err)
        {
            var e = global::AWIrohServices.BuildError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return global::AWIrohServices.ClientBuilder.Take(ref r.u.Ok);
    }

    public enum awiroh_Result_iroh_services_Client_ptr_iroh_services_BuildError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_services_Client_ptr_iroh_services_BuildError_Union
    {
        [FieldOffset(0)] public iroh_services_Client* Ok;
        [FieldOffset(0)] public iroh_services_BuildError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_services_Client_ptr_iroh_services_BuildError
    {
        public awiroh_Result_iroh_services_Client_ptr_iroh_services_BuildError_Tag tag;
        public awiroh_Result_iroh_services_Client_ptr_iroh_services_BuildError_Union u;
    }

    internal static global::AWIrohServices.Client Take_awiroh_Result_iroh_services_Client_ptr_iroh_services_BuildError(ref awiroh_Result_iroh_services_Client_ptr_iroh_services_BuildError r)
    {
        if (r.tag == awiroh_Result_iroh_services_Client_ptr_iroh_services_BuildError_Tag.Err)
        {
            var e = global::AWIrohServices.BuildError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return global::AWIrohServices.Client.Take(ref r.u.Ok);
    }

    public enum awiroh_Result_iroh_services_PresetBuilder_ptr_iroh_services_PresetError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_services_PresetBuilder_ptr_iroh_services_PresetError_Union
    {
        [FieldOffset(0)] public iroh_services_PresetBuilder* Ok;
        [FieldOffset(0)] public iroh_services_PresetError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_services_PresetBuilder_ptr_iroh_services_PresetError
    {
        public awiroh_Result_iroh_services_PresetBuilder_ptr_iroh_services_PresetError_Tag tag;
        public awiroh_Result_iroh_services_PresetBuilder_ptr_iroh_services_PresetError_Union u;
    }

    internal static global::AWIrohServices.PresetBuilder Take_awiroh_Result_iroh_services_PresetBuilder_ptr_iroh_services_PresetError(ref awiroh_Result_iroh_services_PresetBuilder_ptr_iroh_services_PresetError r)
    {
        if (r.tag == awiroh_Result_iroh_services_PresetBuilder_ptr_iroh_services_PresetError_Tag.Err)
        {
            var e = global::AWIrohServices.PresetError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return global::AWIrohServices.PresetBuilder.Take(ref r.u.Ok);
    }

    public enum awiroh_Result_iroh_services_IrohServicesPreset_ptr_iroh_services_PresetError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_services_IrohServicesPreset_ptr_iroh_services_PresetError_Union
    {
        [FieldOffset(0)] public iroh_services_IrohServicesPreset* Ok;
        [FieldOffset(0)] public iroh_services_PresetError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_services_IrohServicesPreset_ptr_iroh_services_PresetError
    {
        public awiroh_Result_iroh_services_IrohServicesPreset_ptr_iroh_services_PresetError_Tag tag;
        public awiroh_Result_iroh_services_IrohServicesPreset_ptr_iroh_services_PresetError_Union u;
    }

    internal static global::AWIrohServices.IrohServicesPreset Take_awiroh_Result_iroh_services_IrohServicesPreset_ptr_iroh_services_PresetError(ref awiroh_Result_iroh_services_IrohServicesPreset_ptr_iroh_services_PresetError r)
    {
        if (r.tag == awiroh_Result_iroh_services_IrohServicesPreset_ptr_iroh_services_PresetError_Tag.Err)
        {
            var e = global::AWIrohServices.PresetError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return global::AWIrohServices.IrohServicesPreset.Take(ref r.u.Ok);
    }

    public enum awiroh_Result_iroh_services_ApiToken_ptr_iroh_services_caps_OpenSshKeyError_ptr_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_services_ApiToken_ptr_iroh_services_caps_OpenSshKeyError_ptr_Union
    {
        [FieldOffset(0)] public iroh_services_ApiToken* Ok;
        [FieldOffset(0)] public iroh_services_caps_OpenSshKeyError* Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_services_ApiToken_ptr_iroh_services_caps_OpenSshKeyError_ptr
    {
        public awiroh_Result_iroh_services_ApiToken_ptr_iroh_services_caps_OpenSshKeyError_ptr_Tag tag;
        public awiroh_Result_iroh_services_ApiToken_ptr_iroh_services_caps_OpenSshKeyError_ptr_Union u;
    }

    internal static global::AWIrohServices.ApiToken Take_awiroh_Result_iroh_services_ApiToken_ptr_iroh_services_caps_OpenSshKeyError_ptr(ref awiroh_Result_iroh_services_ApiToken_ptr_iroh_services_caps_OpenSshKeyError_ptr r)
    {
        if (r.tag == awiroh_Result_iroh_services_ApiToken_ptr_iroh_services_caps_OpenSshKeyError_ptr_Tag.Err)
        {
            var e = global::AWIrohServices.Caps.OpenSshKeyError.Take(ref r.u.Err);
            throw new global::AWIroh.IrohException<global::AWIrohServices.Caps.OpenSshKeyError>(e, e.ToString()!);
        }
        return global::AWIrohServices.ApiToken.Take(ref r.u.Ok);
    }
}
