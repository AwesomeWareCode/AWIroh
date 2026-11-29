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

}

