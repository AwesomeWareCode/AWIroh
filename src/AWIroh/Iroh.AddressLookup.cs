#pragma warning disable CS1591

namespace AWIroh.AddressLookup;

/// <summary>
/// Error returned by address lookup services when failing to perform the lookup.
/// </summary>
public sealed unsafe partial class Error : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal Error(IrohSys.iroh_address_lookup_Error* handle)
    {
        this.handle = (nint)handle;
    }

    ~Error()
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
            IrohSys.iroh_address_lookup_Error_free((IrohSys.iroh_address_lookup_Error*)h);
    }

    internal IrohSys.iroh_address_lookup_Error* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(Error));
            return (IrohSys.iroh_address_lookup_Error*)h;
        }
    }

    internal IrohSys.iroh_address_lookup_Error* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This Error is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(Error));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_address_lookup_Error*)h;
    }

    internal static global::AWIroh.AddressLookup.Error Take(ref IrohSys.iroh_address_lookup_Error* p)
    {
        var r = new global::AWIroh.AddressLookup.Error(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.AddressLookup.Error Borrow(IrohSys.iroh_address_lookup_Error* p)
    {
        var r = new global::AWIroh.AddressLookup.Error(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    public unsafe global::AWIroh.AddressLookup.Error Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_Error_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Error.Take(ref __r);
    }

    public static unsafe global::AWIroh.AddressLookup.Error From(global::AWIroh.AddressLookup.Error @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_Error_from_1(@value.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Error.Take(ref __r);
    }

    public override unsafe string ToString()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_Error_to_string(Ptr);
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
/// Address lookup results from <c>AddressLookup</c>s.
/// </summary>
/// <remarks>
/// <para>
/// This is the item in the streams returned from <c>AddressLookup.Resolve</c>. It contains the <see cref="AWIroh.EndpointInfo.EndpointData"/> about the resolved endpoint addresses, and some additional metadata about the address lookup system.
/// </para>
/// <para>
/// This struct derefs to <see cref="AWIroh.EndpointInfo.EndpointData"/>, so you can access the methods from <see cref="AWIroh.EndpointInfo.EndpointData"/> directly from <see cref="AWIroh.AddressLookup.Item"/>.
/// </para>
/// </remarks>
public sealed unsafe partial class Item : global::System.IDisposable, global::System.IEquatable<global::AWIroh.AddressLookup.Item>
{
    private nint handle;
    private bool borrowed;

    internal Item(IrohSys.iroh_address_lookup_Item* handle)
    {
        this.handle = (nint)handle;
    }

    ~Item()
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
            IrohSys.iroh_address_lookup_Item_free((IrohSys.iroh_address_lookup_Item*)h);
    }

    internal IrohSys.iroh_address_lookup_Item* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(Item));
            return (IrohSys.iroh_address_lookup_Item*)h;
        }
    }

    internal IrohSys.iroh_address_lookup_Item* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This Item is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(Item));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_address_lookup_Item*)h;
    }

    internal static global::AWIroh.AddressLookup.Item Take(ref IrohSys.iroh_address_lookup_Item* p)
    {
        var r = new global::AWIroh.AddressLookup.Item(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.AddressLookup.Item Borrow(IrohSys.iroh_address_lookup_Item* p)
    {
        var r = new global::AWIroh.AddressLookup.Item(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Creates a new <see cref="AWIroh.AddressLookup.Item"/> from a <see cref="AWIroh.EndpointInfo.EndpointInfo"/>.
    /// </summary>
    public static unsafe global::AWIroh.AddressLookup.Item New(global::AWIroh.EndpointInfo.EndpointInfo @endpoint_info, string @provenance, ulong? @last_updated)
    {
        using var __a = new IrohSys.Arena();
        var __a_endpoint_info = @endpoint_info.ToSys(__a);
        var __a_provenance = __a.String(@provenance);
        var __r = IrohSys.iroh_address_lookup_Item_new(&__a_endpoint_info, &__a_provenance, IrohSys.ToSys_awiroh_Option_ulong(@last_updated, __a));
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Item.Take(ref __r);
    }

    /// <summary>
    /// Returns the endpoint id of the discovered endpoint.
    /// </summary>
    public unsafe global::AWIroh.PublicKey EndpointId()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_Item_endpoint_id(Ptr);
        IrohSys.CheckPanic();
        return new global::AWIroh.PublicKey(__r);
    }

    /// <summary>
    /// Returns the <see cref="AWIroh.EndpointInfo.EndpointInfo"/> for the discovered endpoint.
    /// </summary>
    public unsafe global::AWIroh.EndpointInfo.EndpointInfo EndpointInfo()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_Item_endpoint_info(Ptr);
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.EndpointInfo.EndpointInfo.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_endpoint_info_EndpointInfo(&__r);
        }
    }

    /// <summary>
    /// Returns the provenance of this Address Lookup item.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The provenance is a static string which identifies the Address Lookup service that produced this item.
    /// </para>
    /// </remarks>
    public unsafe string Provenance()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_Item_provenance(Ptr);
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

    /// <summary>
    /// Returns the optional timestamp when this endpoint info was last updated.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The value is microseconds since the unix epoch.
    /// </para>
    /// </remarks>
    public unsafe ulong? LastUpdated()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_Item_last_updated(Ptr);
        IrohSys.CheckPanic();
        return IrohSys.Take_awiroh_Option_ulong(ref __r);
    }

    /// <summary>
    /// Returns an <see cref="AWIroh.EndpointAddr"/> by cloning the needed fields.
    /// </summary>
    public unsafe global::AWIroh.EndpointAddr ToEndpointAddr()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_Item_to_endpoint_addr(Ptr);
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.EndpointAddr.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_EndpointAddr(&__r);
        }
    }

    /// <summary>
    /// Converts into an <see cref="AWIroh.EndpointAddr"/> without cloning.
    /// </summary>
    public unsafe global::AWIroh.EndpointAddr IntoEndpointAddr()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_Item_into_endpoint_addr(Release());
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.EndpointAddr.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_EndpointAddr(&__r);
        }
    }

    /// <summary>
    /// Returns any user-defined data.
    /// </summary>
    public unsafe global::AWIroh.EndpointInfo.UserData? UserData()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_Item_user_data(Ptr);
        IrohSys.CheckPanic();
        return (__r == null ? null : global::AWIroh.EndpointInfo.UserData.Take(ref __r));
    }

    public unsafe global::AWIroh.AddressLookup.Item Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_Item_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Item.Take(ref __r);
    }

    public bool Equals(global::AWIroh.AddressLookup.Item? other)
    {
        return other is not null && EqualsCore(other);
    }

    private unsafe bool EqualsCore(global::AWIroh.AddressLookup.Item @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_Item_eq(Ptr, __a.Keep(@other).Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    public static unsafe global::AWIroh.AddressLookup.Item From(global::AWIroh.AddressLookup.Item @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_Item_from_0(@value.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Item.Take(ref __r);
    }

    public override bool Equals(object? obj)
    {
        return obj is global::AWIroh.AddressLookup.Item other && Equals(other);
    }

    public static bool operator ==(global::AWIroh.AddressLookup.Item? left, global::AWIroh.AddressLookup.Item? right)
    {
        return left is null ? right is null : right is not null && left.Equals(right);
    }

    public static bool operator !=(global::AWIroh.AddressLookup.Item? left, global::AWIroh.AddressLookup.Item? right)
    {
        return !(left == right);
    }

    public override int GetHashCode()
    {
        return 0;
    }
}

/// <summary>
/// Registry for address lookup services for an <see cref="AWIroh.Endpoint.Endpoint"/>.
/// </summary>
/// <remarks>
/// <para>
/// The endpoint will use this registry both for publishing its own <see cref="AWIroh.EndpointInfo.EndpointInfo"/> and for resolving addresses of remote endpoints.
/// </para>
/// <para>
/// See <c>AddressLookup</c> and <c>resolve</c> for details.
/// </para>
/// </remarks>
public sealed unsafe partial class AddressLookupServices : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal AddressLookupServices(IrohSys.iroh_address_lookup_AddressLookupServices* handle)
    {
        this.handle = (nint)handle;
    }

    ~AddressLookupServices()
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
            IrohSys.iroh_address_lookup_AddressLookupServices_free((IrohSys.iroh_address_lookup_AddressLookupServices*)h);
    }

    internal IrohSys.iroh_address_lookup_AddressLookupServices* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(AddressLookupServices));
            return (IrohSys.iroh_address_lookup_AddressLookupServices*)h;
        }
    }

    internal IrohSys.iroh_address_lookup_AddressLookupServices* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This AddressLookupServices is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(AddressLookupServices));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_address_lookup_AddressLookupServices*)h;
    }

    internal static global::AWIroh.AddressLookup.AddressLookupServices Take(ref IrohSys.iroh_address_lookup_AddressLookupServices* p)
    {
        var r = new global::AWIroh.AddressLookup.AddressLookupServices(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.AddressLookup.AddressLookupServices Borrow(IrohSys.iroh_address_lookup_AddressLookupServices* p)
    {
        var r = new global::AWIroh.AddressLookup.AddressLookupServices(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Sets the address filter applied before publishing to any service.
    /// </summary>
    /// <remarks>
    /// <para>
    /// When set, all address data is filtered once before being distributed to the individual address lookup services. This ensures consistent filtering regardless of how many services are configured.
    /// </para>
    /// </remarks>
    public unsafe void SetAddrFilter(global::AWIroh.EndpointInfo.AddrFilter @filter)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_address_lookup_AddressLookupServices_set_addr_filter(Ptr, @filter.Release());
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Adds an <c>AddressLookup</c> service.
    /// </summary>
    /// <remarks>
    /// <para>
    /// If there is historical Address Lookup data, it will be published immediately on this service.
    /// </para>
    /// </remarks>
    public unsafe void Add(global::AWIroh.AddressLookup.AddressLookupAdapter @service)
    {
        using var __a = new IrohSys.Arena();
        var __a_service = @service.ToSys();
        IrohSys.iroh_address_lookup_AddressLookupServices_add_AddressLookupAdapter(Ptr, &__a_service);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Adds an <c>AddressLookup</c> service.
    /// </summary>
    /// <remarks>
    /// <para>
    /// If there is historical Address Lookup data, it will be published immediately on this service.
    /// </para>
    /// </remarks>
    public unsafe void Add(global::AWIroh.AddressLookup.Dns.DnsAddressLookup @service)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_address_lookup_AddressLookupServices_add_DnsAddressLookup(Ptr, @service.Release());
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Adds an <c>AddressLookup</c> service.
    /// </summary>
    /// <remarks>
    /// <para>
    /// If there is historical Address Lookup data, it will be published immediately on this service.
    /// </para>
    /// </remarks>
    public unsafe void Add(global::AWIroh.AddressLookup.Memory.MemoryLookup @service)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_address_lookup_AddressLookupServices_add_MemoryLookup(Ptr, @service.Release());
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Adds an <c>AddressLookup</c> service.
    /// </summary>
    /// <remarks>
    /// <para>
    /// If there is historical Address Lookup data, it will be published immediately on this service.
    /// </para>
    /// </remarks>
    public unsafe void Add(global::AWIroh.AddressLookup.Pkarr.PkarrPublisher @service)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_address_lookup_AddressLookupServices_add_PkarrPublisher(Ptr, @service.Release());
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Adds an <c>AddressLookup</c> service.
    /// </summary>
    /// <remarks>
    /// <para>
    /// If there is historical Address Lookup data, it will be published immediately on this service.
    /// </para>
    /// </remarks>
    public unsafe void Add(global::AWIroh.AddressLookup.Pkarr.PkarrResolver @service)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_address_lookup_AddressLookupServices_add_PkarrResolver(Ptr, @service.Release());
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Adds an already <c>Box</c>ed <c>AddressLookup</c> service.
    /// </summary>
    /// <remarks>
    /// <para>
    /// If there is historical Address Lookup data, it will be published immediately on this service.
    /// </para>
    /// </remarks>
    public unsafe void AddBoxed(global::AWIroh.AddressLookup.AddressLookupAdapter @service)
    {
        using var __a = new IrohSys.Arena();
        var __a_service = @service.ToSys();
        IrohSys.iroh_address_lookup_AddressLookupServices_add_boxed_AddressLookupAdapter(Ptr, &__a_service);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Adds an already <c>Box</c>ed <c>AddressLookup</c> service.
    /// </summary>
    /// <remarks>
    /// <para>
    /// If there is historical Address Lookup data, it will be published immediately on this service.
    /// </para>
    /// </remarks>
    public unsafe void AddBoxed(global::AWIroh.AddressLookup.Dns.DnsAddressLookup @service)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_address_lookup_AddressLookupServices_add_boxed_DnsAddressLookup(Ptr, @service.Release());
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Adds an already <c>Box</c>ed <c>AddressLookup</c> service.
    /// </summary>
    /// <remarks>
    /// <para>
    /// If there is historical Address Lookup data, it will be published immediately on this service.
    /// </para>
    /// </remarks>
    public unsafe void AddBoxed(global::AWIroh.AddressLookup.Memory.MemoryLookup @service)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_address_lookup_AddressLookupServices_add_boxed_MemoryLookup(Ptr, @service.Release());
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Adds an already <c>Box</c>ed <c>AddressLookup</c> service.
    /// </summary>
    /// <remarks>
    /// <para>
    /// If there is historical Address Lookup data, it will be published immediately on this service.
    /// </para>
    /// </remarks>
    public unsafe void AddBoxed(global::AWIroh.AddressLookup.Pkarr.PkarrPublisher @service)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_address_lookup_AddressLookupServices_add_boxed_PkarrPublisher(Ptr, @service.Release());
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Adds an already <c>Box</c>ed <c>AddressLookup</c> service.
    /// </summary>
    /// <remarks>
    /// <para>
    /// If there is historical Address Lookup data, it will be published immediately on this service.
    /// </para>
    /// </remarks>
    public unsafe void AddBoxed(global::AWIroh.AddressLookup.Pkarr.PkarrResolver @service)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_address_lookup_AddressLookupServices_add_boxed_PkarrResolver(Ptr, @service.Release());
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Are there any services configured?
    /// </summary>
    public unsafe bool IsEmpty()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_AddressLookupServices_is_empty(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Returns the number of services configured.
    /// </summary>
    public unsafe nuint Len()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_AddressLookupServices_len(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Removes all configured services.
    /// </summary>
    public unsafe void Clear()
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_address_lookup_AddressLookupServices_clear(Ptr);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Resolves the addressing information for an <c>EndpointId</c> across all configured services.
    /// </summary>
    /// <remarks>
    /// <para>
    /// All services are queried concurrently and their results are merged into a single stream. Each <see cref="AWIroh.AddressLookup.Item"/> is yielded as <c>Ok(Ok(item))</c> as soon as it is produced, allowing the caller to act on the first usable address while slower services are still working.
    /// </para>
    /// <para>
    /// Errors from individual services are yielded inline as <c>Ok(Err(error))</c> and do not terminate the stream: a single failing service must not hide results from others still in flight. Inline errors are also buffered; if all services finish without yielding any <see cref="AWIroh.AddressLookup.Item"/>, the stream ends with a single <c>AddressLookupFailed.NoResults</c> carrying the buffered errors. If at least one <see cref="AWIroh.AddressLookup.Item"/> was yielded, buffered errors are discarded and the stream ends with <c>None</c>.
    /// </para>
    /// <para>
    /// If no services are configured, the stream yields a single <c>AddressLookupFailed.NoServiceConfigured</c> error and then ends.
    /// </para>
    /// <para>
    /// Dropping the returned stream signals all underlying services to stop any pending work, as documented on <c>AddressLookup.Resolve</c>.
    /// </para>
    /// </remarks>
    public unsafe global::System.Collections.Generic.IAsyncEnumerable<global::AWIroh.AddressLookup.Item> Resolve(global::AWIroh.PublicKey @endpoint_id)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_AddressLookupServices_resolve(Ptr, @endpoint_id.inner);
        IrohSys.CheckPanic();
        return global::AWIroh.RStream_awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed.Take(ref __r);
    }

    public static unsafe global::AWIroh.AddressLookup.AddressLookupServices Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_AddressLookupServices_default();
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.AddressLookupServices.Take(ref __r);
    }

    public unsafe global::AWIroh.AddressLookup.AddressLookupServices Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_AddressLookupServices_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.AddressLookupServices.Take(ref __r);
    }
}

/// <summary>
/// Labels identifying an address lookup service by its provenance string, see <c>Item.Provenance</c>.
/// </summary>
public sealed unsafe partial record ServiceLabels
{
    /// <summary>
    /// Provenance string of the service.
    /// </summary>
    public required string Service { get; init; }

    internal static global::AWIroh.AddressLookup.ServiceLabels Take(ref IrohSys.iroh_address_lookup_ServiceLabels s)
    {
        return new global::AWIroh.AddressLookup.ServiceLabels
        {
            Service = IrohSys.ToManagedString(s.service),
        };
    }

    internal IrohSys.iroh_address_lookup_ServiceLabels ToSys(IrohSys.Arena a)
    {
        var r = new IrohSys.iroh_address_lookup_ServiceLabels
        {
            service = a.String(Service),
        };
        return r;
    }

    /// <summary>
    /// Creates labels for the given service provenance.
    /// </summary>
    public static unsafe global::AWIroh.AddressLookup.ServiceLabels New(string @service)
    {
        using var __a = new IrohSys.Arena();
        var __a_service = __a.String(@service);
        var __r = IrohSys.iroh_address_lookup_ServiceLabels_new(&__a_service);
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.AddressLookup.ServiceLabels.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_address_lookup_ServiceLabels(&__r);
        }
    }
}

public unsafe partial struct ParseError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        UnexpectedFormat = IrohSys.iroh_address_lookup_ParseError_Tag.UnexpectedFormat,
        AttrFromString = IrohSys.iroh_address_lookup_ParseError_Tag.AttrFromString,
        NumLabels = IrohSys.iroh_address_lookup_ParseError_Tag.NumLabels,
        Utf8 = IrohSys.iroh_address_lookup_ParseError_Tag.Utf8,
        NotAnIrohRecord = IrohSys.iroh_address_lookup_ParseError_Tag.NotAnIrohRecord,
        DecodingError = IrohSys.iroh_address_lookup_ParseError_Tag.DecodingError,
    }

    public struct UnexpectedFormatBody
    {
        public string S;
    }

    public struct AttrFromStringBody
    {
        public string Key;
    }

    public struct NumLabelsBody
    {
        public nuint NumLabels;
    }

    public struct Utf8Body
    {
        public string Source;
    }

    public struct NotAnIrohRecordBody
    {
        public string Label;
    }

    public struct DecodingErrorBody
    {
        public global::AWIroh.KeyParsingError Source;
    }

    public Kind Tag;

    public UnexpectedFormatBody UnexpectedFormat;

    public AttrFromStringBody AttrFromString;

    public NumLabelsBody NumLabels;

    public Utf8Body Utf8;

    public NotAnIrohRecordBody NotAnIrohRecord;

    public DecodingErrorBody DecodingError;

    internal static global::AWIroh.AddressLookup.ParseError Take(ref IrohSys.iroh_address_lookup_ParseError s)
    {
        var r = new global::AWIroh.AddressLookup.ParseError { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_address_lookup_ParseError_Tag.UnexpectedFormat:
                r.UnexpectedFormat.S = IrohSys.ToManagedString(s.u.UnexpectedFormat.s);
                break;
            case IrohSys.iroh_address_lookup_ParseError_Tag.AttrFromString:
                r.AttrFromString.Key = IrohSys.ToManagedString(s.u.AttrFromString.key);
                break;
            case IrohSys.iroh_address_lookup_ParseError_Tag.NumLabels:
                r.NumLabels.NumLabels = s.u.NumLabels.num_labels;
                break;
            case IrohSys.iroh_address_lookup_ParseError_Tag.Utf8:
                r.Utf8.Source = IrohSys.ToManagedString(s.u.Utf8.source);
                break;
            case IrohSys.iroh_address_lookup_ParseError_Tag.NotAnIrohRecord:
                r.NotAnIrohRecord.Label = IrohSys.ToManagedString(s.u.NotAnIrohRecord.label);
                break;
            case IrohSys.iroh_address_lookup_ParseError_Tag.DecodingError:
                r.DecodingError.Source = new global::AWIroh.KeyParsingError(s.u.DecodingError.source);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_address_lookup_ParseError ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_address_lookup_ParseError { tag = (IrohSys.iroh_address_lookup_ParseError_Tag)Tag };
        switch (Tag)
        {
            case Kind.UnexpectedFormat:
                s.u.UnexpectedFormat.s = a.String(UnexpectedFormat.S);
                break;
            case Kind.AttrFromString:
                s.u.AttrFromString.key = a.String(AttrFromString.Key);
                break;
            case Kind.NumLabels:
                s.u.NumLabels.num_labels = NumLabels.NumLabels;
                break;
            case Kind.Utf8:
                s.u.Utf8.source = a.String(Utf8.Source);
                break;
            case Kind.NotAnIrohRecord:
                s.u.NotAnIrohRecord.label = a.String(NotAnIrohRecord.Label);
                break;
            case Kind.DecodingError:
                s.u.DecodingError.source = DecodingError.Source.inner;
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.UnexpectedFormat:
                return $"Expected format `key=value`, received `{UnexpectedFormat.S}`";
            case Kind.AttrFromString:
                return $"Could not convert key to Attr";
            case Kind.NumLabels:
                return $"Expected 2 labels, received {NumLabels.NumLabels}";
            case Kind.Utf8:
                return $"Could not parse labels";
            case Kind.NotAnIrohRecord:
                return $"Record is not an `iroh` record, expected `_iroh`, got `{NotAnIrohRecord.Label}`";
            case Kind.DecodingError:
                return DecodingError.Source.ToString()!;
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        switch (Tag)
        {
            case Kind.Utf8:
                return new global::AWIroh.IrohException(Utf8.Source);
            case Kind.DecodingError:
                return global::AWIroh.IrohException.From(DecodingError.Source);
        }
        return null;
    }
}

/// <summary>
/// <c>AddressLookupBuilder</c> errors
/// </summary>
public unsafe partial struct AddressLookupBuilderError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        User = IrohSys.iroh_address_lookup_AddressLookupBuilderError_Tag.User,
        EndpointClosed = IrohSys.iroh_address_lookup_AddressLookupBuilderError_Tag.EndpointClosed,
    }

    public struct UserBody
    {
        public string Provenance;

        public string Source;
    }

    public struct EndpointClosedBody
    {
        public global::AWIroh.Endpoint.EndpointError Source;
    }

    public Kind Tag;

    public UserBody User;

    public EndpointClosedBody EndpointClosed;

    internal static global::AWIroh.AddressLookup.AddressLookupBuilderError Take(ref IrohSys.iroh_address_lookup_AddressLookupBuilderError s)
    {
        var r = new global::AWIroh.AddressLookup.AddressLookupBuilderError { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_address_lookup_AddressLookupBuilderError_Tag.User:
                r.User.Provenance = IrohSys.ToManagedString(s.u.User.provenance);
                r.User.Source = IrohSys.ToManagedString(s.u.User.source);
                break;
            case IrohSys.iroh_address_lookup_AddressLookupBuilderError_Tag.EndpointClosed:
                r.EndpointClosed.Source = new global::AWIroh.Endpoint.EndpointError(s.u.EndpointClosed.source);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_address_lookup_AddressLookupBuilderError ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_address_lookup_AddressLookupBuilderError { tag = (IrohSys.iroh_address_lookup_AddressLookupBuilderError_Tag)Tag };
        switch (Tag)
        {
            case Kind.User:
                s.u.User.provenance = a.String(User.Provenance);
                s.u.User.source = a.String(User.Source);
                break;
            case Kind.EndpointClosed:
                s.u.EndpointClosed.source = EndpointClosed.Source.inner;
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.User:
                return $"Service '{User.Provenance}' error";
            case Kind.EndpointClosed:
                return EndpointClosed.Source.ToString()!;
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        switch (Tag)
        {
            case Kind.User:
                return new global::AWIroh.IrohException(User.Source);
            case Kind.EndpointClosed:
                return global::AWIroh.IrohException.From(EndpointClosed.Source);
        }
        return null;
    }
}

/// <summary>
/// <c>AddressLookup</c> errors
/// </summary>
public unsafe partial struct AddressLookupFailed : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        NoServiceConfigured = IrohSys.iroh_address_lookup_AddressLookupFailed_Tag.NoServiceConfigured,
        NoResults = IrohSys.iroh_address_lookup_AddressLookupFailed_Tag.NoResults,
    }

    public struct NoResultsBody
    {
        public global::AWIroh.AddressLookup.Error[] Errors;
    }

    public Kind Tag;

    public NoResultsBody NoResults;

    internal static global::AWIroh.AddressLookup.AddressLookupFailed Take(ref IrohSys.iroh_address_lookup_AddressLookupFailed s)
    {
        var r = new global::AWIroh.AddressLookup.AddressLookupFailed { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_address_lookup_AddressLookupFailed_Tag.NoResults:
                r.NoResults.Errors = IrohSys.Take_awiroh_Vec_iroh_address_lookup_Error_ptr(ref s.u.NoResults.errors);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_address_lookup_AddressLookupFailed ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_address_lookup_AddressLookupFailed { tag = (IrohSys.iroh_address_lookup_AddressLookupFailed_Tag)Tag };
        switch (Tag)
        {
            case Kind.NoResults:
                s.u.NoResults.errors = IrohSys.ToSys_awiroh_Vec_iroh_address_lookup_Error_ptr(NoResults.Errors, a);
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.NoServiceConfigured:
                return $"No address lookup configured";
            case Kind.NoResults:
                return $"All address lookup services failed or produced no results";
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
/// AddressLookup system for <see cref="AWIroh.Endpoint.Endpoint"/>.
/// </summary>
/// <remarks>
/// <para>
/// This trait defines publishing and resolving addressing information for a <c>EndpointId</c>. This enables connecting to other endpoints with only knowing the <c>EndpointId</c>, by using this <c>AddressLookup</c> system to look up the actual addressing information.  It is common for implementations to require each endpoint to publish their own information before it can be looked up by other endpoints.
/// </para>
/// <para>
/// The published addressing information can include both a <see cref="AWIroh.RelayUrl"/> and/or direct addresses. See <see cref="AWIroh.EndpointInfo.EndpointData"/> for details.
/// </para>
/// <para>
/// To allow for Address Lookup, the <see cref="AWIroh.Endpoint.Endpoint"/> will call <c>publish</c> whenever Address Lookup information changes. If an Address Lookup mechanism requires a periodic refresh, it should start its own task.
/// </para>
/// </remarks>
public interface AddressLookup
{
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
    void Publish(global::AWIroh.EndpointInfo.EndpointData @data) => global::AWIroh.AddressLookup.AddressLookupAdapter.DefaultPublish(@data);

    /// <summary>
    /// Resolves the <see cref="AWIroh.AddressLookup.Item"/> for the given <c>EndpointId</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Once the returned <c>BoxStream</c> is dropped, the service should stop any pending work.
    /// </para>
    /// </remarks>
    global::System.Collections.Generic.IAsyncEnumerable<global::AWIroh.AddressLookup.Item>? Resolve(global::AWIroh.PublicKey @endpoint_id) => global::AWIroh.AddressLookup.AddressLookupAdapter.DefaultResolve(@endpoint_id);
}

public sealed unsafe class AddressLookupAdapter
{
    public AddressLookupAdapter(global::AWIroh.AddressLookup.AddressLookup implementation)
    {
        Implementation = implementation ?? throw new global::System.ArgumentNullException(nameof(implementation));
    }

    public global::AWIroh.AddressLookup.AddressLookup Implementation { get; }

    internal IrohSys.iroh_address_lookup_AddressLookup_VTable ToSys()
    {
        return new IrohSys.iroh_address_lookup_AddressLookup_VTable
        {
            user = IrohSys.Callbacks.NewUser(Implementation),
            drop = &IrohSys.Callbacks.Drop,
            publish = &Cb_Publish,
            resolve = &Cb_Resolve,
        };
    }

    public static unsafe void DefaultPublish(global::AWIroh.EndpointInfo.EndpointData @_data)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_address_lookup_AddressLookup_default_publish(__a.Keep(@_data).Ptr);
        IrohSys.CheckPanic();
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_Publish(void* user, IrohSys.iroh_endpoint_info_EndpointData** data, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.AddressLookup.AddressLookup>(user);
            ref var __data_raw = ref *data;
            var __data = global::AWIroh.EndpointInfo.EndpointData.Take(ref __data_raw);
            return IrohSys.Callbacks.Sync(__reply, false, () => __impl.Publish(__data));
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, false, __e);
            return null;
        }
    }

    public static unsafe global::System.Collections.Generic.IAsyncEnumerable<global::AWIroh.AddressLookup.Item>? DefaultResolve(global::AWIroh.PublicKey @_endpoint_id)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_AddressLookup_default_resolve(@_endpoint_id.inner);
        IrohSys.CheckPanic();
        return (__r == null ? null : global::AWIroh.RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr.Take(ref __r));
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_Resolve(void* user, IrohSys.iroh_PublicKey* endpoint_id, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.AddressLookup.AddressLookup>(user);
            ref var __endpoint_id_raw = ref *endpoint_id;
            var __endpoint_id = new global::AWIroh.PublicKey(__endpoint_id_raw);
            return IrohSys.Callbacks.Sync<global::System.Collections.Generic.IAsyncEnumerable<global::AWIroh.AddressLookup.Item>?>(__reply, false, () => __impl.Resolve(__endpoint_id), &Ok_Resolve);
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, false, __e);
            return null;
        }
    }

    private static void Ok_Resolve(nint reply, global::System.Collections.Generic.IAsyncEnumerable<global::AWIroh.AddressLookup.Item>? v)
    {
        if (v is null)
        {
            IrohSys.awiroh_reply((void*)reply, IrohSys.AWIROH_REPLY_OK, null, null);
            return;
        }
        var __vt = new global::AWIroh.CStream_iroh_address_lookup_Item(v).ToSys();
        IrohSys.awiroh_reply((void*)reply, IrohSys.AWIROH_REPLY_OK, &__vt, null);
    }
}

/// <summary>
/// Trait for structs that can be converted into <c>AddressLookup</c>s.
/// </summary>
/// <remarks>
/// <para>
/// This trait is implemented on builders for Address Lookup's. Any type that implements this trait can be added as a Address Lookup in <see cref="AWIroh.Endpoint.Builder">Builder::address_lookup</see>.
/// </para>
/// <para>
/// Any type that implements <c>AddressLookup</c> also implements <c>AddressLookupBuilder</c>.
/// </para>
/// <para>
/// Iroh uses this trait to allow configuring the set of address lookup services on the endpoint builder, while also providing them access to information about the endpoint to <c>AddressLookupBuilder.IntoAddressLookup</c>.
/// </para>
/// </remarks>
public interface AddressLookupBuilder
{
    /// <summary>
    /// Turns this builder into a ready-to-use <c>AddressLookup</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// If an error is returned, building the endpoint will fail with this error.
    /// </para>
    /// </remarks>
    global::AWIroh.AddressLookup.AddressLookup IntoAddressLookup(global::AWIroh.Endpoint.Endpoint @endpoint);
}

public sealed unsafe class AddressLookupBuilderAdapter
{
    public AddressLookupBuilderAdapter(global::AWIroh.AddressLookup.AddressLookupBuilder implementation)
    {
        Implementation = implementation ?? throw new global::System.ArgumentNullException(nameof(implementation));
    }

    public global::AWIroh.AddressLookup.AddressLookupBuilder Implementation { get; }

    internal IrohSys.iroh_address_lookup_AddressLookupBuilder_VTable ToSys()
    {
        return new IrohSys.iroh_address_lookup_AddressLookupBuilder_VTable
        {
            user = IrohSys.Callbacks.NewUser(Implementation),
            drop = &IrohSys.Callbacks.Drop,
            into_address_lookup = &Cb_IntoAddressLookup,
        };
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_IntoAddressLookup(void* user, IrohSys.iroh_endpoint_Endpoint** endpoint, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.AddressLookup.AddressLookupBuilder>(user);
            ref var __endpoint_raw = ref *endpoint;
            var __endpoint = global::AWIroh.Endpoint.Endpoint.Take(ref __endpoint_raw);
            return IrohSys.Callbacks.Sync<global::AWIroh.AddressLookup.AddressLookup>(__reply, true, () => __impl.IntoAddressLookup(__endpoint), &Ok_IntoAddressLookup);
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, true, __e);
            return null;
        }
    }

    private static void Ok_IntoAddressLookup(nint reply, global::AWIroh.AddressLookup.AddressLookup v)
    {
        var __vt = new global::AWIroh.AddressLookup.AddressLookupAdapter(v).ToSys();
        IrohSys.awiroh_reply((void*)reply, IrohSys.AWIROH_REPLY_OK, &__vt, null);
    }
}
