#pragma warning disable CS1591

namespace AWIroh.AddressLookup.Pkarr;

public static unsafe partial class Module
{
    /// <summary>
    /// The production pkarr relay run by <see href="https://n0.computer">number 0</see>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This server is both a pkarr relay server as well as a DNS resolver, see the module documentation.  However it does not interact with the Mainline DHT, so is a more central service.  It is a reliable service to use for address lookup.
    /// </para>
    /// </remarks>
    public const string N0DnsPkarrRelayProd = IrohSys.iroh_address_lookup_pkarr_N0_DNS_PKARR_RELAY_PROD;

    /// <summary>
    /// The testing pkarr relay run by <see href="https://n0.computer">number 0</see>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This server operates similarly to <c>N0_DNS_PKARR_RELAY_PROD</c> but is not as reliable. It is meant for more experimental use and testing purposes.
    /// </para>
    /// </remarks>
    public const string N0DnsPkarrRelayStaging = IrohSys.iroh_address_lookup_pkarr_N0_DNS_PKARR_RELAY_STAGING;

    /// <summary>
    /// Default TTL for the records in the pkarr signed packet.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The Time To Live (TTL) tells DNS caches how long to store a record. It is ignored by the <c>iroh-dns-server</c>, e.g. as running on <c>N0_DNS_PKARR_RELAY_PROD</c>, as the home server keeps the records for the domain. When using the pkarr relay no DNS is involved and the setting is ignored.
    /// </para>
    /// </remarks>
    public const uint DefaultPkarrTtl = IrohSys.iroh_address_lookup_pkarr_DEFAULT_PKARR_TTL;

    /// <summary>
    /// Interval in which to republish the endpoint info even if unchanged: 5 minutes.
    /// </summary>
    public static readonly global::System.TimeSpan DefaultRepublishInterval = IrohSys.ToTimeSpan(IrohSys.iroh_address_lookup_pkarr_DEFAULT_REPUBLISH_INTERVAL);
}

/// <summary>
/// Builder for <see cref="AWIroh.AddressLookup.Pkarr.PkarrPublisher"/>.
/// </summary>
/// <remarks>
/// <para>
/// See <c>PkarrPublisher.Builder</c>.
/// </para>
/// </remarks>
public sealed unsafe partial class PkarrPublisherBuilder : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal PkarrPublisherBuilder(IrohSys.iroh_address_lookup_pkarr_PkarrPublisherBuilder* handle)
    {
        this.handle = (nint)handle;
    }

    ~PkarrPublisherBuilder()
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
            IrohSys.iroh_address_lookup_pkarr_PkarrPublisherBuilder_free((IrohSys.iroh_address_lookup_pkarr_PkarrPublisherBuilder*)h);
    }

    internal IrohSys.iroh_address_lookup_pkarr_PkarrPublisherBuilder* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(PkarrPublisherBuilder));
            return (IrohSys.iroh_address_lookup_pkarr_PkarrPublisherBuilder*)h;
        }
    }

    internal IrohSys.iroh_address_lookup_pkarr_PkarrPublisherBuilder* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This PkarrPublisherBuilder is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(PkarrPublisherBuilder));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_address_lookup_pkarr_PkarrPublisherBuilder*)h;
    }

    internal static global::AWIroh.AddressLookup.Pkarr.PkarrPublisherBuilder Take(ref IrohSys.iroh_address_lookup_pkarr_PkarrPublisherBuilder* p)
    {
        var r = new global::AWIroh.AddressLookup.Pkarr.PkarrPublisherBuilder(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.AddressLookup.Pkarr.PkarrPublisherBuilder Borrow(IrohSys.iroh_address_lookup_pkarr_PkarrPublisherBuilder* p)
    {
        var r = new global::AWIroh.AddressLookup.Pkarr.PkarrPublisherBuilder(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Sets the TTL (time-to-live) for published packets.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Default is <c>DEFAULT_PKARR_TTL</c>.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.AddressLookup.Pkarr.PkarrPublisherBuilder Ttl(uint @ttl)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_pkarr_PkarrPublisherBuilder_ttl(Release(), @ttl);
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Pkarr.PkarrPublisherBuilder.Take(ref __r);
    }

    /// <summary>
    /// Sets the interval after which packets are republished even if our endpoint info did not change.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Default is <c>DEFAULT_REPUBLISH_INTERVAL</c>.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.AddressLookup.Pkarr.PkarrPublisherBuilder RepublishInterval(global::System.TimeSpan @republish_interval)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_pkarr_PkarrPublisherBuilder_republish_interval(Release(), IrohSys.FromTimeSpan(@republish_interval));
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Pkarr.PkarrPublisherBuilder.Take(ref __r);
    }

    /// <summary>
    /// Sets the DNS resolver to use for resolving the pkarr relay URL.
    /// </summary>
    public unsafe global::AWIroh.AddressLookup.Pkarr.PkarrPublisherBuilder DnsResolver(global::AWIroh.Dns.DnsResolver @dns_resolver)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_pkarr_PkarrPublisherBuilder_dns_resolver(Release(), @dns_resolver.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Pkarr.PkarrPublisherBuilder.Take(ref __r);
    }

    /// <summary>
    /// Sets the address filter to control which addresses are published to the pkarr server.
    /// </summary>
    /// <remarks>
    /// <para>
    /// By default <c>AddrFilter.RelayOnly</c> is used. This avoids leaking IP addresses to the public pkarr server.
    /// </para>
    /// <para>
    /// However, enabling IP address publishing can be useful, e.g. when iroh runs on a machine connected to the internet via public IP addresses without a firewall. In such cases, publishing them can make dialing such endpoints via DNS or Pkarr lookup faster, potentially skipping a relay connection altogether.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.AddressLookup.Pkarr.PkarrPublisherBuilder AddrFilter(global::AWIroh.EndpointInfo.AddrFilter @filter)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_pkarr_PkarrPublisherBuilder_addr_filter(Release(), @filter.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Pkarr.PkarrPublisherBuilder.Take(ref __r);
    }
}

