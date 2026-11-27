#pragma warning disable CS1591

namespace AWIroh.Tls;

/// <summary>
/// Configures the trusted CA root certificates for non-iroh TLS connections.
/// </summary>
/// <remarks>
/// <para>
/// These roots are used whenever iroh establishes standard TLS connections to external services, such as iroh relays, pkarr servers, or DNS-over-HTTPS resolvers.
/// </para>
/// <para>
/// The configured Certificate Authority (CA) roots are only used for verifying the validity of TLS certificates presented by those external services. These CAs don't need to be trusted for the integrity or authenticity of native iroh connections, which rely on iroh's own cryptographic authentication mechanisms.
/// </para>
/// </remarks>
public sealed unsafe partial class CaTlsConfig : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal CaTlsConfig(IrohSys.iroh_tls_CaTlsConfig* handle)
    {
        this.handle = (nint)handle;
    }

    ~CaTlsConfig()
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
            IrohSys.iroh_tls_CaTlsConfig_free((IrohSys.iroh_tls_CaTlsConfig*)h);
    }

    internal IrohSys.iroh_tls_CaTlsConfig* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(CaTlsConfig));
            return (IrohSys.iroh_tls_CaTlsConfig*)h;
        }
    }

    internal IrohSys.iroh_tls_CaTlsConfig* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This CaTlsConfig is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(CaTlsConfig));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_tls_CaTlsConfig*)h;
    }

    internal static global::AWIroh.Tls.CaTlsConfig Take(ref IrohSys.iroh_tls_CaTlsConfig* p)
    {
        var r = new global::AWIroh.Tls.CaTlsConfig(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.Tls.CaTlsConfig Borrow(IrohSys.iroh_tls_CaTlsConfig* p)
    {
        var r = new global::AWIroh.Tls.CaTlsConfig(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Uses a compiled-in copy of the root certificates trusted by Mozilla.
    /// </summary>
    /// <remarks>
    /// <para>
    /// See <c>WebpkiRoots</c> for details.
    /// </para>
    /// </remarks>
    public static unsafe global::AWIroh.Tls.CaTlsConfig Embedded()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_tls_CaTlsConfig_embedded();
        IrohSys.CheckPanic();
        return global::AWIroh.Tls.CaTlsConfig.Take(ref __r);
    }

    public unsafe global::AWIroh.Tls.CaTlsConfig Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_tls_CaTlsConfig_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.Tls.CaTlsConfig.Take(ref __r);
    }

    public static unsafe global::AWIroh.Tls.CaTlsConfig Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_tls_CaTlsConfig_default();
        IrohSys.CheckPanic();
        return global::AWIroh.Tls.CaTlsConfig.Take(ref __r);
    }
}

public unsafe partial struct TlsConfigError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        CryptoProviderNoInitialCipherSuite = IrohSys.iroh_tls_TlsConfigError_Tag.CryptoProviderNoInitialCipherSuite,
        CryptoProviderIncompatible = IrohSys.iroh_tls_TlsConfigError_Tag.CryptoProviderIncompatible,
    }

    public struct CryptoProviderNoInitialCipherSuiteBody
    {
        public string Source;
    }

    public struct CryptoProviderIncompatibleBody
    {
        public string Source;
    }

    public Kind Tag;

    public CryptoProviderNoInitialCipherSuiteBody CryptoProviderNoInitialCipherSuite;

    public CryptoProviderIncompatibleBody CryptoProviderIncompatible;

    internal static global::AWIroh.Tls.TlsConfigError Take(ref IrohSys.iroh_tls_TlsConfigError s)
    {
        var r = new global::AWIroh.Tls.TlsConfigError { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_tls_TlsConfigError_Tag.CryptoProviderNoInitialCipherSuite:
                r.CryptoProviderNoInitialCipherSuite.Source = IrohSys.ToManagedString(s.u.CryptoProviderNoInitialCipherSuite.source);
                break;
            case IrohSys.iroh_tls_TlsConfigError_Tag.CryptoProviderIncompatible:
                r.CryptoProviderIncompatible.Source = IrohSys.ToManagedString(s.u.CryptoProviderIncompatible.source);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_tls_TlsConfigError ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_tls_TlsConfigError { tag = (IrohSys.iroh_tls_TlsConfigError_Tag)Tag };
        switch (Tag)
        {
            case Kind.CryptoProviderNoInitialCipherSuite:
                s.u.CryptoProviderNoInitialCipherSuite.source = a.String(CryptoProviderNoInitialCipherSuite.Source);
                break;
            case Kind.CryptoProviderIncompatible:
                s.u.CryptoProviderIncompatible.source = a.String(CryptoProviderIncompatible.Source);
                break;
        }
        return s;
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.CryptoProviderNoInitialCipherSuite:
                return $"The configured crypto provider is missing support for TLS13_AES_128_GCM_SHA256, which is required for QUIC initial packets.";
            case Kind.CryptoProviderIncompatible:
                return $"The configured crypto provider is incompatible with iroh and QUIC encryption";
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        switch (Tag)
        {
            case Kind.CryptoProviderNoInitialCipherSuite:
                return new global::AWIroh.IrohException(CryptoProviderNoInitialCipherSuite.Source);
            case Kind.CryptoProviderIncompatible:
                return new global::AWIroh.IrohException(CryptoProviderIncompatible.Source);
        }
        return null;
    }
}
