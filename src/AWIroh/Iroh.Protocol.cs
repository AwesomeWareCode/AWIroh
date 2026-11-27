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

    internal RouterBuilder(IrohSys.iroh_protocol_RouterBuilder* handle)
    {
        this.handle = (nint)handle;
    }

    ~RouterBuilder()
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
            IrohSys.iroh_protocol_RouterBuilder_free((IrohSys.iroh_protocol_RouterBuilder*)h);
    }

    internal IrohSys.iroh_protocol_RouterBuilder* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(RouterBuilder));
            return (IrohSys.iroh_protocol_RouterBuilder*)h;
        }
    }

    internal IrohSys.iroh_protocol_RouterBuilder* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This RouterBuilder is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(RouterBuilder));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_protocol_RouterBuilder*)h;
    }

    internal static global::AWIroh.Protocol.RouterBuilder Take(ref IrohSys.iroh_protocol_RouterBuilder* p)
    {
        var r = new global::AWIroh.Protocol.RouterBuilder(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Protocol.RouterBuilder Borrow(IrohSys.iroh_protocol_RouterBuilder* p)
    {
        var r = new global::AWIroh.Protocol.RouterBuilder(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Creates a new router builder using given <see cref="AWIroh.Endpoint.Endpoint"/>.
    /// </summary>
    public static unsafe global::AWIroh.Protocol.RouterBuilder New(global::AWIroh.Endpoint.Endpoint @endpoint)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_protocol_RouterBuilder_new(@endpoint.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Protocol.RouterBuilder.Take(ref __r);
    }

    /// <summary>
    /// Sets a filter that decides whether to accept an incoming connection before the TLS handshake completes.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The filter is called with the raw <see cref="AWIroh.Endpoint.Incoming"/> for each connection attempt and returns an <see cref="AWIroh.Protocol.IncomingFilterOutcome"/> that determines what happens next.
    /// </para>
    /// <para>
    /// Implementers have full access to the <see cref="AWIroh.Endpoint.Incoming"/> and can use any of its methods (including <c>Incoming::decrypt</c>) to make their decision. Note that <c>decrypt()</c> is relatively expensive, so filters should reject based on cheaper signals (e.g. remote address) first.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Protocol.RouterBuilder IncomingFilter(global::System.Func<global::AWIroh.Endpoint.Incoming, global::AWIroh.Protocol.IncomingFilterOutcome> @filter)
    {
        using var __a = new IrohSys.Arena();
        var __a_filter = global::AWIroh.Closure_iroh_protocol_RouterBuilder_incoming_filter_filter.ToSys(@filter);
        var __r = IrohSys.iroh_protocol_RouterBuilder_incoming_filter(Release(), &__a_filter);
        IrohSys.CheckPanic();
        return global::AWIroh.Protocol.RouterBuilder.Take(ref __r);
    }

    /// <summary>
    /// Configures the router to accept the <c>ProtocolHandler</c> when receiving a connection with this <c>alpn</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <c>handler</c> can either be a type that implements <c>ProtocolHandler</c> or a <c>Box&lt;dyn DynProtocolHandler&gt;</c>.
    /// </para>
    /// <para>
    /// The protocols registered on the router are passed to <c>Endpoint.SetAlpns</c> in the order of the calls to <c>accept</c>. Ordering matters for protocol negotiation. When an incoming connection offers multiple ALPNs, the first matching ALPN will be chosen. This means that your preferred protocol should be registered first on the router builder.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.Protocol.RouterBuilder Accept(global::System.ReadOnlySpan<byte> @alpn, global::AWIroh.Protocol.ProtocolHandlerAdapter @handler)
    {
        using var __a = new IrohSys.Arena();
        var __a_handler = @handler.ToSys();
        fixed (byte* __a_alpn = @alpn)
        {
            var __r = IrohSys.iroh_protocol_RouterBuilder_accept_ProtocolHandlerAdapter(Release(), __a_alpn, (nuint)@alpn.Length, &__a_handler);
            IrohSys.CheckPanic();
            return global::AWIroh.Protocol.RouterBuilder.Take(ref __r);
        }
    }

    /// <summary>
    /// Returns the <see cref="AWIroh.Endpoint.Endpoint"/> stored in this builder.
    /// </summary>
    public unsafe global::AWIroh.Endpoint.Endpoint Endpoint()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_protocol_RouterBuilder_endpoint(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Endpoint.Endpoint.Take(ref __r);
    }

    /// <summary>
    /// Spawns an accept loop and returns a handle to it encapsulated as the <see cref="AWIroh.Protocol.Router"/>.
    /// </summary>
    public unsafe global::AWIroh.Protocol.Router Spawn()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_protocol_RouterBuilder_spawn(Release());
        IrohSys.CheckPanic();
        return global::AWIroh.Protocol.Router.Take(ref __r);
    }
}

/// <summary>
/// Verdict from a <c>IncomingFilter</c> for an incoming connection.
/// </summary>
/// <remarks>
/// <para>
/// The filter can accept the connection, send a retry token to validate the source address, actively refuse the connection, or silently drop it.
/// </para>
/// </remarks>
public enum IncomingFilterOutcome : uint
{
    /// <summary>
    /// Accept the connection.
    /// </summary>
    Accept = IrohSys.iroh_protocol_IncomingFilterOutcome.Accept,
    /// <summary>
    /// Tell the remote to retry with a token (a QUIC <c>RETRY</c> packet).
    /// </summary>
    /// <remarks>
    /// <para>
    /// What this does depends on the connection type:
    /// </para>
    /// <list type="bullet">
    /// <item><description>**Direct (UDP) connections**: this is QUIC source address validation. If the socket address was spoofed, the retry token is sent to the spoofed address, so we never hear from the attacker again. If the address was real, the client repeats the connection attempt with the token, and the next <see cref="AWIroh.Endpoint.Incoming"/> for that flow has <c>Incoming::remote_addr_validated</c> set to <c>true</c>. The token is bound to the source address.</description></item>
    /// </list>
    /// <list type="bullet">
    /// <item><description>**Relay connections**: there is no source address to validate (the relay already vouches for the packet origin), so the "validation" itself has no security meaning. However, the retry still imposes a real cost on the client: an extra round trip through the relay plus the work of sending a fresh ClientHello with the token. This filters out adversarial clients that don't bother to handle retry tokens, and adds latency before we get to the more expensive part of the handshake. The next <see cref="AWIroh.Endpoint.Incoming"/> for that flow will also have <c>Incoming::remote_addr_validated</c> set to <c>true</c>, but again, that just means the client cooperated with the retry.</description></item>
    /// </list>
    /// <para>
    /// In short: for direct connections, <c>Retry</c> is address validation; for relay connections, it is a cost-imposition mechanism.
    /// </para>
    /// </remarks>
    Retry = IrohSys.iroh_protocol_IncomingFilterOutcome.Retry,
    /// <summary>
    /// Actively refuse the connection. The remote will receive a CONNECTION_REFUSED error immediately.
    /// </summary>
    Reject = IrohSys.iroh_protocol_IncomingFilterOutcome.Reject,
    /// <summary>
    /// Ignore the connection entirely. The remote gets no response and will eventually time out.
    /// </summary>
    Ignore = IrohSys.iroh_protocol_IncomingFilterOutcome.Ignore,
}

public unsafe partial struct AcceptError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        Connecting = IrohSys.iroh_protocol_AcceptError_Tag.Connecting,
        Connection = IrohSys.iroh_protocol_AcceptError_Tag.Connection,
        MissingRemoteEndpointId = IrohSys.iroh_protocol_AcceptError_Tag.MissingRemoteEndpointId,
        NotAllowed = IrohSys.iroh_protocol_AcceptError_Tag.NotAllowed,
        User = IrohSys.iroh_protocol_AcceptError_Tag.User,
    }

    public struct ConnectingBody
    {
        public global::AWIroh.Endpoint.ConnectingError Source;
    }

    public struct ConnectionBody
    {
        public global::AWIroh.Endpoint.ConnectionError Source;
    }

    public struct MissingRemoteEndpointIdBody
    {
        public global::AWIroh.Endpoint.RemoteEndpointIdError Source;
    }

    public struct UserBody
    {
        public string Source;
    }

    public Kind Tag;

    public ConnectingBody Connecting;

    public ConnectionBody Connection;

    public MissingRemoteEndpointIdBody MissingRemoteEndpointId;

    public UserBody User;

    internal static global::AWIroh.Protocol.AcceptError Take(ref IrohSys.iroh_protocol_AcceptError s)
    {
        var r = new global::AWIroh.Protocol.AcceptError { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_protocol_AcceptError_Tag.Connecting:
                r.Connecting.Source = global::AWIroh.Endpoint.ConnectingError.Take(ref s.u.Connecting.source);
                break;
            case IrohSys.iroh_protocol_AcceptError_Tag.Connection:
                r.Connection.Source = global::AWIroh.Endpoint.ConnectionError.Take(ref s.u.Connection.source);
                break;
            case IrohSys.iroh_protocol_AcceptError_Tag.MissingRemoteEndpointId:
                r.MissingRemoteEndpointId.Source = global::AWIroh.Endpoint.RemoteEndpointIdError.Take(ref s.u.MissingRemoteEndpointId.source);
                break;
            case IrohSys.iroh_protocol_AcceptError_Tag.User:
                r.User.Source = IrohSys.ToManagedString(s.u.User.source);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_protocol_AcceptError ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_protocol_AcceptError { tag = (IrohSys.iroh_protocol_AcceptError_Tag)Tag };
        switch (Tag)
        {
            case Kind.Connecting:
                s.u.Connecting.source = Connecting.Source.ToSys(a);
                break;
            case Kind.Connection:
                s.u.Connection.source = Connection.Source.ToSys(a);
                break;
            case Kind.MissingRemoteEndpointId:
                s.u.MissingRemoteEndpointId.source = a.Keep(MissingRemoteEndpointId.Source).Ptr;
                break;
            case Kind.User:
                s.u.User.source = a.String(User.Source);
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.Connecting:
                return Connecting.Source.ToString()!;
            case Kind.Connection:
                return Connection.Source.ToString()!;
            case Kind.MissingRemoteEndpointId:
                return MissingRemoteEndpointId.Source.ToString()!;
            case Kind.NotAllowed:
                return $"Not allowed.";
            case Kind.User:
                return User.Source.ToString()!;
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        switch (Tag)
        {
            case Kind.Connecting:
                return global::AWIroh.IrohException.From(Connecting.Source);
            case Kind.Connection:
                return global::AWIroh.IrohException.From(Connection.Source);
            case Kind.MissingRemoteEndpointId:
                return new global::AWIroh.IrohException<global::AWIroh.Endpoint.RemoteEndpointIdError>(MissingRemoteEndpointId.Source, MissingRemoteEndpointId.Source.ToString()!);
            case Kind.User:
                return new global::AWIroh.IrohException(User.Source);
        }
        return null;
    }

    public static unsafe global::AWIroh.Protocol.AcceptError From(global::AWIroh.Endpoint.RemoteEndpointIdError @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_protocol_AcceptError_from_3(@value.Release());
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.Protocol.AcceptError.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_protocol_AcceptError(&__r);
        }
    }

    public static unsafe global::AWIroh.Protocol.AcceptError From(global::AWIroh.Endpoint.ClosedStream @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_protocol_AcceptError_from_6(@value.Release());
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.Protocol.AcceptError.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_protocol_AcceptError(&__r);
        }
    }
}

