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

}

