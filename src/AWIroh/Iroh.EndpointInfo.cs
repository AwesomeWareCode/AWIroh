#pragma warning disable CS1591

namespace AWIroh.EndpointInfo;

/// <summary>
/// Data about an endpoint that may be published to and resolved from discovery services.
/// </summary>
/// <remarks>
/// <para>
/// This includes an optional <see cref="AWIroh.RelayUrl"/>, a set of direct addresses, and the optional <see cref="AWIroh.EndpointInfo.UserData"/>, a string that can be set by applications and is not parsed or used by iroh itself.
/// </para>
/// <para>
/// This struct does not include the endpoint's <c>EndpointId</c>, only the data *about* a certain endpoint. See <see cref="AWIroh.EndpointInfo.EndpointInfo"/> for a struct that contains a <c>EndpointId</c> with associated <see cref="AWIroh.EndpointInfo.EndpointData"/>.
/// </para>
/// </remarks>
public sealed unsafe partial class EndpointData : global::System.IDisposable, global::System.IEquatable<global::AWIroh.EndpointInfo.EndpointData>
{
    private nint handle;
    private bool borrowed;

    internal EndpointData(IrohSys.iroh_endpoint_info_EndpointData* handle)
    {
        this.handle = (nint)handle;
    }

    ~EndpointData()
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
            IrohSys.iroh_endpoint_info_EndpointData_free((IrohSys.iroh_endpoint_info_EndpointData*)h);
    }

    internal IrohSys.iroh_endpoint_info_EndpointData* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(EndpointData));
            return (IrohSys.iroh_endpoint_info_EndpointData*)h;
        }
    }

    internal IrohSys.iroh_endpoint_info_EndpointData* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This EndpointData is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(EndpointData));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_info_EndpointData*)h;
    }

    internal static global::AWIroh.EndpointInfo.EndpointData Take(ref IrohSys.iroh_endpoint_info_EndpointData* p)
    {
        var r = new global::AWIroh.EndpointInfo.EndpointData(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.EndpointInfo.EndpointData Borrow(IrohSys.iroh_endpoint_info_EndpointData* p)
    {
        var r = new global::AWIroh.EndpointInfo.EndpointData(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

}