/// <summary>
/// Publisher of address lookup information to a <see href="https://pkarr.org">pkarr</see> relay.
/// </summary>
/// <remarks>
/// <para>
/// This publisher uses HTTP to publish address lookup information to a pkarr relay server, see the module docs for details.
/// </para>
/// <para>
/// This implements the <c>AddressLookup</c> trait to be used as an address lookup service.  Note that it only publishes address lookup information, for the corresponding resolver use the <see cref="AWIroh.AddressLookup.Pkarr.PkarrResolver"/> together with <see cref="AWIroh.AddressLookup.AddressLookupServices"/>.
/// </para>
/// <para>
/// By default this publisher only publishes the <see cref="AWIroh.RelayUrl"/>, to avoid leaking IP addresses to the public pkarr server.  Which addresses are published is controlled by the <see cref="AWIroh.EndpointInfo.AddrFilter"/> set via <c>PkarrPublisherBuilder.AddrFilter</c>.
/// </para>
/// </remarks>
public sealed unsafe partial class PkarrPublisher : global::System.IDisposable, global::AWIroh.AddressLookup.AddressLookup
{
    private nint handle;
    private bool borrowed;

    internal PkarrPublisher(IrohSys.iroh_address_lookup_pkarr_PkarrPublisher* handle)
    {
        this.handle = (nint)handle;
    }

