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

}

