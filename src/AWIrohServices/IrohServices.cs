using IrohSys = global::AWIrohServices.IrohServicesSys;

#pragma warning disable CS1591

namespace AWIrohServices;

public static unsafe partial class Module
{
    /// <summary>
    /// Version of this crate.
    /// </summary>
    public const string IrohServicesVersion = IrohSys.iroh_services_IROH_SERVICES_VERSION;

    /// <summary>
    /// The main ALPN for connecting from the client to the cloud node.
    /// </summary>
    public static global::System.ReadOnlySpan<byte> Alpn => IrohSys.iroh_services_ALPN;

    /// <summary>
    /// The ALPN for cloud-to-endpoint network diagnostics connections.
    /// </summary>
    public static global::System.ReadOnlySpan<byte> ClientHostAlpn => IrohSys.iroh_services_CLIENT_HOST_ALPN;

    /// <summary>
    /// Start a new <see cref="AWIrohServices.IrohServicesPreset"/> builder seeded with iroh-services defaults: the n0 production relay map and no explicit secret key (the endpoint will generate one at bind time).
    /// </summary>
    /// <remarks>
    /// <para>
    /// The built preset applies <c>presets.N0</c> and then overlays its relay map, so leaving <c>PresetBuilder.Relays</c> unset gives you plain <c>N0</c> plus a project access token for the public relays:
    /// </para>
    /// <code>
    /// let preset = iroh_services::preset().api_secret_from_env()?.build()?;
    /// let endpoint = iroh::Endpoint::bind(preset.clone()).await?;
    /// // reuses the preset's api secret, no need to pass it twice
    /// let client = preset.client_builder(&amp;endpoint).build().await?;
    /// </code>
    /// </remarks>
    public static unsafe global::AWIrohServices.PresetBuilder Preset()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_preset();
        IrohSys.CheckPanic();
        return global::AWIrohServices.PresetBuilder.Take(ref __r);
    }
}

/// <summary>
/// Protocol handler for cloud-to-endpoint connections.
/// </summary>
public sealed unsafe partial class ClientHost : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal ClientHost(IrohSys.iroh_services_ClientHost* handle)
    {
        this.handle = (nint)handle;
    }

    ~ClientHost()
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
            IrohSys.iroh_services_ClientHost_free((IrohSys.iroh_services_ClientHost*)h);
    }

    internal IrohSys.iroh_services_ClientHost* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(ClientHost));
            return (IrohSys.iroh_services_ClientHost*)h;
        }
    }

    internal IrohSys.iroh_services_ClientHost* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This ClientHost is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(ClientHost));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_services_ClientHost*)h;
    }

    internal static global::AWIrohServices.ClientHost Take(ref IrohSys.iroh_services_ClientHost* p)
    {
        var r = new global::AWIrohServices.ClientHost(p);
        p = null;
        return r;
    }

    internal static global::AWIrohServices.ClientHost Borrow(IrohSys.iroh_services_ClientHost* p)
    {
        var r = new global::AWIrohServices.ClientHost(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    public static unsafe global::AWIrohServices.ClientHost New(global::AWIroh.Endpoint.Endpoint @endpoint)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_ClientHost_new(__a.Keep(@endpoint).Ptr);
        IrohSys.CheckPanic();
        return global::AWIrohServices.ClientHost.Take(ref __r);
    }
}

/// <summary>
/// An opaque capability token issued by iroh-services.
/// </summary>
public sealed unsafe partial class ApiToken : global::System.IDisposable, global::System.IEquatable<global::AWIrohServices.ApiToken>
{
    private nint handle;
    private bool borrowed;

    internal ApiToken(IrohSys.iroh_services_ApiToken* handle)
    {
        this.handle = (nint)handle;
    }