    ~PkarrPublisher()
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
            IrohSys.iroh_address_lookup_pkarr_PkarrPublisher_free((IrohSys.iroh_address_lookup_pkarr_PkarrPublisher*)h);
    }

    internal IrohSys.iroh_address_lookup_pkarr_PkarrPublisher* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(PkarrPublisher));
            return (IrohSys.iroh_address_lookup_pkarr_PkarrPublisher*)h;
        }
    }

    internal IrohSys.iroh_address_lookup_pkarr_PkarrPublisher* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This PkarrPublisher is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(PkarrPublisher));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_address_lookup_pkarr_PkarrPublisher*)h;
    }

    internal static global::AWIroh.AddressLookup.Pkarr.PkarrPublisher Take(ref IrohSys.iroh_address_lookup_pkarr_PkarrPublisher* p)
    {
        var r = new global::AWIroh.AddressLookup.Pkarr.PkarrPublisher(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.AddressLookup.Pkarr.PkarrPublisher Borrow(IrohSys.iroh_address_lookup_pkarr_PkarrPublisher* p)
    {
        var r = new global::AWIroh.AddressLookup.Pkarr.PkarrPublisher(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Returns a <see cref="AWIroh.AddressLookup.Pkarr.PkarrPublisherBuilder"/> that publishes endpoint info to a <see href="https://pkarr.org">pkarr</see> relay at <c>pkarr_relay</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// If no further options are set, the pkarr publisher will use <c>DEFAULT_PKARR_TTL</c> as the time-to-live value for the published packets, and it will republish Address Lookup information every <c>DEFAULT_REPUBLISH_INTERVAL</c>, even if the information is unchanged.
    /// </para>
    /// <para>
    /// <see cref="AWIroh.AddressLookup.Pkarr.PkarrPublisherBuilder"/> implements <c>AddressLookupBuilder</c>, so it can be passed to <see cref="AWIroh.Endpoint.Builder">address_lookup</see>. It will then use the endpoint's secret key to sign published packets.
    /// </para>
    /// </remarks>
    public static unsafe global::AWIroh.AddressLookup.Pkarr.PkarrPublisherBuilder Builder(string @pkarr_relay)
    {
        using var __a = new IrohSys.Arena();
        var __a_pkarr_relay = __a.String(@pkarr_relay);
        var __r = IrohSys.iroh_address_lookup_pkarr_PkarrPublisher_builder(&__a_pkarr_relay);
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Pkarr.PkarrPublisherBuilder.Take(ref __r);
    }

    /// <summary>
    /// Creates a pkarr publisher which uses the <see href="https://n0.computer">number 0</see> pkarr relay server.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This uses the pkarr relay server operated by <see href="https://n0.computer">number 0</see>, at <c>N0_DNS_PKARR_RELAY_PROD</c>.
    /// </para>
    /// <para>
    /// When running with the environment variable <c>IROH_FORCE_STAGING_RELAYS</c> set to any non empty value <c>N0_DNS_PKARR_RELAY_STAGING</c> server is used instead.
    /// </para>
    /// </remarks>
    public static unsafe global::AWIroh.AddressLookup.Pkarr.PkarrPublisherBuilder N0Dns()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_pkarr_PkarrPublisher_n0_dns();
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Pkarr.PkarrPublisherBuilder.Take(ref __r);
    }

    /// <summary>
    /// Publishes the addressing information about this endpoint to a pkarr relay.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is a nonblocking function, the actual update is performed in the background.
    /// </para>
    /// </remarks>
    public unsafe void UpdateEndpointData(global::AWIroh.EndpointInfo.EndpointData @data)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_address_lookup_pkarr_PkarrPublisher_update_endpoint_data(Ptr, __a.Keep(@data).Ptr);
        IrohSys.CheckPanic();
    }

    public unsafe global::AWIroh.AddressLookup.Pkarr.PkarrPublisher Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_pkarr_PkarrPublisher_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Pkarr.PkarrPublisher.Take(ref __r);
    }

    /// <summary>
    /// Publishes the given <see cref="AWIroh.EndpointInfo.EndpointData"/> to the Address Lookup mechanism.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is fire and forget, since the <see cref="AWIroh.Endpoint.Endpoint"/> can not wait for successful publishing. If publishing is async, the implementation should start its own task.
    /// </para>
    /// <para>
    /// This will be called from a tokio task, so it is safe to spawn new tasks. These tasks will be run on the runtime of the <see cref="AWIroh.Endpoint.Endpoint"/>.
    /// </para>
    /// </remarks>
    public unsafe void Publish(global::AWIroh.EndpointInfo.EndpointData @_data)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_address_lookup_pkarr_PkarrPublisher_AddressLookup_publish(Ptr, __a.Keep(@_data).Ptr);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Resolves the <see cref="AWIroh.AddressLookup.Item"/> for the given <c>EndpointId</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Once the returned <c>BoxStream</c> is dropped, the service should stop any pending work.
    /// </para>
    /// </remarks>
    public unsafe global::System.Collections.Generic.IAsyncEnumerable<global::AWIroh.AddressLookup.Item>? Resolve(global::AWIroh.PublicKey @_endpoint_id)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_pkarr_PkarrPublisher_AddressLookup_resolve(Ptr, @_endpoint_id.inner);
        IrohSys.CheckPanic();
        return (__r == null ? null : global::AWIroh.RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr.Take(ref __r));
    }
}

