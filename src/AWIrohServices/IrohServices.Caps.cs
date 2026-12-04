using IrohSys = global::AWIrohServices.IrohServicesSys;

#pragma warning disable CS1591

namespace AWIrohServices.Caps;

public static unsafe partial class Module
{
    /// <summary>
    /// Create an rcan token for the api access from a PEM-encoded OpenSSH ed25519 private key.
    /// </summary>
    public static unsafe global::AWIrohServices.ApiToken CreateApiTokenFromOpensshPem(string @pem, global::AWIroh.PublicKey @local_id, global::System.TimeSpan @max_age, global::AWIrohServices.Caps.Caps @capability)
    {
        using var __a = new IrohSys.Arena();
        var __a_pem = __a.String(@pem);
        var __r = IrohSys.iroh_services_caps_create_api_token_from_openssh_pem(&__a_pem, @local_id.inner, IrohSys.FromTimeSpan(@max_age), @capability.Release());
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_services_ApiToken_ptr_iroh_services_caps_OpenSshKeyError_ptr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_services_ApiToken_ptr_iroh_services_caps_OpenSshKeyError_ptr(&__r);
        }
    }

    /// <summary>
    /// Create an rcan token that grants capabilities to a remote endpoint. The local endpoint is the issuer (granter), and the remote endpoint is the audience (grantee).
    /// </summary>
    public static unsafe global::AWIrohServices.ApiToken CreateGrantToken(global::AWIroh.SecretKey @local_secret, global::AWIroh.PublicKey @remote_id, global::System.TimeSpan @max_age, global::AWIrohServices.Caps.Caps @capability)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_caps_create_grant_token(@local_secret.Release(), @remote_id.inner, IrohSys.FromTimeSpan(@max_age), @capability.Release());
        IrohSys.CheckPanic();
        return global::AWIrohServices.ApiToken.Take(ref __r);
    }

    /// <summary>
    /// Create an rcan token for the api access from an iroh secret key
    /// </summary>
    public static unsafe global::AWIrohServices.ApiToken CreateApiTokenFromSecretKey(global::AWIroh.SecretKey @private_key, global::AWIroh.PublicKey @local_id, global::System.TimeSpan @max_age, global::AWIrohServices.Caps.Caps @capability)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_caps_create_api_token_from_secret_key(@private_key.Release(), @local_id.inner, IrohSys.FromTimeSpan(@max_age), @capability.Release());
        IrohSys.CheckPanic();
        return global::AWIrohServices.ApiToken.Take(ref __r);
    }
}

/// <summary>
/// Capabilities accepted by iroh-services.
/// </summary>
/// <remarks>
/// <para>
/// Construct a capability set with one of the provided methods. The underlying wire representation is private to this crate.
/// </para>
/// </remarks>
public sealed unsafe partial class Caps : global::System.IDisposable, global::System.IEquatable<global::AWIrohServices.Caps.Caps>
{
    private nint handle;
    private bool borrowed;

    internal Caps(IrohSys.iroh_services_caps_Caps* handle)
    {
        this.handle = (nint)handle;
    }