    ~ApiToken()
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
            IrohSys.iroh_services_ApiToken_free((IrohSys.iroh_services_ApiToken*)h);
    }

    internal IrohSys.iroh_services_ApiToken* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(ApiToken));
            return (IrohSys.iroh_services_ApiToken*)h;
        }
    }

    internal IrohSys.iroh_services_ApiToken* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This ApiToken is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(ApiToken));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_services_ApiToken*)h;
    }

    internal static global::AWIrohServices.ApiToken Take(ref IrohSys.iroh_services_ApiToken* p)
    {
        var r = new global::AWIrohServices.ApiToken(p);
        p = null;
        return r;
    }

    internal static global::AWIrohServices.ApiToken Borrow(IrohSys.iroh_services_ApiToken* p)
    {
        var r = new global::AWIrohServices.ApiToken(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Returns the encoded token.
    /// </summary>
    public unsafe byte[] Encode()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_ApiToken_encode(Ptr);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Vec_byte(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Vec_byte(&__r);
        }
    }

    public unsafe global::AWIrohServices.ApiToken Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_ApiToken_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIrohServices.ApiToken.Take(ref __r);
    }

    public bool Equals(global::AWIrohServices.ApiToken? other)
    {
        return other is not null && EqualsCore(other);
    }

    private unsafe bool EqualsCore(global::AWIrohServices.ApiToken @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_ApiToken_eq(Ptr, __a.Keep(@other).Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    public override bool Equals(object? obj)
    {
        return obj is global::AWIrohServices.ApiToken other && Equals(other);
    }

    public static bool operator ==(global::AWIrohServices.ApiToken? left, global::AWIrohServices.ApiToken? right)
    {
        return left is null ? right is null : right is not null && left.Equals(right);
    }

    public static bool operator !=(global::AWIrohServices.ApiToken? left, global::AWIrohServices.ApiToken? right)
    {
        return !(left == right);
    }

    public override int GetHashCode()
    {
        return 0;
    }
}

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
public sealed unsafe partial class Client : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal Client(IrohSys.iroh_services_Client* handle)
    {
        this.handle = (nint)handle;
    }

    ~Client()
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
            IrohSys.iroh_services_Client_free((IrohSys.iroh_services_Client*)h);
    }

    internal IrohSys.iroh_services_Client* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(Client));
            return (IrohSys.iroh_services_Client*)h;
        }
    }

    internal IrohSys.iroh_services_Client* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This Client is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(Client));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_services_Client*)h;
    }

    internal static global::AWIrohServices.Client Take(ref IrohSys.iroh_services_Client* p)
    {
        var r = new global::AWIrohServices.Client(p);
        p = null;
        return r;
    }

    internal static global::AWIrohServices.Client Borrow(IrohSys.iroh_services_Client* p)
    {
        var r = new global::AWIrohServices.Client(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    public static unsafe global::AWIrohServices.ClientBuilder Builder(global::AWIroh.Endpoint.Endpoint @endpoint)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_Client_builder(__a.Keep(@endpoint).Ptr);
        IrohSys.CheckPanic();
        return global::AWIrohServices.ClientBuilder.Take(ref __r);
    }

    /// <summary>
    /// Read the current endpoint name from the local client.
    /// </summary>
    public unsafe global::System.Threading.Tasks.Task<string?> Name(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<string?>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Option_awiroh_String_iroh_services_Error*)__r;
            return IrohSys.Take_awiroh_Result_awiroh_Option_awiroh_String_iroh_services_Error(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_services_Client_name(Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Read the current endpoint group from the local client.
    /// </summary>
    public unsafe global::System.Threading.Tasks.Task<string?> Group(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<string?>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Option_awiroh_String_iroh_services_Error*)__r;
            return IrohSys.Take_awiroh_Result_awiroh_Option_awiroh_String_iroh_services_Error(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_services_Client_group(Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Name the active endpoint cloud-side.
    /// </summary>
    /// <remarks>
    /// <para>
    /// names can be any UTF-8 string, with a min length of 2 bytes, and maximum length of 128 bytes. **name uniqueness is not enforced.**
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task SetName(string @name, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<object?>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Unit_iroh_services_Error*)__r;
            IrohSys.Take_awiroh_Result_awiroh_Unit_iroh_services_Error(ref __v);
            return null;
        }, cancellationToken);
        __op.Keep(this);
        var __a_name = __a.String(@name);
        __op.Start(IrohSys.iroh_services_Client_set_name(Ptr, &__a_name, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Attach the active endpoint to a single named group cloud-side.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A group name must be 2 to 128 bytes of UTF-8.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task SetGroup(string @group, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<object?>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Unit_iroh_services_Error*)__r;
            IrohSys.Take_awiroh_Result_awiroh_Unit_iroh_services_Error(ref __v);
            return null;
        }, cancellationToken);
        __op.Keep(this);
        var __a_group = __a.String(@group);
        __op.Start(IrohSys.iroh_services_Client_set_group(Ptr, &__a_group, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Replace the arbitrary key-value attributes on the active endpoint cloud-side.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Accepts any iterable of <c>(key, value)</c> pairs (arrays of tuples, <c>Vec</c>s, <c>HashMap</c>s, <c>BTreeMap</c>s, etc.), so most calls fit on a single line:
    /// </para>
    /// <code>
    /// client
    ///     .set_attributes([("env", "prod"), ("region", "us-west")])
    ///     .await?;
    /// </code>
    /// <para>
    /// Each key must be 2 to 128 bytes of UTF-8; values may be empty and are limited to 128 bytes; at most 128 entries are allowed. Each call fully replaces the prior set; passing an empty iterator clears all attributes.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task SetAttributes((string, string)[] @attrs, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<object?>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Unit_iroh_services_Error*)__r;
            IrohSys.Take_awiroh_Result_awiroh_Unit_iroh_services_Error(ref __v);
            return null;
        }, cancellationToken);
        __op.Keep(this);
        var __a_attrs = IrohSys.ToSys_awiroh_Vec_awiroh_Tuple2_awiroh_String_awiroh_String(@attrs, __a);
        __op.Start(IrohSys.iroh_services_Client_set_attributes(Ptr, &__a_attrs, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Set or replace a single attribute, merging it into the endpoint's existing attributes rather than replacing the whole set.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A convenience over <c>set_attributes</c> when you only need to change one value. The key must be 2 to 128 bytes of UTF-8 and the value is limited to 128 bytes; the merged set must stay within 128 entries.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task SetAttribute(string @key, string @value, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<object?>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Unit_iroh_services_Error*)__r;
            IrohSys.Take_awiroh_Result_awiroh_Unit_iroh_services_Error(ref __v);
            return null;
        }, cancellationToken);
        __op.Keep(this);
        var __a_key = __a.String(@key);
        var __a_value = __a.String(@value);
        __op.Start(IrohSys.iroh_services_Client_set_attribute(Ptr, &__a_key, &__a_value, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Pings the remote node.
    /// </summary>
    public unsafe global::System.Threading.Tasks.Task<global::AWIrohServices.Pong> Ping(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIrohServices.Pong>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_iroh_services_Pong_iroh_services_Error*)__r;
            return IrohSys.Take_awiroh_Result_iroh_services_Pong_iroh_services_Error(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_services_Client_ping(Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// immediately send a single dump of metrics to iroh-services. It's not necessary to call this function if you're using a non-zero metrics interval, which will automatically propagate metrics on the set interval for you
    /// </summary>
    public unsafe global::System.Threading.Tasks.Task PushMetrics(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<object?>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Unit_iroh_services_Error*)__r;
            IrohSys.Take_awiroh_Result_awiroh_Unit_iroh_services_Error(ref __v);
            return null;
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_services_Client_push_metrics(Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Shuts down the client, after pushing one final round of metrics.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Calling this aborts any inflight requests, and all subsequent requests triggered via methods on <c>Self</c> will fail. If the client is currently connected, it will send one final metrics update before shutting down the client actor.
    /// </para>
    /// <para>
    /// Dropping the client without calling this method immediately stops the actor without a final metrics push.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task Shutdown(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<object?>(static __r =>
        {
            return null;
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_services_Client_shutdown(Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Grant capabilities to a remote endpoint. Creates a signed RCAN token and sends it to iroh-services for storage. The remote can then use this token when dialing back to authorize its requests.
    /// </summary>
    public unsafe global::System.Threading.Tasks.Task GrantCapability(global::AWIroh.PublicKey @remote_id, global::AWIrohServices.Caps.Caps @caps, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<object?>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Unit_iroh_services_Error*)__r;
            IrohSys.Take_awiroh_Result_awiroh_Unit_iroh_services_Error(ref __v);
            return null;
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_services_Client_grant_capability(Ptr, @remote_id.inner, @caps.Release(), &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// run local network status diagnostics, optionally uploading the results
    /// </summary>
    public unsafe global::System.Threading.Tasks.Task<global::AWIrohServices.NetDiagnostics.DiagnosticsReport> NetDiagnostics(bool @send, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIrohServices.NetDiagnostics.DiagnosticsReport>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_iroh_services_net_diagnostics_DiagnosticsReport_iroh_services_Error*)__r;
            return IrohSys.Take_awiroh_Result_iroh_services_net_diagnostics_DiagnosticsReport_iroh_services_Error(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_services_Client_net_diagnostics(Ptr, @send, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    public unsafe global::AWIrohServices.Client Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_Client_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIrohServices.Client.Take(ref __r);
    }
}

/// <summary>
/// ClientBuilder provides configures and builds a iroh-services client, typically created with <c>Client.Builder</c>
/// </summary>
public sealed unsafe partial class ClientBuilder : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal ClientBuilder(IrohSys.iroh_services_ClientBuilder* handle)
    {
        this.handle = (nint)handle;
    }

    ~ClientBuilder()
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
            IrohSys.iroh_services_ClientBuilder_free((IrohSys.iroh_services_ClientBuilder*)h);
    }

    internal IrohSys.iroh_services_ClientBuilder* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(ClientBuilder));
            return (IrohSys.iroh_services_ClientBuilder*)h;
        }
    }

    internal IrohSys.iroh_services_ClientBuilder* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This ClientBuilder is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(ClientBuilder));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_services_ClientBuilder*)h;
    }

    internal static global::AWIrohServices.ClientBuilder Take(ref IrohSys.iroh_services_ClientBuilder* p)
    {
        var r = new global::AWIrohServices.ClientBuilder(p);
        p = null;
        return r;
    }

    internal static global::AWIrohServices.ClientBuilder Borrow(IrohSys.iroh_services_ClientBuilder* p)
    {
        var r = new global::AWIrohServices.ClientBuilder(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    public static unsafe global::AWIrohServices.ClientBuilder New(global::AWIroh.Endpoint.Endpoint @endpoint)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_ClientBuilder_new(__a.Keep(@endpoint).Ptr);
        IrohSys.CheckPanic();
        return global::AWIrohServices.ClientBuilder.Take(ref __r);
    }

    /// <summary>
    /// Set the metrics collection interval
    /// </summary>
    /// <remarks>
    /// <para>
    /// Defaults to enabled, every 60 seconds.
    /// </para>
    /// </remarks>
    public unsafe global::AWIrohServices.ClientBuilder MetricsInterval(global::System.TimeSpan @interval)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_ClientBuilder_metrics_interval(Release(), IrohSys.FromTimeSpan(@interval));
        IrohSys.CheckPanic();
        return global::AWIrohServices.ClientBuilder.Take(ref __r);
    }

    /// <summary>
    /// Disable metrics collection.
    /// </summary>
    public unsafe global::AWIrohServices.ClientBuilder DisableMetricsInterval()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_ClientBuilder_disable_metrics_interval(Release());
        IrohSys.CheckPanic();
        return global::AWIrohServices.ClientBuilder.Take(ref __r);
    }

    /// <summary>
    /// Set an optional human-readable name for the endpoint, making its metrics easier to identify.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Often a database user id, machine name, or other stable identifier from your application. A name must be 2 to 128 bytes of UTF-8; uniqueness is not enforced, so different endpoints may share a name.
    /// </para>
    /// <para>
    /// Validation errors are returned here. The name is sent to the server after the client authenticates; a failure to send it at that point is logged at warn level rather than returned; use <c>Client.SetName</c> to set it later with explicit error handling.
    /// </para>
    /// </remarks>
    public unsafe global::AWIrohServices.ClientBuilder Name(string @name)
    {
        using var __a = new IrohSys.Arena();
        var __a_name = __a.String(@name);
        var __r = IrohSys.iroh_services_ClientBuilder_name(Release(), &__a_name);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError(&__r);
        }
    }

    /// <summary>
    /// Attach the endpoint to a single named group when the client first authenticates.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A group name must be 2 to 128 bytes of UTF-8. Validation errors are returned here. The group is sent to the server after the client authenticates; a failure to send it at that point is logged at warn level rather than returned; use <c>Client.SetGroup</c> to set it later with explicit error handling.
    /// </para>
    /// </remarks>
    public unsafe global::AWIrohServices.ClientBuilder Group(string @group)
    {
        using var __a = new IrohSys.Arena();
        var __a_group = __a.String(@group);
        var __r = IrohSys.iroh_services_ClientBuilder_group(Release(), &__a_group);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError(&__r);
        }
    }

    /// <summary>
    /// Attach arbitrary key-value attributes to the endpoint when the client first authenticates. Accepts any iterable of <c>(key, value)</c> pairs:
    /// </summary>
    /// <remarks>
    /// <code>
    /// let _ = Client::builder(endpoint).attributes([("env", "prod"), ("region", "us-west")])?;
    /// </code>
    /// <para>
    /// Each key must be 2 to 128 bytes of UTF-8; values may be empty and are capped at 128 bytes; at most 128 entries are allowed. Validation errors are returned here. The attributes are sent to the server after the client authenticates; a failure to send them at that point is logged at warn level rather than returned; use <c>Client.SetAttributes</c> to set them later with explicit error handling.
    /// </para>
    /// </remarks>
    public unsafe global::AWIrohServices.ClientBuilder Attributes((string, string)[] @attrs)
    {
        using var __a = new IrohSys.Arena();
        var __a_attrs = IrohSys.ToSys_awiroh_Vec_awiroh_Tuple2_awiroh_String_awiroh_String(@attrs, __a);
        var __r = IrohSys.iroh_services_ClientBuilder_attributes(Release(), &__a_attrs);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError(&__r);
        }
    }

    /// <summary>
    /// Check IROH_SERVICES_API_SECRET environment variable for a valid API secret
    /// </summary>
    public unsafe global::AWIrohServices.ClientBuilder ApiSecretFromEnv()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_ClientBuilder_api_secret_from_env(Release());
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError(&__r);
        }
    }

    /// <summary>
    /// set client API secret from an encoded string
    /// </summary>
    public unsafe global::AWIrohServices.ClientBuilder ApiSecretFromStr(string @secret_key)
    {
        using var __a = new IrohSys.Arena();
        var __a_secret_key = __a.String(@secret_key);
        var __r = IrohSys.iroh_services_ClientBuilder_api_secret_from_str(Release(), &__a_secret_key);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError(&__r);
        }
    }

    /// <summary>
    /// Use a shared secret &amp; remote iroh-services endpoint ID contained within a ticket to construct a iroh-services client. The resulting client will have "Client" capabilities.
    /// </summary>
    /// <remarks>
    /// <para>
    /// API secrets include remote details within them, and will set both the remote and capability token values on the builder
    /// </para>
    /// </remarks>
    public unsafe global::AWIrohServices.ClientBuilder ApiSecret(global::AWIrohServices.ApiSecret.ApiSecret @ticket)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_ClientBuilder_api_secret(Release(), @ticket.Release());
        IrohSys.CheckPanic();
        return global::AWIrohServices.ClientBuilder.Take(ref __r);
    }

    /// <summary>
    /// Creates the capability from the provided PEM-encoded OpenSSH ed25519 private key.
    /// </summary>
    public unsafe global::AWIrohServices.ClientBuilder SshKey(string @pem)
    {
        using var __a = new IrohSys.Arena();
        var __a_pem = __a.String(@pem);
        var __r = IrohSys.iroh_services_ClientBuilder_ssh_key(Release(), &__a_pem);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError(&__r);
        }
    }

    /// <summary>
    /// Sets the remote to dial, must be provided either directly by calling this method, or through calling the api_secret builder methods.
    /// </summary>
    public unsafe global::AWIrohServices.ClientBuilder Remote(global::AWIroh.EndpointAddr @remote)
    {
        using var __a = new IrohSys.Arena();
        var __a_remote = @remote.ToSys(__a);
        var __r = IrohSys.iroh_services_ClientBuilder_remote(Release(), &__a_remote);
        IrohSys.CheckPanic();
        return global::AWIrohServices.ClientBuilder.Take(ref __r);
    }

    /// <summary>
    /// Create a new client, connected to the provide service node
    /// </summary>
    public unsafe global::System.Threading.Tasks.Task<global::AWIrohServices.Client> Build(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIrohServices.Client>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_iroh_services_Client_ptr_iroh_services_BuildError*)__r;
            return IrohSys.Take_awiroh_Result_iroh_services_Client_ptr_iroh_services_BuildError(ref __v);
        }, cancellationToken);
        __op.Start(IrohSys.iroh_services_ClientBuilder_build(Release(), &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }
}

