#pragma warning disable CS1591

namespace AWIroh.Dns;

public static unsafe partial class Module
{
    /// <summary>
    /// The n0 address lookup DNS origin, for production.
    /// </summary>
    public const string N0DnsEndpointOriginProd = IrohSys.iroh_dns_N0_DNS_ENDPOINT_ORIGIN_PROD;

    /// <summary>
    /// The n0 address lookup DNS origin, for testing.
    /// </summary>
    public const string N0DnsEndpointOriginStaging = IrohSys.iroh_dns_N0_DNS_ENDPOINT_ORIGIN_STAGING;

    /// <summary>
    /// Default DNS query timeout.
    /// </summary>
    public static readonly global::System.TimeSpan DnsTimeout = IrohSys.ToTimeSpan(IrohSys.iroh_dns_DNS_TIMEOUT);
}

/// <summary>
/// Error returned when a staggered call fails.
/// </summary>
public sealed unsafe partial class StaggeredError : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal StaggeredError(IrohSys.iroh_dns_StaggeredError* handle)
    {
        this.handle = (nint)handle;
    }

    ~StaggeredError()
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
            IrohSys.iroh_dns_StaggeredError_free((IrohSys.iroh_dns_StaggeredError*)h);
    }

    internal IrohSys.iroh_dns_StaggeredError* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(StaggeredError));
            return (IrohSys.iroh_dns_StaggeredError*)h;
        }
    }

    internal IrohSys.iroh_dns_StaggeredError* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This StaggeredError is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(StaggeredError));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_dns_StaggeredError*)h;
    }

    internal static global::AWIroh.Dns.StaggeredError Take(ref IrohSys.iroh_dns_StaggeredError* p)
    {
        var r = new global::AWIroh.Dns.StaggeredError(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Dns.StaggeredError Borrow(IrohSys.iroh_dns_StaggeredError* p)
    {
        var r = new global::AWIroh.Dns.StaggeredError(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    public override unsafe string ToString()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_dns_StaggeredError_to_string(Ptr);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.ToManagedString(__r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_String(&__r);
        }
    }
}

/// <summary>
/// Builder for <see cref="AWIroh.Dns.DnsResolver"/>.
/// </summary>
public sealed unsafe partial class Builder : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal Builder(IrohSys.iroh_dns_Builder* handle)
    {
        this.handle = (nint)handle;
    }

    ~Builder()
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
            IrohSys.iroh_dns_Builder_free((IrohSys.iroh_dns_Builder*)h);
    }

    internal IrohSys.iroh_dns_Builder* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(Builder));
            return (IrohSys.iroh_dns_Builder*)h;
        }
    }

    internal IrohSys.iroh_dns_Builder* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This Builder is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(Builder));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_dns_Builder*)h;
    }

    internal static global::AWIroh.Dns.Builder Take(ref IrohSys.iroh_dns_Builder* p)
    {
        var r = new global::AWIroh.Dns.Builder(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Dns.Builder Borrow(IrohSys.iroh_dns_Builder* p)
    {
        var r = new global::AWIroh.Dns.Builder(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Makes the builder respect the host system's DNS configuration.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The configuration is read in a platform-specific way. If that fails, or if it lists no nameservers, the fallback tier answers instead, subject to the <see cref="AWIroh.Dns.FallbackMode"/>.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Dns.Builder WithSystemDefaults()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_dns_Builder_with_system_defaults(Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Dns.Builder.Take(ref __r);
    }

    /// <summary>
    /// Adds a single nameserver config.
    /// </summary>
    /// <remarks>
    /// <para>
    /// For DNS-over-TLS and DNS-over-HTTPS, the server name is inferred from the IP address. To set a different one, build a <see cref="AWIroh.Dns.NameserverConfig"/> with <c>NameserverConfig.WithTlsServerName</c> and pass it to <c>AddNameserverConfig</c>.
    /// </para>
    /// </remarks>
    [global::System.Obsolete("use add_nameserver_config()")]
    public unsafe global::AWIroh.Dns.Builder WithNameserver(global::System.Net.IPEndPoint @addr, global::AWIroh.Dns.DnsProtocol @protocol)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_dns_Builder_with_nameserver(Release(), IrohSys.FromIPEndPoint(@addr), (IrohSys.iroh_dns_DnsProtocol)@protocol);
        IrohSys.CheckPanic();
        return global::AWIroh.Dns.Builder.Take(ref __r);
    }

    /// <summary>
    /// Adds a list of nameserver configs.
    /// </summary>
    /// <remarks>
    /// <para>
    /// For DNS-over-TLS and DNS-over-HTTPS, the server name is inferred from the IP address. To set a different one, build a <see cref="AWIroh.Dns.NameserverConfig"/> with <c>NameserverConfig.WithTlsServerName</c> and pass it to <c>AddNameserverConfigs</c>.
    /// </para>
    /// </remarks>
    [global::System.Obsolete("use add_nameserver_configs()")]
    public unsafe global::AWIroh.Dns.Builder WithNameservers((global::System.Net.IPEndPoint, global::AWIroh.Dns.DnsProtocol)[] @nameservers)
    {
        using var __a = new IrohSys.Arena();
        var __a_nameservers = IrohSys.ToSys_awiroh_Vec_awiroh_Tuple2_std_net_SocketAddr_iroh_dns_DnsProtocol(@nameservers, __a);
        var __r = IrohSys.iroh_dns_Builder_with_nameservers(Release(), &__a_nameservers);
        IrohSys.CheckPanic();
        return global::AWIroh.Dns.Builder.Take(ref __r);
    }

    /// <summary>
    /// Adds a single nameserver config.
    /// </summary>
    public unsafe global::AWIroh.Dns.Builder AddNameserverConfig(global::AWIroh.Dns.NameserverConfig @nameserver)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_dns_Builder_add_nameserver_config(Release(), @nameserver.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Dns.Builder.Take(ref __r);
    }

    /// <summary>
    /// Adds a list of nameserver configs.
    /// </summary>
    public unsafe global::AWIroh.Dns.Builder AddNameserverConfigs(global::AWIroh.Dns.NameserverConfig[] @nameservers)
    {
        using var __a = new IrohSys.Arena();
        var __a_nameservers = IrohSys.ToSys_awiroh_Vec_iroh_dns_NameserverConfig_ptr(@nameservers, __a);
        var __r = IrohSys.iroh_dns_Builder_add_nameserver_configs(Release(), &__a_nameservers);
        IrohSys.CheckPanic();
        return global::AWIroh.Dns.Builder.Take(ref __r);
    }

    /// <summary>
    /// Sets how the fallback nameservers are used relative to the primary ones.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The default is <c>FallbackMode.Deferred</c>: the fallback nameservers are a lower-priority tier, queried only when the primary nameservers fail or time out. See <see cref="AWIroh.Dns.FallbackMode"/> for the other modes.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Dns.Builder WithFallbackMode(global::AWIroh.Dns.FallbackMode @mode)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_dns_Builder_with_fallback_mode(Release(), (IrohSys.iroh_dns_FallbackMode)@mode);
        IrohSys.CheckPanic();
        return global::AWIroh.Dns.Builder.Take(ref __r);
    }

    /// <summary>
    /// Disables the fallback nameservers, so only the primary ones are queried.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Shorthand for <c>WithFallbackMode</c> with <c>FallbackMode.Never</c>.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Dns.Builder DisableFallback()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_dns_Builder_disable_fallback(Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Dns.Builder.Take(ref __r);
    }

    /// <summary>
    /// Adds nameservers to the fallback tier, in place of the default ones.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Appends, so it can be called repeatedly. Adding any nameserver here replaces the default public resolvers, which are only used when this list is left empty. Has no effect when the fallback mode is <c>FallbackMode.Never</c>.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Dns.Builder FallbackNameserverConfigs(global::AWIroh.Dns.NameserverConfig[] @nameservers)
    {
        using var __a = new IrohSys.Arena();
        var __a_nameservers = IrohSys.ToSys_awiroh_Vec_iroh_dns_NameserverConfig_ptr(@nameservers, __a);
        var __r = IrohSys.iroh_dns_Builder_fallback_nameserver_configs(Release(), &__a_nameservers);
        IrohSys.CheckPanic();
        return global::AWIroh.Dns.Builder.Take(ref __r);
    }

    /// <summary>
    /// Builds the DNS resolver.
    /// </summary>
    public unsafe global::AWIroh.Dns.DnsResolver Build()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_dns_Builder_build(Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Dns.DnsResolver.Take(ref __r);
    }

    public unsafe global::AWIroh.Dns.Builder Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_dns_Builder_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Dns.Builder.Take(ref __r);
    }

    public static unsafe global::AWIroh.Dns.Builder Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_dns_Builder_default();
        IrohSys.CheckPanic();
        return global::AWIroh.Dns.Builder.Take(ref __r);
    }
}

/// <summary>
/// A DNS nameserver configuration for a single server.
/// </summary>
public sealed unsafe partial class NameserverConfig : global::System.IDisposable, global::System.IEquatable<global::AWIroh.Dns.NameserverConfig>
{
    private nint handle;
    private bool borrowed;

    internal NameserverConfig(IrohSys.iroh_dns_NameserverConfig* handle)
    {
        this.handle = (nint)handle;
    }

    ~NameserverConfig()
    {
        Free();
    }

    public void Dispose()
    {
        Free();
        global::System.GC.SuppressFinalize(this);
    }

}