    ~Caps()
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
            IrohSys.iroh_services_caps_Caps_free((IrohSys.iroh_services_caps_Caps*)h);
    }

    internal IrohSys.iroh_services_caps_Caps* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(Caps));
            return (IrohSys.iroh_services_caps_Caps*)h;
        }
    }

    internal IrohSys.iroh_services_caps_Caps* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This Caps is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(Caps));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_services_caps_Caps*)h;
    }

    internal static global::AWIrohServices.Caps.Caps Take(ref IrohSys.iroh_services_caps_Caps* p)
    {
        var r = new global::AWIrohServices.Caps.Caps(p);
        p = null;
        return r;
    }

    internal static global::AWIrohServices.Caps.Caps Borrow(IrohSys.iroh_services_caps_Caps* p)
    {
        var r = new global::AWIrohServices.Caps.Caps(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Returns the capabilities granted by a shared API secret.
    /// </summary>
    public static unsafe global::AWIrohServices.Caps.Caps Client()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_caps_Caps_client();
        IrohSys.CheckPanic();
        return global::AWIrohServices.Caps.Caps.Take(ref __r);
    }

    /// <summary>
    /// Returns permission to use an iroh-services relay.
    /// </summary>
    public static unsafe global::AWIrohServices.Caps.Caps RelayUse()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_caps_Caps_relay_use();
        IrohSys.CheckPanic();
        return global::AWIrohServices.Caps.Caps.Take(ref __r);
    }

    /// <summary>
    /// Returns permission to request network diagnostics from an endpoint.
    /// </summary>
    public static unsafe global::AWIrohServices.Caps.Caps NetDiagnosticsGetAny()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_caps_Caps_net_diagnostics_get_any();
        IrohSys.CheckPanic();
        return global::AWIrohServices.Caps.Caps.Take(ref __r);
    }

    public bool Equals(global::AWIrohServices.Caps.Caps? other)
    {
        return other is not null && EqualsCore(other);
    }

    private unsafe bool EqualsCore(global::AWIrohServices.Caps.Caps @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_caps_Caps_eq(Ptr, __a.Keep(@other).Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    public unsafe global::AWIrohServices.Caps.Caps Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_caps_Caps_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIrohServices.Caps.Caps.Take(ref __r);
    }

    public override bool Equals(object? obj)
    {
        return obj is global::AWIrohServices.Caps.Caps other && Equals(other);
    }

    public static bool operator ==(global::AWIrohServices.Caps.Caps? left, global::AWIrohServices.Caps.Caps? right)
    {
        return left is null ? right is null : right is not null && left.Equals(right);
    }

    public static bool operator !=(global::AWIrohServices.Caps.Caps? left, global::AWIrohServices.Caps.Caps? right)
    {
        return !(left == right);
    }

    public override int GetHashCode()
    {
        return 0;
    }
}

/// <summary>
/// Error returned when a PEM string is not an unencrypted OpenSSH ed25519 private key.
/// </summary>
public sealed unsafe partial class OpenSshKeyError : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal OpenSshKeyError(IrohSys.iroh_services_caps_OpenSshKeyError* handle)
    {
        this.handle = (nint)handle;
    }

    ~OpenSshKeyError()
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
            IrohSys.iroh_services_caps_OpenSshKeyError_free((IrohSys.iroh_services_caps_OpenSshKeyError*)h);
    }

    internal IrohSys.iroh_services_caps_OpenSshKeyError* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(OpenSshKeyError));
            return (IrohSys.iroh_services_caps_OpenSshKeyError*)h;
        }
    }

    internal IrohSys.iroh_services_caps_OpenSshKeyError* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This OpenSshKeyError is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(OpenSshKeyError));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_services_caps_OpenSshKeyError*)h;
    }

    internal static global::AWIrohServices.Caps.OpenSshKeyError Take(ref IrohSys.iroh_services_caps_OpenSshKeyError* p)
    {
        var r = new global::AWIrohServices.Caps.OpenSshKeyError(p);
        p = null;
        return r;
    }

    internal static global::AWIrohServices.Caps.OpenSshKeyError Borrow(IrohSys.iroh_services_caps_OpenSshKeyError* p)
    {
        var r = new global::AWIrohServices.Caps.OpenSshKeyError(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Creates a new <see cref="AWIrohServices.Caps.OpenSshKeyError"/> error.
    /// </summary>
    public static unsafe global::AWIrohServices.Caps.OpenSshKeyError New(string @reason)
    {
        using var __a = new IrohSys.Arena();
        var __a_reason = __a.String(@reason);
        var __r = IrohSys.iroh_services_caps_OpenSshKeyError_new(&__a_reason);
        IrohSys.CheckPanic();
        return global::AWIrohServices.Caps.OpenSshKeyError.Take(ref __r);
    }

    public static unsafe global::AWIrohServices.Caps.OpenSshKeyError From(global::AWIrohServices.Caps.OpenSshKeyError @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_caps_OpenSshKeyError_from_0(@value.Release());
        IrohSys.CheckPanic();
        return global::AWIrohServices.Caps.OpenSshKeyError.Take(ref __r);
    }

    public override unsafe string ToString()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_caps_OpenSshKeyError_to_string(Ptr);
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