/// <summary>
/// An iroh endpoint preset configured for iroh-services. Build one with <c>preset</c> or <c>IrohServicesPreset.Builder</c>, then pass it to <c>Endpoint.Builder</c>.
/// </summary>
public sealed unsafe partial class IrohServicesPreset : global::System.IDisposable, global::AWIroh.Endpoint.Presets.Preset
{
    private nint handle;
    private bool borrowed;

    internal IrohServicesPreset(IrohSys.iroh_services_IrohServicesPreset* handle)
    {
        this.handle = (nint)handle;
    }

    ~IrohServicesPreset()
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
            IrohSys.iroh_services_IrohServicesPreset_free((IrohSys.iroh_services_IrohServicesPreset*)h);
    }

    internal IrohSys.iroh_services_IrohServicesPreset* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(IrohServicesPreset));
            return (IrohSys.iroh_services_IrohServicesPreset*)h;
        }
    }

    internal IrohSys.iroh_services_IrohServicesPreset* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This IrohServicesPreset is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(IrohServicesPreset));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_services_IrohServicesPreset*)h;
    }

    internal static global::AWIrohServices.IrohServicesPreset Take(ref IrohSys.iroh_services_IrohServicesPreset* p)
    {
        var r = new global::AWIrohServices.IrohServicesPreset(p);
        p = null;
        return r;
    }

    internal static global::AWIrohServices.IrohServicesPreset Borrow(IrohSys.iroh_services_IrohServicesPreset* p)
    {
        var r = new global::AWIrohServices.IrohServicesPreset(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Start a new builder seeded with iroh-services defaults. Equivalent to the free-standing <c>preset</c> function.
    /// </summary>
    public static unsafe global::AWIrohServices.PresetBuilder Builder()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_IrohServicesPreset_builder();
        IrohSys.CheckPanic();
        return global::AWIrohServices.PresetBuilder.Take(ref __r);
    }

    /// <summary>
    /// Returns the <see cref="AWIrohServices.ApiSecret.ApiSecret"/> used to create this preset. Useful for handing the same secret to a <see cref="AWIrohServices.Client"/> without plumbing it through twice.
    /// </summary>
    public unsafe global::AWIrohServices.ApiSecret.ApiSecret ApiSecret()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_IrohServicesPreset_api_secret(Ptr);
        IrohSys.CheckPanic();
        return global::AWIrohServices.ApiSecret.ApiSecret.Take(ref __r);
    }

    /// <summary>
    /// Returns a <see cref="AWIrohServices.ClientBuilder"/> pre-configured with this preset's API secret.
    /// </summary>
    public unsafe global::AWIrohServices.ClientBuilder ClientBuilder(global::AWIroh.Endpoint.Endpoint @endpoint)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_IrohServicesPreset_client_builder(Ptr, __a.Keep(@endpoint).Ptr);
        IrohSys.CheckPanic();
        return global::AWIrohServices.ClientBuilder.Take(ref __r);
    }

    public unsafe global::AWIrohServices.IrohServicesPreset Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_IrohServicesPreset_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIrohServices.IrohServicesPreset.Take(ref __r);
    }

    /// <summary>
    /// Applies the configuration to the passed in <see cref="AWIroh.Endpoint.Builder"/>.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.Builder Apply(global::AWIroh.Endpoint.Builder @builder)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_IrohServicesPreset_Preset_apply(Release(), @builder.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }
}

