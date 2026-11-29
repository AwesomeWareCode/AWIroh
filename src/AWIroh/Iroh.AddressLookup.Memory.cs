#pragma warning disable CS1591

namespace AWIroh.AddressLookup.Memory;

/// <summary>
/// An in-memory address lookup system to manually add endpoint addressing information.
/// </summary>
/// <remarks>
/// <para>
/// Often an application might get endpoint addressing information out-of-band in an application-specific way.  <see href="https://docs.rs/iroh-tickets/latest/iroh_tickets/endpoint/struct.EndpointTicket.html">EndpointTicket</see>'s are one common way used to achieve this. This addressing information is often only usable for a limited time so needs to be able to be removed again once you know it is no longer useful.
/// </para>
/// <para>
/// This is where the <see cref="AWIroh.AddressLookup.Memory.MemoryLookup"/> is useful: it allows applications to add and retract endpoint addressing information that is otherwise out-of-band to iroh.
/// </para>
/// <para>
/// <b>Examples</b>
/// </para>
/// <code>
/// use iroh::{
///     Endpoint, EndpointAddr, TransportAddr, address_lookup::memory::MemoryLookup,
///     endpoint::presets,
/// };
/// use iroh_base::SecretKey;
///
/// // Create the Address Lookup and endpoint.
/// let address_lookup = MemoryLookup::new();
///
/// let _ep = Endpoint::builder(presets::N0)
///     .address_lookup(address_lookup.clone())
///     .bind()
///     .await?;
///
/// // Sometime later add a RelayUrl for our endpoint.
/// let id = SecretKey::generate().public();
/// // You can pass either `EndpointInfo` or `EndpointAddr` to `add_endpoint_info`.
/// address_lookup.add_endpoint_info(EndpointAddr {
///     id,
///     addrs: [TransportAddr::Relay("https://example.com".parse()?)]
///         .into_iter()
///         .collect(),
/// });
///
/// </code>
/// </remarks>
public sealed unsafe partial class MemoryLookup : global::System.IDisposable, global::AWIroh.AddressLookup.AddressLookup
{
    private nint handle;
    private bool borrowed;

    internal MemoryLookup(IrohSys.iroh_address_lookup_memory_MemoryLookup* handle)
    {
        this.handle = (nint)handle;
    }

