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

}