/// <summary>
/// Fluent builder for <see cref="AWIrohServices.IrohServicesPreset"/>. Construct one through <c>preset</c> or <c>IrohServicesPreset.Builder</c>.
/// </summary>
public sealed unsafe partial class PresetBuilder : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal PresetBuilder(IrohSys.iroh_services_PresetBuilder* handle)
    {
        this.handle = (nint)handle;
    }

    ~PresetBuilder()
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
            IrohSys.iroh_services_PresetBuilder_free((IrohSys.iroh_services_PresetBuilder*)h);
    }

    internal IrohSys.iroh_services_PresetBuilder* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(PresetBuilder));
            return (IrohSys.iroh_services_PresetBuilder*)h;
        }
    }

    internal IrohSys.iroh_services_PresetBuilder* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This PresetBuilder is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(PresetBuilder));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_services_PresetBuilder*)h;
    }

    internal static global::AWIrohServices.PresetBuilder Take(ref IrohSys.iroh_services_PresetBuilder* p)
    {
        var r = new global::AWIrohServices.PresetBuilder(p);
        p = null;
        return r;
    }

    internal static global::AWIrohServices.PresetBuilder Borrow(IrohSys.iroh_services_PresetBuilder* p)
    {
        var r = new global::AWIrohServices.PresetBuilder(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Set the endpoint's long-lived <see cref="AWIroh.SecretKey"/>. If left unset the endpoint will generate a fresh random key at bind time.
    /// </summary>
    public unsafe global::AWIrohServices.PresetBuilder SecretKey(global::AWIroh.SecretKey @secret_key)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_PresetBuilder_secret_key(Release(), @secret_key.Release());
        IrohSys.CheckPanic();
        return global::AWIrohServices.PresetBuilder.Take(ref __r);
    }

    /// <summary>
    /// Set relay URLs. This method accepts any iterator of &amp;str, allowing the common pattern:
    /// </summary>
    /// <remarks>
    /// <code>
    /// fn build() -&gt; anyhow::Result&lt;()&gt; {
    ///     let _preset = iroh_services::preset()
    ///         .relays([
    ///             "https://us-east1.project_username.iroh.link",
    ///             "https://eu-west1.project_username.iroh.link",
    ///             "https://eu-central1.project_username.iroh.link",
    ///         ])?
    ///         .api_secret_from_env()?
    ///         .build()?;
    ///     Ok(())
    /// }
    /// </code>
    /// </remarks>
    public unsafe global::AWIrohServices.PresetBuilder Relays(string[] @relays)
    {
        using var __a = new IrohSys.Arena();
        var __a_relays = IrohSys.ToSys_awiroh_Vec_awiroh_String(@relays, __a);
        var __r = IrohSys.iroh_services_PresetBuilder_relays(Release(), &__a_relays);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_services_PresetBuilder_ptr_iroh_services_PresetError(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_services_PresetBuilder_ptr_iroh_services_PresetError(&__r);
        }
    }

    /// <summary>
    /// Pick relays via a <see cref="AWIroh.Endpoint.RelayMode"/> (e.g. <c>RelayMode::Staging</c> or a pre-built <c>RelayMode::Custom(RelayMap)</c>).
    /// </summary>
    public unsafe global::AWIrohServices.PresetBuilder RelayMode(global::AWIroh.Endpoint.RelayMode @mode)
    {
        using var __a = new IrohSys.Arena();
        var __a_mode = @mode.ToSys(__a);
        var __r = IrohSys.iroh_services_PresetBuilder_relay_mode(Release(), &__a_mode);
        IrohSys.CheckPanic();
        return global::AWIrohServices.PresetBuilder.Take(ref __r);
    }

    /// <summary>
    /// Pass in a <see cref="AWIroh.RelayMap"/> directly, bypassing URL parsing.
    /// </summary>
    public unsafe global::AWIrohServices.PresetBuilder RelayMap(global::AWIroh.RelayMap @map)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_PresetBuilder_relay_map(Release(), @map.Release());
        IrohSys.CheckPanic();
        return global::AWIrohServices.PresetBuilder.Take(ref __r);
    }

    /// <summary>
    /// Check IROH_SERVICES_API_SECRET environment variable for a valid API secret
    /// </summary>
    public unsafe global::AWIrohServices.PresetBuilder ApiSecretFromEnv()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_PresetBuilder_api_secret_from_env(Release());
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_services_PresetBuilder_ptr_iroh_services_PresetError(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_services_PresetBuilder_ptr_iroh_services_PresetError(&__r);
        }
    }

    /// <summary>
    /// set client API secret from an encoded string
    /// </summary>
    public unsafe global::AWIrohServices.PresetBuilder ApiSecretFromStr(string @secret_key)
    {
        using var __a = new IrohSys.Arena();
        var __a_secret_key = __a.String(@secret_key);
        var __r = IrohSys.iroh_services_PresetBuilder_api_secret_from_str(Release(), &__a_secret_key);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_services_PresetBuilder_ptr_iroh_services_PresetError(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_services_PresetBuilder_ptr_iroh_services_PresetError(&__r);
        }
    }

    /// <summary>
    /// Stash an <see cref="AWIrohServices.ApiSecret.ApiSecret"/> on the preset so callers can retrieve it later via <c>IrohServicesPreset.ApiSecret</c> when constructing a client.
    /// </summary>
    public unsafe global::AWIrohServices.PresetBuilder ApiSecret(global::AWIrohServices.ApiSecret.ApiSecret @api_secret)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_PresetBuilder_api_secret(Release(), @api_secret.Release());
        IrohSys.CheckPanic();
        return global::AWIrohServices.PresetBuilder.Take(ref __r);
    }

    /// <summary>
    /// Finalize the configuration into an <see cref="AWIrohServices.IrohServicesPreset"/>.
    /// </summary>
    public unsafe global::AWIrohServices.IrohServicesPreset Build()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_PresetBuilder_build(Release());
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_services_IrohServicesPreset_ptr_iroh_services_PresetError(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_services_IrohServicesPreset_ptr_iroh_services_PresetError(&__r);
        }
    }

    public unsafe global::AWIrohServices.PresetBuilder Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_PresetBuilder_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIrohServices.PresetBuilder.Take(ref __r);
    }
}

