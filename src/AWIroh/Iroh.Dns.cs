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

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Creates a new DNS resolver with sensible cross-platform defaults.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Reads the host system's DNS configuration, with the default public resolvers behind it as a fallback tier. Those are queried only when the system configuration cannot be read, which happens on some Android versions, or when its nameservers do not answer.
    /// </para>
    /// </remarks>
    public static unsafe global::AWIroh.Dns.DnsResolver New()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_dns_DnsResolver_new();
        IrohSys.CheckPanic();
        return global::AWIroh.Dns.DnsResolver.Take(ref __r);
    }

    /// <summary>
    /// Creates a new DNS resolver configured with a single UDP DNS nameserver.
    /// </summary>
    public static unsafe global::AWIroh.Dns.DnsResolver WithNameserver(global::System.Net.IPEndPoint @nameserver)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_dns_DnsResolver_with_nameserver(IrohSys.FromIPEndPoint(@nameserver));
        IrohSys.CheckPanic();
        return global::AWIroh.Dns.DnsResolver.Take(ref __r);
    }

    /// <summary>
    /// Creates a builder to construct a DNS resolver with custom options.
    /// </summary>
    public static unsafe global::AWIroh.Dns.Builder Builder()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_dns_DnsResolver_builder();
        IrohSys.CheckPanic();
        return global::AWIroh.Dns.Builder.Take(ref __r);
    }

    /// <summary>
    /// Creates a new <see cref="AWIroh.Dns.DnsResolver"/> from a struct that implements <c>Resolver</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// If you need more customization for DNS resolving than the <see cref="AWIroh.Endpoint.Builder"/> allows, you can implement the <c>Resolver</c> trait on a struct and implement DNS resolution however you see fit.
    /// </para>
    /// </remarks>
    public static unsafe global::AWIroh.Dns.DnsResolver Custom(global::AWIroh.Dns.ResolverAdapter @resolver)
    {
        using var __a = new IrohSys.Arena();
        var __a_resolver = @resolver.ToSys();
        var __r = IrohSys.iroh_dns_DnsResolver_custom_ResolverAdapter(&__a_resolver);
        IrohSys.CheckPanic();
        return global::AWIroh.Dns.DnsResolver.Take(ref __r);
    }

    /// <summary>
    /// Removes all entries from the cache.
    /// </summary>
    public unsafe void ClearCache()
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_dns_DnsResolver_clear_cache(Ptr);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Replaces the inner resolver with a freshly-built one.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Call this on a major host network change to pick up the new system DNS configuration and rebind sockets. The swap is atomic and non-blocking; in-flight lookups retry against the new resolver. See <c>Resolver.Reset</c>.
    /// </para>
    /// </remarks>
    public unsafe void Reset()
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_dns_DnsResolver_reset(Ptr);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Looks up a TXT record.
    /// </summary>
    public unsafe global::System.Threading.Tasks.Task<global::AWIroh.Dns.TxtRecordData[]> LookupTxt(string @host, global::System.TimeSpan @timeout, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Dns.TxtRecordData[]>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Vec_iroh_dns_TxtRecordData_ptr_iroh_dns_DnsError*)__r;
            return IrohSys.Take_awiroh_Result_awiroh_Vec_iroh_dns_TxtRecordData_ptr_iroh_dns_DnsError(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        var __a_host = __a.String(@host);
        __op.Start(IrohSys.iroh_dns_DnsResolver_lookup_txt(Ptr, &__a_host, IrohSys.FromTimeSpan(@timeout), &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Performs an IPv4 lookup with a timeout.
    /// </summary>
    public unsafe global::System.Threading.Tasks.Task<global::System.Net.IPAddress[]> LookupIpv4(string @host, global::System.TimeSpan @timeout, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::System.Net.IPAddress[]>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_DnsError*)__r;
            return IrohSys.Take_awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_DnsError(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        var __a_host = __a.String(@host);
        __op.Start(IrohSys.iroh_dns_DnsResolver_lookup_ipv4(Ptr, &__a_host, IrohSys.FromTimeSpan(@timeout), &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Performs an IPv6 lookup with a timeout.
    /// </summary>
    public unsafe global::System.Threading.Tasks.Task<global::System.Net.IPAddress[]> LookupIpv6(string @host, global::System.TimeSpan @timeout, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::System.Net.IPAddress[]>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_DnsError*)__r;
            return IrohSys.Take_awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_DnsError(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        var __a_host = __a.String(@host);
        __op.Start(IrohSys.iroh_dns_DnsResolver_lookup_ipv6(Ptr, &__a_host, IrohSys.FromTimeSpan(@timeout), &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Resolves IPv4 and IPv6 in parallel with a timeout.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <c>LookupIpStrategy::Ipv4AndIpv6</c> will wait for ipv6 resolution timeout, even if it is not usable on the stack, so we manually query both lookups concurrently and time them out individually.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task<global::System.Net.IPAddress[]> LookupIpv4Ipv6(string @host, global::System.TimeSpan @timeout, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::System.Net.IPAddress[]>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_DnsError*)__r;
            return IrohSys.Take_awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_DnsError(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        var __a_host = __a.String(@host);
        __op.Start(IrohSys.iroh_dns_DnsResolver_lookup_ipv4_ipv6(Ptr, &__a_host, IrohSys.FromTimeSpan(@timeout), &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Resolves a hostname from a URL to an IP address.
    /// </summary>
    public unsafe global::System.Threading.Tasks.Task<global::System.Net.IPAddress> ResolveHost(string @url, bool @prefer_ipv6, global::System.TimeSpan @timeout, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::System.Net.IPAddress>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_std_net_IpAddr_iroh_dns_DnsError*)__r;
            return IrohSys.Take_awiroh_Result_std_net_IpAddr_iroh_dns_DnsError(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        var __a_url = __a.String(@url);
        __op.Start(IrohSys.iroh_dns_DnsResolver_resolve_host(Ptr, &__a_url, @prefer_ipv6, IrohSys.FromTimeSpan(@timeout), &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Resolves a hostname from a URL to its IP addresses, streamed as they resolve.
    /// </summary>
    /// <remarks>
    /// <para>
    /// IPv4 and IPv6 are looked up concurrently and each address is yielded as soon as its lookup completes, so a caller can start dialing without waiting for both families.
    /// </para>
    /// <para>
    /// A lookup failure is swallowed as long as the other family yields an address. Only if both lookups fail does the stream yield a single <see cref="AWIroh.Dns.DnsError"/>.
    /// </para>
    /// <para>
    /// The stream ends once both lookups have finished and every address or the error have been yielded.
    /// </para>
    /// </remarks>
    public unsafe global::System.Collections.Generic.IAsyncEnumerable<global::System.Net.IPAddress> ResolveHostAll(string @url, global::System.TimeSpan @timeout)
    {
        using var __a = new IrohSys.Arena();
        var __a_url = __a.String(@url);
        var __r = IrohSys.iroh_dns_DnsResolver_resolve_host_all(Ptr, &__a_url, IrohSys.FromTimeSpan(@timeout));
        IrohSys.CheckPanic();
        return global::AWIroh.RStream_awiroh_Result_std_net_IpAddr_iroh_dns_DnsError.Take(ref __r);
    }

    /// <summary>
    /// Performs an IPv4 lookup with a timeout in a staggered fashion.
    /// </summary>
    /// <remarks>
    /// <para>
    /// From the moment this function is called, each lookup is scheduled after the delays in <c>delays_ms</c> with the first call being done immediately. <c>[200ms, 300ms]</c> results in calls at T+0ms, T+200ms and T+300ms. The <c>timeout</c> is applied to each call individually. The result of the first successful call is returned, or a summary of all errors otherwise.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task<global::System.Net.IPAddress[]> LookupIpv4Staggered(string @host, global::System.TimeSpan @timeout, ulong[] @delays_ms, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::System.Net.IPAddress[]>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_StaggeredError_ptr*)__r;
            return IrohSys.Take_awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_StaggeredError_ptr(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        var __a_host = __a.String(@host);
        var __a_delays_ms = IrohSys.ToSys_awiroh_Vec_ulong(@delays_ms, __a);
        __op.Start(IrohSys.iroh_dns_DnsResolver_lookup_ipv4_staggered(Ptr, &__a_host, IrohSys.FromTimeSpan(@timeout), &__a_delays_ms, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Performs an IPv6 lookup with a timeout in a staggered fashion.
    /// </summary>
    /// <remarks>
    /// <para>
    /// From the moment this function is called, each lookup is scheduled after the delays in <c>delays_ms</c> with the first call being done immediately. <c>[200ms, 300ms]</c> results in calls at T+0ms, T+200ms and T+300ms. The <c>timeout</c> is applied to each call individually. The result of the first successful call is returned, or a summary of all errors otherwise.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task<global::System.Net.IPAddress[]> LookupIpv6Staggered(string @host, global::System.TimeSpan @timeout, ulong[] @delays_ms, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::System.Net.IPAddress[]>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_StaggeredError_ptr*)__r;
            return IrohSys.Take_awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_StaggeredError_ptr(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        var __a_host = __a.String(@host);
        var __a_delays_ms = IrohSys.ToSys_awiroh_Vec_ulong(@delays_ms, __a);
        __op.Start(IrohSys.iroh_dns_DnsResolver_lookup_ipv6_staggered(Ptr, &__a_host, IrohSys.FromTimeSpan(@timeout), &__a_delays_ms, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Races an IPv4 and IPv6 lookup with a timeout in a staggered fashion.
    /// </summary>
    /// <remarks>
    /// <para>
    /// From the moment this function is called, each lookup is scheduled after the delays in <c>delays_ms</c> with the first call being done immediately. <c>[200ms, 300ms]</c> results in calls at T+0ms, T+200ms and T+300ms. The <c>timeout</c> is applied as stated in <c>LookupIpv4Ipv6</c>. The result of the first successful call is returned, or a summary of all errors otherwise.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task<global::System.Net.IPAddress[]> LookupIpv4Ipv6Staggered(string @host, global::System.TimeSpan @timeout, ulong[] @delays_ms, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::System.Net.IPAddress[]>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_StaggeredError_ptr*)__r;
            return IrohSys.Take_awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_StaggeredError_ptr(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        var __a_host = __a.String(@host);
        var __a_delays_ms = IrohSys.ToSys_awiroh_Vec_ulong(@delays_ms, __a);
        __op.Start(IrohSys.iroh_dns_DnsResolver_lookup_ipv4_ipv6_staggered(Ptr, &__a_host, IrohSys.FromTimeSpan(@timeout), &__a_delays_ms, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Looks up endpoint info by <c>EndpointId</c> and origin domain name.
    /// </summary>
    /// <remarks>
    /// <para>
    /// To lookup endpoints that published their endpoint info to the DNS servers run by n0, pass <c>N0_DNS_ENDPOINT_ORIGIN_PROD</c> as <c>origin</c>.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task<global::AWIroh.EndpointInfo.EndpointInfo> LookupEndpointById(global::AWIroh.PublicKey @endpoint_id, string @origin, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.EndpointInfo.EndpointInfo>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_iroh_endpoint_info_EndpointInfo_iroh_dns_LookupError*)__r;
            return IrohSys.Take_awiroh_Result_iroh_endpoint_info_EndpointInfo_iroh_dns_LookupError(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        var __a_origin = __a.String(@origin);
        __op.Start(IrohSys.iroh_dns_DnsResolver_lookup_endpoint_by_id(Ptr, @endpoint_id.inner, &__a_origin, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Looks up endpoint info by DNS name.
    /// </summary>
    public unsafe global::System.Threading.Tasks.Task<global::AWIroh.EndpointInfo.EndpointInfo> LookupEndpointByDomainName(string @name, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.EndpointInfo.EndpointInfo>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_iroh_endpoint_info_EndpointInfo_iroh_dns_LookupError*)__r;
            return IrohSys.Take_awiroh_Result_iroh_endpoint_info_EndpointInfo_iroh_dns_LookupError(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        var __a_name = __a.String(@name);
        __op.Start(IrohSys.iroh_dns_DnsResolver_lookup_endpoint_by_domain_name(Ptr, &__a_name, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    public unsafe global::AWIroh.Dns.DnsResolver Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_dns_DnsResolver_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Dns.DnsResolver.Take(ref __r);
    }

    public static unsafe global::AWIroh.Dns.DnsResolver Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_dns_DnsResolver_default();
        IrohSys.CheckPanic();
        return global::AWIroh.Dns.DnsResolver.Take(ref __r);
    }
}

/// <summary>
/// Record data for a TXT record.
/// </summary>
/// <remarks>
/// <para>
/// This contains a list of character strings, as defined in <see href="https://datatracker.ietf.org/doc/html/rfc1035#section-3.3.14">RFC 1035 Section 3.3.14</see>.
/// </para>
/// <para>
/// <see cref="AWIroh.Dns.TxtRecordData"/> implements <c>fmt.Display</c>, so you can call <c>ToString.ToString</c> to convert the record data into a string. This will parse each character string with <c>String.FromUtf8Lossy</c> and then concatenate all strings without a separator.
/// </para>
/// <para>
/// If you want to process each character string individually, use <c>iter</c>.
/// </para>
/// </remarks>
public sealed unsafe partial class TxtRecordData : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal TxtRecordData(IrohSys.iroh_dns_TxtRecordData* handle)
    {
        this.handle = (nint)handle;
    }

    ~TxtRecordData()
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
            IrohSys.iroh_dns_TxtRecordData_free((IrohSys.iroh_dns_TxtRecordData*)h);
    }

    internal IrohSys.iroh_dns_TxtRecordData* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(TxtRecordData));
            return (IrohSys.iroh_dns_TxtRecordData*)h;
        }
    }

    internal IrohSys.iroh_dns_TxtRecordData* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This TxtRecordData is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(TxtRecordData));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_dns_TxtRecordData*)h;
    }

    internal static global::AWIroh.Dns.TxtRecordData Take(ref IrohSys.iroh_dns_TxtRecordData* p)
    {
        var r = new global::AWIroh.Dns.TxtRecordData(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Dns.TxtRecordData Borrow(IrohSys.iroh_dns_TxtRecordData* p)
    {
        var r = new global::AWIroh.Dns.TxtRecordData(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Returns an iterator over the character strings contained in this TXT record.
    /// </summary>
    public unsafe byte[][] Iter()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_dns_TxtRecordData_iter(Ptr);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Vec_awiroh_Vec_byte(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Vec_awiroh_Vec_byte(&__r);
        }
    }

    public unsafe global::AWIroh.Dns.TxtRecordData Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_dns_TxtRecordData_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Dns.TxtRecordData.Take(ref __r);
    }

    public override unsafe string ToString()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_dns_TxtRecordData_to_string(Ptr);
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

    public static unsafe global::AWIroh.Dns.TxtRecordData From(byte[][] @value)
    {
        using var __a = new IrohSys.Arena();
        var __a_value = IrohSys.ToSys_awiroh_Vec_awiroh_Vec_byte(@value, __a);
        var __r = IrohSys.iroh_dns_TxtRecordData_from_0(&__a_value);
        IrohSys.CheckPanic();
        return global::AWIroh.Dns.TxtRecordData.Take(ref __r);
    }

    public static unsafe global::AWIroh.Dns.TxtRecordData From(string[] @value)
    {
        using var __a = new IrohSys.Arena();
        var __a_value = IrohSys.ToSys_awiroh_Vec_awiroh_String(@value, __a);
        var __r = IrohSys.iroh_dns_TxtRecordData_from_1(&__a_value);
        IrohSys.CheckPanic();
        return global::AWIroh.Dns.TxtRecordData.Take(ref __r);
    }
}

/// <summary>
/// How the resolver uses its fallback nameservers relative to the primary ones.
/// </summary>
/// <remarks>
/// <para>
/// The *primary* nameservers come from the system DNS configuration and the nameservers added on the <see cref="AWIroh.Endpoint.Builder"/>. The *fallback* nameservers default to a set of public resolvers, which <c>Builder.FallbackNameserverConfigs</c> can override. Select the mode with <c>Builder.WithFallbackMode</c>.
/// </para>
/// </remarks>
public enum FallbackMode : uint
{
    /// <summary>
    /// Never queries the fallback nameservers.
    /// </summary>
    Never = IrohSys.iroh_dns_FallbackMode.Never,
    /// <summary>
    /// Races the fallback nameservers alongside the primary ones from the start.
    /// </summary>
    Eager = IrohSys.iroh_dns_FallbackMode.Eager,
    /// <summary>
    /// Uses the fallback nameservers only when the system configuration is empty.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A system configuration counts as empty when it yields no nameservers, whether because it could not be read or because it listed none. One that did yield nameservers is never supplemented: if those fail at query time the lookup fails rather than escalating. Without <c>Builder.WithSystemDefaults</c> there is no configuration at all, which also counts as empty, so this behaves like <c>Eager</c> then.
    /// </para>
    /// </remarks>
    IfSystemEmpty = IrohSys.iroh_dns_FallbackMode.IfSystemEmpty,
    /// <summary>
    /// Keeps the fallback nameservers as a lower-priority tier.
    /// </summary>
    /// <remarks>
    /// <para>
    /// They are queried only once every primary nameserver has failed or timed out. This is the default.
    /// </para>
    /// </remarks>
    Deferred = IrohSys.iroh_dns_FallbackMode.Deferred,
}

public static unsafe partial class FallbackModeImpl
{
    public static unsafe global::AWIroh.Dns.FallbackMode Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_dns_FallbackMode_default();
        IrohSys.CheckPanic();
        return (global::AWIroh.Dns.FallbackMode)__r;
    }
}

/// <summary>
/// Protocols over which DNS records can be resolved.
/// </summary>
public enum DnsProtocol : uint
{
    /// <summary>
    /// DNS over UDP
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is the classic DNS protocol and supported by most DNS servers.
    /// </para>
    /// </remarks>
    Udp = IrohSys.iroh_dns_DnsProtocol.Udp,
    /// <summary>
    /// DNS over TCP
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is specified in the original DNS RFCs, but is not supported by all DNS servers.
    /// </para>
    /// </remarks>
    Tcp = IrohSys.iroh_dns_DnsProtocol.Tcp,
    /// <summary>
    /// DNS over TLS
    /// </summary>
    /// <remarks>
    /// <para>
    /// Performs DNS lookups over TLS-encrypted TCP connections, as defined in <see href="https://www.rfc-editor.org/rfc/rfc7858.html">RFC 7858</see>.
    /// </para>
    /// </remarks>
    Tls = IrohSys.iroh_dns_DnsProtocol.Tls,
    /// <summary>
    /// DNS over HTTPS
    /// </summary>
    /// <remarks>
    /// <para>
    /// Performs DNS lookups over HTTPS, as defined in <see href="https://www.rfc-editor.org/rfc/rfc8484.html">RFC 8484</see>.
    /// </para>
    /// </remarks>
    Https = IrohSys.iroh_dns_DnsProtocol.Https,
}

public static unsafe partial class DnsProtocolImpl
{
    public static unsafe global::AWIroh.Dns.DnsProtocol Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_dns_DnsProtocol_default();
        IrohSys.CheckPanic();
        return (global::AWIroh.Dns.DnsProtocol)__r;
    }
}

/// <summary>
/// Potential errors related to DNS operations.
/// </summary>
/// <remarks>
/// <para>
/// Distinct, matchable causes have their own variant, such as <c>NxDomain</c> (a nameserver reported the name does not exist, unlike a transient transport or timeout failure). Any other cause is reported as <c>Resolve</c>, whose <c>AnyError</c> source carries the underlying error.
/// </para>
/// <para>
/// The resolver backing this crate is an implementation detail and its error types are not part of the public API. If you depend on <c>n0-dns-resolver</c> directly and need the exact reason, downcast a <c>Resolve</c> source:
/// </para>
/// <code>
/// if let DnsError::Resolve { source, .. } = &amp;err {
///     if let Some(inner) = source.downcast_ref::&lt;n0_dns_resolver::Error&gt;() {
///         // match on `inner` for the specific failure
///     }
/// }
/// </code>
/// </remarks>
public unsafe partial struct DnsError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        Timeout = IrohSys.iroh_dns_DnsError_Tag.Timeout,
        NoResponse = IrohSys.iroh_dns_DnsError_Tag.NoResponse,
        ResolveBoth = IrohSys.iroh_dns_DnsError_Tag.ResolveBoth,
        MissingHost = IrohSys.iroh_dns_DnsError_Tag.MissingHost,
        /// <summary>
        /// A resolution failure not covered by another variant.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Downcast the source (see the type-level docs) to recover the specific cause.
        /// </para>
        /// </remarks>
        Resolve = IrohSys.iroh_dns_DnsError_Tag.Resolve,
        InvalidResponse = IrohSys.iroh_dns_DnsError_Tag.InvalidResponse,
        /// <summary>
        /// The domain name does not exist (NXDOMAIN).
        /// </summary>
        /// <remarks>
        /// <para>
        /// A nameserver authoritatively reported that the name does not exist, as opposed to a transient transport or timeout failure, so retrying will not make the lookup succeed.
        /// </para>
        /// </remarks>
        NxDomain = IrohSys.iroh_dns_DnsError_Tag.NxDomain,
    }

    public struct ResolveBothBody
    {
        public global::System.Runtime.CompilerServices.StrongBox<global::AWIroh.Dns.DnsError> Ipv4;

        public global::System.Runtime.CompilerServices.StrongBox<global::AWIroh.Dns.DnsError> Ipv6;
    }

    public struct ResolveBody
    {
        public string Source;
    }

    public Kind Tag;

    public ResolveBothBody ResolveBoth;

    /// <summary>
    /// A resolution failure not covered by another variant.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Downcast the source (see the type-level docs) to recover the specific cause.
    /// </para>
    /// </remarks>
    public ResolveBody Resolve;

    internal static global::AWIroh.Dns.DnsError Take(ref IrohSys.iroh_dns_DnsError s)
    {
        var r = new global::AWIroh.Dns.DnsError { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_dns_DnsError_Tag.ResolveBoth:
                r.ResolveBoth.Ipv4 = new global::System.Runtime.CompilerServices.StrongBox<global::AWIroh.Dns.DnsError>(global::AWIroh.Dns.DnsError.Take(ref (*s.u.ResolveBoth.ipv4)));
                r.ResolveBoth.Ipv6 = new global::System.Runtime.CompilerServices.StrongBox<global::AWIroh.Dns.DnsError>(global::AWIroh.Dns.DnsError.Take(ref (*s.u.ResolveBoth.ipv6)));
                break;
            case IrohSys.iroh_dns_DnsError_Tag.Resolve:
                r.Resolve.Source = IrohSys.ToManagedString(s.u.Resolve.source);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_dns_DnsError ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_dns_DnsError { tag = (IrohSys.iroh_dns_DnsError_Tag)Tag };
        switch (Tag)
        {
            case Kind.ResolveBoth:
                s.u.ResolveBoth.ipv4 = a.Box(ResolveBoth.Ipv4.Value.ToSys(a));
                s.u.ResolveBoth.ipv6 = a.Box(ResolveBoth.Ipv6.Value.ToSys(a));
                break;
            case Kind.Resolve:
                s.u.Resolve.source = a.String(Resolve.Source);
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.Timeout:
                return $"Request timed out";
            case Kind.NoResponse:
                return $"No response";
            case Kind.ResolveBoth:
                return $"Resolve failed, IPv4: {ResolveBoth.Ipv4.Value}, IPv6: {ResolveBoth.Ipv6.Value}";
            case Kind.MissingHost:
                return $"Missing host";
            case Kind.Resolve:
                return $"Failed to resolve";
            case Kind.InvalidResponse:
                return $"Invalid DNS response: not a query for _iroh.z32encodedpubkey";
            case Kind.NxDomain:
                return $"Domain name does not exist (NXDOMAIN)";
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        switch (Tag)
        {
            case Kind.Resolve:
                return new global::AWIroh.IrohException(Resolve.Source);
        }
        return null;
    }
}

/// <summary>
/// Potential errors related to DNS endpoint address lookups.
/// </summary>
public unsafe partial struct LookupError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        ParseError = IrohSys.iroh_dns_LookupError_Tag.ParseError,
        LookupFailed = IrohSys.iroh_dns_LookupError_Tag.LookupFailed,
    }

    public struct ParseErrorBody
    {
        public global::AWIroh.AddressLookup.ParseError Source;
    }

    public struct LookupFailedBody
    {
        public global::AWIroh.Dns.DnsError Source;
    }

    public Kind Tag;

    public ParseErrorBody ParseError;

    public LookupFailedBody LookupFailed;

    internal static global::AWIroh.Dns.LookupError Take(ref IrohSys.iroh_dns_LookupError s)
    {
        var r = new global::AWIroh.Dns.LookupError { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_dns_LookupError_Tag.ParseError:
                r.ParseError.Source = global::AWIroh.AddressLookup.ParseError.Take(ref s.u.ParseError.source);
                break;
            case IrohSys.iroh_dns_LookupError_Tag.LookupFailed:
                r.LookupFailed.Source = global::AWIroh.Dns.DnsError.Take(ref s.u.LookupFailed.source);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_dns_LookupError ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_dns_LookupError { tag = (IrohSys.iroh_dns_LookupError_Tag)Tag };
        switch (Tag)
        {
            case Kind.ParseError:
                s.u.ParseError.source = ParseError.Source.ToSys(a);
                break;
            case Kind.LookupFailed:
                s.u.LookupFailed.source = LookupFailed.Source.ToSys(a);
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.ParseError:
                return $"Malformed txt from lookup";
            case Kind.LookupFailed:
                return $"Failed to resolve TXT record";
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        switch (Tag)
        {
            case Kind.ParseError:
                return global::AWIroh.IrohException.From(ParseError.Source);
            case Kind.LookupFailed:
                return global::AWIroh.IrohException.From(LookupFailed.Source);
        }
        return null;
    }
}

/// <summary>
/// Trait for DNS resolvers used in iroh.
/// </summary>
public interface Resolver
{
    /// <summary>
    /// Looks up an IPv4 address.
    /// </summary>
    global::System.Threading.Tasks.Task<global::System.Net.IPAddress[]> LookupIpv4(string @host, global::System.Threading.CancellationToken cancellationToken);

    /// <summary>
    /// Looks up an IPv6 address.
    /// </summary>
    global::System.Threading.Tasks.Task<global::System.Net.IPAddress[]> LookupIpv6(string @host, global::System.Threading.CancellationToken cancellationToken);

    /// <summary>
    /// Looks up TXT records.
    /// </summary>
    global::System.Threading.Tasks.Task<global::AWIroh.Dns.TxtRecordData[]> LookupTxt(string @host, global::System.Threading.CancellationToken cancellationToken);

    /// <summary>
    /// Clears the internal cache.
    /// </summary>
    void ClearCache();

    /// <summary>
    /// Returns a freshly-built resolver to replace <c>self</c> after a network change.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The returned resolver replaces the previous one inside <see cref="AWIroh.Dns.DnsResolver"/> via an atomic swap. Build a new instance with re-bound sockets and re-read nameserver configuration rather than mutating in place. Must not perform IO: defer DNS queries and socket binds until the new resolver is first used. May be called concurrently, in which case all but one allocated replacement is dropped unused.
    /// </para>
    /// </remarks>
    global::AWIroh.Dns.Resolver Reset();
}

public sealed unsafe class ResolverAdapter
{
    public ResolverAdapter(global::AWIroh.Dns.Resolver implementation)
    {
        Implementation = implementation ?? throw new global::System.ArgumentNullException(nameof(implementation));
    }

    public global::AWIroh.Dns.Resolver Implementation { get; }

    internal IrohSys.iroh_dns_Resolver_VTable ToSys()
    {
        return new IrohSys.iroh_dns_Resolver_VTable
        {
            user = IrohSys.Callbacks.NewUser(Implementation),
            drop = &IrohSys.Callbacks.Drop,
            lookup_ipv4 = &Cb_LookupIpv4,
            lookup_ipv6 = &Cb_LookupIpv6,
            lookup_txt = &Cb_LookupTxt,
            clear_cache = &Cb_ClearCache,
            reset = &Cb_Reset,
        };
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_LookupIpv4(void* user, IrohSys.awiroh_String* host, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.Dns.Resolver>(user);
            ref var __host_raw = ref *host;
            var __host = IrohSys.ToManagedString(__host_raw);
            return IrohSys.Callbacks.Async<global::System.Net.IPAddress[]>(__reply, true, __ct => __impl.LookupIpv4(__host, __ct), &Ok_LookupIpv4);
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, true, __e);
            return null;
        }
    }

    private static void Ok_LookupIpv4(nint reply, global::System.Net.IPAddress[] v)
    {
        using var __a = new IrohSys.Arena();
        var __raw = IrohSys.ToSys_awiroh_Vec_std_net_IpAddr(v, __a);
        IrohSys.awiroh_reply((void*)reply, IrohSys.AWIROH_REPLY_OK, &__raw, null);
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_LookupIpv6(void* user, IrohSys.awiroh_String* host, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.Dns.Resolver>(user);
            ref var __host_raw = ref *host;
            var __host = IrohSys.ToManagedString(__host_raw);
            return IrohSys.Callbacks.Async<global::System.Net.IPAddress[]>(__reply, true, __ct => __impl.LookupIpv6(__host, __ct), &Ok_LookupIpv6);
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, true, __e);
            return null;
        }
    }

    private static void Ok_LookupIpv6(nint reply, global::System.Net.IPAddress[] v)
    {
        using var __a = new IrohSys.Arena();
        var __raw = IrohSys.ToSys_awiroh_Vec_std_net_IpAddr(v, __a);
        IrohSys.awiroh_reply((void*)reply, IrohSys.AWIROH_REPLY_OK, &__raw, null);
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_LookupTxt(void* user, IrohSys.awiroh_String* host, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.Dns.Resolver>(user);
            ref var __host_raw = ref *host;
            var __host = IrohSys.ToManagedString(__host_raw);
            return IrohSys.Callbacks.Async<global::AWIroh.Dns.TxtRecordData[]>(__reply, true, __ct => __impl.LookupTxt(__host, __ct), &Ok_LookupTxt);
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, true, __e);
            return null;
        }
    }

    private static void Ok_LookupTxt(nint reply, global::AWIroh.Dns.TxtRecordData[] v)
    {
        using var __a = new IrohSys.Arena();
        var __raw = IrohSys.ToSys_awiroh_Vec_iroh_dns_TxtRecordData_ptr(v, __a);
        IrohSys.awiroh_reply((void*)reply, IrohSys.AWIROH_REPLY_OK, &__raw, null);
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_ClearCache(void* user, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.Dns.Resolver>(user);
            return IrohSys.Callbacks.Sync(__reply, false, () => __impl.ClearCache());
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, false, __e);
            return null;
        }
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_Reset(void* user, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.Dns.Resolver>(user);
            return IrohSys.Callbacks.Sync<global::AWIroh.Dns.Resolver>(__reply, false, () => __impl.Reset(), &Ok_Reset);
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, false, __e);
            return null;
        }
    }

    private static void Ok_Reset(nint reply, global::AWIroh.Dns.Resolver v)
    {
        var __vt = new global::AWIroh.Dns.ResolverAdapter(v).ToSys();
        IrohSys.awiroh_reply((void*)reply, IrohSys.AWIROH_REPLY_OK, &__vt, null);
    }
}
