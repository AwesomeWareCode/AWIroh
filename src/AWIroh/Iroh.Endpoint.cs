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

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Initiates a new outgoing unidirectional stream.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A unidirectional stream can only transmit data from the endpoint which opens the stream, the endpoint accepting the stream can not send any data back on the same stream.
    /// </para>
    /// <para>
    /// <b>QUIC streams</b>
    /// </para>
    /// <para>
    /// QUIC can multiplex many streams onto a single connection. Streams can be short or long lived and may be opened and closed without incurring any extra cost. The data sent in each stream is delivered strictly ordered, yet multiple streams will be transmitted interleaved and packet loss on one stream will not delay other streams. Thus streams do not suffer head-of-line blocking.
    /// </para>
    /// <para>
    /// <b>Opening streams</b>
    /// </para>
    /// <para>
    /// Both peers of a connection can open streams at any time. Opening a new stream does not incur any extra overhead compared to sending data on an existing stream. However only once some data has been transmitted on the stream, will the peer become aware of the newly opened stream.
    /// </para>
    /// <para>
    /// <b>Accepting streams</b>
    /// </para>
    /// <para>
    /// Each stream needs to be *accepted* by the peer, using either <c>AcceptUni</c> or <c>AcceptBi</c> depending on the stream type. Repeated accept call will yield a new stream whenever the peer opens a new stream.
    /// </para>
    /// <para>
    /// Note that opening a stream is not sufficient for the accept call to yield a new stream. Data must be sent on a stream before the respective accept call at the peer will yield a <see cref="AWIroh.Endpoint.RecvStream"/>.
    /// </para>
    /// <para>
    /// <b>Stream priorities</b>
    /// </para>
    /// <para>
    /// Streams can have different priorities set using <c>SendStream::set_priority</c>. Data of streams with a higher priority will be transmitted to the peer before data from streams with a lower priority.
    /// </para>
    /// <para>
    /// <b>Stream limits</b>
    /// </para>
    /// <para>
    /// The number of streams which can be open concurrently defaults to <c>QuicTransportConfigBuilder::max_concurrent_uni_streams</c> and <c>QuicTransportConfigBuilder::max_concurrent_bidi_streams</c>. While the connection is open these limits can be changed using <c>SetMaxConcurrentUniStreams</c> and <c>SetMaxConcurrentBiStreams</c>.
    /// </para>
    /// <para>
    /// Each stream has a *receive window* of a maximum number of bytes that may be in-flight before the sender is blocked from transmitting more. This is configured in <c>QuicTransportConfigBuilder::stream_receive_window</c>. There is also a <c>QuicTransportConfigBuilder::receive_window</c> which applies to all streams combined and can be changed during a connection using <c>SetReceiveWindow</c>.
    /// </para>
    /// <para>
    /// The protocol limits the total number of streams during the lifetime of a connection to 2**62, this limit applies to the sum of uni- and bi-directional streams. For most practical purposes this is essentially unlimited.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.SendStream> OpenUni(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.SendStream>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_iroh_endpoint_SendStream_ptr_iroh_endpoint_ConnectionError*)__r;
            return IrohSys.Take_awiroh_Result_iroh_endpoint_SendStream_ptr_iroh_endpoint_ConnectionError(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_endpoint_Connection_open_uni(Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Initiates a new outgoing bidirectional stream.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Bidirectional streams allows both peers to send as well as receive data. They act as a pair of related unidirectional streams.
    /// </para>
    /// <para>
    /// See <c>OpenUni</c> for a detailed description of how streams work.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task<(global::AWIroh.Endpoint.SendStream, global::AWIroh.Endpoint.RecvStream)> OpenBi(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<(global::AWIroh.Endpoint.SendStream, global::AWIroh.Endpoint.RecvStream)>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Tuple2_iroh_endpoint_SendStream_ptr_iroh_endpoint_RecvStream_ptr_iroh_endpoint_ConnectionError*)__r;
            return IrohSys.Take_awiroh_Result_awiroh_Tuple2_iroh_endpoint_SendStream_ptr_iroh_endpoint_RecvStream_ptr_iroh_endpoint_ConnectionError(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_endpoint_Connection_open_bi(Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Accepts the next incoming uni-directional stream.
    /// </summary>
    /// <remarks>
    /// <para>
    /// See <c>OpenUni</c> for a detailed description of how streams work.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.RecvStream> AcceptUni(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.RecvStream>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_iroh_endpoint_RecvStream_ptr_iroh_endpoint_ConnectionError*)__r;
            return IrohSys.Take_awiroh_Result_iroh_endpoint_RecvStream_ptr_iroh_endpoint_ConnectionError(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_endpoint_Connection_accept_uni(Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Accepts the next incoming bidirectional stream.
    /// </summary>
    /// <remarks>
    /// <para>
    /// See <c>OpenUni</c> for a detailed description of how streams work.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task<(global::AWIroh.Endpoint.SendStream, global::AWIroh.Endpoint.RecvStream)> AcceptBi(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<(global::AWIroh.Endpoint.SendStream, global::AWIroh.Endpoint.RecvStream)>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Tuple2_iroh_endpoint_SendStream_ptr_iroh_endpoint_RecvStream_ptr_iroh_endpoint_ConnectionError*)__r;
            return IrohSys.Take_awiroh_Result_awiroh_Tuple2_iroh_endpoint_SendStream_ptr_iroh_endpoint_RecvStream_ptr_iroh_endpoint_ConnectionError(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_endpoint_Connection_accept_bi(Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Receives an application datagram.
    /// </summary>
    public unsafe global::System.Threading.Tasks.Task<byte[]> ReadDatagram(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<byte[]>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Vec_byte_iroh_endpoint_ConnectionError*)__r;
            return IrohSys.Take_awiroh_Result_awiroh_Vec_byte_iroh_endpoint_ConnectionError(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_endpoint_Connection_read_datagram(Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Waits for the connection to be closed for any reason.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Despite the return type's name, closed connections are often not an error condition at the application layer. Cases that might be routine include <c>ConnectionError.LocallyClosed</c> and <c>ConnectionError.ApplicationClosed</c>.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.ConnectionError> Closed(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.ConnectionError>(static __r =>
        {
            ref var __v = ref *(IrohSys.iroh_endpoint_ConnectionError*)__r;
            return global::AWIroh.Endpoint.ConnectionError.Take(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_endpoint_Connection_closed(Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// If the connection is closed, the reason why.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Returns <c>None</c> if the connection is still open.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.ConnectionError? CloseReason()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Connection_close_reason(Ptr);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Option_iroh_endpoint_ConnectionError(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Option_iroh_endpoint_ConnectionError(&__r);
        }
    }

    /// <summary>
    /// Closes the connection immediately.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Pending operations will fail immediately with <c>ConnectionError.LocallyClosed</c>. No more data is sent to the peer and the peer may drop buffered data upon receiving the CONNECTION_CLOSE frame.
    /// </para>
    /// <para>
    /// <c>error_code</c> and <c>reason</c> are not interpreted, and are provided directly to the peer.
    /// </para>
    /// <para>
    /// <c>reason</c> will be truncated to fit in a single packet with overhead; to improve odds that it is preserved in full, it should be kept under 1KiB.
    /// </para>
    /// <para>
    /// <b>Gracefully closing a connection</b>
    /// </para>
    /// <para>
    /// Only the peer last receiving application data can be certain that all data is delivered. The only reliable action it can then take is to close the connection, potentially with a custom error code. The delivery of the final CONNECTION_CLOSE frame is very likely if both endpoints stay online long enough, calling <c>Endpoint.Close</c> will wait to provide sufficient time. Otherwise, the remote peer will time out the connection, provided that the idle timeout is not disabled.
    /// </para>
    /// <para>
    /// The sending side can not guarantee all stream data is delivered to the remote application. It only knows the data is delivered to the QUIC stack of the remote endpoint. Once the local side sends a CONNECTION_CLOSE frame in response to calling <c>close</c> the remote endpoint may drop any data it received but is as yet undelivered to the application, including data that was acknowledged as received to the local endpoint.
    /// </para>
    /// </remarks>
    public unsafe void Close(global::AWIroh.Endpoint.VarInt @error_code, global::System.ReadOnlySpan<byte> @reason)
    {
        using var __a = new IrohSys.Arena();
        fixed (byte* __a_reason = @reason)
        {
            IrohSys.iroh_endpoint_Connection_close(Ptr, @error_code.inner, __a_reason, (nuint)@reason.Length);
            IrohSys.CheckPanic();
        }
    }

    /// <summary>
    /// Transmits <c>data</c> as an unreliable, unordered application datagram.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Application datagrams are a low-level primitive. They may be lost or delivered out of order, and <c>data</c> must both fit inside a single QUIC packet and be smaller than the maximum dictated by the peer.
    /// </para>
    /// </remarks>
    public unsafe void SendDatagram(byte[] @data)
    {
        using var __a = new IrohSys.Arena();
        var __a_data = IrohSys.ToSys_awiroh_Vec_byte(@data, __a);
        var __r = IrohSys.iroh_endpoint_Connection_send_datagram(Ptr, &__a_data);
        IrohSys.CheckPanic();
        try
        {
            IrohSys.Take_awiroh_Result_awiroh_Unit_iroh_endpoint_SendDatagramError(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_awiroh_Unit_iroh_endpoint_SendDatagramError(&__r);
        }
    }

    /// <summary>
    /// Transmits many unreliable, unordered application datagrams in a single call.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is the batch analogue of <c>send_datagram()</c>: it queues the whole batch under one lock hold and wakes the driver once, reducing the per-datagram overhead of calling <c>send_datagram()</c> repeatedly. Like <c>send_datagram()</c>, older queued datagrams may be dropped to make room.
    /// </para>
    /// <para>
    /// Returns the number of datagrams queued. The batch is rejected with <c>SendDatagramError.TooLarge</c> if any datagram exceeds the maximum datagram size.
    /// </para>
    /// </remarks>
    public unsafe nuint SendManyDatagrams(byte[][] @datagrams)
    {
        using var __a = new IrohSys.Arena();
        var __a_datagrams = IrohSys.ToSys_awiroh_Vec_awiroh_Vec_byte(@datagrams, __a);
        var __r = IrohSys.iroh_endpoint_Connection_send_many_datagrams(Ptr, &__a_datagrams);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_nuint_iroh_endpoint_SendDatagramError(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_nuint_iroh_endpoint_SendDatagramError(&__r);
        }
    }

    /// <summary>
    /// Transmits <c>data</c> as an unreliable, unordered application datagram
    /// </summary>
    /// <remarks>
    /// <para>
    /// Unlike <c>send_datagram()</c>, this method will wait for buffer space during congestion conditions, which effectively prioritizes old datagrams over new datagrams.
    /// </para>
    /// <para>
    /// See <c>send_datagram()</c> for details.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task SendDatagramWait(byte[] @data, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<object?>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Unit_iroh_endpoint_SendDatagramError*)__r;
            IrohSys.Take_awiroh_Result_awiroh_Unit_iroh_endpoint_SendDatagramError(ref __v);
            return null;
        }, cancellationToken);
        __op.Keep(this);
        var __a_data = IrohSys.ToSys_awiroh_Vec_byte(@data, __a);
        __op.Start(IrohSys.iroh_endpoint_Connection_send_datagram_wait(Ptr, &__a_data, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Computes the maximum size of datagrams that may be passed to <c>send_datagram</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Returns <c>None</c> if datagrams are unsupported by the peer or disabled locally.
    /// </para>
    /// <para>
    /// This may change over the lifetime of a connection according to variation in the path MTU estimate. The peer can also enforce an arbitrarily small fixed limit, but if the peer's limit is large this is guaranteed to be a little over a kilobyte at minimum.
    /// </para>
    /// <para>
    /// Not necessarily the maximum size of received datagrams.
    /// </para>
    /// </remarks>
    public unsafe nuint? MaxDatagramSize()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Connection_max_datagram_size(Ptr);
        IrohSys.CheckPanic();
        return IrohSys.Take_awiroh_Option_nuint(ref __r);
    }

    /// <summary>
    /// Bytes available in the outgoing datagram buffer.
    /// </summary>
    /// <remarks>
    /// <para>
    /// When greater than zero, calling <c>send_datagram</c> with a datagram of at most this size is guaranteed not to cause older datagrams to be dropped.
    /// </para>
    /// </remarks>
    public unsafe nuint DatagramSendBufferSpace()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Connection_datagram_send_buffer_space(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Current best estimate of this connection's latency (round-trip-time).
    /// </summary>
    public unsafe global::System.TimeSpan? Rtt(global::AWIroh.Endpoint.PathId @path_id)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Connection_rtt(Ptr, @path_id.inner);
        IrohSys.CheckPanic();
        return IrohSys.Take_awiroh_Option_std_time_Duration(ref __r);
    }

    /// <summary>
    /// Returns connection statistics.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.ConnectionStats Stats()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Connection_stats(Ptr);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.ConnectionStats(__r);
    }

    /// <summary>
    /// Current state of the congestion control algorithm, for debugging purposes.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.DynController? CongestionState(global::AWIroh.Endpoint.PathId @path_id)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Connection_congestion_state(Ptr, @path_id.inner);
        IrohSys.CheckPanic();
        return (__r == null ? null : global::AWIroh.Endpoint.DynController.Take(ref __r));
    }

    /// <summary>
    /// A stable identifier for this connection.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Peer addresses and connection IDs can change, but this value will remain fixed for the lifetime of the connection.
    /// </para>
    /// </remarks>
    public unsafe nuint StableId()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Connection_stable_id(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Derives keying material from this connection's TLS session secrets.
    /// </summary>
    /// <remarks>
    /// <para>
    /// When both peers call this method with the same <c>label</c> and <c>context</c> arguments and <c>output</c> buffers of equal length, they will get the same sequence of bytes in <c>output</c>. These bytes are cryptographically strong and pseudorandom, and are suitable for use as keying material.
    /// </para>
    /// <para>
    /// See <see href="https://tools.ietf.org/html/rfc5705">RFC5705</see> for more information.
    /// </para>
    /// </remarks>
    public unsafe void ExportKeyingMaterial(global::System.Span<byte> @output, global::System.ReadOnlySpan<byte> @label, global::System.ReadOnlySpan<byte> @context)
    {
        using var __a = new IrohSys.Arena();
        fixed (byte* __a_output = @output)
        fixed (byte* __a_label = @label)
        fixed (byte* __a_context = @context)
        {
            var __r = IrohSys.iroh_endpoint_Connection_export_keying_material(Ptr, __a_output, (nuint)@output.Length, __a_label, (nuint)@label.Length, __a_context, (nuint)@context.Length);
            IrohSys.CheckPanic();
            try
            {
                IrohSys.Take_awiroh_Result_awiroh_Unit_iroh_endpoint_ExportKeyingMaterialError_ptr(ref __r);
            }
            finally
            {
                IrohSys.awiroh_drop_awiroh_Result_awiroh_Unit_iroh_endpoint_ExportKeyingMaterialError_ptr(&__r);
            }
        }
    }

    /// <summary>
    /// Modifies the number of unidirectional streams that may be concurrently opened.
    /// </summary>
    /// <remarks>
    /// <para>
    /// No streams may be opened by the peer unless fewer than <c>count</c> are already open. Large <c>count</c>s increase both minimum and worst-case memory consumption.
    /// </para>
    /// </remarks>
    public unsafe void SetMaxConcurrentUniStreams(global::AWIroh.Endpoint.VarInt @count)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Connection_set_max_concurrent_uni_streams(Ptr, @count.inner);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Sets the connection-level flow control receive window.
    /// </summary>
    /// <remarks>
    /// <para>
    /// See <c>QuicTransportConfigBuilder::receive_window</c>.
    /// </para>
    /// </remarks>
    public unsafe void SetReceiveWindow(global::AWIroh.Endpoint.VarInt @receive_window)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Connection_set_receive_window(Ptr, @receive_window.inner);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Modifies the number of bidirectional streams that may be concurrently opened.
    /// </summary>
    /// <remarks>
    /// <para>
    /// No streams may be opened by the peer unless fewer than <c>count</c> are already open. Large <c>count</c>s increase both minimum and worst-case memory consumption.
    /// </para>
    /// </remarks>
    public unsafe void SetMaxConcurrentBiStreams(global::AWIroh.Endpoint.VarInt @count)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Connection_set_max_concurrent_bi_streams(Ptr, @count.inner);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Extracts the ALPN protocol from the peer's handshake data.
    /// </summary>
    public unsafe byte[] Alpn()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Connection_alpn(Ptr);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Vec_byte(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Vec_byte(&__r);
        }
    }

    /// <summary>
    /// Returns the <c>EndpointId</c> from the peer's TLS certificate.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The <see cref="AWIroh.PublicKey"/> of an endpoint is also known as an <c>EndpointId</c>.  This <see cref="AWIroh.PublicKey"/> is included in the TLS certificate presented during the handshake when connecting. This function allows you to get the <c>EndpointId</c> of the remote endpoint of this connection.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.PublicKey RemoteId()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Connection_remote_id(Ptr);
        IrohSys.CheckPanic();
        return new global::AWIroh.PublicKey(__r);
    }

    /// <summary>
    /// Returns the currently open network paths for this connection.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A connection typically has one path via the relay server and, once holepunching succeeds, a direct path. The returned <see cref="AWIroh.Endpoint.PathList"/> is a snapshot taken at call time: it does not reflect later changes, and it does not include paths that have already closed.
    /// </para>
    /// <para>
    /// To observe changes over time, see <c>Connection.PathsStream</c> for a stream of <see cref="AWIroh.Endpoint.PathList"/> snapshots and <c>Connection.PathEvents</c> for individual <see cref="AWIroh.Endpoint.PathEvent"/>s.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.PathList Paths()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Connection_paths(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.PathList.Take(ref __r);
    }

    /// <summary>
    /// Returns a stream of <see cref="AWIroh.Endpoint.PathList"/> snapshots for this connection.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Yields a snapshot taken at creation, then a fresh one whenever the open paths or the selected path change. Ends when the connection closes.
    /// </para>
    /// <para>
    /// The stream borrows this <see cref="AWIroh.Endpoint.Connection"/>. To consume it from a spawned task, move a <see cref="AWIroh.Endpoint.Connection"/> clone into the task and call this method inside.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.PathListStream PathsStream()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Connection_paths_stream(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.PathListStream.Take(ref __r);
    }

    /// <summary>
    /// Returns a stream of <see cref="AWIroh.Endpoint.PathEvent"/>s for this connection.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Each event reports one of: a path opened, a path closed (with final per-path statistics), the selected transmission path changed, or the consumer fell behind. The stream ends when the connection closes. It does not borrow this <see cref="AWIroh.Endpoint.Connection"/> and may be moved into a spawned task.
    /// </para>
    /// <para>
    /// If the consumer does not poll fast enough, the stream yields a single <c>PathEvent::Lagged</c>; the current state of the open paths and the selected path remains recoverable via <c>Connection.Paths</c>.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.PathEventStream PathEvents()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Connection_path_events(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.PathEventStream.Take(ref __r);
    }

    /// <summary>
    /// Returns the side of the connection (client or server).
    /// </summary>
    public unsafe global::AWIroh.Endpoint.Side Side()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Connection_side(Ptr);
        IrohSys.CheckPanic();
        return (global::AWIroh.Endpoint.Side)__r;
    }

    /// <summary>
    /// Returns a <see cref="AWIroh.Endpoint.WeakConnectionHandle"/> for this connection.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A <see cref="AWIroh.Endpoint.WeakConnectionHandle"/> does not keep the connection alive. It can be used to wait for the connection to be closed via <c>WeakConnectionHandle.Closed</c> and to attempt to upgrade back to a strong <see cref="AWIroh.Endpoint.Connection"/> via <c>WeakConnectionHandle.Upgrade</c>.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.WeakConnectionHandle WeakHandle()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Connection_weak_handle(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.WeakConnectionHandle.Take(ref __r);
    }

    public unsafe global::AWIroh.Endpoint.Connection Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Connection_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Connection.Take(ref __r);
    }
}

/// <summary>
/// An incoming connection for which the server has not yet begun its parts of the handshake.
/// </summary>
public sealed unsafe partial class Incoming : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal Incoming(IrohSys.iroh_endpoint_Incoming* handle)
    {
        this.handle = (nint)handle;
    }

    ~Incoming()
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
            IrohSys.iroh_endpoint_Incoming_free((IrohSys.iroh_endpoint_Incoming*)h);
    }

    internal IrohSys.iroh_endpoint_Incoming* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(Incoming));
            return (IrohSys.iroh_endpoint_Incoming*)h;
        }
    }

    internal IrohSys.iroh_endpoint_Incoming* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This Incoming is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(Incoming));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_Incoming*)h;
    }

    internal static global::AWIroh.Endpoint.Incoming Take(ref IrohSys.iroh_endpoint_Incoming* p)
    {
        var r = new global::AWIroh.Endpoint.Incoming(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.Incoming Borrow(IrohSys.iroh_endpoint_Incoming* p)
    {
        var r = new global::AWIroh.Endpoint.Incoming(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Attempts to accept this incoming connection (an error may still occur).
    /// </summary>
    /// <remarks>
    /// <para>
    /// Errors occurring here are likely not caused by the application or remote.  The QUIC connection listens on a normal UDP socket and any reachable network endpoint can send datagrams to it, solicited or not.  Even if the first few bytes look like a QUIC packet, it might not even be a QUIC packet that is being received.
    /// </para>
    /// <para>
    /// Thus it is common to simply log the errors here and accept them as something which can happen.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Accepting Accept()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Incoming_accept(Release());
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_endpoint_Accepting_ptr_iroh_endpoint_ConnectionError(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_endpoint_Accepting_ptr_iroh_endpoint_ConnectionError(&__r);
        }
    }

    /// <summary>
    /// Accepts this incoming connection using a custom configuration.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Use the <c>Endpoint::create_server_config_builder</c> method to create a <see cref="AWIroh.Endpoint.ServerConfigBuilder"/> to customize a <see cref="AWIroh.Endpoint.ServerConfig"/>.
    /// </para>
    /// <para>
    /// See <c>accept()</c> for more details.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Accepting AcceptWith(global::AWIroh.Endpoint.ServerConfig @server_config)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Incoming_accept_with(Release(), __a.Keep(@server_config).Ptr);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_endpoint_Accepting_ptr_iroh_endpoint_ConnectionError(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_endpoint_Accepting_ptr_iroh_endpoint_ConnectionError(&__r);
        }
    }

    /// <summary>
    /// Rejects this incoming connection attempt.
    /// </summary>
    public unsafe void Refuse()
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Incoming_refuse(Release());
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Responds with a retry packet.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This requires the client to retry with address validation.
    /// </para>
    /// <para>
    /// Errors if <c>remote_address_validated()</c> is true.
    /// </para>
    /// </remarks>
    public unsafe void Retry()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Incoming_retry(Release());
        IrohSys.CheckPanic();
        try
        {
            IrohSys.Take_awiroh_Result_awiroh_Unit_iroh_endpoint_RetryError_ptr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_awiroh_Unit_iroh_endpoint_RetryError_ptr(&__r);
        }
    }

    /// <summary>
    /// Ignores this incoming connection attempt, not sending any packet in response.
    /// </summary>
    public unsafe void Ignore()
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Incoming_ignore(Release());
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Returns the local address that received this incoming connection.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.LocalTransportAddr LocalAddr()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Incoming_local_addr(Ptr);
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
    /// Returns the remote address of this incoming connection.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.IncomingAddr RemoteAddr()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Incoming_remote_addr(Ptr);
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
    /// Whether the socket address that is initiating this connection has been validated.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This means that the sender of the initial packet has proved that they can receive traffic sent to <c>self.remote_addr()</c>.
    /// </para>
    /// </remarks>
    public unsafe bool RemoteAddrValidated()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Incoming_remote_addr_validated(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    public unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.Connection> Await(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.Connection>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_iroh_endpoint_Connection_ptr_iroh_endpoint_ConnectingError*)__r;
            return IrohSys.Take_awiroh_Result_iroh_endpoint_Connection_ptr_iroh_endpoint_ConnectingError(ref __v);
        }, cancellationToken);
        __op.Start(IrohSys.iroh_endpoint_Incoming_await(Release(), &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    public global::System.Runtime.CompilerServices.TaskAwaiter<global::AWIroh.Endpoint.Connection> GetAwaiter()
    {
        return Await().GetAwaiter();
    }
}

public sealed unsafe partial class RemoteEndpointIdError : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal RemoteEndpointIdError(IrohSys.iroh_endpoint_RemoteEndpointIdError* handle)
    {
        this.handle = (nint)handle;
    }

    ~RemoteEndpointIdError()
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
            IrohSys.iroh_endpoint_RemoteEndpointIdError_free((IrohSys.iroh_endpoint_RemoteEndpointIdError*)h);
    }

    internal IrohSys.iroh_endpoint_RemoteEndpointIdError* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(RemoteEndpointIdError));
            return (IrohSys.iroh_endpoint_RemoteEndpointIdError*)h;
        }
    }

    internal IrohSys.iroh_endpoint_RemoteEndpointIdError* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This RemoteEndpointIdError is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(RemoteEndpointIdError));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_RemoteEndpointIdError*)h;
    }

    internal static global::AWIroh.Endpoint.RemoteEndpointIdError Take(ref IrohSys.iroh_endpoint_RemoteEndpointIdError* p)
    {
        var r = new global::AWIroh.Endpoint.RemoteEndpointIdError(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.RemoteEndpointIdError Borrow(IrohSys.iroh_endpoint_RemoteEndpointIdError* p)
    {
        var r = new global::AWIroh.Endpoint.RemoteEndpointIdError(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Creates a new <see cref="AWIroh.Endpoint.RemoteEndpointIdError"/> error.
    /// </summary>
    public static unsafe global::AWIroh.Endpoint.RemoteEndpointIdError New()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_RemoteEndpointIdError_new();
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.RemoteEndpointIdError.Take(ref __r);
    }

    public static unsafe global::AWIroh.Endpoint.RemoteEndpointIdError From(global::AWIroh.Endpoint.RemoteEndpointIdError @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_RemoteEndpointIdError_from_0(@value.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.RemoteEndpointIdError.Take(ref __r);
    }

    public unsafe global::AWIroh.Endpoint.RemoteEndpointIdError Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_RemoteEndpointIdError_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.RemoteEndpointIdError.Take(ref __r);
    }

    public override unsafe string ToString()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_RemoteEndpointIdError_to_string(Ptr);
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
/// Error for attempting to retry an <see cref="AWIroh.Endpoint.Incoming"/> which already bears a token from a previous retry
/// </summary>
public sealed unsafe partial class RetryError : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal RetryError(IrohSys.iroh_endpoint_RetryError* handle)
    {
        this.handle = (nint)handle;
    }

    ~RetryError()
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
            IrohSys.iroh_endpoint_RetryError_free((IrohSys.iroh_endpoint_RetryError*)h);
    }

    internal IrohSys.iroh_endpoint_RetryError* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(RetryError));
            return (IrohSys.iroh_endpoint_RetryError*)h;
        }
    }

    internal IrohSys.iroh_endpoint_RetryError* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This RetryError is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(RetryError));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_RetryError*)h;
    }

    internal static global::AWIroh.Endpoint.RetryError Take(ref IrohSys.iroh_endpoint_RetryError* p)
    {
        var r = new global::AWIroh.Endpoint.RetryError(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.RetryError Borrow(IrohSys.iroh_endpoint_RetryError* p)
    {
        var r = new global::AWIroh.Endpoint.RetryError(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Get the <see cref="AWIroh.Endpoint.Incoming"/>
    /// </summary>
    public unsafe global::AWIroh.Endpoint.Incoming IntoIncoming()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_RetryError_into_incoming(Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Incoming.Take(ref __r);
    }

    public static unsafe global::AWIroh.Endpoint.RetryError From(global::AWIroh.Endpoint.RetryError @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_RetryError_from_0(@value.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.RetryError.Take(ref __r);
    }

    public override unsafe string ToString()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_RetryError_to_string(Ptr);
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
/// A weak handle to a <see cref="AWIroh.Endpoint.Connection"/>.
/// </summary>
/// <remarks>
/// <para>
/// A <see cref="AWIroh.Endpoint.WeakConnectionHandle"/> does not keep the connection alive: holding one will not prevent the connection from being closed when the last <see cref="AWIroh.Endpoint.Connection"/> handle is dropped.
/// </para>
/// <para>
/// Use <c>upgrade</c> to obtain a strong <see cref="AWIroh.Endpoint.Connection"/>, and <c>closed</c> to wait for the connection to be closed without keeping it alive.
/// </para>
/// </remarks>
public sealed unsafe partial class WeakConnectionHandle : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal WeakConnectionHandle(IrohSys.iroh_endpoint_WeakConnectionHandle* handle)
    {
        this.handle = (nint)handle;
    }

    ~WeakConnectionHandle()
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
            IrohSys.iroh_endpoint_WeakConnectionHandle_free((IrohSys.iroh_endpoint_WeakConnectionHandle*)h);
    }

    internal IrohSys.iroh_endpoint_WeakConnectionHandle* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(WeakConnectionHandle));
            return (IrohSys.iroh_endpoint_WeakConnectionHandle*)h;
        }
    }

    internal IrohSys.iroh_endpoint_WeakConnectionHandle* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This WeakConnectionHandle is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(WeakConnectionHandle));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_WeakConnectionHandle*)h;
    }

    internal static global::AWIroh.Endpoint.WeakConnectionHandle Take(ref IrohSys.iroh_endpoint_WeakConnectionHandle* p)
    {
        var r = new global::AWIroh.Endpoint.WeakConnectionHandle(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.WeakConnectionHandle Borrow(IrohSys.iroh_endpoint_WeakConnectionHandle* p)
    {
        var r = new global::AWIroh.Endpoint.WeakConnectionHandle(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Attempts to upgrade this weak handle to a strong <see cref="AWIroh.Endpoint.Connection"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Returns <c>None</c> if the connection has already been dropped.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Connection? Upgrade()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_WeakConnectionHandle_upgrade(Ptr);
        IrohSys.CheckPanic();
        return (__r == null ? null : global::AWIroh.Endpoint.Connection.Take(ref __r));
    }

    /// <summary>
    /// Returns a future that resolves once the connection has been closed.
    /// </summary>
    /// <remarks>
    /// <para>
    /// If no strong references to the <see cref="AWIroh.Endpoint.Connection"/> exist at the time this is called, the future resolves to <c>None</c>. If at least one strong reference still exists at the time of this call, the returned future is guaranteed to receive the close event with the close reason and final connection statistics, even if all strong references are dropped before the future is awaited.
    /// </para>
    /// <para>
    /// The future does not keep the connection alive.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.Closed?> Closed(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.Closed?>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Option_iroh_endpoint_Closed*)__r;
            return IrohSys.Take_awiroh_Option_iroh_endpoint_Closed(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_endpoint_WeakConnectionHandle_closed(Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    public unsafe global::AWIroh.Endpoint.WeakConnectionHandle Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_WeakConnectionHandle_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.WeakConnectionHandle.Take(ref __r);
    }
}

/// <summary>
/// Future produced by <c>Connection.AcceptBi</c>
/// </summary>
public sealed unsafe partial class AcceptBi : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal AcceptBi(IrohSys.iroh_endpoint_AcceptBi* handle)
    {
        this.handle = (nint)handle;
    }

    ~AcceptBi()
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
            IrohSys.iroh_endpoint_AcceptBi_free((IrohSys.iroh_endpoint_AcceptBi*)h);
    }

    internal IrohSys.iroh_endpoint_AcceptBi* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(AcceptBi));
            return (IrohSys.iroh_endpoint_AcceptBi*)h;
        }
    }

    internal IrohSys.iroh_endpoint_AcceptBi* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This AcceptBi is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(AcceptBi));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_AcceptBi*)h;
    }

    internal static global::AWIroh.Endpoint.AcceptBi Take(ref IrohSys.iroh_endpoint_AcceptBi* p)
    {
        var r = new global::AWIroh.Endpoint.AcceptBi(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.AcceptBi Borrow(IrohSys.iroh_endpoint_AcceptBi* p)
    {
        var r = new global::AWIroh.Endpoint.AcceptBi(p);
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
/// Future produced by <c>Connection.AcceptUni</c>
/// </summary>
public sealed unsafe partial class AcceptUni : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal AcceptUni(IrohSys.iroh_endpoint_AcceptUni* handle)
    {
        this.handle = (nint)handle;
    }

    ~AcceptUni()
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
            IrohSys.iroh_endpoint_AcceptUni_free((IrohSys.iroh_endpoint_AcceptUni*)h);
    }

    internal IrohSys.iroh_endpoint_AcceptUni* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(AcceptUni));
            return (IrohSys.iroh_endpoint_AcceptUni*)h;
        }
    }

    internal IrohSys.iroh_endpoint_AcceptUni* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This AcceptUni is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(AcceptUni));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_AcceptUni*)h;
    }

    internal static global::AWIroh.Endpoint.AcceptUni Take(ref IrohSys.iroh_endpoint_AcceptUni* p)
    {
        var r = new global::AWIroh.Endpoint.AcceptUni(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.AcceptUni Borrow(IrohSys.iroh_endpoint_AcceptUni* p)
    {
        var r = new global::AWIroh.Endpoint.AcceptUni(p);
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
/// Parameters for controlling the peer's acknowledgement frequency
/// </summary>
/// <remarks>
/// <para>
/// The parameters provided in this config will be sent to the peer at the beginning of the connection, so it can take them into account when sending acknowledgements (see each parameter's description for details on how it influences acknowledgement frequency).
/// </para>
/// <para>
/// noq's implementation follows the fourth draft of the <see href="https://datatracker.ietf.org/doc/html/draft-ietf-quic-ack-frequency-04">QUIC Acknowledgement Frequency extension</see>. The defaults produce behavior slightly different than the behavior without this extension, because they change the way reordered packets are handled (see <c>AckFrequencyConfig.ReorderingThreshold</c> for details).
/// </para>
/// </remarks>
public sealed unsafe partial class AckFrequencyConfig : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal AckFrequencyConfig(IrohSys.iroh_endpoint_AckFrequencyConfig* handle)
    {
        this.handle = (nint)handle;
    }

    ~AckFrequencyConfig()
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
            IrohSys.iroh_endpoint_AckFrequencyConfig_free((IrohSys.iroh_endpoint_AckFrequencyConfig*)h);
    }

    internal IrohSys.iroh_endpoint_AckFrequencyConfig* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(AckFrequencyConfig));
            return (IrohSys.iroh_endpoint_AckFrequencyConfig*)h;
        }
    }

    internal IrohSys.iroh_endpoint_AckFrequencyConfig* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This AckFrequencyConfig is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(AckFrequencyConfig));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_AckFrequencyConfig*)h;
    }

    internal static global::AWIroh.Endpoint.AckFrequencyConfig Take(ref IrohSys.iroh_endpoint_AckFrequencyConfig* p)
    {
        var r = new global::AWIroh.Endpoint.AckFrequencyConfig(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.AckFrequencyConfig Borrow(IrohSys.iroh_endpoint_AckFrequencyConfig* p)
    {
        var r = new global::AWIroh.Endpoint.AckFrequencyConfig(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// The ack-eliciting threshold we will request the peer to use
    /// </summary>
    /// <remarks>
    /// <para>
    /// This threshold represents the number of ack-eliciting packets an endpoint may receive without immediately sending an ACK.
    /// </para>
    /// <para>
    /// The remote peer should send at least one ACK frame when more than this number of ack-eliciting packets have been received. A value of 0 results in a receiver immediately acknowledging every ack-eliciting packet.
    /// </para>
    /// <para>
    /// Defaults to 1, which sends ACK frames for every other ack-eliciting packet.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.AckFrequencyConfig AckElicitingThreshold(global::AWIroh.Endpoint.VarInt @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_AckFrequencyConfig_ack_eliciting_threshold(Ptr, @value.inner);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.AckFrequencyConfig.Take(ref __r);
    }

    /// <summary>
    /// The <c>max_ack_delay</c> we will request the peer to use
    /// </summary>
    /// <remarks>
    /// <para>
    /// This parameter represents the maximum amount of time that an endpoint waits before sending an ACK when the ack-eliciting threshold hasn't been reached.
    /// </para>
    /// <para>
    /// The effective <c>max_ack_delay</c> will be clamped to be at least the peer's <c>min_ack_delay</c> transport parameter, and at most the greater of the current path RTT or 25ms.
    /// </para>
    /// <para>
    /// Defaults to <c>None</c>, in which case the peer's original <c>max_ack_delay</c> will be used, as obtained from its transport parameters.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.AckFrequencyConfig MaxAckDelay(global::System.TimeSpan? @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_AckFrequencyConfig_max_ack_delay(Ptr, IrohSys.ToSys_awiroh_Option_std_time_Duration(@value, __a));
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.AckFrequencyConfig.Take(ref __r);
    }

    /// <summary>
    /// The reordering threshold we will request the peer to use
    /// </summary>
    /// <remarks>
    /// <para>
    /// This threshold represents the amount of out-of-order packets that will trigger an endpoint to send an ACK, without waiting for <c>ack_eliciting_threshold</c> to be exceeded or for <c>max_ack_delay</c> to be elapsed.
    /// </para>
    /// <para>
    /// A value of 0 indicates out-of-order packets do not elicit an immediate ACK. A value of 1 immediately acknowledges any packets that are received out of order (this is also the behavior when the extension is disabled).
    /// </para>
    /// <para>
    /// It is recommended to set this value to <c>TransportConfig.PacketThreshold</c> minus one. Since the default value for <c>TransportConfig.PacketThreshold</c> is 3, this value defaults to 2.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.AckFrequencyConfig ReorderingThreshold(global::AWIroh.Endpoint.VarInt @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_AckFrequencyConfig_reordering_threshold(Ptr, @value.inner);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.AckFrequencyConfig.Take(ref __r);
    }

    public unsafe global::AWIroh.Endpoint.AckFrequencyConfig Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_AckFrequencyConfig_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.AckFrequencyConfig.Take(ref __r);
    }

    public static unsafe global::AWIroh.Endpoint.AckFrequencyConfig Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_AckFrequencyConfig_default();
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.AckFrequencyConfig.Take(ref __r);
    }
}

/// <summary>
/// Error indicating that a stream has not been opened or has already been finished or reset
/// </summary>
public sealed unsafe partial class ClosedStream : global::System.IDisposable, global::System.IEquatable<global::AWIroh.Endpoint.ClosedStream>
{
    private nint handle;
    private bool borrowed;

    internal ClosedStream(IrohSys.iroh_endpoint_ClosedStream* handle)
    {
        this.handle = (nint)handle;
    }

    ~ClosedStream()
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
            IrohSys.iroh_endpoint_ClosedStream_free((IrohSys.iroh_endpoint_ClosedStream*)h);
    }

    internal IrohSys.iroh_endpoint_ClosedStream* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(ClosedStream));
            return (IrohSys.iroh_endpoint_ClosedStream*)h;
        }
    }

    internal IrohSys.iroh_endpoint_ClosedStream* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This ClosedStream is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(ClosedStream));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_ClosedStream*)h;
    }

    internal static global::AWIroh.Endpoint.ClosedStream Take(ref IrohSys.iroh_endpoint_ClosedStream* p)
    {
        var r = new global::AWIroh.Endpoint.ClosedStream(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.ClosedStream Borrow(IrohSys.iroh_endpoint_ClosedStream* p)
    {
        var r = new global::AWIroh.Endpoint.ClosedStream(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    public static unsafe global::AWIroh.Endpoint.ClosedStream Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_ClosedStream_default();
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.ClosedStream.Take(ref __r);
    }

    public override unsafe string ToString()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_ClosedStream_to_string(Ptr);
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

    public unsafe global::AWIroh.Endpoint.ClosedStream Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_ClosedStream_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.ClosedStream.Take(ref __r);
    }

    public bool Equals(global::AWIroh.Endpoint.ClosedStream? other)
    {
        return other is not null && EqualsCore(other);
    }

    private unsafe bool EqualsCore(global::AWIroh.Endpoint.ClosedStream @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_ClosedStream_eq(Ptr, __a.Keep(@other).Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    public static unsafe global::AWIroh.Endpoint.ClosedStream From(global::AWIroh.Endpoint.ClosedStream @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_ClosedStream_from_0(@value.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.ClosedStream.Take(ref __r);
    }

    public override bool Equals(object? obj)
    {
        return obj is global::AWIroh.Endpoint.ClosedStream other && Equals(other);
    }

    public static bool operator ==(global::AWIroh.Endpoint.ClosedStream? left, global::AWIroh.Endpoint.ClosedStream? right)
    {
        return left is null ? right is null : right is not null && left.Equals(right);
    }

    public static bool operator !=(global::AWIroh.Endpoint.ClosedStream? left, global::AWIroh.Endpoint.ClosedStream? right)
    {
        return !(left == right);
    }

    public override int GetHashCode()
    {
        return 0;
    }
}

/// <summary>
/// Generic crypto errors
/// </summary>
public sealed unsafe partial class CryptoError : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal CryptoError(IrohSys.iroh_endpoint_CryptoError* handle)
    {
        this.handle = (nint)handle;
    }

    ~CryptoError()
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
            IrohSys.iroh_endpoint_CryptoError_free((IrohSys.iroh_endpoint_CryptoError*)h);
    }

    internal IrohSys.iroh_endpoint_CryptoError* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(CryptoError));
            return (IrohSys.iroh_endpoint_CryptoError*)h;
        }
    }

    internal IrohSys.iroh_endpoint_CryptoError* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This CryptoError is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(CryptoError));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_CryptoError*)h;
    }

    internal static global::AWIroh.Endpoint.CryptoError Take(ref IrohSys.iroh_endpoint_CryptoError* p)
    {
        var r = new global::AWIroh.Endpoint.CryptoError(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.CryptoError Borrow(IrohSys.iroh_endpoint_CryptoError* p)
    {
        var r = new global::AWIroh.Endpoint.CryptoError(p);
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
/// Error returned by <c>Session.ExportKeyingMaterial</c>.
/// </summary>
/// <remarks>
/// <para>
/// This error occurs if the requested output length is too large.
/// </para>
/// </remarks>
public sealed unsafe partial class ExportKeyingMaterialError : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal ExportKeyingMaterialError(IrohSys.iroh_endpoint_ExportKeyingMaterialError* handle)
    {
        this.handle = (nint)handle;
    }

    ~ExportKeyingMaterialError()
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
            IrohSys.iroh_endpoint_ExportKeyingMaterialError_free((IrohSys.iroh_endpoint_ExportKeyingMaterialError*)h);
    }

    internal IrohSys.iroh_endpoint_ExportKeyingMaterialError* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(ExportKeyingMaterialError));
            return (IrohSys.iroh_endpoint_ExportKeyingMaterialError*)h;
        }
    }

    internal IrohSys.iroh_endpoint_ExportKeyingMaterialError* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This ExportKeyingMaterialError is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(ExportKeyingMaterialError));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_ExportKeyingMaterialError*)h;
    }

    internal static global::AWIroh.Endpoint.ExportKeyingMaterialError Take(ref IrohSys.iroh_endpoint_ExportKeyingMaterialError* p)
    {
        var r = new global::AWIroh.Endpoint.ExportKeyingMaterialError(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.ExportKeyingMaterialError Borrow(IrohSys.iroh_endpoint_ExportKeyingMaterialError* p)
    {
        var r = new global::AWIroh.Endpoint.ExportKeyingMaterialError(p);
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
/// Iterator over ALPN protocol names from a TLS ClientHello
/// </summary>
/// <remarks>
/// <para>
/// Yields protocol names as <c>Bytes</c> slices. On the common fast path (single CRYPTO frame), the only allocation is the payload clone for decryption.
/// </para>
/// </remarks>
public sealed unsafe partial class IncomingAlpns : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal IncomingAlpns(IrohSys.iroh_endpoint_IncomingAlpns* handle)
    {
        this.handle = (nint)handle;
    }

    ~IncomingAlpns()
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
            IrohSys.iroh_endpoint_IncomingAlpns_free((IrohSys.iroh_endpoint_IncomingAlpns*)h);
    }

    internal IrohSys.iroh_endpoint_IncomingAlpns* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(IncomingAlpns));
            return (IrohSys.iroh_endpoint_IncomingAlpns*)h;
        }
    }

    internal IrohSys.iroh_endpoint_IncomingAlpns* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This IncomingAlpns is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(IncomingAlpns));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_IncomingAlpns*)h;
    }

    internal static global::AWIroh.Endpoint.IncomingAlpns Take(ref IrohSys.iroh_endpoint_IncomingAlpns* p)
    {
        var r = new global::AWIroh.Endpoint.IncomingAlpns(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.IncomingAlpns Borrow(IrohSys.iroh_endpoint_IncomingAlpns* p)
    {
        var r = new global::AWIroh.Endpoint.IncomingAlpns(p);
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
/// Parameters governing MTU discovery.
/// </summary>
/// <remarks>
/// <para>
/// <b>The why of MTU discovery</b>
/// </para>
/// <para>
/// By design, QUIC ensures during the handshake that the network path between the client and the server is able to transmit unfragmented UDP packets with a body of 1200 bytes. In other words, once the connection is established, we know that the network path's maximum transmission unit (MTU) is of at least 1200 bytes (plus IP and UDP headers). Because of this, a QUIC endpoint can split outgoing data in packets of 1200 bytes, with confidence that the network will be able to deliver them (if the endpoint were to send bigger packets, they could prove too big and end up being dropped).
/// </para>
/// <para>
/// There is, however, a significant overhead associated to sending a packet. If the same information can be sent in fewer packets, that results in higher throughput. The amount of packets that need to be sent is inversely proportional to the MTU: the higher the MTU, the bigger the packets that can be sent, and the fewer packets that are needed to transmit a given amount of bytes.
/// </para>
/// <para>
/// Most networks have an MTU higher than 1200. Through MTU discovery, endpoints can detect the path's MTU and, if it turns out to be higher, start sending bigger packets.
/// </para>
/// <para>
/// <b>MTU discovery internals</b>
/// </para>
/// <para>
/// noq implements MTU discovery through DPLPMTUD (Datagram Packetization Layer Path MTU Discovery), described in <see href="https://www.rfc-editor.org/rfc/rfc9000.html#section-14.3">section 14.3 of RFC 9000</see>. This method consists of sending QUIC packets padded to a particular size (called PMTU probes), and waiting to see if the remote peer responds with an ACK. If an ACK is received, that means the probe arrived at the remote peer, which in turn means that the network path's MTU is of at least the packet's size. If the probe is lost, it is sent another 2 times before concluding that the MTU is lower than the packet's size.
/// </para>
/// <para>
/// MTU discovery runs on a schedule (e.g. every 600 seconds) specified through <c>MtuDiscoveryConfig.Interval</c>. The first run happens right after the handshake, and subsequent discoveries are scheduled to run when the interval has elapsed, starting from the last time when MTU discovery completed.
/// </para>
/// <para>
/// Since the search space for MTUs is quite big (the smallest possible MTU is 1200, and the highest is 65527), noq performs a binary search to keep the number of probes as low as possible. The lower bound of the search is equal to <c>TransportConfig.InitialMtu</c> in the initial MTU discovery run, and is equal to the currently discovered MTU in subsequent runs. The upper bound is determined by the minimum of <c>MtuDiscoveryConfig.UpperBound</c> and the <c>max_udp_payload_size</c> transport parameter received from the peer during the handshake.
/// </para>
/// <para>
/// <b>Black hole detection</b>
/// </para>
/// <para>
/// If, at some point, the network path no longer accepts packets of the detected size, packet loss will eventually trigger black hole detection and reset the detected MTU to 1200. In that case, MTU discovery will be triggered after <c>MtuDiscoveryConfig.BlackHoleCooldown</c> (ignoring the timer that was set based on <c>MtuDiscoveryConfig.Interval</c>).
/// </para>
/// <para>
/// <b>Interaction between peers</b>
/// </para>
/// <para>
/// There is no guarantee that the MTU on the path between A and B is the same as the MTU of the path between B and A. Therefore, each peer in the connection needs to run MTU discovery independently in order to discover the path's MTU.
/// </para>
/// </remarks>
public sealed unsafe partial class MtuDiscoveryConfig : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal MtuDiscoveryConfig(IrohSys.iroh_endpoint_MtuDiscoveryConfig* handle)
    {
        this.handle = (nint)handle;
    }

    ~MtuDiscoveryConfig()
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
            IrohSys.iroh_endpoint_MtuDiscoveryConfig_free((IrohSys.iroh_endpoint_MtuDiscoveryConfig*)h);
    }

    internal IrohSys.iroh_endpoint_MtuDiscoveryConfig* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(MtuDiscoveryConfig));
            return (IrohSys.iroh_endpoint_MtuDiscoveryConfig*)h;
        }
    }

    internal IrohSys.iroh_endpoint_MtuDiscoveryConfig* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This MtuDiscoveryConfig is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(MtuDiscoveryConfig));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_MtuDiscoveryConfig*)h;
    }

    internal static global::AWIroh.Endpoint.MtuDiscoveryConfig Take(ref IrohSys.iroh_endpoint_MtuDiscoveryConfig* p)
    {
        var r = new global::AWIroh.Endpoint.MtuDiscoveryConfig(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.MtuDiscoveryConfig Borrow(IrohSys.iroh_endpoint_MtuDiscoveryConfig* p)
    {
        var r = new global::AWIroh.Endpoint.MtuDiscoveryConfig(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Specifies the time to wait after completing MTU discovery before starting a new MTU discovery run.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Defaults to 600 seconds, as recommended by <see href="https://www.rfc-editor.org/rfc/rfc8899">RFC 8899</see>.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.MtuDiscoveryConfig Interval(global::System.TimeSpan @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_MtuDiscoveryConfig_interval(Ptr, IrohSys.FromTimeSpan(@value));
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.MtuDiscoveryConfig.Take(ref __r);
    }

    /// <summary>
    /// Specifies the upper bound to the max UDP payload size that MTU discovery will search for.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Defaults to 1452, to stay within Ethernet's MTU when using IPv4 and IPv6. The highest allowed value is 65527, which corresponds to the maximum permitted UDP payload on IPv6.
    /// </para>
    /// <para>
    /// It is safe to use an arbitrarily high upper bound, regardless of the network path's MTU. The only drawback is that MTU discovery might take more time to finish.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.MtuDiscoveryConfig UpperBound(ushort @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_MtuDiscoveryConfig_upper_bound(Ptr, @value);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.MtuDiscoveryConfig.Take(ref __r);
    }

    /// <summary>
    /// Specifies the amount of time that MTU discovery should wait after a black hole was detected before running again. Defaults to one minute.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Black hole detection can be spuriously triggered in case of congestion, so it makes sense to try MTU discovery again after a short period of time.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.MtuDiscoveryConfig BlackHoleCooldown(global::System.TimeSpan @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_MtuDiscoveryConfig_black_hole_cooldown(Ptr, IrohSys.FromTimeSpan(@value));
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.MtuDiscoveryConfig.Take(ref __r);
    }

    /// <summary>
    /// Specifies the minimum MTU change to stop the MTU discovery phase. Defaults to 20.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.MtuDiscoveryConfig MinimumChange(ushort @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_MtuDiscoveryConfig_minimum_change(Ptr, @value);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.MtuDiscoveryConfig.Take(ref __r);
    }

    public unsafe global::AWIroh.Endpoint.MtuDiscoveryConfig Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_MtuDiscoveryConfig_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.MtuDiscoveryConfig.Take(ref __r);
    }

    public static unsafe global::AWIroh.Endpoint.MtuDiscoveryConfig Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_MtuDiscoveryConfig_default();
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.MtuDiscoveryConfig.Take(ref __r);
    }
}

/// <summary>
/// Future produced by <c>Connection.OpenBi</c>
/// </summary>
public sealed unsafe partial class OpenBi : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal OpenBi(IrohSys.iroh_endpoint_OpenBi* handle)
    {
        this.handle = (nint)handle;
    }

    ~OpenBi()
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
            IrohSys.iroh_endpoint_OpenBi_free((IrohSys.iroh_endpoint_OpenBi*)h);
    }

    internal IrohSys.iroh_endpoint_OpenBi* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(OpenBi));
            return (IrohSys.iroh_endpoint_OpenBi*)h;
        }
    }

    internal IrohSys.iroh_endpoint_OpenBi* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This OpenBi is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(OpenBi));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_OpenBi*)h;
    }

    internal static global::AWIroh.Endpoint.OpenBi Take(ref IrohSys.iroh_endpoint_OpenBi* p)
    {
        var r = new global::AWIroh.Endpoint.OpenBi(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.OpenBi Borrow(IrohSys.iroh_endpoint_OpenBi* p)
    {
        var r = new global::AWIroh.Endpoint.OpenBi(p);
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
/// Future produced by <c>Connection.OpenUni</c>
/// </summary>
public sealed unsafe partial class OpenUni : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal OpenUni(IrohSys.iroh_endpoint_OpenUni* handle)
    {
        this.handle = (nint)handle;
    }

    ~OpenUni()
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
            IrohSys.iroh_endpoint_OpenUni_free((IrohSys.iroh_endpoint_OpenUni*)h);
    }

    internal IrohSys.iroh_endpoint_OpenUni* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(OpenUni));
            return (IrohSys.iroh_endpoint_OpenUni*)h;
        }
    }

    internal IrohSys.iroh_endpoint_OpenUni* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This OpenUni is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(OpenUni));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_OpenUni*)h;
    }

    internal static global::AWIroh.Endpoint.OpenUni Take(ref IrohSys.iroh_endpoint_OpenUni* p)
    {
        var r = new global::AWIroh.Endpoint.OpenUni(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.OpenUni Borrow(IrohSys.iroh_endpoint_OpenUni* p)
    {
        var r = new global::AWIroh.Endpoint.OpenUni(p);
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
/// Parameters governing the core QUIC state machine
/// </summary>
/// <remarks>
/// <para>
/// Default values should be suitable for most internet applications. Applications protocols which forbid remotely-initiated streams should set <c>max_concurrent_bidi_streams</c> and <c>max_concurrent_uni_streams</c> to zero.
/// </para>
/// <para>
/// In some cases, performance or resource requirements can be improved by tuning these values to suit a particular application and/or network connection. In particular, data window sizes can be tuned for a particular expected round trip time, link capacity, and memory availability. Tuning for higher bandwidths and latencies increases worst-case memory consumption, but does not impair performance at lower bandwidths and latencies. The default configuration is tuned for a 100Mbps link with a 100ms round trip time.
/// </para>
/// <para>
/// Use the <see cref="AWIroh.Endpoint.QuicTransportConfigBuilder"/> to customize these tunable fields.
/// </para>
/// <para>
/// In iroh, the config has some specific default values that make iroh's holepunching work well with QUIC multipath. Adjusting those settings may cause suboptimal usage.
/// </para>
/// <para>
/// Look at the following methods for more details:
/// </para>
/// <list type="bullet">
/// <item><description><c>QuicTransportConfigBuilder.DefaultPathKeepAliveInterval</c></description></item>
/// <item><description><c>QuicTransportConfigBuilder.DefaultPathMaxIdleTimeout</c></description></item>
/// <item><description><c>QuicTransportConfigBuilder.MaxConcurrentMultipathPaths</c></description></item>
/// <item><description><c>QuicTransportConfigBuilder.MaxRemoteNatTraversalAddresses</c></description></item>
/// </list>
/// <para>
/// <b>Examples</b>
/// </para>
/// <code>
/// use std::time::Duration;
///
/// use iroh::endpoint::QuicTransportConfig;
///
/// let _cfg = QuicTransportConfig::builder()
///     .send_observed_address_reports(true)
///     .build();
/// </code>
/// </remarks>
public sealed unsafe partial class QuicTransportConfig : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal QuicTransportConfig(IrohSys.iroh_endpoint_QuicTransportConfig* handle)
    {
        this.handle = (nint)handle;
    }

    ~QuicTransportConfig()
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
            IrohSys.iroh_endpoint_QuicTransportConfig_free((IrohSys.iroh_endpoint_QuicTransportConfig*)h);
    }

    internal IrohSys.iroh_endpoint_QuicTransportConfig* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(QuicTransportConfig));
            return (IrohSys.iroh_endpoint_QuicTransportConfig*)h;
        }
    }

    internal IrohSys.iroh_endpoint_QuicTransportConfig* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This QuicTransportConfig is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(QuicTransportConfig));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_QuicTransportConfig*)h;
    }

    internal static global::AWIroh.Endpoint.QuicTransportConfig Take(ref IrohSys.iroh_endpoint_QuicTransportConfig* p)
    {
        var r = new global::AWIroh.Endpoint.QuicTransportConfig(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.QuicTransportConfig Borrow(IrohSys.iroh_endpoint_QuicTransportConfig* p)
    {
        var r = new global::AWIroh.Endpoint.QuicTransportConfig(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Returns a default <see cref="AWIroh.Endpoint.QuicTransportConfigBuilder"/> that allows customizing a <see cref="AWIroh.Endpoint.QuicTransportConfig"/>.
    /// </summary>
    public static unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder Builder()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfig_builder();
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    public unsafe global::AWIroh.Endpoint.QuicTransportConfig Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfig_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfig.Take(ref __r);
    }

    public static unsafe global::AWIroh.Endpoint.QuicTransportConfig Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfig_default();
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfig.Take(ref __r);
    }
}

/// <summary>
/// Builder for a <see cref="AWIroh.Endpoint.QuicTransportConfig"/>.
/// </summary>
public sealed unsafe partial class QuicTransportConfigBuilder : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal QuicTransportConfigBuilder(IrohSys.iroh_endpoint_QuicTransportConfigBuilder* handle)
    {
        this.handle = (nint)handle;
    }

    ~QuicTransportConfigBuilder()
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
            IrohSys.iroh_endpoint_QuicTransportConfigBuilder_free((IrohSys.iroh_endpoint_QuicTransportConfigBuilder*)h);
    }

    internal IrohSys.iroh_endpoint_QuicTransportConfigBuilder* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(QuicTransportConfigBuilder));
            return (IrohSys.iroh_endpoint_QuicTransportConfigBuilder*)h;
        }
    }

    internal IrohSys.iroh_endpoint_QuicTransportConfigBuilder* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This QuicTransportConfigBuilder is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(QuicTransportConfigBuilder));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_QuicTransportConfigBuilder*)h;
    }

    internal static global::AWIroh.Endpoint.QuicTransportConfigBuilder Take(ref IrohSys.iroh_endpoint_QuicTransportConfigBuilder* p)
    {
        var r = new global::AWIroh.Endpoint.QuicTransportConfigBuilder(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.QuicTransportConfigBuilder Borrow(IrohSys.iroh_endpoint_QuicTransportConfigBuilder* p)
    {
        var r = new global::AWIroh.Endpoint.QuicTransportConfigBuilder(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Builds a <see cref="AWIroh.Endpoint.QuicTransportConfig"/> from the builder.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfig Build()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_build(Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfig.Take(ref __r);
    }

    /// <summary>
    /// Maximum number of incoming bidirectional streams that may be open concurrently.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Must be nonzero for the peer to open any bidirectional streams.
    /// </para>
    /// <para>
    /// Worst-case memory use is directly proportional to <c>max_concurrent_bidi_streams * stream_receive_window</c>, with an upper bound proportional to <c>receive_window</c>.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder MaxConcurrentBidiStreams(global::AWIroh.Endpoint.VarInt @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_max_concurrent_bidi_streams(Release(), @value.inner);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Variant of <c>max_concurrent_bidi_streams</c> affecting unidirectional streams.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder MaxConcurrentUniStreams(global::AWIroh.Endpoint.VarInt @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_max_concurrent_uni_streams(Release(), @value.inner);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Maximum duration of inactivity to accept before timing out the connection.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The true idle timeout is the minimum of this and the peer's own max idle timeout. <c>None</c> represents an infinite timeout. Defaults to 30 seconds.
    /// </para>
    /// <para>
    /// **WARNING**: If a peer or its network path malfunctions or acts maliciously, an infinite idle timeout can result in permanently hung futures!
    /// </para>
    /// <code>
    /// let mut builder = QuicTransportConfig::builder()
    ///     // Set the idle timeout as `VarInt`-encoded milliseconds
    ///     .max_idle_timeout(Some(VarInt::from_u32(10_000).into()));
    ///
    /// // Set the idle timeout as a `Duration`
    /// builder = builder.max_idle_timeout(Some(Duration::from_secs(10).try_into()?));
    ///
    /// let _cfg = builder.build();
    ///
    /// </code>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder MaxIdleTimeout(global::AWIroh.Endpoint.IdleTimeout? @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_max_idle_timeout(Release(), IrohSys.ToSys_awiroh_Option_iroh_endpoint_IdleTimeout(@value, __a));
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Maximum number of bytes the peer may transmit without acknowledgement on any one stream before becoming blocked.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This should be set to at least the expected connection latency multiplied by the maximum desired throughput. Setting this smaller than <c>receive_window</c> helps ensure that a single stream doesn't monopolize receive buffers, which may otherwise occur if the application chooses not to read from a large stream for a time while still requiring data on other streams.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder StreamReceiveWindow(global::AWIroh.Endpoint.VarInt @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_stream_receive_window(Release(), @value.inner);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Maximum number of bytes the peer may transmit across all streams of a connection before becoming blocked.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This should be set to at least the expected connection latency multiplied by the maximum desired throughput. Larger values can be useful to allow maximum throughput within a stream while another is blocked.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder ReceiveWindow(global::AWIroh.Endpoint.VarInt @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_receive_window(Release(), @value.inner);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Maximum number of bytes to transmit to a peer without acknowledgment.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Provides an upper bound on memory when communicating with peers that issue large amounts of flow control credit. Endpoints that wish to handle large numbers of connections robustly should take care to set this low enough to guarantee memory exhaustion does not occur if every connection uses the entire window.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder SendWindow(ulong @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_send_window(Release(), @value);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Whether to implement fair queuing for send streams having the same priority.
    /// </summary>
    /// <remarks>
    /// <para>
    /// When enabled, connections schedule data from outgoing streams having the same priority in a round-robin fashion. When disabled, streams are scheduled in the order they are written to.
    /// </para>
    /// <para>
    /// Note that this only affects streams with the same priority. Higher priority streams always take precedence over lower priority streams.
    /// </para>
    /// <para>
    /// Disabling fairness can reduce fragmentation and protocol overhead for workloads that use many small streams.
    /// </para>
    /// </remarks>
    [global::System.Obsolete("Send fairness is now always enabled. Neither enabling nor disabling it has an effect.")]
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder SendFairness(bool @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_send_fairness(Release(), @value);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Maximum reordering in packet number space before FACK style loss detection considers a packet lost. Should not be less than 3, per RFC5681.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder PacketThreshold(uint @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_packet_threshold(Release(), @value);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Maximum reordering in time space before time based loss detection considers a packet lost, as a factor of RTT.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder TimeThreshold(float @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_time_threshold(Release(), @value);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// The RTT used before an RTT sample is taken.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder InitialRtt(global::System.TimeSpan @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_initial_rtt(Release(), IrohSys.FromTimeSpan(@value));
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// The initial value to be used as the maximum UDP payload size before running MTU discovery (see <c>QuicTransportConfigBuilder.MtuDiscoveryConfig</c>).
    /// </summary>
    /// <remarks>
    /// <para>
    /// Must be at least 1200, which is the default, and known to be safe for typical internet applications. Larger values are more efficient, but increase the risk of packet loss due to exceeding the network path's IP MTU. If the provided value is higher than what the network path actually supports, packet loss will eventually trigger black hole detection and bring it down to <c>QuicTransportConfigBuilder.MinMtu</c>.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder InitialMtu(ushort @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_initial_mtu(Release(), @value);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// The maximum UDP payload size guaranteed to be supported by the network.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Must be at least 1200, which is the default, and lower than or equal to <c>QuicTransportConfigBuilder.InitialMtu</c>.
    /// </para>
    /// <para>
    /// Real-world MTUs can vary according to ISP, VPN, and properties of intermediate network links outside of either endpoint's control. Extreme care should be used when raising this value outside of private networks where these factors are fully controlled. If the provided value is higher than what the network path actually supports, the result will be unpredictable and catastrophic packet loss, without a possibility of repair. Prefer <c>QuicTransportConfigBuilder.InitialMtu</c> together with <c>QuicTransportConfigBuilder.MtuDiscoveryConfig</c> to set a maximum UDP payload size that robustly adapts to the network.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder MinMtu(ushort @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_min_mtu(Release(), @value);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Specifies the MTU discovery config (see <see cref="AWIroh.Endpoint.MtuDiscoveryConfig"/> for details).
    /// </summary>
    /// <remarks>
    /// <para>
    /// Enabled by default.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder MtuDiscoveryConfig(global::AWIroh.Endpoint.MtuDiscoveryConfig? @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_mtu_discovery_config(Release(), (@value == null ? null : __a.Keep(@value).Ptr));
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Pad UDP datagrams carrying application data to current maximum UDP payload size.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Disabled by default. UDP datagrams containing loss probes are exempt from padding.
    /// </para>
    /// <para>
    /// Enabling this helps mitigate traffic analysis by network observers, but it increases bandwidth usage. Without this mitigation precise plain text size of application datagrams as well as the total size of stream write bursts can be inferred by observers under certain conditions. This analysis requires either an uncongested connection or application datagrams too large to be coalesced.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder PadToMtu(bool @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_pad_to_mtu(Release(), @value);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Specifies the ACK frequency config (see <see cref="AWIroh.Endpoint.AckFrequencyConfig"/> for details).
    /// </summary>
    /// <remarks>
    /// <para>
    /// The provided configuration will be ignored if the peer does not support the acknowledgement frequency QUIC extension.
    /// </para>
    /// <para>
    /// Defaults to <c>None</c>, which disables controlling the peer's acknowledgement frequency. Even if set to <c>None</c>, the local side still supports the acknowledgement frequency QUIC extension and may use it in other ways.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder AckFrequencyConfig(global::AWIroh.Endpoint.AckFrequencyConfig? @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_ack_frequency_config(Release(), (@value == null ? null : __a.Keep(@value).Ptr));
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Number of consecutive PTOs after which network is considered to be experiencing persistent congestion.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder PersistentCongestionThreshold(uint @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_persistent_congestion_threshold(Release(), @value);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Period of inactivity before sending a keep-alive packet.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Keep-alive packets prevent an inactive but otherwise healthy connection from timing out. They are important to keep NAT bindings alive and firewalls open.
    /// </para>
    /// <para>
    /// The default is 5s, please be careful when modifying this as it may affect connection stability. Must be set lower than the idle_timeout of both peers to be effective.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder KeepAliveInterval(global::System.TimeSpan @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_keep_alive_interval(Release(), IrohSys.FromTimeSpan(@value));
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Maximum quantity of out-of-order crypto layer data to buffer.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder CryptoBufferSize(nuint @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_crypto_buffer_size(Release(), @value);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Whether the implementation is permitted to set the spin bit on this connection.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This allows passive observers to easily judge the round trip time of a connection, which can be useful for network administration but sacrifices a small amount of privacy.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder AllowSpin(bool @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_allow_spin(Release(), @value);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Maximum number of incoming application datagram bytes to buffer, or None to disable incoming datagrams.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The peer is forbidden to send single datagrams larger than this size. If the aggregate size of all datagrams that have been received from the peer but not consumed by the application exceeds this value, old datagrams are dropped until it is no longer exceeded.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder DatagramReceiveBufferSize(nuint? @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_datagram_receive_buffer_size(Release(), IrohSys.ToSys_awiroh_Option_nuint(@value, __a));
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Maximum number of outgoing application datagram bytes to buffer.
    /// </summary>
    /// <remarks>
    /// <para>
    /// While datagrams are sent ASAP, it is possible for an application to generate data faster than the link, or even the underlying hardware, can transmit them. This limits the amount of memory that may be consumed in that case. When the send buffer is full and a new datagram is sent, older datagrams are dropped until sufficient space is available.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder DatagramSendBufferSize(nuint @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_datagram_send_buffer_size(Release(), @value);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// How to construct new <c>congestion::Controller</c>s.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Typically the refcounted configuration of a <c>congestion::Controller</c>, e.g. a <c>congestion::NewRenoConfig</c>.
    /// </para>
    /// <para>
    /// <b>Example</b>
    /// </para>
    /// <code>
    /// let config = QuicTransportConfig::builder()
    ///     .congestion_controller_factory(Arc::new(congestion::NewRenoConfig::default()))
    ///     .build();
    /// </code>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder CongestionControllerFactory(global::AWIroh.Endpoint.ControllerFactoryAdapter @factory)
    {
        using var __a = new IrohSys.Arena();
        var __a_factory = @factory.ToSys();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_congestion_controller_factory_ControllerFactoryAdapter(Release(), &__a_factory);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// How to construct new <c>congestion::Controller</c>s.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Typically the refcounted configuration of a <c>congestion::Controller</c>, e.g. a <c>congestion::NewRenoConfig</c>.
    /// </para>
    /// <para>
    /// <b>Example</b>
    /// </para>
    /// <code>
    /// let config = QuicTransportConfig::builder()
    ///     .congestion_controller_factory(Arc::new(congestion::NewRenoConfig::default()))
    ///     .build();
    /// </code>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder CongestionControllerFactory(global::AWIroh.Endpoint.CubicConfig @factory)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_congestion_controller_factory_CubicConfig(Release(), @factory.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// How to construct new <c>congestion::Controller</c>s.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Typically the refcounted configuration of a <c>congestion::Controller</c>, e.g. a <c>congestion::NewRenoConfig</c>.
    /// </para>
    /// <para>
    /// <b>Example</b>
    /// </para>
    /// <code>
    /// let config = QuicTransportConfig::builder()
    ///     .congestion_controller_factory(Arc::new(congestion::NewRenoConfig::default()))
    ///     .build();
    /// </code>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder CongestionControllerFactory(global::AWIroh.Endpoint.NewRenoConfig @factory)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_congestion_controller_factory_NewRenoConfig(Release(), @factory.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// How to construct new <c>congestion::Controller</c>s.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Typically the refcounted configuration of a <c>congestion::Controller</c>, e.g. a <c>congestion::NewRenoConfig</c>.
    /// </para>
    /// <para>
    /// <b>Example</b>
    /// </para>
    /// <code>
    /// let config = QuicTransportConfig::builder()
    ///     .congestion_controller_factory(Arc::new(congestion::NewRenoConfig::default()))
    ///     .build();
    /// </code>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder CongestionControllerFactory(global::AWIroh.Endpoint.Bbr3Config @factory)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_congestion_controller_factory_Bbr3Config(Release(), @factory.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Whether to use "Generic Segmentation Offload" to accelerate transmits, when supported by the environment.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Defaults to <c>true</c>.
    /// </para>
    /// <para>
    /// GSO dramatically reduces CPU consumption when sending large numbers of packets with the same headers, such as when transmitting bulk data on a connection. However, it is not supported by all network interface drivers or packet inspection tools. <c>noq-udp</c> will attempt to disable GSO automatically when unavailable, but this can lead to spurious packet loss at startup, temporarily degrading performance.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder EnableSegmentationOffload(bool @enabled)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_enable_segmentation_offload(Release(), @enabled);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Whether to send observed address reports to peers.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This will aid peers in inferring their reachable address, which in most NATd networks will not be easily available to them.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder SendObservedAddressReports(bool @enabled)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_send_observed_address_reports(Release(), @enabled);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Whether to receive observed address reports from other peers.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Peers with the address discovery extension enabled that are willing to provide observed address reports will do so if this transport parameter is set. In general, observed address reports cannot be trusted. This, however, can aid the current endpoint in inferring its reachable address, which in most NATd networks will not be easily available.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder ReceiveObservedAddressReports(bool @enabled)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_receive_observed_address_reports(Release(), @enabled);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Enables the Multipath Extension for QUIC.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Setting this to any nonzero value will enable the Multipath Extension for QUIC, <see href="https://datatracker.ietf.org/doc/draft-ietf-quic-multipath/"/>.
    /// </para>
    /// <para>
    /// The value provided specifies the number maximum number of paths this endpoint may open concurrently when multipath is negotiated. For any path to be opened, the remote must enable multipath as well.
    /// </para>
    /// <para>
    /// Note: this method will ignore values less than the recommended 13 and will log a warning.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder MaxConcurrentMultipathPaths(uint @max_concurrent)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_max_concurrent_multipath_paths(Release(), @max_concurrent);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Sets a default per-path maximum idle timeout.
    /// </summary>
    /// <remarks>
    /// <para>
    /// If the path is idle for this long the path will be abandoned. Bear in mind this will interact with the <c>QuicTransportConfigBuilder.MaxIdleTimeout</c>, if the last path is abandoned the entire connection will be closed.
    /// </para>
    /// <para>
    /// Note: values higher than <c>PATH_MAX_IDLE_TIMEOUT</c> (15 seconds) are clamped and a warning is logged.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder DefaultPathMaxIdleTimeout(global::System.TimeSpan @timeout)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_default_path_max_idle_timeout(Release(), IrohSys.FromTimeSpan(@timeout));
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Sets a default per-path keep alive interval.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Note that this does not interact with the connection-wide <c>QuicTransportConfigBuilder.KeepAliveInterval</c>.  This setting will keep this path active, <c>QuicTransportConfigBuilder.KeepAliveInterval</c> will keep the connection active, with no control over which path is used for this.
    /// </para>
    /// <para>
    /// Note: this method will ignore values higher than the recommended 5 seconds and will log a warning.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder DefaultPathKeepAliveInterval(global::System.TimeSpan @interval)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_default_path_keep_alive_interval(Release(), IrohSys.FromTimeSpan(@interval));
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Sets the maximum number of nat traversal addresses this endpoint allows the remote to advertise.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Setting this to any nonzero value will enable Iroh's holepunching, loosely based in the Nat Traversal Extension for QUIC, see <see href="https://www.ietf.org/archive/id/draft-seemann-quic-nat-traversal-02.html"/>
    /// </para>
    /// <para>
    /// This implementation expects the multipath extension to be enabled as well. If not yet enabled via <c>MaxConcurrentMultipathPaths</c>, a default value of 8 will be used.
    /// </para>
    /// <para>
    /// Note: this method will ignore values less than the recommended 8 and will log a warning.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder MaxRemoteNatTraversalAddresses(byte @max_addresses)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_max_remote_nat_traversal_addresses(Release(), @max_addresses);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }

    public unsafe global::AWIroh.Endpoint.QuicTransportConfigBuilder Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicTransportConfigBuilder_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.QuicTransportConfigBuilder.Take(ref __r);
    }
}

/// <summary>
/// Future produced by <c>Connection.ReadDatagram</c>
/// </summary>
public sealed unsafe partial class ReadDatagram : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal ReadDatagram(IrohSys.iroh_endpoint_ReadDatagram* handle)
    {
        this.handle = (nint)handle;
    }

    ~ReadDatagram()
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
            IrohSys.iroh_endpoint_ReadDatagram_free((IrohSys.iroh_endpoint_ReadDatagram*)h);
    }

    internal IrohSys.iroh_endpoint_ReadDatagram* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(ReadDatagram));
            return (IrohSys.iroh_endpoint_ReadDatagram*)h;
        }
    }

    internal IrohSys.iroh_endpoint_ReadDatagram* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This ReadDatagram is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(ReadDatagram));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_ReadDatagram*)h;
    }

    internal static global::AWIroh.Endpoint.ReadDatagram Take(ref IrohSys.iroh_endpoint_ReadDatagram* p)
    {
        var r = new global::AWIroh.Endpoint.ReadDatagram(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.ReadDatagram Borrow(IrohSys.iroh_endpoint_ReadDatagram* p)
    {
        var r = new global::AWIroh.Endpoint.ReadDatagram(p);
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
/// Future returned from <c>SendStream.Stopped</c>.
/// </summary>
public sealed unsafe partial class Stopped : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal Stopped(IrohSys.iroh_endpoint_Stopped* handle)
    {
        this.handle = (nint)handle;
    }

    ~Stopped()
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
            IrohSys.iroh_endpoint_Stopped_free((IrohSys.iroh_endpoint_Stopped*)h);
    }

    internal IrohSys.iroh_endpoint_Stopped* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(Stopped));
            return (IrohSys.iroh_endpoint_Stopped*)h;
        }
    }

    internal IrohSys.iroh_endpoint_Stopped* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This Stopped is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(Stopped));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_Stopped*)h;
    }

    internal static global::AWIroh.Endpoint.Stopped Take(ref IrohSys.iroh_endpoint_Stopped* p)
    {
        var r = new global::AWIroh.Endpoint.Stopped(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.Stopped Borrow(IrohSys.iroh_endpoint_Stopped* p)
    {
        var r = new global::AWIroh.Endpoint.Stopped(p);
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
/// Future produced by <c>Connection.ReadManyDatagrams</c>
/// </summary>
public sealed unsafe partial class ReadManyDatagrams : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal ReadManyDatagrams(IrohSys.iroh_endpoint_ReadManyDatagrams* handle)
    {
        this.handle = (nint)handle;
    }

    ~ReadManyDatagrams()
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
            IrohSys.iroh_endpoint_ReadManyDatagrams_free((IrohSys.iroh_endpoint_ReadManyDatagrams*)h);
    }

    internal IrohSys.iroh_endpoint_ReadManyDatagrams* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(ReadManyDatagrams));
            return (IrohSys.iroh_endpoint_ReadManyDatagrams*)h;
        }
    }

    internal IrohSys.iroh_endpoint_ReadManyDatagrams* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This ReadManyDatagrams is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(ReadManyDatagrams));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_ReadManyDatagrams*)h;
    }

    internal static global::AWIroh.Endpoint.ReadManyDatagrams Take(ref IrohSys.iroh_endpoint_ReadManyDatagrams* p)
    {
        var r = new global::AWIroh.Endpoint.ReadManyDatagrams(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.ReadManyDatagrams Borrow(IrohSys.iroh_endpoint_ReadManyDatagrams* p)
    {
        var r = new global::AWIroh.Endpoint.ReadManyDatagrams(p);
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
/// A stream that can only be used to receive data
/// </summary>
/// <remarks>
/// <para>
/// <c>stop(0)</c> is implicitly called on drop unless:
/// </para>
/// <list type="bullet">
/// <item><description>A variant of <see cref="AWIroh.Endpoint.ReadError"/> has been yielded by a read call</description></item>
/// <item><description><c>stop()</c> was called explicitly</description></item>
/// </list>
/// <para>
/// <b>Cancellation</b>
/// </para>
/// <para>
/// A <c>read</c> method is said to be *cancel-safe* when dropping its future before the future becomes ready cannot lead to loss of stream data. This is true of methods which succeed immediately when any progress is made, and is not true of methods which might need to perform multiple reads internally before succeeding. Each <c>read</c> method documents whether it is cancel-safe.
/// </para>
/// <para>
/// <b>Common issues</b>
/// </para>
/// <para>
/// <b>Data never received on a locally-opened stream</b>
/// </para>
/// <para>
/// Peers are not notified of streams until they or a later-numbered stream are used to send data. If a bidirectional stream is locally opened but never used to send, then the peer may never see it. Application protocols should always arrange for the endpoint which will first transmit on a stream to be the endpoint responsible for opening it.
/// </para>
/// <para>
/// <b>Data never received on a remotely-opened stream</b>
/// </para>
/// <para>
/// Verify that the stream you are receiving is the same one that the server is sending on, e.g. by logging the <c>id</c> of each. Streams are always accepted in the same order as they are created, i.e. ascending order by <see cref="AWIroh.Endpoint.StreamId"/>. For example, even if a sender first transmits on bidirectional stream 1, the first stream yielded by <c>Connection::accept_bi</c> on the receiver will be bidirectional stream 0.
/// </para>
/// </remarks>
public sealed unsafe partial class RecvStream : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal RecvStream(IrohSys.iroh_endpoint_RecvStream* handle)
    {
        this.handle = (nint)handle;
    }

    ~RecvStream()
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
            IrohSys.iroh_endpoint_RecvStream_free((IrohSys.iroh_endpoint_RecvStream*)h);
    }

    internal IrohSys.iroh_endpoint_RecvStream* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(RecvStream));
            return (IrohSys.iroh_endpoint_RecvStream*)h;
        }
    }

    internal IrohSys.iroh_endpoint_RecvStream* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This RecvStream is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(RecvStream));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_RecvStream*)h;
    }

    internal static global::AWIroh.Endpoint.RecvStream Take(ref IrohSys.iroh_endpoint_RecvStream* p)
    {
        var r = new global::AWIroh.Endpoint.RecvStream(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.RecvStream Borrow(IrohSys.iroh_endpoint_RecvStream* p)
    {
        var r = new global::AWIroh.Endpoint.RecvStream(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Read data contiguously from the stream.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Yields the number of bytes read into <c>buf</c> on success, or <c>None</c> if the stream was finished.
    /// </para>
    /// <para>
    /// This operation is cancel-safe.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task<nuint?> Read(global::System.Memory<byte> @buf, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<nuint?>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Option_nuint_iroh_endpoint_ReadError*)__r;
            return IrohSys.Take_awiroh_Result_awiroh_Option_nuint_iroh_endpoint_ReadError(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        byte* __a_buf = __op.Pin(@buf);
        __op.Start(IrohSys.iroh_endpoint_RecvStream_read(Ptr, __a_buf, (nuint)@buf.Length, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Read an exact number of bytes contiguously from the stream.
    /// </summary>
    /// <remarks>
    /// <para>
    /// See <c>read()</c> for details. This operation is *not* cancel-safe.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task ReadExact(global::System.Memory<byte> @buf, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<object?>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Unit_iroh_endpoint_ReadExactError*)__r;
            IrohSys.Take_awiroh_Result_awiroh_Unit_iroh_endpoint_ReadExactError(ref __v);
            return null;
        }, cancellationToken);
        __op.Keep(this);
        byte* __a_buf = __op.Pin(@buf);
        __op.Start(IrohSys.iroh_endpoint_RecvStream_read_exact(Ptr, __a_buf, (nuint)@buf.Length, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Reads the next segment of data as zero-copy <c>Bytes</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Yields <c>None</c> if the stream was finished. Otherwise, yields the next segment of data. The chunk's offset will be immediately after the last data yielded by <c>RecvStream.Read</c> or <c>RecvStream.ReadChunk</c>; use <c>bytes_read()</c> to query that offset explicitly.
    /// </para>
    /// <para>
    /// For unordered reads, convert the stream into an unordered stream using <c>IntoUnordered</c>.
    /// </para>
    /// <para>
    /// Slightly more efficient than <c>RecvStream.Read</c> due to not copying. Chunk boundaries do not correspond to peer writes, and hence cannot be used as framing.
    /// </para>
    /// <para>
    /// This operation is cancel-safe.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task<byte[]?> ReadChunk(nuint @max_length, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<byte[]?>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Option_awiroh_Vec_byte_iroh_endpoint_ReadError*)__r;
            return IrohSys.Take_awiroh_Result_awiroh_Option_awiroh_Vec_byte_iroh_endpoint_ReadError(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_endpoint_RecvStream_read_chunk(Ptr, @max_length, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Convenience method to read all remaining data into a buffer
    /// </summary>
    /// <remarks>
    /// <para>
    /// Fails with <c>ReadToEndError::TooLong</c> on reading more than <c>size_limit</c> bytes, discarding all data read. Uses unordered reads to be more efficient than using <c>AsyncRead</c> would allow. <c>size_limit</c> should be set to limit worst-case memory use.
    /// </para>
    /// <para>
    /// This operation is *not* cancel-safe. If cancelled after it has begun reading, further read operations on the stream return <c>ReadError.ClosedStream</c>.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task<byte[]> ReadToEnd(nuint @size_limit, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<byte[]>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Vec_byte_iroh_endpoint_ReadToEndError*)__r;
            return IrohSys.Take_awiroh_Result_awiroh_Vec_byte_iroh_endpoint_ReadToEndError(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_endpoint_RecvStream_read_to_end(Ptr, @size_limit, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Stop accepting data
    /// </summary>
    /// <remarks>
    /// <para>
    /// Discards unread data and notifies the peer to stop transmitting. Once stopped, further attempts to operate on a stream will yield <c>ClosedStream</c> errors.
    /// </para>
    /// </remarks>
    public unsafe void Stop(global::AWIroh.Endpoint.VarInt @error_code)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_RecvStream_stop(Ptr, @error_code.inner);
        IrohSys.CheckPanic();
        try
        {
            IrohSys.Take_awiroh_Result_awiroh_Unit_iroh_endpoint_ClosedStream_ptr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_awiroh_Unit_iroh_endpoint_ClosedStream_ptr(&__r);
        }
    }

    /// <summary>
    /// Check if this stream predates completion of the handshake on an incoming connection.
    /// </summary>
    /// <remarks>
    /// <para>
    /// True only if the stream was accepted before the handshake completed, which is only possible if you successfully called <c>Connecting::into_0rtt</c> and the client chose to send 0-RTT data.
    /// </para>
    /// <para>
    /// Under those conditions, depending on cryptographic layer configuration, 0-RTT application data may be a replay attack. To guard against this, applications should not execute non-idempotent operations until <c>Connection::authenticated</c> succeeds.
    /// </para>
    /// </remarks>
    public unsafe bool Is0rtt()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_RecvStream_is_0rtt(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Get the identity of this stream
    /// </summary>
    public unsafe global::AWIroh.Endpoint.StreamId Id()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_RecvStream_id(Ptr);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.StreamId(__r);
    }

    /// <summary>
    /// Returns the number of bytes read from this stream.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is the offset of the next byte to be read, i.e. the length of the contiguous prefix of the stream consumed by the application.
    /// </para>
    /// </remarks>
    public unsafe ulong BytesRead()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_RecvStream_bytes_read(Ptr);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_ulong_iroh_endpoint_ClosedStream_ptr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_ulong_iroh_endpoint_ClosedStream_ptr(&__r);
        }
    }

    /// <summary>
    /// Completes when the stream has been reset by the peer or otherwise closed
    /// </summary>
    /// <remarks>
    /// <para>
    /// Yields <c>Some</c> with the reset error code when the stream is reset by the peer. Yields <c>None</c> when the stream was previously <c>stop()</c>ed, or when the stream was <c>finish()</c>ed by the peer and all data has been received, after which it is no longer meaningful for the stream to be reset.
    /// </para>
    /// <para>
    /// This operation is cancel-safe.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.VarInt?> ReceivedReset(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.VarInt?>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Option_iroh_endpoint_VarInt_iroh_endpoint_ResetError*)__r;
            return IrohSys.Take_awiroh_Result_awiroh_Option_iroh_endpoint_VarInt_iroh_endpoint_ResetError(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_endpoint_RecvStream_received_reset(Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Converts this stream into an unordered stream.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.UnorderedRecvStream IntoUnordered()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_RecvStream_into_unordered(Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.UnorderedRecvStream.Take(ref __r);
    }
}

/// <summary>
/// RTT estimation for a particular network path
/// </summary>
public sealed unsafe partial class RttEstimator : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal RttEstimator(IrohSys.iroh_endpoint_RttEstimator* handle)
    {
        this.handle = (nint)handle;
    }

    ~RttEstimator()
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
            IrohSys.iroh_endpoint_RttEstimator_free((IrohSys.iroh_endpoint_RttEstimator*)h);
    }

    internal IrohSys.iroh_endpoint_RttEstimator* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(RttEstimator));
            return (IrohSys.iroh_endpoint_RttEstimator*)h;
        }
    }

    internal IrohSys.iroh_endpoint_RttEstimator* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This RttEstimator is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(RttEstimator));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_RttEstimator*)h;
    }

    internal static global::AWIroh.Endpoint.RttEstimator Take(ref IrohSys.iroh_endpoint_RttEstimator* p)
    {
        var r = new global::AWIroh.Endpoint.RttEstimator(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.RttEstimator Borrow(IrohSys.iroh_endpoint_RttEstimator* p)
    {
        var r = new global::AWIroh.Endpoint.RttEstimator(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// The current best RTT estimation.
    /// </summary>
    public unsafe global::System.TimeSpan Get()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_RttEstimator_get(Ptr);
        IrohSys.CheckPanic();
        return IrohSys.ToTimeSpan(__r);
    }

    /// <summary>
    /// Conservative estimate of RTT
    /// </summary>
    /// <remarks>
    /// <para>
    /// Takes the maximum of smoothed and latest RTT, as recommended in 6.1.2 of the recovery spec (draft 29).
    /// </para>
    /// </remarks>
    public unsafe global::System.TimeSpan Conservative()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_RttEstimator_conservative(Ptr);
        IrohSys.CheckPanic();
        return IrohSys.ToTimeSpan(__r);
    }

    /// <summary>
    /// Minimum RTT registered so far for this estimator.
    /// </summary>
    public unsafe global::System.TimeSpan Min()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_RttEstimator_min(Ptr);
        IrohSys.CheckPanic();
        return IrohSys.ToTimeSpan(__r);
    }

    public unsafe global::AWIroh.Endpoint.RttEstimator Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_RttEstimator_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.RttEstimator.Take(ref __r);
    }
}

/// <summary>
/// Future produced by <c>Connection.SendDatagramWait</c>
/// </summary>
public sealed unsafe partial class SendDatagram : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal SendDatagram(IrohSys.iroh_endpoint_SendDatagram* handle)
    {
        this.handle = (nint)handle;
    }

    ~SendDatagram()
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
            IrohSys.iroh_endpoint_SendDatagram_free((IrohSys.iroh_endpoint_SendDatagram*)h);
    }

    internal IrohSys.iroh_endpoint_SendDatagram* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(SendDatagram));
            return (IrohSys.iroh_endpoint_SendDatagram*)h;
        }
    }

    internal IrohSys.iroh_endpoint_SendDatagram* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This SendDatagram is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(SendDatagram));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_SendDatagram*)h;
    }

    internal static global::AWIroh.Endpoint.SendDatagram Take(ref IrohSys.iroh_endpoint_SendDatagram* p)
    {
        var r = new global::AWIroh.Endpoint.SendDatagram(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.SendDatagram Borrow(IrohSys.iroh_endpoint_SendDatagram* p)
    {
        var r = new global::AWIroh.Endpoint.SendDatagram(p);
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
/// A stream that can only be used to send data
/// </summary>
/// <remarks>
/// <para>
/// If dropped, streams that haven't been explicitly <c>reset()</c> will be implicitly <c>finish()</c>ed, continuing to (re)transmit previously written data until it has been fully acknowledged or the connection is closed.
/// </para>
/// <para>
/// <b>Cancellation</b>
/// </para>
/// <para>
/// A <c>write</c> method is said to be *cancel-safe* when dropping its future before the future becomes ready will always result in no data being written to the stream. This is true of methods which succeed immediately when any progress is made, and is not true of methods which might need to perform multiple writes internally before succeeding. Each <c>write</c> method documents whether it is cancel-safe.
/// </para>
/// </remarks>
public sealed unsafe partial class SendStream : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal SendStream(IrohSys.iroh_endpoint_SendStream* handle)
    {
        this.handle = (nint)handle;
    }

    ~SendStream()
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
            IrohSys.iroh_endpoint_SendStream_free((IrohSys.iroh_endpoint_SendStream*)h);
    }

    internal IrohSys.iroh_endpoint_SendStream* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(SendStream));
            return (IrohSys.iroh_endpoint_SendStream*)h;
        }
    }

    internal IrohSys.iroh_endpoint_SendStream* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This SendStream is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(SendStream));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_SendStream*)h;
    }

    internal static global::AWIroh.Endpoint.SendStream Take(ref IrohSys.iroh_endpoint_SendStream* p)
    {
        var r = new global::AWIroh.Endpoint.SendStream(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.SendStream Borrow(IrohSys.iroh_endpoint_SendStream* p)
    {
        var r = new global::AWIroh.Endpoint.SendStream(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Write a buffer into this stream, returning how many bytes were written
    /// </summary>
    /// <remarks>
    /// <para>
    /// Unless this method errors, it waits until some amount of <c>buf</c> can be written into this stream, and then writes as much as it can without waiting again. Due to congestion and flow control, this may be shorter than <c>buf.len()</c>. On success this yields the length of the prefix that was written.
    /// </para>
    /// <para>
    /// <b>Cancel safety</b>
    /// </para>
    /// <para>
    /// This method is cancellation safe. If this does not resolve, no bytes were written.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task<nuint> Write(global::System.ReadOnlyMemory<byte> @buf, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<nuint>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_nuint_iroh_endpoint_WriteError*)__r;
            return IrohSys.Take_awiroh_Result_nuint_iroh_endpoint_WriteError(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        byte* __a_buf = __op.Pin(@buf);
        __op.Start(IrohSys.iroh_endpoint_SendStream_write(Ptr, __a_buf, (nuint)@buf.Length, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Write a buffer into this stream in its entirety
    /// </summary>
    /// <remarks>
    /// <para>
    /// This method repeatedly calls <c>write</c> until all bytes are written, or an error occurs.
    /// </para>
    /// <para>
    /// <b>Cancel safety</b>
    /// </para>
    /// <para>
    /// This method is *not* cancellation safe. Even if this does not resolve, some prefix of <c>buf</c> may have been written when previously polled.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task WriteAll(global::System.ReadOnlyMemory<byte> @buf, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<object?>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Unit_iroh_endpoint_WriteError*)__r;
            IrohSys.Take_awiroh_Result_awiroh_Unit_iroh_endpoint_WriteError(ref __v);
            return null;
        }, cancellationToken);
        __op.Keep(this);
        byte* __a_buf = __op.Pin(@buf);
        __op.Start(IrohSys.iroh_endpoint_SendStream_write_all(Ptr, __a_buf, (nuint)@buf.Length, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Writes a single <c>Bytes</c> into this stream in its entirety.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Bytes to write are provided to this method as a single cheaply cloneable chunk. This method repeatedly calls <c>write_many_chunks</c> until all bytes are written, or an error occurs.
    /// </para>
    /// <para>
    /// <b>Cancel safety</b>
    /// </para>
    /// <para>
    /// This method is *not* cancellation safe. Even if this does not resolve, some bytes may have been written when previously polled.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task WriteChunk(byte[] @buf, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<object?>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Unit_iroh_endpoint_WriteError*)__r;
            IrohSys.Take_awiroh_Result_awiroh_Unit_iroh_endpoint_WriteError(ref __v);
            return null;
        }, cancellationToken);
        __op.Keep(this);
        var __a_buf = IrohSys.ToSys_awiroh_Vec_byte(@buf, __a);
        __op.Start(IrohSys.iroh_endpoint_SendStream_write_chunk(Ptr, &__a_buf, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Notify the peer that no more data will ever be written to this stream
    /// </summary>
    /// <remarks>
    /// <para>
    /// It is an error to write to a <see cref="AWIroh.Endpoint.SendStream"/> after <c>finish()</c>ing it. <c>reset()</c> may still be called after <c>finish</c> to abandon transmission of any stream data that might still be buffered.
    /// </para>
    /// <para>
    /// To wait for the peer to receive all buffered stream data, see <c>stopped()</c>.
    /// </para>
    /// <para>
    /// May fail if <c>finish()</c> or <c>reset()</c> was previously called. This error is harmless and serves only to indicate that the caller may have incorrect assumptions about the stream's state.
    /// </para>
    /// </remarks>
    public unsafe void Finish()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_SendStream_finish(Ptr);
        IrohSys.CheckPanic();
        try
        {
            IrohSys.Take_awiroh_Result_awiroh_Unit_iroh_endpoint_ClosedStream_ptr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_awiroh_Unit_iroh_endpoint_ClosedStream_ptr(&__r);
        }
    }

    /// <summary>
    /// Close the send stream immediately.
    /// </summary>
    /// <remarks>
    /// <para>
    /// No new data can be written after calling this method. Locally buffered data is dropped, and previously transmitted data will no longer be retransmitted if lost. If an attempt has already been made to finish the stream, the peer may still receive all written data.
    /// </para>
    /// <para>
    /// May fail if <c>finish()</c> or <c>reset()</c> was previously called. This error is harmless and serves only to indicate that the caller may have incorrect assumptions about the stream's state.
    /// </para>
    /// </remarks>
    public unsafe void Reset(global::AWIroh.Endpoint.VarInt @error_code)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_SendStream_reset(Ptr, @error_code.inner);
        IrohSys.CheckPanic();
        try
        {
            IrohSys.Take_awiroh_Result_awiroh_Unit_iroh_endpoint_ClosedStream_ptr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_awiroh_Unit_iroh_endpoint_ClosedStream_ptr(&__r);
        }
    }

    /// <summary>
    /// Set the priority of the send stream
    /// </summary>
    /// <remarks>
    /// <para>
    /// Every send stream has an initial priority of 0. Locally buffered data from streams with higher priority will be transmitted before data from streams with lower priority. Changing the priority of a stream with pending data may only take effect after that data has been transmitted. Using many different priority levels per connection may have a negative impact on performance.
    /// </para>
    /// </remarks>
    public unsafe void SetPriority(int @priority)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_SendStream_set_priority(Ptr, @priority);
        IrohSys.CheckPanic();
        try
        {
            IrohSys.Take_awiroh_Result_awiroh_Unit_iroh_endpoint_ClosedStream_ptr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_awiroh_Unit_iroh_endpoint_ClosedStream_ptr(&__r);
        }
    }

    /// <summary>
    /// Get the priority of the send stream
    /// </summary>
    public unsafe int Priority()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_SendStream_priority(Ptr);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_int_iroh_endpoint_ClosedStream_ptr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_int_iroh_endpoint_ClosedStream_ptr(&__r);
        }
    }

    /// <summary>
    /// Sets the send stream's incremental flag (see <see href="https://www.rfc-editor.org/rfc/rfc9218.html#section-4.2">RFC 9218 §4.2</see>).
    /// </summary>
    /// <remarks>
    /// <para>
    /// Incremental streams with the same priority are fairly multiplexed in a round-robin manner, while non-incremental streams are scheduled without interleaving. Non-incremental streams are sent before incremental ones when the priority is tied. Among non-incremental streams, lower stream IDs are favored. The default incremental value (<c>true</c>) can be changed with <c>TransportConfig::send_fairness</c>. Changing the incrementality of a stream with pending data may only take effect after that data has been transmitted.
    /// </para>
    /// </remarks>
    public unsafe void SetIncremental(bool @incremental)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_SendStream_set_incremental(Ptr, @incremental);
        IrohSys.CheckPanic();
        try
        {
            IrohSys.Take_awiroh_Result_awiroh_Unit_iroh_endpoint_ClosedStream_ptr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_awiroh_Unit_iroh_endpoint_ClosedStream_ptr(&__r);
        }
    }

    /// <summary>
    /// Returns whether the send stream is incremental.
    /// </summary>
    /// <remarks>
    /// <para>
    /// See <c>set_incremental</c> for how this flag affects stream scheduling.
    /// </para>
    /// </remarks>
    public unsafe bool Incremental()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_SendStream_incremental(Ptr);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_bool_iroh_endpoint_ClosedStream_ptr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_bool_iroh_endpoint_ClosedStream_ptr(&__r);
        }
    }

    /// <summary>
    /// Completes when the peer stops the stream or reads the stream to completion
    /// </summary>
    /// <remarks>
    /// <para>
    /// Yields <c>Some</c> with the stop error code if the peer stops the stream. Yields <c>None</c> if the local side <c>finish()</c>es the stream and then the peer acknowledges receipt of all stream data (although not necessarily the processing of it), after which the peer closing the stream is no longer meaningful.
    /// </para>
    /// <para>
    /// For a variety of reasons, the peer may not send acknowledgements immediately upon receiving data. As such, relying on <c>stopped</c> to know when the peer has read a stream to completion may introduce more latency than using an application-level response of some sort.
    /// </para>
    /// <para>
    /// Clients may wish to await this after finishing a unidirectional 0-RTT stream to reliably determine whether the stream was rejected.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.VarInt?> Stopped(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.VarInt?>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Option_iroh_endpoint_VarInt_iroh_endpoint_StoppedError*)__r;
            return IrohSys.Take_awiroh_Result_awiroh_Option_iroh_endpoint_VarInt_iroh_endpoint_StoppedError(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_endpoint_SendStream_stopped(Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Get the identity of this stream
    /// </summary>
    public unsafe global::AWIroh.Endpoint.StreamId Id()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_SendStream_id(Ptr);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.StreamId(__r);
    }

    public unsafe global::AWIroh.Endpoint.SendStream Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_SendStream_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.SendStream.Take(ref __r);
    }
}

/// <summary>
/// Parameters governing incoming connections
/// </summary>
/// <remarks>
/// <para>
/// Default values should be suitable for most internet applications.
/// </para>
/// <para>
/// Use a <see cref="AWIroh.Endpoint.ServerConfigBuilder"/> to adjust the default values.
/// </para>
/// <para>
/// To create a <see cref="AWIroh.Endpoint.ServerConfig"/> compatible with your <see cref="AWIroh.Endpoint.Endpoint"/> identity, use the <c>Endpoint::create_server_config_builder</c> method.
/// </para>
/// </remarks>
public sealed unsafe partial class ServerConfig : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal ServerConfig(IrohSys.iroh_endpoint_ServerConfig* handle)
    {
        this.handle = (nint)handle;
    }

    ~ServerConfig()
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
            IrohSys.iroh_endpoint_ServerConfig_free((IrohSys.iroh_endpoint_ServerConfig*)h);
    }

    internal IrohSys.iroh_endpoint_ServerConfig* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(ServerConfig));
            return (IrohSys.iroh_endpoint_ServerConfig*)h;
        }
    }

    internal IrohSys.iroh_endpoint_ServerConfig* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This ServerConfig is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(ServerConfig));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_ServerConfig*)h;
    }

    internal static global::AWIroh.Endpoint.ServerConfig Take(ref IrohSys.iroh_endpoint_ServerConfig* p)
    {
        var r = new global::AWIroh.Endpoint.ServerConfig(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.ServerConfig Borrow(IrohSys.iroh_endpoint_ServerConfig* p)
    {
        var r = new global::AWIroh.Endpoint.ServerConfig(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    public unsafe global::AWIroh.Endpoint.ServerConfig Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_ServerConfig_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.ServerConfig.Take(ref __r);
    }
}

/// <summary>
/// A builder for a <see cref="AWIroh.Endpoint.ServerConfig"/>.
/// </summary>
public sealed unsafe partial class ServerConfigBuilder : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal ServerConfigBuilder(IrohSys.iroh_endpoint_ServerConfigBuilder* handle)
    {
        this.handle = (nint)handle;
    }

    ~ServerConfigBuilder()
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
            IrohSys.iroh_endpoint_ServerConfigBuilder_free((IrohSys.iroh_endpoint_ServerConfigBuilder*)h);
    }

    internal IrohSys.iroh_endpoint_ServerConfigBuilder* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(ServerConfigBuilder));
            return (IrohSys.iroh_endpoint_ServerConfigBuilder*)h;
        }
    }

    internal IrohSys.iroh_endpoint_ServerConfigBuilder* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This ServerConfigBuilder is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(ServerConfigBuilder));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_ServerConfigBuilder*)h;
    }

    internal static global::AWIroh.Endpoint.ServerConfigBuilder Take(ref IrohSys.iroh_endpoint_ServerConfigBuilder* p)
    {
        var r = new global::AWIroh.Endpoint.ServerConfigBuilder(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.ServerConfigBuilder Borrow(IrohSys.iroh_endpoint_ServerConfigBuilder* p)
    {
        var r = new global::AWIroh.Endpoint.ServerConfigBuilder(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Build a <see cref="AWIroh.Endpoint.ServerConfig"/> from a <see cref="AWIroh.Endpoint.ServerConfigBuilder"/>.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.ServerConfig Build()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_ServerConfigBuilder_build(Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.ServerConfig.Take(ref __r);
    }

    /// <summary>
    /// Sets a custom <see cref="AWIroh.Endpoint.QuicTransportConfig"/>.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.ServerConfigBuilder SetTransportConfig(global::AWIroh.Endpoint.QuicTransportConfig @transport)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_ServerConfigBuilder_set_transport_config(Release(), @transport.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.ServerConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Sets a custom <see cref="AWIroh.Endpoint.ValidationTokenConfig"/>.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.ServerConfigBuilder SetValidationTokenConfig(global::AWIroh.Endpoint.ValidationTokenConfig @validation_token)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_ServerConfigBuilder_set_validation_token_config(Release(), @validation_token.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.ServerConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Duration after a retry token was issued for which it's considered valid
    /// </summary>
    /// <remarks>
    /// <para>
    /// Defaults to 15 seconds.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.ServerConfigBuilder SetRetryTokenLifetime(global::System.TimeSpan @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_ServerConfigBuilder_set_retry_token_lifetime(Release(), IrohSys.FromTimeSpan(@value));
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.ServerConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Maximum number of <see cref="AWIroh.Endpoint.Incoming"/> to allow to exist at a time.
    /// </summary>
    /// <remarks>
    /// <para>
    /// An <see cref="AWIroh.Endpoint.Incoming"/> comes into existence when an incoming connection attempt is received and stops existing when the application either accepts it or otherwise disposes of it. While this limit is reached, new incoming connection attempts are immediately refused. Larger values have greater worst-case memory consumption, but accommodate greater application latency in handling incoming connection attempts.
    /// </para>
    /// <para>
    /// The default value is set to 65536. With a typical Ethernet MTU of 1500 bytes, this limits memory consumption from this to under 100 MiB--a generous amount that still prevents memory exhaustion in most contexts.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.ServerConfigBuilder SetMaxIncoming(nuint @max_incoming)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_ServerConfigBuilder_set_max_incoming(Release(), @max_incoming);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.ServerConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Maximum number of received bytes to buffer for each <see cref="AWIroh.Endpoint.Incoming"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// An <see cref="AWIroh.Endpoint.Incoming"/> comes into existence when an incoming connection attempt is received and stops existing when the application either accepts it or otherwise disposes of it. This limit governs only packets received within that period, and does not include the first packet. Packets received in excess of this limit are dropped, which may cause 0-RTT or handshake data to have to be retransmitted.
    /// </para>
    /// <para>
    /// The default value is set to 10 MiB--an amount such that in most situations a client would not transmit that much 0-RTT data faster than the server handles the corresponding <see cref="AWIroh.Endpoint.Incoming"/>.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.ServerConfigBuilder SetIncomingBufferSize(ulong @incoming_buffer_size)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_ServerConfigBuilder_set_incoming_buffer_size(Release(), @incoming_buffer_size);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.ServerConfigBuilder.Take(ref __r);
    }

    /// <summary>
    /// Maximum number of received bytes to buffer for all <see cref="AWIroh.Endpoint.Incoming"/> collectively.
    /// </summary>
    /// <remarks>
    /// <para>
    /// An <see cref="AWIroh.Endpoint.Incoming"/> comes into existence when an incoming connection attempt is received and stops existing when the application either accepts it or otherwise disposes of it. This limit governs only packets received within that period, and does not include the first packet. Packets received in excess of this limit are dropped, which may cause 0-RTT or handshake data to have to be retransmitted.
    /// </para>
    /// <para>
    /// The default value is set to 100 MiB--a generous amount that still prevents memory exhaustion in most contexts.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.ServerConfigBuilder SetIncomingBufferSizeTotal(ulong @incoming_buffer_size_total)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_ServerConfigBuilder_set_incoming_buffer_size_total(Release(), @incoming_buffer_size_total);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.ServerConfigBuilder.Take(ref __r);
    }

    public unsafe global::AWIroh.Endpoint.ServerConfigBuilder Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_ServerConfigBuilder_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.ServerConfigBuilder.Take(ref __r);
    }
}

/// <summary>
/// Error for when a validation token may have been reused
/// </summary>
public sealed unsafe partial class TokenReuseError : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal TokenReuseError(IrohSys.iroh_endpoint_TokenReuseError* handle)
    {
        this.handle = (nint)handle;
    }

    ~TokenReuseError()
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
            IrohSys.iroh_endpoint_TokenReuseError_free((IrohSys.iroh_endpoint_TokenReuseError*)h);
    }

    internal IrohSys.iroh_endpoint_TokenReuseError* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(TokenReuseError));
            return (IrohSys.iroh_endpoint_TokenReuseError*)h;
        }
    }

    internal IrohSys.iroh_endpoint_TokenReuseError* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This TokenReuseError is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(TokenReuseError));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_TokenReuseError*)h;
    }

    internal static global::AWIroh.Endpoint.TokenReuseError Take(ref IrohSys.iroh_endpoint_TokenReuseError* p)
    {
        var r = new global::AWIroh.Endpoint.TokenReuseError(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.TokenReuseError Borrow(IrohSys.iroh_endpoint_TokenReuseError* p)
    {
        var r = new global::AWIroh.Endpoint.TokenReuseError(p);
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
/// Transport parameters used to negotiate connection-level preferences between peers
/// </summary>
public sealed unsafe partial class TransportParameters : global::System.IDisposable, global::System.IEquatable<global::AWIroh.Endpoint.TransportParameters>
{
    private nint handle;
    private bool borrowed;

    internal TransportParameters(IrohSys.iroh_endpoint_TransportParameters* handle)
    {
        this.handle = (nint)handle;
    }

    ~TransportParameters()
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
            IrohSys.iroh_endpoint_TransportParameters_free((IrohSys.iroh_endpoint_TransportParameters*)h);
    }

    internal IrohSys.iroh_endpoint_TransportParameters* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(TransportParameters));
            return (IrohSys.iroh_endpoint_TransportParameters*)h;
        }
    }

    internal IrohSys.iroh_endpoint_TransportParameters* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This TransportParameters is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(TransportParameters));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_TransportParameters*)h;
    }

    internal static global::AWIroh.Endpoint.TransportParameters Take(ref IrohSys.iroh_endpoint_TransportParameters* p)
    {
        var r = new global::AWIroh.Endpoint.TransportParameters(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.TransportParameters Borrow(IrohSys.iroh_endpoint_TransportParameters* p)
    {
        var r = new global::AWIroh.Endpoint.TransportParameters(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    public unsafe global::AWIroh.Endpoint.TransportParameters Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_TransportParameters_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.TransportParameters.Take(ref __r);
    }

    public bool Equals(global::AWIroh.Endpoint.TransportParameters? other)
    {
        return other is not null && EqualsCore(other);
    }

    private unsafe bool EqualsCore(global::AWIroh.Endpoint.TransportParameters @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_TransportParameters_eq(Ptr, __a.Keep(@other).Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    public override bool Equals(object? obj)
    {
        return obj is global::AWIroh.Endpoint.TransportParameters other && Equals(other);
    }

    public static bool operator ==(global::AWIroh.Endpoint.TransportParameters? left, global::AWIroh.Endpoint.TransportParameters? right)
    {
        return left is null ? right is null : right is not null && left.Equals(right);
    }

    public static bool operator !=(global::AWIroh.Endpoint.TransportParameters? left, global::AWIroh.Endpoint.TransportParameters? right)
    {
        return !(left == right);
    }

    public override int GetHashCode()
    {
        return 0;
    }
}

/// <summary>
/// A stream that can be used to receive data out-of-order.
/// </summary>
/// <remarks>
/// <para>
/// Obtained by converting a <see cref="AWIroh.Endpoint.RecvStream"/> via <c>RecvStream.IntoUnordered</c>.
/// </para>
/// <para>
/// This variant of <c>RecvStream</c> allows reading chunks of data *exclusively* out of order. Once you have done an unordered read, ordered reads are no longer possible since data may have been consumed out of order.
/// </para>
/// <para>
/// The stream state related fns like <c>id</c>, <c>Is0rtt</c>, <c>stop</c>, and <c>ReceivedReset</c> behave exactly as on <see cref="AWIroh.Endpoint.RecvStream"/>.
/// </para>
/// </remarks>
public sealed unsafe partial class UnorderedRecvStream : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal UnorderedRecvStream(IrohSys.iroh_endpoint_UnorderedRecvStream* handle)
    {
        this.handle = (nint)handle;
    }

    ~UnorderedRecvStream()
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
            IrohSys.iroh_endpoint_UnorderedRecvStream_free((IrohSys.iroh_endpoint_UnorderedRecvStream*)h);
    }

    internal IrohSys.iroh_endpoint_UnorderedRecvStream* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(UnorderedRecvStream));
            return (IrohSys.iroh_endpoint_UnorderedRecvStream*)h;
        }
    }

    internal IrohSys.iroh_endpoint_UnorderedRecvStream* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This UnorderedRecvStream is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(UnorderedRecvStream));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_UnorderedRecvStream*)h;
    }

    internal static global::AWIroh.Endpoint.UnorderedRecvStream Take(ref IrohSys.iroh_endpoint_UnorderedRecvStream* p)
    {
        var r = new global::AWIroh.Endpoint.UnorderedRecvStream(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.UnorderedRecvStream Borrow(IrohSys.iroh_endpoint_UnorderedRecvStream* p)
    {
        var r = new global::AWIroh.Endpoint.UnorderedRecvStream(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Reads the next segment of data.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Yields <c>None</c> if the stream was finished. Otherwise, yields a segment of data and its offset in the stream. Segments may be received in any order, and the <c>Chunk</c>'s <c>offset</c> field can be used to determine ordering in the caller. Unordered reads are less prone to head-of-line blocking within a stream, but require the application to manage reassembling the original data.
    /// </para>
    /// <para>
    /// This operation is cancel-safe.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.Chunk?> ReadChunk(nuint @max_length, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.Chunk?>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Option_iroh_endpoint_Chunk_iroh_endpoint_ReadError*)__r;
            return IrohSys.Take_awiroh_Result_awiroh_Option_iroh_endpoint_Chunk_iroh_endpoint_ReadError(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_endpoint_UnorderedRecvStream_read_chunk(Ptr, @max_length, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Get the identity of this stream
    /// </summary>
    public unsafe global::AWIroh.Endpoint.StreamId Id()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_UnorderedRecvStream_id(Ptr);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.StreamId(__r);
    }

    /// <summary>
    /// Check if this stream has been opened during 0-RTT.
    /// </summary>
    /// <remarks>
    /// <para>
    /// In which case any non-idempotent request should be considered dangerous at the application level. Because read data is subject to replay attacks.
    /// </para>
    /// </remarks>
    public unsafe bool Is0rtt()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_UnorderedRecvStream_is_0rtt(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Stop accepting data
    /// </summary>
    /// <remarks>
    /// <para>
    /// Discards unread data and notifies the peer to stop transmitting. Once stopped, further attempts to operate on a stream will yield <c>ClosedStream</c> errors.
    /// </para>
    /// </remarks>
    public unsafe void Stop(global::AWIroh.Endpoint.VarInt @error_code)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_UnorderedRecvStream_stop(Ptr, @error_code.inner);
        IrohSys.CheckPanic();
        try
        {
            IrohSys.Take_awiroh_Result_awiroh_Unit_iroh_endpoint_ClosedStream_ptr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_awiroh_Unit_iroh_endpoint_ClosedStream_ptr(&__r);
        }
    }

    /// <summary>
    /// Completes when the stream has been reset by the peer or otherwise closed
    /// </summary>
    /// <remarks>
    /// <para>
    /// Yields <c>Some</c> with the reset error code when the stream is reset by the peer. Yields <c>None</c> when the stream was previously <c>stop()</c>ed, or when the stream was <c>finish()</c>ed by the peer and all data has been received, after which it is no longer meaningful for the stream to be reset.
    /// </para>
    /// <para>
    /// This operation is cancel-safe.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.VarInt?> ReceivedReset(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.VarInt?>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Option_iroh_endpoint_VarInt_iroh_endpoint_ResetError*)__r;
            return IrohSys.Take_awiroh_Result_awiroh_Option_iroh_endpoint_VarInt_iroh_endpoint_ResetError(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_endpoint_UnorderedRecvStream_received_reset(Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }
}

/// <summary>
/// Error indicating that the specified QUIC version is not supported
/// </summary>
public sealed unsafe partial class UnsupportedVersion : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal UnsupportedVersion(IrohSys.iroh_endpoint_UnsupportedVersion* handle)
    {
        this.handle = (nint)handle;
    }

    ~UnsupportedVersion()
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
            IrohSys.iroh_endpoint_UnsupportedVersion_free((IrohSys.iroh_endpoint_UnsupportedVersion*)h);
    }

    internal IrohSys.iroh_endpoint_UnsupportedVersion* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(UnsupportedVersion));
            return (IrohSys.iroh_endpoint_UnsupportedVersion*)h;
        }
    }

    internal IrohSys.iroh_endpoint_UnsupportedVersion* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This UnsupportedVersion is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(UnsupportedVersion));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_UnsupportedVersion*)h;
    }

    internal static global::AWIroh.Endpoint.UnsupportedVersion Take(ref IrohSys.iroh_endpoint_UnsupportedVersion* p)
    {
        var r = new global::AWIroh.Endpoint.UnsupportedVersion(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.UnsupportedVersion Borrow(IrohSys.iroh_endpoint_UnsupportedVersion* p)
    {
        var r = new global::AWIroh.Endpoint.UnsupportedVersion(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    public static unsafe global::AWIroh.Endpoint.UnsupportedVersion From(global::AWIroh.Endpoint.UnsupportedVersion @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_UnsupportedVersion_from_0(@value.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.UnsupportedVersion.Take(ref __r);
    }
}

/// <summary>
/// Configuration for sending and handling validation tokens in incoming connections
/// </summary>
/// <remarks>
/// <para>
/// Default values should be suitable for most internet applications.
/// </para>
/// <para>
/// <b>QUIC Tokens</b>
/// </para>
/// <para>
/// The QUIC protocol defines a concept of "<see href="https://www.rfc-editor.org/rfc/rfc9000.html#section-8">address validation</see>". Essentially, one side of a QUIC connection may appear to be receiving QUIC packets from a particular remote UDP address, but it will only consider that remote address "validated" once it has convincing evidence that the address is not being <see href="https://en.wikipedia.org/wiki/IP_address_spoofing">spoofed</see>.
/// </para>
/// <para>
/// Validation is important primarily because of QUIC's "anti-amplification limit." This limit prevents a QUIC server from sending a client more than three times the number of bytes it has received from the client on a given address until that address is validated. This is designed to mitigate the ability of attackers to use QUIC-based servers as reflectors in <see href="https://en.wikipedia.org/wiki/Denial-of-service_attack#Amplification">amplification attacks</see>.
/// </para>
/// <para>
/// A path may become validated in several ways. The server is always considered validated by the client. The client usually begins in an unvalidated state upon first connecting or migrating, but then becomes validated through various mechanisms that usually take one network round trip. However, in some cases, a client which has previously attempted to connect to a server may have been given a one-time use cryptographically secured "token" that it can send in a subsequent connection attempt to be validated immediately.
/// </para>
/// <para>
/// There are two ways these tokens can originate:
/// </para>
/// <list type="bullet">
/// <item><description>If the server responds to an incoming connection with <c>retry</c>, a "retry token" is minted and sent to the client, which the client immediately uses to attempt to connect again. Retry tokens operate on short timescales, such as 15 seconds.</description></item>
/// <item><description>If a client's path within an active connection is validated, the server may send the client one or more "validation tokens," which the client may store for use in later connections to the same server. Validation tokens may be valid for much longer lifetimes than retry token.</description></item>
/// </list>
/// <para>
/// The usage of validation tokens is most impactful in situations where 0-RTT data is also being used--in particular, in situations where the server sends the client more than three times more 0.5-RTT data than it has received 0-RTT data. Since the successful completion of a connection handshake implicitly causes the client's address to be validated, transmission of 0.5-RTT data is the main situation where a server might be sending application data to an address that could be validated by token usage earlier than it would become validated without token usage.
/// </para>
/// <para>
/// These tokens should not be confused with "stateless reset tokens," which are similarly named but entirely unrelated.
/// </para>
/// </remarks>
public sealed unsafe partial class ValidationTokenConfig : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal ValidationTokenConfig(IrohSys.iroh_endpoint_ValidationTokenConfig* handle)
    {
        this.handle = (nint)handle;
    }

    ~ValidationTokenConfig()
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
            IrohSys.iroh_endpoint_ValidationTokenConfig_free((IrohSys.iroh_endpoint_ValidationTokenConfig*)h);
    }

    internal IrohSys.iroh_endpoint_ValidationTokenConfig* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(ValidationTokenConfig));
            return (IrohSys.iroh_endpoint_ValidationTokenConfig*)h;
        }
    }

    internal IrohSys.iroh_endpoint_ValidationTokenConfig* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This ValidationTokenConfig is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(ValidationTokenConfig));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_ValidationTokenConfig*)h;
    }

    internal static global::AWIroh.Endpoint.ValidationTokenConfig Take(ref IrohSys.iroh_endpoint_ValidationTokenConfig* p)
    {
        var r = new global::AWIroh.Endpoint.ValidationTokenConfig(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.ValidationTokenConfig Borrow(IrohSys.iroh_endpoint_ValidationTokenConfig* p)
    {
        var r = new global::AWIroh.Endpoint.ValidationTokenConfig(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Duration after an address validation token was issued for which it's considered valid
    /// </summary>
    /// <remarks>
    /// <para>
    /// This refers only to tokens sent in NEW_TOKEN frames, in contrast to retry tokens.
    /// </para>
    /// <para>
    /// Defaults to 2 weeks.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.ValidationTokenConfig Lifetime(global::System.TimeSpan @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_ValidationTokenConfig_lifetime(Ptr, IrohSys.FromTimeSpan(@value));
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.ValidationTokenConfig.Take(ref __r);
    }

    /// <summary>
    /// Number of address validation tokens sent to a client when its path is validated
    /// </summary>
    /// <remarks>
    /// <para>
    /// This refers only to tokens sent in NEW_TOKEN frames, in contrast to retry tokens.
    /// </para>
    /// <para>
    /// If the <c>bloom</c> feature is enabled (which it is by default), defaults to 2. Otherwise, defaults to 0.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.ValidationTokenConfig Sent(uint @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_ValidationTokenConfig_sent(Ptr, @value);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.ValidationTokenConfig.Take(ref __r);
    }

    public unsafe global::AWIroh.Endpoint.ValidationTokenConfig Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_ValidationTokenConfig_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.ValidationTokenConfig.Take(ref __r);
    }

    public static unsafe global::AWIroh.Endpoint.ValidationTokenConfig Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_ValidationTokenConfig_default();
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.ValidationTokenConfig.Take(ref __r);
    }
}

/// <summary>
/// Error returned when constructing a <c>VarInt</c> from a value &gt;= 2^62
/// </summary>
public sealed unsafe partial class VarIntBoundsExceeded : global::System.IDisposable, global::System.IEquatable<global::AWIroh.Endpoint.VarIntBoundsExceeded>
{
    private nint handle;
    private bool borrowed;

    internal VarIntBoundsExceeded(IrohSys.iroh_endpoint_VarIntBoundsExceeded* handle)
    {
        this.handle = (nint)handle;
    }

    ~VarIntBoundsExceeded()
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
            IrohSys.iroh_endpoint_VarIntBoundsExceeded_free((IrohSys.iroh_endpoint_VarIntBoundsExceeded*)h);
    }

    internal IrohSys.iroh_endpoint_VarIntBoundsExceeded* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(VarIntBoundsExceeded));
            return (IrohSys.iroh_endpoint_VarIntBoundsExceeded*)h;
        }
    }

    internal IrohSys.iroh_endpoint_VarIntBoundsExceeded* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This VarIntBoundsExceeded is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(VarIntBoundsExceeded));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_VarIntBoundsExceeded*)h;
    }

    internal static global::AWIroh.Endpoint.VarIntBoundsExceeded Take(ref IrohSys.iroh_endpoint_VarIntBoundsExceeded* p)
    {
        var r = new global::AWIroh.Endpoint.VarIntBoundsExceeded(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.VarIntBoundsExceeded Borrow(IrohSys.iroh_endpoint_VarIntBoundsExceeded* p)
    {
        var r = new global::AWIroh.Endpoint.VarIntBoundsExceeded(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    public unsafe global::AWIroh.Endpoint.VarIntBoundsExceeded Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_VarIntBoundsExceeded_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.VarIntBoundsExceeded.Take(ref __r);
    }

    public bool Equals(global::AWIroh.Endpoint.VarIntBoundsExceeded? other)
    {
        return other is not null && EqualsCore(other);
    }

    private unsafe bool EqualsCore(global::AWIroh.Endpoint.VarIntBoundsExceeded @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_VarIntBoundsExceeded_eq(Ptr, __a.Keep(@other).Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    public override unsafe string ToString()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_VarIntBoundsExceeded_to_string(Ptr);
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

    public static unsafe global::AWIroh.Endpoint.VarIntBoundsExceeded From(global::AWIroh.Endpoint.VarIntBoundsExceeded @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_VarIntBoundsExceeded_from_0(@value.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.VarIntBoundsExceeded.Take(ref __r);
    }

    public override bool Equals(object? obj)
    {
        return obj is global::AWIroh.Endpoint.VarIntBoundsExceeded other && Equals(other);
    }

    public static bool operator ==(global::AWIroh.Endpoint.VarIntBoundsExceeded? left, global::AWIroh.Endpoint.VarIntBoundsExceeded? right)
    {
        return left is null ? right is null : right is not null && left.Equals(right);
    }

    public static bool operator !=(global::AWIroh.Endpoint.VarIntBoundsExceeded? left, global::AWIroh.Endpoint.VarIntBoundsExceeded? right)
    {
        return !(left == right);
    }

    public override int GetHashCode()
    {
        return 0;
    }
}

/// <summary>
/// Builder for <see cref="AWIroh.Endpoint.Endpoint"/>.
/// </summary>
/// <remarks>
/// <para>
/// By default the endpoint will generate a new random <see cref="AWIroh.SecretKey"/>, which will result in a new <c>EndpointId</c>.
/// </para>
/// <para>
/// To create the <see cref="AWIroh.Endpoint.Endpoint"/> call <c>Builder.Bind</c>.
/// </para>
/// </remarks>
public sealed unsafe partial class Builder : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal Builder(IrohSys.iroh_endpoint_Builder* handle)
    {
        this.handle = (nint)handle;
    }

    ~Builder()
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
            IrohSys.iroh_endpoint_Builder_free((IrohSys.iroh_endpoint_Builder*)h);
    }

    internal IrohSys.iroh_endpoint_Builder* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(Builder));
            return (IrohSys.iroh_endpoint_Builder*)h;
        }
    }

    internal IrohSys.iroh_endpoint_Builder* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This Builder is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(Builder));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_Builder*)h;
    }

    internal static global::AWIroh.Endpoint.Builder Take(ref IrohSys.iroh_endpoint_Builder* p)
    {
        var r = new global::AWIroh.Endpoint.Builder(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.Builder Borrow(IrohSys.iroh_endpoint_Builder* p)
    {
        var r = new global::AWIroh.Endpoint.Builder(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Creates a new <see cref="AWIroh.Endpoint.Builder"/> using the given <c>Preset</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// See <c>presets</c> for more.
    /// </para>
    /// </remarks>
    public static unsafe global::AWIroh.Endpoint.Builder New(global::AWIroh.Endpoint.Presets.Empty @preset)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_new_Empty();
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Creates a new <see cref="AWIroh.Endpoint.Builder"/> using the given <c>Preset</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// See <c>presets</c> for more.
    /// </para>
    /// </remarks>
    public static unsafe global::AWIroh.Endpoint.Builder New(global::AWIroh.Endpoint.Presets.Minimal @preset)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_new_Minimal();
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Creates a new <see cref="AWIroh.Endpoint.Builder"/> using the given <c>Preset</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// See <c>presets</c> for more.
    /// </para>
    /// </remarks>
    public static unsafe global::AWIroh.Endpoint.Builder New(global::AWIroh.Endpoint.Presets.N0 @preset)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_new_N0();
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Creates a new <see cref="AWIroh.Endpoint.Builder"/> using the given <c>Preset</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// See <c>presets</c> for more.
    /// </para>
    /// </remarks>
    public static unsafe global::AWIroh.Endpoint.Builder New(global::AWIroh.Endpoint.Presets.N0DisableRelay @preset)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_new_N0DisableRelay();
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Creates a new <see cref="AWIroh.Endpoint.Builder"/> using the given <c>Preset</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// See <c>presets</c> for more.
    /// </para>
    /// </remarks>
    public static unsafe global::AWIroh.Endpoint.Builder New(global::AWIroh.Endpoint.Presets.PresetAdapter @preset)
    {
        using var __a = new IrohSys.Arena();
        var __a_preset = @preset.ToSys();
        var __r = IrohSys.iroh_endpoint_Builder_new_PresetAdapter(&__a_preset);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Applies the given <c>Preset</c>.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.Builder Preset(global::AWIroh.Endpoint.Presets.Empty @preset)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_preset_Empty(Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Applies the given <c>Preset</c>.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.Builder Preset(global::AWIroh.Endpoint.Presets.Minimal @preset)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_preset_Minimal(Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Applies the given <c>Preset</c>.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.Builder Preset(global::AWIroh.Endpoint.Presets.N0 @preset)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_preset_N0(Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Applies the given <c>Preset</c>.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.Builder Preset(global::AWIroh.Endpoint.Presets.N0DisableRelay @preset)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_preset_N0DisableRelay(Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Applies the given <c>Preset</c>.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.Builder Preset(global::AWIroh.Endpoint.Presets.PresetAdapter @preset)
    {
        using var __a = new IrohSys.Arena();
        var __a_preset = @preset.ToSys();
        var __r = IrohSys.iroh_endpoint_Builder_preset_PresetAdapter(Release(), &__a_preset);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Creates an empty builder with no address lookup services, and <c>RelayMode.Disabled</c>.
    /// </summary>
    public static unsafe global::AWIroh.Endpoint.Builder Empty()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_empty();
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Binds the endpoint.
    /// </summary>
    public unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.Endpoint> Bind(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.Endpoint>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_iroh_endpoint_Endpoint_ptr_iroh_endpoint_BindError*)__r;
            return IrohSys.Take_awiroh_Result_iroh_endpoint_Endpoint_ptr_iroh_endpoint_BindError(ref __v);
        }, cancellationToken);
        __op.Start(IrohSys.iroh_endpoint_Builder_bind(Release(), &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Binds an IP socket at the provided socket address.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is an advanced API to tightly control the sockets used by the endpoint. Most uses do not need to explicitly bind sockets.
    /// </para>
    /// <para>
    /// <b>Warning</b>
    /// </para>
    /// <list type="bullet">
    /// <item><description>The builder always comes pre-configured with an IPv4 socket to be bound on the *unspecified* address: <c>0.0.0.0</c>. This is the equivalent of using <c>INADDR_ANY</c> special bind address and results in a socket listening on *all* interfaces available.</description></item>
    /// </list>
    /// <list type="bullet">
    /// <item><description>Likewise the builder always comes pre-configured with an IPv6 socket to be bound on the *unspecified* address: <c>[::]</c>. This bind is allowed to fail however.</description></item>
    /// </list>
    /// <list type="bullet">
    /// <item><description>Adding a bind address removes the pre-configured unspecified bind address for this address family. Use <c>BindAddrWithOpts</c> to bind additional addresses without replacing the default bind address.</description></item>
    /// </list>
    /// <list type="bullet">
    /// <item><description>This should be called at most once for each address family: once for IPv4 and/or once for IPv6. Calling it multiple times for the same address family will result in undefined routing behaviour. To bind multiple sockets of the same address family, use <c>BindAddrWithOpts</c>.</description></item>
    /// </list>
    /// <para>
    /// <b>Description</b>
    /// </para>
    /// <para>
    /// Requests a socket to be bound on a specific address, with an implied netmask of <c>/0</c>. This allows restricting binding to only one network interface for a given address family.
    /// </para>
    /// <para>
    /// If the port specified is already in use, binding the endpoint will fail. Using port <c>0</c> in the socket address assigns a random free port.
    /// </para>
    /// <para>
    /// <b>Example</b>
    /// </para>
    /// <code>
    /// let endpoint = Endpoint::builder(presets::N0)
    ///     .clear_ip_transports()
    ///     .bind_addr("127.0.0.1:0")?
    ///     .bind_addr("[::1]:0")?
    ///     .bind()
    ///     .await?;
    /// </code>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder BindAddr(global::System.Net.IPEndPoint @addr)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_bind_addr(Release(), IrohSys.FromIPEndPoint(@addr));
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_endpoint_Builder_ptr_iroh_endpoint_InvalidSocketAddr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_endpoint_Builder_ptr_iroh_endpoint_InvalidSocketAddr(&__r);
        }
    }

    /// <summary>
    /// Binds an IP socket at the provided socket address.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is an advanced API to tightly control the sockets used by the endpoint. Most uses do not need to explicitly bind sockets.
    /// </para>
    /// <para>
    /// <b>Warning</b>
    /// </para>
    /// <list type="bullet">
    /// <item><description>The builder always comes pre-configured with an IPv4 socket to be bound on the *unspecified* address: <c>0.0.0.0</c>. This is the equivalent of using <c>INADDR_ANY</c> special bind address and results in a socket listening on *all* interfaces available.</description></item>
    /// </list>
    /// <list type="bullet">
    /// <item><description>Likewise the builder always comes pre-configured with an IPv6 socket to be bound on the *unspecified* address: <c>[::]</c>. This bind is allowed to fail however.</description></item>
    /// </list>
    /// <para>
    /// <b>Description</b>
    /// </para>
    /// <para>
    /// Requests a socket to be bound on a specific address. This allows restricting binding to only one network interface for a given address family.
    /// </para>
    /// <para>
    /// <c>BindOpts.SetPrefixLen</c> **should** be used to configure the netmask of the network interface. This allows outgoing datagrams that start a new network flow to be sent over the socket which is attached to the subnet of the destination address. If multiple sockets are bound the standard routing-table semantics are used: the socket attached to the subnet with the longest prefix matching the destination is used. Practically this means the smallest subnets are at the top of the routing table, and the first subnet containing the destination address is chosen.
    /// </para>
    /// <para>
    /// If no socket is bound to a subnet that contains the destination address, the notion of "default route" is used. At most one socket per address family may be marked as the default route using <c>BindOpts.SetIsDefaultRoute</c>, and this will be used for destinations not contained by the subnets of the bound sockets. This network is expected to have a default gateway configured. A socket with a prefix length of <c>/0</c> will be set as a "default route" implicitly, unless <c>BindOpts.SetIsDefaultRoute</c> is set to <c>false</c> explicitly.
    /// </para>
    /// <para>
    /// Be aware that using a subnet with a prefix length of <c>/0</c> will always contain all destination addresses. It is valid to configure this, but no more than one such socket should be bound or the routing will be non-deterministic.
    /// </para>
    /// <para>
    /// To use a subnet with a non-zero prefix length as the default route in addition to being routed when its prefix matches, use <c>BindOpts.SetIsDefaultRoute</c>. Subnets with a prefix length of zero are always marked as default routes.
    /// </para>
    /// <para>
    /// Finally note that most outgoing datagrams are part of an existing network flow. That is, they are in response to an incoming datagram. In this case the outgoing datagram will be sent over the same socket as the incoming datagram was received on, and the routing with the prefix length and default route as described above does not apply.
    /// </para>
    /// <para>
    /// Using port <c>0</c> in the socket address assigns a random free port.
    /// </para>
    /// <para>
    /// If the port specified is already in use, binding the endpoint will fail, unless <c>BindOpts.SetIsRequired</c> is set to <c>false</c>
    /// </para>
    /// <para>
    /// <b>Example</b>
    /// </para>
    /// <code>
    /// let endpoint = Endpoint::builder(presets::N0)
    ///     .clear_ip_transports()
    ///     .bind_addr_with_opts("127.0.0.1:0", BindOpts::default().set_prefix_len(24))?
    ///     .bind_addr_with_opts("[::1]:0", BindOpts::default().set_prefix_len(48))?
    ///     .bind()
    ///     .await?;
    /// </code>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder BindAddrWithOpts(global::System.Net.IPEndPoint @addr, global::AWIroh.Endpoint.BindOpts @opts)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_bind_addr_with_opts(Release(), IrohSys.FromIPEndPoint(@addr), @opts.Release());
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_endpoint_Builder_ptr_iroh_endpoint_InvalidSocketAddr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_endpoint_Builder_ptr_iroh_endpoint_InvalidSocketAddr(&__r);
        }
    }

    /// <summary>
    /// Removes all IP based transports.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.Builder ClearIpTransports()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_clear_ip_transports(Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Removes all relay based transports.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.Builder ClearRelayTransports()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_clear_relay_transports(Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Sets a secret key to authenticate with other peers.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This secret key's public key will be the <see cref="AWIroh.PublicKey"/> of this endpoint and thus also its <c>EndpointId</c>
    /// </para>
    /// <para>
    /// If not set, a new secret key will be generated.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder SecretKey(global::AWIroh.SecretKey @secret_key)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_secret_key(Release(), @secret_key.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Sets the <see href="https://en.wikipedia.org/wiki/Application-Layer_Protocol_Negotiation">ALPN</see> protocols that this endpoint will accept on incoming connections.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Not setting this will still allow creating connections, but to accept incoming connections at least one <see href="https://en.wikipedia.org/wiki/Application-Layer_Protocol_Negotiation">ALPN</see> must be set.
    /// </para>
    /// <para>
    /// Ordering matters for protocol negotiation. When an incoming connection offers multiple ALPNs, the first matching ALPN will be chosen. This means that <c>alpns</c> should be ordered such that the preferred protocols come first.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder Alpns(byte[][] @alpn_protocols)
    {
        using var __a = new IrohSys.Arena();
        var __a_alpn_protocols = IrohSys.ToSys_awiroh_Vec_awiroh_Vec_byte(@alpn_protocols, __a);
        var __r = IrohSys.iroh_endpoint_Builder_alpns(Release(), &__a_alpn_protocols);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Sets the relay servers to assist in establishing connectivity.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Relay servers are used to establish initial connection with another iroh endpoint. They also perform various functions related to hole punching, see the crate docs for more details.
    /// </para>
    /// <para>
    /// By default the <see href="https://n0.computer">number 0</see> relay servers are used, see <c>RelayMode.Default</c>.
    /// </para>
    /// <para>
    /// When using <c>RelayMode.Custom</c>, the provided <c>relay_map</c> must contain at least one configured relay endpoint.  If an invalid RelayMap is provided <c>bind</c> will result in an error.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder RelayMode(global::AWIroh.Endpoint.RelayMode @relay_mode)
    {
        using var __a = new IrohSys.Arena();
        var __a_relay_mode = @relay_mode.ToSys(__a);
        var __r = IrohSys.iroh_endpoint_Builder_relay_mode(Release(), &__a_relay_mode);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Sets the minimum relay protocol version allowed during negotiation.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Defaults to <c>RelayProtocolVersion::OLDEST</c>. Older protocol versions may have weaker security or fewer features: before <c>RelayProtocolVersion::V3</c>, for example, a malicious relay this endpoint connects to can replay its handshake signature to another relay and disconnect it there.
    /// </para>
    /// <para>
    /// Raising the minimum prevents connecting to relays that do not support it (v3 requires iroh-relay 1.6.0 or later with relay URLs configured), including the home relays of remote endpoints this endpoint dials. <c>RelayStatus.IsProtocolIncompatible</c> reports home relays that support none of the versions this endpoint offers.
    /// </para>
    /// <code>
    /// use iroh::{Endpoint, RelayProtocolVersion, endpoint::presets};
    ///
    /// let builder =
    ///     Endpoint::builder(presets::N0).min_relay_protocol_version(RelayProtocolVersion::V3);
    /// </code>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder MinRelayProtocolVersion(global::AWIroh.RelayProtocolVersion @version)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_min_relay_protocol_version(Release(), (IrohSys.iroh_RelayProtocolVersion)@version);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Removes all Address Lookup services from the builder.
    /// </summary>
    /// <remarks>
    /// <para>
    /// If no Address Lookup is set, connecting to an endpoint without providing its direct addresses or relay URLs will fail.
    /// </para>
    /// <para>
    /// See the documentation of the <c>AddressLookup</c> trait for details.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder ClearAddressLookup()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_clear_address_lookup(Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Adds an additional Address Lookup for this endpoint.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Once the endpoint is created the provided <c>AddressLookupBuilder.IntoAddressLookup</c> will be called. This allows Address Lookup's to finalize their configuration by e.g. using the secret key from the endpoint which can be needed to sign published information.
    /// </para>
    /// <para>
    /// This method can be called multiple times and all the Address Lookup's passed in will be combined using an internal instance of the <see cref="AWIroh.AddressLookup.AddressLookupServices"/>. To clear all Address Lookup's, use <c>ClearAddressLookup</c>.
    /// </para>
    /// <para>
    /// If no Address Lookup is set, connecting to an endpoint without providing its direct addresses or relay URLs will fail.
    /// </para>
    /// <para>
    /// See the documentation of the <c>AddressLookup</c> trait for details.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder AddressLookup(global::AWIroh.AddressLookup.AddressLookupBuilderAdapter @address_lookup)
    {
        using var __a = new IrohSys.Arena();
        var __a_address_lookup = @address_lookup.ToSys();
        var __r = IrohSys.iroh_endpoint_Builder_address_lookup_AddressLookupBuilderAdapter(Release(), &__a_address_lookup);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Adds an additional Address Lookup for this endpoint.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Once the endpoint is created the provided <c>AddressLookupBuilder.IntoAddressLookup</c> will be called. This allows Address Lookup's to finalize their configuration by e.g. using the secret key from the endpoint which can be needed to sign published information.
    /// </para>
    /// <para>
    /// This method can be called multiple times and all the Address Lookup's passed in will be combined using an internal instance of the <see cref="AWIroh.AddressLookup.AddressLookupServices"/>. To clear all Address Lookup's, use <c>ClearAddressLookup</c>.
    /// </para>
    /// <para>
    /// If no Address Lookup is set, connecting to an endpoint without providing its direct addresses or relay URLs will fail.
    /// </para>
    /// <para>
    /// See the documentation of the <c>AddressLookup</c> trait for details.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder AddressLookup(global::AWIroh.AddressLookup.AddressLookupAdapter @address_lookup)
    {
        using var __a = new IrohSys.Arena();
        var __a_address_lookup = @address_lookup.ToSys();
        var __r = IrohSys.iroh_endpoint_Builder_address_lookup_AddressLookupAdapter(Release(), &__a_address_lookup);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Adds an additional Address Lookup for this endpoint.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Once the endpoint is created the provided <c>AddressLookupBuilder.IntoAddressLookup</c> will be called. This allows Address Lookup's to finalize their configuration by e.g. using the secret key from the endpoint which can be needed to sign published information.
    /// </para>
    /// <para>
    /// This method can be called multiple times and all the Address Lookup's passed in will be combined using an internal instance of the <see cref="AWIroh.AddressLookup.AddressLookupServices"/>. To clear all Address Lookup's, use <c>ClearAddressLookup</c>.
    /// </para>
    /// <para>
    /// If no Address Lookup is set, connecting to an endpoint without providing its direct addresses or relay URLs will fail.
    /// </para>
    /// <para>
    /// See the documentation of the <c>AddressLookup</c> trait for details.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder AddressLookup(global::AWIroh.AddressLookup.Dns.DnsAddressLookup @address_lookup)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_address_lookup_DnsAddressLookup(Release(), @address_lookup.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Adds an additional Address Lookup for this endpoint.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Once the endpoint is created the provided <c>AddressLookupBuilder.IntoAddressLookup</c> will be called. This allows Address Lookup's to finalize their configuration by e.g. using the secret key from the endpoint which can be needed to sign published information.
    /// </para>
    /// <para>
    /// This method can be called multiple times and all the Address Lookup's passed in will be combined using an internal instance of the <see cref="AWIroh.AddressLookup.AddressLookupServices"/>. To clear all Address Lookup's, use <c>ClearAddressLookup</c>.
    /// </para>
    /// <para>
    /// If no Address Lookup is set, connecting to an endpoint without providing its direct addresses or relay URLs will fail.
    /// </para>
    /// <para>
    /// See the documentation of the <c>AddressLookup</c> trait for details.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder AddressLookup(global::AWIroh.AddressLookup.Dns.DnsAddressLookupBuilder @address_lookup)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_address_lookup_DnsAddressLookupBuilder(Release(), @address_lookup.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Adds an additional Address Lookup for this endpoint.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Once the endpoint is created the provided <c>AddressLookupBuilder.IntoAddressLookup</c> will be called. This allows Address Lookup's to finalize their configuration by e.g. using the secret key from the endpoint which can be needed to sign published information.
    /// </para>
    /// <para>
    /// This method can be called multiple times and all the Address Lookup's passed in will be combined using an internal instance of the <see cref="AWIroh.AddressLookup.AddressLookupServices"/>. To clear all Address Lookup's, use <c>ClearAddressLookup</c>.
    /// </para>
    /// <para>
    /// If no Address Lookup is set, connecting to an endpoint without providing its direct addresses or relay URLs will fail.
    /// </para>
    /// <para>
    /// See the documentation of the <c>AddressLookup</c> trait for details.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder AddressLookup(global::AWIroh.AddressLookup.Memory.MemoryLookup @address_lookup)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_address_lookup_MemoryLookup(Release(), @address_lookup.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Adds an additional Address Lookup for this endpoint.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Once the endpoint is created the provided <c>AddressLookupBuilder.IntoAddressLookup</c> will be called. This allows Address Lookup's to finalize their configuration by e.g. using the secret key from the endpoint which can be needed to sign published information.
    /// </para>
    /// <para>
    /// This method can be called multiple times and all the Address Lookup's passed in will be combined using an internal instance of the <see cref="AWIroh.AddressLookup.AddressLookupServices"/>. To clear all Address Lookup's, use <c>ClearAddressLookup</c>.
    /// </para>
    /// <para>
    /// If no Address Lookup is set, connecting to an endpoint without providing its direct addresses or relay URLs will fail.
    /// </para>
    /// <para>
    /// See the documentation of the <c>AddressLookup</c> trait for details.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder AddressLookup(global::AWIroh.AddressLookup.Pkarr.PkarrPublisherBuilder @address_lookup)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_address_lookup_PkarrPublisherBuilder(Release(), @address_lookup.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Adds an additional Address Lookup for this endpoint.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Once the endpoint is created the provided <c>AddressLookupBuilder.IntoAddressLookup</c> will be called. This allows Address Lookup's to finalize their configuration by e.g. using the secret key from the endpoint which can be needed to sign published information.
    /// </para>
    /// <para>
    /// This method can be called multiple times and all the Address Lookup's passed in will be combined using an internal instance of the <see cref="AWIroh.AddressLookup.AddressLookupServices"/>. To clear all Address Lookup's, use <c>ClearAddressLookup</c>.
    /// </para>
    /// <para>
    /// If no Address Lookup is set, connecting to an endpoint without providing its direct addresses or relay URLs will fail.
    /// </para>
    /// <para>
    /// See the documentation of the <c>AddressLookup</c> trait for details.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder AddressLookup(global::AWIroh.AddressLookup.Pkarr.PkarrPublisher @address_lookup)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_address_lookup_PkarrPublisher(Release(), @address_lookup.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Adds an additional Address Lookup for this endpoint.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Once the endpoint is created the provided <c>AddressLookupBuilder.IntoAddressLookup</c> will be called. This allows Address Lookup's to finalize their configuration by e.g. using the secret key from the endpoint which can be needed to sign published information.
    /// </para>
    /// <para>
    /// This method can be called multiple times and all the Address Lookup's passed in will be combined using an internal instance of the <see cref="AWIroh.AddressLookup.AddressLookupServices"/>. To clear all Address Lookup's, use <c>ClearAddressLookup</c>.
    /// </para>
    /// <para>
    /// If no Address Lookup is set, connecting to an endpoint without providing its direct addresses or relay URLs will fail.
    /// </para>
    /// <para>
    /// See the documentation of the <c>AddressLookup</c> trait for details.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder AddressLookup(global::AWIroh.AddressLookup.Pkarr.PkarrResolverBuilder @address_lookup)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_address_lookup_PkarrResolverBuilder(Release(), @address_lookup.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Adds an additional Address Lookup for this endpoint.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Once the endpoint is created the provided <c>AddressLookupBuilder.IntoAddressLookup</c> will be called. This allows Address Lookup's to finalize their configuration by e.g. using the secret key from the endpoint which can be needed to sign published information.
    /// </para>
    /// <para>
    /// This method can be called multiple times and all the Address Lookup's passed in will be combined using an internal instance of the <see cref="AWIroh.AddressLookup.AddressLookupServices"/>. To clear all Address Lookup's, use <c>ClearAddressLookup</c>.
    /// </para>
    /// <para>
    /// If no Address Lookup is set, connecting to an endpoint without providing its direct addresses or relay URLs will fail.
    /// </para>
    /// <para>
    /// See the documentation of the <c>AddressLookup</c> trait for details.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder AddressLookup(global::AWIroh.AddressLookup.Pkarr.PkarrResolver @address_lookup)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_address_lookup_PkarrResolver(Release(), @address_lookup.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Sets the address filter applied to all address data before publishing.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This filter is applied once, at the <see cref="AWIroh.AddressLookup.AddressLookupServices"/> level, before distributing data to any individual address lookup service. This ensures consistent filtering regardless of how the services are configured.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder AddrFilter(global::AWIroh.EndpointInfo.AddrFilter @filter)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_addr_filter(Release(), @filter.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Clears the address filter, allowing all addresses to be published.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This removes any filter previously set via <c>AddrFilter</c>, including filters set by presets.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder ClearAddrFilter()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_clear_addr_filter(Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Sets the initial user-defined data to be published in Address Lookup's for this node.
    /// </summary>
    /// <remarks>
    /// <para>
    /// When using Address Lookup's, this string of <see cref="AWIroh.EndpointInfo.UserData"/> will be published together with the endpoint's addresses and relay URL. When other endpoints discover this endpoint, they retrieve the <see cref="AWIroh.EndpointInfo.UserData"/> in addition to the addressing info.
    /// </para>
    /// <para>
    /// Iroh itself does not interpret the user-defined data in any way, it is purely left for applications to parse and use.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder UserDataForAddressLookup(global::AWIroh.EndpointInfo.UserData @user_data)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_user_data_for_address_lookup(Release(), @user_data.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Adds an external address on which this endpoint is directly reachable.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This address will be advertised to peers together with any discovered external addresses and will be used in NAT traversal and to establish direct connections.
    /// </para>
    /// <para>
    /// Can be called multiple times. See also <c>Endpoint.AddExternalAddr</c> for adding addresses at runtime.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder ExternalAddr(global::System.Net.IPEndPoint @addr)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_external_addr(Release(), IrohSys.FromIPEndPoint(@addr));
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Sets a custom <see cref="AWIroh.Endpoint.QuicTransportConfig"/> for this endpoint.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The transport config contains parameters governing the QUIC state machine.
    /// </para>
    /// <para>
    /// If unset, the default config is used. Default values should be suitable for most internet applications. Applications protocols which forbid remotely-initiated streams should set <c>max_concurrent_bidi_streams</c> and <c>max_concurrent_uni_streams</c> to zero.
    /// </para>
    /// <para>
    /// Please be aware that changing some settings may have adverse effects on establishing and maintaining direct connections.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder TransportConfig(global::AWIroh.Endpoint.QuicTransportConfig @transport_config)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_transport_config(Release(), @transport_config.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Optionally sets a custom DNS resolver to use for this endpoint.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The DNS resolver is used to resolve relay hostnames, and endpoint addresses if <see cref="AWIroh.AddressLookup.Dns.DnsAddressLookup"/> is configured.
    /// </para>
    /// <para>
    /// By default, a new DNS resolver is created which is configured to use the host system's DNS configuration. You can pass a custom instance of <see cref="AWIroh.Dns.DnsResolver"/> here to use a differently configured DNS resolver for this endpoint, or to share a <see cref="AWIroh.Dns.DnsResolver"/> between multiple endpoints.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder DnsResolver(global::AWIroh.Dns.DnsResolver @dns_resolver)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_dns_resolver(Release(), @dns_resolver.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Sets an explicit proxy url to proxy all HTTP(S) traffic through.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.Builder ProxyUrl(string @url)
    {
        using var __a = new IrohSys.Arena();
        var __a_url = __a.String(@url);
        var __r = IrohSys.iroh_endpoint_Builder_proxy_url(Release(), &__a_url);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Sets the proxy url from the environment, in this order:
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item><description><c>HTTP_PROXY</c></description></item>
    /// <item><description><c>http_proxy</c></description></item>
    /// <item><description><c>HTTPS_PROXY</c></description></item>
    /// <item><description><c>https_proxy</c></description></item>
    /// </list>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder ProxyFromEnv()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_proxy_from_env(Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Sets the trusted CA root certificates for non-iroh TLS connections.
    /// </summary>
    /// <remarks>
    /// <para>
    /// These Certificate Authority roots are used as trust anchors for verifying the validity of TLS certificates presented by external services, such as iroh relays, pkarr servers, or DNS-over-HTTPS resolvers. They don't need to be trusted for the integrity or authenticity of native iroh connections, which rely on iroh's own cryptographic authentication mechanisms.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder CaTlsConfig(global::AWIroh.Tls.CaTlsConfig @ca_tls_config)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_ca_tls_config(Release(), @ca_tls_config.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Renamed to <c>Builder.CaTlsConfig</c>.
    /// </summary>
    [global::System.Obsolete("Renamed to `ca_tls_config`")]
    public unsafe global::AWIroh.Endpoint.Builder CaRootsConfig(global::AWIroh.Tls.CaTlsConfig @ca_roots_config)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_ca_roots_config(Release(), @ca_roots_config.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Enables saving the TLS pre-master key for connections.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This key should normally remain secret but can be useful to debug networking issues by decrypting captured traffic.
    /// </para>
    /// <para>
    /// If *keylog* is <c>true</c> then setting the <c>SSLKEYLOGFILE</c> environment variable to a filename will result in this file being used to log the TLS pre-master keys.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder Keylog(bool @keylog)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_keylog(Release(), @keylog);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Set the maximum number of TLS tickets to cache.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Set this to a larger value if you want to do 0rtt connections to a large number of clients.
    /// </para>
    /// <para>
    /// The default is 256, taking about 150 KiB in memory.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder MaxTlsTickets(nuint @n)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_max_tls_tickets(Release(), @n);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Install hooks onto the endpoint.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Endpoint hooks intercept the connection establishment process of an <see cref="AWIroh.Endpoint.Endpoint"/>.
    /// </para>
    /// <para>
    /// You can install multiple <c>EndpointHooks</c> by calling this function multiple times. Order matters: hooks are invoked in the order they were installed onto the endpoint builder. Once a hook returns reject, further processing is aborted and other hooks won't be invoked.
    /// </para>
    /// <para>
    /// See <c>EndpointHooks</c> for details on the possible interception points in the connection lifecycle.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder Hooks(global::AWIroh.Endpoint.EndpointHooksAdapter @hooks)
    {
        using var __a = new IrohSys.Arena();
        var __a_hooks = @hooks.ToSys();
        var __r = IrohSys.iroh_endpoint_Builder_hooks_EndpointHooksAdapter(Release(), &__a_hooks);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Configures the net report.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The net report component is responsible for figuring out if and how the endpoint is connected to the internet. It does this by doing various probes to the configured relay servers to get public addresses, NAT behaviour, and relay latencies. In addition it tries to detect captive portals.
    /// </para>
    /// <para>
    /// Some non-essential features of the net report component can be disabled via this configuration.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Builder NetReportConfig(global::AWIroh.Endpoint.NetReportConfig @config)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Builder_net_report_config(Release(), @config.inner);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }
}

/// <summary>
/// Controls an iroh endpoint, establishing connections with other endpoints.
/// </summary>
/// <remarks>
/// <para>
/// This is the main API interface to create connections to, and accept connections from other iroh endpoints.  The connections are peer-to-peer and encrypted, a Relay server is used to make the connections reliable.  See the [crate docs] for a more detailed overview of iroh.
/// </para>
/// <para>
/// It is recommended to only create a single instance per application.  This ensures all the connections made share the same peer-to-peer connections to other iroh endpoints, while still remaining independent connections.  This will result in more optimal network behaviour.
/// </para>
/// <para>
/// The endpoint is created using the <see cref="AWIroh.Endpoint.Builder"/>, which can be created using <c>Endpoint.Builder</c>.
/// </para>
/// <para>
/// Once an endpoint exists, new connections are typically created using the <c>Endpoint.Connect</c> and <c>Endpoint.Accept</c> methods.  Once established, the <see cref="AWIroh.Endpoint.Connection"/> gives access to most <see href="https://quicwg.org">QUIC</see> features.  Individual streams to send data to the peer are created using the <c>Connection.OpenBi</c>, <c>Connection.AcceptBi</c>, <c>Connection.OpenUni</c> and <c>Connection.AcceptUni</c> functions.
/// </para>
/// <para>
/// Note that due to the light-weight properties of streams a stream will only be accepted once the initiating peer has sent some data on it.
/// </para>
/// <para>
/// <b>Usage on Android</b>
/// </para>
/// <para>
/// The endpoint's default <see cref="AWIroh.Dns.DnsResolver"/> reads the system DNS configuration through JNI, which needs a JVM context published to <see href="https://docs.rs/ndk-context">ndk_context</see>. Apps should initialize that context before constructing the endpoint. See <see href="https://docs.rs/iroh-dns/latest/iroh_dns/fn.install_android_jni_context.html">iroh_dns::install_android_jni_context</see> for details (the function is also exported as <c>iroh::dns::install_android_jni_context</c>).
/// </para>
/// <para>
/// If no JNI context is installed, iroh relies on panic unwinding to detect the error, and will then use the fallback nameservers instead, subject to the resolver's <see cref="AWIroh.Dns.FallbackMode"/>. Note that if your compilation profile sets <c>panic = "abort"</c>, this can't work, and thus your app will panic if using a default <c>DnsResolver</c> without first initializing the JNI context.
/// </para>
/// </remarks>
public sealed unsafe partial class Endpoint : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal Endpoint(IrohSys.iroh_endpoint_Endpoint* handle)
    {
        this.handle = (nint)handle;
    }

    ~Endpoint()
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
            IrohSys.iroh_endpoint_Endpoint_free((IrohSys.iroh_endpoint_Endpoint*)h);
    }

    internal IrohSys.iroh_endpoint_Endpoint* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(Endpoint));
            return (IrohSys.iroh_endpoint_Endpoint*)h;
        }
    }

    internal IrohSys.iroh_endpoint_Endpoint* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This Endpoint is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(Endpoint));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_Endpoint*)h;
    }

    internal static global::AWIroh.Endpoint.Endpoint Take(ref IrohSys.iroh_endpoint_Endpoint* p)
    {
        var r = new global::AWIroh.Endpoint.Endpoint(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.Endpoint Borrow(IrohSys.iroh_endpoint_Endpoint* p)
    {
        var r = new global::AWIroh.Endpoint.Endpoint(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Returns the builder for an <see cref="AWIroh.Endpoint.Endpoint"/>, with the given <c>Preset</c> configuration.
    /// </summary>
    public static unsafe global::AWIroh.Endpoint.Builder Builder(global::AWIroh.Endpoint.Presets.Empty @preset)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Endpoint_builder_Empty();
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Returns the builder for an <see cref="AWIroh.Endpoint.Endpoint"/>, with the given <c>Preset</c> configuration.
    /// </summary>
    public static unsafe global::AWIroh.Endpoint.Builder Builder(global::AWIroh.Endpoint.Presets.Minimal @preset)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Endpoint_builder_Minimal();
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Returns the builder for an <see cref="AWIroh.Endpoint.Endpoint"/>, with the given <c>Preset</c> configuration.
    /// </summary>
    public static unsafe global::AWIroh.Endpoint.Builder Builder(global::AWIroh.Endpoint.Presets.N0 @preset)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Endpoint_builder_N0();
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Returns the builder for an <see cref="AWIroh.Endpoint.Endpoint"/>, with the given <c>Preset</c> configuration.
    /// </summary>
    public static unsafe global::AWIroh.Endpoint.Builder Builder(global::AWIroh.Endpoint.Presets.N0DisableRelay @preset)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Endpoint_builder_N0DisableRelay();
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Returns the builder for an <see cref="AWIroh.Endpoint.Endpoint"/>, with the given <c>Preset</c> configuration.
    /// </summary>
    public static unsafe global::AWIroh.Endpoint.Builder Builder(global::AWIroh.Endpoint.Presets.PresetAdapter @preset)
    {
        using var __a = new IrohSys.Arena();
        var __a_preset = @preset.ToSys();
        var __r = IrohSys.iroh_endpoint_Endpoint_builder_PresetAdapter(&__a_preset);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Builder.Take(ref __r);
    }

    /// <summary>
    /// Constructs a default <see cref="AWIroh.Endpoint.Endpoint"/> using the provided <c>Preset</c> and binds it immediately.
    /// </summary>
    public static unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.Endpoint> Bind(global::AWIroh.Endpoint.Presets.Empty @preset, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.Endpoint>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_iroh_endpoint_Endpoint_ptr_iroh_endpoint_BindError*)__r;
            return IrohSys.Take_awiroh_Result_iroh_endpoint_Endpoint_ptr_iroh_endpoint_BindError(ref __v);
        }, cancellationToken);
        __op.Start(IrohSys.iroh_endpoint_Endpoint_bind_Empty(&IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Constructs a default <see cref="AWIroh.Endpoint.Endpoint"/> using the provided <c>Preset</c> and binds it immediately.
    /// </summary>
    public static unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.Endpoint> Bind(global::AWIroh.Endpoint.Presets.Minimal @preset, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.Endpoint>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_iroh_endpoint_Endpoint_ptr_iroh_endpoint_BindError*)__r;
            return IrohSys.Take_awiroh_Result_iroh_endpoint_Endpoint_ptr_iroh_endpoint_BindError(ref __v);
        }, cancellationToken);
        __op.Start(IrohSys.iroh_endpoint_Endpoint_bind_Minimal(&IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Constructs a default <see cref="AWIroh.Endpoint.Endpoint"/> using the provided <c>Preset</c> and binds it immediately.
    /// </summary>
    public static unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.Endpoint> Bind(global::AWIroh.Endpoint.Presets.N0 @preset, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.Endpoint>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_iroh_endpoint_Endpoint_ptr_iroh_endpoint_BindError*)__r;
            return IrohSys.Take_awiroh_Result_iroh_endpoint_Endpoint_ptr_iroh_endpoint_BindError(ref __v);
        }, cancellationToken);
        __op.Start(IrohSys.iroh_endpoint_Endpoint_bind_N0(&IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Constructs a default <see cref="AWIroh.Endpoint.Endpoint"/> using the provided <c>Preset</c> and binds it immediately.
    /// </summary>
    public static unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.Endpoint> Bind(global::AWIroh.Endpoint.Presets.N0DisableRelay @preset, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.Endpoint>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_iroh_endpoint_Endpoint_ptr_iroh_endpoint_BindError*)__r;
            return IrohSys.Take_awiroh_Result_iroh_endpoint_Endpoint_ptr_iroh_endpoint_BindError(ref __v);
        }, cancellationToken);
        __op.Start(IrohSys.iroh_endpoint_Endpoint_bind_N0DisableRelay(&IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Constructs a default <see cref="AWIroh.Endpoint.Endpoint"/> using the provided <c>Preset</c> and binds it immediately.
    /// </summary>
    public static unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.Endpoint> Bind(global::AWIroh.Endpoint.Presets.PresetAdapter @preset, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.Endpoint>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_iroh_endpoint_Endpoint_ptr_iroh_endpoint_BindError*)__r;
            return IrohSys.Take_awiroh_Result_iroh_endpoint_Endpoint_ptr_iroh_endpoint_BindError(ref __v);
        }, cancellationToken);
        var __a_preset = @preset.ToSys();
        __op.Start(IrohSys.iroh_endpoint_Endpoint_bind_PresetAdapter(&__a_preset, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Sets the list of accepted ALPN protocols.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Ordering matters for protocol negotiation. When an incoming connection offers multiple ALPNs, the first matching ALPN will be chosen. This means that <c>alpns</c> should be ordered such that the preferred protocols come first.
    /// </para>
    /// <para>
    /// This will only affect new incoming connections. Note that this *overrides* the current list of ALPNs.
    /// </para>
    /// <para>
    /// If the endpoint is closed, this method will log a warning and ignore the request to set new ALPNs.
    /// </para>
    /// </remarks>
    public unsafe void SetAlpns(byte[][] @alpns)
    {
        using var __a = new IrohSys.Arena();
        var __a_alpns = IrohSys.ToSys_awiroh_Vec_awiroh_Vec_byte(@alpns, __a);
        IrohSys.iroh_endpoint_Endpoint_set_alpns(Ptr, &__a_alpns);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Removes the configuration from the <see cref="AWIroh.RelayMap"/> for the provided <see cref="AWIroh.RelayUrl"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Returns any existing configuration if it exists. Will also return <c>None</c> if the endpoint is closed.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task<global::AWIroh.RelayConfig?> RemoveRelay(global::AWIroh.RelayUrl @relay, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.RelayConfig?>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Option_iroh_RelayConfig*)__r;
            return IrohSys.Take_awiroh_Option_iroh_RelayConfig(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_endpoint_Endpoint_remove_relay(Ptr, __op.Keep(@relay).Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Adds an external address on which this endpoint is directly reachable.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This address will be advertised to peers together with any discovered external addresses and will be used in NAT traversal and to establish direct connections.
    /// </para>
    /// <para>
    /// See also <c>Builder.ExternalAddr</c> for setting addresses at build time.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task AddExternalAddr(global::System.Net.IPEndPoint @addr, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<object?>(static __r =>
        {
            return null;
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_endpoint_Endpoint_add_external_addr(Ptr, IrohSys.FromIPEndPoint(@addr), &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Removes a configured external address. Returns <c>true</c> if it was present.
    /// </summary>
    public unsafe global::System.Threading.Tasks.Task<bool> RemoveExternalAddr(global::System.Net.IPEndPoint @addr, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<bool>(static __r =>
        {
            ref var __v = ref *(bool*)__r;
            return __v;
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_endpoint_Endpoint_remove_external_addr(Ptr, IrohSys.FromIPEndPoint(@addr), &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Connects to a remote <see cref="AWIroh.Endpoint.Endpoint"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A value that can be converted into an <see cref="AWIroh.EndpointAddr"/> is required. This can be either an <see cref="AWIroh.EndpointAddr"/> or an <c>EndpointId</c>.
    /// </para>
    /// <para>
    /// The <see cref="AWIroh.EndpointAddr"/> must contain the <c>EndpointId</c> to dial and may also contain a <see cref="AWIroh.RelayUrl"/> and direct addresses. If direct addresses are provided, they will be used to try and establish a direct connection without involving a relay server.
    /// </para>
    /// <para>
    /// If neither a <see cref="AWIroh.RelayUrl"/> or direct addresses are configured in the <see cref="AWIroh.EndpointAddr"/> it may still be possible a connection can be established.  This depends on which, if any, <c>AddressLookup</c>s were configured using <see cref="AWIroh.Endpoint.Builder"/>.  The Address Lookup service will also be used if the remote endpoint is not reachable on the provided direct addresses and there is no <see cref="AWIroh.RelayUrl"/>.
    /// </para>
    /// <para>
    /// If addresses or relay servers are neither provided nor can be discovered, the connection attempt will fail with an error.
    /// </para>
    /// <para>
    /// The <c>alpn</c>, or application-level protocol identifier, is also required. The remote endpoint must support this <c>alpn</c>, otherwise the connection attempt will fail with an error.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.Connection> Connect(global::AWIroh.EndpointAddr @endpoint_addr, global::System.ReadOnlyMemory<byte> @alpn, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.Connection>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_iroh_endpoint_Connection_ptr_iroh_endpoint_ConnectError*)__r;
            return IrohSys.Take_awiroh_Result_iroh_endpoint_Connection_ptr_iroh_endpoint_ConnectError(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        var __a_endpoint_addr = @endpoint_addr.ToSys(__a);
        byte* __a_alpn = __op.Pin(@alpn);
        __op.Start(IrohSys.iroh_endpoint_Endpoint_connect(Ptr, &__a_endpoint_addr, __a_alpn, (nuint)@alpn.Length, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Starts a connection attempt with a remote <see cref="AWIroh.Endpoint.Endpoint"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Like <c>Endpoint.Connect</c> (see also its docs for general details), but allows for a more advanced connection setup with more customization in two aspects:
    /// </para>
    /// <list type="number">
    /// <item><description>The returned future resolves to a <see cref="AWIroh.Endpoint.Connecting"/>, which can be further processed into a <see cref="AWIroh.Endpoint.Connection"/> by awaiting, or alternatively allows connecting with 0-RTT via <c>Connecting.Into0rtt</c>. **Note:** Please read the documentation for <c>into_0rtt</c> carefully to assess security concerns.</description></item>
    /// <item><description>The <see cref="AWIroh.Endpoint.QuicTransportConfig"/> for the connection can be modified via the provided <see cref="AWIroh.Endpoint.ConnectOptions"/>. **Note:** Please be aware that changing transport config settings may have adverse effects on establishing and maintaining direct connections.  Carefully test settings you use and consider this currently as still rather experimental.</description></item>
    /// </list>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.Connecting> ConnectWithOpts(global::AWIroh.EndpointAddr @endpoint_addr, global::System.ReadOnlyMemory<byte> @alpn, global::AWIroh.Endpoint.ConnectOptions @options, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.Connecting>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_iroh_endpoint_Connecting_ptr_iroh_endpoint_ConnectWithOptsError*)__r;
            return IrohSys.Take_awiroh_Result_iroh_endpoint_Connecting_ptr_iroh_endpoint_ConnectWithOptsError(ref __v);
        }, cancellationToken);
        __op.Keep(this);
        var __a_endpoint_addr = @endpoint_addr.ToSys(__a);
        byte* __a_alpn = __op.Pin(@alpn);
        __op.Start(IrohSys.iroh_endpoint_Endpoint_connect_with_opts(Ptr, &__a_endpoint_addr, __a_alpn, (nuint)@alpn.Length, @options.Release(), &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Accepts an incoming connection on the endpoint.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Only connections with the ALPNs configured in <c>Builder.Alpns</c> will be accepted. If multiple ALPNs have been configured the ALPN can be inspected before accepting the connection using <c>Connecting.Alpn</c>.
    /// </para>
    /// <para>
    /// The returned future will yield <c>None</c> if the endpoint is closed by calling <c>Endpoint.Close</c>.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.Incoming?> Accept(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.Incoming?>(static __r =>
        {
            ref var __v = ref *(IrohSys.iroh_endpoint_Incoming**)__r;
            return (__v == null ? null : global::AWIroh.Endpoint.Incoming.Take(ref __v));
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_endpoint_Endpoint_accept(Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Returns the secret_key of this endpoint.
    /// </summary>
    public unsafe global::AWIroh.SecretKey SecretKey()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Endpoint_secret_key(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.SecretKey.Take(ref __r);
    }

    /// <summary>
    /// Returns the endpoint id of this endpoint.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This ID is the unique addressing information of this endpoint and other peers must know it to be able to connect to this endpoint.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.PublicKey Id()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Endpoint_id(Ptr);
        IrohSys.CheckPanic();
        return new global::AWIroh.PublicKey(__r);
    }

    /// <summary>
    /// Returns the current <see cref="AWIroh.EndpointAddr"/>. As long as the endpoint was able to bind to a network interface, some local addresses will be available.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The state of other fields depends on the state of networking and connectivity. Use the <c>Endpoint.Online</c> method to ensure that the endpoint is considered "online" (has contacted a relay server) before calling this method, if you want to ensure that the <c>EndpointAddr</c> will contain enough information to allow this endpoint to be dialable by a remote endpoint over the internet.
    /// </para>
    /// <para>
    /// You can use the <c>Endpoint.WatchAddr</c> method to get updates when the <c>EndpointAddr</c> changes.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.EndpointAddr Addr()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Endpoint_addr(Ptr);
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
    /// Returns a <c>Watcher</c> for the current <see cref="AWIroh.EndpointAddr"/> for this endpoint.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The observed <see cref="AWIroh.EndpointAddr"/> will have the current <see cref="AWIroh.RelayUrl"/> and direct addresses.
    /// </para>
    /// <code>
    /// use iroh::{Endpoint, Watcher, endpoint::presets};
    ///
    /// let endpoint = Endpoint::builder(presets::N0)
    ///     .alpns(vec![b"my-alpn".to_vec()])
    ///     .bind()
    ///     .await?;
    /// let endpoint_addr = endpoint.watch_addr().get();
    /// </code>
    /// <para>
    /// The <c>Endpoint.Online</c> method can be used as a convenience method to understand if the endpoint has ever been considered "online". But after that initial call to <c>Endpoint.Online</c>, to understand if your endpoint is no longer able to be connected to by endpoints outside of the private or local network, watch for changes in its <see cref="AWIroh.EndpointAddr"/>. If there are no <c>addrs</c> in the <see cref="AWIroh.EndpointAddr"/>, you may not be dialable by other endpoints on the internet.
    /// </para>
    /// <para>
    /// The <c>EndpointAddr</c> will change as:
    /// </para>
    /// <list type="bullet">
    /// <item><description>network conditions change</description></item>
    /// <item><description>the endpoint connects to a relay server</description></item>
    /// <item><description>the endpoint changes its preferred relay server</description></item>
    /// <item><description>more addresses are discovered for this endpoint</description></item>
    /// </list>
    /// <para>
    /// <b>Closing behavior</b>
    /// </para>
    /// <para>
    /// The returned watcher only becomes disconnected once the last clone of the <see cref="AWIroh.Endpoint.Endpoint"/> is dropped. Closing the endpoint does not disconnect the watcher. Thus, a stream created via <c>Watcher.Stream</c> only terminates once the endpoint is fully dropped. To stop a task that loops over a watcher stream once the endpoint stops, combine with <c>closed</c>:
    /// </para>
    /// <code>
    /// let endpoint = Endpoint::bind(presets::N0).await?;
    /// // We want to watch address changes in a different task, and stop our task
    /// // once the endpoint stops.
    /// let mut addr_stream = endpoint.watch_addr().stream();
    /// let endpoint_closed = endpoint.closed();
    /// tokio::spawn(endpoint_closed.run_until(async move {
    ///     while let Some(addr) = addr_stream.next().await {
    ///         info!("our address changed: {addr:?}");
    ///     }
    ///     info!("endpoint closed");
    /// }));
    /// // Do fancy things, then close the endpoint.
    /// // Our task above will stop even if there are still clones of `Endpoint` alive somewhere.
    /// endpoint.close().await;
    /// </code>
    /// </remarks>
    public unsafe global::AWIroh.Watcher<global::AWIroh.EndpointAddr> WatchAddr()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Endpoint_watch_addr(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Watcher_iroh_EndpointAddr.Take(ref __r);
    }

    /// <summary>
    /// A convenience method that waits for the endpoint to be considered "online".
    /// </summary>
    /// <remarks>
    /// <para>
    /// This currently means at least one relay server has completed its connection handshake (i.e. the endpoint is registered and reachable via that relay). Merely selecting a relay URL is not sufficient.
    /// </para>
    /// <para>
    /// If no relays are configured, this will pend forever.
    /// </para>
    /// <para>
    /// This has no timeout, so if that is needed, you need to wrap it in a timeout. We recommend using a timeout close to <c>NET_REPORT_TIMEOUT</c>s, so you can be sure that at least one net report has been attempted.
    /// </para>
    /// <para>
    /// To understand if the endpoint has gone back "offline", you must use the <c>Endpoint.WatchAddr</c> method, to get information on the current relay and direct address information.
    /// </para>
    /// <para>
    /// In the common case where the endpoint's configured relay servers are only accessible via a wide area network (WAN) connection, this method will await indefinitely when the endpoint has no WAN connection. If you're writing an app that's designed to work without a WAN connection, defer any calls to <c>online</c> as long as possible, or avoid calling <c>online</c> entirely.
    /// </para>
    /// <para>
    /// The online method does not interact with <c>AddressLookup</c> services, which means that any Address Lookup that relies on a WAN connection is independent of the endpoint's online status.
    /// </para>
    /// <para>
    /// <b>Examples</b>
    /// </para>
    /// <code>
    /// // After this await returns, the endpoint is bound to a local socket.
    /// // It can be dialed, but almost certainly hasn't finished picking a
    /// // relay.
    /// let endpoint = Endpoint::bind(presets::N0).await?;
    ///
    /// // After this await returns we have a connection to at least one relay
    /// // and holepunching should work as expected.
    /// endpoint.online().await;
    /// </code>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task Online(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<object?>(static __r =>
        {
            return null;
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_endpoint_Endpoint_online(Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Returns a <c>Watcher</c> over the connection status of the endpoint's home relays.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The watched value has one entry per home relay whose URL is known, and is empty when no relays are configured or before the endpoint has selected a home relay from the list of configured relays. The watcher updates whenever any home relay's connection status changes. See <see cref="AWIroh.Endpoint.RelayStatus"/> for the information available on each entry.
    /// </para>
    /// <para>
    /// This may be used to observe connection failures to the home relay: <c>RelayStatus.LastError</c> reports the most recent error, while <c>RelayStatus.AuthDeniedReason</c> and <c>RelayStatus.IsProtocolIncompatible</c> single out the relay server denying the endpoint's authentication and the relay supporting none of the relay protocol versions the endpoint offers.
    /// </para>
    /// <para>
    /// The returned watcher only becomes disconnected once the last clone of the <see cref="AWIroh.Endpoint.Endpoint"/> is dropped. Closing the endpoint does not disconnect the watcher. To stop a task once the endpoint stops, combine with <c>closed</c>.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Watcher<global::AWIroh.Endpoint.RelayStatus[]> HomeRelayStatus()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Endpoint_home_relay_status(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr.Take(ref __r);
    }

    /// <summary>
    /// Returns a <c>Watcher</c> for any net report runs from this <see cref="AWIroh.Endpoint.Endpoint"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// &lt;div class="warning"&gt;
    /// </para>
    /// <para>
    /// This API is unstable and gated behind the <c>unstable-net-report</c> feature. It is not covered by semantic versioning guarantees and may change in any release without a major version bump.
    /// </para>
    /// <para>
    /// &lt;/div&gt;
    /// </para>
    /// <para>
    /// A net report checks the network conditions of the <see cref="AWIroh.Endpoint.Endpoint"/>, such as whether it is connected to the internet via IPv4 and/or IPv6, its NAT status, its latency to the relay servers, and its public addresses.
    /// </para>
    /// <para>
    /// The <see cref="AWIroh.Endpoint.Endpoint"/> continuously runs net reports to monitor if network conditions have changed. This <c>Watcher</c> will return the latest net report.
    /// </para>
    /// <para>
    /// When issuing the first call to this method the first report might still be underway, in this case the <c>Watcher</c> might not be initialized with <c>Some</c> value yet.  Once the net report has been successfully run, the <c>Watcher</c> will always return <c>Some</c> immediately, which is the most recently run net report.
    /// </para>
    /// <para>
    /// The returned watcher only becomes disconnected once the last clone of the <see cref="AWIroh.Endpoint.Endpoint"/> is dropped. Closing the endpoint does not disconnect the watcher. Thus, a stream created via <c>Watcher.Stream</c> only terminates once the endpoint stops. If you want to stop a task once the endpoint stops combine with <c>closed</c>.
    /// </para>
    /// <para>
    /// <b>Examples</b>
    /// </para>
    /// <para>
    /// To get the first report use <c>Watcher.Initialized</c>:
    /// </para>
    /// <code>
    /// use iroh::{Endpoint, Watcher as _, endpoint::presets};
    ///
    /// let ep = Endpoint::bind(presets::N0).await.unwrap();
    /// let _report = ep.net_report().initialized().await;
    /// </code>
    /// </remarks>
    public unsafe global::AWIroh.Watcher<global::AWIroh.UnstableNetReport.NetReport?> NetReport()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Endpoint_net_report(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Watcher_awiroh_Option_iroh_unstable_net_report_NetReport.Take(ref __r);
    }

    /// <summary>
    /// Returns the local socket addresses on which the underlying sockets are bound.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The <see cref="AWIroh.Endpoint.Endpoint"/> always binds on an IPv4 address and also tries to bind on an IPv6 address if available.
    /// </para>
    /// </remarks>
    public unsafe global::System.Net.IPEndPoint[] BoundSockets()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Endpoint_bound_sockets(Ptr);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Vec_std_net_SocketAddr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Vec_std_net_SocketAddr(&__r);
        }
    }

    /// <summary>
    /// Returns the DNS resolver used in this <see cref="AWIroh.Endpoint.Endpoint"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Errors</b>
    /// </para>
    /// <para>
    /// Returns an <c>EndpointError::Closed</c> error if the endpoint is closed.
    /// </para>
    /// <para>
    /// See <c>Builder.DnsResolver</c>.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Dns.DnsResolver DnsResolver()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Endpoint_dns_resolver(Ptr);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_dns_DnsResolver_ptr_iroh_endpoint_EndpointError(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_dns_DnsResolver_ptr_iroh_endpoint_EndpointError(&__r);
        }
    }

    /// <summary>
    /// Returns the Address Lookup service, if configured.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Errors</b>
    /// </para>
    /// <para>
    /// Returns a <c>EndpointError::Closed</c> error if the endpoint is closed.
    /// </para>
    /// <para>
    /// See <see cref="AWIroh.Endpoint.Builder"/>.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.AddressLookup.AddressLookupServices AddressLookup()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Endpoint_address_lookup(Ptr);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_address_lookup_AddressLookupServices_ptr_iroh_endpoint_EndpointError(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_address_lookup_AddressLookupServices_ptr_iroh_endpoint_EndpointError(&__r);
        }
    }

    /// <summary>
    /// Returns metrics collected for this endpoint.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The endpoint internally collects various metrics about its operation. The returned <see cref="AWIroh.Metrics.EndpointMetrics"/> struct contains all of these metrics.
    /// </para>
    /// <para>
    /// You can access individual metrics directly by using the public fields:
    /// </para>
    /// <code>
    /// let endpoint = Endpoint::bind(presets::N0).await?;
    /// assert_eq!(endpoint.metrics().socket.recv_datagrams.get(), 0);
    /// </code>
    /// <para>
    /// <see cref="AWIroh.Metrics.EndpointMetrics"/> implements <c>MetricsGroupSet</c>, and each field implements <c>MetricsGroup</c>. These traits provide methods to iterate over the groups in the set, and over the individual metrics in each group, without having to access each field manually. With these methods, it is straightforward to collect all metrics into a map or push their values to a metrics collector.
    /// </para>
    /// <para>
    /// For example, the following snippet collects all metrics into a map:
    /// </para>
    /// <code>
    /// let endpoint = Endpoint::bind(presets::N0).await?;
    /// let metrics: BTreeMap&lt;String, MetricValue&gt; = endpoint
    ///     .metrics()
    ///     .iter()
    ///     .map(|(group, metric)| {
    ///         let name = [group, metric.name()].join(":");
    ///         (name, metric.value())
    ///     })
    ///     .collect();
    ///
    /// assert_eq!(metrics["socket:recv_datagrams"], MetricValue::Counter(0));
    /// </code>
    /// <para>
    /// The metrics can also be encoded into the OpenMetrics text format, as used by Prometheus. To do so, use the <c>IrohMetrics.Registry</c>, add the endpoint metrics to the registry with <c>Registry::register_all</c>, and encode the metrics to a string with <c>encode_openmetrics_to_string</c>:
    /// </para>
    /// <code>
    /// let endpoint = Endpoint::bind(presets::N0).await?;
    /// let mut registry = Registry::default();
    /// registry.register_all(endpoint.metrics());
    /// let s = registry.encode_openmetrics_to_string()?;
    /// assert!(s.contains(r#"TYPE socket_recv_datagrams counter"#));
    /// assert!(s.contains(r#"socket_recv_datagrams_total 0"#));
    /// </code>
    /// <para>
    /// Through a registry, you can also add labels or prefixes to metrics with <c>Registry::sub_registry_with_label</c> or <c>Registry::sub_registry_with_prefix</c>. Furthermore, <c>IrohMetrics.Service</c> provides functions to easily start services to serve the metrics with a HTTP server, dump them to a file, or push them to a Prometheus gateway.
    /// </para>
    /// <para>
    /// For example, the following snippet launches an HTTP server that serves the metrics in the OpenMetrics text format:
    /// </para>
    /// <code>
    /// // Create a registry, wrapped in a read-write lock so that we can register and serve
    /// // the metrics independently.
    /// let registry = Arc::new(RwLock::new(Registry::default()));
    /// // Spawn an OpenMetrics HTTP server backed by the registry.
    /// let addr = "0.0.0.0:9100".parse().unwrap();
    /// let metrics_server = iroh_metrics::service::MetricsServer::spawn(addr, registry.clone())
    ///     .await
    ///     .std_context("spawn metrics server")?;
    ///
    /// // Spawn an endpoint and add the metrics to the registry.
    /// let endpoint = Endpoint::bind(presets::N0).await?;
    /// registry.write().unwrap().register_all(endpoint.metrics());
    ///
    /// // Fetch the metrics via HTTP.
    /// let res = reqwest::get("http://localhost:9100/metrics")
    ///     .await
    ///     .std_context("get")?
    ///     .text()
    ///     .await
    ///     .std_context("text")?;
    ///
    /// assert!(res.contains(r#"TYPE socket_recv_datagrams counter"#));
    /// assert!(res.contains(r#"socket_recv_datagrams_total 0"#));
    /// </code>
    /// </remarks>
    public unsafe global::AWIroh.Metrics.EndpointMetrics Metrics()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Endpoint_metrics(Ptr);
        IrohSys.CheckPanic();
        return new global::AWIroh.Metrics.EndpointMetrics(__r);
    }

    /// <summary>
    /// Returns addressing information about a recently used remote endpoint.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The returned <see cref="AWIroh.Endpoint.RemoteInfo"/> contains a list of all transport addresses for the remote that we know about. This is a snapshot in time and not a watcher.
    /// </para>
    /// <para>
    /// Returns <c>None</c> if the endpoint doesn't have information about the remote or if the endpoint is closed. When remote endpoints are no longer used, our endpoint will keep information around for a little while, and then drop it. Afterwards, this will return <c>None</c>.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.RemoteInfo?> RemoteInfo(global::AWIroh.PublicKey @endpoint_id, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.RemoteInfo?>(static __r =>
        {
            ref var __v = ref *(IrohSys.iroh_endpoint_RemoteInfo**)__r;
            return (__v == null ? null : global::AWIroh.Endpoint.RemoteInfo.Take(ref __v));
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_endpoint_Endpoint_remote_info(Ptr, @endpoint_id.inner, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Notifies the system of potential network changes.
    /// </summary>
    /// <remarks>
    /// <para>
    /// On many systems iroh is able to detect network changes by itself, however some systems like android do not expose this functionality to native code. Android does however provide this functionality to Java code.  This function allows for notifying iroh of any potential network changes like this.
    /// </para>
    /// <para>
    /// Even when the network did not change, or iroh was already able to detect the network change itself, there is no harm in calling this function.
    /// </para>
    /// <para>
    /// If the endpoint is closed, this method will log a warning and ignore the request.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task NetworkChange(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<object?>(static __r =>
        {
            return null;
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_endpoint_Endpoint_network_change(Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Sets the initial user-defined data to be published in Address Lookups for this endpoint.
    /// </summary>
    /// <remarks>
    /// <para>
    /// If the user-defined data passed to this function is different to the previous one, the endpoint will republish its endpoint info to the configured Address Lookups.
    /// </para>
    /// <para>
    /// See also <c>Builder.UserDataForAddressLookup</c> for setting an initial value when building the endpoint.
    /// </para>
    /// <para>
    /// If the endpoint is closed, this method will log a warning and ignore the request.
    /// </para>
    /// </remarks>
    public unsafe void SetUserDataForAddressLookup(global::AWIroh.EndpointInfo.UserData? @user_data)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Endpoint_set_user_data_for_address_lookup(Ptr, (@user_data == null ? null : __a.Keep(@user_data).Ptr));
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Closes the QUIC endpoint and the socket.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This will close any remaining open <see cref="AWIroh.Endpoint.Connection"/>s with an error code of <c>0</c> and an empty reason.  Though it is best practice to close those explicitly before with a custom error code and reason.
    /// </para>
    /// <para>
    /// It will then make a best effort to wait for all close notifications to be acknowledged by the peers, re-transmitting them if needed. This ensures the peers are aware of the closed connections instead of having to wait for a timeout on the connection. Once all connections are closed or timed out, the future finishes.
    /// </para>
    /// <para>
    /// The maximum time-out that this future will wait for depends on QUIC transport configurations of non-drained connections at the time of calling, and their current estimates of round trip time. With default parameters and a conservative estimate of round trip time, this call's future should take 3 seconds to resolve in cases of bad connectivity or failed connections. In the usual case, this call's future should return much more quickly.
    /// </para>
    /// <para>
    /// It is highly recommended you *do* wait for this close call to finish, if possible. Not doing so will make connections that were still open while closing the endpoint time out on the remote end. Thus remote ends will assume connections to have failed even if all application data was transmitted successfully.
    /// </para>
    /// <para>
    /// Note: Someone used to closing TCP sockets might wonder why it is necessary to wait for timeouts when closing QUIC endpoints, while they don't have to do this for TCP sockets. This is due to QUIC and its acknowledgments being implemented in user-land, while TCP sockets usually get closed and drained by the operating system in the kernel during the "Time-Wait" period of the TCP socket.
    /// </para>
    /// <para>
    /// Be aware however that the underlying UDP sockets are only closed once all clones of the respective <see cref="AWIroh.Endpoint.Endpoint"/> are dropped.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task Close(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<object?>(static __r =>
        {
            return null;
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_endpoint_Endpoint_close(Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    /// <summary>
    /// Check if this endpoint is still alive, or already closed.
    /// </summary>
    public unsafe bool IsClosed()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Endpoint_is_closed(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Returns a future that resolves once the endpoint closes.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The returned future does not contain a clone or reference to the <see cref="AWIroh.Endpoint.Endpoint"/>, so keeping the returned future alive does not prevent the endpoint from being dropped.
    /// </para>
    /// <para>
    /// To run a task and stop it once the endpoint closes, you can use <c>EndpointClosed.RunUntil</c>:
    /// </para>
    /// <code>
    /// let endpoint = Endpoint::bind(presets::N0).await?;
    /// tokio::spawn(endpoint.closed().run_until(async move {
    ///     // the future will be aborted once the endpoint closes.
    /// }));
    /// </code>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.EndpointClosed Closed()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Endpoint_closed(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.EndpointClosed.Take(ref __r);
    }

    /// <summary>
    /// Create a <see cref="AWIroh.Endpoint.ServerConfigBuilder"/> for this endpoint that includes the given alpns.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Use the <see cref="AWIroh.Endpoint.ServerConfigBuilder"/> to customize the <see cref="AWIroh.Endpoint.ServerConfig"/> connection configuration for a connection accepted using the <c>Incoming.AcceptWith</c> method.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.ServerConfigBuilder CreateServerConfigBuilder(byte[][] @alpns)
    {
        using var __a = new IrohSys.Arena();
        var __a_alpns = IrohSys.ToSys_awiroh_Vec_awiroh_Vec_byte(@alpns, __a);
        var __r = IrohSys.iroh_endpoint_Endpoint_create_server_config_builder(Ptr, &__a_alpns);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.ServerConfigBuilder.Take(ref __r);
    }

    public unsafe global::AWIroh.Endpoint.Endpoint Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Endpoint_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Endpoint.Take(ref __r);
    }
}

/// <summary>
/// Options for the <c>Endpoint.ConnectWithOpts</c> function.
/// </summary>
public sealed unsafe partial class ConnectOptions : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal ConnectOptions(IrohSys.iroh_endpoint_ConnectOptions* handle)
    {
        this.handle = (nint)handle;
    }

    ~ConnectOptions()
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
            IrohSys.iroh_endpoint_ConnectOptions_free((IrohSys.iroh_endpoint_ConnectOptions*)h);
    }

    internal IrohSys.iroh_endpoint_ConnectOptions* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(ConnectOptions));
            return (IrohSys.iroh_endpoint_ConnectOptions*)h;
        }
    }

    internal IrohSys.iroh_endpoint_ConnectOptions* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This ConnectOptions is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(ConnectOptions));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_ConnectOptions*)h;
    }

    internal static global::AWIroh.Endpoint.ConnectOptions Take(ref IrohSys.iroh_endpoint_ConnectOptions* p)
    {
        var r = new global::AWIroh.Endpoint.ConnectOptions(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.ConnectOptions Borrow(IrohSys.iroh_endpoint_ConnectOptions* p)
    {
        var r = new global::AWIroh.Endpoint.ConnectOptions(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Initializes new connection options.
    /// </summary>
    /// <remarks>
    /// <para>
    /// By default, the connection will use the same options as <c>Endpoint.Connect</c>, e.g. a default <see cref="AWIroh.Endpoint.QuicTransportConfig"/>.
    /// </para>
    /// </remarks>
    public static unsafe global::AWIroh.Endpoint.ConnectOptions New()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_ConnectOptions_new();
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.ConnectOptions.Take(ref __r);
    }

    /// <summary>
    /// Sets the QUIC transport config options for this connection.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.ConnectOptions WithTransportConfig(global::AWIroh.Endpoint.QuicTransportConfig @transport_config)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_ConnectOptions_with_transport_config(Release(), @transport_config.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.ConnectOptions.Take(ref __r);
    }

    /// <summary>
    /// Sets <see href="https://en.wikipedia.org/wiki/Application-Layer_Protocol_Negotiation">ALPN</see> identifiers that should be signaled as supported on connection, *in addition* to the main <see href="https://en.wikipedia.org/wiki/Application-Layer_Protocol_Negotiation">ALPN</see> identifier used in <c>Endpoint.ConnectWithOpts</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This allows connecting to servers that may only support older versions of your protocol. In this case, you would add the older <see href="https://en.wikipedia.org/wiki/Application-Layer_Protocol_Negotiation">ALPN</see> identifiers with this function.
    /// </para>
    /// <para>
    /// You'll know the final negotiated <see href="https://en.wikipedia.org/wiki/Application-Layer_Protocol_Negotiation">ALPN</see> identifier once your connection was established using <c>Connection.Alpn</c>, or even slightly earlier in the handshake by using <c>Connecting.Alpn</c>. The negotiated <see href="https://en.wikipedia.org/wiki/Application-Layer_Protocol_Negotiation">ALPN</see> identifier may be any of the <see href="https://en.wikipedia.org/wiki/Application-Layer_Protocol_Negotiation">ALPN</see> identifiers in this list or the main <see href="https://en.wikipedia.org/wiki/Application-Layer_Protocol_Negotiation">ALPN</see> used in <c>Endpoint.ConnectWithOpts</c>.
    /// </para>
    /// <para>
    /// The <see href="https://en.wikipedia.org/wiki/Application-Layer_Protocol_Negotiation">ALPN</see> identifier order on the connect side doesn't matter, since it's the accept side that determines the protocol.
    /// </para>
    /// <para>
    /// For setting the supported <see href="https://en.wikipedia.org/wiki/Application-Layer_Protocol_Negotiation">ALPN</see> identifiers on the accept side, see the endpoint builder's <c>Builder.Alpns</c> function.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.ConnectOptions WithAdditionalAlpns(byte[][] @alpns)
    {
        using var __a = new IrohSys.Arena();
        var __a_alpns = IrohSys.ToSys_awiroh_Vec_awiroh_Vec_byte(@alpns, __a);
        var __r = IrohSys.iroh_endpoint_ConnectOptions_with_additional_alpns(Release(), &__a_alpns);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.ConnectOptions.Take(ref __r);
    }

    public static unsafe global::AWIroh.Endpoint.ConnectOptions Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_ConnectOptions_default();
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.ConnectOptions.Take(ref __r);
    }

    public unsafe global::AWIroh.Endpoint.ConnectOptions Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_ConnectOptions_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.ConnectOptions.Take(ref __r);
    }
}

/// <summary>
/// Future returned from <c>Endpoint.Closed</c>.
/// </summary>
public sealed unsafe partial class EndpointClosed : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal EndpointClosed(IrohSys.iroh_endpoint_EndpointClosed* handle)
    {
        this.handle = (nint)handle;
    }

    ~EndpointClosed()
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
            IrohSys.iroh_endpoint_EndpointClosed_free((IrohSys.iroh_endpoint_EndpointClosed*)h);
    }

    internal IrohSys.iroh_endpoint_EndpointClosed* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(EndpointClosed));
            return (IrohSys.iroh_endpoint_EndpointClosed*)h;
        }
    }

    internal IrohSys.iroh_endpoint_EndpointClosed* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This EndpointClosed is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(EndpointClosed));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_EndpointClosed*)h;
    }

    internal static global::AWIroh.Endpoint.EndpointClosed Take(ref IrohSys.iroh_endpoint_EndpointClosed* p)
    {
        var r = new global::AWIroh.Endpoint.EndpointClosed(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.EndpointClosed Borrow(IrohSys.iroh_endpoint_EndpointClosed* p)
    {
        var r = new global::AWIroh.Endpoint.EndpointClosed(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    public unsafe global::System.Threading.Tasks.Task Await(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<object?>(static __r =>
        {
            return null;
        }, cancellationToken);
        __op.Start(IrohSys.iroh_endpoint_EndpointClosed_await(Release(), &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    public global::System.Runtime.CompilerServices.TaskAwaiter GetAwaiter()
    {
        return Await().GetAwaiter();
    }
}

/// <summary>
/// Connection status of a single home relay.
/// </summary>
/// <remarks>
/// <para>
/// Observed via <c>Endpoint.HomeRelayStatus</c>.
/// </para>
/// </remarks>
public sealed unsafe partial class RelayStatus : global::System.IDisposable, global::System.IEquatable<global::AWIroh.Endpoint.RelayStatus>
{
    private nint handle;
    private bool borrowed;

    internal RelayStatus(IrohSys.iroh_endpoint_RelayStatus* handle)
    {
        this.handle = (nint)handle;
    }

    ~RelayStatus()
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
            IrohSys.iroh_endpoint_RelayStatus_free((IrohSys.iroh_endpoint_RelayStatus*)h);
    }

    internal IrohSys.iroh_endpoint_RelayStatus* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(RelayStatus));
            return (IrohSys.iroh_endpoint_RelayStatus*)h;
        }
    }

    internal IrohSys.iroh_endpoint_RelayStatus* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This RelayStatus is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(RelayStatus));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_RelayStatus*)h;
    }

    internal static global::AWIroh.Endpoint.RelayStatus Take(ref IrohSys.iroh_endpoint_RelayStatus* p)
    {
        var r = new global::AWIroh.Endpoint.RelayStatus(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.RelayStatus Borrow(IrohSys.iroh_endpoint_RelayStatus* p)
    {
        var r = new global::AWIroh.Endpoint.RelayStatus(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Returns the URL of the home relay.
    /// </summary>
    public unsafe global::AWIroh.RelayUrl Url()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_RelayStatus_url(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.RelayUrl.Take(ref __r);
    }

    /// <summary>
    /// Returns <c>true</c> if the endpoint is connected to the relay.
    /// </summary>
    public unsafe bool IsConnected()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_RelayStatus_is_connected(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Returns the most recent connection error.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Returns <c>None</c> when the relay is connected, or when the endpoint has not yet observed a failed connection attempt.
    /// </para>
    /// <para>
    /// The error is meant to be logged or displayed, not matched on: it is an <c>AnyError</c> wrapping a chain of private error types, none of which are covered by semver guarantees. Use <c>AuthDeniedReason</c> and <c>IsProtocolIncompatible</c> to distinguish the failures that usually call for a different reaction than retrying.
    /// </para>
    /// </remarks>
    public unsafe string? LastError()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_RelayStatus_last_error(Ptr);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Option_awiroh_String(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Option_awiroh_String(&__r);
        }
    }

    /// <summary>
    /// Returns the reason if the relay server denied our authentication.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Unlike most connection failures, this one will not usually resolve itself. The endpoint keeps retrying with a backoff, but it presents the same credentials every time, so unless the relay's access policy changes it will keep being denied and <c>Endpoint.Online</c> will never resolve. An application that configures a relay auth token should surface this to the user rather than wait to come online.
    /// </para>
    /// <para>
    /// The returned string is the reason reported by the relay server. It is meant to be human-readable, don't attempt to match on it.
    /// </para>
    /// <para>
    /// Returns <c>None</c> when the relay is connected, when no connection attempt has failed yet, or when the last failure had another cause.
    /// </para>
    /// <code>
    /// use iroh::{Endpoint, Watcher, endpoint::presets};
    /// use n0_future::StreamExt;
    ///
    /// let endpoint = Endpoint::builder(presets::Minimal).bind().await?;
    /// let mut status = endpoint.home_relay_status().stream();
    /// while let Some(relays) = status.next().await {
    ///     for relay in relays {
    ///         if let Some(reason) = relay.auth_denied_reason() {
    ///             println!("{}: authentication denied ({reason})", relay.url());
    ///         }
    ///     }
    /// }
    /// </code>
    /// </remarks>
    public unsafe string? AuthDeniedReason()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_RelayStatus_auth_denied_reason(Ptr);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Option_awiroh_String(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Option_awiroh_String(&__r);
        }
    }

    /// <summary>
    /// Returns <c>true</c> if the relay server supports none of the relay protocol versions this endpoint offers.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The endpoint offers the versions at or above <c>Builder.MinRelayProtocolVersion</c>. The relay may not support that minimum yet, or it may no longer accept the versions this endpoint supports. Like <c>AuthDeniedReason</c>, this will not usually resolve itself: the endpoint keeps retrying with a backoff, but only changing the relay or this endpoint lets it connect.
    /// </para>
    /// <para>
    /// Relay servers report this since iroh-relay 1.6.0. Older relays reject such a connection with an unspecific error, which only <c>LastError</c> reports.
    /// </para>
    /// <para>
    /// <c>wasm_browser</c> builds never return <c>true</c> because the browser WebSocket API hides the HTTP status. The failure surfaces instead as <c>ConnectError::Websocket</c>.
    /// </para>
    /// </remarks>
    public unsafe bool IsProtocolIncompatible()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_RelayStatus_is_protocol_incompatible(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    public unsafe global::AWIroh.Endpoint.RelayStatus Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_RelayStatus_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.RelayStatus.Take(ref __r);
    }

    public bool Equals(global::AWIroh.Endpoint.RelayStatus? other)
    {
        return other is not null && EqualsCore(other);
    }

    private unsafe bool EqualsCore(global::AWIroh.Endpoint.RelayStatus @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_RelayStatus_eq(Ptr, __a.Keep(@other).Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    public override bool Equals(object? obj)
    {
        return obj is global::AWIroh.Endpoint.RelayStatus other && Equals(other);
    }

    public static bool operator ==(global::AWIroh.Endpoint.RelayStatus? left, global::AWIroh.Endpoint.RelayStatus? right)
    {
        return left is null ? right is null : right is not null && left.Equals(right);
    }

    public static bool operator !=(global::AWIroh.Endpoint.RelayStatus? left, global::AWIroh.Endpoint.RelayStatus? right)
    {
        return !(left == right);
    }

    public override int GetHashCode()
    {
        return 0;
    }
}

/// <summary>
/// Configuration for the <c>Cubic</c> congestion controller
/// </summary>
public sealed unsafe partial class CubicConfig : global::System.IDisposable, global::AWIroh.Endpoint.ControllerFactory
{
    private nint handle;
    private bool borrowed;

    internal CubicConfig(IrohSys.iroh_endpoint_CubicConfig* handle)
    {
        this.handle = (nint)handle;
    }

    ~CubicConfig()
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
            IrohSys.iroh_endpoint_CubicConfig_free((IrohSys.iroh_endpoint_CubicConfig*)h);
    }

    internal IrohSys.iroh_endpoint_CubicConfig* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(CubicConfig));
            return (IrohSys.iroh_endpoint_CubicConfig*)h;
        }
    }

    internal IrohSys.iroh_endpoint_CubicConfig* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This CubicConfig is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(CubicConfig));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_CubicConfig*)h;
    }

    internal static global::AWIroh.Endpoint.CubicConfig Take(ref IrohSys.iroh_endpoint_CubicConfig* p)
    {
        var r = new global::AWIroh.Endpoint.CubicConfig(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.CubicConfig Borrow(IrohSys.iroh_endpoint_CubicConfig* p)
    {
        var r = new global::AWIroh.Endpoint.CubicConfig(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Default limit on the amount of outstanding data in bytes.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Recommended value: <c>min(10 * max_datagram_size, max(2 * max_datagram_size, 14720))</c>
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.CubicConfig InitialWindow(ulong @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_CubicConfig_initial_window(Ptr, @value);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.CubicConfig.Take(ref __r);
    }

    public unsafe global::AWIroh.Endpoint.CubicConfig Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_CubicConfig_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.CubicConfig.Take(ref __r);
    }

    public static unsafe global::AWIroh.Endpoint.CubicConfig Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_CubicConfig_default();
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.CubicConfig.Take(ref __r);
    }

    /// <summary>
    /// Construct a fresh <c>Controller</c>
    /// </summary>
    public unsafe global::AWIroh.Endpoint.DynController Build(global::System.TimeSpan @now, ushort @current_mtu)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_CubicConfig_ControllerFactory_build(Ptr, IrohSys.FromTimeSpan(@now), @current_mtu);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.DynController.Take(ref __r);
    }

    global::AWIroh.Endpoint.Controller global::AWIroh.Endpoint.ControllerFactory.Build(global::System.TimeSpan @now, ushort @current_mtu) => Build(@now, @current_mtu);
}

/// <summary>
/// The RFC8312 congestion controller, as widely used for TCP
/// </summary>
public sealed unsafe partial class Cubic : global::System.IDisposable, global::AWIroh.Endpoint.Controller
{
    private nint handle;
    private bool borrowed;

    internal Cubic(IrohSys.iroh_endpoint_Cubic* handle)
    {
        this.handle = (nint)handle;
    }

    ~Cubic()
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
            IrohSys.iroh_endpoint_Cubic_free((IrohSys.iroh_endpoint_Cubic*)h);
    }

    internal IrohSys.iroh_endpoint_Cubic* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(Cubic));
            return (IrohSys.iroh_endpoint_Cubic*)h;
        }
    }

    internal IrohSys.iroh_endpoint_Cubic* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This Cubic is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(Cubic));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_Cubic*)h;
    }

    internal static global::AWIroh.Endpoint.Cubic Take(ref IrohSys.iroh_endpoint_Cubic* p)
    {
        var r = new global::AWIroh.Endpoint.Cubic(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.Cubic Borrow(IrohSys.iroh_endpoint_Cubic* p)
    {
        var r = new global::AWIroh.Endpoint.Cubic(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Construct a state using the given <c>config</c> and current time <c>now</c>
    /// </summary>
    public static unsafe global::AWIroh.Endpoint.Cubic New(global::AWIroh.Endpoint.CubicConfig @config, global::System.TimeSpan @_now, ushort @current_mtu)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Cubic_new(__a.Keep(@config).Ptr, IrohSys.FromTimeSpan(@_now), @current_mtu);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Cubic.Take(ref __r);
    }

    public unsafe global::AWIroh.Endpoint.Cubic Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Cubic_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Cubic.Take(ref __r);
    }

    /// <summary>
    /// One or more packets were just sent
    /// </summary>
    public unsafe void OnSent(global::System.TimeSpan @now, ulong @bytes, ulong @largest_pn)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Cubic_Controller_on_sent(Ptr, IrohSys.FromTimeSpan(@now), @bytes, @largest_pn);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// One packet was just sent
    /// </summary>
    public unsafe void OnPacketSent(global::System.TimeSpan @now, ushort @bytes, ulong @pn)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Cubic_Controller_on_packet_sent(Ptr, IrohSys.FromTimeSpan(@now), @bytes, @pn);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// The connection had data to send but was blocked by the congestion window
    /// </summary>
    /// <remarks>
    /// <para>
    /// Reports the spec's <c>C.is_cwnd_limited</c> signal to the controller: the sender fully utilized the congestion window at this point in the current round trip.
    /// </para>
    /// </remarks>
    public unsafe void OnCwndLimited()
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Cubic_Controller_on_cwnd_limited(Ptr);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Packet deliveries were confirmed
    /// </summary>
    /// <remarks>
    /// <para>
    /// <c>app_limited</c> indicates whether the connection was blocked on outgoing application data prior to receiving these acknowledgements.
    /// </para>
    /// </remarks>
    public unsafe void OnAck(global::System.TimeSpan @now, global::System.TimeSpan @sent, ulong @bytes, ulong @pn, bool @app_limited, global::AWIroh.Endpoint.RttEstimator @rtt)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Cubic_Controller_on_ack(Ptr, IrohSys.FromTimeSpan(@now), IrohSys.FromTimeSpan(@sent), @bytes, @pn, @app_limited, __a.Keep(@rtt).Ptr);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Packets are acked in batches, all with the same <c>now</c> argument. This indicates one of those batches has completed.
    /// </summary>
    public unsafe void OnEndAcks(global::System.TimeSpan @now, ulong @in_flight, bool @app_limited, ulong? @largest_packet_num_acked)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Cubic_Controller_on_end_acks(Ptr, IrohSys.FromTimeSpan(@now), @in_flight, @app_limited, IrohSys.ToSys_awiroh_Option_ulong(@largest_packet_num_acked, __a));
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Packets were deemed lost or marked congested
    /// </summary>
    /// <remarks>
    /// <para>
    /// <c>in_persistent_congestion</c> indicates whether all packets sent within the persistent congestion threshold period ending when the most recent packet in this batch was sent were lost. <c>lost_bytes</c> indicates how many bytes were lost. This value will be 0 for ECN triggers. <c>largest_lost_pn</c> indicates the packet number of the packet with the highest packet number in the congestion event.
    /// </para>
    /// </remarks>
    public unsafe void OnCongestionEvent(global::System.TimeSpan @now, global::System.TimeSpan @sent, bool @is_persistent_congestion, bool @is_ecn, ulong @lost_bytes, ulong @largest_lost_pn)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Cubic_Controller_on_congestion_event(Ptr, IrohSys.FromTimeSpan(@now), IrohSys.FromTimeSpan(@sent), @is_persistent_congestion, @is_ecn, @lost_bytes, @largest_lost_pn);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// One packet was just lost
    /// </summary>
    public unsafe void OnPacketLost(ushort @lost_bytes, ulong @pn, global::System.TimeSpan @now)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Cubic_Controller_on_packet_lost(Ptr, @lost_bytes, @pn, IrohSys.FromTimeSpan(@now));
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Packets were incorrectly deemed lost
    /// </summary>
    /// <remarks>
    /// <para>
    /// This function is called when all packets that were deemed lost (for instance because of packet reordering) are acknowledged after the congestion event was raised.
    /// </para>
    /// </remarks>
    public unsafe void OnSpuriousCongestionEvent()
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Cubic_Controller_on_spurious_congestion_event(Ptr);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// The known MTU for the current network path has been updated
    /// </summary>
    public unsafe void OnMtuUpdate(ushort @new_mtu)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Cubic_Controller_on_mtu_update(Ptr, @new_mtu);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// The peer's ACK-frequency parameters have changed
    /// </summary>
    /// <remarks>
    /// <para>
    /// <c>ack_eliciting_threshold</c> is the number of ack-eliciting packets the peer may receive before being required to send an immediate ACK (per the QUIC ACK frequency extension). <c>requested_max_ack_delay</c> is the maximum delay we asked the peer to wait before sending an ACK when the threshold hasn't been reached.
    /// </para>
    /// <para>
    /// Controllers can use this to refine estimates that depend on peer ACK behavior (e.g. BBR's offload budget).
    /// </para>
    /// </remarks>
    public unsafe void OnAckFrequencyUpdate(ulong @ack_eliciting_threshold, global::System.TimeSpan @requested_max_ack_delay)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Cubic_Controller_on_ack_frequency_update(Ptr, @ack_eliciting_threshold, IrohSys.FromTimeSpan(@requested_max_ack_delay));
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Number of ack-eliciting bytes that may be in flight
    /// </summary>
    public unsafe ulong Window()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Cubic_Controller_window(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Retrieve implementation-specific metrics used to populate connection statistics and <c>qlog</c> traces when they are enabled. This is also used to alter the pacing of the connection with <c>pacing_rate</c> and <c>send_quantum</c>.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.ControllerMetrics Metrics()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Cubic_Controller_metrics(Ptr);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.ControllerMetrics(__r);
    }

    /// <summary>
    /// Duplicate the controller's state
    /// </summary>
    public unsafe global::AWIroh.Endpoint.DynController CloneBox()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Cubic_Controller_clone_box(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.DynController.Take(ref __r);
    }

    /// <summary>
    /// Initial congestion window
    /// </summary>
    public unsafe ulong InitialWindow()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Cubic_Controller_initial_window(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    global::AWIroh.Endpoint.Controller global::AWIroh.Endpoint.Controller.CloneBox() => CloneBox();
}

/// <summary>
/// Configuration for the <c>NewReno</c> congestion controller
/// </summary>
public sealed unsafe partial class NewRenoConfig : global::System.IDisposable, global::AWIroh.Endpoint.ControllerFactory
{
    private nint handle;
    private bool borrowed;

    internal NewRenoConfig(IrohSys.iroh_endpoint_NewRenoConfig* handle)
    {
        this.handle = (nint)handle;
    }

    ~NewRenoConfig()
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
            IrohSys.iroh_endpoint_NewRenoConfig_free((IrohSys.iroh_endpoint_NewRenoConfig*)h);
    }

    internal IrohSys.iroh_endpoint_NewRenoConfig* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(NewRenoConfig));
            return (IrohSys.iroh_endpoint_NewRenoConfig*)h;
        }
    }

    internal IrohSys.iroh_endpoint_NewRenoConfig* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This NewRenoConfig is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(NewRenoConfig));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_NewRenoConfig*)h;
    }

    internal static global::AWIroh.Endpoint.NewRenoConfig Take(ref IrohSys.iroh_endpoint_NewRenoConfig* p)
    {
        var r = new global::AWIroh.Endpoint.NewRenoConfig(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.NewRenoConfig Borrow(IrohSys.iroh_endpoint_NewRenoConfig* p)
    {
        var r = new global::AWIroh.Endpoint.NewRenoConfig(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Default limit on the amount of outstanding data in bytes.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Recommended value: <c>min(10 * max_datagram_size, max(2 * max_datagram_size, 14720))</c>
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.NewRenoConfig InitialWindow(ulong @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_NewRenoConfig_initial_window(Ptr, @value);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.NewRenoConfig.Take(ref __r);
    }

    /// <summary>
    /// Reduction in congestion window when a new loss event is detected.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.NewRenoConfig LossReductionFactor(float @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_NewRenoConfig_loss_reduction_factor(Ptr, @value);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.NewRenoConfig.Take(ref __r);
    }

    public unsafe global::AWIroh.Endpoint.NewRenoConfig Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_NewRenoConfig_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.NewRenoConfig.Take(ref __r);
    }

    public static unsafe global::AWIroh.Endpoint.NewRenoConfig Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_NewRenoConfig_default();
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.NewRenoConfig.Take(ref __r);
    }

    /// <summary>
    /// Construct a fresh <c>Controller</c>
    /// </summary>
    public unsafe global::AWIroh.Endpoint.DynController Build(global::System.TimeSpan @now, ushort @current_mtu)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_NewRenoConfig_ControllerFactory_build(Ptr, IrohSys.FromTimeSpan(@now), @current_mtu);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.DynController.Take(ref __r);
    }

    global::AWIroh.Endpoint.Controller global::AWIroh.Endpoint.ControllerFactory.Build(global::System.TimeSpan @now, ushort @current_mtu) => Build(@now, @current_mtu);
}

/// <summary>
/// A simple, standard congestion controller
/// </summary>
public sealed unsafe partial class NewReno : global::System.IDisposable, global::AWIroh.Endpoint.Controller
{
    private nint handle;
    private bool borrowed;

    internal NewReno(IrohSys.iroh_endpoint_NewReno* handle)
    {
        this.handle = (nint)handle;
    }

    ~NewReno()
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
            IrohSys.iroh_endpoint_NewReno_free((IrohSys.iroh_endpoint_NewReno*)h);
    }

    internal IrohSys.iroh_endpoint_NewReno* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(NewReno));
            return (IrohSys.iroh_endpoint_NewReno*)h;
        }
    }

    internal IrohSys.iroh_endpoint_NewReno* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This NewReno is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(NewReno));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_NewReno*)h;
    }

    internal static global::AWIroh.Endpoint.NewReno Take(ref IrohSys.iroh_endpoint_NewReno* p)
    {
        var r = new global::AWIroh.Endpoint.NewReno(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.NewReno Borrow(IrohSys.iroh_endpoint_NewReno* p)
    {
        var r = new global::AWIroh.Endpoint.NewReno(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Construct a state using the given <c>config</c> and current time <c>now</c>
    /// </summary>
    public static unsafe global::AWIroh.Endpoint.NewReno New(global::AWIroh.Endpoint.NewRenoConfig @config, global::System.TimeSpan @now, ushort @current_mtu)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_NewReno_new(__a.Keep(@config).Ptr, IrohSys.FromTimeSpan(@now), @current_mtu);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.NewReno.Take(ref __r);
    }

    public unsafe global::AWIroh.Endpoint.NewReno Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_NewReno_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.NewReno.Take(ref __r);
    }

    /// <summary>
    /// One or more packets were just sent
    /// </summary>
    public unsafe void OnSent(global::System.TimeSpan @now, ulong @bytes, ulong @largest_pn)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_NewReno_Controller_on_sent(Ptr, IrohSys.FromTimeSpan(@now), @bytes, @largest_pn);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// One packet was just sent
    /// </summary>
    public unsafe void OnPacketSent(global::System.TimeSpan @now, ushort @bytes, ulong @pn)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_NewReno_Controller_on_packet_sent(Ptr, IrohSys.FromTimeSpan(@now), @bytes, @pn);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// The connection had data to send but was blocked by the congestion window
    /// </summary>
    /// <remarks>
    /// <para>
    /// Reports the spec's <c>C.is_cwnd_limited</c> signal to the controller: the sender fully utilized the congestion window at this point in the current round trip.
    /// </para>
    /// </remarks>
    public unsafe void OnCwndLimited()
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_NewReno_Controller_on_cwnd_limited(Ptr);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Packet deliveries were confirmed
    /// </summary>
    /// <remarks>
    /// <para>
    /// <c>app_limited</c> indicates whether the connection was blocked on outgoing application data prior to receiving these acknowledgements.
    /// </para>
    /// </remarks>
    public unsafe void OnAck(global::System.TimeSpan @now, global::System.TimeSpan @sent, ulong @bytes, ulong @pn, bool @app_limited, global::AWIroh.Endpoint.RttEstimator @rtt)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_NewReno_Controller_on_ack(Ptr, IrohSys.FromTimeSpan(@now), IrohSys.FromTimeSpan(@sent), @bytes, @pn, @app_limited, __a.Keep(@rtt).Ptr);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Packets are acked in batches, all with the same <c>now</c> argument. This indicates one of those batches has completed.
    /// </summary>
    public unsafe void OnEndAcks(global::System.TimeSpan @now, ulong @in_flight, bool @app_limited, ulong? @largest_packet_num_acked)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_NewReno_Controller_on_end_acks(Ptr, IrohSys.FromTimeSpan(@now), @in_flight, @app_limited, IrohSys.ToSys_awiroh_Option_ulong(@largest_packet_num_acked, __a));
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Packets were deemed lost or marked congested
    /// </summary>
    /// <remarks>
    /// <para>
    /// <c>in_persistent_congestion</c> indicates whether all packets sent within the persistent congestion threshold period ending when the most recent packet in this batch was sent were lost. <c>lost_bytes</c> indicates how many bytes were lost. This value will be 0 for ECN triggers. <c>largest_lost_pn</c> indicates the packet number of the packet with the highest packet number in the congestion event.
    /// </para>
    /// </remarks>
    public unsafe void OnCongestionEvent(global::System.TimeSpan @now, global::System.TimeSpan @sent, bool @is_persistent_congestion, bool @is_ecn, ulong @lost_bytes, ulong @largest_lost_pn)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_NewReno_Controller_on_congestion_event(Ptr, IrohSys.FromTimeSpan(@now), IrohSys.FromTimeSpan(@sent), @is_persistent_congestion, @is_ecn, @lost_bytes, @largest_lost_pn);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// One packet was just lost
    /// </summary>
    public unsafe void OnPacketLost(ushort @lost_bytes, ulong @pn, global::System.TimeSpan @now)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_NewReno_Controller_on_packet_lost(Ptr, @lost_bytes, @pn, IrohSys.FromTimeSpan(@now));
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Packets were incorrectly deemed lost
    /// </summary>
    /// <remarks>
    /// <para>
    /// This function is called when all packets that were deemed lost (for instance because of packet reordering) are acknowledged after the congestion event was raised.
    /// </para>
    /// </remarks>
    public unsafe void OnSpuriousCongestionEvent()
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_NewReno_Controller_on_spurious_congestion_event(Ptr);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// The known MTU for the current network path has been updated
    /// </summary>
    public unsafe void OnMtuUpdate(ushort @new_mtu)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_NewReno_Controller_on_mtu_update(Ptr, @new_mtu);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// The peer's ACK-frequency parameters have changed
    /// </summary>
    /// <remarks>
    /// <para>
    /// <c>ack_eliciting_threshold</c> is the number of ack-eliciting packets the peer may receive before being required to send an immediate ACK (per the QUIC ACK frequency extension). <c>requested_max_ack_delay</c> is the maximum delay we asked the peer to wait before sending an ACK when the threshold hasn't been reached.
    /// </para>
    /// <para>
    /// Controllers can use this to refine estimates that depend on peer ACK behavior (e.g. BBR's offload budget).
    /// </para>
    /// </remarks>
    public unsafe void OnAckFrequencyUpdate(ulong @ack_eliciting_threshold, global::System.TimeSpan @requested_max_ack_delay)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_NewReno_Controller_on_ack_frequency_update(Ptr, @ack_eliciting_threshold, IrohSys.FromTimeSpan(@requested_max_ack_delay));
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Number of ack-eliciting bytes that may be in flight
    /// </summary>
    public unsafe ulong Window()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_NewReno_Controller_window(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Retrieve implementation-specific metrics used to populate connection statistics and <c>qlog</c> traces when they are enabled. This is also used to alter the pacing of the connection with <c>pacing_rate</c> and <c>send_quantum</c>.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.ControllerMetrics Metrics()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_NewReno_Controller_metrics(Ptr);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.ControllerMetrics(__r);
    }

    /// <summary>
    /// Duplicate the controller's state
    /// </summary>
    public unsafe global::AWIroh.Endpoint.DynController CloneBox()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_NewReno_Controller_clone_box(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.DynController.Take(ref __r);
    }

    /// <summary>
    /// Initial congestion window
    /// </summary>
    public unsafe ulong InitialWindow()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_NewReno_Controller_initial_window(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    global::AWIroh.Endpoint.Controller global::AWIroh.Endpoint.Controller.CloneBox() => CloneBox();
}

/// <summary>
/// Configuration for the <c>Bbr3</c> congestion controller Different pacing_gains can be set to modify the multiplier used to increase the sending rates. Different cwnd_gains can be set to modify the multiplier used to increase the congestion windows. All of these parameters are specific to different states of the algorithm: see <c>BbrState</c> <c>pacing_margin_percent</c> is used to set a margin when calculating the <c>pacing_rate</c> in order to not send at 100% capacity when calculating pacing.
/// </summary>
public sealed unsafe partial class Bbr3Config : global::System.IDisposable, global::AWIroh.Endpoint.ControllerFactory
{
    private nint handle;
    private bool borrowed;

    internal Bbr3Config(IrohSys.iroh_endpoint_Bbr3Config* handle)
    {
        this.handle = (nint)handle;
    }

    ~Bbr3Config()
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
            IrohSys.iroh_endpoint_Bbr3Config_free((IrohSys.iroh_endpoint_Bbr3Config*)h);
    }

    internal IrohSys.iroh_endpoint_Bbr3Config* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(Bbr3Config));
            return (IrohSys.iroh_endpoint_Bbr3Config*)h;
        }
    }

    internal IrohSys.iroh_endpoint_Bbr3Config* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This Bbr3Config is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(Bbr3Config));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_Bbr3Config*)h;
    }

    internal static global::AWIroh.Endpoint.Bbr3Config Take(ref IrohSys.iroh_endpoint_Bbr3Config* p)
    {
        var r = new global::AWIroh.Endpoint.Bbr3Config(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.Bbr3Config Borrow(IrohSys.iroh_endpoint_Bbr3Config* p)
    {
        var r = new global::AWIroh.Endpoint.Bbr3Config(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Default limit on the amount of outstanding data in bytes.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Recommended value: <c>min(10 * max_datagram_size, max(2 * max_datagram_size, 14720))</c>
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Endpoint.Bbr3Config InitialWindow(ulong @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Bbr3Config_initial_window(Ptr, @value);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Bbr3Config.Take(ref __r);
    }

    public unsafe global::AWIroh.Endpoint.Bbr3Config Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Bbr3Config_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Bbr3Config.Take(ref __r);
    }

    public static unsafe global::AWIroh.Endpoint.Bbr3Config Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Bbr3Config_default();
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Bbr3Config.Take(ref __r);
    }

    /// <summary>
    /// Construct a fresh <c>Controller</c>
    /// </summary>
    public unsafe global::AWIroh.Endpoint.DynController Build(global::System.TimeSpan @now, ushort @current_mtu)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Bbr3Config_ControllerFactory_build(Ptr, IrohSys.FromTimeSpan(@now), @current_mtu);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.DynController.Take(ref __r);
    }

    global::AWIroh.Endpoint.Controller global::AWIroh.Endpoint.ControllerFactory.Build(global::System.TimeSpan @now, ushort @current_mtu) => Build(@now, @current_mtu);
}

/// <summary>
/// Experimental! Use at your own risk.
/// </summary>
/// <remarks>
/// <para>
/// Aims for reduced buffer bloat and improved performance over high bandwidth-delay product networks. Based on <see href="https://www.ietf.org/archive/id/draft-ietf-ccwg-bbr-05.html"/> equivalent to a combination of BBR and C states <see href="https://www.ietf.org/archive/id/draft-ietf-ccwg-bbr-05.html#section-2.4"/> <see href="https://www.ietf.org/archive/id/draft-ietf-ccwg-bbr-05.html#section-2.1"/>
/// </para>
/// </remarks>
public sealed unsafe partial class Bbr3 : global::System.IDisposable, global::AWIroh.Endpoint.Controller
{
    private nint handle;
    private bool borrowed;

    internal Bbr3(IrohSys.iroh_endpoint_Bbr3* handle)
    {
        this.handle = (nint)handle;
    }

    ~Bbr3()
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
            IrohSys.iroh_endpoint_Bbr3_free((IrohSys.iroh_endpoint_Bbr3*)h);
    }

    internal IrohSys.iroh_endpoint_Bbr3* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(Bbr3));
            return (IrohSys.iroh_endpoint_Bbr3*)h;
        }
    }

    internal IrohSys.iroh_endpoint_Bbr3* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This Bbr3 is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(Bbr3));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_Bbr3*)h;
    }

    internal static global::AWIroh.Endpoint.Bbr3 Take(ref IrohSys.iroh_endpoint_Bbr3* p)
    {
        var r = new global::AWIroh.Endpoint.Bbr3(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.Bbr3 Borrow(IrohSys.iroh_endpoint_Bbr3* p)
    {
        var r = new global::AWIroh.Endpoint.Bbr3(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    public unsafe global::AWIroh.Endpoint.Bbr3 Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Bbr3_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Bbr3.Take(ref __r);
    }

    /// <summary>
    /// One or more packets were just sent
    /// </summary>
    public unsafe void OnSent(global::System.TimeSpan @now, ulong @bytes, ulong @largest_pn)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Bbr3_Controller_on_sent(Ptr, IrohSys.FromTimeSpan(@now), @bytes, @largest_pn);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// One packet was just sent
    /// </summary>
    public unsafe void OnPacketSent(global::System.TimeSpan @now, ushort @bytes, ulong @pn)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Bbr3_Controller_on_packet_sent(Ptr, IrohSys.FromTimeSpan(@now), @bytes, @pn);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// The connection had data to send but was blocked by the congestion window
    /// </summary>
    /// <remarks>
    /// <para>
    /// Reports the spec's <c>C.is_cwnd_limited</c> signal to the controller: the sender fully utilized the congestion window at this point in the current round trip.
    /// </para>
    /// </remarks>
    public unsafe void OnCwndLimited()
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Bbr3_Controller_on_cwnd_limited(Ptr);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Packet deliveries were confirmed
    /// </summary>
    /// <remarks>
    /// <para>
    /// <c>app_limited</c> indicates whether the connection was blocked on outgoing application data prior to receiving these acknowledgements.
    /// </para>
    /// </remarks>
    public unsafe void OnAck(global::System.TimeSpan @now, global::System.TimeSpan @sent, ulong @bytes, ulong @pn, bool @app_limited, global::AWIroh.Endpoint.RttEstimator @rtt)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Bbr3_Controller_on_ack(Ptr, IrohSys.FromTimeSpan(@now), IrohSys.FromTimeSpan(@sent), @bytes, @pn, @app_limited, __a.Keep(@rtt).Ptr);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Packets are acked in batches, all with the same <c>now</c> argument. This indicates one of those batches has completed.
    /// </summary>
    public unsafe void OnEndAcks(global::System.TimeSpan @now, ulong @in_flight, bool @app_limited, ulong? @largest_packet_num_acked)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Bbr3_Controller_on_end_acks(Ptr, IrohSys.FromTimeSpan(@now), @in_flight, @app_limited, IrohSys.ToSys_awiroh_Option_ulong(@largest_packet_num_acked, __a));
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Packets were deemed lost or marked congested
    /// </summary>
    /// <remarks>
    /// <para>
    /// <c>in_persistent_congestion</c> indicates whether all packets sent within the persistent congestion threshold period ending when the most recent packet in this batch was sent were lost. <c>lost_bytes</c> indicates how many bytes were lost. This value will be 0 for ECN triggers. <c>largest_lost_pn</c> indicates the packet number of the packet with the highest packet number in the congestion event.
    /// </para>
    /// </remarks>
    public unsafe void OnCongestionEvent(global::System.TimeSpan @now, global::System.TimeSpan @sent, bool @is_persistent_congestion, bool @is_ecn, ulong @lost_bytes, ulong @largest_lost_pn)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Bbr3_Controller_on_congestion_event(Ptr, IrohSys.FromTimeSpan(@now), IrohSys.FromTimeSpan(@sent), @is_persistent_congestion, @is_ecn, @lost_bytes, @largest_lost_pn);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// One packet was just lost
    /// </summary>
    public unsafe void OnPacketLost(ushort @lost_bytes, ulong @pn, global::System.TimeSpan @now)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Bbr3_Controller_on_packet_lost(Ptr, @lost_bytes, @pn, IrohSys.FromTimeSpan(@now));
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Packets were incorrectly deemed lost
    /// </summary>
    /// <remarks>
    /// <para>
    /// This function is called when all packets that were deemed lost (for instance because of packet reordering) are acknowledged after the congestion event was raised.
    /// </para>
    /// </remarks>
    public unsafe void OnSpuriousCongestionEvent()
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Bbr3_Controller_on_spurious_congestion_event(Ptr);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// The known MTU for the current network path has been updated
    /// </summary>
    public unsafe void OnMtuUpdate(ushort @new_mtu)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Bbr3_Controller_on_mtu_update(Ptr, @new_mtu);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// The peer's ACK-frequency parameters have changed
    /// </summary>
    /// <remarks>
    /// <para>
    /// <c>ack_eliciting_threshold</c> is the number of ack-eliciting packets the peer may receive before being required to send an immediate ACK (per the QUIC ACK frequency extension). <c>requested_max_ack_delay</c> is the maximum delay we asked the peer to wait before sending an ACK when the threshold hasn't been reached.
    /// </para>
    /// <para>
    /// Controllers can use this to refine estimates that depend on peer ACK behavior (e.g. BBR's offload budget).
    /// </para>
    /// </remarks>
    public unsafe void OnAckFrequencyUpdate(ulong @ack_eliciting_threshold, global::System.TimeSpan @requested_max_ack_delay)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Bbr3_Controller_on_ack_frequency_update(Ptr, @ack_eliciting_threshold, IrohSys.FromTimeSpan(@requested_max_ack_delay));
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Number of ack-eliciting bytes that may be in flight
    /// </summary>
    public unsafe ulong Window()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Bbr3_Controller_window(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Retrieve implementation-specific metrics used to populate connection statistics and <c>qlog</c> traces when they are enabled. This is also used to alter the pacing of the connection with <c>pacing_rate</c> and <c>send_quantum</c>.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.ControllerMetrics Metrics()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Bbr3_Controller_metrics(Ptr);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.ControllerMetrics(__r);
    }

    /// <summary>
    /// Duplicate the controller's state
    /// </summary>
    public unsafe global::AWIroh.Endpoint.DynController CloneBox()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Bbr3_Controller_clone_box(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.DynController.Take(ref __r);
    }

    /// <summary>
    /// Initial congestion window
    /// </summary>
    public unsafe ulong InitialWindow()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Bbr3_Controller_initial_window(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    global::AWIroh.Endpoint.Controller global::AWIroh.Endpoint.Controller.CloneBox() => CloneBox();
}

/// <summary>
/// A *direct address* on which an iroh-endpoint might be contactable.
/// </summary>
/// <remarks>
/// <para>
/// Direct addresses are UDP socket addresses on which an iroh endpoint could potentially be contacted.  These can come from various sources depending on the network topology of the iroh endpoint, see <see cref="AWIroh.Endpoint.DirectAddrType"/> for the several kinds of sources.
/// </para>
/// <para>
/// This is essentially a combination of our local addresses combined with any reflexive transport addresses we discovered using QAD.
/// </para>
/// </remarks>
public unsafe partial struct DirectAddr
{
    internal IrohSys.iroh_endpoint_DirectAddr inner;

    internal DirectAddr(IrohSys.iroh_endpoint_DirectAddr inner)
    {
        this.inner = inner;
    }

    /// <summary>
    /// The address.
    /// </summary>
    public global::System.Net.IPEndPoint Addr
    {
        readonly get { return IrohSys.ToIPEndPoint(inner.addr); }
        set { inner.addr = IrohSys.FromIPEndPoint(value); }
    }

    /// <summary>
    /// The origin of this direct address.
    /// </summary>
    public global::AWIroh.Endpoint.DirectAddrType Typ
    {
        readonly get { return (global::AWIroh.Endpoint.DirectAddrType)inner.typ; }
        set { inner.typ = (IrohSys.iroh_endpoint_DirectAddrType)value; }
    }
}

/// <summary>
/// Configuration for the net report component.
/// </summary>
/// <remarks>
/// <para>
/// Controls which probes and checks are performed when generating network reports. All options default to <c>true</c>.
/// </para>
/// </remarks>
public unsafe partial struct NetReportConfig
{
    internal IrohSys.iroh_endpoint_NetReportConfig inner;

    internal NetReportConfig(IrohSys.iroh_endpoint_NetReportConfig inner)
    {
        this.inner = inner;
    }

    /// <summary>
    /// Run HTTPS latency probes against relay servers.
    /// </summary>
    /// <remarks>
    /// <para>
    /// HTTPS latency probes perform an empty HTTPS GET request to each configured relay server and measure latency.
    /// </para>
    /// <para>
    /// They are performed in addition to the QUIC address discovery (QAD) probes. In networks that do not allow QUIC traffic, they are the only way to detect relay latencies and thus the preferred relay.
    /// </para>
    /// <para>
    /// Disabling them is harmless on networks that do allow QUIC traffic, but will completely prevent finding the home relay on networks that do block QUIC.
    /// </para>
    /// </remarks>
    public bool HttpsProbes
    {
        readonly get { return inner.https_probes; }
        set { inner.https_probes = value; }
    }

    /// <summary>
    /// Check for captive portals when generating the first report.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is done by accessing a well-known URL that is available on each relay server, <c>/generate_204</c>. If a GET request to this URL returns anything else but a 204 No Content response, we assume we are behind a captive portal.
    /// </para>
    /// <para>
    /// When we have detected that we are behind a captive portal, we try to contact the relay servers more frequently in case the captive portal status changes.
    /// </para>
    /// </remarks>
    public bool CaptivePortalCheck
    {
        readonly get { return inner.captive_portal_check; }
        set { inner.captive_portal_check = value; }
    }

    /// <summary>
    /// Creates a minimal configuration that disables all optional probes and checks.
    /// </summary>
    public static unsafe global::AWIroh.Endpoint.NetReportConfig Minimal()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_NetReportConfig_minimal();
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.NetReportConfig(__r);
    }

    public static unsafe global::AWIroh.Endpoint.NetReportConfig Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_NetReportConfig_default();
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.NetReportConfig(__r);
    }
}

/// <summary>
/// Reason given by an application for closing the connection
/// </summary>
public sealed unsafe partial record ApplicationClose
{
    /// <summary>
    /// Application-specific reason code
    /// </summary>
    public required global::AWIroh.Endpoint.VarInt ErrorCode { get; init; }

    /// <summary>
    /// Human-readable reason for the close
    /// </summary>
    public required byte[] Reason { get; init; }

    internal static global::AWIroh.Endpoint.ApplicationClose Take(ref IrohSys.iroh_endpoint_ApplicationClose s)
    {
        return new global::AWIroh.Endpoint.ApplicationClose
        {
            ErrorCode = new global::AWIroh.Endpoint.VarInt(s.error_code),
            Reason = IrohSys.Take_awiroh_Vec_byte(ref s.reason),
        };
    }

    internal IrohSys.iroh_endpoint_ApplicationClose ToSys(IrohSys.Arena a)
    {
        var r = new IrohSys.iroh_endpoint_ApplicationClose
        {
            error_code = ErrorCode.inner,
            reason = IrohSys.ToSys_awiroh_Vec_byte(Reason, a),
        };
        return r;
    }

    public override unsafe string ToString()
    {
        using var __a = new IrohSys.Arena();
        var __self = ToSys(__a);
        var __r = IrohSys.iroh_endpoint_ApplicationClose_to_string(&__self);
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
/// A chunk of data from the receive stream
/// </summary>
public sealed unsafe partial record Chunk
{
    /// <summary>
    /// The offset in the stream
    /// </summary>
    public required ulong Offset { get; init; }

    /// <summary>
    /// The contents of the chunk
    /// </summary>
    public required byte[] Bytes { get; init; }

    internal static global::AWIroh.Endpoint.Chunk Take(ref IrohSys.iroh_endpoint_Chunk s)
    {
        return new global::AWIroh.Endpoint.Chunk
        {
            Offset = s.offset,
            Bytes = IrohSys.Take_awiroh_Vec_byte(ref s.bytes),
        };
    }

    internal IrohSys.iroh_endpoint_Chunk ToSys(IrohSys.Arena a)
    {
        var r = new IrohSys.iroh_endpoint_Chunk
        {
            offset = Offset,
            bytes = IrohSys.ToSys_awiroh_Vec_byte(Bytes, a),
        };
        return r;
    }
}

/// <summary>
/// State of a <see cref="AWIroh.Endpoint.Connection"/> at the moment it was closed.
/// </summary>
/// <remarks>
/// <para>
/// Returned by the <c>OnClosed</c> future from <c>Connection.OnClosed</c>.
/// </para>
/// </remarks>
public sealed unsafe partial record Closed
{
    /// <summary>
    /// The reason the connection was closed.
    /// </summary>
    public required global::AWIroh.Endpoint.ConnectionError Reason { get; init; }

    /// <summary>
    /// Aggregate connection statistics at the moment of close.
    /// </summary>
    public required global::AWIroh.Endpoint.ConnectionStats Stats { get; init; }

    /// <summary>
    /// Per-path statistics for every path the connection knew about at close time.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This includes paths that haven't been discarded at close time, plus any already-discarded paths whose final stats had been retained because a <see cref="AWIroh.Endpoint.Path"/> or <c>WeakPathHandle</c> handle was kept alive.
    /// </para>
    /// </remarks>
    public required (global::AWIroh.Endpoint.PathId, global::AWIroh.Endpoint.PathStats)[] PathStats { get; init; }

    internal static global::AWIroh.Endpoint.Closed Take(ref IrohSys.iroh_endpoint_Closed s)
    {
        return new global::AWIroh.Endpoint.Closed
        {
            Reason = global::AWIroh.Endpoint.ConnectionError.Take(ref s.reason),
            Stats = new global::AWIroh.Endpoint.ConnectionStats(s.stats),
            PathStats = IrohSys.Take_awiroh_Vec_awiroh_Tuple2_iroh_endpoint_PathId_iroh_endpoint_PathStats(ref s.path_stats),
        };
    }

    internal IrohSys.iroh_endpoint_Closed ToSys(IrohSys.Arena a)
    {
        var r = new IrohSys.iroh_endpoint_Closed
        {
            reason = Reason.ToSys(a),
            stats = Stats.inner,
            path_stats = IrohSys.ToSys_awiroh_Vec_awiroh_Tuple2_iroh_endpoint_PathId_iroh_endpoint_PathStats(PathStats, a),
        };
        return r;
    }
}

/// <summary>
/// Reason given by the transport for closing the connection
/// </summary>
public sealed unsafe partial record ConnectionClose
{
    /// <summary>
    /// Class of error as encoded in the specification
    /// </summary>
    public required global::AWIroh.Endpoint.TransportErrorCode ErrorCode { get; init; }

    /// <summary>
    /// Type of frame that caused the close
    /// </summary>
    public required global::AWIroh.Endpoint.MaybeFrame FrameType { get; init; }

    /// <summary>
    /// Human-readable reason for the close
    /// </summary>
    public required byte[] Reason { get; init; }

    internal static global::AWIroh.Endpoint.ConnectionClose Take(ref IrohSys.iroh_endpoint_ConnectionClose s)
    {
        return new global::AWIroh.Endpoint.ConnectionClose
        {
            ErrorCode = new global::AWIroh.Endpoint.TransportErrorCode(s.error_code),
            FrameType = new global::AWIroh.Endpoint.MaybeFrame(s.frame_type),
            Reason = IrohSys.Take_awiroh_Vec_byte(ref s.reason),
        };
    }

    internal IrohSys.iroh_endpoint_ConnectionClose ToSys(IrohSys.Arena a)
    {
        var r = new IrohSys.iroh_endpoint_ConnectionClose
        {
            error_code = ErrorCode.inner,
            frame_type = FrameType.inner,
            reason = IrohSys.ToSys_awiroh_Vec_byte(Reason, a),
        };
        return r;
    }
}

/// <summary>
/// Connection statistics.
/// </summary>
/// <remarks>
/// <para>
/// The fields here are a sum of the respective fields in the <see cref="AWIroh.Endpoint.PathStats"/> for all the paths that exist as well as all paths that previously existed.
/// </para>
/// </remarks>
public unsafe partial struct ConnectionStats
{
    internal IrohSys.iroh_endpoint_ConnectionStats inner;

    internal ConnectionStats(IrohSys.iroh_endpoint_ConnectionStats inner)
    {
        this.inner = inner;
    }

    /// <summary>
    /// Statistics about UDP datagrams transmitted on the connection.
    /// </summary>
    public global::AWIroh.Endpoint.UdpStats UdpTx
    {
        readonly get { return new global::AWIroh.Endpoint.UdpStats(inner.udp_tx); }
        set { inner.udp_tx = value.inner; }
    }

    /// <summary>
    /// Statistics about UDP datagrams received on the connection.
    /// </summary>
    public global::AWIroh.Endpoint.UdpStats UdpRx
    {
        readonly get { return new global::AWIroh.Endpoint.UdpStats(inner.udp_rx); }
        set { inner.udp_rx = value.inner; }
    }

    /// <summary>
    /// Statistics about frames transmitted on the connection.
    /// </summary>
    public global::AWIroh.Endpoint.FrameStats FrameTx
    {
        readonly get { return new global::AWIroh.Endpoint.FrameStats(inner.frame_tx); }
        set { inner.frame_tx = value.inner; }
    }

    /// <summary>
    /// Statistics about frames received on the connection.
    /// </summary>
    public global::AWIroh.Endpoint.FrameStats FrameRx
    {
        readonly get { return new global::AWIroh.Endpoint.FrameStats(inner.frame_rx); }
        set { inner.frame_rx = value.inner; }
    }

    /// <summary>
    /// The number of QUIC packets sent on the connection (sum across all paths).
    /// </summary>
    /// <remarks>
    /// <para>
    /// See also <c>PathStats.SentPackets</c>.
    /// </para>
    /// </remarks>
    public ulong SentPackets
    {
        readonly get { return inner.sent_packets; }
        set { inner.sent_packets = value; }
    }

    /// <summary>
    /// The total number of QUIC bytes sent on the connection (sum across all paths).
    /// </summary>
    /// <remarks>
    /// <para>
    /// See also <c>PathStats.SentBytes</c>.
    /// </para>
    /// </remarks>
    public ulong SentBytes
    {
        readonly get { return inner.sent_bytes; }
        set { inner.sent_bytes = value; }
    }

    /// <summary>
    /// The number of packets lost on the connection.
    /// </summary>
    /// <remarks>
    /// <para>
    /// See also <c>PathStats.LostPackets</c>.
    /// </para>
    /// </remarks>
    public ulong LostPackets
    {
        readonly get { return inner.lost_packets; }
        set { inner.lost_packets = value; }
    }

    /// <summary>
    /// The number of bytes lost on the connection.
    /// </summary>
    /// <remarks>
    /// <para>
    /// See also <c>PathStats.LostBytes</c>.
    /// </para>
    /// </remarks>
    public ulong LostBytes
    {
        readonly get { return inner.lost_bytes; }
        set { inner.lost_bytes = value; }
    }

    public static unsafe global::AWIroh.Endpoint.ConnectionStats Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_ConnectionStats_default();
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.ConnectionStats(__r);
    }
}

/// <summary>
/// Common congestion controller metrics used both for logging purposes but also to alter the pacing of the connection with <c>pacing_rate</c> and <c>send_quantum</c>
/// </summary>
public unsafe partial struct ControllerMetrics
{
    internal IrohSys.iroh_endpoint_ControllerMetrics inner;

    internal ControllerMetrics(IrohSys.iroh_endpoint_ControllerMetrics inner)
    {
        this.inner = inner;
    }

    /// <summary>
    /// Congestion window (bytes)
    /// </summary>
    public ulong CongestionWindow
    {
        readonly get { return inner.congestion_window; }
        set { inner.congestion_window = value; }
    }

    /// <summary>
    /// Slow start threshold (bytes)
    /// </summary>
    public ulong? Ssthresh
    {
        readonly get { return (inner.ssthresh.is_some ? inner.ssthresh.value : null); }
        set { inner.ssthresh = (value is { } __v ? new IrohSys.awiroh_Option_ulong { is_some = true, value = __v } : default); }
    }

    /// <summary>
    /// Pacing rate (bytes/s)
    /// </summary>
    public ulong? PacingRate
    {
        readonly get { return (inner.pacing_rate.is_some ? inner.pacing_rate.value : null); }
        set { inner.pacing_rate = (value is { } __v ? new IrohSys.awiroh_Option_ulong { is_some = true, value = __v } : default); }
    }

    /// <summary>
    /// Send Quantum (bytes) used to control the size of packet bursts
    /// </summary>
    public ulong? SendQuantum
    {
        readonly get { return (inner.send_quantum.is_some ? inner.send_quantum.value : null); }
        set { inner.send_quantum = (value is { } __v ? new IrohSys.awiroh_Option_ulong { is_some = true, value = __v } : default); }
    }

    /// <summary>
    /// Estimated sustainable path bandwidth (bits/s).
    /// </summary>
    public ulong? BandwidthEstimate
    {
        readonly get { return (inner.bandwidth_estimate.is_some ? inner.bandwidth_estimate.value : null); }
        set { inner.bandwidth_estimate = (value is { } __v ? new IrohSys.awiroh_Option_ulong { is_some = true, value = __v } : default); }
    }

    public static unsafe global::AWIroh.Endpoint.ControllerMetrics Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_ControllerMetrics_default();
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.ControllerMetrics(__r);
    }
}

/// <summary>
/// Number of frames transmitted or received of each frame type.
/// </summary>
public unsafe partial struct FrameStats
{
    internal IrohSys.iroh_endpoint_FrameStats inner;

    internal FrameStats(IrohSys.iroh_endpoint_FrameStats inner)
    {
        this.inner = inner;
    }

    public ulong Acks
    {
        readonly get { return inner.acks; }
        set { inner.acks = value; }
    }

    public ulong PathAcks
    {
        readonly get { return inner.path_acks; }
        set { inner.path_acks = value; }
    }

    public ulong AckFrequency
    {
        readonly get { return inner.ack_frequency; }
        set { inner.ack_frequency = value; }
    }

    public ulong Crypto
    {
        readonly get { return inner.crypto; }
        set { inner.crypto = value; }
    }

    public ulong ConnectionClose
    {
        readonly get { return inner.connection_close; }
        set { inner.connection_close = value; }
    }

    public ulong DataBlocked
    {
        readonly get { return inner.data_blocked; }
        set { inner.data_blocked = value; }
    }

    public ulong Datagram
    {
        readonly get { return inner.datagram; }
        set { inner.datagram = value; }
    }

    public byte HandshakeDone
    {
        readonly get { return inner.handshake_done; }
        set { inner.handshake_done = value; }
    }

    public ulong ImmediateAck
    {
        readonly get { return inner.immediate_ack; }
        set { inner.immediate_ack = value; }
    }

    public ulong MaxData
    {
        readonly get { return inner.max_data; }
        set { inner.max_data = value; }
    }

    public ulong MaxStreamData
    {
        readonly get { return inner.max_stream_data; }
        set { inner.max_stream_data = value; }
    }

    public ulong MaxStreamsBidi
    {
        readonly get { return inner.max_streams_bidi; }
        set { inner.max_streams_bidi = value; }
    }

    public ulong MaxStreamsUni
    {
        readonly get { return inner.max_streams_uni; }
        set { inner.max_streams_uni = value; }
    }

    public ulong NewConnectionId
    {
        readonly get { return inner.new_connection_id; }
        set { inner.new_connection_id = value; }
    }

    public ulong PathNewConnectionId
    {
        readonly get { return inner.path_new_connection_id; }
        set { inner.path_new_connection_id = value; }
    }

    public ulong NewToken
    {
        readonly get { return inner.new_token; }
        set { inner.new_token = value; }
    }

    public ulong PathChallenge
    {
        readonly get { return inner.path_challenge; }
        set { inner.path_challenge = value; }
    }

    public ulong PathResponse
    {
        readonly get { return inner.path_response; }
        set { inner.path_response = value; }
    }

    public ulong Ping
    {
        readonly get { return inner.ping; }
        set { inner.ping = value; }
    }

    public ulong ResetStream
    {
        readonly get { return inner.reset_stream; }
        set { inner.reset_stream = value; }
    }

    public ulong RetireConnectionId
    {
        readonly get { return inner.retire_connection_id; }
        set { inner.retire_connection_id = value; }
    }

    public ulong PathRetireConnectionId
    {
        readonly get { return inner.path_retire_connection_id; }
        set { inner.path_retire_connection_id = value; }
    }

    public ulong StreamDataBlocked
    {
        readonly get { return inner.stream_data_blocked; }
        set { inner.stream_data_blocked = value; }
    }

    public ulong StreamsBlockedBidi
    {
        readonly get { return inner.streams_blocked_bidi; }
        set { inner.streams_blocked_bidi = value; }
    }

    public ulong StreamsBlockedUni
    {
        readonly get { return inner.streams_blocked_uni; }
        set { inner.streams_blocked_uni = value; }
    }

    public ulong StopSending
    {
        readonly get { return inner.stop_sending; }
        set { inner.stop_sending = value; }
    }

    public ulong Stream
    {
        readonly get { return inner.stream; }
        set { inner.stream = value; }
    }

    public ulong ObservedAddr
    {
        readonly get { return inner.observed_addr; }
        set { inner.observed_addr = value; }
    }

    public ulong PathAbandon
    {
        readonly get { return inner.path_abandon; }
        set { inner.path_abandon = value; }
    }

    public ulong PathStatusAvailable
    {
        readonly get { return inner.path_status_available; }
        set { inner.path_status_available = value; }
    }

    public ulong PathStatusBackup
    {
        readonly get { return inner.path_status_backup; }
        set { inner.path_status_backup = value; }
    }

    public ulong MaxPathId
    {
        readonly get { return inner.max_path_id; }
        set { inner.max_path_id = value; }
    }

    public ulong PathsBlocked
    {
        readonly get { return inner.paths_blocked; }
        set { inner.paths_blocked = value; }
    }

    public ulong PathCidsBlocked
    {
        readonly get { return inner.path_cids_blocked; }
        set { inner.path_cids_blocked = value; }
    }

    public ulong AddAddress
    {
        readonly get { return inner.add_address; }
        set { inner.add_address = value; }
    }

    public ulong ReachOut
    {
        readonly get { return inner.reach_out; }
        set { inner.reach_out = value; }
    }

    public ulong RemoveAddress
    {
        readonly get { return inner.remove_address; }
        set { inner.remove_address = value; }
    }

    public static unsafe global::AWIroh.Endpoint.FrameStats Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_FrameStats_default();
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.FrameStats(__r);
    }
}

/// <summary>
/// Statistics related to a transmission path.
/// </summary>
public unsafe partial struct PathStats
{
    internal IrohSys.iroh_endpoint_PathStats inner;

    internal PathStats(IrohSys.iroh_endpoint_PathStats inner)
    {
        this.inner = inner;
    }

    /// <summary>
    /// Current best estimate of this connection's latency (round-trip-time).
    /// </summary>
    public global::System.TimeSpan Rtt
    {
        readonly get { return IrohSys.ToTimeSpan(inner.rtt); }
        set { inner.rtt = IrohSys.FromTimeSpan(value); }
    }

    /// <summary>
    /// Statistics about datagrams and bytes sent on this path.
    /// </summary>
    public global::AWIroh.Endpoint.UdpStats UdpTx
    {
        readonly get { return new global::AWIroh.Endpoint.UdpStats(inner.udp_tx); }
        set { inner.udp_tx = value.inner; }
    }

    /// <summary>
    /// Statistics about datagrams and bytes received on this path.
    /// </summary>
    public global::AWIroh.Endpoint.UdpStats UdpRx
    {
        readonly get { return new global::AWIroh.Endpoint.UdpStats(inner.udp_rx); }
        set { inner.udp_rx = value.inner; }
    }

    /// <summary>
    /// Statistics about frames transmitted on this path.
    /// </summary>
    public global::AWIroh.Endpoint.FrameStats FrameTx
    {
        readonly get { return new global::AWIroh.Endpoint.FrameStats(inner.frame_tx); }
        set { inner.frame_tx = value.inner; }
    }

    /// <summary>
    /// Statistics about frames received on this path.
    /// </summary>
    public global::AWIroh.Endpoint.FrameStats FrameRx
    {
        readonly get { return new global::AWIroh.Endpoint.FrameStats(inner.frame_rx); }
        set { inner.frame_rx = value.inner; }
    }

    /// <summary>
    /// Current congestion window of the connection.
    /// </summary>
    public ulong Cwnd
    {
        readonly get { return inner.cwnd; }
        set { inner.cwnd = value; }
    }

    /// <summary>
    /// Congestion controller's estimate of sustainable path bandwidth, in bits per second.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <c>None</c> when the congestion controller does not provide an estimate.
    /// </para>
    /// </remarks>
    public ulong? BandwidthEstimate
    {
        readonly get { return (inner.bandwidth_estimate.is_some ? inner.bandwidth_estimate.value : null); }
        set { inner.bandwidth_estimate = (value is { } __v ? new IrohSys.awiroh_Option_ulong { is_some = true, value = __v } : default); }
    }

    /// <summary>
    /// Congestion events on the connection.
    /// </summary>
    public ulong CongestionEvents
    {
        readonly get { return inner.congestion_events; }
        set { inner.congestion_events = value; }
    }

    /// <summary>
    /// Spurious congestion events on the connection.
    /// </summary>
    public ulong SpuriousCongestionEvents
    {
        readonly get { return inner.spurious_congestion_events; }
        set { inner.spurious_congestion_events = value; }
    }

    /// <summary>
    /// The number of QUIC packets sent on this path.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This counts all packets that are tracked for acknowledgement, including MTUD probes and other probes. It does *not* count off-path packets (e.g. off-path path challenges, off-path path responses, or NAT traversal probes) which are sent via a different code path and are not tracked for acknowledgement.
    /// </para>
    /// <para>
    /// More specific counters such as <c>SentPlpmtudProbes</c> allow breaking this number down further. To get the number of non-probe packets sent, subtract <c>SentPlpmtudProbes</c> from this value.
    /// </para>
    /// <para>
    /// This counts individual QUIC packets, which may differ from <c>UdpStats.Datagrams</c> when packets are coalesced into a single UDP datagram.
    /// </para>
    /// </remarks>
    public ulong SentPackets
    {
        readonly get { return inner.sent_packets; }
        set { inner.sent_packets = value; }
    }

    /// <summary>
    /// The total number of QUIC bytes sent on this path (sum of all sent packet sizes).
    /// </summary>
    /// <remarks>
    /// <para>
    /// This counts only the QUIC packet payload bytes, not UDP/IP header bytes. It does not count bytes for ACK-only (non-ack-eliciting, non-padded) packets, in an effort to stay consistent with <c>LostBytes</c>.
    /// </para>
    /// <para>
    /// If you're interested in the full amount of bytes transmitted, consider looking at <c>ConnectionStats.UdpTx</c>.
    /// </para>
    /// </remarks>
    public ulong SentBytes
    {
        readonly get { return inner.sent_bytes; }
        set { inner.sent_bytes = value; }
    }

    /// <summary>
    /// The number of packets lost on this path.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This counts all packets declared lost, including MTUD probes. More specific counters such as <c>LostPlpmtudProbes</c> allow breaking this number down further.
    /// </para>
    /// </remarks>
    public ulong LostPackets
    {
        readonly get { return inner.lost_packets; }
        set { inner.lost_packets = value; }
    }

    /// <summary>
    /// The number of bytes lost on this path.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This does not count bytes for ACK-only (non-ack-eliciting, non-padded) packets.
    /// </para>
    /// </remarks>
    public ulong LostBytes
    {
        readonly get { return inner.lost_bytes; }
        set { inner.lost_bytes = value; }
    }

    /// <summary>
    /// The number of PLPMTUD probe packets sent on this path.
    /// </summary>
    /// <remarks>
    /// <para>
    /// These are also counted by <c>SentPackets</c> and <c>SentBytes</c>. They are also counted by <c>UdpStats.Datagrams</c>.
    /// </para>
    /// </remarks>
    public ulong SentPlpmtudProbes
    {
        readonly get { return inner.sent_plpmtud_probes; }
        set { inner.sent_plpmtud_probes = value; }
    }

    /// <summary>
    /// The number of PLPMTUD probe packets lost on this path.
    /// </summary>
    /// <remarks>
    /// <para>
    /// These are also counted by <c>LostPackets</c> and <c>LostBytes</c>.
    /// </para>
    /// </remarks>
    public ulong LostPlpmtudProbes
    {
        readonly get { return inner.lost_plpmtud_probes; }
        set { inner.lost_plpmtud_probes = value; }
    }

    /// <summary>
    /// The number of times a black hole was detected in the path.
    /// </summary>
    public ulong BlackHolesDetected
    {
        readonly get { return inner.black_holes_detected; }
        set { inner.black_holes_detected = value; }
    }

    /// <summary>
    /// Largest UDP payload size the path currently supports.
    /// </summary>
    public ushort CurrentMtu
    {
        readonly get { return inner.current_mtu; }
        set { inner.current_mtu = value; }
    }

    public static unsafe global::AWIroh.Endpoint.PathStats Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_PathStats_default();
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.PathStats(__r);
    }
}

/// <summary>
/// Statistics about UDP datagrams transmitted or received on a connection.
/// </summary>
/// <remarks>
/// <para>
/// All QUIC packets are carried by UDP datagrams. Hence, these statistics cover all traffic on a connection.
/// </para>
/// </remarks>
public unsafe partial struct UdpStats
{
    internal IrohSys.iroh_endpoint_UdpStats inner;

    internal UdpStats(IrohSys.iroh_endpoint_UdpStats inner)
    {
        this.inner = inner;
    }

    /// <summary>
    /// The number of UDP datagrams observed.
    /// </summary>
    public ulong Datagrams
    {
        readonly get { return inner.datagrams; }
        set { inner.datagrams = value; }
    }

    /// <summary>
    /// The total amount of bytes which have been transferred inside UDP datagrams.
    /// </summary>
    public ulong Bytes
    {
        readonly get { return inner.bytes; }
        set { inner.bytes = value; }
    }

    /// <summary>
    /// The number of I/O operations executed.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This can't be measured from this crate and will always be 0
    /// </para>
    /// </remarks>
    public ulong Ios
    {
        readonly get { return inner.ios; }
        set { inner.ios = value; }
    }

    public static unsafe global::AWIroh.Endpoint.UdpStats Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_UdpStats_default();
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.UdpStats(__r);
    }
}

/// <summary>
/// Transport-level errors occur when a peer violates the protocol specification
/// </summary>
/// <remarks>
/// <para>
/// <b>Note</b>
/// </para>
/// <para>
/// The <c>PartialEq</c> implementation for this type performs comparison on the <c>code</c> field only
/// </para>
/// </remarks>
public sealed unsafe partial record TransportError
{
    /// <summary>
    /// Type of error
    /// </summary>
    public required global::AWIroh.Endpoint.TransportErrorCode Code { get; init; }

    /// <summary>
    /// Frame type that triggered the error
    /// </summary>
    public required global::AWIroh.Endpoint.MaybeFrame Frame { get; init; }

    /// <summary>
    /// Human-readable explanation of the reason
    /// </summary>
    public required string Reason { get; init; }

    /// <summary>
    /// An underlying crypto (e.g. TLS) layer error
    /// </summary>
    public required string? Crypto { get; init; }

    internal static global::AWIroh.Endpoint.TransportError Take(ref IrohSys.iroh_endpoint_TransportError s)
    {
        return new global::AWIroh.Endpoint.TransportError
        {
            Code = new global::AWIroh.Endpoint.TransportErrorCode(s.code),
            Frame = new global::AWIroh.Endpoint.MaybeFrame(s.frame),
            Reason = IrohSys.ToManagedString(s.reason),
            Crypto = IrohSys.Take_awiroh_Option_awiroh_String(ref s.crypto),
        };
    }

    internal IrohSys.iroh_endpoint_TransportError ToSys(IrohSys.Arena a)
    {
        var r = new IrohSys.iroh_endpoint_TransportError
        {
            code = Code.inner,
            frame = Frame.inner,
            reason = a.String(Reason),
            crypto = IrohSys.ToSys_awiroh_Option_awiroh_String(Crypto, a),
        };
        return r;
    }

    /// <summary>
    /// Construct an error with a code and a reason
    /// </summary>
    public static unsafe global::AWIroh.Endpoint.TransportError New(global::AWIroh.Endpoint.TransportErrorCode @code, string @reason)
    {
        using var __a = new IrohSys.Arena();
        var __a_reason = __a.String(@reason);
        var __r = IrohSys.iroh_endpoint_TransportError_new(@code.inner, &__a_reason);
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.Endpoint.TransportError.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_endpoint_TransportError(&__r);
        }
    }
}

/// <summary>
/// An integer less than 2^62
/// </summary>
/// <remarks>
/// <para>
/// Values of this type are suitable for encoding as QUIC variable-length integer.
/// </para>
/// </remarks>
public unsafe partial struct VarInt : global::System.IComparable<global::AWIroh.Endpoint.VarInt>, global::System.IEquatable<global::AWIroh.Endpoint.VarInt>
{
    internal IrohSys.iroh_endpoint_VarInt inner;

    internal VarInt(IrohSys.iroh_endpoint_VarInt inner)
    {
        this.inner = inner;
    }

    public ulong Value
    {
        readonly get { return inner.value; }
        set { inner.value = value; }
    }

    /// <summary>
    /// The largest representable value
    /// </summary>
    public static readonly global::AWIroh.Endpoint.VarInt Max = new global::AWIroh.Endpoint.VarInt(IrohSys.iroh_endpoint_VarInt_MAX);

    /// <summary>
    /// The largest encoded value length
    /// </summary>
    public const nuint MaxSize = IrohSys.iroh_endpoint_VarInt_MAX_SIZE;

    /// <summary>
    /// Construct a <c>VarInt</c> infallibly
    /// </summary>
    public static unsafe global::AWIroh.Endpoint.VarInt FromU32(uint @x)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_VarInt_from_u32(@x);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.VarInt(__r);
    }

    /// <summary>
    /// Succeeds iff <c>x</c> &lt; 2^62
    /// </summary>
    public static unsafe global::AWIroh.Endpoint.VarInt FromU64(ulong @x)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_VarInt_from_u64(@x);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_endpoint_VarInt_iroh_endpoint_VarIntBoundsExceeded_ptr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_endpoint_VarInt_iroh_endpoint_VarIntBoundsExceeded_ptr(&__r);
        }
    }

    /// <summary>
    /// Create a VarInt without ensuring it's in range
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Safety</b>
    /// </para>
    /// <para>
    /// <c>x</c> must be less than 2^62.
    /// </para>
    /// </remarks>
    public static unsafe global::AWIroh.Endpoint.VarInt FromU64Unchecked(ulong @x)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_VarInt_from_u64_unchecked(@x);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.VarInt(__r);
    }

    /// <summary>
    /// Extract the integer value
    /// </summary>
    public unsafe ulong IntoInner()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_VarInt_into_inner(inner);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Saturating integer addition. Computes self + rhs, saturating at the numeric bounds instead of overflowing.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.VarInt SaturatingAdd(global::AWIroh.Endpoint.VarInt @rhs)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_VarInt_saturating_add(inner, @rhs.inner);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.VarInt(__r);
    }

    public static unsafe global::AWIroh.Endpoint.VarInt Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_VarInt_default();
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.VarInt(__r);
    }

    public bool Equals(global::AWIroh.Endpoint.VarInt other)
    {
        return EqualsCore(other);
    }

    private unsafe bool EqualsCore(global::AWIroh.Endpoint.VarInt @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_VarInt_eq(inner, @other.inner);
        IrohSys.CheckPanic();
        return __r;
    }

    public int CompareTo(global::AWIroh.Endpoint.VarInt other)
    {
        return CompareToCore(other);
    }

    private unsafe sbyte CompareToCore(global::AWIroh.Endpoint.VarInt @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_VarInt_cmp(inner, @other.inner);
        IrohSys.CheckPanic();
        return __r;
    }

    public override int GetHashCode()
    {
        ulong h = HashCore();
        return (int)h ^ (int)(h >> 32);
    }

    private unsafe ulong HashCore()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_VarInt_hash(inner);
        IrohSys.CheckPanic();
        return __r;
    }

    public static unsafe global::AWIroh.Endpoint.VarInt From(global::AWIroh.Endpoint.VarInt @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_VarInt_from_0(@value.inner);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.VarInt(__r);
    }

    public static unsafe global::AWIroh.Endpoint.VarInt From(byte @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_VarInt_from_1(@value);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.VarInt(__r);
    }

    public static unsafe global::AWIroh.Endpoint.VarInt From(ushort @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_VarInt_from_2(@value);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.VarInt(__r);
    }

    public static unsafe global::AWIroh.Endpoint.VarInt From(uint @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_VarInt_from_3(@value);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.VarInt(__r);
    }

    public static unsafe global::AWIroh.Endpoint.VarInt TryFrom(ulong @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_VarInt_try_from_0(@value);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_endpoint_VarInt_iroh_endpoint_VarIntBoundsExceeded_ptr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_endpoint_VarInt_iroh_endpoint_VarIntBoundsExceeded_ptr(&__r);
        }
    }

    public static unsafe global::AWIroh.Endpoint.VarInt TryFrom(nuint @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_VarInt_try_from_2(@value);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_endpoint_VarInt_iroh_endpoint_VarIntBoundsExceeded_ptr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_endpoint_VarInt_iroh_endpoint_VarIntBoundsExceeded_ptr(&__r);
        }
    }

    public override unsafe string ToString()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_VarInt_to_string(inner);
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

    public static unsafe global::AWIroh.Endpoint.VarInt From(global::AWIroh.Endpoint.TransportErrorCode @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_VarInt_from_6(@value.inner);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.VarInt(__r);
    }

    public static unsafe global::AWIroh.Endpoint.VarInt From(global::AWIroh.Endpoint.StreamId @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_VarInt_from_7(@value.inner);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.VarInt(__r);
    }

    public override bool Equals(object? obj)
    {
        return obj is global::AWIroh.Endpoint.VarInt other && Equals(other);
    }

    public static bool operator ==(global::AWIroh.Endpoint.VarInt left, global::AWIroh.Endpoint.VarInt right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(global::AWIroh.Endpoint.VarInt left, global::AWIroh.Endpoint.VarInt right)
    {
        return !(left == right);
    }
}

/// <summary>
/// Id representing different paths when using multipath extension
/// </summary>
public unsafe partial struct PathId : global::System.IComparable<global::AWIroh.Endpoint.PathId>, global::System.IEquatable<global::AWIroh.Endpoint.PathId>
{
    internal IrohSys.iroh_endpoint_PathId inner;

    internal PathId(IrohSys.iroh_endpoint_PathId inner)
    {
        this.inner = inner;
    }

    public uint Value
    {
        readonly get { return inner.value; }
        set { inner.value = value; }
    }

    /// <summary>
    /// The maximum path ID allowed.
    /// </summary>
    public static readonly global::AWIroh.Endpoint.PathId Max = new global::AWIroh.Endpoint.PathId(IrohSys.iroh_endpoint_PathId_MAX);

    /// <summary>
    /// The 0 path id.
    /// </summary>
    public static readonly global::AWIroh.Endpoint.PathId Zero = new global::AWIroh.Endpoint.PathId(IrohSys.iroh_endpoint_PathId_ZERO);

    /// <summary>
    /// Saturating integer addition. Computes self + rhs, saturating at the numeric bounds instead of overflowing.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.PathId SaturatingAdd(global::AWIroh.Endpoint.PathId @rhs)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_PathId_saturating_add(inner, @rhs.inner);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.PathId(__r);
    }

    /// <summary>
    /// Saturating integer subtraction. Computes self - rhs, saturating at the numeric bounds instead of overflowing.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.PathId SaturatingSub(global::AWIroh.Endpoint.PathId @rhs)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_PathId_saturating_sub(inner, @rhs.inner);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.PathId(__r);
    }

    public bool Equals(global::AWIroh.Endpoint.PathId other)
    {
        return EqualsCore(other);
    }

    private unsafe bool EqualsCore(global::AWIroh.Endpoint.PathId @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_PathId_eq(inner, @other.inner);
        IrohSys.CheckPanic();
        return __r;
    }

    public int CompareTo(global::AWIroh.Endpoint.PathId other)
    {
        return CompareToCore(other);
    }

    private unsafe sbyte CompareToCore(global::AWIroh.Endpoint.PathId @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_PathId_cmp(inner, @other.inner);
        IrohSys.CheckPanic();
        return __r;
    }

    public static unsafe global::AWIroh.Endpoint.PathId Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_PathId_default();
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.PathId(__r);
    }

    public override int GetHashCode()
    {
        ulong h = HashCore();
        return (int)h ^ (int)(h >> 32);
    }

    private unsafe ulong HashCore()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_PathId_hash(inner);
        IrohSys.CheckPanic();
        return __r;
    }

    public override unsafe string ToString()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_PathId_to_string(inner);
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

    public override bool Equals(object? obj)
    {
        return obj is global::AWIroh.Endpoint.PathId other && Equals(other);
    }

    public static bool operator ==(global::AWIroh.Endpoint.PathId left, global::AWIroh.Endpoint.PathId right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(global::AWIroh.Endpoint.PathId left, global::AWIroh.Endpoint.PathId right)
    {
        return !(left == right);
    }
}

/// <summary>
/// Identifier for a stream within a particular connection
/// </summary>
public unsafe partial struct StreamId : global::System.IComparable<global::AWIroh.Endpoint.StreamId>, global::System.IEquatable<global::AWIroh.Endpoint.StreamId>
{
    internal IrohSys.iroh_endpoint_StreamId inner;

    internal StreamId(IrohSys.iroh_endpoint_StreamId inner)
    {
        this.inner = inner;
    }

    public ulong Value
    {
        readonly get { return inner.value; }
        set { inner.value = value; }
    }

    /// <summary>
    /// Create a new StreamId
    /// </summary>
    public static unsafe global::AWIroh.Endpoint.StreamId New(global::AWIroh.Endpoint.Side @initiator, global::AWIroh.Endpoint.Dir @dir, ulong @index)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_StreamId_new((IrohSys.iroh_endpoint_Side)@initiator, (IrohSys.iroh_endpoint_Dir)@dir, @index);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.StreamId(__r);
    }

    /// <summary>
    /// Which side of a connection initiated the stream
    /// </summary>
    public unsafe global::AWIroh.Endpoint.Side Initiator()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_StreamId_initiator(inner);
        IrohSys.CheckPanic();
        return (global::AWIroh.Endpoint.Side)__r;
    }

    /// <summary>
    /// Which directions data flows in
    /// </summary>
    public unsafe global::AWIroh.Endpoint.Dir Dir()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_StreamId_dir(inner);
        IrohSys.CheckPanic();
        return (global::AWIroh.Endpoint.Dir)__r;
    }

    /// <summary>
    /// Distinguishes streams of the same initiator and directionality
    /// </summary>
    public unsafe ulong Index()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_StreamId_index(inner);
        IrohSys.CheckPanic();
        return __r;
    }

    public bool Equals(global::AWIroh.Endpoint.StreamId other)
    {
        return EqualsCore(other);
    }

    private unsafe bool EqualsCore(global::AWIroh.Endpoint.StreamId @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_StreamId_eq(inner, @other.inner);
        IrohSys.CheckPanic();
        return __r;
    }

    public int CompareTo(global::AWIroh.Endpoint.StreamId other)
    {
        return CompareToCore(other);
    }

    private unsafe sbyte CompareToCore(global::AWIroh.Endpoint.StreamId @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_StreamId_cmp(inner, @other.inner);
        IrohSys.CheckPanic();
        return __r;
    }

    public override int GetHashCode()
    {
        ulong h = HashCore();
        return (int)h ^ (int)(h >> 32);
    }

    private unsafe ulong HashCore()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_StreamId_hash(inner);
        IrohSys.CheckPanic();
        return __r;
    }

    public override unsafe string ToString()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_StreamId_to_string(inner);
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

    public static unsafe global::AWIroh.Endpoint.StreamId From(global::AWIroh.Endpoint.StreamId @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_StreamId_from_0(@value.inner);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.StreamId(__r);
    }

    public static unsafe global::AWIroh.Endpoint.StreamId From(global::AWIroh.Endpoint.VarInt @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_StreamId_from_1(@value.inner);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.StreamId(__r);
    }

    public override bool Equals(object? obj)
    {
        return obj is global::AWIroh.Endpoint.StreamId other && Equals(other);
    }

    public static bool operator ==(global::AWIroh.Endpoint.StreamId left, global::AWIroh.Endpoint.StreamId right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(global::AWIroh.Endpoint.StreamId left, global::AWIroh.Endpoint.StreamId right)
    {
        return !(left == right);
    }
}

/// <summary>
/// Transport-level error code
/// </summary>
public unsafe partial struct TransportErrorCode : global::System.IEquatable<global::AWIroh.Endpoint.TransportErrorCode>
{
    internal IrohSys.iroh_endpoint_TransportErrorCode inner;

    internal TransportErrorCode(IrohSys.iroh_endpoint_TransportErrorCode inner)
    {
        this.inner = inner;
    }

    public ulong Value
    {
        readonly get { return inner.value; }
        set { inner.value = value; }
    }

    /// <summary>
    /// the connection is being closed abruptly in the absence of any error
    /// </summary>
    public static readonly global::AWIroh.Endpoint.TransportErrorCode NoError = new global::AWIroh.Endpoint.TransportErrorCode(IrohSys.iroh_endpoint_TransportErrorCode_NO_ERROR);

    /// <summary>
    /// the endpoint encountered an internal error and cannot continue with the connection
    /// </summary>
    public static readonly global::AWIroh.Endpoint.TransportErrorCode InternalError = new global::AWIroh.Endpoint.TransportErrorCode(IrohSys.iroh_endpoint_TransportErrorCode_INTERNAL_ERROR);

    /// <summary>
    /// the server refused to accept a new connection
    /// </summary>
    public static readonly global::AWIroh.Endpoint.TransportErrorCode ConnectionRefused = new global::AWIroh.Endpoint.TransportErrorCode(IrohSys.iroh_endpoint_TransportErrorCode_CONNECTION_REFUSED);

    /// <summary>
    /// received more data than permitted in advertised data limits
    /// </summary>
    public static readonly global::AWIroh.Endpoint.TransportErrorCode FlowControlError = new global::AWIroh.Endpoint.TransportErrorCode(IrohSys.iroh_endpoint_TransportErrorCode_FLOW_CONTROL_ERROR);

    /// <summary>
    /// received a frame for a stream identifier that exceeded advertised the stream limit for the corresponding stream type
    /// </summary>
    public static readonly global::AWIroh.Endpoint.TransportErrorCode StreamLimitError = new global::AWIroh.Endpoint.TransportErrorCode(IrohSys.iroh_endpoint_TransportErrorCode_STREAM_LIMIT_ERROR);

    /// <summary>
    /// received a frame for a stream that was not in a state that permitted that frame
    /// </summary>
    public static readonly global::AWIroh.Endpoint.TransportErrorCode StreamStateError = new global::AWIroh.Endpoint.TransportErrorCode(IrohSys.iroh_endpoint_TransportErrorCode_STREAM_STATE_ERROR);

    /// <summary>
    /// received a STREAM frame or a RESET_STREAM frame containing a different final size to the one already established
    /// </summary>
    public static readonly global::AWIroh.Endpoint.TransportErrorCode FinalSizeError = new global::AWIroh.Endpoint.TransportErrorCode(IrohSys.iroh_endpoint_TransportErrorCode_FINAL_SIZE_ERROR);

    /// <summary>
    /// received a frame that was badly formatted
    /// </summary>
    public static readonly global::AWIroh.Endpoint.TransportErrorCode FrameEncodingError = new global::AWIroh.Endpoint.TransportErrorCode(IrohSys.iroh_endpoint_TransportErrorCode_FRAME_ENCODING_ERROR);

    /// <summary>
    /// received transport parameters that were badly formatted, included an invalid value, was absent even though it is mandatory, was present though it is forbidden, or is otherwise in error
    /// </summary>
    public static readonly global::AWIroh.Endpoint.TransportErrorCode TransportParameterError = new global::AWIroh.Endpoint.TransportErrorCode(IrohSys.iroh_endpoint_TransportErrorCode_TRANSPORT_PARAMETER_ERROR);

    /// <summary>
    /// the number of connection IDs provided by the peer exceeds the advertised active_connection_id_limit
    /// </summary>
    public static readonly global::AWIroh.Endpoint.TransportErrorCode ConnectionIdLimitError = new global::AWIroh.Endpoint.TransportErrorCode(IrohSys.iroh_endpoint_TransportErrorCode_CONNECTION_ID_LIMIT_ERROR);

    /// <summary>
    /// detected an error with protocol compliance that was not covered by more specific error codes
    /// </summary>
    public static readonly global::AWIroh.Endpoint.TransportErrorCode ProtocolViolation = new global::AWIroh.Endpoint.TransportErrorCode(IrohSys.iroh_endpoint_TransportErrorCode_PROTOCOL_VIOLATION);

    /// <summary>
    /// received an invalid Retry Token in a client Initial
    /// </summary>
    public static readonly global::AWIroh.Endpoint.TransportErrorCode InvalidToken = new global::AWIroh.Endpoint.TransportErrorCode(IrohSys.iroh_endpoint_TransportErrorCode_INVALID_TOKEN);

    /// <summary>
    /// the application or application protocol caused the connection to be closed during the handshake
    /// </summary>
    public static readonly global::AWIroh.Endpoint.TransportErrorCode ApplicationError = new global::AWIroh.Endpoint.TransportErrorCode(IrohSys.iroh_endpoint_TransportErrorCode_APPLICATION_ERROR);

    /// <summary>
    /// received more data in CRYPTO frames than can be buffered
    /// </summary>
    public static readonly global::AWIroh.Endpoint.TransportErrorCode CryptoBufferExceeded = new global::AWIroh.Endpoint.TransportErrorCode(IrohSys.iroh_endpoint_TransportErrorCode_CRYPTO_BUFFER_EXCEEDED);

    /// <summary>
    /// key update error
    /// </summary>
    public static readonly global::AWIroh.Endpoint.TransportErrorCode KeyUpdateError = new global::AWIroh.Endpoint.TransportErrorCode(IrohSys.iroh_endpoint_TransportErrorCode_KEY_UPDATE_ERROR);

    /// <summary>
    /// the endpoint has reached the confidentiality or integrity limit for the AEAD algorithm
    /// </summary>
    public static readonly global::AWIroh.Endpoint.TransportErrorCode AeadLimitReached = new global::AWIroh.Endpoint.TransportErrorCode(IrohSys.iroh_endpoint_TransportErrorCode_AEAD_LIMIT_REACHED);

    /// <summary>
    /// no viable network path exists
    /// </summary>
    public static readonly global::AWIroh.Endpoint.TransportErrorCode NoViablePath = new global::AWIroh.Endpoint.TransportErrorCode(IrohSys.iroh_endpoint_TransportErrorCode_NO_VIABLE_PATH);

    /// <summary>
    /// Path abandoned at the application's request
    /// </summary>
    public static readonly global::AWIroh.Endpoint.TransportErrorCode ApplicationAbandonPath = new global::AWIroh.Endpoint.TransportErrorCode(IrohSys.iroh_endpoint_TransportErrorCode_APPLICATION_ABANDON_PATH);

    /// <summary>
    /// Path abandoned due to resource limitations in the transport
    /// </summary>
    public static readonly global::AWIroh.Endpoint.TransportErrorCode PathResourceLimitReached = new global::AWIroh.Endpoint.TransportErrorCode(IrohSys.iroh_endpoint_TransportErrorCode_PATH_RESOURCE_LIMIT_REACHED);

    /// <summary>
    /// Path abandoned due to unstable interfaces
    /// </summary>
    public static readonly global::AWIroh.Endpoint.TransportErrorCode PathUnstableOrPoor = new global::AWIroh.Endpoint.TransportErrorCode(IrohSys.iroh_endpoint_TransportErrorCode_PATH_UNSTABLE_OR_POOR);

    /// <summary>
    /// Path abandoned due to no available connection IDs for the path
    /// </summary>
    public static readonly global::AWIroh.Endpoint.TransportErrorCode NoCidAvailableForPath = new global::AWIroh.Endpoint.TransportErrorCode(IrohSys.iroh_endpoint_TransportErrorCode_NO_CID_AVAILABLE_FOR_PATH);

    /// <summary>
    /// Create QUIC error code from TLS alert code
    /// </summary>
    public static unsafe global::AWIroh.Endpoint.TransportErrorCode Crypto(byte @code)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_TransportErrorCode_crypto(@code);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.TransportErrorCode(__r);
    }

    public bool Equals(global::AWIroh.Endpoint.TransportErrorCode other)
    {
        return EqualsCore(other);
    }

    private unsafe bool EqualsCore(global::AWIroh.Endpoint.TransportErrorCode @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_TransportErrorCode_eq(inner, @other.inner);
        IrohSys.CheckPanic();
        return __r;
    }

    public static unsafe global::AWIroh.Endpoint.TransportErrorCode From(global::AWIroh.Endpoint.TransportErrorCode @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_TransportErrorCode_from_0(@value.inner);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.TransportErrorCode(__r);
    }

    public static unsafe global::AWIroh.Endpoint.TransportErrorCode From(global::AWIroh.Endpoint.VarInt @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_TransportErrorCode_from_1(@value.inner);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.TransportErrorCode(__r);
    }

    public override unsafe string ToString()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_TransportErrorCode_to_string(inner);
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

    public override bool Equals(object? obj)
    {
        return obj is global::AWIroh.Endpoint.TransportErrorCode other && Equals(other);
    }

    public static bool operator ==(global::AWIroh.Endpoint.TransportErrorCode left, global::AWIroh.Endpoint.TransportErrorCode right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(global::AWIroh.Endpoint.TransportErrorCode left, global::AWIroh.Endpoint.TransportErrorCode right)
    {
        return !(left == right);
    }

    public override int GetHashCode()
    {
        return 0;
    }
}

/// <summary>
/// Maximum duration of inactivity to accept before timing out the connection
/// </summary>
/// <remarks>
/// <para>
/// This wraps an underlying <see cref="AWIroh.Endpoint.VarInt"/>, representing the duration in milliseconds. Values can be constructed by converting directly from <c>VarInt</c>, or using <c>TryFrom&lt;Duration&gt;</c>.
/// </para>
/// <code>
/// // A `VarInt`-encoded value in milliseconds
/// let timeout = IdleTimeout::from(VarInt::from_u32(10_000));
///
/// // Try to convert a `Duration` into a `VarInt`-encoded timeout
/// let timeout = IdleTimeout::try_from(Duration::from_secs(10))?;
/// </code>
/// </remarks>
public unsafe partial struct IdleTimeout : global::System.IComparable<global::AWIroh.Endpoint.IdleTimeout>, global::System.IEquatable<global::AWIroh.Endpoint.IdleTimeout>
{
    internal IrohSys.iroh_endpoint_IdleTimeout inner;

    internal IdleTimeout(IrohSys.iroh_endpoint_IdleTimeout inner)
    {
        this.inner = inner;
    }

    public global::AWIroh.Endpoint.VarInt Value
    {
        readonly get { return new global::AWIroh.Endpoint.VarInt(inner.value); }
        set { inner.value = value.inner; }
    }

    public static unsafe global::AWIroh.Endpoint.IdleTimeout Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_IdleTimeout_default();
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.IdleTimeout(__r);
    }

    public override int GetHashCode()
    {
        ulong h = HashCore();
        return (int)h ^ (int)(h >> 32);
    }

    private unsafe ulong HashCore()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_IdleTimeout_hash(inner);
        IrohSys.CheckPanic();
        return __r;
    }

    public int CompareTo(global::AWIroh.Endpoint.IdleTimeout other)
    {
        return CompareToCore(other);
    }

    private unsafe sbyte CompareToCore(global::AWIroh.Endpoint.IdleTimeout @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_IdleTimeout_cmp(inner, @other.inner);
        IrohSys.CheckPanic();
        return __r;
    }

    public bool Equals(global::AWIroh.Endpoint.IdleTimeout other)
    {
        return EqualsCore(other);
    }

    private unsafe bool EqualsCore(global::AWIroh.Endpoint.IdleTimeout @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_IdleTimeout_eq(inner, @other.inner);
        IrohSys.CheckPanic();
        return __r;
    }

    public static unsafe global::AWIroh.Endpoint.IdleTimeout From(global::AWIroh.Endpoint.VarInt @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_IdleTimeout_from_0(@value.inner);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.IdleTimeout(__r);
    }

    public static unsafe global::AWIroh.Endpoint.IdleTimeout TryFrom(global::System.TimeSpan @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_IdleTimeout_try_from_0(IrohSys.FromTimeSpan(@value));
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_endpoint_IdleTimeout_iroh_endpoint_VarIntBoundsExceeded_ptr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_endpoint_IdleTimeout_iroh_endpoint_VarIntBoundsExceeded_ptr(&__r);
        }
    }

    public override bool Equals(object? obj)
    {
        return obj is global::AWIroh.Endpoint.IdleTimeout other && Equals(other);
    }

    public static bool operator ==(global::AWIroh.Endpoint.IdleTimeout left, global::AWIroh.Endpoint.IdleTimeout right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(global::AWIroh.Endpoint.IdleTimeout left, global::AWIroh.Endpoint.IdleTimeout right)
    {
        return !(left == right);
    }
}

public unsafe partial struct StreamInfo
{
    internal IrohSys.iroh_endpoint_StreamInfo inner;

    internal StreamInfo(IrohSys.iroh_endpoint_StreamInfo inner)
    {
        this.inner = inner;
    }

    public byte Value
    {
        readonly get { return inner.value; }
        set { inner.value = value; }
    }
}

public unsafe partial struct DatagramInfo
{
    internal IrohSys.iroh_endpoint_DatagramInfo inner;

    internal DatagramInfo(IrohSys.iroh_endpoint_DatagramInfo inner)
    {
        this.inner = inner;
    }

    public byte Value
    {
        readonly get { return inner.value; }
        set { inner.value = value; }
    }
}

/// <summary>
/// The type of direct address.
/// </summary>
/// <remarks>
/// <para>
/// These are the various sources or origins from which an iroh endpoint might have found a possible <see cref="AWIroh.Endpoint.DirectAddr"/>.
/// </para>
/// </remarks>
public enum DirectAddrType : uint
{
    /// <summary>
    /// Not yet determined..
    /// </summary>
    Unknown = IrohSys.iroh_endpoint_DirectAddrType.Unknown,
    /// <summary>
    /// A locally bound socket address.
    /// </summary>
    Local = IrohSys.iroh_endpoint_DirectAddrType.Local,
    /// <summary>
    /// Public internet address discovered via QAD.
    /// </summary>
    /// <remarks>
    /// <para>
    /// When possible an iroh endpoint will perform QAD to discover which is the address from which it sends data on the public internet.  This can be different from locally bound addresses when the endpoint is on a local network which performs NAT or similar.
    /// </para>
    /// </remarks>
    Qad = IrohSys.iroh_endpoint_DirectAddrType.Qad,
    /// <summary>
    /// An address assigned by the router using port mapping.
    /// </summary>
    /// <remarks>
    /// <para>
    /// When possible an iroh endpoint will request a port mapping from the local router to get a publicly routable direct address.
    /// </para>
    /// </remarks>
    Portmapped = IrohSys.iroh_endpoint_DirectAddrType.Portmapped,
    /// <summary>
    /// Hard NAT: QAD'ed IPv4 address + local fixed port.
    /// </summary>
    /// <remarks>
    /// <para>
    /// It is possible to configure iroh to bound to a specific port and independently configure the router to forward this port to the iroh endpoint.  This indicates a situation like this, which still uses QAD to discover the public address.
    /// </para>
    /// </remarks>
    Qad4LocalPort = IrohSys.iroh_endpoint_DirectAddrType.Qad4LocalPort,
    /// <summary>
    /// An address explicitly provided by the user via configuration.
    /// </summary>
    Config = IrohSys.iroh_endpoint_DirectAddrType.Config,
}

public static unsafe partial class DirectAddrTypeImpl
{
    public static unsafe string ToDisplayString(this global::AWIroh.Endpoint.DirectAddrType self)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_DirectAddrType_to_string((IrohSys.iroh_endpoint_DirectAddrType)self);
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
/// Information how a transport address is used.
/// </summary>
public enum TransportAddrUsage : uint
{
    /// <summary>
    /// The address is in active use.
    /// </summary>
    Active = IrohSys.iroh_endpoint_TransportAddrUsage.Active,
    /// <summary>
    /// The address is not currently used.
    /// </summary>
    Inactive = IrohSys.iroh_endpoint_TransportAddrUsage.Inactive,
}

/// <summary>
/// Configuration for the portmapper service (UPnP, PCP, NAT-PMP).
/// </summary>
/// <remarks>
/// <para>
/// Port mapping asks the local router to open an external port so peers can reach this endpoint directly, improving connectivity behind NATs. The discovery step (UPnP uses SSDP multicast) can, however, trigger firewall prompts on some networks — see <c>PortmapperConfig.Disabled</c>.
/// </para>
/// <para>
/// Used with <c>Builder.PortmapperConfig</c>.
/// </para>
/// </remarks>
public enum PortmapperConfig : uint
{
    /// <summary>
    /// Enable portmapping with default settings.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is the default.
    /// </para>
    /// </remarks>
    Enabled = IrohSys.iroh_endpoint_PortmapperConfig.Enabled,
    /// <summary>
    /// Disable portmapping.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Skips the UPnP/PCP/NAT-PMP gateway probing. Use this to avoid the SSDP multicast discovery that can raise firewall dialogs (notably on macOS), at the cost of potentially worse direct connectivity behind some NATs.
    /// </para>
    /// </remarks>
    Disabled = IrohSys.iroh_endpoint_PortmapperConfig.Disabled,
}

public static unsafe partial class PortmapperConfigImpl
{
    public static unsafe global::AWIroh.Endpoint.PortmapperConfig Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_PortmapperConfig_default();
        IrohSys.CheckPanic();
        return (global::AWIroh.Endpoint.PortmapperConfig)__r;
    }
}

/// <summary>
/// Outcome of <c>EndpointHooks.BeforeConnect</c>
/// </summary>
public enum BeforeConnectOutcome : uint
{
    /// <summary>
    /// Accept the connect attempt.
    /// </summary>
    Accept = IrohSys.iroh_endpoint_BeforeConnectOutcome.Accept,
    /// <summary>
    /// Reject the connect attempt.
    /// </summary>
    Reject = IrohSys.iroh_endpoint_BeforeConnectOutcome.Reject,
}

/// <summary>
/// Whether a stream communicates data in both directions or only from the initiator
/// </summary>
public enum Dir : uint
{
    /// <summary>
    /// Data flows in both directions
    /// </summary>
    Bi = IrohSys.iroh_endpoint_Dir.Bi,
    /// <summary>
    /// Data flows only from the stream's initiator
    /// </summary>
    Uni = IrohSys.iroh_endpoint_Dir.Uni,
}

public static unsafe partial class DirImpl
{
    public static unsafe string ToDisplayString(this global::AWIroh.Endpoint.Dir self)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Dir_to_string((IrohSys.iroh_endpoint_Dir)self);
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
/// Whether an endpoint was the initiator of a connection
/// </summary>
public enum Side : uint
{
    /// <summary>
    /// The initiator of a connection
    /// </summary>
    Client = IrohSys.iroh_endpoint_Side.Client,
    /// <summary>
    /// The acceptor of a connection
    /// </summary>
    Server = IrohSys.iroh_endpoint_Side.Server,
}

public static unsafe partial class SideImpl
{
    /// <summary>
    /// Shorthand for <c>self == Side::Client</c>
    /// </summary>
    public static unsafe bool IsClient(this global::AWIroh.Endpoint.Side self)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Side_is_client((IrohSys.iroh_endpoint_Side)self);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Shorthand for <c>self == Side::Server</c>
    /// </summary>
    public static unsafe bool IsServer(this global::AWIroh.Endpoint.Side self)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Side_is_server((IrohSys.iroh_endpoint_Side)self);
        IrohSys.CheckPanic();
        return __r;
    }

    public static unsafe global::AWIroh.Endpoint.Side From(global::AWIroh.Endpoint.Side @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_Side_from_0((IrohSys.iroh_endpoint_Side)@value);
        IrohSys.CheckPanic();
        return (global::AWIroh.Endpoint.Side)__r;
    }
}

/// <summary>
/// Configuration of the relay servers for an <see cref="AWIroh.Endpoint.Endpoint"/>.
/// </summary>
public unsafe partial struct RelayMode
{
    public enum Kind : uint
    {
        /// <summary>
        /// Disable relay servers completely. This means that neither listening nor dialing relays will be available.
        /// </summary>
        Disabled = IrohSys.iroh_endpoint_RelayMode_Tag.Disabled,
        /// <summary>
        /// Use the default relay map, with production relay servers from n0.
        /// </summary>
        /// <remarks>
        /// <para>
        /// See <c>prod</c> for the severs used.
        /// </para>
        /// </remarks>
        Default = IrohSys.iroh_endpoint_RelayMode_Tag.Default,
        /// <summary>
        /// Use the staging relay servers from n0.
        /// </summary>
        Staging = IrohSys.iroh_endpoint_RelayMode_Tag.Staging,
        /// <summary>
        /// Use a custom relay map.
        /// </summary>
        Custom = IrohSys.iroh_endpoint_RelayMode_Tag.Custom,
    }

    public struct CustomBody
    {
        public global::AWIroh.RelayMap Item1;
    }

    public Kind Tag;

    /// <summary>
    /// Use a custom relay map.
    /// </summary>
    public CustomBody Custom;

    internal static global::AWIroh.Endpoint.RelayMode Take(ref IrohSys.iroh_endpoint_RelayMode s)
    {
        var r = new global::AWIroh.Endpoint.RelayMode { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_endpoint_RelayMode_Tag.Custom:
                r.Custom.Item1 = global::AWIroh.RelayMap.Take(ref s.u.Custom._0);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_endpoint_RelayMode ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_endpoint_RelayMode { tag = (IrohSys.iroh_endpoint_RelayMode_Tag)Tag };
        switch (Tag)
        {
            case Kind.Custom:
                s.u.Custom._0 = a.Keep(Custom.Item1).Ptr;
                break;
        }
        return s;
    }

    /// <summary>
    /// Returns the relay map for this mode.
    /// </summary>
    public unsafe global::AWIroh.RelayMap RelayMap()
    {
        using var __a = new IrohSys.Arena();
        var __self = ToSys(__a);
        var __r = IrohSys.iroh_endpoint_RelayMode_relay_map(&__self);
        IrohSys.CheckPanic();
        return global::AWIroh.RelayMap.Take(ref __r);
    }

    /// <summary>
    /// Create a custom relay mode from a list of <see cref="AWIroh.RelayUrl"/>s.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Example</b>
    /// </para>
    /// <code>
    /// RelayMode::custom([
    ///     "https://use1-1.relay.n0.iroh.link.".parse()?,
    ///     "https://euw-1.relay.n0.iroh.link.".parse()?,
    /// ]);
    /// </code>
    /// </remarks>
    public static unsafe global::AWIroh.Endpoint.RelayMode CustomMethod(global::AWIroh.RelayUrl[] @map)
    {
        using var __a = new IrohSys.Arena();
        var __a_map = IrohSys.ToSys_awiroh_Vec_iroh_RelayUrl_ptr(@map, __a);
        var __r = IrohSys.iroh_endpoint_RelayMode_custom(&__a_map);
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
/// Lifecycle notifications for a transmission paths in a connection.
/// </summary>
public unsafe partial struct PathEvent
{
    public enum Kind : uint
    {
        /// <summary>
        /// A new network path was opened.
        /// </summary>
        Opened = IrohSys.iroh_endpoint_PathEvent_Tag.Opened,
        /// <summary>
        /// A network path was closed.
        /// </summary>
        Closed = IrohSys.iroh_endpoint_PathEvent_Tag.Closed,
        /// <summary>
        /// This path was selected for transmission of application data.
        /// </summary>
        Selected = IrohSys.iroh_endpoint_PathEvent_Tag.Selected,
        /// <summary>
        /// Events were dropped before the subscriber received them.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Yielded when the subscriber does not poll the stream fast enough to keep up with the writer. The current set of open paths and the selected path remain accessible via <c>Connection::paths</c>.
        /// </para>
        /// </remarks>
        Lagged = IrohSys.iroh_endpoint_PathEvent_Tag.Lagged,
    }

    public struct OpenedBody
    {
        /// <summary>
        /// Path identifier.
        /// </summary>
        public global::AWIroh.Endpoint.PathId Id;

        /// <summary>
        /// Remote transport address.
        /// </summary>
        public global::AWIroh.TransportAddr RemoteAddr;

        /// <summary>
        /// Local address of the path, if known.
        /// </summary>
        public global::AWIroh.Endpoint.LocalTransportAddr LocalAddr;
    }

    public struct ClosedBody
    {
        /// <summary>
        /// Path identifier.
        /// </summary>
        public global::AWIroh.Endpoint.PathId Id;

        /// <summary>
        /// Remote transport address.
        /// </summary>
        public global::AWIroh.TransportAddr RemoteAddr;

        /// <summary>
        /// Local address of the path, if known.
        /// </summary>
        public global::AWIroh.Endpoint.LocalTransportAddr LocalAddr;

        /// <summary>
        /// Path statistics captured at close time.
        /// </summary>
        public global::System.Runtime.CompilerServices.StrongBox<global::AWIroh.Endpoint.PathStats> LastStats;
    }

    public struct SelectedBody
    {
        /// <summary>
        /// Path identifier of the newly selected path.
        /// </summary>
        public global::AWIroh.Endpoint.PathId Id;

        /// <summary>
        /// Remote transport address of the newly selected path.
        /// </summary>
        public global::AWIroh.TransportAddr RemoteAddr;

        /// <summary>
        /// The local address of the newly selected path, if known.
        /// </summary>
        public global::AWIroh.Endpoint.LocalTransportAddr LocalAddr;
    }

    public struct LaggedBody
    {
        /// <summary>
        /// Number of events dropped since the last delivered event.
        /// </summary>
        public ulong Missed;
    }

    public Kind Tag;

    /// <summary>
    /// A new network path was opened.
    /// </summary>
    public OpenedBody Opened;

    /// <summary>
    /// A network path was closed.
    /// </summary>
    public ClosedBody Closed;

    /// <summary>
    /// This path was selected for transmission of application data.
    /// </summary>
    public SelectedBody Selected;

    /// <summary>
    /// Events were dropped before the subscriber received them.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Yielded when the subscriber does not poll the stream fast enough to keep up with the writer. The current set of open paths and the selected path remain accessible via <c>Connection::paths</c>.
    /// </para>
    /// </remarks>
    public LaggedBody Lagged;

    internal static global::AWIroh.Endpoint.PathEvent Take(ref IrohSys.iroh_endpoint_PathEvent s)
    {
        var r = new global::AWIroh.Endpoint.PathEvent { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_endpoint_PathEvent_Tag.Opened:
                r.Opened.Id = new global::AWIroh.Endpoint.PathId(s.u.Opened.id);
                r.Opened.RemoteAddr = global::AWIroh.TransportAddr.Take(ref s.u.Opened.remote_addr);
                r.Opened.LocalAddr = global::AWIroh.Endpoint.LocalTransportAddr.Take(ref s.u.Opened.local_addr);
                break;
            case IrohSys.iroh_endpoint_PathEvent_Tag.Closed:
                r.Closed.Id = new global::AWIroh.Endpoint.PathId(s.u.Closed.id);
                r.Closed.RemoteAddr = global::AWIroh.TransportAddr.Take(ref s.u.Closed.remote_addr);
                r.Closed.LocalAddr = global::AWIroh.Endpoint.LocalTransportAddr.Take(ref s.u.Closed.local_addr);
                r.Closed.LastStats = new global::System.Runtime.CompilerServices.StrongBox<global::AWIroh.Endpoint.PathStats>(new global::AWIroh.Endpoint.PathStats((*s.u.Closed.last_stats)));
                break;
            case IrohSys.iroh_endpoint_PathEvent_Tag.Selected:
                r.Selected.Id = new global::AWIroh.Endpoint.PathId(s.u.Selected.id);
                r.Selected.RemoteAddr = global::AWIroh.TransportAddr.Take(ref s.u.Selected.remote_addr);
                r.Selected.LocalAddr = global::AWIroh.Endpoint.LocalTransportAddr.Take(ref s.u.Selected.local_addr);
                break;
            case IrohSys.iroh_endpoint_PathEvent_Tag.Lagged:
                r.Lagged.Missed = s.u.Lagged.missed;
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_endpoint_PathEvent ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_endpoint_PathEvent { tag = (IrohSys.iroh_endpoint_PathEvent_Tag)Tag };
        switch (Tag)
        {
            case Kind.Opened:
                s.u.Opened.id = Opened.Id.inner;
                s.u.Opened.remote_addr = Opened.RemoteAddr.ToSys(a);
                s.u.Opened.local_addr = Opened.LocalAddr.ToSys(a);
                break;
            case Kind.Closed:
                s.u.Closed.id = Closed.Id.inner;
                s.u.Closed.remote_addr = Closed.RemoteAddr.ToSys(a);
                s.u.Closed.local_addr = Closed.LocalAddr.ToSys(a);
                s.u.Closed.last_stats = a.Box(Closed.LastStats.Value.inner);
                break;
            case Kind.Selected:
                s.u.Selected.id = Selected.Id.inner;
                s.u.Selected.remote_addr = Selected.RemoteAddr.ToSys(a);
                s.u.Selected.local_addr = Selected.LocalAddr.ToSys(a);
                break;
            case Kind.Lagged:
                s.u.Lagged.missed = Lagged.Missed;
                break;
        }
        return s;
    }
}

/// <summary>
/// The local address of a network path.
/// </summary>
public unsafe partial struct LocalTransportAddr
{
    public enum Kind : uint
    {
        /// <summary>
        /// The local IP.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This is almost always present, only some very old operating systems do not support it.
        /// </para>
        /// </remarks>
        Ip = IrohSys.iroh_endpoint_LocalTransportAddr_Tag.Ip,
        /// <summary>
        /// The relay over which this network path is connected.
        /// </summary>
        Relay = IrohSys.iroh_endpoint_LocalTransportAddr_Tag.Relay,
        /// <summary>
        /// The local custom address, if the transport reports one.
        /// </summary>
        Custom = IrohSys.iroh_endpoint_LocalTransportAddr_Tag.Custom,
    }

    public struct IpBody
    {
        public global::System.Net.IPAddress? Item1;
    }

    public struct RelayBody
    {
        public global::AWIroh.RelayUrl Item1;
    }

    public struct CustomBody
    {
        public global::AWIroh.CustomAddr? Item1;
    }

    public Kind Tag;

    /// <summary>
    /// The local IP.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is almost always present, only some very old operating systems do not support it.
    /// </para>
    /// </remarks>
    public IpBody Ip;

    /// <summary>
    /// The relay over which this network path is connected.
    /// </summary>
    public RelayBody Relay;

    /// <summary>
    /// The local custom address, if the transport reports one.
    /// </summary>
    public CustomBody Custom;

    internal static global::AWIroh.Endpoint.LocalTransportAddr Take(ref IrohSys.iroh_endpoint_LocalTransportAddr s)
    {
        var r = new global::AWIroh.Endpoint.LocalTransportAddr { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_endpoint_LocalTransportAddr_Tag.Ip:
                r.Ip.Item1 = IrohSys.Take_awiroh_Option_std_net_IpAddr(ref s.u.Ip._0);
                break;
            case IrohSys.iroh_endpoint_LocalTransportAddr_Tag.Relay:
                r.Relay.Item1 = global::AWIroh.RelayUrl.Take(ref s.u.Relay._0);
                break;
            case IrohSys.iroh_endpoint_LocalTransportAddr_Tag.Custom:
                r.Custom.Item1 = (s.u.Custom._0 == null ? null : global::AWIroh.CustomAddr.Take(ref s.u.Custom._0));
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_endpoint_LocalTransportAddr ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_endpoint_LocalTransportAddr { tag = (IrohSys.iroh_endpoint_LocalTransportAddr_Tag)Tag };
        switch (Tag)
        {
            case Kind.Ip:
                s.u.Ip._0 = IrohSys.ToSys_awiroh_Option_std_net_IpAddr(Ip.Item1, a);
                break;
            case Kind.Relay:
                s.u.Relay._0 = a.Keep(Relay.Item1).Ptr;
                break;
            case Kind.Custom:
                s.u.Custom._0 = (Custom.Item1 == null ? null : a.Keep(Custom.Item1).Ptr);
                break;
        }
        return s;
    }
}

/// <summary>
/// The remote address for an incoming connection.
/// </summary>
/// <remarks>
/// <para>
/// When the incoming connection is a direct connection, this is a SocketAddr. When it is a relay connection, we know both the relay URL and the endpoint ID.
/// </para>
/// </remarks>
public unsafe partial struct IncomingAddr
{
    public enum Kind : uint
    {
        /// <summary>
        /// A direct connection from an IP address.
        /// </summary>
        Ip = IrohSys.iroh_endpoint_IncomingAddr_Tag.Ip,
        /// <summary>
        /// A connection via a relay.
        /// </summary>
        Relay = IrohSys.iroh_endpoint_IncomingAddr_Tag.Relay,
        /// <summary>
        /// A connection via a custom transport.
        /// </summary>
        Custom = IrohSys.iroh_endpoint_IncomingAddr_Tag.Custom,
    }

    public struct IpBody
    {
        public global::System.Net.IPEndPoint Item1;
    }

    public struct RelayBody
    {
        /// <summary>
        /// The URL of the relay.
        /// </summary>
        public global::AWIroh.RelayUrl Url;

        /// <summary>
        /// The endpoint ID of the remote peer.
        /// </summary>
        public global::AWIroh.PublicKey EndpointId;
    }

    public struct CustomBody
    {
        public global::AWIroh.CustomAddr Item1;
    }

    public Kind Tag;

    /// <summary>
    /// A direct connection from an IP address.
    /// </summary>
    public IpBody Ip;

    /// <summary>
    /// A connection via a relay.
    /// </summary>
    public RelayBody Relay;

    /// <summary>
    /// A connection via a custom transport.
    /// </summary>
    public CustomBody Custom;

    internal static global::AWIroh.Endpoint.IncomingAddr Take(ref IrohSys.iroh_endpoint_IncomingAddr s)
    {
        var r = new global::AWIroh.Endpoint.IncomingAddr { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_endpoint_IncomingAddr_Tag.Ip:
                r.Ip.Item1 = IrohSys.ToIPEndPoint(s.u.Ip._0);
                break;
            case IrohSys.iroh_endpoint_IncomingAddr_Tag.Relay:
                r.Relay.Url = global::AWIroh.RelayUrl.Take(ref s.u.Relay.url);
                r.Relay.EndpointId = new global::AWIroh.PublicKey(s.u.Relay.endpoint_id);
                break;
            case IrohSys.iroh_endpoint_IncomingAddr_Tag.Custom:
                r.Custom.Item1 = global::AWIroh.CustomAddr.Take(ref s.u.Custom._0);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_endpoint_IncomingAddr ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_endpoint_IncomingAddr { tag = (IrohSys.iroh_endpoint_IncomingAddr_Tag)Tag };
        switch (Tag)
        {
            case Kind.Ip:
                s.u.Ip._0 = IrohSys.FromIPEndPoint(Ip.Item1);
                break;
            case Kind.Relay:
                s.u.Relay.url = a.Keep(Relay.Url).Ptr;
                s.u.Relay.endpoint_id = Relay.EndpointId.inner;
                break;
            case Kind.Custom:
                s.u.Custom._0 = a.Keep(Custom.Item1).Ptr;
                break;
        }
        return s;
    }

    public static unsafe global::AWIroh.Endpoint.IncomingAddr From(global::AWIroh.Endpoint.IncomingAddr @value)
    {
        using var __a = new IrohSys.Arena();
        var __a_value = @value.ToSys(__a);
        var __r = IrohSys.iroh_endpoint_IncomingAddr_from_0(&__a_value);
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
}

/// <summary>
/// Outcome of <c>EndpointHooks.AfterHandshake</c>
/// </summary>
public unsafe partial struct AfterHandshakeOutcome
{
    public enum Kind : uint
    {
        /// <summary>
        /// Accept the connection.
        /// </summary>
        Accept = IrohSys.iroh_endpoint_AfterHandshakeOutcome_Tag.Accept,
        /// <summary>
        /// Reject and close the connection.
        /// </summary>
        /// <remarks>
        /// <para>
        /// See <c>Connection::close</c> for details on <c>error_code</c> and <c>reason</c>.
        /// </para>
        /// </remarks>
        Reject = IrohSys.iroh_endpoint_AfterHandshakeOutcome_Tag.Reject,
    }

    public struct RejectBody
    {
        /// <summary>
        /// Error code to send with the connection close frame.
        /// </summary>
        public global::AWIroh.Endpoint.VarInt ErrorCode;

        /// <summary>
        /// Close reason to send with the connection close frame.
        /// </summary>
        public byte[] Reason;
    }

    public Kind Tag;

    /// <summary>
    /// Reject and close the connection.
    /// </summary>
    /// <remarks>
    /// <para>
    /// See <c>Connection::close</c> for details on <c>error_code</c> and <c>reason</c>.
    /// </para>
    /// </remarks>
    public RejectBody Reject;

    internal static global::AWIroh.Endpoint.AfterHandshakeOutcome Take(ref IrohSys.iroh_endpoint_AfterHandshakeOutcome s)
    {
        var r = new global::AWIroh.Endpoint.AfterHandshakeOutcome { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_endpoint_AfterHandshakeOutcome_Tag.Reject:
                r.Reject.ErrorCode = new global::AWIroh.Endpoint.VarInt(s.u.Reject.error_code);
                r.Reject.Reason = IrohSys.Take_awiroh_Vec_byte(ref s.u.Reject.reason);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_endpoint_AfterHandshakeOutcome ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_endpoint_AfterHandshakeOutcome { tag = (IrohSys.iroh_endpoint_AfterHandshakeOutcome_Tag)Tag };
        switch (Tag)
        {
            case Kind.Reject:
                s.u.Reject.error_code = Reject.ErrorCode.inner;
                s.u.Reject.reason = IrohSys.ToSys_awiroh_Vec_byte(Reject.Reason, a);
                break;
        }
        return s;
    }

    /// <summary>
    /// Returns <see cref="AWIroh.Endpoint.Accept"/>.
    /// </summary>
    public static unsafe global::AWIroh.Endpoint.AfterHandshakeOutcome AcceptMethod()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_AfterHandshakeOutcome_accept();
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.Endpoint.AfterHandshakeOutcome.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_endpoint_AfterHandshakeOutcome(&__r);
        }
    }

    /// <summary>
    /// Returns <c>Reject</c>.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.AfterHandshakeOutcome RejectMethod(global::AWIroh.Endpoint.VarInt @error_code, global::System.ReadOnlySpan<byte> @reason)
    {
        using var __a = new IrohSys.Arena();
        var __self = ToSys(__a);
        fixed (byte* __a_reason = @reason)
        {
            var __r = IrohSys.iroh_endpoint_AfterHandshakeOutcome_reject(&__self, @error_code.inner, __a_reason, (nuint)@reason.Length);
            IrohSys.CheckPanic();
            try
            {
                return global::AWIroh.Endpoint.AfterHandshakeOutcome.Take(ref __r);
            }
            finally
            {
                IrohSys.awiroh_drop_iroh_endpoint_AfterHandshakeOutcome(&__r);
            }
        }
    }
}

/// <summary>
/// Returned from <c>OutgoingZeroRttConnection.HandshakeCompleted</c>.
/// </summary>
public unsafe partial struct ZeroRttStatus
{
    public enum Kind : uint
    {
        /// <summary>
        /// If the 0-RTT data was accepted, you can continue to use any streams that were created before the handshake was completed.
        /// </summary>
        Accepted = IrohSys.iroh_endpoint_ZeroRttStatus_Tag.Accepted,
        /// <summary>
        /// If the 0-RTT data was rejected, any streams that were created before the handshake was completed will error and any data that was previously sent on those streams will need to be resent.
        /// </summary>
        Rejected = IrohSys.iroh_endpoint_ZeroRttStatus_Tag.Rejected,
    }

    public struct AcceptedBody
    {
        public global::AWIroh.Endpoint.Connection Item1;
    }

    public struct RejectedBody
    {
        public global::AWIroh.Endpoint.Connection Item1;
    }

    public Kind Tag;

    /// <summary>
    /// If the 0-RTT data was accepted, you can continue to use any streams that were created before the handshake was completed.
    /// </summary>
    public AcceptedBody Accepted;

    /// <summary>
    /// If the 0-RTT data was rejected, any streams that were created before the handshake was completed will error and any data that was previously sent on those streams will need to be resent.
    /// </summary>
    public RejectedBody Rejected;

    internal static global::AWIroh.Endpoint.ZeroRttStatus Take(ref IrohSys.iroh_endpoint_ZeroRttStatus s)
    {
        var r = new global::AWIroh.Endpoint.ZeroRttStatus { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_endpoint_ZeroRttStatus_Tag.Accepted:
                r.Accepted.Item1 = global::AWIroh.Endpoint.Connection.Take(ref s.u.Accepted._0);
                break;
            case IrohSys.iroh_endpoint_ZeroRttStatus_Tag.Rejected:
                r.Rejected.Item1 = global::AWIroh.Endpoint.Connection.Take(ref s.u.Rejected._0);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_endpoint_ZeroRttStatus ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_endpoint_ZeroRttStatus { tag = (IrohSys.iroh_endpoint_ZeroRttStatus_Tag)Tag };
        switch (Tag)
        {
            case Kind.Accepted:
                s.u.Accepted._0 = a.Keep(Accepted.Item1).Ptr;
                break;
            case Kind.Rejected:
                s.u.Rejected._0 = a.Keep(Rejected.Item1).Ptr;
                break;
        }
        return s;
    }
}

/// <summary>
/// Reasons why a connection might be lost
/// </summary>
public unsafe partial struct ConnectionError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        /// <summary>
        /// The peer doesn't implement any supported version
        /// </summary>
        VersionMismatch = IrohSys.iroh_endpoint_ConnectionError_Tag.VersionMismatch,
        /// <summary>
        /// The peer violated the QUIC specification as understood by this implementation
        /// </summary>
        TransportError = IrohSys.iroh_endpoint_ConnectionError_Tag.TransportError,
        /// <summary>
        /// The peer's QUIC stack aborted the connection automatically
        /// </summary>
        ConnectionClosed = IrohSys.iroh_endpoint_ConnectionError_Tag.ConnectionClosed,
        /// <summary>
        /// The peer closed the connection
        /// </summary>
        ApplicationClosed = IrohSys.iroh_endpoint_ConnectionError_Tag.ApplicationClosed,
        /// <summary>
        /// The peer is unable to continue processing this connection, usually due to having restarted
        /// </summary>
        Reset = IrohSys.iroh_endpoint_ConnectionError_Tag.Reset,
        /// <summary>
        /// Communication with the peer has lapsed for longer than the negotiated idle timeout
        /// </summary>
        /// <remarks>
        /// <para>
        /// If neither side is sending keep-alives, a connection will time out after a long enough idle period even if the peer is still reachable. See also <c>TransportConfig.MaxIdleTimeout</c> and <c>TransportConfig.KeepAliveInterval</c>.
        /// </para>
        /// </remarks>
        TimedOut = IrohSys.iroh_endpoint_ConnectionError_Tag.TimedOut,
        /// <summary>
        /// The local application closed the connection
        /// </summary>
        LocallyClosed = IrohSys.iroh_endpoint_ConnectionError_Tag.LocallyClosed,
        /// <summary>
        /// The connection could not be created because not enough of the CID space is available
        /// </summary>
        /// <remarks>
        /// <para>
        /// Try using longer connection IDs.
        /// </para>
        /// </remarks>
        CidsExhausted = IrohSys.iroh_endpoint_ConnectionError_Tag.CidsExhausted,
    }

    public struct TransportErrorBody
    {
        public global::AWIroh.Endpoint.TransportError Item1;
    }

    public struct ConnectionClosedBody
    {
        public global::AWIroh.Endpoint.ConnectionClose Item1;
    }

    public struct ApplicationClosedBody
    {
        public global::AWIroh.Endpoint.ApplicationClose Item1;
    }

    public Kind Tag;

    /// <summary>
    /// The peer violated the QUIC specification as understood by this implementation
    /// </summary>
    public TransportErrorBody TransportError;

    /// <summary>
    /// The peer's QUIC stack aborted the connection automatically
    /// </summary>
    public ConnectionClosedBody ConnectionClosed;

    /// <summary>
    /// The peer closed the connection
    /// </summary>
    public ApplicationClosedBody ApplicationClosed;

    internal static global::AWIroh.Endpoint.ConnectionError Take(ref IrohSys.iroh_endpoint_ConnectionError s)
    {
        var r = new global::AWIroh.Endpoint.ConnectionError { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_endpoint_ConnectionError_Tag.TransportError:
                r.TransportError.Item1 = global::AWIroh.Endpoint.TransportError.Take(ref s.u.TransportError._0);
                break;
            case IrohSys.iroh_endpoint_ConnectionError_Tag.ConnectionClosed:
                r.ConnectionClosed.Item1 = global::AWIroh.Endpoint.ConnectionClose.Take(ref s.u.ConnectionClosed._0);
                break;
            case IrohSys.iroh_endpoint_ConnectionError_Tag.ApplicationClosed:
                r.ApplicationClosed.Item1 = global::AWIroh.Endpoint.ApplicationClose.Take(ref s.u.ApplicationClosed._0);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_endpoint_ConnectionError ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_endpoint_ConnectionError { tag = (IrohSys.iroh_endpoint_ConnectionError_Tag)Tag };
        switch (Tag)
        {
            case Kind.TransportError:
                s.u.TransportError._0 = TransportError.Item1.ToSys(a);
                break;
            case Kind.ConnectionClosed:
                s.u.ConnectionClosed._0 = ConnectionClosed.Item1.ToSys(a);
                break;
            case Kind.ApplicationClosed:
                s.u.ApplicationClosed._0 = ApplicationClosed.Item1.ToSys(a);
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.VersionMismatch:
                return $"peer doesn't implement any supported version";
            case Kind.TransportError:
                return TransportError.Item1.ToString()!;
            case Kind.ConnectionClosed:
                return $"aborted by peer: {ConnectionClosed.Item1}";
            case Kind.ApplicationClosed:
                return $"closed by peer: {ApplicationClosed.Item1}";
            case Kind.Reset:
                return $"reset by peer";
            case Kind.TimedOut:
                return $"timed out";
            case Kind.LocallyClosed:
                return $"closed";
            case Kind.CidsExhausted:
                return $"CIDs exhausted";
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        return null;
    }
}

public unsafe partial struct FrameType
{
    public enum Kind : uint
    {
        Padding = IrohSys.iroh_endpoint_FrameType_Tag.Padding,
        Ping = IrohSys.iroh_endpoint_FrameType_Tag.Ping,
        Ack = IrohSys.iroh_endpoint_FrameType_Tag.Ack,
        AckEcn = IrohSys.iroh_endpoint_FrameType_Tag.AckEcn,
        ResetStream = IrohSys.iroh_endpoint_FrameType_Tag.ResetStream,
        StopSending = IrohSys.iroh_endpoint_FrameType_Tag.StopSending,
        Crypto = IrohSys.iroh_endpoint_FrameType_Tag.Crypto,
        NewToken = IrohSys.iroh_endpoint_FrameType_Tag.NewToken,
        Stream = IrohSys.iroh_endpoint_FrameType_Tag.Stream,
        MaxData = IrohSys.iroh_endpoint_FrameType_Tag.MaxData,
        MaxStreamData = IrohSys.iroh_endpoint_FrameType_Tag.MaxStreamData,
        MaxStreamsBidi = IrohSys.iroh_endpoint_FrameType_Tag.MaxStreamsBidi,
        MaxStreamsUni = IrohSys.iroh_endpoint_FrameType_Tag.MaxStreamsUni,
        DataBlocked = IrohSys.iroh_endpoint_FrameType_Tag.DataBlocked,
        StreamDataBlocked = IrohSys.iroh_endpoint_FrameType_Tag.StreamDataBlocked,
        StreamsBlockedBidi = IrohSys.iroh_endpoint_FrameType_Tag.StreamsBlockedBidi,
        StreamsBlockedUni = IrohSys.iroh_endpoint_FrameType_Tag.StreamsBlockedUni,
        NewConnectionId = IrohSys.iroh_endpoint_FrameType_Tag.NewConnectionId,
        RetireConnectionId = IrohSys.iroh_endpoint_FrameType_Tag.RetireConnectionId,
        PathChallenge = IrohSys.iroh_endpoint_FrameType_Tag.PathChallenge,
        PathResponse = IrohSys.iroh_endpoint_FrameType_Tag.PathResponse,
        ConnectionClose = IrohSys.iroh_endpoint_FrameType_Tag.ConnectionClose,
        ApplicationClose = IrohSys.iroh_endpoint_FrameType_Tag.ApplicationClose,
        HandshakeDone = IrohSys.iroh_endpoint_FrameType_Tag.HandshakeDone,
        AckFrequency = IrohSys.iroh_endpoint_FrameType_Tag.AckFrequency,
        ImmediateAck = IrohSys.iroh_endpoint_FrameType_Tag.ImmediateAck,
        Datagram = IrohSys.iroh_endpoint_FrameType_Tag.Datagram,
        ObservedIpv4Addr = IrohSys.iroh_endpoint_FrameType_Tag.ObservedIpv4Addr,
        ObservedIpv6Addr = IrohSys.iroh_endpoint_FrameType_Tag.ObservedIpv6Addr,
        PathAck = IrohSys.iroh_endpoint_FrameType_Tag.PathAck,
        PathAckEcn = IrohSys.iroh_endpoint_FrameType_Tag.PathAckEcn,
        PathAbandon = IrohSys.iroh_endpoint_FrameType_Tag.PathAbandon,
        PathStatusBackup = IrohSys.iroh_endpoint_FrameType_Tag.PathStatusBackup,
        PathStatusAvailable = IrohSys.iroh_endpoint_FrameType_Tag.PathStatusAvailable,
        PathNewConnectionId = IrohSys.iroh_endpoint_FrameType_Tag.PathNewConnectionId,
        PathRetireConnectionId = IrohSys.iroh_endpoint_FrameType_Tag.PathRetireConnectionId,
        MaxPathId = IrohSys.iroh_endpoint_FrameType_Tag.MaxPathId,
        PathsBlocked = IrohSys.iroh_endpoint_FrameType_Tag.PathsBlocked,
        PathCidsBlocked = IrohSys.iroh_endpoint_FrameType_Tag.PathCidsBlocked,
        AddIpv4Address = IrohSys.iroh_endpoint_FrameType_Tag.AddIpv4Address,
        AddIpv6Address = IrohSys.iroh_endpoint_FrameType_Tag.AddIpv6Address,
        ReachOutAtIpv4 = IrohSys.iroh_endpoint_FrameType_Tag.ReachOutAtIpv4,
        ReachOutAtIpv6 = IrohSys.iroh_endpoint_FrameType_Tag.ReachOutAtIpv6,
        RemoveAddress = IrohSys.iroh_endpoint_FrameType_Tag.RemoveAddress,
    }

    public unsafe struct StreamBody
    {
        internal IrohSys.iroh_endpoint_FrameType_Stream_Body inner;

        internal StreamBody(IrohSys.iroh_endpoint_FrameType_Stream_Body inner)
        {
            this.inner = inner;
        }

        public global::AWIroh.Endpoint.StreamInfo Item1
        {
            readonly get { return new global::AWIroh.Endpoint.StreamInfo(inner._0); }
            set { inner._0 = value.inner; }
        }
    }

    public unsafe struct DatagramBody
    {
        internal IrohSys.iroh_endpoint_FrameType_Datagram_Body inner;

        internal DatagramBody(IrohSys.iroh_endpoint_FrameType_Datagram_Body inner)
        {
            this.inner = inner;
        }

        public global::AWIroh.Endpoint.DatagramInfo Item1
        {
            readonly get { return new global::AWIroh.Endpoint.DatagramInfo(inner._0); }
            set { inner._0 = value.inner; }
        }
    }

    internal IrohSys.iroh_endpoint_FrameType inner;

    internal FrameType(IrohSys.iroh_endpoint_FrameType inner)
    {
        this.inner = inner;
    }

    public Kind Tag
    {
        readonly get { return (Kind)inner.tag; }
        set { inner.tag = (IrohSys.iroh_endpoint_FrameType_Tag)value; }
    }

    public StreamBody Stream
    {
        readonly get { return new StreamBody(inner.u.Stream); }
        set { inner.u.Stream = value.inner; }
    }

    public DatagramBody Datagram
    {
        readonly get { return new DatagramBody(inner.u.Datagram); }
        set { inner.u.Datagram = value.inner; }
    }
}

/// <summary>
/// The type used to refer to <see cref="AWIroh.Endpoint.FrameType"/>s in closing and transport errors.
/// </summary>
public unsafe partial struct MaybeFrame
{
    public enum Kind : uint
    {
        /// <summary>
        /// Not attributed to any particular <see cref="AWIroh.Endpoint.FrameType"/>.
        /// </summary>
        None = IrohSys.iroh_endpoint_MaybeFrame_Tag.None,
        /// <summary>
        /// Attributed to some frame type this implementation does not recognize.
        /// </summary>
        Unknown = IrohSys.iroh_endpoint_MaybeFrame_Tag.Unknown,
        /// <summary>
        /// Attributed to a specific <see cref="AWIroh.Endpoint.FrameType"/>, never <c>FrameType.Padding</c>.
        /// </summary>
        Known = IrohSys.iroh_endpoint_MaybeFrame_Tag.Known,
    }

    public unsafe struct UnknownBody
    {
        internal IrohSys.iroh_endpoint_MaybeFrame_Unknown_Body inner;

        internal UnknownBody(IrohSys.iroh_endpoint_MaybeFrame_Unknown_Body inner)
        {
            this.inner = inner;
        }

        public ulong Item1
        {
            readonly get { return inner._0; }
            set { inner._0 = value; }
        }
    }

    public unsafe struct KnownBody
    {
        internal IrohSys.iroh_endpoint_MaybeFrame_Known_Body inner;

        internal KnownBody(IrohSys.iroh_endpoint_MaybeFrame_Known_Body inner)
        {
            this.inner = inner;
        }

        public global::AWIroh.Endpoint.FrameType Item1
        {
            readonly get { return new global::AWIroh.Endpoint.FrameType(inner._0); }
            set { inner._0 = value.inner; }
        }
    }

    internal IrohSys.iroh_endpoint_MaybeFrame inner;

    internal MaybeFrame(IrohSys.iroh_endpoint_MaybeFrame inner)
    {
        this.inner = inner;
    }

    public Kind Tag
    {
        readonly get { return (Kind)inner.tag; }
        set { inner.tag = (IrohSys.iroh_endpoint_MaybeFrame_Tag)value; }
    }

    /// <summary>
    /// Attributed to some frame type this implementation does not recognize.
    /// </summary>
    public UnknownBody Unknown
    {
        readonly get { return new UnknownBody(inner.u.Unknown); }
        set { inner.u.Unknown = value.inner; }
    }

    /// <summary>
    /// Attributed to a specific <see cref="AWIroh.Endpoint.FrameType"/>, never <c>FrameType.Padding</c>.
    /// </summary>
    public KnownBody Known
    {
        readonly get { return new KnownBody(inner.u.Known); }
        set { inner.u.Known = value.inner; }
    }
}

/// <summary>
/// Errors that arise from reading from a stream.
/// </summary>
public unsafe partial struct ReadError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        /// <summary>
        /// The peer abandoned transmitting data on this stream
        /// </summary>
        /// <remarks>
        /// <para>
        /// Carries an application-defined error code.
        /// </para>
        /// </remarks>
        Reset = IrohSys.iroh_endpoint_ReadError_Tag.Reset,
        /// <summary>
        /// The connection was lost
        /// </summary>
        ConnectionLost = IrohSys.iroh_endpoint_ReadError_Tag.ConnectionLost,
        /// <summary>
        /// The stream has already been stopped, finished, or reset
        /// </summary>
        ClosedStream = IrohSys.iroh_endpoint_ReadError_Tag.ClosedStream,
        /// <summary>
        /// This was a 0-RTT stream and the server rejected it
        /// </summary>
        /// <remarks>
        /// <para>
        /// Can only occur on clients for 0-RTT streams, which can be opened using <c>Connecting::into_0rtt()</c>.
        /// </para>
        /// </remarks>
        ZeroRttRejected = IrohSys.iroh_endpoint_ReadError_Tag.ZeroRttRejected,
    }

    public struct ResetBody
    {
        public global::AWIroh.Endpoint.VarInt Item1;
    }

    public struct ConnectionLostBody
    {
        public global::AWIroh.Endpoint.ConnectionError Item1;
    }

    public Kind Tag;

    /// <summary>
    /// The peer abandoned transmitting data on this stream
    /// </summary>
    /// <remarks>
    /// <para>
    /// Carries an application-defined error code.
    /// </para>
    /// </remarks>
    public ResetBody Reset;

    /// <summary>
    /// The connection was lost
    /// </summary>
    public ConnectionLostBody ConnectionLost;

    internal static global::AWIroh.Endpoint.ReadError Take(ref IrohSys.iroh_endpoint_ReadError s)
    {
        var r = new global::AWIroh.Endpoint.ReadError { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_endpoint_ReadError_Tag.Reset:
                r.Reset.Item1 = new global::AWIroh.Endpoint.VarInt(s.u.Reset._0);
                break;
            case IrohSys.iroh_endpoint_ReadError_Tag.ConnectionLost:
                r.ConnectionLost.Item1 = global::AWIroh.Endpoint.ConnectionError.Take(ref s.u.ConnectionLost._0);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_endpoint_ReadError ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_endpoint_ReadError { tag = (IrohSys.iroh_endpoint_ReadError_Tag)Tag };
        switch (Tag)
        {
            case Kind.Reset:
                s.u.Reset._0 = Reset.Item1.inner;
                break;
            case Kind.ConnectionLost:
                s.u.ConnectionLost._0 = ConnectionLost.Item1.ToSys(a);
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.Reset:
                return $"stream reset by peer: error {Reset.Item1}";
            case Kind.ConnectionLost:
                return $"connection lost";
            case Kind.ClosedStream:
                return $"closed stream";
            case Kind.ZeroRttRejected:
                return $"0-RTT rejected";
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        switch (Tag)
        {
            case Kind.ConnectionLost:
                return global::AWIroh.IrohException.From(ConnectionLost.Item1);
        }
        return null;
    }
}

/// <summary>
/// Errors that arise from reading from a stream.
/// </summary>
public unsafe partial struct ReadExactError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        /// <summary>
        /// The stream finished before all bytes were read
        /// </summary>
        FinishedEarly = IrohSys.iroh_endpoint_ReadExactError_Tag.FinishedEarly,
        /// <summary>
        /// A read error occurred
        /// </summary>
        ReadError = IrohSys.iroh_endpoint_ReadExactError_Tag.ReadError,
    }

    public struct FinishedEarlyBody
    {
        public nuint Item1;
    }

    public struct ReadErrorBody
    {
        public global::AWIroh.Endpoint.ReadError Item1;
    }

    public Kind Tag;

    /// <summary>
    /// The stream finished before all bytes were read
    /// </summary>
    public FinishedEarlyBody FinishedEarly;

    /// <summary>
    /// A read error occurred
    /// </summary>
    public ReadErrorBody ReadError;

    internal static global::AWIroh.Endpoint.ReadExactError Take(ref IrohSys.iroh_endpoint_ReadExactError s)
    {
        var r = new global::AWIroh.Endpoint.ReadExactError { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_endpoint_ReadExactError_Tag.FinishedEarly:
                r.FinishedEarly.Item1 = s.u.FinishedEarly._0;
                break;
            case IrohSys.iroh_endpoint_ReadExactError_Tag.ReadError:
                r.ReadError.Item1 = global::AWIroh.Endpoint.ReadError.Take(ref s.u.ReadError._0);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_endpoint_ReadExactError ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_endpoint_ReadExactError { tag = (IrohSys.iroh_endpoint_ReadExactError_Tag)Tag };
        switch (Tag)
        {
            case Kind.FinishedEarly:
                s.u.FinishedEarly._0 = FinishedEarly.Item1;
                break;
            case Kind.ReadError:
                s.u.ReadError._0 = ReadError.Item1.ToSys(a);
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.FinishedEarly:
                return $"stream finished early ({FinishedEarly.Item1} bytes read)";
            case Kind.ReadError:
                return ReadError.Item1.ToString()!;
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        switch (Tag)
        {
            case Kind.ReadError:
                return global::AWIroh.IrohException.From(ReadError.Item1);
        }
        return null;
    }
}

/// <summary>
/// Errors from <c>RecvStream.ReadToEnd</c>
/// </summary>
public unsafe partial struct ReadToEndError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        /// <summary>
        /// An error occurred during reading
        /// </summary>
        Read = IrohSys.iroh_endpoint_ReadToEndError_Tag.Read,
        /// <summary>
        /// The stream is larger than the user-supplied limit
        /// </summary>
        TooLong = IrohSys.iroh_endpoint_ReadToEndError_Tag.TooLong,
    }

    public struct ReadBody
    {
        public global::AWIroh.Endpoint.ReadError Item1;
    }

    public Kind Tag;

    /// <summary>
    /// An error occurred during reading
    /// </summary>
    public ReadBody Read;

    internal static global::AWIroh.Endpoint.ReadToEndError Take(ref IrohSys.iroh_endpoint_ReadToEndError s)
    {
        var r = new global::AWIroh.Endpoint.ReadToEndError { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_endpoint_ReadToEndError_Tag.Read:
                r.Read.Item1 = global::AWIroh.Endpoint.ReadError.Take(ref s.u.Read._0);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_endpoint_ReadToEndError ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_endpoint_ReadToEndError { tag = (IrohSys.iroh_endpoint_ReadToEndError_Tag)Tag };
        switch (Tag)
        {
            case Kind.Read:
                s.u.Read._0 = Read.Item1.ToSys(a);
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.Read:
                return $"read error: {Read.Item1}";
            case Kind.TooLong:
                return $"stream too long";
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        switch (Tag)
        {
            case Kind.Read:
                return global::AWIroh.IrohException.From(Read.Item1);
        }
        return null;
    }
}

/// <summary>
/// Errors that arise while waiting for a stream to be reset
/// </summary>
public unsafe partial struct ResetError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        /// <summary>
        /// The connection was lost
        /// </summary>
        ConnectionLost = IrohSys.iroh_endpoint_ResetError_Tag.ConnectionLost,
        /// <summary>
        /// This was a 0-RTT stream and the server rejected it
        /// </summary>
        /// <remarks>
        /// <para>
        /// Can only occur on clients for 0-RTT streams, which can be opened using <c>Connecting::into_0rtt()</c>.
        /// </para>
        /// </remarks>
        ZeroRttRejected = IrohSys.iroh_endpoint_ResetError_Tag.ZeroRttRejected,
    }

    public struct ConnectionLostBody
    {
        public global::AWIroh.Endpoint.ConnectionError Item1;
    }

    public Kind Tag;

    /// <summary>
    /// The connection was lost
    /// </summary>
    public ConnectionLostBody ConnectionLost;

    internal static global::AWIroh.Endpoint.ResetError Take(ref IrohSys.iroh_endpoint_ResetError s)
    {
        var r = new global::AWIroh.Endpoint.ResetError { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_endpoint_ResetError_Tag.ConnectionLost:
                r.ConnectionLost.Item1 = global::AWIroh.Endpoint.ConnectionError.Take(ref s.u.ConnectionLost._0);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_endpoint_ResetError ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_endpoint_ResetError { tag = (IrohSys.iroh_endpoint_ResetError_Tag)Tag };
        switch (Tag)
        {
            case Kind.ConnectionLost:
                s.u.ConnectionLost._0 = ConnectionLost.Item1.ToSys(a);
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.ConnectionLost:
                return $"connection lost";
            case Kind.ZeroRttRejected:
                return $"0-RTT rejected";
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        switch (Tag)
        {
            case Kind.ConnectionLost:
                return global::AWIroh.IrohException.From(ConnectionLost.Item1);
        }
        return null;
    }
}

/// <summary>
/// Errors that can arise when sending a datagram
/// </summary>
public unsafe partial struct SendDatagramError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        /// <summary>
        /// The peer does not support receiving datagram frames
        /// </summary>
        UnsupportedByPeer = IrohSys.iroh_endpoint_SendDatagramError_Tag.UnsupportedByPeer,
        /// <summary>
        /// Datagram support is disabled locally
        /// </summary>
        Disabled = IrohSys.iroh_endpoint_SendDatagramError_Tag.Disabled,
        /// <summary>
        /// The datagram is larger than the connection can currently accommodate
        /// </summary>
        /// <remarks>
        /// <para>
        /// Indicates that the path MTU minus overhead or the limit advertised by the peer has been exceeded.
        /// </para>
        /// </remarks>
        TooLarge = IrohSys.iroh_endpoint_SendDatagramError_Tag.TooLarge,
        /// <summary>
        /// The connection was lost
        /// </summary>
        ConnectionLost = IrohSys.iroh_endpoint_SendDatagramError_Tag.ConnectionLost,
    }

    public struct ConnectionLostBody
    {
        public global::AWIroh.Endpoint.ConnectionError Item1;
    }

    public Kind Tag;

    /// <summary>
    /// The connection was lost
    /// </summary>
    public ConnectionLostBody ConnectionLost;

    internal static global::AWIroh.Endpoint.SendDatagramError Take(ref IrohSys.iroh_endpoint_SendDatagramError s)
    {
        var r = new global::AWIroh.Endpoint.SendDatagramError { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_endpoint_SendDatagramError_Tag.ConnectionLost:
                r.ConnectionLost.Item1 = global::AWIroh.Endpoint.ConnectionError.Take(ref s.u.ConnectionLost._0);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_endpoint_SendDatagramError ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_endpoint_SendDatagramError { tag = (IrohSys.iroh_endpoint_SendDatagramError_Tag)Tag };
        switch (Tag)
        {
            case Kind.ConnectionLost:
                s.u.ConnectionLost._0 = ConnectionLost.Item1.ToSys(a);
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.UnsupportedByPeer:
                return $"datagrams not supported by peer";
            case Kind.Disabled:
                return $"datagram support disabled";
            case Kind.TooLarge:
                return $"datagram too large";
            case Kind.ConnectionLost:
                return $"connection lost";
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        switch (Tag)
        {
            case Kind.ConnectionLost:
                return global::AWIroh.IrohException.From(ConnectionLost.Item1);
        }
        return null;
    }
}

/// <summary>
/// Errors that arise while monitoring for a send stream stop from the peer
/// </summary>
public unsafe partial struct StoppedError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        /// <summary>
        /// The connection was lost
        /// </summary>
        ConnectionLost = IrohSys.iroh_endpoint_StoppedError_Tag.ConnectionLost,
        /// <summary>
        /// This was a 0-RTT stream and the server rejected it
        /// </summary>
        /// <remarks>
        /// <para>
        /// Can only occur on clients for 0-RTT streams, which can be opened using <c>Connecting::into_0rtt()</c>.
        /// </para>
        /// </remarks>
        ZeroRttRejected = IrohSys.iroh_endpoint_StoppedError_Tag.ZeroRttRejected,
    }

    public struct ConnectionLostBody
    {
        public global::AWIroh.Endpoint.ConnectionError Item1;
    }

    public Kind Tag;

    /// <summary>
    /// The connection was lost
    /// </summary>
    public ConnectionLostBody ConnectionLost;

    internal static global::AWIroh.Endpoint.StoppedError Take(ref IrohSys.iroh_endpoint_StoppedError s)
    {
        var r = new global::AWIroh.Endpoint.StoppedError { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_endpoint_StoppedError_Tag.ConnectionLost:
                r.ConnectionLost.Item1 = global::AWIroh.Endpoint.ConnectionError.Take(ref s.u.ConnectionLost._0);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_endpoint_StoppedError ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_endpoint_StoppedError { tag = (IrohSys.iroh_endpoint_StoppedError_Tag)Tag };
        switch (Tag)
        {
            case Kind.ConnectionLost:
                s.u.ConnectionLost._0 = ConnectionLost.Item1.ToSys(a);
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.ConnectionLost:
                return $"connection lost";
            case Kind.ZeroRttRejected:
                return $"0-RTT rejected";
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        switch (Tag)
        {
            case Kind.ConnectionLost:
                return global::AWIroh.IrohException.From(ConnectionLost.Item1);
        }
        return null;
    }
}

/// <summary>
/// Errors that arise from writing to a stream
/// </summary>
public unsafe partial struct WriteError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        /// <summary>
        /// The peer is no longer accepting data on this stream
        /// </summary>
        /// <remarks>
        /// <para>
        /// Carries an application-defined error code.
        /// </para>
        /// </remarks>
        Stopped = IrohSys.iroh_endpoint_WriteError_Tag.Stopped,
        /// <summary>
        /// The connection was lost
        /// </summary>
        ConnectionLost = IrohSys.iroh_endpoint_WriteError_Tag.ConnectionLost,
        /// <summary>
        /// The stream has already been finished or reset
        /// </summary>
        ClosedStream = IrohSys.iroh_endpoint_WriteError_Tag.ClosedStream,
        /// <summary>
        /// This was a 0-RTT stream and the server rejected it
        /// </summary>
        /// <remarks>
        /// <para>
        /// Can only occur on clients for 0-RTT streams, which can be opened using <c>Connecting::into_0rtt()</c>.
        /// </para>
        /// </remarks>
        ZeroRttRejected = IrohSys.iroh_endpoint_WriteError_Tag.ZeroRttRejected,
    }

    public struct StoppedBody
    {
        public global::AWIroh.Endpoint.VarInt Item1;
    }

    public struct ConnectionLostBody
    {
        public global::AWIroh.Endpoint.ConnectionError Item1;
    }

    public Kind Tag;

    /// <summary>
    /// The peer is no longer accepting data on this stream
    /// </summary>
    /// <remarks>
    /// <para>
    /// Carries an application-defined error code.
    /// </para>
    /// </remarks>
    public StoppedBody Stopped;

    /// <summary>
    /// The connection was lost
    /// </summary>
    public ConnectionLostBody ConnectionLost;

    internal static global::AWIroh.Endpoint.WriteError Take(ref IrohSys.iroh_endpoint_WriteError s)
    {
        var r = new global::AWIroh.Endpoint.WriteError { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_endpoint_WriteError_Tag.Stopped:
                r.Stopped.Item1 = new global::AWIroh.Endpoint.VarInt(s.u.Stopped._0);
                break;
            case IrohSys.iroh_endpoint_WriteError_Tag.ConnectionLost:
                r.ConnectionLost.Item1 = global::AWIroh.Endpoint.ConnectionError.Take(ref s.u.ConnectionLost._0);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_endpoint_WriteError ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_endpoint_WriteError { tag = (IrohSys.iroh_endpoint_WriteError_Tag)Tag };
        switch (Tag)
        {
            case Kind.Stopped:
                s.u.Stopped._0 = Stopped.Item1.inner;
                break;
            case Kind.ConnectionLost:
                s.u.ConnectionLost._0 = ConnectionLost.Item1.ToSys(a);
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.Stopped:
                return $"sending stopped by peer: error {Stopped.Item1}";
            case Kind.ConnectionLost:
                return $"connection lost";
            case Kind.ClosedStream:
                return $"closed stream";
            case Kind.ZeroRttRejected:
                return $"0-RTT rejected";
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        switch (Tag)
        {
            case Kind.ConnectionLost:
                return global::AWIroh.IrohException.From(ConnectionLost.Item1);
        }
        return null;
    }

    public static unsafe global::AWIroh.Endpoint.WriteError From(global::AWIroh.Endpoint.ClosedStream @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_WriteError_from_1(@value.Release());
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.Endpoint.WriteError.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_endpoint_WriteError(&__r);
        }
    }
}

/// <summary>
/// Errors in the parameters being used to create a new connection
/// </summary>
/// <remarks>
/// <para>
/// These arise before any I/O has been performed.
/// </para>
/// </remarks>
public unsafe partial struct QuicConnectError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        /// <summary>
        /// The endpoint can no longer create new connections
        /// </summary>
        /// <remarks>
        /// <para>
        /// Indicates that a necessary component of the endpoint has been dropped or otherwise disabled.
        /// </para>
        /// </remarks>
        EndpointStopping = IrohSys.iroh_endpoint_QuicConnectError_Tag.EndpointStopping,
        /// <summary>
        /// The connection could not be created because not enough of the CID space is available
        /// </summary>
        /// <remarks>
        /// <para>
        /// Try using longer connection IDs
        /// </para>
        /// </remarks>
        CidsExhausted = IrohSys.iroh_endpoint_QuicConnectError_Tag.CidsExhausted,
        /// <summary>
        /// The given server name was malformed
        /// </summary>
        InvalidServerName = IrohSys.iroh_endpoint_QuicConnectError_Tag.InvalidServerName,
        /// <summary>
        /// The remote <c>SocketAddr</c> supplied was malformed
        /// </summary>
        /// <remarks>
        /// <para>
        /// Examples include attempting to connect to port 0, or using an inappropriate address family.
        /// </para>
        /// </remarks>
        InvalidRemoteAddress = IrohSys.iroh_endpoint_QuicConnectError_Tag.InvalidRemoteAddress,
        /// <summary>
        /// No default client configuration was set up
        /// </summary>
        /// <remarks>
        /// <para>
        /// Use <c>Endpoint::connect_with</c> to specify a client configuration.
        /// </para>
        /// </remarks>
        NoDefaultClientConfig = IrohSys.iroh_endpoint_QuicConnectError_Tag.NoDefaultClientConfig,
        /// <summary>
        /// The local endpoint does not support the QUIC version specified in the client configuration
        /// </summary>
        UnsupportedVersion = IrohSys.iroh_endpoint_QuicConnectError_Tag.UnsupportedVersion,
    }

    public struct InvalidServerNameBody
    {
        public string Item1;
    }

    public struct InvalidRemoteAddressBody
    {
        public global::System.Net.IPEndPoint Item1;
    }

    public Kind Tag;

    /// <summary>
    /// The given server name was malformed
    /// </summary>
    public InvalidServerNameBody InvalidServerName;

    /// <summary>
    /// The remote <c>SocketAddr</c> supplied was malformed
    /// </summary>
    /// <remarks>
    /// <para>
    /// Examples include attempting to connect to port 0, or using an inappropriate address family.
    /// </para>
    /// </remarks>
    public InvalidRemoteAddressBody InvalidRemoteAddress;

    internal static global::AWIroh.Endpoint.QuicConnectError Take(ref IrohSys.iroh_endpoint_QuicConnectError s)
    {
        var r = new global::AWIroh.Endpoint.QuicConnectError { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_endpoint_QuicConnectError_Tag.InvalidServerName:
                r.InvalidServerName.Item1 = IrohSys.ToManagedString(s.u.InvalidServerName._0);
                break;
            case IrohSys.iroh_endpoint_QuicConnectError_Tag.InvalidRemoteAddress:
                r.InvalidRemoteAddress.Item1 = IrohSys.ToIPEndPoint(s.u.InvalidRemoteAddress._0);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_endpoint_QuicConnectError ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_endpoint_QuicConnectError { tag = (IrohSys.iroh_endpoint_QuicConnectError_Tag)Tag };
        switch (Tag)
        {
            case Kind.InvalidServerName:
                s.u.InvalidServerName._0 = a.String(InvalidServerName.Item1);
                break;
            case Kind.InvalidRemoteAddress:
                s.u.InvalidRemoteAddress._0 = IrohSys.FromIPEndPoint(InvalidRemoteAddress.Item1);
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.EndpointStopping:
                return $"endpoint stopping";
            case Kind.CidsExhausted:
                return $"CIDs exhausted";
            case Kind.InvalidServerName:
                return $"invalid server name: {InvalidServerName.Item1}";
            case Kind.InvalidRemoteAddress:
                return $"invalid remote address: {InvalidRemoteAddress.Item1}";
            case Kind.NoDefaultClientConfig:
                return $"no default client config";
            case Kind.UnsupportedVersion:
                return $"unsupported QUIC version";
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        return null;
    }

    public static unsafe global::AWIroh.Endpoint.QuicConnectError From(global::AWIroh.Endpoint.UnsupportedVersion @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_QuicConnectError_from_0(@value.Release());
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.Endpoint.QuicConnectError.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_endpoint_QuicConnectError(&__r);
        }
    }
}

public unsafe partial struct BindError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        Sockets = IrohSys.iroh_endpoint_BindError_Tag.Sockets,
        CreateQuicEndpoint = IrohSys.iroh_endpoint_BindError_Tag.CreateQuicEndpoint,
        CreateNetmonMonitor = IrohSys.iroh_endpoint_BindError_Tag.CreateNetmonMonitor,
        InvalidTransportConfig = IrohSys.iroh_endpoint_BindError_Tag.InvalidTransportConfig,
        InvalidCaRootConfig = IrohSys.iroh_endpoint_BindError_Tag.InvalidCaRootConfig,
        AddressLookup = IrohSys.iroh_endpoint_BindError_Tag.AddressLookup,
        InvalidCryptoProvider = IrohSys.iroh_endpoint_BindError_Tag.InvalidCryptoProvider,
        TlsConfigError = IrohSys.iroh_endpoint_BindError_Tag.TlsConfigError,
    }

    public struct SocketsBody
    {
        public string Source;
    }

    public struct CreateQuicEndpointBody
    {
        public string Source;
    }

    public struct CreateNetmonMonitorBody
    {
        public string Source;
    }

    public struct InvalidCaRootConfigBody
    {
        public string Source;
    }

    public struct AddressLookupBody
    {
        public global::AWIroh.AddressLookup.AddressLookupBuilderError Source;
    }

    public struct TlsConfigErrorBody
    {
        public global::AWIroh.Tls.TlsConfigError Source;
    }

    public Kind Tag;

    public SocketsBody Sockets;

    public CreateQuicEndpointBody CreateQuicEndpoint;

    public CreateNetmonMonitorBody CreateNetmonMonitor;

    public InvalidCaRootConfigBody InvalidCaRootConfig;

    public AddressLookupBody AddressLookup;

    public TlsConfigErrorBody TlsConfigError;

    internal static global::AWIroh.Endpoint.BindError Take(ref IrohSys.iroh_endpoint_BindError s)
    {
        var r = new global::AWIroh.Endpoint.BindError { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_endpoint_BindError_Tag.Sockets:
                r.Sockets.Source = IrohSys.ToManagedString(s.u.Sockets.source);
                break;
            case IrohSys.iroh_endpoint_BindError_Tag.CreateQuicEndpoint:
                r.CreateQuicEndpoint.Source = IrohSys.ToManagedString(s.u.CreateQuicEndpoint.source);
                break;
            case IrohSys.iroh_endpoint_BindError_Tag.CreateNetmonMonitor:
                r.CreateNetmonMonitor.Source = IrohSys.ToManagedString(s.u.CreateNetmonMonitor.source);
                break;
            case IrohSys.iroh_endpoint_BindError_Tag.InvalidCaRootConfig:
                r.InvalidCaRootConfig.Source = IrohSys.ToManagedString(s.u.InvalidCaRootConfig.source);
                break;
            case IrohSys.iroh_endpoint_BindError_Tag.AddressLookup:
                r.AddressLookup.Source = global::AWIroh.AddressLookup.AddressLookupBuilderError.Take(ref s.u.AddressLookup.source);
                break;
            case IrohSys.iroh_endpoint_BindError_Tag.TlsConfigError:
                r.TlsConfigError.Source = global::AWIroh.Tls.TlsConfigError.Take(ref s.u.TlsConfigError.source);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_endpoint_BindError ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_endpoint_BindError { tag = (IrohSys.iroh_endpoint_BindError_Tag)Tag };
        switch (Tag)
        {
            case Kind.Sockets:
                s.u.Sockets.source = a.String(Sockets.Source);
                break;
            case Kind.CreateQuicEndpoint:
                s.u.CreateQuicEndpoint.source = a.String(CreateQuicEndpoint.Source);
                break;
            case Kind.CreateNetmonMonitor:
                s.u.CreateNetmonMonitor.source = a.String(CreateNetmonMonitor.Source);
                break;
            case Kind.InvalidCaRootConfig:
                s.u.InvalidCaRootConfig.source = a.String(InvalidCaRootConfig.Source);
                break;
            case Kind.AddressLookup:
                s.u.AddressLookup.source = AddressLookup.Source.ToSys(a);
                break;
            case Kind.TlsConfigError:
                s.u.TlsConfigError.source = TlsConfigError.Source.ToSys(a);
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.Sockets:
                return $"Failed to bind sockets";
            case Kind.CreateQuicEndpoint:
                return $"Failed to create internal QUIC endpoint";
            case Kind.CreateNetmonMonitor:
                return $"Failed to create netmon monitor";
            case Kind.InvalidTransportConfig:
                return $"Invalid transport configuration";
            case Kind.InvalidCaRootConfig:
                return $"Invalid CA root configuration";
            case Kind.AddressLookup:
                return $"Failed to create an address lookup service";
            case Kind.InvalidCryptoProvider:
                return $"Missing or incompatible rustls crypto provider configured";
            case Kind.TlsConfigError:
                return $"Error constructing TLS configuration";
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        switch (Tag)
        {
            case Kind.Sockets:
                return new global::AWIroh.IrohException(Sockets.Source);
            case Kind.CreateQuicEndpoint:
                return new global::AWIroh.IrohException(CreateQuicEndpoint.Source);
            case Kind.CreateNetmonMonitor:
                return new global::AWIroh.IrohException(CreateNetmonMonitor.Source);
            case Kind.InvalidCaRootConfig:
                return new global::AWIroh.IrohException(InvalidCaRootConfig.Source);
            case Kind.AddressLookup:
                return global::AWIroh.IrohException.From(AddressLookup.Source);
            case Kind.TlsConfigError:
                return global::AWIroh.IrohException.From(TlsConfigError.Source);
        }
        return null;
    }
}

public unsafe partial struct InvalidSocketAddr : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        AddrParse = IrohSys.iroh_endpoint_InvalidSocketAddr_Tag.AddrParse,
        InvalidPrefixLength = IrohSys.iroh_endpoint_InvalidSocketAddr_Tag.InvalidPrefixLength,
        Infallible = IrohSys.iroh_endpoint_InvalidSocketAddr_Tag.Infallible,
        DuplicateDefaultAddr = IrohSys.iroh_endpoint_InvalidSocketAddr_Tag.DuplicateDefaultAddr,
    }

    public struct AddrParseBody
    {
        public string Source;
    }

    public struct InfallibleBody
    {
        public string Source;
    }

    public Kind Tag;

    public AddrParseBody AddrParse;

    public InfallibleBody Infallible;

    internal static global::AWIroh.Endpoint.InvalidSocketAddr Take(ref IrohSys.iroh_endpoint_InvalidSocketAddr s)
    {
        var r = new global::AWIroh.Endpoint.InvalidSocketAddr { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_endpoint_InvalidSocketAddr_Tag.AddrParse:
                r.AddrParse.Source = IrohSys.ToManagedString(s.u.AddrParse.source);
                break;
            case IrohSys.iroh_endpoint_InvalidSocketAddr_Tag.Infallible:
                r.Infallible.Source = IrohSys.ToManagedString(s.u.Infallible.source);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_endpoint_InvalidSocketAddr ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_endpoint_InvalidSocketAddr { tag = (IrohSys.iroh_endpoint_InvalidSocketAddr_Tag)Tag };
        switch (Tag)
        {
            case Kind.AddrParse:
                s.u.AddrParse.source = a.String(AddrParse.Source);
                break;
            case Kind.Infallible:
                s.u.Infallible.source = a.String(Infallible.Source);
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.AddrParse:
                return AddrParse.Source.ToString()!;
            case Kind.InvalidPrefixLength:
                return $"Invalid IP prefix length";
            case Kind.Infallible:
                return Infallible.Source.ToString()!;
            case Kind.DuplicateDefaultAddr:
                return $"Only a single default address can be set per IP family";
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        switch (Tag)
        {
            case Kind.AddrParse:
                return new global::AWIroh.IrohException(AddrParse.Source);
            case Kind.Infallible:
                return new global::AWIroh.IrohException(Infallible.Source);
        }
        return null;
    }
}

public unsafe partial struct AlpnError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        ConnectionError = IrohSys.iroh_endpoint_AlpnError_Tag.ConnectionError,
        Unavailable = IrohSys.iroh_endpoint_AlpnError_Tag.Unavailable,
        UnknownHandshake = IrohSys.iroh_endpoint_AlpnError_Tag.UnknownHandshake,
    }

    public struct ConnectionErrorBody
    {
        public global::AWIroh.Endpoint.ConnectionError Source;
    }

    public Kind Tag;

    public ConnectionErrorBody ConnectionError;

    internal static global::AWIroh.Endpoint.AlpnError Take(ref IrohSys.iroh_endpoint_AlpnError s)
    {
        var r = new global::AWIroh.Endpoint.AlpnError { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_endpoint_AlpnError_Tag.ConnectionError:
                r.ConnectionError.Source = global::AWIroh.Endpoint.ConnectionError.Take(ref s.u.ConnectionError.source);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_endpoint_AlpnError ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_endpoint_AlpnError { tag = (IrohSys.iroh_endpoint_AlpnError_Tag)Tag };
        switch (Tag)
        {
            case Kind.ConnectionError:
                s.u.ConnectionError.source = ConnectionError.Source.ToSys(a);
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.ConnectionError:
                return ConnectionError.Source.ToString()!;
            case Kind.Unavailable:
                return $"No ALPN available";
            case Kind.UnknownHandshake:
                return $"Unknown handshake type";
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        switch (Tag)
        {
            case Kind.ConnectionError:
                return global::AWIroh.IrohException.From(ConnectionError.Source);
        }
        return null;
    }
}

public unsafe partial struct AuthenticationError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        RemoteId = IrohSys.iroh_endpoint_AuthenticationError_Tag.RemoteId,
        NoAlpn = IrohSys.iroh_endpoint_AuthenticationError_Tag.NoAlpn,
    }

    public struct RemoteIdBody
    {
        public global::AWIroh.Endpoint.RemoteEndpointIdError Source;
    }

    public Kind Tag;

    public RemoteIdBody RemoteId;

    internal static global::AWIroh.Endpoint.AuthenticationError Take(ref IrohSys.iroh_endpoint_AuthenticationError s)
    {
        var r = new global::AWIroh.Endpoint.AuthenticationError { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_endpoint_AuthenticationError_Tag.RemoteId:
                r.RemoteId.Source = global::AWIroh.Endpoint.RemoteEndpointIdError.Take(ref s.u.RemoteId.source);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_endpoint_AuthenticationError ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_endpoint_AuthenticationError { tag = (IrohSys.iroh_endpoint_AuthenticationError_Tag)Tag };
        switch (Tag)
        {
            case Kind.RemoteId:
                s.u.RemoteId.source = a.Keep(RemoteId.Source).Ptr;
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.RemoteId:
                return RemoteId.Source.ToString()!;
            case Kind.NoAlpn:
                return $"no ALPN provided";
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        switch (Tag)
        {
            case Kind.RemoteId:
                return new global::AWIroh.IrohException<global::AWIroh.Endpoint.RemoteEndpointIdError>(RemoteId.Source, RemoteId.Source.ToString()!);
        }
        return null;
    }

    public static unsafe global::AWIroh.Endpoint.AuthenticationError From(global::AWIroh.Endpoint.RemoteEndpointIdError @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_AuthenticationError_from_1(@value.Release());
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.Endpoint.AuthenticationError.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_endpoint_AuthenticationError(&__r);
        }
    }
}

public unsafe partial struct ConnectingError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        ConnectionError = IrohSys.iroh_endpoint_ConnectingError_Tag.ConnectionError,
        HandshakeFailure = IrohSys.iroh_endpoint_ConnectingError_Tag.HandshakeFailure,
        InternalConsistencyError = IrohSys.iroh_endpoint_ConnectingError_Tag.InternalConsistencyError,
        LocallyRejected = IrohSys.iroh_endpoint_ConnectingError_Tag.LocallyRejected,
    }

    public struct ConnectionErrorBody
    {
        public global::AWIroh.Endpoint.ConnectionError Source;
    }

    public struct HandshakeFailureBody
    {
        public global::AWIroh.Endpoint.AuthenticationError Source;
    }

    public struct InternalConsistencyErrorBody
    {
        /// <summary>
        /// Private source type, cannot be created publicly.
        /// </summary>
        public string Source;
    }

    public Kind Tag;

    public ConnectionErrorBody ConnectionError;

    public HandshakeFailureBody HandshakeFailure;

    public InternalConsistencyErrorBody InternalConsistencyError;

    internal static global::AWIroh.Endpoint.ConnectingError Take(ref IrohSys.iroh_endpoint_ConnectingError s)
    {
        var r = new global::AWIroh.Endpoint.ConnectingError { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_endpoint_ConnectingError_Tag.ConnectionError:
                r.ConnectionError.Source = global::AWIroh.Endpoint.ConnectionError.Take(ref s.u.ConnectionError.source);
                break;
            case IrohSys.iroh_endpoint_ConnectingError_Tag.HandshakeFailure:
                r.HandshakeFailure.Source = global::AWIroh.Endpoint.AuthenticationError.Take(ref s.u.HandshakeFailure.source);
                break;
            case IrohSys.iroh_endpoint_ConnectingError_Tag.InternalConsistencyError:
                r.InternalConsistencyError.Source = IrohSys.ToManagedString(s.u.InternalConsistencyError.source);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_endpoint_ConnectingError ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_endpoint_ConnectingError { tag = (IrohSys.iroh_endpoint_ConnectingError_Tag)Tag };
        switch (Tag)
        {
            case Kind.ConnectionError:
                s.u.ConnectionError.source = ConnectionError.Source.ToSys(a);
                break;
            case Kind.HandshakeFailure:
                s.u.HandshakeFailure.source = HandshakeFailure.Source.ToSys(a);
                break;
            case Kind.InternalConsistencyError:
                s.u.InternalConsistencyError.source = a.String(InternalConsistencyError.Source);
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.ConnectionError:
                return ConnectionError.Source.ToString()!;
            case Kind.HandshakeFailure:
                return $"Failure finalizing the handshake";
            case Kind.InternalConsistencyError:
                return $"internal consistency error";
            case Kind.LocallyRejected:
                return $"Connection was rejected locally";
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        switch (Tag)
        {
            case Kind.ConnectionError:
                return global::AWIroh.IrohException.From(ConnectionError.Source);
            case Kind.HandshakeFailure:
                return global::AWIroh.IrohException.From(HandshakeFailure.Source);
            case Kind.InternalConsistencyError:
                return new global::AWIroh.IrohException(InternalConsistencyError.Source);
        }
        return null;
    }
}

public unsafe partial struct ConnectWithOptsError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        SelfConnect = IrohSys.iroh_endpoint_ConnectWithOptsError_Tag.SelfConnect,
        NoAddress = IrohSys.iroh_endpoint_ConnectWithOptsError_Tag.NoAddress,
        Noq = IrohSys.iroh_endpoint_ConnectWithOptsError_Tag.Noq,
        InternalConsistencyError = IrohSys.iroh_endpoint_ConnectWithOptsError_Tag.InternalConsistencyError,
        LocallyRejected = IrohSys.iroh_endpoint_ConnectWithOptsError_Tag.LocallyRejected,
        EndpointClosed = IrohSys.iroh_endpoint_ConnectWithOptsError_Tag.EndpointClosed,
        InvalidAlpn = IrohSys.iroh_endpoint_ConnectWithOptsError_Tag.InvalidAlpn,
    }

    public struct NoAddressBody
    {
        public global::AWIroh.AddressLookup.AddressLookupFailed Source;
    }

    public struct NoqBody
    {
        public global::AWIroh.Endpoint.QuicConnectError Source;
    }

    public struct InternalConsistencyErrorBody
    {
        /// <summary>
        /// Private source type, cannot be created publicly.
        /// </summary>
        public string Source;
    }

    public Kind Tag;

    public NoAddressBody NoAddress;

    public NoqBody Noq;

    public InternalConsistencyErrorBody InternalConsistencyError;

    internal static global::AWIroh.Endpoint.ConnectWithOptsError Take(ref IrohSys.iroh_endpoint_ConnectWithOptsError s)
    {
        var r = new global::AWIroh.Endpoint.ConnectWithOptsError { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_endpoint_ConnectWithOptsError_Tag.NoAddress:
                r.NoAddress.Source = global::AWIroh.AddressLookup.AddressLookupFailed.Take(ref s.u.NoAddress.source);
                break;
            case IrohSys.iroh_endpoint_ConnectWithOptsError_Tag.Noq:
                r.Noq.Source = global::AWIroh.Endpoint.QuicConnectError.Take(ref s.u.Noq.source);
                break;
            case IrohSys.iroh_endpoint_ConnectWithOptsError_Tag.InternalConsistencyError:
                r.InternalConsistencyError.Source = IrohSys.ToManagedString(s.u.InternalConsistencyError.source);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_endpoint_ConnectWithOptsError ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_endpoint_ConnectWithOptsError { tag = (IrohSys.iroh_endpoint_ConnectWithOptsError_Tag)Tag };
        switch (Tag)
        {
            case Kind.NoAddress:
                s.u.NoAddress.source = NoAddress.Source.ToSys(a);
                break;
            case Kind.Noq:
                s.u.Noq.source = Noq.Source.ToSys(a);
                break;
            case Kind.InternalConsistencyError:
                s.u.InternalConsistencyError.source = a.String(InternalConsistencyError.Source);
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.SelfConnect:
                return $"Connecting to ourself is not supported";
            case Kind.NoAddress:
                return $"No addressing information available";
            case Kind.Noq:
                return $"Unable to connect to remote";
            case Kind.InternalConsistencyError:
                return $"Internal consistency error";
            case Kind.LocallyRejected:
                return $"Connection was rejected locally";
            case Kind.EndpointClosed:
                return $"Endpoint is closed";
            case Kind.InvalidAlpn:
                return $"Invalid ALPN";
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        switch (Tag)
        {
            case Kind.NoAddress:
                return global::AWIroh.IrohException.From(NoAddress.Source);
            case Kind.Noq:
                return global::AWIroh.IrohException.From(Noq.Source);
            case Kind.InternalConsistencyError:
                return new global::AWIroh.IrohException(InternalConsistencyError.Source);
        }
        return null;
    }

    public static unsafe global::AWIroh.Endpoint.ConnectWithOptsError From(global::AWIroh.Endpoint.QuicConnectError @value)
    {
        using var __a = new IrohSys.Arena();
        var __a_value = @value.ToSys(__a);
        var __r = IrohSys.iroh_endpoint_ConnectWithOptsError_from_2(&__a_value);
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.Endpoint.ConnectWithOptsError.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_endpoint_ConnectWithOptsError(&__r);
        }
    }
}

public unsafe partial struct ConnectError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        Connect = IrohSys.iroh_endpoint_ConnectError_Tag.Connect,
        Connecting = IrohSys.iroh_endpoint_ConnectError_Tag.Connecting,
        Connection = IrohSys.iroh_endpoint_ConnectError_Tag.Connection,
    }

    public struct ConnectBody
    {
        public global::AWIroh.Endpoint.ConnectWithOptsError Source;
    }

    public struct ConnectingBody
    {
        public global::AWIroh.Endpoint.ConnectingError Source;
    }

    public struct ConnectionBody
    {
        public global::AWIroh.Endpoint.ConnectionError Source;
    }

    public Kind Tag;

    public ConnectBody Connect;

    public ConnectingBody Connecting;

    public ConnectionBody Connection;

    internal static global::AWIroh.Endpoint.ConnectError Take(ref IrohSys.iroh_endpoint_ConnectError s)
    {
        var r = new global::AWIroh.Endpoint.ConnectError { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_endpoint_ConnectError_Tag.Connect:
                r.Connect.Source = global::AWIroh.Endpoint.ConnectWithOptsError.Take(ref s.u.Connect.source);
                break;
            case IrohSys.iroh_endpoint_ConnectError_Tag.Connecting:
                r.Connecting.Source = global::AWIroh.Endpoint.ConnectingError.Take(ref s.u.Connecting.source);
                break;
            case IrohSys.iroh_endpoint_ConnectError_Tag.Connection:
                r.Connection.Source = global::AWIroh.Endpoint.ConnectionError.Take(ref s.u.Connection.source);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_endpoint_ConnectError ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_endpoint_ConnectError { tag = (IrohSys.iroh_endpoint_ConnectError_Tag)Tag };
        switch (Tag)
        {
            case Kind.Connect:
                s.u.Connect.source = Connect.Source.ToSys(a);
                break;
            case Kind.Connecting:
                s.u.Connecting.source = Connecting.Source.ToSys(a);
                break;
            case Kind.Connection:
                s.u.Connection.source = Connection.Source.ToSys(a);
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.Connect:
                return Connect.Source.ToString()!;
            case Kind.Connecting:
                return Connecting.Source.ToString()!;
            case Kind.Connection:
                return Connection.Source.ToString()!;
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        switch (Tag)
        {
            case Kind.Connect:
                return global::AWIroh.IrohException.From(Connect.Source);
            case Kind.Connecting:
                return global::AWIroh.IrohException.From(Connecting.Source);
            case Kind.Connection:
                return global::AWIroh.IrohException.From(Connection.Source);
        }
        return null;
    }
}

public unsafe partial struct EndpointError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        Closed = IrohSys.iroh_endpoint_EndpointError_Tag.Closed,
    }

    internal IrohSys.iroh_endpoint_EndpointError inner;

    internal EndpointError(IrohSys.iroh_endpoint_EndpointError inner)
    {
        this.inner = inner;
    }

    public Kind Tag
    {
        readonly get { return (Kind)inner.tag; }
        set { inner.tag = (IrohSys.iroh_endpoint_EndpointError_Tag)value; }
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.Closed:
                return $"Endpoint is closed";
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
/// A congestion controller implemented in Rust, such as one built by a &lt;see cref="ControllerFactory"/&gt;.
/// </summary>
public sealed unsafe partial class DynController : global::System.IDisposable, global::AWIroh.Endpoint.Controller
{
    private nint handle;
    private bool borrowed;

    internal DynController(IrohSys.iroh_endpoint_DynController* handle)
    {
        this.handle = (nint)handle;
    }

    ~DynController()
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
            IrohSys.iroh_endpoint_DynController_free((IrohSys.iroh_endpoint_DynController*)h);
    }

    internal IrohSys.iroh_endpoint_DynController* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(DynController));
            return (IrohSys.iroh_endpoint_DynController*)h;
        }
    }

    internal IrohSys.iroh_endpoint_DynController* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This DynController is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(DynController));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_DynController*)h;
    }

    internal static global::AWIroh.Endpoint.DynController Take(ref IrohSys.iroh_endpoint_DynController* p)
    {
        var r = new global::AWIroh.Endpoint.DynController(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Endpoint.DynController Borrow(IrohSys.iroh_endpoint_DynController* p)
    {
        var r = new global::AWIroh.Endpoint.DynController(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// One or more packets were just sent
    /// </summary>
    public unsafe void OnSent(global::System.TimeSpan @now, ulong @bytes, ulong @largest_pn)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_DynController_Controller_on_sent(Ptr, IrohSys.FromTimeSpan(@now), @bytes, @largest_pn);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// One packet was just sent
    /// </summary>
    public unsafe void OnPacketSent(global::System.TimeSpan @now, ushort @bytes, ulong @pn)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_DynController_Controller_on_packet_sent(Ptr, IrohSys.FromTimeSpan(@now), @bytes, @pn);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// The connection had data to send but was blocked by the congestion window
    /// </summary>
    /// <remarks>
    /// <para>
    /// Reports the spec's <c>C.is_cwnd_limited</c> signal to the controller: the sender fully utilized the congestion window at this point in the current round trip.
    /// </para>
    /// </remarks>
    public unsafe void OnCwndLimited()
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_DynController_Controller_on_cwnd_limited(Ptr);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Packet deliveries were confirmed
    /// </summary>
    /// <remarks>
    /// <para>
    /// <c>app_limited</c> indicates whether the connection was blocked on outgoing application data prior to receiving these acknowledgements.
    /// </para>
    /// </remarks>
    public unsafe void OnAck(global::System.TimeSpan @now, global::System.TimeSpan @sent, ulong @bytes, ulong @pn, bool @app_limited, global::AWIroh.Endpoint.RttEstimator @rtt)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_DynController_Controller_on_ack(Ptr, IrohSys.FromTimeSpan(@now), IrohSys.FromTimeSpan(@sent), @bytes, @pn, @app_limited, __a.Keep(@rtt).Ptr);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Packets are acked in batches, all with the same <c>now</c> argument. This indicates one of those batches has completed.
    /// </summary>
    public unsafe void OnEndAcks(global::System.TimeSpan @now, ulong @in_flight, bool @app_limited, ulong? @largest_packet_num_acked)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_DynController_Controller_on_end_acks(Ptr, IrohSys.FromTimeSpan(@now), @in_flight, @app_limited, IrohSys.ToSys_awiroh_Option_ulong(@largest_packet_num_acked, __a));
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Packets were deemed lost or marked congested
    /// </summary>
    /// <remarks>
    /// <para>
    /// <c>in_persistent_congestion</c> indicates whether all packets sent within the persistent congestion threshold period ending when the most recent packet in this batch was sent were lost. <c>lost_bytes</c> indicates how many bytes were lost. This value will be 0 for ECN triggers. <c>largest_lost_pn</c> indicates the packet number of the packet with the highest packet number in the congestion event.
    /// </para>
    /// </remarks>
    public unsafe void OnCongestionEvent(global::System.TimeSpan @now, global::System.TimeSpan @sent, bool @is_persistent_congestion, bool @is_ecn, ulong @lost_bytes, ulong @largest_lost_pn)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_DynController_Controller_on_congestion_event(Ptr, IrohSys.FromTimeSpan(@now), IrohSys.FromTimeSpan(@sent), @is_persistent_congestion, @is_ecn, @lost_bytes, @largest_lost_pn);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// One packet was just lost
    /// </summary>
    public unsafe void OnPacketLost(ushort @lost_bytes, ulong @pn, global::System.TimeSpan @now)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_DynController_Controller_on_packet_lost(Ptr, @lost_bytes, @pn, IrohSys.FromTimeSpan(@now));
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Packets were incorrectly deemed lost
    /// </summary>
    /// <remarks>
    /// <para>
    /// This function is called when all packets that were deemed lost (for instance because of packet reordering) are acknowledged after the congestion event was raised.
    /// </para>
    /// </remarks>
    public unsafe void OnSpuriousCongestionEvent()
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_DynController_Controller_on_spurious_congestion_event(Ptr);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// The known MTU for the current network path has been updated
    /// </summary>
    public unsafe void OnMtuUpdate(ushort @new_mtu)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_DynController_Controller_on_mtu_update(Ptr, @new_mtu);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// The peer's ACK-frequency parameters have changed
    /// </summary>
    /// <remarks>
    /// <para>
    /// <c>ack_eliciting_threshold</c> is the number of ack-eliciting packets the peer may receive before being required to send an immediate ACK (per the QUIC ACK frequency extension). <c>requested_max_ack_delay</c> is the maximum delay we asked the peer to wait before sending an ACK when the threshold hasn't been reached.
    /// </para>
    /// <para>
    /// Controllers can use this to refine estimates that depend on peer ACK behavior (e.g. BBR's offload budget).
    /// </para>
    /// </remarks>
    public unsafe void OnAckFrequencyUpdate(ulong @ack_eliciting_threshold, global::System.TimeSpan @requested_max_ack_delay)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_DynController_Controller_on_ack_frequency_update(Ptr, @ack_eliciting_threshold, IrohSys.FromTimeSpan(@requested_max_ack_delay));
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Number of ack-eliciting bytes that may be in flight
    /// </summary>
    public unsafe ulong Window()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_DynController_Controller_window(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Retrieve implementation-specific metrics used to populate connection statistics and <c>qlog</c> traces when they are enabled. This is also used to alter the pacing of the connection with <c>pacing_rate</c> and <c>send_quantum</c>.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.ControllerMetrics Metrics()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_DynController_Controller_metrics(Ptr);
        IrohSys.CheckPanic();
        return new global::AWIroh.Endpoint.ControllerMetrics(__r);
    }

    /// <summary>
    /// Duplicate the controller's state
    /// </summary>
    public unsafe global::AWIroh.Endpoint.DynController CloneBox()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_DynController_Controller_clone_box(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.DynController.Take(ref __r);
    }

    /// <summary>
    /// Initial congestion window
    /// </summary>
    public unsafe ulong InitialWindow()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_DynController_Controller_initial_window(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    global::AWIroh.Endpoint.Controller global::AWIroh.Endpoint.Controller.CloneBox() => CloneBox();
}

/// <summary>
/// EndpointHooks intercept the connection establishment process of an <see cref="AWIroh.Endpoint.Endpoint"/>.
/// </summary>
/// <remarks>
/// <para>
/// Use <c>Builder::hooks</c> to install hooks onto an endpoint.
/// </para>
/// <para>
/// For each hook, all installed hooks are invoked in the order they were installed on the endpoint builder. If a hook returns <c>Accept</c>, processing continues with the next hook. If a hook returns <c>Reject</c>, processing is aborted and further hooks are not invoked for this hook point.
/// </para>
/// <para>
/// <b>Notes to implementers</b>
/// </para>
/// <para>
/// As hooks are stored on the endpoint, you must make sure to never store an <see cref="AWIroh.Endpoint.Endpoint"/> on the hook struct itself, as this would create reference counting loop and cause the endpoint to never be dropped, leaking memory.
/// </para>
/// </remarks>
public interface EndpointHooks
{
    /// <summary>
    /// Intercept outgoing connections before they are started.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is called whenever a new outgoing connection is initiated via <c>Endpoint::connect</c> or <c>Endpoint::connect_with_opts</c>.
    /// </para>
    /// <para>
    /// If any hook returns <c>BeforeConnectOutcome.Reject</c>, the connection attempt is aborted before any packets are sent to the remote.
    /// </para>
    /// </remarks>
    global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.BeforeConnectOutcome> BeforeConnect(global::AWIroh.EndpointAddr @remote_addr, byte[] @alpn, global::System.Threading.CancellationToken cancellationToken) => global::AWIroh.Endpoint.EndpointHooksAdapter.DefaultBeforeConnect(@remote_addr, @alpn, cancellationToken);

    /// <summary>
    /// Intercept both incoming and outgoing connections once the TLS handshake has completed.
    /// </summary>
    /// <remarks>
    /// <para>
    /// At this point in time, we know the remote's endpoint id and ALPN. If any hook returns <c>AfterHandshakeOutcome.Reject</c>, the connection is closed with the provided error code and reason.
    /// </para>
    /// <para>
    /// NAT traversal starts before this hook runs, so a remote that a hook rejects may already have received this endpoint's direct addresses. A rejection keeps the connection from the application, but does not hide those addresses from the remote.
    /// </para>
    /// <para>
    /// The hook receives the <see cref="AWIroh.Endpoint.Connection"/> by reference so that implementations can read any information they need synchronously. Do not clone the <see cref="AWIroh.Endpoint.Connection"/> out of the hook: holding a strong <see cref="AWIroh.Endpoint.Connection"/> handle keeps the connection alive and disables close-on-drop, which the primary use sites of the connection might rely on. If you need to keep a reference for later (for example to wait for the connection to close, or to look up the connection in a map), call <c>Connection.WeakHandle</c> and store the resulting <see cref="AWIroh.Endpoint.WeakConnectionHandle"/> instead.
    /// </para>
    /// </remarks>
    global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.AfterHandshakeOutcome> AfterHandshake(global::AWIroh.Endpoint.Connection @conn, global::System.Threading.CancellationToken cancellationToken) => global::AWIroh.Endpoint.EndpointHooksAdapter.DefaultAfterHandshake(@conn, cancellationToken);
}

public sealed unsafe class EndpointHooksAdapter
{
    public EndpointHooksAdapter(global::AWIroh.Endpoint.EndpointHooks implementation)
    {
        Implementation = implementation ?? throw new global::System.ArgumentNullException(nameof(implementation));
    }

    public global::AWIroh.Endpoint.EndpointHooks Implementation { get; }

    internal IrohSys.iroh_endpoint_EndpointHooks_VTable ToSys()
    {
        return new IrohSys.iroh_endpoint_EndpointHooks_VTable
        {
            user = IrohSys.Callbacks.NewUser(Implementation),
            drop = &IrohSys.Callbacks.Drop,
            before_connect = &Cb_BeforeConnect,
            after_handshake = &Cb_AfterHandshake,
        };
    }

    public static unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.BeforeConnectOutcome> DefaultBeforeConnect(global::AWIroh.EndpointAddr @_remote_addr, global::System.ReadOnlyMemory<byte> @_alpn, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.BeforeConnectOutcome>(static __r =>
        {
            ref var __v = ref *(IrohSys.iroh_endpoint_BeforeConnectOutcome*)__r;
            return (global::AWIroh.Endpoint.BeforeConnectOutcome)__v;
        }, cancellationToken);
        var __a__remote_addr = @_remote_addr.ToSys(__a);
        byte* __a__alpn = __op.Pin(@_alpn);
        __op.Start(IrohSys.iroh_endpoint_EndpointHooks_default_before_connect(&__a__remote_addr, __a__alpn, (nuint)@_alpn.Length, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_BeforeConnect(void* user, IrohSys.iroh_EndpointAddr* remote_addr, IrohSys.awiroh_Vec_byte* alpn, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.Endpoint.EndpointHooks>(user);
            ref var __remote_addr_raw = ref *remote_addr;
            var __remote_addr = global::AWIroh.EndpointAddr.Take(ref __remote_addr_raw);
            ref var __alpn_raw = ref *alpn;
            var __alpn = IrohSys.Take_awiroh_Vec_byte(ref __alpn_raw);
            return IrohSys.Callbacks.Async<global::AWIroh.Endpoint.BeforeConnectOutcome>(__reply, false, __ct => __impl.BeforeConnect(__remote_addr, __alpn, __ct), &Ok_BeforeConnect);
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, false, __e);
            return null;
        }
    }

    private static void Ok_BeforeConnect(nint reply, global::AWIroh.Endpoint.BeforeConnectOutcome v)
    {
        using var __a = new IrohSys.Arena();
        var __raw = (IrohSys.iroh_endpoint_BeforeConnectOutcome)v;
        IrohSys.awiroh_reply((void*)reply, IrohSys.AWIROH_REPLY_OK, &__raw, null);
    }

    public static unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.AfterHandshakeOutcome> DefaultAfterHandshake(global::AWIroh.Endpoint.Connection @_conn, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.AfterHandshakeOutcome>(static __r =>
        {
            ref var __v = ref *(IrohSys.iroh_endpoint_AfterHandshakeOutcome*)__r;
            return global::AWIroh.Endpoint.AfterHandshakeOutcome.Take(ref __v);
        }, cancellationToken);
        __op.Start(IrohSys.iroh_endpoint_EndpointHooks_default_after_handshake(__op.Keep(@_conn).Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_AfterHandshake(void* user, IrohSys.iroh_endpoint_Connection** conn, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.Endpoint.EndpointHooks>(user);
            ref var __conn_raw = ref *conn;
            var __conn = global::AWIroh.Endpoint.Connection.Take(ref __conn_raw);
            return IrohSys.Callbacks.Async<global::AWIroh.Endpoint.AfterHandshakeOutcome>(__reply, false, __ct => __impl.AfterHandshake(__conn, __ct), &Ok_AfterHandshake);
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, false, __e);
            return null;
        }
    }

    private static void Ok_AfterHandshake(nint reply, global::AWIroh.Endpoint.AfterHandshakeOutcome v)
    {
        using var __a = new IrohSys.Arena();
        var __raw = v.ToSys(__a);
        IrohSys.awiroh_reply((void*)reply, IrohSys.AWIROH_REPLY_OK, &__raw, null);
    }
}

/// <summary>
/// Common interface for different congestion controllers
/// </summary>
public interface Controller
{
    /// <summary>
    /// One or more packets were just sent
    /// </summary>
    void OnSent(global::System.TimeSpan @now, ulong @bytes, ulong @largest_pn) => global::AWIroh.Endpoint.ControllerAdapter.DefaultOnSent(@now, @bytes, @largest_pn);

    /// <summary>
    /// One packet was just sent
    /// </summary>
    void OnPacketSent(global::System.TimeSpan @now, ushort @bytes, ulong @pn) => global::AWIroh.Endpoint.ControllerAdapter.DefaultOnPacketSent(@now, @bytes, @pn);

    /// <summary>
    /// The connection had data to send but was blocked by the congestion window
    /// </summary>
    /// <remarks>
    /// <para>
    /// Reports the spec's <c>C.is_cwnd_limited</c> signal to the controller: the sender fully utilized the congestion window at this point in the current round trip.
    /// </para>
    /// </remarks>
    void OnCwndLimited() => global::AWIroh.Endpoint.ControllerAdapter.DefaultOnCwndLimited();

    /// <summary>
    /// Packet deliveries were confirmed
    /// </summary>
    /// <remarks>
    /// <para>
    /// <c>app_limited</c> indicates whether the connection was blocked on outgoing application data prior to receiving these acknowledgements.
    /// </para>
    /// </remarks>
    void OnAck(global::System.TimeSpan @now, global::System.TimeSpan @sent, ulong @bytes, ulong @pn, bool @app_limited, global::AWIroh.Endpoint.RttEstimator @rtt) => global::AWIroh.Endpoint.ControllerAdapter.DefaultOnAck(@now, @sent, @bytes, @pn, @app_limited, @rtt);

    /// <summary>
    /// Packets are acked in batches, all with the same <c>now</c> argument. This indicates one of those batches has completed.
    /// </summary>
    void OnEndAcks(global::System.TimeSpan @now, ulong @in_flight, bool @app_limited, ulong? @largest_packet_num_acked) => global::AWIroh.Endpoint.ControllerAdapter.DefaultOnEndAcks(@now, @in_flight, @app_limited, @largest_packet_num_acked);

    /// <summary>
    /// Packets were deemed lost or marked congested
    /// </summary>
    /// <remarks>
    /// <para>
    /// <c>in_persistent_congestion</c> indicates whether all packets sent within the persistent congestion threshold period ending when the most recent packet in this batch was sent were lost. <c>lost_bytes</c> indicates how many bytes were lost. This value will be 0 for ECN triggers. <c>largest_lost_pn</c> indicates the packet number of the packet with the highest packet number in the congestion event.
    /// </para>
    /// </remarks>
    void OnCongestionEvent(global::System.TimeSpan @now, global::System.TimeSpan @sent, bool @is_persistent_congestion, bool @is_ecn, ulong @lost_bytes, ulong @largest_lost_pn);

    /// <summary>
    /// One packet was just lost
    /// </summary>
    void OnPacketLost(ushort @lost_bytes, ulong @pn, global::System.TimeSpan @now) => global::AWIroh.Endpoint.ControllerAdapter.DefaultOnPacketLost(@lost_bytes, @pn, @now);

    /// <summary>
    /// Packets were incorrectly deemed lost
    /// </summary>
    /// <remarks>
    /// <para>
    /// This function is called when all packets that were deemed lost (for instance because of packet reordering) are acknowledged after the congestion event was raised.
    /// </para>
    /// </remarks>
    void OnSpuriousCongestionEvent() => global::AWIroh.Endpoint.ControllerAdapter.DefaultOnSpuriousCongestionEvent();

    /// <summary>
    /// The known MTU for the current network path has been updated
    /// </summary>
    void OnMtuUpdate(ushort @new_mtu);

    /// <summary>
    /// The peer's ACK-frequency parameters have changed
    /// </summary>
    /// <remarks>
    /// <para>
    /// <c>ack_eliciting_threshold</c> is the number of ack-eliciting packets the peer may receive before being required to send an immediate ACK (per the QUIC ACK frequency extension). <c>requested_max_ack_delay</c> is the maximum delay we asked the peer to wait before sending an ACK when the threshold hasn't been reached.
    /// </para>
    /// <para>
    /// Controllers can use this to refine estimates that depend on peer ACK behavior (e.g. BBR's offload budget).
    /// </para>
    /// </remarks>
    void OnAckFrequencyUpdate(ulong @ack_eliciting_threshold, global::System.TimeSpan @requested_max_ack_delay) => global::AWIroh.Endpoint.ControllerAdapter.DefaultOnAckFrequencyUpdate(@ack_eliciting_threshold, @requested_max_ack_delay);

    /// <summary>
    /// Number of ack-eliciting bytes that may be in flight
    /// </summary>
    ulong Window();

    /// <summary>
    /// Retrieve implementation-specific metrics used to populate connection statistics and <c>qlog</c> traces when they are enabled. This is also used to alter the pacing of the connection with <c>pacing_rate</c> and <c>send_quantum</c>.
    /// </summary>
    global::AWIroh.Endpoint.ControllerMetrics Metrics();

    /// <summary>
    /// Duplicate the controller's state
    /// </summary>
    global::AWIroh.Endpoint.Controller CloneBox();

    /// <summary>
    /// Initial congestion window
    /// </summary>
    ulong InitialWindow();
}

public sealed unsafe class ControllerAdapter
{
    public ControllerAdapter(global::AWIroh.Endpoint.Controller implementation)
    {
        Implementation = implementation ?? throw new global::System.ArgumentNullException(nameof(implementation));
    }

    public global::AWIroh.Endpoint.Controller Implementation { get; }

    internal IrohSys.iroh_endpoint_Controller_VTable ToSys()
    {
        return new IrohSys.iroh_endpoint_Controller_VTable
        {
            user = IrohSys.Callbacks.NewUser(Implementation),
            drop = &IrohSys.Callbacks.Drop,
            on_sent = &Cb_OnSent,
            on_packet_sent = &Cb_OnPacketSent,
            on_cwnd_limited = &Cb_OnCwndLimited,
            on_ack = &Cb_OnAck,
            on_end_acks = &Cb_OnEndAcks,
            on_congestion_event = &Cb_OnCongestionEvent,
            on_packet_lost = &Cb_OnPacketLost,
            on_spurious_congestion_event = &Cb_OnSpuriousCongestionEvent,
            on_mtu_update = &Cb_OnMtuUpdate,
            on_ack_frequency_update = &Cb_OnAckFrequencyUpdate,
            window = &Cb_Window,
            metrics = &Cb_Metrics,
            clone_box = &Cb_CloneBox,
            initial_window = &Cb_InitialWindow,
        };
    }

    public static unsafe void DefaultOnSent(global::System.TimeSpan @now, ulong @bytes, ulong @largest_pn)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Controller_default_on_sent(IrohSys.FromTimeSpan(@now), @bytes, @largest_pn);
        IrohSys.CheckPanic();
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_OnSent(void* user, IrohSys.std_time_Duration* now, ulong* bytes, ulong* largest_pn, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.Endpoint.Controller>(user);
            ref var __now_raw = ref *now;
            var __now = IrohSys.ToTimeSpan(__now_raw);
            ref var __bytes_raw = ref *bytes;
            var __bytes = __bytes_raw;
            ref var __largest_pn_raw = ref *largest_pn;
            var __largest_pn = __largest_pn_raw;
            return IrohSys.Callbacks.Sync(__reply, false, () => __impl.OnSent(__now, __bytes, __largest_pn));
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, false, __e);
            return null;
        }
    }

    public static unsafe void DefaultOnPacketSent(global::System.TimeSpan @now, ushort @bytes, ulong @pn)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Controller_default_on_packet_sent(IrohSys.FromTimeSpan(@now), @bytes, @pn);
        IrohSys.CheckPanic();
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_OnPacketSent(void* user, IrohSys.std_time_Duration* now, ushort* bytes, ulong* pn, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.Endpoint.Controller>(user);
            ref var __now_raw = ref *now;
            var __now = IrohSys.ToTimeSpan(__now_raw);
            ref var __bytes_raw = ref *bytes;
            var __bytes = __bytes_raw;
            ref var __pn_raw = ref *pn;
            var __pn = __pn_raw;
            return IrohSys.Callbacks.Sync(__reply, false, () => __impl.OnPacketSent(__now, __bytes, __pn));
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, false, __e);
            return null;
        }
    }

    public static unsafe void DefaultOnCwndLimited()
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Controller_default_on_cwnd_limited();
        IrohSys.CheckPanic();
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_OnCwndLimited(void* user, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.Endpoint.Controller>(user);
            return IrohSys.Callbacks.Sync(__reply, false, () => __impl.OnCwndLimited());
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, false, __e);
            return null;
        }
    }

    public static unsafe void DefaultOnAck(global::System.TimeSpan @now, global::System.TimeSpan @sent, ulong @bytes, ulong @pn, bool @app_limited, global::AWIroh.Endpoint.RttEstimator @rtt)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Controller_default_on_ack(IrohSys.FromTimeSpan(@now), IrohSys.FromTimeSpan(@sent), @bytes, @pn, @app_limited, __a.Keep(@rtt).Ptr);
        IrohSys.CheckPanic();
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_OnAck(void* user, IrohSys.std_time_Duration* now, IrohSys.std_time_Duration* sent, ulong* bytes, ulong* pn, bool* app_limited, IrohSys.iroh_endpoint_RttEstimator** rtt, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.Endpoint.Controller>(user);
            ref var __now_raw = ref *now;
            var __now = IrohSys.ToTimeSpan(__now_raw);
            ref var __sent_raw = ref *sent;
            var __sent = IrohSys.ToTimeSpan(__sent_raw);
            ref var __bytes_raw = ref *bytes;
            var __bytes = __bytes_raw;
            ref var __pn_raw = ref *pn;
            var __pn = __pn_raw;
            ref var __app_limited_raw = ref *app_limited;
            var __app_limited = __app_limited_raw;
            ref var __rtt_raw = ref *rtt;
            var __rtt = global::AWIroh.Endpoint.RttEstimator.Take(ref __rtt_raw);
            return IrohSys.Callbacks.Sync(__reply, false, () => __impl.OnAck(__now, __sent, __bytes, __pn, __app_limited, __rtt));
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, false, __e);
            return null;
        }
    }

    public static unsafe void DefaultOnEndAcks(global::System.TimeSpan @now, ulong @in_flight, bool @app_limited, ulong? @largest_packet_num_acked)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Controller_default_on_end_acks(IrohSys.FromTimeSpan(@now), @in_flight, @app_limited, IrohSys.ToSys_awiroh_Option_ulong(@largest_packet_num_acked, __a));
        IrohSys.CheckPanic();
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_OnEndAcks(void* user, IrohSys.std_time_Duration* now, ulong* in_flight, bool* app_limited, IrohSys.awiroh_Option_ulong* largest_packet_num_acked, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.Endpoint.Controller>(user);
            ref var __now_raw = ref *now;
            var __now = IrohSys.ToTimeSpan(__now_raw);
            ref var __in_flight_raw = ref *in_flight;
            var __in_flight = __in_flight_raw;
            ref var __app_limited_raw = ref *app_limited;
            var __app_limited = __app_limited_raw;
            ref var __largest_packet_num_acked_raw = ref *largest_packet_num_acked;
            var __largest_packet_num_acked = IrohSys.Take_awiroh_Option_ulong(ref __largest_packet_num_acked_raw);
            return IrohSys.Callbacks.Sync(__reply, false, () => __impl.OnEndAcks(__now, __in_flight, __app_limited, __largest_packet_num_acked));
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, false, __e);
            return null;
        }
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_OnCongestionEvent(void* user, IrohSys.std_time_Duration* now, IrohSys.std_time_Duration* sent, bool* is_persistent_congestion, bool* is_ecn, ulong* lost_bytes, ulong* largest_lost_pn, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.Endpoint.Controller>(user);
            ref var __now_raw = ref *now;
            var __now = IrohSys.ToTimeSpan(__now_raw);
            ref var __sent_raw = ref *sent;
            var __sent = IrohSys.ToTimeSpan(__sent_raw);
            ref var __is_persistent_congestion_raw = ref *is_persistent_congestion;
            var __is_persistent_congestion = __is_persistent_congestion_raw;
            ref var __is_ecn_raw = ref *is_ecn;
            var __is_ecn = __is_ecn_raw;
            ref var __lost_bytes_raw = ref *lost_bytes;
            var __lost_bytes = __lost_bytes_raw;
            ref var __largest_lost_pn_raw = ref *largest_lost_pn;
            var __largest_lost_pn = __largest_lost_pn_raw;
            return IrohSys.Callbacks.Sync(__reply, false, () => __impl.OnCongestionEvent(__now, __sent, __is_persistent_congestion, __is_ecn, __lost_bytes, __largest_lost_pn));
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, false, __e);
            return null;
        }
    }

    public static unsafe void DefaultOnPacketLost(ushort @lost_bytes, ulong @pn, global::System.TimeSpan @now)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Controller_default_on_packet_lost(@lost_bytes, @pn, IrohSys.FromTimeSpan(@now));
        IrohSys.CheckPanic();
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_OnPacketLost(void* user, ushort* lost_bytes, ulong* pn, IrohSys.std_time_Duration* now, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.Endpoint.Controller>(user);
            ref var __lost_bytes_raw = ref *lost_bytes;
            var __lost_bytes = __lost_bytes_raw;
            ref var __pn_raw = ref *pn;
            var __pn = __pn_raw;
            ref var __now_raw = ref *now;
            var __now = IrohSys.ToTimeSpan(__now_raw);
            return IrohSys.Callbacks.Sync(__reply, false, () => __impl.OnPacketLost(__lost_bytes, __pn, __now));
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, false, __e);
            return null;
        }
    }

    public static unsafe void DefaultOnSpuriousCongestionEvent()
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Controller_default_on_spurious_congestion_event();
        IrohSys.CheckPanic();
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_OnSpuriousCongestionEvent(void* user, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.Endpoint.Controller>(user);
            return IrohSys.Callbacks.Sync(__reply, false, () => __impl.OnSpuriousCongestionEvent());
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, false, __e);
            return null;
        }
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_OnMtuUpdate(void* user, ushort* new_mtu, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.Endpoint.Controller>(user);
            ref var __new_mtu_raw = ref *new_mtu;
            var __new_mtu = __new_mtu_raw;
            return IrohSys.Callbacks.Sync(__reply, false, () => __impl.OnMtuUpdate(__new_mtu));
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, false, __e);
            return null;
        }
    }

    public static unsafe void DefaultOnAckFrequencyUpdate(ulong @ack_eliciting_threshold, global::System.TimeSpan @requested_max_ack_delay)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_Controller_default_on_ack_frequency_update(@ack_eliciting_threshold, IrohSys.FromTimeSpan(@requested_max_ack_delay));
        IrohSys.CheckPanic();
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_OnAckFrequencyUpdate(void* user, ulong* ack_eliciting_threshold, IrohSys.std_time_Duration* requested_max_ack_delay, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.Endpoint.Controller>(user);
            ref var __ack_eliciting_threshold_raw = ref *ack_eliciting_threshold;
            var __ack_eliciting_threshold = __ack_eliciting_threshold_raw;
            ref var __requested_max_ack_delay_raw = ref *requested_max_ack_delay;
            var __requested_max_ack_delay = IrohSys.ToTimeSpan(__requested_max_ack_delay_raw);
            return IrohSys.Callbacks.Sync(__reply, false, () => __impl.OnAckFrequencyUpdate(__ack_eliciting_threshold, __requested_max_ack_delay));
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, false, __e);
            return null;
        }
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_Window(void* user, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.Endpoint.Controller>(user);
            return IrohSys.Callbacks.Sync<ulong>(__reply, false, () => __impl.Window(), &Ok_Window);
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, false, __e);
            return null;
        }
    }

    private static void Ok_Window(nint reply, ulong v)
    {
        using var __a = new IrohSys.Arena();
        var __raw = v;
        IrohSys.awiroh_reply((void*)reply, IrohSys.AWIROH_REPLY_OK, &__raw, null);
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_Metrics(void* user, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.Endpoint.Controller>(user);
            return IrohSys.Callbacks.Sync<global::AWIroh.Endpoint.ControllerMetrics>(__reply, false, () => __impl.Metrics(), &Ok_Metrics);
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, false, __e);
            return null;
        }
    }

    private static void Ok_Metrics(nint reply, global::AWIroh.Endpoint.ControllerMetrics v)
    {
        using var __a = new IrohSys.Arena();
        var __raw = v.inner;
        IrohSys.awiroh_reply((void*)reply, IrohSys.AWIROH_REPLY_OK, &__raw, null);
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_CloneBox(void* user, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.Endpoint.Controller>(user);
            return IrohSys.Callbacks.Sync<global::AWIroh.Endpoint.Controller>(__reply, false, () => __impl.CloneBox(), &Ok_CloneBox);
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, false, __e);
            return null;
        }
    }

    private static void Ok_CloneBox(nint reply, global::AWIroh.Endpoint.Controller v)
    {
        var __vt = new global::AWIroh.Endpoint.ControllerAdapter(v).ToSys();
        IrohSys.awiroh_reply((void*)reply, IrohSys.AWIROH_REPLY_OK, &__vt, null);
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_InitialWindow(void* user, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.Endpoint.Controller>(user);
            return IrohSys.Callbacks.Sync<ulong>(__reply, false, () => __impl.InitialWindow(), &Ok_InitialWindow);
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, false, __e);
            return null;
        }
    }

    private static void Ok_InitialWindow(nint reply, ulong v)
    {
        using var __a = new IrohSys.Arena();
        var __raw = v;
        IrohSys.awiroh_reply((void*)reply, IrohSys.AWIROH_REPLY_OK, &__raw, null);
    }
}

/// <summary>
/// Constructs controllers on demand
/// </summary>
public interface ControllerFactory
{
    /// <summary>
    /// Construct a fresh <c>Controller</c>
    /// </summary>
    global::AWIroh.Endpoint.Controller Build(global::System.TimeSpan @now, ushort @current_mtu);
}

public sealed unsafe class ControllerFactoryAdapter
{
    public ControllerFactoryAdapter(global::AWIroh.Endpoint.ControllerFactory implementation)
    {
        Implementation = implementation ?? throw new global::System.ArgumentNullException(nameof(implementation));
    }

    public global::AWIroh.Endpoint.ControllerFactory Implementation { get; }

    internal IrohSys.iroh_endpoint_ControllerFactory_VTable ToSys()
    {
        return new IrohSys.iroh_endpoint_ControllerFactory_VTable
        {
            user = IrohSys.Callbacks.NewUser(Implementation),
            drop = &IrohSys.Callbacks.Drop,
            build = &Cb_Build,
        };
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_Build(void* user, IrohSys.std_time_Duration* now, ushort* current_mtu, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.Endpoint.ControllerFactory>(user);
            ref var __now_raw = ref *now;
            var __now = IrohSys.ToTimeSpan(__now_raw);
            ref var __current_mtu_raw = ref *current_mtu;
            var __current_mtu = __current_mtu_raw;
            return IrohSys.Callbacks.Sync<global::AWIroh.Endpoint.Controller>(__reply, false, () => __impl.Build(__now, __current_mtu), &Ok_Build);
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, false, __e);
            return null;
        }
    }

    private static void Ok_Build(nint reply, global::AWIroh.Endpoint.Controller v)
    {
        var __vt = new global::AWIroh.Endpoint.ControllerAdapter(v).ToSys();
        IrohSys.awiroh_reply((void*)reply, IrohSys.AWIROH_REPLY_OK, &__vt, null);
    }
}
