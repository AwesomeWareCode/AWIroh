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

    internal static global::AWIroh.Endpoint.PathEventStream Take(ref IrohSys.iroh_endpoint_PathEventStream* p)
    {
        var r = new global::AWIroh.Endpoint.PathEventStream(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.PathEventStream Borrow(IrohSys.iroh_endpoint_PathEventStream* p)
    {
        var r = new global::AWIroh.Endpoint.PathEventStream(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    public unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.PathEvent?> Next(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.PathEvent?>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Option_iroh_endpoint_PathEvent*)__r;
            return IrohSys.Take_awiroh_Option_iroh_endpoint_PathEvent(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_endpoint_PathEventStream_next(Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }
}

/// <summary>
/// A borrowed snapshot of a connection's currently-open paths.
/// </summary>
/// <remarks>
/// <para>
/// Returned by <c>Connection::paths</c>. The list is captured at call time and does not reflect later changes. Closed paths are not retained; to track per-path totals over the connection's lifetime, accumulate from <c>PathEvent.Closed</c>.
/// </para>
/// </remarks>
public sealed unsafe partial class PathList : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal PathList(IrohSys.iroh_endpoint_PathList* handle)
    {
        this.handle = (nint)handle;
    }

    ~PathList()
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
            IrohSys.iroh_endpoint_PathList_free((IrohSys.iroh_endpoint_PathList*)h);
    }

    internal IrohSys.iroh_endpoint_PathList* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(PathList));
            return (IrohSys.iroh_endpoint_PathList*)h;
        }
    }

    internal IrohSys.iroh_endpoint_PathList* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This PathList is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(PathList));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_PathList*)h;
    }

    internal static global::AWIroh.Endpoint.PathList Take(ref IrohSys.iroh_endpoint_PathList* p)
    {
        var r = new global::AWIroh.Endpoint.PathList(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.PathList Borrow(IrohSys.iroh_endpoint_PathList* p)
    {
        var r = new global::AWIroh.Endpoint.PathList(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Returns the number of open paths.
    /// </summary>
    public unsafe nuint Len()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_PathList_len(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Returns <c>true</c> if no paths are open.
    /// </summary>
    public unsafe bool IsEmpty()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_PathList_is_empty(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Returns an iterator over the open paths.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.PathListIter Iter()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_PathList_iter(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.PathListIter.Take(ref __r);
    }

    /// <summary>
    /// Returns the path with the given <see cref="AWIroh.Endpoint.PathId"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Returns <c>None</c> if no open path with that id is present in this snapshot.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Path? Get(global::AWIroh.Endpoint.PathId @id)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_PathList_get(Ptr, @id.inner);
        IrohSys.CheckPanic();
        return (__r == null ? null : global::AWIroh.Endpoint.Path.Take(ref __r));
    }

    public unsafe global::AWIroh.Endpoint.PathList Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_PathList_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.PathList.Take(ref __r);
    }
}

/// <summary>
/// An iterator over the open paths in a <see cref="AWIroh.Endpoint.PathList"/> snapshot.
/// </summary>
public sealed unsafe partial class PathListIter : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal PathListIter(IrohSys.iroh_endpoint_PathListIter* handle)
    {
        this.handle = (nint)handle;
    }

    ~PathListIter()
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
            IrohSys.iroh_endpoint_PathListIter_free((IrohSys.iroh_endpoint_PathListIter*)h);
    }

    internal IrohSys.iroh_endpoint_PathListIter* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(PathListIter));
            return (IrohSys.iroh_endpoint_PathListIter*)h;
        }
    }

    internal IrohSys.iroh_endpoint_PathListIter* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This PathListIter is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(PathListIter));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_PathListIter*)h;
    }

    internal static global::AWIroh.Endpoint.PathListIter Take(ref IrohSys.iroh_endpoint_PathListIter* p)
    {
        var r = new global::AWIroh.Endpoint.PathListIter(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.PathListIter Borrow(IrohSys.iroh_endpoint_PathListIter* p)
    {
        var r = new global::AWIroh.Endpoint.PathListIter(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    public unsafe global::AWIroh.Endpoint.Path? Next()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_PathListIter_next(Ptr);
        IrohSys.CheckPanic();
        return (__r == null ? null : global::AWIroh.Endpoint.Path.Take(ref __r));
    }
}

/// <summary>
/// A stream of <see cref="AWIroh.Endpoint.PathList"/> snapshots for a connection.
/// </summary>
/// <remarks>
/// <para>
/// Returned by <c>Connection::paths_stream</c>. Yields a snapshot taken at creation, then one whenever the open paths or the selected path change. Ends once the connection closes and keeps returning <c>None</c> after that.
/// </para>
/// <para>
/// After a wait method returns, the next poll yields its snapshot again.
/// </para>
/// <para>
/// <b>Cancel safety</b>
/// </para>
/// <para>
/// The wait methods are cancel safe. If one is used in <c>tokio::select!</c> and another branch completes first, no snapshot is lost: the next poll of the stream yields the last snapshot the method checked, and calling it again checks the current paths before waiting.
/// </para>
/// </remarks>
public sealed unsafe partial class PathListStream : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal PathListStream(IrohSys.iroh_endpoint_PathListStream* handle)
    {
        this.handle = (nint)handle;
    }

    ~PathListStream()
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
            IrohSys.iroh_endpoint_PathListStream_free((IrohSys.iroh_endpoint_PathListStream*)h);
    }

    internal IrohSys.iroh_endpoint_PathListStream* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(PathListStream));
            return (IrohSys.iroh_endpoint_PathListStream*)h;
        }
    }

    internal IrohSys.iroh_endpoint_PathListStream* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This PathListStream is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(PathListStream));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_PathListStream*)h;
    }

    internal static global::AWIroh.Endpoint.PathListStream Take(ref IrohSys.iroh_endpoint_PathListStream* p)
    {
        var r = new global::AWIroh.Endpoint.PathListStream(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.PathListStream Borrow(IrohSys.iroh_endpoint_PathListStream* p)
    {
        var r = new global::AWIroh.Endpoint.PathListStream(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Waits until the path with <c>id</c> is closed and returns the snapshot without it.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Checks the current paths first. Returns <c>None</c> if the stream ends first.
    /// </para>
    /// <para>
    /// If the path is already closed, it immediately returns the current snapshot.
    /// </para>
    /// <para>
    /// <b>Cancel safety</b>
    /// </para>
    /// <para>
    /// This method is cancel safe. See <c>PathListStream</c>.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.PathList?> WaitClosed(global::AWIroh.Endpoint.PathId @id, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.PathList?>(static __r =>
        {
            ref var __v = ref *(IrohSys.iroh_endpoint_PathList**)__r;
            return (__v == null ? null : global::AWIroh.Endpoint.PathList.Take(ref __v));
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_endpoint_PathListStream_wait_closed(Ptr, @id.inner, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    public unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.PathList?> Next(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.PathList?>(static __r =>
        {
            ref var __v = ref *(IrohSys.iroh_endpoint_PathList**)__r;
            return (__v == null ? null : global::AWIroh.Endpoint.PathList.Take(ref __v));
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_endpoint_PathListStream_next(Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }
}

/// <summary>
/// Information about a remote endpoint.
/// </summary>
/// <remarks>
/// <para>
/// This information is a snapshot in time, i.e. it is not updating and may already be outdated by the time you are reading this. Updated information can only be retrieved by calling <c>Endpoint::remote_info</c> again.
/// </para>
/// </remarks>
public sealed unsafe partial class RemoteInfo : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal RemoteInfo(IrohSys.iroh_endpoint_RemoteInfo* handle)
    {
        this.handle = (nint)handle;
    }

    ~RemoteInfo()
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
            IrohSys.iroh_endpoint_RemoteInfo_free((IrohSys.iroh_endpoint_RemoteInfo*)h);
    }

    internal IrohSys.iroh_endpoint_RemoteInfo* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(RemoteInfo));
            return (IrohSys.iroh_endpoint_RemoteInfo*)h;
        }
    }

    internal IrohSys.iroh_endpoint_RemoteInfo* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This RemoteInfo is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(RemoteInfo));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_RemoteInfo*)h;
    }

    internal static global::AWIroh.Endpoint.RemoteInfo Take(ref IrohSys.iroh_endpoint_RemoteInfo* p)
    {
        var r = new global::AWIroh.Endpoint.RemoteInfo(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.RemoteInfo Borrow(IrohSys.iroh_endpoint_RemoteInfo* p)
    {
        var r = new global::AWIroh.Endpoint.RemoteInfo(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Returns the remote's endpoint id.
    /// </summary>
    public unsafe global::AWIroh.PublicKey Id()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_RemoteInfo_id(Ptr);
        IrohSys.CheckPanic();
        return new global::AWIroh.PublicKey(__r);
    }

    /// <summary>
    /// Returns an iterator over known all addresses for this remote.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Note that this may include outdated or unusable addresses.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.TransportAddrInfo[] Addrs()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_RemoteInfo_addrs(Ptr);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Vec_iroh_endpoint_TransportAddrInfo_ptr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Vec_iroh_endpoint_TransportAddrInfo_ptr(&__r);
        }
    }

    /// <summary>
    /// Converts into an iterator over known all addresses for this remote.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Note that this may include outdated or unusable addresses. You can use <c>TransportAddrInfo.Usage</c> to filter for addresses that are actively used.
    /// </para>
    /// <para>
    /// You can use this to construct an <see cref="AWIroh.EndpointAddr"/> for this remote:
    /// </para>
    /// <code>
    /// let info = endpoint.remote_info(remote_id).await.unwrap();
    /// let addr = EndpointAddr::from_parts(info.id(), info.into_addrs().map(|addr| addr.into_addr()));
    /// </code>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.TransportAddrInfo[] IntoAddrs()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_RemoteInfo_into_addrs(Release());
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Vec_iroh_endpoint_TransportAddrInfo_ptr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Vec_iroh_endpoint_TransportAddrInfo_ptr(&__r);
        }
    }

    public unsafe global::AWIroh.Endpoint.RemoteInfo Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_RemoteInfo_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.RemoteInfo.Take(ref __r);
    }
}