/// <summary>
/// A response to <c>Client.Ping</c>.
/// </summary>
public sealed unsafe partial record Pong
{
    public required byte[] ReqId { get; init; }

    internal static global::AWIrohServices.Pong Take(ref IrohSys.iroh_services_Pong s)
    {
        return new global::AWIrohServices.Pong
        {
            ReqId = global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan(ref s.req_id[0], 16).ToArray(),
        };
    }

    internal IrohSys.iroh_services_Pong ToSys(IrohSys.Arena a)
    {
        var r = new IrohSys.iroh_services_Pong
        {
        };
        global::System.MemoryExtensions.AsSpan(ReqId, 0, global::System.Math.Min(ReqId.Length, 16)).CopyTo(global::System.Runtime.InteropServices.MemoryMarshal.CreateSpan(ref r.req_id[0], 16));
        return r;
    }
}

/// <summary>
/// Error returned by <see cref="AWIrohServices.PresetBuilder"/>.
/// </summary>
public unsafe partial struct PresetError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        InvalidRelayUrl = IrohSys.iroh_services_PresetError_Tag.InvalidRelayUrl,
        ApiSecretEnv = IrohSys.iroh_services_PresetError_Tag.ApiSecretEnv,
        ApiSecretParse = IrohSys.iroh_services_PresetError_Tag.ApiSecretParse,
        MissingApiSecret = IrohSys.iroh_services_PresetError_Tag.MissingApiSecret,
    }

    public struct InvalidRelayUrlBody
    {
        public string Url;

        public global::AWIroh.RelayUrlParseError Source;
    }

    public struct ApiSecretEnvBody
    {
        public global::AWIrohServices.ApiSecret.FromEnvError Source;
    }

    public struct ApiSecretParseBody
    {
        public string Source;
    }

    public Kind Tag;

    public InvalidRelayUrlBody InvalidRelayUrl;

    public ApiSecretEnvBody ApiSecretEnv;

    public ApiSecretParseBody ApiSecretParse;

    internal static global::AWIrohServices.PresetError Take(ref IrohSys.iroh_services_PresetError s)
    {
        var r = new global::AWIrohServices.PresetError { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_services_PresetError_Tag.InvalidRelayUrl:
                r.InvalidRelayUrl.Url = IrohSys.ToManagedString(s.u.InvalidRelayUrl.url);
                r.InvalidRelayUrl.Source = global::AWIroh.RelayUrlParseError.Take(ref s.u.InvalidRelayUrl.source);
                break;
            case IrohSys.iroh_services_PresetError_Tag.ApiSecretEnv:
                r.ApiSecretEnv.Source = global::AWIrohServices.ApiSecret.FromEnvError.Take(ref s.u.ApiSecretEnv.source);
                break;
            case IrohSys.iroh_services_PresetError_Tag.ApiSecretParse:
                r.ApiSecretParse.Source = IrohSys.ToManagedString(s.u.ApiSecretParse.source);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_services_PresetError ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_services_PresetError { tag = (IrohSys.iroh_services_PresetError_Tag)Tag };
        switch (Tag)
        {
            case Kind.InvalidRelayUrl:
                s.u.InvalidRelayUrl.url = a.String(InvalidRelayUrl.Url);
                s.u.InvalidRelayUrl.source = a.Keep(InvalidRelayUrl.Source).Ptr;
                break;
            case Kind.ApiSecretEnv:
                s.u.ApiSecretEnv.source = ApiSecretEnv.Source.ToSys(a);
                break;
            case Kind.ApiSecretParse:
                s.u.ApiSecretParse.source = a.String(ApiSecretParse.Source);
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.InvalidRelayUrl:
                return $"Invalid relay url {InvalidRelayUrl.Url}";
            case Kind.ApiSecretEnv:
                return $"Failed to read the api secret from {IrohSys.iroh_services_api_secret_API_SECRET_ENV_VAR_NAME}";
            case Kind.ApiSecretParse:
                return $"Invalid api secret";
            case Kind.MissingApiSecret:
                return $"An api secret is required to build the iroh-services preset";
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        switch (Tag)
        {
            case Kind.InvalidRelayUrl:
                return new global::AWIroh.IrohException<global::AWIroh.RelayUrlParseError>(InvalidRelayUrl.Source, InvalidRelayUrl.Source.ToString()!);
            case Kind.ApiSecretEnv:
                return global::AWIroh.IrohException.From(ApiSecretEnv.Source);
            case Kind.ApiSecretParse:
                return new global::AWIroh.IrohException(ApiSecretParse.Source);
        }
        return null;
    }
}

public unsafe partial struct BuildError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        MissingRemote = IrohSys.iroh_services_BuildError_Tag.MissingRemote,
        MissingCapability = IrohSys.iroh_services_BuildError_Tag.MissingCapability,
        Unauthorized = IrohSys.iroh_services_BuildError_Tag.Unauthorized,
        Remote = IrohSys.iroh_services_BuildError_Tag.Remote,
        InvalidName = IrohSys.iroh_services_BuildError_Tag.InvalidName,
        InvalidGroup = IrohSys.iroh_services_BuildError_Tag.InvalidGroup,
        InvalidAttributes = IrohSys.iroh_services_BuildError_Tag.InvalidAttributes,
        ApiSecretEnv = IrohSys.iroh_services_BuildError_Tag.ApiSecretEnv,
        ApiSecretParse = IrohSys.iroh_services_BuildError_Tag.ApiSecretParse,
        SshKey = IrohSys.iroh_services_BuildError_Tag.SshKey,
        SshKeyFile = IrohSys.iroh_services_BuildError_Tag.SshKeyFile,
    }

    public struct RemoteBody
    {
        public global::AWIrohServices.RemoteError Source;
    }

    public struct InvalidNameBody
    {
        public global::AWIrohServices.ValidateNameError Source;
    }

    public struct InvalidGroupBody
    {
        public global::AWIrohServices.ValidateNameError Source;
    }

    public struct InvalidAttributesBody
    {
        public global::AWIrohServices.ValidateAttributesError Source;
    }

    public struct ApiSecretEnvBody
    {
        public global::AWIrohServices.ApiSecret.FromEnvError Source;
    }

    public struct ApiSecretParseBody
    {
        public string Source;
    }

    public struct SshKeyBody
    {
        public global::AWIrohServices.Caps.OpenSshKeyError Source;
    }

    public struct SshKeyFileBody
    {
        public string Source;
    }

    public Kind Tag;

    public RemoteBody Remote;

    public InvalidNameBody InvalidName;

    public InvalidGroupBody InvalidGroup;

    public InvalidAttributesBody InvalidAttributes;

    public ApiSecretEnvBody ApiSecretEnv;

    public ApiSecretParseBody ApiSecretParse;

    public SshKeyBody SshKey;

    public SshKeyFileBody SshKeyFile;

    internal static global::AWIrohServices.BuildError Take(ref IrohSys.iroh_services_BuildError s)
    {
        var r = new global::AWIrohServices.BuildError { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_services_BuildError_Tag.Remote:
                r.Remote.Source = global::AWIrohServices.RemoteError.Take(ref s.u.Remote.source);
                break;
            case IrohSys.iroh_services_BuildError_Tag.InvalidName:
                r.InvalidName.Source = new global::AWIrohServices.ValidateNameError(s.u.InvalidName.source);
                break;
            case IrohSys.iroh_services_BuildError_Tag.InvalidGroup:
                r.InvalidGroup.Source = new global::AWIrohServices.ValidateNameError(s.u.InvalidGroup.source);
                break;
            case IrohSys.iroh_services_BuildError_Tag.InvalidAttributes:
                r.InvalidAttributes.Source = new global::AWIrohServices.ValidateAttributesError(s.u.InvalidAttributes.source);
                break;
            case IrohSys.iroh_services_BuildError_Tag.ApiSecretEnv:
                r.ApiSecretEnv.Source = global::AWIrohServices.ApiSecret.FromEnvError.Take(ref s.u.ApiSecretEnv.source);
                break;
            case IrohSys.iroh_services_BuildError_Tag.ApiSecretParse:
                r.ApiSecretParse.Source = IrohSys.ToManagedString(s.u.ApiSecretParse.source);
                break;
            case IrohSys.iroh_services_BuildError_Tag.SshKey:
                r.SshKey.Source = global::AWIrohServices.Caps.OpenSshKeyError.Take(ref s.u.SshKey.source);
                break;
            case IrohSys.iroh_services_BuildError_Tag.SshKeyFile:
                r.SshKeyFile.Source = IrohSys.ToManagedString(s.u.SshKeyFile.source);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_services_BuildError ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_services_BuildError { tag = (IrohSys.iroh_services_BuildError_Tag)Tag };
        switch (Tag)
        {
            case Kind.Remote:
                s.u.Remote.source = Remote.Source.ToSys(a);
                break;
            case Kind.InvalidName:
                s.u.InvalidName.source = InvalidName.Source.inner;
                break;
            case Kind.InvalidGroup:
                s.u.InvalidGroup.source = InvalidGroup.Source.inner;
                break;
            case Kind.InvalidAttributes:
                s.u.InvalidAttributes.source = InvalidAttributes.Source.inner;
                break;
            case Kind.ApiSecretEnv:
                s.u.ApiSecretEnv.source = ApiSecretEnv.Source.ToSys(a);
                break;
            case Kind.ApiSecretParse:
                s.u.ApiSecretParse.source = a.String(ApiSecretParse.Source);
                break;
            case Kind.SshKey:
                s.u.SshKey.source = a.Keep(SshKey.Source).Ptr;
                break;
            case Kind.SshKeyFile:
                s.u.SshKeyFile.source = a.String(SshKeyFile.Source);
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.MissingRemote:
                return $"Missing remote endpoint to dial";
            case Kind.MissingCapability:
                return $"Missing capability";
            case Kind.Unauthorized:
                return $"Unauthorized";
            case Kind.Remote:
                return $"Remote error";
            case Kind.InvalidName:
                return $"Invalid endpoint name";
            case Kind.InvalidGroup:
                return $"Invalid endpoint group";
            case Kind.InvalidAttributes:
                return $"Invalid endpoint attributes";
            case Kind.ApiSecretEnv:
                return $"Failed to read the api secret from {IrohSys.iroh_services_api_secret_API_SECRET_ENV_VAR_NAME}";
            case Kind.ApiSecretParse:
                return $"Invalid api secret";
            case Kind.SshKey:
                return $"Invalid OpenSSH key";
            case Kind.SshKeyFile:
                return $"Failed to read the OpenSSH key file";
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        switch (Tag)
        {
            case Kind.Remote:
                return global::AWIroh.IrohException.From(Remote.Source);
            case Kind.InvalidName:
                return global::AWIroh.IrohException.From(InvalidName.Source);
            case Kind.InvalidGroup:
                return global::AWIroh.IrohException.From(InvalidGroup.Source);
            case Kind.InvalidAttributes:
                return global::AWIroh.IrohException.From(InvalidAttributes.Source);
            case Kind.ApiSecretEnv:
                return global::AWIroh.IrohException.From(ApiSecretEnv.Source);
            case Kind.ApiSecretParse:
                return new global::AWIroh.IrohException(ApiSecretParse.Source);
            case Kind.SshKey:
                return new global::AWIroh.IrohException<global::AWIrohServices.Caps.OpenSshKeyError>(SshKey.Source, SshKey.Source.ToString()!);
            case Kind.SshKeyFile:
                return new global::AWIroh.IrohException(SshKeyFile.Source);
        }
        return null;
    }

    public static unsafe global::AWIrohServices.BuildError From(global::AWIrohServices.RemoteError @value)
    {
        using var __a = new IrohSys.Arena();
        var __a_value = @value.ToSys(__a);
        var __r = IrohSys.iroh_services_BuildError_from_1(&__a_value);
        IrohSys.CheckPanic();
        try
        {
            return global::AWIrohServices.BuildError.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_services_BuildError(&__r);
        }
    }

    public static unsafe global::AWIrohServices.BuildError From(global::AWIrohServices.Caps.OpenSshKeyError @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_BuildError_from_6(@value.Release());
        IrohSys.CheckPanic();
        try
        {
            return global::AWIrohServices.BuildError.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_services_BuildError(&__r);
        }
    }
}

public unsafe partial struct Error : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        InvalidName = IrohSys.iroh_services_Error_Tag.InvalidName,
        InvalidGroup = IrohSys.iroh_services_Error_Tag.InvalidGroup,
        InvalidAttributes = IrohSys.iroh_services_Error_Tag.InvalidAttributes,
        Remote = IrohSys.iroh_services_Error_Tag.Remote,
        Connect = IrohSys.iroh_services_Error_Tag.Connect,
        Rpc = IrohSys.iroh_services_Error_Tag.Rpc,
        ActorStopped = IrohSys.iroh_services_Error_Tag.ActorStopped,
    }

    public struct InvalidNameBody
    {
        public global::AWIrohServices.ValidateNameError Source;
    }

    public struct InvalidGroupBody
    {
        public global::AWIrohServices.ValidateNameError Source;
    }

    public struct InvalidAttributesBody
    {
        public global::AWIrohServices.ValidateAttributesError Source;
    }

    public struct RemoteBody
    {
        public global::AWIrohServices.RemoteError Source;
    }

    public struct ConnectBody
    {
        public global::AWIroh.Endpoint.ConnectError Source;
    }

    public struct RpcBody
    {
        public string Source;
    }

    public Kind Tag;

    public InvalidNameBody InvalidName;

    public InvalidGroupBody InvalidGroup;

    public InvalidAttributesBody InvalidAttributes;

    public RemoteBody Remote;

    public ConnectBody Connect;

    public RpcBody Rpc;

    internal static global::AWIrohServices.Error Take(ref IrohSys.iroh_services_Error s)
    {
        var r = new global::AWIrohServices.Error { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_services_Error_Tag.InvalidName:
                r.InvalidName.Source = new global::AWIrohServices.ValidateNameError(s.u.InvalidName.source);
                break;
            case IrohSys.iroh_services_Error_Tag.InvalidGroup:
                r.InvalidGroup.Source = new global::AWIrohServices.ValidateNameError(s.u.InvalidGroup.source);
                break;
            case IrohSys.iroh_services_Error_Tag.InvalidAttributes:
                r.InvalidAttributes.Source = new global::AWIrohServices.ValidateAttributesError(s.u.InvalidAttributes.source);
                break;
            case IrohSys.iroh_services_Error_Tag.Remote:
                r.Remote.Source = global::AWIrohServices.RemoteError.Take(ref s.u.Remote.source);
                break;
            case IrohSys.iroh_services_Error_Tag.Connect:
                r.Connect.Source = global::AWIroh.Endpoint.ConnectError.Take(ref s.u.Connect.source);
                break;
            case IrohSys.iroh_services_Error_Tag.Rpc:
                r.Rpc.Source = IrohSys.ToManagedString(s.u.Rpc.source);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_services_Error ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_services_Error { tag = (IrohSys.iroh_services_Error_Tag)Tag };
        switch (Tag)
        {
            case Kind.InvalidName:
                s.u.InvalidName.source = InvalidName.Source.inner;
                break;
            case Kind.InvalidGroup:
                s.u.InvalidGroup.source = InvalidGroup.Source.inner;
                break;
            case Kind.InvalidAttributes:
                s.u.InvalidAttributes.source = InvalidAttributes.Source.inner;
                break;
            case Kind.Remote:
                s.u.Remote.source = Remote.Source.ToSys(a);
                break;
            case Kind.Connect:
                s.u.Connect.source = Connect.Source.ToSys(a);
                break;
            case Kind.Rpc:
                s.u.Rpc.source = a.String(Rpc.Source);
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.InvalidName:
                return $"Invalid endpoint name";
            case Kind.InvalidGroup:
                return $"Invalid endpoint group";
            case Kind.InvalidAttributes:
                return $"Invalid endpoint attributes";
            case Kind.Remote:
                return $"Remote error";
            case Kind.Connect:
                return $"Connection error";
            case Kind.Rpc:
                return $"Rpc error";
            case Kind.ActorStopped:
                return $"Local client actor is stopped, cannot send requests";
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        switch (Tag)
        {
            case Kind.InvalidName:
                return global::AWIroh.IrohException.From(InvalidName.Source);
            case Kind.InvalidGroup:
                return global::AWIroh.IrohException.From(InvalidGroup.Source);
            case Kind.InvalidAttributes:
                return global::AWIroh.IrohException.From(InvalidAttributes.Source);
            case Kind.Remote:
                return global::AWIroh.IrohException.From(Remote.Source);
            case Kind.Connect:
                return global::AWIroh.IrohException.From(Connect.Source);
            case Kind.Rpc:
                return new global::AWIroh.IrohException(Rpc.Source);
        }
        return null;
    }

    public static unsafe global::AWIrohServices.Error From(global::AWIrohServices.RemoteError @value)
    {
        using var __a = new IrohSys.Arena();
        var __a_value = @value.ToSys(__a);
        var __r = IrohSys.iroh_services_Error_from_3(&__a_value);
        IrohSys.CheckPanic();
        try
        {
            return global::AWIrohServices.Error.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_services_Error(&__r);
        }
    }
}

/// <summary>
/// Error returned when an endpoint name fails validation.
/// </summary>
public unsafe partial struct ValidateNameError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        TooLong = IrohSys.iroh_services_ValidateNameError_Tag.TooLong,
        TooShort = IrohSys.iroh_services_ValidateNameError_Tag.TooShort,
    }

    internal IrohSys.iroh_services_ValidateNameError inner;

    internal ValidateNameError(IrohSys.iroh_services_ValidateNameError inner)
    {
        this.inner = inner;
    }

    public Kind Tag
    {
        readonly get { return (Kind)inner.tag; }
        set { inner.tag = (IrohSys.iroh_services_ValidateNameError_Tag)value; }
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.TooLong:
                return $"Name is too long (must be no more than 128 bytes).";
            case Kind.TooShort:
                return $"Name is too short (must be at least 2 bytes).";
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        return null;
    }
}

