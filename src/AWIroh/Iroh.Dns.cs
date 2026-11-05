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

    private void Free()
    {
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h != 0 && !borrowed)
            IrohSys.iroh_dns_NameserverConfig_free((IrohSys.iroh_dns_NameserverConfig*)h);
    }

    internal IrohSys.iroh_dns_NameserverConfig* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(NameserverConfig));
            return (IrohSys.iroh_dns_NameserverConfig*)h;
        }
    }

    internal IrohSys.iroh_dns_NameserverConfig* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This NameserverConfig is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(NameserverConfig));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_dns_NameserverConfig*)h;
    }

    internal static global::AWIroh.Dns.NameserverConfig Take(ref IrohSys.iroh_dns_NameserverConfig* p)
    {
        var r = new global::AWIroh.Dns.NameserverConfig(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Dns.NameserverConfig Borrow(IrohSys.iroh_dns_NameserverConfig* p)
    {
        var r = new global::AWIroh.Dns.NameserverConfig(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Creates a new nameserver config for DNS over UDP (Do53).
    /// </summary>
    /// <remarks>
    /// <para>
    /// This nameserver will be using DNS over UDP on port 53, see <c>WithPort</c> to further customise this nameserver.
    /// </para>
    /// </remarks>
    public static unsafe global::AWIroh.Dns.NameserverConfig Udp(global::System.Net.IPAddress @addr)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_dns_NameserverConfig_udp(IrohSys.FromIPAddress(@addr));
        IrohSys.CheckPanic();
        return global::AWIroh.Dns.NameserverConfig.Take(ref __r);
    }

    /// <summary>
    /// Creates a new nameserver config for DNS over TCP (Do53).
    /// </summary>
    /// <remarks>
    /// <para>
    /// This nameserver will be using DNS over TCP on port 53, see <c>WithPort</c> to further customise this nameserver.
    /// </para>
    /// </remarks>
    public static unsafe global::AWIroh.Dns.NameserverConfig Tcp(global::System.Net.IPAddress @addr)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_dns_NameserverConfig_tcp(IrohSys.FromIPAddress(@addr));
        IrohSys.CheckPanic();
        return global::AWIroh.Dns.NameserverConfig.Take(ref __r);
    }

    /// <summary>
    /// Creates a new nameserver config for DNS over TLS (DoT).
    /// </summary>
    /// <remarks>
    /// <para>
    /// This nameserver will be using DNS over TLS on port 853, see <c>WithPort</c> and <c>WithTlsServerName</c> to further customise this nameserver.
    /// </para>
    /// </remarks>
    public static unsafe global::AWIroh.Dns.NameserverConfig Tls(global::System.Net.IPAddress @addr)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_dns_NameserverConfig_tls(IrohSys.FromIPAddress(@addr));
        IrohSys.CheckPanic();
        return global::AWIroh.Dns.NameserverConfig.Take(ref __r);
    }

    /// <summary>
    /// Creates a new nameserver config for DNS over HTTPS (DoH).
    /// </summary>
    /// <remarks>
    /// <para>
    /// This nameserver will be using DNS over HTTPS on port 443, see <c>WithPort</c> and <c>WithTlsServerName</c> to further customise this nameserver.
    /// </para>
    /// </remarks>
    public static unsafe global::AWIroh.Dns.NameserverConfig Https(global::System.Net.IPAddress @addr)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_dns_NameserverConfig_https(IrohSys.FromIPAddress(@addr));
        IrohSys.CheckPanic();
        return global::AWIroh.Dns.NameserverConfig.Take(ref __r);
    }

    /// <summary>
    /// Sets the port for the nameserver.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Returns</b>
    /// </para>
    /// <para>
    /// A new instance is returned, this struct is essentially a builder for itself.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Dns.NameserverConfig WithPort(ushort @port)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_dns_NameserverConfig_with_port(Release(), @port);
        IrohSys.CheckPanic();
        return global::AWIroh.Dns.NameserverConfig.Take(ref __r);
    }

    /// <summary>
    /// Sets the TLS server name for the nameserver.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Nameservers are always connected to via IP address. However for the protocols running over TLS (DoT &amp; DoH), the server certificate may use a server name rather than IP address. When enabled the TLS <c>ClientHello</c> will use this server name in the SNI.
    /// </para>
    /// <para>
    /// <b>Returns</b>
    /// </para>
    /// <para>
    /// A new instance is returned, this struct is essentially a builder for itself.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Dns.NameserverConfig WithTlsServerName(string @server_name)
    {
        using var __a = new IrohSys.Arena();
        var __a_server_name = __a.String(@server_name);
        var __r = IrohSys.iroh_dns_NameserverConfig_with_tls_server_name(Release(), &__a_server_name);
        IrohSys.CheckPanic();
        return global::AWIroh.Dns.NameserverConfig.Take(ref __r);
    }

    public unsafe global::AWIroh.Dns.NameserverConfig Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_dns_NameserverConfig_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Dns.NameserverConfig.Take(ref __r);
    }

    public bool Equals(global::AWIroh.Dns.NameserverConfig? other)
    {
        return other is not null && EqualsCore(other);
    }

    private unsafe bool EqualsCore(global::AWIroh.Dns.NameserverConfig @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_dns_NameserverConfig_eq(Ptr, __a.Keep(@other).Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    public override bool Equals(object? obj)
    {
        return obj is global::AWIroh.Dns.NameserverConfig other && Equals(other);
    }

    public static bool operator ==(global::AWIroh.Dns.NameserverConfig? left, global::AWIroh.Dns.NameserverConfig? right)
    {
        return left is null ? right is null : right is not null && left.Equals(right);
    }

    public static bool operator !=(global::AWIroh.Dns.NameserverConfig? left, global::AWIroh.Dns.NameserverConfig? right)
    {
        return !(left == right);
    }

    public override int GetHashCode()
    {
        return 0;
    }
}

/// <summary>
/// The DNS resolver used throughout <c>iroh</c>.
/// </summary>
/// <remarks>
/// <para>
/// By default, we use a built-in resolver that reads the system's DNS configuration. The nameservers can be customized by constructing the resolver with <c>builder</c>. Alternatively, you can create a fully custom DNS resolver by implementing the <c>Resolver</c> trait and creating the resolver with <c>custom</c>.
/// </para>
/// <para>
/// <b>Usage on Android</b>
/// </para>
/// <para>
/// The system-defaults reader uses JNI through <see href="https://docs.rs/ndk-context">ndk_context</see>, which must be initialized with a <c>JavaVM</c> and <c>Application</c> context before the resolver is constructed. Glue crates like ndk-glue and android-activity do this before <c>main</c>. Apps that don't use either should call <c>install_android_jni_context</c> once at startup, see docs there for details.
/// </para>
/// <para>
/// If <c>ndk_context</c> is not initialized, fetching the system config on Android will fail and the resolver will use the fallback nameservers instead, subject to the configured <see cref="AWIroh.Dns.FallbackMode"/>. Due to how things are implemented in <c>ndk_context</c>, detecting the failure relies on unwinding a panic. If your app uses <c>panic = "abort"</c> in its compilation profile, this doesn't work, so in that case your app will panic if no JNI context is initialized. Therefore, either make sure that the JNI context is installed, or don't use <c>panic = "abort"</c>.
/// </para>
/// </remarks>
public sealed unsafe partial class DnsResolver : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal DnsResolver(IrohSys.iroh_dns_DnsResolver* handle)
    {
        this.handle = (nint)handle;
    }

    ~DnsResolver()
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
            IrohSys.iroh_dns_DnsResolver_free((IrohSys.iroh_dns_DnsResolver*)h);
    }

    internal IrohSys.iroh_dns_DnsResolver* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(DnsResolver));
            return (IrohSys.iroh_dns_DnsResolver*)h;
        }
    }

    internal IrohSys.iroh_dns_DnsResolver* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This DnsResolver is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(DnsResolver));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_dns_DnsResolver*)h;
    }

    internal static global::AWIroh.Dns.DnsResolver Take(ref IrohSys.iroh_dns_DnsResolver* p)
    {
        var r = new global::AWIroh.Dns.DnsResolver(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Dns.DnsResolver Borrow(IrohSys.iroh_dns_DnsResolver* p)
    {
        var r = new global::AWIroh.Dns.DnsResolver(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

}