    ~MemoryLookup()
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
            IrohSys.iroh_address_lookup_memory_MemoryLookup_free((IrohSys.iroh_address_lookup_memory_MemoryLookup*)h);
    }

    internal IrohSys.iroh_address_lookup_memory_MemoryLookup* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(MemoryLookup));
            return (IrohSys.iroh_address_lookup_memory_MemoryLookup*)h;
        }
    }

    internal IrohSys.iroh_address_lookup_memory_MemoryLookup* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This MemoryLookup is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(MemoryLookup));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_address_lookup_memory_MemoryLookup*)h;
    }

    internal static global::AWIroh.AddressLookup.Memory.MemoryLookup Take(ref IrohSys.iroh_address_lookup_memory_MemoryLookup* p)
    {
        var r = new global::AWIroh.AddressLookup.Memory.MemoryLookup(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.AddressLookup.Memory.MemoryLookup Borrow(IrohSys.iroh_address_lookup_memory_MemoryLookup* p)
    {
        var r = new global::AWIroh.AddressLookup.Memory.MemoryLookup(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// The provenance string for this Address Lookup implementation.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is mostly used for debugging information and allows understanding the origin of addressing information used by an iroh <see cref="AWIroh.Endpoint.Endpoint"/>.
    /// </para>
    /// </remarks>
    public const string Provenance = IrohSys.iroh_address_lookup_memory_MemoryLookup_PROVENANCE;

    /// <summary>
    /// Creates a new empty Memory Lookup instance.
    /// </summary>
    public static unsafe global::AWIroh.AddressLookup.Memory.MemoryLookup New()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_memory_MemoryLookup_new();
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Memory.MemoryLookup.Take(ref __r);
    }

    /// <summary>
    /// Creates a new Memory Lookup instance with the provided <c>provenance</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The provenance is part of <see cref="AWIroh.AddressLookup.Item">address_lookup::Item</see>s returned from <c>resolve</c>. It is mostly used for debugging information and allows understanding the origin of addressing information used by an iroh <see cref="AWIroh.Endpoint.Endpoint"/>.
    /// </para>
    /// </remarks>
    public static unsafe global::AWIroh.AddressLookup.Memory.MemoryLookup WithProvenance(string @provenance)
    {
        using var __a = new IrohSys.Arena();
        var __a_provenance = __a.String(@provenance);
        var __r = IrohSys.iroh_address_lookup_memory_MemoryLookup_with_provenance(&__a_provenance);
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Memory.MemoryLookup.Take(ref __r);
    }

    /// <summary>
    /// Creates a Memory Lookup instance from endpoint addresses.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Examples</b>
    /// </para>
    /// <code>
    /// use std::{net::SocketAddr, str::FromStr};
    ///
    /// use iroh::{Endpoint, EndpointAddr, address_lookup::memory::MemoryLookup, endpoint::presets};
    ///
    /// // get addrs from somewhere
    /// let addrs = get_addrs();
    ///
    /// // create a MemoryLookup from the list of addrs.
    /// let address_lookup = MemoryLookup::from_endpoint_info(addrs);
    /// // create an endpoint with the memory lookup address_lookup
    /// let endpoint = Endpoint::builder(presets::N0)
    ///     .address_lookup(address_lookup)
    ///     .bind()
    ///     .await?;
    /// </code>
    /// </remarks>
    public static unsafe global::AWIroh.AddressLookup.Memory.MemoryLookup FromEndpointInfo(global::AWIroh.EndpointInfo.EndpointInfo[] @infos)
    {
        using var __a = new IrohSys.Arena();
        var __a_infos = IrohSys.ToSys_awiroh_Vec_iroh_endpoint_info_EndpointInfo(@infos, __a);
        var __r = IrohSys.iroh_address_lookup_memory_MemoryLookup_from_endpoint_info(&__a_infos);
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Memory.MemoryLookup.Take(ref __r);
    }

    /// <summary>
    /// Sets endpoint addressing information for the given endpoint ID.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This will completely overwrite any existing info for the endpoint.
    /// </para>
    /// <para>
    /// Returns the <see cref="AWIroh.EndpointInfo.EndpointData"/> of the previous entry, or <c>None</c> if there was no previous entry for this endpoint ID.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.EndpointInfo.EndpointData? SetEndpointInfo(global::AWIroh.EndpointInfo.EndpointInfo @endpoint_info)
    {
        using var __a = new IrohSys.Arena();
        var __a_endpoint_info = @endpoint_info.ToSys(__a);
        var __r = IrohSys.iroh_address_lookup_memory_MemoryLookup_set_endpoint_info(Ptr, &__a_endpoint_info);
        IrohSys.CheckPanic();
        return (__r == null ? null : global::AWIroh.EndpointInfo.EndpointData.Take(ref __r));
    }

    /// <summary>
    /// Augments endpoint addressing information for the given endpoint ID.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The provided addressing information is combined with the existing info in the memory lookup.  Any new direct addresses are added to those already present while the relay URL is overwritten.
    /// </para>
    /// </remarks>
    public unsafe void AddEndpointInfo(global::AWIroh.EndpointInfo.EndpointInfo @endpoint_info)
    {
        using var __a = new IrohSys.Arena();
        var __a_endpoint_info = @endpoint_info.ToSys(__a);
        IrohSys.iroh_address_lookup_memory_MemoryLookup_add_endpoint_info(Ptr, &__a_endpoint_info);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Returns endpoint addressing information for the given endpoint ID.
    /// </summary>
    public unsafe global::AWIroh.EndpointInfo.EndpointInfo? GetEndpointInfo(global::AWIroh.PublicKey @endpoint_id)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_memory_MemoryLookup_get_endpoint_info(Ptr, @endpoint_id.inner);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Option_iroh_endpoint_info_EndpointInfo(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Option_iroh_endpoint_info_EndpointInfo(&__r);
        }
    }

    /// <summary>
    /// Removes all endpoint addressing information for the given endpoint ID.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Any removed information is returned.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.EndpointInfo.EndpointInfo? RemoveEndpointInfo(global::AWIroh.PublicKey @endpoint_id)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_memory_MemoryLookup_remove_endpoint_info(Ptr, @endpoint_id.inner);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Option_iroh_endpoint_info_EndpointInfo(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Option_iroh_endpoint_info_EndpointInfo(&__r);
        }
    }

    public unsafe global::AWIroh.AddressLookup.Memory.MemoryLookup Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_memory_MemoryLookup_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Memory.MemoryLookup.Take(ref __r);
    }

    public static unsafe global::AWIroh.AddressLookup.Memory.MemoryLookup Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_address_lookup_memory_MemoryLookup_default();
        IrohSys.CheckPanic();
        return global::AWIroh.AddressLookup.Memory.MemoryLookup.Take(ref __r);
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
        IrohSys.iroh_address_lookup_memory_MemoryLookup_AddressLookup_publish(Ptr, __a.Keep(@_data).Ptr);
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
        var __r = IrohSys.iroh_address_lookup_memory_MemoryLookup_AddressLookup_resolve(Ptr, @_endpoint_id.inner);
        IrohSys.CheckPanic();
        return (__r == null ? null : global::AWIroh.RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr.Take(ref __r));
    }
}