/// <summary>
/// Handler for incoming connections.
/// </summary>
/// <remarks>
/// <para>
/// A router accepts connections for arbitrary ALPN protocols.
/// </para>
/// <para>
/// With this trait, you can handle incoming connections for any protocol.
/// </para>
/// <para>
/// Implement this trait on a struct that should handle incoming connections. The protocol handler must then be registered on the endpoint for an ALPN protocol with <c>RouterBuilder.Accept</c>.
/// </para>
/// <para>
/// See the module documentation for an example.
/// </para>
/// </remarks>
public interface ProtocolHandler
{
    /// <summary>
    /// Optional interception point to handle the <c>Accepting</c> state.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Can be implemented as <c>async fn on_accepting(&amp;self, accepting: Accepting) -&gt; Result&lt;Connection&gt;</c>.
    /// </para>
    /// <para>
    /// Typically, this method is used as an early interception point to accept or reject a connection.
    /// </para>
    /// <para>
    /// However, this method can also be used to implement the accept side of a 0-RTT connection.
    /// </para>
    /// <para>
    /// <b>0-RTT</b>
    /// </para>
    /// <para>
    /// <c>ProtocolHandler::on_accepting</c> allows you to take over the connection state machine early in the handshake processes, by calling <c>Accepting.Into0rtt</c>.
    /// </para>
    /// <para>
    /// When working with 0-RTT, you may want to implement all of your protocol logic in <c>on_accepting</c>. This is fine because <c>on_accepting</c> can handle long-running processes. In this case, the <c>ProtocolHandler.Accept</c> method can simply return <c>Ok(())</c>.
    /// </para>
    /// </remarks>
    global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.Connection> OnAccepting(global::AWIroh.Endpoint.Accepting @accepting, global::System.Threading.CancellationToken cancellationToken) => global::AWIroh.Protocol.ProtocolHandlerAdapter.DefaultOnAccepting(@accepting, cancellationToken);

