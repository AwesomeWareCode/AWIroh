#pragma warning disable CS1591

namespace AWIroh.AddressLookup.Dns;

/// <summary>
/// DNS endpoint discovery
/// </summary>
/// <remarks>
/// <para>
/// When asked to resolve a <c>EndpointId</c>, this service performs a lookup in the Domain Name System (DNS).
/// </para>
/// <para>
/// It uses the <see cref="AWIroh.Endpoint.Endpoint"/>'s DNS resolver to query for <c>TXT</c> records under the domain <c>_iroh.&lt;z32-endpoint-id&gt;.&lt;origin-domain&gt;</c>:
/// </para>
/// <list type="bullet">
/// <item><description><c>_iroh</c>: is the record name</description></item>
/// <item><description><c>&lt;z32-endpoint-id&gt;</c> is the <c>EndpointId</c> encoded in <see href="https://philzimmermann.com/docs/human-oriented-base-32-encoding.txt">z-base-32</see> format</description></item>
/// <item><description><c>&lt;origin-domain&gt;</c> is the endpoint origin domain as set in <c>DnsAddressLookup.Builder</c>.</description></item>
/// </list>
/// <para>
/// Each TXT record returned from the query is expected to contain a string in the format <c>&lt;name&gt;=&lt;value&gt;</c>. If a TXT record contains multiple character strings, they are concatenated first. The supported attributes are:
/// </para>
/// <list type="bullet">
/// <item><description><c>relay=&lt;url&gt;</c>: The URL of the home relay server of the endpoint</description></item>
/// </list>
/// <para>
/// The DNS resolver defaults to using the nameservers configured on the host system, but can be changed with <c>Builder.DnsResolver</c>.
/// </para>
/// </remarks>
public sealed unsafe partial class DnsAddressLookup : global::System.IDisposable, global::AWIroh.AddressLookup.AddressLookup
{
    private nint handle;
    private bool borrowed;

    internal DnsAddressLookup(IrohSys.iroh_address_lookup_dns_DnsAddressLookup* handle)
    {
        this.handle = (nint)handle;
    }

    ~DnsAddressLookup()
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
            IrohSys.iroh_address_lookup_dns_DnsAddressLookup_free((IrohSys.iroh_address_lookup_dns_DnsAddressLookup*)h);
    }

    internal IrohSys.iroh_address_lookup_dns_DnsAddressLookup* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(DnsAddressLookup));
            return (IrohSys.iroh_address_lookup_dns_DnsAddressLookup*)h;
        }
    }

    internal IrohSys.iroh_address_lookup_dns_DnsAddressLookup* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This DnsAddressLookup is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(DnsAddressLookup));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_address_lookup_dns_DnsAddressLookup*)h;
    }

    internal static global::AWIroh.AddressLookup.Dns.DnsAddressLookup Take(ref IrohSys.iroh_address_lookup_dns_DnsAddressLookup* p)
    {
        var r = new global::AWIroh.AddressLookup.Dns.DnsAddressLookup(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.AddressLookup.Dns.DnsAddressLookup Borrow(IrohSys.iroh_address_lookup_dns_DnsAddressLookup* p)
    {
        var r = new global::AWIroh.AddressLookup.Dns.DnsAddressLookup(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Creates a <see cref="AWIroh.AddressLookup.Dns.DnsAddressLookupBuilder"/> that implements <c>AddressLookupBuilder</c>.
    /// </summary>
    public static unsafe global::AWIroh.AddressLookup.Dns.DnsAddressLookupBuilder Builder(string @origin_domain)
    {
        using var __a = new IrohSys.Arena();
        var __a_origin_domain = __a.String(@origin_domain);
        var __r = IrohSys.iroh_address_lookup_dns_DnsAddressLookup_builder(&__a_origin_domain);
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Dns.DnsAddressLookupBuilder.Take(ref __r);
    }

    /// <summary>
    /// Creates a new DNS address lookup using the <c>iroh.link</c> domain.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This uses the <c>N0_DNS_ENDPOINT_ORIGIN_PROD</c> domain.
    /// </para>
    /// <para>
    /// When running with the environment variable <c>IROH_FORCE_STAGING_RELAYS</c> set to any non empty value the <c>N0_DNS_ENDPOINT_ORIGIN_STAGING</c> domain is used instead.
    /// </para>
    /// </remarks>
    public static unsafe global::AWIroh.AddressLookup.Dns.DnsAddressLookupBuilder N0Dns()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_dns_DnsAddressLookup_n0_dns();
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Dns.DnsAddressLookupBuilder.Take(ref __r);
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
        IrohSys.iroh_address_lookup_dns_DnsAddressLookup_AddressLookup_publish(Ptr, __a.Keep(@_data).Ptr);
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
        var __r = IrohSys.iroh_address_lookup_dns_DnsAddressLookup_AddressLookup_resolve(Ptr, @_endpoint_id.inner);
        IrohSys.CheckPanic();
        return (__r == null ? null : global::AWIroh.RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr.Take(ref __r));
    }
}

/// <summary>
/// Builder for <see cref="AWIroh.AddressLookup.Dns.DnsAddressLookup"/>.
/// </summary>
/// <remarks>
/// <para>
/// See <c>DnsAddressLookup.Builder</c>.
/// </para>
/// </remarks>
public sealed unsafe partial class DnsAddressLookupBuilder : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal DnsAddressLookupBuilder(IrohSys.iroh_address_lookup_dns_DnsAddressLookupBuilder* handle)
    {
        this.handle = (nint)handle;
    }

    ~DnsAddressLookupBuilder()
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
            IrohSys.iroh_address_lookup_dns_DnsAddressLookupBuilder_free((IrohSys.iroh_address_lookup_dns_DnsAddressLookupBuilder*)h);
    }

    internal IrohSys.iroh_address_lookup_dns_DnsAddressLookupBuilder* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(DnsAddressLookupBuilder));
            return (IrohSys.iroh_address_lookup_dns_DnsAddressLookupBuilder*)h;
        }
    }

    internal IrohSys.iroh_address_lookup_dns_DnsAddressLookupBuilder* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This DnsAddressLookupBuilder is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(DnsAddressLookupBuilder));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_address_lookup_dns_DnsAddressLookupBuilder*)h;
    }

    internal static global::AWIroh.AddressLookup.Dns.DnsAddressLookupBuilder Take(ref IrohSys.iroh_address_lookup_dns_DnsAddressLookupBuilder* p)
    {
        var r = new global::AWIroh.AddressLookup.Dns.DnsAddressLookupBuilder(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.AddressLookup.Dns.DnsAddressLookupBuilder Borrow(IrohSys.iroh_address_lookup_dns_DnsAddressLookupBuilder* p)
    {
        var r = new global::AWIroh.AddressLookup.Dns.DnsAddressLookupBuilder(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Sets the DNS resolver to use.
    /// </summary>
    public unsafe global::AWIroh.AddressLookup.Dns.DnsAddressLookupBuilder DnsResolver(global::AWIroh.Dns.DnsResolver @dns_resolver)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_dns_DnsAddressLookupBuilder_dns_resolver(Release(), @dns_resolver.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Dns.DnsAddressLookupBuilder.Take(ref __r);
    }

    /// <summary>
    /// Builds a <see cref="AWIroh.AddressLookup.Dns.DnsAddressLookup"/> with the passed <see cref="AWIroh.Dns.DnsResolver"/>.
    /// </summary>
    public unsafe global::AWIroh.AddressLookup.Dns.DnsAddressLookup Build()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_dns_DnsAddressLookupBuilder_build(Release());
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Dns.DnsAddressLookup.Take(ref __r);
    }
}
