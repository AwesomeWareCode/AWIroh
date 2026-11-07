#pragma warning disable CS1591

namespace AWIroh.Endpoint;

public static unsafe partial class Module
{
    /// <summary>
    /// Environment variable to force the use of staging relays.
    /// </summary>
    public const string EnvForceStagingRelays = IrohSys.iroh_endpoint_ENV_FORCE_STAGING_RELAYS;

    /// <summary>
    /// Returns <c>true</c> if the use of staging relays is forced.
    /// </summary>
    public static unsafe bool ForceStagingInfra()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_force_staging_infra();
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Returns the default relay mode.
    /// </summary>
    /// <remarks>
    /// <para>
    /// If the <c>IROH_FORCE_STAGING_RELAYS</c> environment variable is non empty, it will return <c>RelayMode::Staging</c>. Otherwise, it will return <c>RelayMode::Default</c>.
    /// </para>
    /// </remarks>
    public static unsafe global::AWIroh.Endpoint.RelayMode DefaultRelayMode()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_default_relay_mode();
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.Endpoint.RelayMode.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_endpoint_RelayMode(&__r);
        }
    }
}

/// <summary>
/// A single path within a <see cref="AWIroh.Endpoint.PathList"/> snapshot.
/// </summary>
/// <remarks>
/// <para>
/// Borrows from the enclosing <see cref="AWIroh.Endpoint.PathList"/> and from the <see cref="AWIroh.Endpoint.Connection"/> that produced it, so a <see cref="AWIroh.Endpoint.Path"/> cannot cross a task boundary. If you need to send path data to other tasks, you can clone <c>RemoteAddr</c> or <c>stats</c> into an owned value first.
/// </para>
/// </remarks>
public sealed unsafe partial class Path : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal Path(IrohSys.iroh_endpoint_Path* handle)
    {
        this.handle = (nint)handle;
    }

    ~Path()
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
            IrohSys.iroh_endpoint_Path_free((IrohSys.iroh_endpoint_Path*)h);
    }

    internal IrohSys.iroh_endpoint_Path* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(Path));
            return (IrohSys.iroh_endpoint_Path*)h;
        }
    }

    internal IrohSys.iroh_endpoint_Path* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This Path is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(Path));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_Path*)h;
    }

    internal static global::AWIroh.Endpoint.Path Take(ref IrohSys.iroh_endpoint_Path* p)
    {
        var r = new global::AWIroh.Endpoint.Path(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.Path Borrow(IrohSys.iroh_endpoint_Path* p)
    {
        var r = new global::AWIroh.Endpoint.Path(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Returns the path's <see cref="AWIroh.Endpoint.PathId"/>.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.PathId Id()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Path_id(Ptr);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.PathId(__r);
    }

    /// <summary>
    /// Returns the path's remote transport address.
    /// </summary>
    public unsafe global::AWIroh.TransportAddr RemoteAddr()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Path_remote_addr(Ptr);
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.TransportAddr.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_TransportAddr(&__r);
        }
    }

    /// <summary>
    /// Returns the path's local address, if known.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.LocalTransportAddr LocalAddr()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Path_local_addr(Ptr);
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.Endpoint.LocalTransportAddr.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_endpoint_LocalTransportAddr(&__r);
        }
    }

    /// <summary>
    /// Returns <c>true</c> if this path is currently selected for application data transmission.
    /// </summary>
    public unsafe bool IsSelected()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Path_is_selected(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Returns <c>true</c> if this is a direct IP path.
    /// </summary>
    public unsafe bool IsIp()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Path_is_ip(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Returns <c>true</c> if this is a relay path.
    /// </summary>
    public unsafe bool IsRelay()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Path_is_relay(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Returns the path's statistics.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Returns live statistics from the QUIC state for an open path, or the final statistics retained by <c>noq</c> for a path that closed after this snapshot was taken.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.PathStats Stats()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Path_stats(Ptr);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.PathStats(__r);
    }

    /// <summary>
    /// Returns the path's round-trip time estimate.
    /// </summary>
    public unsafe global::System.TimeSpan Rtt()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Path_rtt(Ptr);
        IrohSys.CheckPanic();
        return IrohSys.ToTimeSpan(__r);
    }

    public unsafe global::AWIroh.Endpoint.Path Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Path_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Path.Take(ref __r);
    }
}

/// <summary>
/// A <c>'static</c> stream of <see cref="AWIroh.Endpoint.PathEvent"/>s.
/// </summary>
/// <remarks>
/// <para>
/// Returned by <c>Connection::path_events</c>.
/// </para>
/// </remarks>
public sealed unsafe partial class PathEventStream : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal PathEventStream(IrohSys.iroh_endpoint_PathEventStream* handle)
    {
        this.handle = (nint)handle;
    }

    ~PathEventStream()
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
            IrohSys.iroh_endpoint_PathEventStream_free((IrohSys.iroh_endpoint_PathEventStream*)h);
    }

    internal IrohSys.iroh_endpoint_PathEventStream* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(PathEventStream));
            return (IrohSys.iroh_endpoint_PathEventStream*)h;
        }
    }

    internal IrohSys.iroh_endpoint_PathEventStream* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This PathEventStream is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(PathEventStream));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_PathEventStream*)h;
    }

}