    /// <summary>
    /// Handle an incoming connection.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Can be implemented as <c>async fn accept(&amp;self, connection: Connection) -&gt; Result&lt;()&gt;</c>.
    /// </para>
    /// <para>
    /// The returned future runs on a freshly spawned tokio task so it can be long-running. Once <c>accept()</c> returns, the connection is dropped. This means that it will be closed if there are no other clones of the connection.  If there is a protocol error, you can use <c>Connection.Close</c> to send an error code to the remote peer. Returning an <c>Err&lt;AcceptError&gt;</c> will also drop the connection and log a warning, but no dedicated error code will be sent to the peer, so it's recommended to explicitly close the connection within your accept handler.
    /// </para>
    /// <para>
    /// When <c>Router.Shutdown</c> is called, no further connections will be accepted, and the futures returned by <c>accept</c> will be aborted after the future returned from <c>ProtocolHandler.Shutdown</c> completes.
    /// </para>
    /// </remarks>
    global::System.Threading.Tasks.Task Accept(global::AWIroh.Endpoint.Connection @connection, global::System.Threading.CancellationToken cancellationToken);

    /// <summary>
    /// Called when the router shuts down.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Can be implemented as <c>async fn shutdown(&amp;self)</c>.
    /// </para>
    /// <para>
    /// This is called from <c>Router.Shutdown</c>. The returned future is awaited before the router closes the endpoint.
    /// </para>
    /// </remarks>
    global::System.Threading.Tasks.Task Shutdown(global::System.Threading.CancellationToken cancellationToken) => global::AWIroh.Protocol.ProtocolHandlerAdapter.DefaultShutdown(cancellationToken);
}

