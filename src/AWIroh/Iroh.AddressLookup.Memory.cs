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

}
