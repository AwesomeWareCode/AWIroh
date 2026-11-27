#pragma warning disable CS1591

namespace AWIroh.Protocol;

/// <summary>
/// The built router.
/// </summary>
/// <remarks>
/// <para>
/// Construct this using <c>Router.Builder</c>.
/// </para>
/// <para>
/// When dropped, this will abort listening the tasks, so make sure to store it.
/// </para>
/// <para>
/// Even with this abort-on-drop behaviour, it's recommended to call and await <c>Router.Shutdown</c> before ending the process.
/// </para>
/// <para>
/// As an example for graceful shutdown, e.g. for tests or CLI tools, wait for <c>tokio.Signal.CtrlC</c>:
/// </para>
/// <code>
/// let endpoint = Endpoint::bind(presets::N0).await?;
///
/// let router = Router::builder(endpoint)
///     // .accept(&amp;ALPN, &lt;something&gt;)
///     .spawn();
///
/// // wait until the user wants to
/// tokio::signal::ctrl_c().await.std_context("ctrl+c")?;
/// router.shutdown().await.std_context("shutdown")?;
/// </code>
/// </remarks>
public sealed unsafe partial class Router : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal Router(IrohSys.iroh_protocol_Router* handle)
    {
        this.handle = (nint)handle;
    }

    ~Router()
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
            IrohSys.iroh_protocol_Router_free((IrohSys.iroh_protocol_Router*)h);
    }

    internal IrohSys.iroh_protocol_Router* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(Router));
            return (IrohSys.iroh_protocol_Router*)h;
        }
    }

    internal IrohSys.iroh_protocol_Router* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This Router is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(Router));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_protocol_Router*)h;
    }

    internal static global::AWIroh.Protocol.Router Take(ref IrohSys.iroh_protocol_Router* p)
    {
        var r = new global::AWIroh.Protocol.Router(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Protocol.Router Borrow(IrohSys.iroh_protocol_Router* p)
    {
        var r = new global::AWIroh.Protocol.Router(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Creates a new <see cref="AWIroh.Protocol.Router"/> using given <see cref="AWIroh.Endpoint.Endpoint"/>.
    /// </summary>
    public static unsafe global::AWIroh.Protocol.RouterBuilder Builder(global::AWIroh.Endpoint.Endpoint @endpoint)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_protocol_Router_builder(@endpoint.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Protocol.RouterBuilder.Take(ref __r);
    }

    /// <summary>
    /// Returns the <see cref="AWIroh.Endpoint.Endpoint"/> stored in this router.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.Endpoint Endpoint()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_protocol_Router_endpoint(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Endpoint.Take(ref __r);
    }

    /// <summary>
    /// Checks if the router is already shutdown.
    /// </summary>
    public unsafe bool IsShutdown()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_protocol_Router_is_shutdown(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Shuts down the accept loop cleanly.
    /// </summary>
    /// <remarks>
    /// <para>
    /// When this function returns, all <c>ProtocolHandler</c>s will be shutdown and <c>Endpoint::close</c> will have been called.
    /// </para>
    /// <para>
    /// If already shutdown, it returns <c>Ok</c>.
    /// </para>
    /// <para>
    /// If some <c>ProtocolHandler</c> panicked in the accept loop, this will propagate that panic into the result here.
    /// </para>
    /// </remarks>
    public unsafe global::System.Threading.Tasks.Task Shutdown(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<object?>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Unit_awiroh_String*)__r;
            IrohSys.Take_awiroh_Result_awiroh_Unit_awiroh_String(ref __v);
            return null;
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.iroh_protocol_Router_shutdown(Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    public unsafe global::AWIroh.Protocol.Router Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_protocol_Router_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Protocol.Router.Take(ref __r);
    }
}

/// <summary>
/// Builder for creating a <see cref="AWIroh.Protocol.Router"/> for accepting protocols.
/// </summary>
public sealed unsafe partial class RouterBuilder : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

}