/// <summary>
/// Error returned when an attributes map fails validation.
/// </summary>
public unsafe partial struct ValidateAttributesError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        TooManyEntries = IrohSys.iroh_services_ValidateAttributesError_Tag.TooManyEntries,
        InvalidKey = IrohSys.iroh_services_ValidateAttributesError_Tag.InvalidKey,
        ValueTooLong = IrohSys.iroh_services_ValidateAttributesError_Tag.ValueTooLong,
    }

    public unsafe struct InvalidKeyBody
    {
        internal IrohSys.iroh_services_ValidateAttributesError_InvalidKey_Body inner;

        internal InvalidKeyBody(IrohSys.iroh_services_ValidateAttributesError_InvalidKey_Body inner)
        {
            this.inner = inner;
        }

        public global::AWIrohServices.ValidateNameError Source
        {
            readonly get { return new global::AWIrohServices.ValidateNameError(inner.source); }
            set { inner.source = value.inner; }
        }
    }

    internal IrohSys.iroh_services_ValidateAttributesError inner;

    internal ValidateAttributesError(IrohSys.iroh_services_ValidateAttributesError inner)
    {
        this.inner = inner;
    }

    public Kind Tag
    {
        readonly get { return (Kind)inner.tag; }
        set { inner.tag = (IrohSys.iroh_services_ValidateAttributesError_Tag)value; }
    }

    public InvalidKeyBody InvalidKey
    {
        readonly get { return new InvalidKeyBody(inner.u.InvalidKey); }
        set { inner.u.InvalidKey = value.inner; }
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.TooManyEntries:
                return $"Too many attributes (must be no more than 128).";
            case Kind.InvalidKey:
                return $"Invalid attribute key";
            case Kind.ValueTooLong:
                return $"Attribute value too long (must be no more than 128 bytes).";
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        switch (Tag)
        {
            case Kind.InvalidKey:
                return global::AWIroh.IrohException.From(InvalidKey.Source);
        }
        return null;
    }
}