public sealed unsafe class ProtocolHandlerAdapter
{
    public ProtocolHandlerAdapter(global::AWIroh.Protocol.ProtocolHandler implementation)
    {
        Implementation = implementation ?? throw new global::System.ArgumentNullException(nameof(implementation));
    }

    public global::AWIroh.Protocol.ProtocolHandler Implementation { get; }

    internal IrohSys.iroh_protocol_ProtocolHandler_VTable ToSys()
    {
        return new IrohSys.iroh_protocol_ProtocolHandler_VTable
        {
            user = IrohSys.Callbacks.NewUser(Implementation),
            drop = &IrohSys.Callbacks.Drop,
            on_accepting = &Cb_OnAccepting,
            accept = &Cb_Accept,
            shutdown = &Cb_Shutdown,
        };
    }

    public static unsafe global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.Connection> DefaultOnAccepting(global::AWIroh.Endpoint.Accepting @accepting, global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.Connection>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_iroh_endpoint_Connection_ptr_iroh_protocol_AcceptError*)__r;
            return IrohSys.Take_awiroh_Result_iroh_endpoint_Connection_ptr_iroh_protocol_AcceptError(ref __v);
        }, cancellationToken);
        __op.Start(IrohSys.iroh_protocol_ProtocolHandler_default_on_accepting(@accepting.Release(), &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_OnAccepting(void* user, IrohSys.iroh_endpoint_Accepting** accepting, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.Protocol.ProtocolHandler>(user);
            ref var __accepting_raw = ref *accepting;
            var __accepting = global::AWIroh.Endpoint.Accepting.Take(ref __accepting_raw);
            return IrohSys.Callbacks.Async<global::AWIroh.Endpoint.Connection>(__reply, true, __ct => __impl.OnAccepting(__accepting, __ct), &Ok_OnAccepting);
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, true, __e);
            return null;
        }
    }

    private static void Ok_OnAccepting(nint reply, global::AWIroh.Endpoint.Connection v)
    {
        IrohSys.awiroh_reply((void*)reply, IrohSys.AWIROH_REPLY_OK, v.Release(), null);
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_Accept(void* user, IrohSys.iroh_endpoint_Connection** connection, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.Protocol.ProtocolHandler>(user);
            ref var __connection_raw = ref *connection;
            var __connection = global::AWIroh.Endpoint.Connection.Take(ref __connection_raw);
            return IrohSys.Callbacks.Async(__reply, true, __ct => __impl.Accept(__connection, __ct));
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, true, __e);
            return null;
        }
    }

    public static unsafe global::System.Threading.Tasks.Task DefaultShutdown(global::System.Threading.CancellationToken cancellationToken = default)
    {
        using var __a = new IrohSys.Arena();
        var __op = new IrohSys.Pending<object?>(static __r =>
        {
            return null;
        }, cancellationToken);
        __op.Start(IrohSys.iroh_protocol_ProtocolHandler_default_shutdown(&IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_Shutdown(void* user, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.Protocol.ProtocolHandler>(user);
            return IrohSys.Callbacks.Async(__reply, false, __ct => __impl.Shutdown(__ct));
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, false, __e);
            return null;
        }
    }
}