/// <summary>
/// Builder for <see cref="AWIroh.AddressLookup.Pkarr.PkarrResolver"/>.
/// </summary>
/// <remarks>
/// <para>
/// See <c>PkarrResolver.Builder</c>.
/// </para>
/// </remarks>
public sealed unsafe partial class PkarrResolverBuilder : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal PkarrResolverBuilder(IrohSys.iroh_address_lookup_pkarr_PkarrResolverBuilder* handle)
    {
        this.handle = (nint)handle;
    }

    ~PkarrResolverBuilder()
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
            IrohSys.iroh_address_lookup_pkarr_PkarrResolverBuilder_free((IrohSys.iroh_address_lookup_pkarr_PkarrResolverBuilder*)h);
    }

    internal IrohSys.iroh_address_lookup_pkarr_PkarrResolverBuilder* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(PkarrResolverBuilder));
            return (IrohSys.iroh_address_lookup_pkarr_PkarrResolverBuilder*)h;
        }
    }

    internal IrohSys.iroh_address_lookup_pkarr_PkarrResolverBuilder* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This PkarrResolverBuilder is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(PkarrResolverBuilder));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_address_lookup_pkarr_PkarrResolverBuilder*)h;
    }

    internal static global::AWIroh.AddressLookup.Pkarr.PkarrResolverBuilder Take(ref IrohSys.iroh_address_lookup_pkarr_PkarrResolverBuilder* p)
    {
        var r = new global::AWIroh.AddressLookup.Pkarr.PkarrResolverBuilder(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.AddressLookup.Pkarr.PkarrResolverBuilder Borrow(IrohSys.iroh_address_lookup_pkarr_PkarrResolverBuilder* p)
    {
        var r = new global::AWIroh.AddressLookup.Pkarr.PkarrResolverBuilder(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Sets the DNS resolver to use for resolving the pkarr relay URL.
    /// </summary>
    public unsafe global::AWIroh.AddressLookup.Pkarr.PkarrResolverBuilder DnsResolver(global::AWIroh.Dns.DnsResolver @dns_resolver)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_pkarr_PkarrResolverBuilder_dns_resolver(Release(), @dns_resolver.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Pkarr.PkarrResolverBuilder.Take(ref __r);
    }
}

/// <summary>
/// Resolver of address lookup information from a <see href="https://pkarr.org">pkarr</see> relay.
/// </summary>
/// <remarks>
/// <para>
/// The resolver uses HTTP to query address lookup information from a pkarr relay server, see the module docs for details.
/// </para>
/// <para>
/// This implements the <c>AddressLookup</c> trait to be used as an address lookup service.  Note that it only resolves address lookup information, for the corresponding publisher use the <see cref="AWIroh.AddressLookup.Pkarr.PkarrPublisher"/> together with <see cref="AWIroh.AddressLookup.AddressLookupServices"/>.
/// </para>
/// </remarks>
public sealed unsafe partial class PkarrResolver : global::System.IDisposable, global::AWIroh.AddressLookup.AddressLookup
{
    private nint handle;
    private bool borrowed;

    internal PkarrResolver(IrohSys.iroh_address_lookup_pkarr_PkarrResolver* handle)
    {
        this.handle = (nint)handle;
    }

    ~PkarrResolver()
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
            IrohSys.iroh_address_lookup_pkarr_PkarrResolver_free((IrohSys.iroh_address_lookup_pkarr_PkarrResolver*)h);
    }

    internal IrohSys.iroh_address_lookup_pkarr_PkarrResolver* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(PkarrResolver));
            return (IrohSys.iroh_address_lookup_pkarr_PkarrResolver*)h;
        }
    }

    internal IrohSys.iroh_address_lookup_pkarr_PkarrResolver* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This PkarrResolver is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(PkarrResolver));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_address_lookup_pkarr_PkarrResolver*)h;
    }

    internal static global::AWIroh.AddressLookup.Pkarr.PkarrResolver Take(ref IrohSys.iroh_address_lookup_pkarr_PkarrResolver* p)
    {
        var r = new global::AWIroh.AddressLookup.Pkarr.PkarrResolver(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.AddressLookup.Pkarr.PkarrResolver Borrow(IrohSys.iroh_address_lookup_pkarr_PkarrResolver* p)
    {
        var r = new global::AWIroh.AddressLookup.Pkarr.PkarrResolver(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Creates a new resolver builder using the pkarr relay server at the URL.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The builder implements <c>AddressLookupBuilder</c>.
    /// </para>
    /// </remarks>
    public static unsafe global::AWIroh.AddressLookup.Pkarr.PkarrResolverBuilder Builder(string @pkarr_relay)
    {
        using var __a = new IrohSys.Arena();
        var __a_pkarr_relay = __a.String(@pkarr_relay);
        var __r = IrohSys.iroh_address_lookup_pkarr_PkarrResolver_builder(&__a_pkarr_relay);
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Pkarr.PkarrResolverBuilder.Take(ref __r);
    }

    /// <summary>
    /// Creates a pkarr resolver builder which uses the <see href="https://n0.computer">number 0</see> pkarr relay server.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This uses the pkarr relay server operated by <see href="https://n0.computer">number 0</see> at <c>N0_DNS_PKARR_RELAY_PROD</c>.
    /// </para>
    /// <para>
    /// When running with the environment variable <c>IROH_FORCE_STAGING_RELAYS</c> set to any non empty value <c>N0_DNS_PKARR_RELAY_STAGING</c> server is used instead.
    /// </para>
    /// </remarks>
    public static unsafe global::AWIroh.AddressLookup.Pkarr.PkarrResolverBuilder N0Dns()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_pkarr_PkarrResolver_n0_dns();
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Pkarr.PkarrResolverBuilder.Take(ref __r);
    }

    public unsafe global::AWIroh.AddressLookup.Pkarr.PkarrResolver Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_pkarr_PkarrResolver_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Pkarr.PkarrResolver.Take(ref __r);
    }

    /// <summary>
    /// Publishes the given <see cref="AWIroh.EndpointInfo.EndpointData"/> to the Address Lookup mechanism.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is fire and forget, since the <see cref="AWIroh.Endpoint.Endpoint"/> can not wait for successful publishing. If publishing is async, the implementation should start its own task.
    /// </para>
    /// <para>
    /// This will be called from a tokio task, so it is safe to spawn new tasks. These tasks will be run on the runtime of the <see cref="AWIroh.Endpoint.Endpoint"/>.
    /// </para>
    /// </remarks>
    public unsafe void Publish(global::AWIroh.EndpointInfo.EndpointData @_data)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_address_lookup_pkarr_PkarrResolver_AddressLookup_publish(Ptr, __a.Keep(@_data).Ptr);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Resolves the <see cref="AWIroh.AddressLookup.Item"/> for the given <c>EndpointId</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Once the returned <c>BoxStream</c> is dropped, the service should stop any pending work.
    /// </para>
    /// </remarks>
    public unsafe global::System.Collections.Generic.IAsyncEnumerable<global::AWIroh.AddressLookup.Item>? Resolve(global::AWIroh.PublicKey @_endpoint_id)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_pkarr_PkarrResolver_AddressLookup_resolve(Ptr, @_endpoint_id.inner);
        IrohSys.CheckPanic();
        return (__r == null ? null : global::AWIroh.RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr.Take(ref __r));
    }
}