/// <summary>
/// An error returned by the remote iroh-services endpoint.
/// </summary>
public unsafe partial struct RemoteError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        MissingCapability = IrohSys.iroh_services_RemoteError_Tag.MissingCapability,
        AuthError = IrohSys.iroh_services_RemoteError_Tag.AuthError,
        InternalServerError = IrohSys.iroh_services_RemoteError_Tag.InternalServerError,
        InvalidInput = IrohSys.iroh_services_RemoteError_Tag.InvalidInput,
        RateLimited = IrohSys.iroh_services_RemoteError_Tag.RateLimited,
    }

    public struct MissingCapabilityBody
    {
        public global::AWIrohServices.Caps.Caps Item1;
    }

    public struct AuthErrorBody
    {
        public string Item1;
    }

    public struct InvalidInputBody
    {
        public string Item1;
    }

    public Kind Tag;

    public MissingCapabilityBody MissingCapability;

    public AuthErrorBody AuthError;

    public InvalidInputBody InvalidInput;

    internal static global::AWIrohServices.RemoteError Take(ref IrohSys.iroh_services_RemoteError s)
    {
        var r = new global::AWIrohServices.RemoteError { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_services_RemoteError_Tag.MissingCapability:
                r.MissingCapability.Item1 = global::AWIrohServices.Caps.Caps.Take(ref s.u.MissingCapability._0);
                break;
            case IrohSys.iroh_services_RemoteError_Tag.AuthError:
                r.AuthError.Item1 = IrohSys.ToManagedString(s.u.AuthError._0);
                break;
            case IrohSys.iroh_services_RemoteError_Tag.InvalidInput:
                r.InvalidInput.Item1 = IrohSys.ToManagedString(s.u.InvalidInput._0);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_services_RemoteError ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_services_RemoteError { tag = (IrohSys.iroh_services_RemoteError_Tag)Tag };
        switch (Tag)
        {
            case Kind.MissingCapability:
                s.u.MissingCapability._0 = a.Keep(MissingCapability.Item1).Ptr;
                break;
            case Kind.AuthError:
                s.u.AuthError._0 = a.String(AuthError.Item1);
                break;
            case Kind.InvalidInput:
                s.u.InvalidInput._0 = a.String(InvalidInput.Item1);
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.MissingCapability:
                return $"Missing capability: ";
            case Kind.AuthError:
                return $"Unauthorized: {AuthError.Item1}";
            case Kind.InternalServerError:
                return $"Internal server error";
            case Kind.InvalidInput:
                return $"Invalid input: {InvalidInput.Item1}";
            case Kind.RateLimited:
                return $"Rate limit exceeded";
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        return null;
    }

    public static unsafe global::AWIrohServices.RemoteError From(global::AWIrohServices.RemoteError @value)
    {
        using var __a = new IrohSys.Arena();
        var __a_value = @value.ToSys(__a);
        var __r = IrohSys.iroh_services_RemoteError_from_0(&__a_value);
        IrohSys.CheckPanic();
        try
        {
            return global::AWIrohServices.RemoteError.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_services_RemoteError(&__r);
        }
    }
}

public static unsafe partial class EndpointBuilderExtensions
{
    extension(global::AWIroh.Endpoint.Builder)
    {
        /// <summary>
        /// Creates a new <see cref="AWIroh.Endpoint.Builder"/> using the given <c>Preset</c>.
        /// </summary>
        /// <remarks>
        /// <para>
        /// See <c>presets</c> for more.
        /// </para>
        /// </remarks>
        public static unsafe global::AWIroh.Endpoint.Builder New(global::AWIrohServices.IrohServicesPreset @preset)
        {
            using var __a = new IrohSys.Arena();
            var __r = IrohSys.iroh_endpoint_Builder_new_IrohServicesPreset(@preset.Release());
            IrohSys.CheckPanic();
            return global::AWIroh.Endpoint.Builder.Take(ref __r);
        }
    }

    extension(global::AWIroh.Endpoint.Builder self)
    {
        /// <summary>
        /// Applies the given <c>Preset</c>.
        /// </summary>
        public unsafe global::AWIroh.Endpoint.Builder Preset(global::AWIrohServices.IrohServicesPreset @preset)
        {
            using var __a = new IrohSys.Arena();
            var __r = IrohSys.iroh_endpoint_Builder_preset_IrohServicesPreset(self.Release(), @preset.Release());
            IrohSys.CheckPanic();
            return global::AWIroh.Endpoint.Builder.Take(ref __r);
        }
    }
}

public static unsafe partial class EndpointEndpointExtensions
{
    extension(global::AWIroh.Endpoint.Endpoint)
    {
        /// <summary>
        /// Returns the builder for an <see cref="AWIroh.Endpoint.Endpoint"/>, with the given <c>Preset</c> configuration.
        /// </summary>
        public static unsafe global::AWIroh.Endpoint.Builder Builder(global::AWIrohServices.IrohServicesPreset @preset)
        {
            using var __a = new IrohSys.Arena();
            var __r = IrohSys.iroh_endpoint_Endpoint_builder_IrohServicesPreset(@preset.Release());
            IrohSys.CheckPanic();
            return global::AWIroh.Endpoint.Builder.Take(ref __r);
        }

        /// <summary>
        /// Constructs a default <see cref="AWIroh.Endpoint.Endpoint"/> using the provided <c>Preset</c> and binds it immediately.
        /// </summary>
        public static unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.Endpoint> Bind(global::AWIrohServices.IrohServicesPreset @preset, global::System.Threading.CancellationToken cancellationToken = default)
        {
            using var __a = new IrohSys.Arena();
            var __op = new IrohSys.Pending<global::AWIroh.Endpoint.Endpoint>(static __r =>
            {
                ref var __v = ref *(IrohSys.awiroh_Result_iroh_endpoint_Endpoint_ptr_iroh_endpoint_BindError*)__r;
                return IrohSys.Take_awiroh_Result_iroh_endpoint_Endpoint_ptr_iroh_endpoint_BindError(ref __v);
            }, cancellationToken);
            __op.Start(IrohSys.iroh_endpoint_Endpoint_bind_IrohServicesPreset(@preset.Release(), &IrohSys.OnComplete, __op.UserData));
            return __op.Task;
        }
    }
}

public static unsafe partial class ProtocolRouterBuilderExtensions
{
    extension(global::AWIroh.Protocol.RouterBuilder self)
    {
        /// <summary>
        /// Configures the router to accept the <c>ProtocolHandler</c> when receiving a connection with this <c>alpn</c>.
        /// </summary>
        /// <remarks>
        /// <para>
        /// <c>handler</c> can either be a type that implements <c>ProtocolHandler</c> or a <c>Box&lt;dyn DynProtocolHandler&gt;</c>.
        /// </para>
        /// <para>
        /// The protocols registered on the router are passed to <c>Endpoint.SetAlpns</c> in the order of the calls to <c>accept</c>. Ordering matters for protocol negotiation. When an incoming connection offers multiple ALPNs, the first matching ALPN will be chosen. This means that your preferred protocol should be registered first on the router builder.
        /// </para>
        /// </remarks>
        public unsafe global::AWIroh.Protocol.RouterBuilder Accept(global::System.ReadOnlySpan<byte> @alpn, global::AWIrohServices.ClientHost @handler)
        {
            using var __a = new IrohSys.Arena();
            fixed (byte* __a_alpn = @alpn)
            {
                var __r = IrohSys.iroh_protocol_RouterBuilder_accept_ClientHost(self.Release(), __a_alpn, (nuint)@alpn.Length, @handler.Release());
                IrohSys.CheckPanic();
                return global::AWIroh.Protocol.RouterBuilder.Take(ref __r);
            }
        }
    }
}
