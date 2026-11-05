#pragma warning disable CS1591

namespace AWIroh.Dns;

public static unsafe partial class Module
{
    /// <summary>
    /// The n0 address lookup DNS origin, for production.
    /// </summary>
    public const string N0DnsEndpointOriginProd = IrohSys.iroh_dns_N0_DNS_ENDPOINT_ORIGIN_PROD;

    /// <summary>
    /// The n0 address lookup DNS origin, for testing.
    /// </summary>
    public const string N0DnsEndpointOriginStaging = IrohSys.iroh_dns_N0_DNS_ENDPOINT_ORIGIN_STAGING;

    /// <summary>
    /// Default DNS query timeout.
    /// </summary>
    public static readonly global::System.TimeSpan DnsTimeout = IrohSys.ToTimeSpan(IrohSys.iroh_dns_DNS_TIMEOUT);
}

/// <summary>
/// Error returned when a staggered call fails.
/// </summary>
public sealed unsafe partial class StaggeredError : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal StaggeredError(IrohSys.iroh_dns_StaggeredError* handle)
    {
        this.handle = (nint)handle;
    }

    ~StaggeredError()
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
            IrohSys.iroh_dns_StaggeredError_free((IrohSys.iroh_dns_StaggeredError*)h);
    }

    internal IrohSys.iroh_dns_StaggeredError* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(StaggeredError));
            return (IrohSys.iroh_dns_StaggeredError*)h;
        }
    }

    internal IrohSys.iroh_dns_StaggeredError* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This StaggeredError is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(StaggeredError));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_dns_StaggeredError*)h;
    }

    internal static global::AWIroh.Dns.StaggeredError Take(ref IrohSys.iroh_dns_StaggeredError* p)
    {
        var r = new global::AWIroh.Dns.StaggeredError(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Dns.StaggeredError Borrow(IrohSys.iroh_dns_StaggeredError* p)
    {
        var r = new global::AWIroh.Dns.StaggeredError(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    public override unsafe string ToString()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_dns_StaggeredError_to_string(Ptr);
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
/// Builder for <see cref="AWIroh.Dns.DnsResolver"/>.
/// </summary>
public sealed unsafe partial class Builder : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal Builder(IrohSys.iroh_dns_Builder* handle)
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
            IrohSys.iroh_dns_Builder_free((IrohSys.iroh_dns_Builder*)h);
    }

    internal IrohSys.iroh_dns_Builder* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(Builder));
            return (IrohSys.iroh_dns_Builder*)h;
        }
    }

    internal IrohSys.iroh_dns_Builder* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This Builder is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(Builder));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_dns_Builder*)h;
    }

    internal static global::AWIroh.Dns.Builder Take(ref IrohSys.iroh_dns_Builder* p)
    {
        var r = new global::AWIroh.Dns.Builder(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Dns.Builder Borrow(IrohSys.iroh_dns_Builder* p)
    {
        var r = new global::AWIroh.Dns.Builder(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

}