/// <summary>
/// A <see href="https://pkarr.org">pkarr</see> client to publish <c>SignedPacket</c>s to a pkarr relay.
/// </summary>
public sealed unsafe partial class PkarrRelayClient : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal PkarrRelayClient(IrohSys.iroh_address_lookup_pkarr_PkarrRelayClient* handle)
    {
        this.handle = (nint)handle;
    }

    ~PkarrRelayClient()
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
            IrohSys.iroh_address_lookup_pkarr_PkarrRelayClient_free((IrohSys.iroh_address_lookup_pkarr_PkarrRelayClient*)h);
    }

    internal IrohSys.iroh_address_lookup_pkarr_PkarrRelayClient* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(PkarrRelayClient));
            return (IrohSys.iroh_address_lookup_pkarr_PkarrRelayClient*)h;
        }
    }

    internal IrohSys.iroh_address_lookup_pkarr_PkarrRelayClient* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This PkarrRelayClient is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(PkarrRelayClient));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_address_lookup_pkarr_PkarrRelayClient*)h;
    }

    internal static global::AWIroh.AddressLookup.Pkarr.PkarrRelayClient Take(ref IrohSys.iroh_address_lookup_pkarr_PkarrRelayClient* p)
    {
        var r = new global::AWIroh.AddressLookup.Pkarr.PkarrRelayClient(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.AddressLookup.Pkarr.PkarrRelayClient Borrow(IrohSys.iroh_address_lookup_pkarr_PkarrRelayClient* p)
    {
        var r = new global::AWIroh.AddressLookup.Pkarr.PkarrRelayClient(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    public unsafe global::AWIroh.AddressLookup.Pkarr.PkarrRelayClient Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_pkarr_PkarrRelayClient_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Pkarr.PkarrRelayClient.Take(ref __r);
    }
}

/// <summary>
/// A builder for the <see cref="AWIroh.AddressLookup.Pkarr.PkarrRelayClient"/>
/// </summary>
public sealed unsafe partial class PkarrRelayClientBuilder : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal PkarrRelayClientBuilder(IrohSys.iroh_address_lookup_pkarr_PkarrRelayClientBuilder* handle)
    {
        this.handle = (nint)handle;
    }

    ~PkarrRelayClientBuilder()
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
            IrohSys.iroh_address_lookup_pkarr_PkarrRelayClientBuilder_free((IrohSys.iroh_address_lookup_pkarr_PkarrRelayClientBuilder*)h);
    }

    internal IrohSys.iroh_address_lookup_pkarr_PkarrRelayClientBuilder* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(PkarrRelayClientBuilder));
            return (IrohSys.iroh_address_lookup_pkarr_PkarrRelayClientBuilder*)h;
        }
    }

    internal IrohSys.iroh_address_lookup_pkarr_PkarrRelayClientBuilder* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This PkarrRelayClientBuilder is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(PkarrRelayClientBuilder));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_address_lookup_pkarr_PkarrRelayClientBuilder*)h;
    }

    internal static global::AWIroh.AddressLookup.Pkarr.PkarrRelayClientBuilder Take(ref IrohSys.iroh_address_lookup_pkarr_PkarrRelayClientBuilder* p)
    {
        var r = new global::AWIroh.AddressLookup.Pkarr.PkarrRelayClientBuilder(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.AddressLookup.Pkarr.PkarrRelayClientBuilder Borrow(IrohSys.iroh_address_lookup_pkarr_PkarrRelayClientBuilder* p)
    {
        var r = new global::AWIroh.AddressLookup.Pkarr.PkarrRelayClientBuilder(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Build a <see cref="AWIroh.AddressLookup.Pkarr.PkarrRelayClient"/>.
    /// </summary>
    public unsafe global::AWIroh.AddressLookup.Pkarr.PkarrRelayClient Build()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_pkarr_PkarrRelayClientBuilder_build(Release());
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Pkarr.PkarrRelayClient.Take(ref __r);
    }

    public unsafe global::AWIroh.AddressLookup.Pkarr.PkarrRelayClientBuilder Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_pkarr_PkarrRelayClientBuilder_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Pkarr.PkarrRelayClientBuilder.Take(ref __r);
    }
}

public unsafe partial struct PkarrError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        PublicKey = IrohSys.iroh_address_lookup_pkarr_PkarrError_Tag.PublicKey,
        Verify = IrohSys.iroh_address_lookup_pkarr_PkarrError_Tag.Verify,
        InvalidRelayUrl = IrohSys.iroh_address_lookup_pkarr_PkarrError_Tag.InvalidRelayUrl,
        HttpSend = IrohSys.iroh_address_lookup_pkarr_PkarrError_Tag.HttpSend,
        HttpRequest = IrohSys.iroh_address_lookup_pkarr_PkarrError_Tag.HttpRequest,
        HttpPayload = IrohSys.iroh_address_lookup_pkarr_PkarrError_Tag.HttpPayload,
        Encoding = IrohSys.iroh_address_lookup_pkarr_PkarrError_Tag.Encoding,
    }

    public struct PublicKeyBody
    {
        public global::AWIroh.KeyParsingError Source;
    }

    public struct VerifyBody
    {
        public string Source;
    }

    public struct InvalidRelayUrlBody
    {
        public global::AWIroh.RelayUrl Url;
    }

    public struct HttpSendBody
    {
        public string Source;
    }

    public struct HttpRequestBody
    {
        public ushort Status;
    }

    public struct HttpPayloadBody
    {
        public string Source;
    }

    public struct EncodingBody
    {
        public string Source;
    }

    public Kind Tag;

    public PublicKeyBody PublicKey;

    public VerifyBody Verify;

    public InvalidRelayUrlBody InvalidRelayUrl;

    public HttpSendBody HttpSend;

    public HttpRequestBody HttpRequest;

    public HttpPayloadBody HttpPayload;

    public EncodingBody Encoding;

    internal static global::AWIroh.AddressLookup.Pkarr.PkarrError Take(ref IrohSys.iroh_address_lookup_pkarr_PkarrError s)
    {
        var r = new global::AWIroh.AddressLookup.Pkarr.PkarrError { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_address_lookup_pkarr_PkarrError_Tag.PublicKey:
                r.PublicKey.Source = new global::AWIroh.KeyParsingError(s.u.PublicKey.source);
                break;
            case IrohSys.iroh_address_lookup_pkarr_PkarrError_Tag.Verify:
                r.Verify.Source = IrohSys.ToManagedString(s.u.Verify.source);
                break;
            case IrohSys.iroh_address_lookup_pkarr_PkarrError_Tag.InvalidRelayUrl:
                r.InvalidRelayUrl.Url = global::AWIroh.RelayUrl.Take(ref s.u.InvalidRelayUrl.url);
                break;
            case IrohSys.iroh_address_lookup_pkarr_PkarrError_Tag.HttpSend:
                r.HttpSend.Source = IrohSys.ToManagedString(s.u.HttpSend.source);
                break;
            case IrohSys.iroh_address_lookup_pkarr_PkarrError_Tag.HttpRequest:
                r.HttpRequest.Status = s.u.HttpRequest.status;
                break;
            case IrohSys.iroh_address_lookup_pkarr_PkarrError_Tag.HttpPayload:
                r.HttpPayload.Source = IrohSys.ToManagedString(s.u.HttpPayload.source);
                break;
            case IrohSys.iroh_address_lookup_pkarr_PkarrError_Tag.Encoding:
                r.Encoding.Source = IrohSys.ToManagedString(s.u.Encoding.source);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_address_lookup_pkarr_PkarrError ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_address_lookup_pkarr_PkarrError { tag = (IrohSys.iroh_address_lookup_pkarr_PkarrError_Tag)Tag };
        switch (Tag)
        {
            case Kind.PublicKey:
                s.u.PublicKey.source = PublicKey.Source.inner;
                break;
            case Kind.Verify:
                s.u.Verify.source = a.String(Verify.Source);
                break;
            case Kind.InvalidRelayUrl:
                s.u.InvalidRelayUrl.url = a.Keep(InvalidRelayUrl.Url).Ptr;
                break;
            case Kind.HttpSend:
                s.u.HttpSend.source = a.String(HttpSend.Source);
                break;
            case Kind.HttpRequest:
                s.u.HttpRequest.status = HttpRequest.Status;
                break;
            case Kind.HttpPayload:
                s.u.HttpPayload.source = a.String(HttpPayload.Source);
                break;
            case Kind.Encoding:
                s.u.Encoding.source = a.String(Encoding.Source);
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.PublicKey:
                return $"Invalid public key";
            case Kind.Verify:
                return $"Packet failed to verify";
            case Kind.InvalidRelayUrl:
                return $"Invalid relay URL";
            case Kind.HttpSend:
                return $"Error sending http request";
            case Kind.HttpRequest:
                return $"Error resolving http request";
            case Kind.HttpPayload:
                return $"Http payload error";
            case Kind.Encoding:
                return $"EncodingError";
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        switch (Tag)
        {
            case Kind.PublicKey:
                return global::AWIroh.IrohException.From(PublicKey.Source);
            case Kind.Verify:
                return new global::AWIroh.IrohException(Verify.Source);
            case Kind.HttpSend:
                return new global::AWIroh.IrohException(HttpSend.Source);
            case Kind.HttpPayload:
                return new global::AWIroh.IrohException(HttpPayload.Source);
            case Kind.Encoding:
                return new global::AWIroh.IrohException(Encoding.Source);
        }
        return null;
    }
}