/// <summary>
/// Address of a remote with some metadata
/// </summary>
public sealed unsafe partial class TransportAddrInfo : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal TransportAddrInfo(IrohSys.iroh_endpoint_TransportAddrInfo* handle)
    {
        this.handle = (nint)handle;
    }

    ~TransportAddrInfo()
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
            IrohSys.iroh_endpoint_TransportAddrInfo_free((IrohSys.iroh_endpoint_TransportAddrInfo*)h);
    }

    internal IrohSys.iroh_endpoint_TransportAddrInfo* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(TransportAddrInfo));
            return (IrohSys.iroh_endpoint_TransportAddrInfo*)h;
        }
    }

    internal IrohSys.iroh_endpoint_TransportAddrInfo* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This TransportAddrInfo is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(TransportAddrInfo));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_TransportAddrInfo*)h;
    }

    internal static global::AWIroh.Endpoint.TransportAddrInfo Take(ref IrohSys.iroh_endpoint_TransportAddrInfo* p)
    {
        var r = new global::AWIroh.Endpoint.TransportAddrInfo(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.TransportAddrInfo Borrow(IrohSys.iroh_endpoint_TransportAddrInfo* p)
    {
        var r = new global::AWIroh.Endpoint.TransportAddrInfo(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Returns the <see cref="AWIroh.TransportAddr"/>.
    /// </summary>
    public unsafe global::AWIroh.TransportAddr Addr()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_TransportAddrInfo_addr(Ptr);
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
    /// Converts into <see cref="AWIroh.TransportAddr"/>.
    /// </summary>
    public unsafe global::AWIroh.TransportAddr IntoAddr()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_TransportAddrInfo_into_addr(Release());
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
    /// Returns information how this address is used.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.TransportAddrUsage Usage()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_TransportAddrInfo_usage(Ptr);
        IrohSys.CheckPanic();
        return (global::AWIroh.Endpoint.TransportAddrUsage)__r;
    }

    public unsafe global::AWIroh.Endpoint.TransportAddrInfo Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_TransportAddrInfo_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.TransportAddrInfo.Take(ref __r);
    }

    public static unsafe global::AWIroh.Endpoint.TransportAddrInfo From(global::AWIroh.Endpoint.TransportAddrInfo @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_TransportAddrInfo_from_0(@value.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.TransportAddrInfo.Take(ref __r);
    }
}

/// <summary>
/// Options when configuring binding an IP socket.
/// </summary>
public sealed unsafe partial class BindOpts : global::System.IDisposable, global::System.IEquatable<global::AWIroh.Endpoint.BindOpts>
{
    private nint handle;
    private bool borrowed;

    internal BindOpts(IrohSys.iroh_endpoint_BindOpts* handle)
    {
        this.handle = (nint)handle;
    }

    ~BindOpts()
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
            IrohSys.iroh_endpoint_BindOpts_free((IrohSys.iroh_endpoint_BindOpts*)h);
    }

    internal IrohSys.iroh_endpoint_BindOpts* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(BindOpts));
            return (IrohSys.iroh_endpoint_BindOpts*)h;
        }
    }

    internal IrohSys.iroh_endpoint_BindOpts* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This BindOpts is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(BindOpts));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_BindOpts*)h;
    }

    internal static global::AWIroh.Endpoint.BindOpts Take(ref IrohSys.iroh_endpoint_BindOpts* p)
    {
        var r = new global::AWIroh.Endpoint.BindOpts(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.BindOpts Borrow(IrohSys.iroh_endpoint_BindOpts* p)
    {
        var r = new global::AWIroh.Endpoint.BindOpts(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Sets the network prefix length of the subnet this interface is in.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The subnets of bound sockets are used to route outgoing datagrams not belonging to an existing traffic flow to the socket they should be sent on. Subnets are ordered from longest prefix length to shortest prefix length and the first subnet which contains the destination IP address will be chosen. If no subnet matches but there is a bound socket marked with <c>SetIsDefaultRoute</c> then this socket will be used. In this case it is assumed the attached subnet has a gateway router to forward the datagram.
    /// </para>
    /// <para>
    /// Defaults to <c>0</c>, which means *all* IP addresses will belong to the subnet of this socket's address. If multiple sockets of the same address family (IPv4 or IPv6) are bound with such a <c>/0</c> prefix the socket which will be chosen is undefined.
    /// </para>
    /// <para>
    /// For IPv4 sockets the maximum prefix is <c>32</c>. For IPv6 the maximum prefix is <c>128</c>.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.BindOpts SetPrefixLen(byte @prefix_len)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_BindOpts_set_prefix_len(Release(), @prefix_len);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.BindOpts.Take(ref __r);
    }

    /// <summary>
    /// Returns the <c>prefix_len</c>, see <c>SetPrefixLen</c>.
    /// </summary>
    public unsafe byte PrefixLen()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_BindOpts_prefix_len(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Sets whether bind errors are fatal for this socket.
    /// </summary>
    /// <remarks>
    /// <para>
    /// If <c>false</c> and this socket fails to bind, the error will be silently ignored and the endpoint will still be created.
    /// </para>
    /// <para>
    /// Defaults to <c>true</c>.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.BindOpts SetIsRequired(bool @is_required)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_BindOpts_set_is_required(Release(), @is_required);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.BindOpts.Take(ref __r);
    }

    /// <summary>
    /// Returns the value set by <c>SetIsRequired</c>.
    /// </summary>
    public unsafe bool IsRequired()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_BindOpts_is_required(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Sets whether this is a default route.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The default route is used for outgoing datagrams not belonging to an existing traffic flow, which does not fit in any subnet of the bound sockets. It is assumed this subnet has a gateway router to route such packets.
    /// </para>
    /// <para>
    /// See <c>SetPrefixLen</c> for details on how this routing works.
    /// </para>
    /// <para>
    /// If not set explicitly, then <c>IsDefaultRoute</c> will return <c>true</c> if the prefix length is set to <c>0</c> (the default) and <c>false</c> otherwise.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.BindOpts SetIsDefaultRoute(bool @is_default_route)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_BindOpts_set_is_default_route(Release(), @is_default_route);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.BindOpts.Take(ref __r);
    }

    /// <summary>
    /// Returns whether this is a default route.
    /// </summary>
    /// <remarks>
    /// <para>
    /// If <c>SetIsDefaultRoute</c> has been called then that value is returned. Otherwise, returns <c>true</c> if the <c>prefix_len</c> is <c>0</c> and <c>false</c> otherwise.
    /// </para>
    /// </remarks>
    public unsafe bool IsDefaultRoute()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_BindOpts_is_default_route(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    public unsafe global::AWIroh.Endpoint.BindOpts Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_BindOpts_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.BindOpts.Take(ref __r);
    }

    public bool Equals(global::AWIroh.Endpoint.BindOpts? other)
    {
        return other is not null && EqualsCore(other);
    }

    private unsafe bool EqualsCore(global::AWIroh.Endpoint.BindOpts @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_BindOpts_eq(Ptr, __a.Keep(@other).Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    public static unsafe global::AWIroh.Endpoint.BindOpts Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_BindOpts_default();
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.BindOpts.Take(ref __r);
    }

    public override bool Equals(object? obj)
    {
        return obj is global::AWIroh.Endpoint.BindOpts other && Equals(other);
    }

    public static bool operator ==(global::AWIroh.Endpoint.BindOpts? left, global::AWIroh.Endpoint.BindOpts? right)
    {
        return left is null ? right is null : right is not null && left.Equals(right);
    }

    public static bool operator !=(global::AWIroh.Endpoint.BindOpts? left, global::AWIroh.Endpoint.BindOpts? right)
    {
        return !(left == right);
    }

    public override int GetHashCode()
    {
        return 0;
    }
}

/// <summary>
/// Future produced by <c>Endpoint.Accept</c>.
/// </summary>
public sealed unsafe partial class Accept : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal Accept(IrohSys.iroh_endpoint_Accept* handle)
    {
        this.handle = (nint)handle;
    }

    ~Accept()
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
            IrohSys.iroh_endpoint_Accept_free((IrohSys.iroh_endpoint_Accept*)h);
    }

    internal IrohSys.iroh_endpoint_Accept* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(Accept));
            return (IrohSys.iroh_endpoint_Accept*)h;
        }
    }

    internal IrohSys.iroh_endpoint_Accept* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This Accept is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(Accept));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_Accept*)h;
    }

    internal static global::AWIroh.Endpoint.Accept Take(ref IrohSys.iroh_endpoint_Accept* p)
    {
        var r = new global::AWIroh.Endpoint.Accept(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.Accept Borrow(IrohSys.iroh_endpoint_Accept* p)
    {
        var r = new global::AWIroh.Endpoint.Accept(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }
}

/// <summary>
/// In-progress connection attempt future
/// </summary>
public sealed unsafe partial class Accepting : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal Accepting(IrohSys.iroh_endpoint_Accepting* handle)
    {
        this.handle = (nint)handle;
    }

    ~Accepting()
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
            IrohSys.iroh_endpoint_Accepting_free((IrohSys.iroh_endpoint_Accepting*)h);
    }

    internal IrohSys.iroh_endpoint_Accepting* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(Accepting));
            return (IrohSys.iroh_endpoint_Accepting*)h;
        }
    }

    internal IrohSys.iroh_endpoint_Accepting* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This Accepting is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(Accepting));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_Accepting*)h;
    }

    internal static global::AWIroh.Endpoint.Accepting Take(ref IrohSys.iroh_endpoint_Accepting* p)
    {
        var r = new global::AWIroh.Endpoint.Accepting(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.Accepting Borrow(IrohSys.iroh_endpoint_Accepting* p)
    {
        var r = new global::AWIroh.Endpoint.Accepting(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Returns the remote address of this connection.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.IncomingAddr RemoteAddr()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Accepting_remote_addr(Ptr);
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.Endpoint.IncomingAddr.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_endpoint_IncomingAddr(&__r);
        }
    }

    /// <summary>
    /// Extracts the ALPN protocol from the peer's handshake data.
    /// </summary>
    public unsafe global::System.Threading.Tasks.Task<byte[]> Alpn(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<byte[]>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Vec_byte_iroh_endpoint_AlpnError*)__r;
            return IrohSys.Take_awiroh_Result_awiroh_Vec_byte_iroh_endpoint_AlpnError(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_endpoint_Accepting_alpn(Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    public unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.Connection> Await(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.Connection>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_iroh_endpoint_Connection_ptr_iroh_endpoint_ConnectingError*)__r;
            return IrohSys.Take_awiroh_Result_iroh_endpoint_Connection_ptr_iroh_endpoint_ConnectingError(ref __v);
        }, cancellationToken);
        __op.Start(IrohSys.iroh_endpoint_Accepting_await(Release(), &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    public global::System.Runtime.CompilerServices.TaskAwaiter<global::AWIroh.Endpoint.Connection> GetAwaiter()
    {
        return Await().GetAwaiter();
    }
}

/// <summary>
/// An outgoing connection in progress.
/// </summary>
/// <remarks>
/// <para>
/// This future resolves to a <see cref="AWIroh.Endpoint.Connection"/> once the handshake completes.
/// </para>
/// </remarks>
public sealed unsafe partial class Connecting : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal Connecting(IrohSys.iroh_endpoint_Connecting* handle)
    {
        this.handle = (nint)handle;
    }

    ~Connecting()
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
            IrohSys.iroh_endpoint_Connecting_free((IrohSys.iroh_endpoint_Connecting*)h);
    }

    internal IrohSys.iroh_endpoint_Connecting* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(Connecting));
            return (IrohSys.iroh_endpoint_Connecting*)h;
        }
    }

    internal IrohSys.iroh_endpoint_Connecting* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This Connecting is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(Connecting));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_Connecting*)h;
    }

    internal static global::AWIroh.Endpoint.Connecting Take(ref IrohSys.iroh_endpoint_Connecting* p)
    {
        var r = new global::AWIroh.Endpoint.Connecting(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.Connecting Borrow(IrohSys.iroh_endpoint_Connecting* p)
    {
        var r = new global::AWIroh.Endpoint.Connecting(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Extracts the ALPN protocol from the peer's handshake data.
    /// </summary>
    public unsafe global::System.Threading.Tasks.Task<byte[]> Alpn(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<byte[]>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Vec_byte_iroh_endpoint_AlpnError*)__r;
            return IrohSys.Take_awiroh_Result_awiroh_Vec_byte_iroh_endpoint_AlpnError(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_endpoint_Connecting_alpn(Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Returns the <c>EndpointId</c> of the endpoint that this connection attempt tries to connect to.
    /// </summary>
    public unsafe global::AWIroh.PublicKey RemoteId()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Connecting_remote_id(Ptr);
        IrohSys.CheckPanic();
        return new global::AWIroh.PublicKey(__r);
    }

    public unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.Connection> Await(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.Connection>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_iroh_endpoint_Connection_ptr_iroh_endpoint_ConnectingError*)__r;
            return IrohSys.Take_awiroh_Result_iroh_endpoint_Connection_ptr_iroh_endpoint_ConnectingError(ref __v);
        }, cancellationToken);
        __op.Start(IrohSys.iroh_endpoint_Connecting_await(Release(), &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    public global::System.Runtime.CompilerServices.TaskAwaiter<global::AWIroh.Endpoint.Connection> GetAwaiter()
    {
        return Await().GetAwaiter();
    }
}

/// <summary>
/// A QUIC connection.
/// </summary>
/// <remarks>
/// <para>
/// If all references to a connection (including every clone of the Connection handle, streams of incoming streams, and the various stream types) have been dropped, then the connection will be automatically closed with an error_code of 0 and an empty reason. You can also close the connection explicitly by calling <c>Connection.Close</c>.
/// </para>
/// <para>
/// Closing the connection immediately abandons efforts to deliver data to the peer. Upon receiving CONNECTION_CLOSE the peer may drop any stream data not yet delivered to the application. <c>Connection.Close</c> describes in more detail how to gracefully close a connection without losing application data.
/// </para>
/// <para>
/// May be cloned to obtain another handle to the same connection.
/// </para>
/// </remarks>
public sealed unsafe partial class Connection : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal Connection(IrohSys.iroh_endpoint_Connection* handle)
    {
        this.handle = (nint)handle;
    }

    ~Connection()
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
            IrohSys.iroh_endpoint_Connection_free((IrohSys.iroh_endpoint_Connection*)h);
    }

    internal IrohSys.iroh_endpoint_Connection* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(Connection));
            return (IrohSys.iroh_endpoint_Connection*)h;
        }
    }

    internal IrohSys.iroh_endpoint_Connection* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This Connection is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(Connection));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_Connection*)h;
    }

    internal static global::AWIroh.Endpoint.Connection Take(ref IrohSys.iroh_endpoint_Connection* p)
    {
        var r = new global::AWIroh.Endpoint.Connection(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.Connection Borrow(IrohSys.iroh_endpoint_Connection* p)
    {
        var r = new global::AWIroh.Endpoint.Connection(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

}

