using IrohSys = global::AWIrohServices.IrohServicesSys;

#pragma warning disable CS1591

namespace AWIrohServices.ApiSecret;

public static unsafe partial class Module
{
    /// <summary>
    /// The environment variable name this crate checks in builders for an API secret.
    /// </summary>
    public const string ApiSecretEnvVarName = IrohSys.iroh_services_api_secret_API_SECRET_ENV_VAR_NAME;
}

/// <summary>
/// The secret material used to connect your services.iroh.computer project. The value of these should be treated like any other API key: guard them carefully.
/// </summary>
public sealed unsafe partial class ApiSecret : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal ApiSecret(IrohSys.iroh_services_api_secret_ApiSecret* handle)
    {
        this.handle = (nint)handle;
    }

    ~ApiSecret()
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
            IrohSys.iroh_services_api_secret_ApiSecret_free((IrohSys.iroh_services_api_secret_ApiSecret*)h);
    }

    internal IrohSys.iroh_services_api_secret_ApiSecret* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(ApiSecret));
            return (IrohSys.iroh_services_api_secret_ApiSecret*)h;
        }
    }

    internal IrohSys.iroh_services_api_secret_ApiSecret* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This ApiSecret is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(ApiSecret));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_services_api_secret_ApiSecret*)h;
    }

    internal static global::AWIrohServices.ApiSecret.ApiSecret Take(ref IrohSys.iroh_services_api_secret_ApiSecret* p)
    {
        var r = new global::AWIrohServices.ApiSecret.ApiSecret(p);
        p = null;
        return r;
    }

    internal static global::AWIrohServices.ApiSecret.ApiSecret Borrow(IrohSys.iroh_services_api_secret_ApiSecret* p)
    {
        var r = new global::AWIrohServices.ApiSecret.ApiSecret(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Creates a new ticket.
    /// </summary>
    public static unsafe global::AWIrohServices.ApiSecret.ApiSecret New(global::AWIroh.SecretKey @secret, global::AWIroh.EndpointAddr @remote)
    {
        using var __a = new IrohSys.Arena();
        var __a_remote = @remote.ToSys(__a);
        var __r = IrohSys.iroh_services_api_secret_ApiSecret_new(@secret.Release(), &__a_remote);
        IrohSys.CheckPanic();
        return global::AWIrohServices.ApiSecret.ApiSecret.Take(ref __r);
    }

    /// <summary>
    /// Read an Api Secret from a given environment variable
    /// </summary>
    public static unsafe global::AWIrohServices.ApiSecret.ApiSecret FromEnvVar(string @env_var)
    {
        using var __a = new IrohSys.Arena();
        var __a_env_var = __a.String(@env_var);
        var __r = IrohSys.iroh_services_api_secret_ApiSecret_from_env_var(&__a_env_var);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_iroh_services_api_secret_FromEnvError(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_iroh_services_api_secret_FromEnvError(&__r);
        }
    }

    /// <summary>
    /// The <see cref="AWIroh.EndpointAddr"/> of the provider for this ticket.
    /// </summary>
    public unsafe global::AWIroh.EndpointAddr Addr()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_api_secret_ApiSecret_addr(Ptr);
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

    public unsafe global::AWIrohServices.ApiSecret.ApiSecret Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_api_secret_ApiSecret_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIrohServices.ApiSecret.ApiSecret.Take(ref __r);
    }

    public override unsafe string ToString()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_services_api_secret_ApiSecret_to_string(Ptr);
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

    public static unsafe global::AWIrohServices.ApiSecret.ApiSecret Parse(string @s)
    {
        using var __a = new IrohSys.Arena();
        var __a_s = __a.String(@s);
        var __r = IrohSys.iroh_services_api_secret_ApiSecret_from_str(&__a_s);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_awiroh_String(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_awiroh_String(&__r);
        }
    }
}

/// <summary>
/// Error returned by <c>ApiSecret.FromEnvVar</c>.
/// </summary>
public unsafe partial struct FromEnvError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        /// <summary>
        /// The environment variable is not set, or set to the empty string.
        /// </summary>
        NotSet = IrohSys.iroh_services_api_secret_FromEnvError_Tag.NotSet,
        /// <summary>
        /// The environment variable is set but does not hold an api secret.
        /// </summary>
        Invalid = IrohSys.iroh_services_api_secret_FromEnvError_Tag.Invalid,
    }

    public struct InvalidBody
    {
        public string Source;
    }

    public Kind Tag;

    /// <summary>
    /// The environment variable is set but does not hold an api secret.
    /// </summary>
    public InvalidBody Invalid;

    internal static global::AWIrohServices.ApiSecret.FromEnvError Take(ref IrohSys.iroh_services_api_secret_FromEnvError s)
    {
        var r = new global::AWIrohServices.ApiSecret.FromEnvError { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_services_api_secret_FromEnvError_Tag.Invalid:
                r.Invalid.Source = IrohSys.ToManagedString(s.u.Invalid.source);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_services_api_secret_FromEnvError ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_services_api_secret_FromEnvError { tag = (IrohSys.iroh_services_api_secret_FromEnvError_Tag)Tag };
        switch (Tag)
        {
            case Kind.Invalid:
                s.u.Invalid.source = a.String(Invalid.Source);
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.NotSet:
                return $"environment variable is not set";
            case Kind.Invalid:
                return $"environment variable does not hold a valid api secret";
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        switch (Tag)
        {
            case Kind.Invalid:
                return new global::AWIroh.IrohException(Invalid.Source);
        }
        return null;
    }
}
