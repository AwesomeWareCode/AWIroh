#pragma warning disable CS1591

namespace AWIroh;

public static unsafe partial class Module
{
    /// <summary>
    /// The maximum amount of time, in seconds, the net_report will spend gathering a single report.
    /// </summary>
    public const ulong NetReportTimeout = IrohSys.iroh_NET_REPORT_TIMEOUT;
}

/// <summary>
/// A secret key.
/// </summary>
public sealed unsafe partial class SecretKey : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal SecretKey(IrohSys.iroh_SecretKey* handle)
    {
        this.handle = (nint)handle;
    }

    ~SecretKey()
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
            IrohSys.iroh_SecretKey_free((IrohSys.iroh_SecretKey*)h);
    }

    internal IrohSys.iroh_SecretKey* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(SecretKey));
            return (IrohSys.iroh_SecretKey*)h;
        }
    }

    internal IrohSys.iroh_SecretKey* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This SecretKey is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(SecretKey));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_SecretKey*)h;
    }

    internal static global::AWIroh.SecretKey Take(ref IrohSys.iroh_SecretKey* p)
    {
        var r = new global::AWIroh.SecretKey(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.SecretKey Borrow(IrohSys.iroh_SecretKey* p)
    {
        var r = new global::AWIroh.SecretKey(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// The public key of this <see cref="AWIroh.SecretKey"/>.
    /// </summary>
    public unsafe global::AWIroh.PublicKey Public()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_SecretKey_public(Ptr);
        IrohSys.CheckPanic();
        return new global::AWIroh.PublicKey(__r);
    }

    /// <summary>
    /// Generate a new <see cref="AWIroh.SecretKey"/> with a randomness generator.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This uses the default random number generator from the <c>rand</c> crate. If you want to customize how the randomness is generated, use <c>FromBytes</c> instead and generate the 32 bytes yourself:
    /// </para>
    /// <code>
    /// // Create a random number generator.
    /// let mut rng = rand::rng();
    /// // Use it to generate the 32 bytes that make up a secret key.
    /// let secret_key = SecretKey::from_bytes(&amp;rng.random());
    /// </code>
    /// </remarks>
    public static unsafe global::AWIroh.SecretKey Generate()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_SecretKey_generate();
        IrohSys.CheckPanic();
        return global::AWIroh.SecretKey.Take(ref __r);
    }

    /// <summary>
    /// Sign the given message and return a digital signature
    /// </summary>
    public unsafe global::AWIroh.Signature Sign(global::System.ReadOnlySpan<byte> @msg)
    {
        using var __a = new IrohSys.Arena();
        fixed (byte* __a_msg = @msg)
        {
            var __r = IrohSys.iroh_SecretKey_sign(Ptr, __a_msg, (nuint)@msg.Length);
            IrohSys.CheckPanic();
            return new global::AWIroh.Signature(__r);
        }
    }

    /// <summary>
    /// Convert this to the bytes representing the secret part. The public part can always be recovered.
    /// </summary>
    public unsafe byte[] ToBytes()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_SecretKey_to_bytes(Ptr);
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
    /// Create a secret key from its byte representation.
    /// </summary>
    public static unsafe global::AWIroh.SecretKey FromBytes(byte[] @bytes)
    {
        using var __a = new IrohSys.Arena();
        if (@bytes.Length != 32) throw new global::System.ArgumentException("expected 32 bytes", nameof(@bytes));
        fixed (byte* __a_bytes = @bytes)
        {
            var __r = IrohSys.iroh_SecretKey_from_bytes(__a_bytes);
            IrohSys.CheckPanic();
            return global::AWIroh.SecretKey.Take(ref __r);
        }
    }

    public unsafe global::AWIroh.SecretKey Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_SecretKey_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.SecretKey.Take(ref __r);
    }

    public static unsafe global::AWIroh.SecretKey Parse(string @s)
    {
        using var __a = new IrohSys.Arena();
        var __a_s = __a.String(@s);
        var __r = IrohSys.iroh_SecretKey_from_str(&__a_s);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_SecretKey_ptr_iroh_KeyParsingError(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_SecretKey_ptr_iroh_KeyParsingError(&__r);
        }
    }

    public static unsafe global::AWIroh.SecretKey From(byte[] @value)
    {
        using var __a = new IrohSys.Arena();
        if (@value.Length != 32) throw new global::System.ArgumentException("expected 32 bytes", nameof(@value));
        fixed (byte* __a_value = @value)
        {
            var __r = IrohSys.iroh_SecretKey_from_0(__a_value);
            IrohSys.CheckPanic();
            return global::AWIroh.SecretKey.Take(ref __r);
        }
    }

    public static unsafe global::AWIroh.SecretKey TryFrom(global::System.ReadOnlySpan<byte> @value)
    {
        using var __a = new IrohSys.Arena();
        fixed (byte* __a_value = @value)
        {
            var __r = IrohSys.iroh_SecretKey_try_from_0(__a_value, (nuint)@value.Length);
            IrohSys.CheckPanic();
            try
            {
                return IrohSys.Take_awiroh_Result_iroh_SecretKey_ptr_iroh_KeyParsingError(ref __r);
            }
            finally
            {
                IrohSys.awiroh_drop_awiroh_Result_iroh_SecretKey_ptr_iroh_KeyParsingError(&__r);
            }
        }
    }
}

/// <summary>
/// A URL identifying a relay server.
/// </summary>
/// <remarks>
/// <para>
/// It is cheaply clonable, as the underlying type is wrapped into an <c>Arc</c>.  The main type under the hood though is <c>Url</c>.
/// </para>
/// <para>
/// To create a <see cref="AWIroh.RelayUrl"/> use the <c>From&lt;Url&gt;</c> implementation.  It adds a trailing <c>/</c> to a path that lacks one, so the relay's own paths are joined under it: <c>https://example.com/prefix</c> becomes <c>https://example.com/prefix/</c>.  Deserialising goes through it too.
/// </para>
/// <para>
/// It is encouraged to use a fully-qualified DNS domain name in the URL.  Meaning a DNS name which ends in a <c>.</c>, e.g, in <c>relay.example.com.</c>.  Otherwise the DNS resolution of your local host or network could interpret the DNS name as relative and in some configurations might cause additional delays or even connection problems.
/// </para>
/// </remarks>
public sealed unsafe partial class RelayUrl : global::System.IDisposable, global::System.IComparable<global::AWIroh.RelayUrl>, global::System.IEquatable<global::AWIroh.RelayUrl>
{
    private nint handle;
    private bool borrowed;

    internal RelayUrl(IrohSys.iroh_RelayUrl* handle)
    {
        this.handle = (nint)handle;
    }

    ~RelayUrl()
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
            IrohSys.iroh_RelayUrl_free((IrohSys.iroh_RelayUrl*)h);
    }

    internal IrohSys.iroh_RelayUrl* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(RelayUrl));
            return (IrohSys.iroh_RelayUrl*)h;
        }
    }

    internal IrohSys.iroh_RelayUrl* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This RelayUrl is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(RelayUrl));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_RelayUrl*)h;
    }

    internal static global::AWIroh.RelayUrl Take(ref IrohSys.iroh_RelayUrl* p)
    {
        var r = new global::AWIroh.RelayUrl(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.RelayUrl Borrow(IrohSys.iroh_RelayUrl* p)
    {
        var r = new global::AWIroh.RelayUrl(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Returns the canonical form of this URL used in relay handshake signatures.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Equivalent spellings map to the same string: <c>ws</c>/<c>wss</c> become <c>http</c>/<c>https</c>, default ports, userinfo, query, and fragment are dropped, a single trailing dot is stripped from domains, and the path ends with <c>/</c>. Returns <c>None</c> for unsupported schemes or missing/invalid hosts.
    /// </para>
    /// <para>
    /// Use this only for signing and comparing relay URLs, not for dialing: stripping a trailing dot changes DNS resolution.
    /// </para>
    /// </remarks>
    public unsafe string? SignatureCanonical()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayUrl_signature_canonical(Ptr);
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

    public unsafe global::AWIroh.RelayUrl Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayUrl_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.RelayUrl.Take(ref __r);
    }

    public override unsafe string ToString()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayUrl_to_string(Ptr);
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

    public bool Equals(global::AWIroh.RelayUrl? other)
    {
        return other is not null && EqualsCore(other);
    }

    private unsafe bool EqualsCore(global::AWIroh.RelayUrl @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayUrl_eq(Ptr, __a.Keep(@other).Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    public int CompareTo(global::AWIroh.RelayUrl? other)
    {
        return other is null ? 1 : CompareToCore(other);
    }

    private unsafe sbyte CompareToCore(global::AWIroh.RelayUrl @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayUrl_cmp(Ptr, __a.Keep(@other).Ptr);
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
        var __r = IrohSys.iroh_RelayUrl_hash(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    public static unsafe global::AWIroh.RelayUrl From(string @value)
    {
        using var __a = new IrohSys.Arena();
        var __a_value = __a.String(@value);
        var __r = IrohSys.iroh_RelayUrl_from_0(&__a_value);
        IrohSys.CheckPanic();
        return global::AWIroh.RelayUrl.Take(ref __r);
    }

    public static unsafe global::AWIroh.RelayUrl Parse(string @s)
    {
        using var __a = new IrohSys.Arena();
        var __a_s = __a.String(@s);
        var __r = IrohSys.iroh_RelayUrl_from_str(&__a_s);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_RelayUrl_ptr_iroh_RelayUrlParseError_ptr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_RelayUrl_ptr_iroh_RelayUrlParseError_ptr(&__r);
        }
    }

    public static unsafe global::AWIroh.RelayUrl From(global::AWIroh.RelayUrl @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayUrl_from_1(@value.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.RelayUrl.Take(ref __r);
    }

    public override bool Equals(object? obj)
    {
        return obj is global::AWIroh.RelayUrl other && Equals(other);
    }

    public static bool operator ==(global::AWIroh.RelayUrl? left, global::AWIroh.RelayUrl? right)
    {
        return left is null ? right is null : right is not null && left.Equals(right);
    }

    public static bool operator !=(global::AWIroh.RelayUrl? left, global::AWIroh.RelayUrl? right)
    {
        return !(left == right);
    }
}

/// <summary>
/// Can occur when parsing a string into a <see cref="AWIroh.RelayUrl"/>.
/// </summary>
public sealed unsafe partial class RelayUrlParseError : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal RelayUrlParseError(IrohSys.iroh_RelayUrlParseError* handle)
    {
        this.handle = (nint)handle;
    }

    ~RelayUrlParseError()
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
            IrohSys.iroh_RelayUrlParseError_free((IrohSys.iroh_RelayUrlParseError*)h);
    }

    internal IrohSys.iroh_RelayUrlParseError* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(RelayUrlParseError));
            return (IrohSys.iroh_RelayUrlParseError*)h;
        }
    }

    internal IrohSys.iroh_RelayUrlParseError* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This RelayUrlParseError is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(RelayUrlParseError));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_RelayUrlParseError*)h;
    }

    internal static global::AWIroh.RelayUrlParseError Take(ref IrohSys.iroh_RelayUrlParseError* p)
    {
        var r = new global::AWIroh.RelayUrlParseError(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.RelayUrlParseError Borrow(IrohSys.iroh_RelayUrlParseError* p)
    {
        var r = new global::AWIroh.RelayUrlParseError(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    public static unsafe global::AWIroh.RelayUrlParseError From(global::AWIroh.RelayUrlParseError @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayUrlParseError_from_0(@value.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.RelayUrlParseError.Take(ref __r);
    }

    public override unsafe string ToString()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayUrlParseError_to_string(Ptr);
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
/// Verification of a signature failed.
/// </summary>
public sealed unsafe partial class SignatureError : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal SignatureError(IrohSys.iroh_SignatureError* handle)
    {
        this.handle = (nint)handle;
    }

    ~SignatureError()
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
            IrohSys.iroh_SignatureError_free((IrohSys.iroh_SignatureError*)h);
    }

    internal IrohSys.iroh_SignatureError* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(SignatureError));
            return (IrohSys.iroh_SignatureError*)h;
        }
    }

    internal IrohSys.iroh_SignatureError* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This SignatureError is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(SignatureError));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_SignatureError*)h;
    }

    internal static global::AWIroh.SignatureError Take(ref IrohSys.iroh_SignatureError* p)
    {
        var r = new global::AWIroh.SignatureError(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.SignatureError Borrow(IrohSys.iroh_SignatureError* p)
    {
        var r = new global::AWIroh.SignatureError(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Creates a new <see cref="AWIroh.SignatureError"/> error.
    /// </summary>
    public static unsafe global::AWIroh.SignatureError New()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_SignatureError_new();
        IrohSys.CheckPanic();
        return global::AWIroh.SignatureError.Take(ref __r);
    }

    public static unsafe global::AWIroh.SignatureError From(global::AWIroh.SignatureError @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_SignatureError_from_0(@value.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.SignatureError.Take(ref __r);
    }

    public override unsafe string ToString()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_SignatureError_to_string(Ptr);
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
/// List of relay server configurations to be used in an iroh endpoint.
/// </summary>
/// <remarks>
/// <para>
/// A <see cref="AWIroh.RelayMap"/> can be constructed from an iterator of <see cref="AWIroh.RelayConfig"/> or <see cref="AWIroh.RelayUrl"/><c>, or by creating an empty relay map with [</c>RelayMap::empty<c>] and then adding entries with [</c>RelayMap::insert`].
/// </para>
/// <para>
/// Example:
/// </para>
/// <code>
/// let relay1 = RelayUrl::from_str("https://relay1.example.org").unwrap();
/// let relay2 = RelayUrl::from_str("https://relay2.example.org").unwrap();
/// let map = RelayMap::from_iter(vec![relay1, relay2]);
/// </code>
/// </remarks>
public sealed unsafe partial class RelayMap : global::System.IDisposable, global::System.IEquatable<global::AWIroh.RelayMap>
{
    private nint handle;
    private bool borrowed;

    internal RelayMap(IrohSys.iroh_RelayMap* handle)
    {
        this.handle = (nint)handle;
    }

    ~RelayMap()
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
            IrohSys.iroh_RelayMap_free((IrohSys.iroh_RelayMap*)h);
    }

    internal IrohSys.iroh_RelayMap* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(RelayMap));
            return (IrohSys.iroh_RelayMap*)h;
        }
    }

    internal IrohSys.iroh_RelayMap* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This RelayMap is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(RelayMap));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_RelayMap*)h;
    }

    internal static global::AWIroh.RelayMap Take(ref IrohSys.iroh_RelayMap* p)
    {
        var r = new global::AWIroh.RelayMap(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.RelayMap Borrow(IrohSys.iroh_RelayMap* p)
    {
        var r = new global::AWIroh.RelayMap(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Creates an empty relay map.
    /// </summary>
    public static unsafe global::AWIroh.RelayMap Empty()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayMap_empty();
        IrohSys.CheckPanic();
        return global::AWIroh.RelayMap.Take(ref __r);
    }

    /// <summary>
    /// Creates a <see cref="AWIroh.RelayMap"/> from an iterator.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The conversion from a URL to a <see cref="AWIroh.RelayConfig"/> is done the same as when parsing it directly, which means it is assumed to run QUIC on default settings as defined in <c>RelayQuicConfig.Default</c>.
    /// </para>
    /// <para>
    /// <b>Example</b>
    /// </para>
    /// <code>
    /// let map =
    ///     RelayMap::try_from_iter(["https://relay_0.cool.com", "https://relay_1.cool.com"]).unwrap();
    /// </code>
    /// </remarks>
    public static unsafe global::AWIroh.RelayMap TryFromIter(string[] @urls)
    {
        using var __a = new IrohSys.Arena();
        var __a_urls = IrohSys.ToSys_awiroh_Vec_awiroh_String(@urls, __a);
        var __r = IrohSys.iroh_RelayMap_try_from_iter(&__a_urls);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_RelayMap_ptr_iroh_RelayUrlParseError_ptr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_RelayMap_ptr_iroh_RelayUrlParseError_ptr(&__r);
        }
    }

    /// <summary>
    /// Returns <c>true</c> if a relay with <c>url</c> is contained in this this relay map.
    /// </summary>
    public unsafe bool Contains(global::AWIroh.RelayUrl @url)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayMap_contains(Ptr, __a.Keep(@url).Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Returns the config for a relay.
    /// </summary>
    public unsafe global::AWIroh.RelayConfig? Get(global::AWIroh.RelayUrl @url)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayMap_get(Ptr, __a.Keep(@url).Ptr);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Option_iroh_RelayConfig(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Option_iroh_RelayConfig(&__r);
        }
    }

    /// <summary>
    /// Returns the number of relays in this relay map.
    /// </summary>
    public unsafe nuint Len()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayMap_len(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Returns <c>true</c> if this relay map is empty.
    /// </summary>
    public unsafe bool IsEmpty()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayMap_is_empty(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Removes an existing relay by its URL.
    /// </summary>
    public unsafe global::AWIroh.RelayConfig? Remove(global::AWIroh.RelayUrl @url)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayMap_remove(Ptr, __a.Keep(@url).Ptr);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Option_iroh_RelayConfig(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Option_iroh_RelayConfig(&__r);
        }
    }

    /// <summary>
    /// Extends this <c>RelayMap</c> with another one.
    /// </summary>
    public unsafe void Extend(global::AWIroh.RelayMap @other)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_RelayMap_extend(Ptr, __a.Keep(@other).Ptr);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Sets an authorization token for all relays configured in this relay map.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This applies <c>RelayConfig.WithAuthToken</c> to all current entries in this relay map. Any entries added to this relay map *after* calling this will not have the token set.
    /// </para>
    /// <para>
    /// See <c>RelayConfig.WithAuthToken</c> for details.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.RelayMap WithAuthToken(string @auth_token)
    {
        using var __a = new IrohSys.Arena();
        var __a_auth_token = __a.String(@auth_token);
        var __r = IrohSys.iroh_RelayMap_with_auth_token(Release(), &__a_auth_token);
        IrohSys.CheckPanic();
        return global::AWIroh.RelayMap.Take(ref __r);
    }

    public unsafe global::AWIroh.RelayMap Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayMap_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.RelayMap.Take(ref __r);
    }

    public bool Equals(global::AWIroh.RelayMap? other)
    {
        return other is not null && EqualsCore(other);
    }

    private unsafe bool EqualsCore(global::AWIroh.RelayMap @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayMap_eq(Ptr, __a.Keep(@other).Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    public static unsafe global::AWIroh.RelayMap From(global::AWIroh.RelayUrl @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayMap_from_0(@value.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.RelayMap.Take(ref __r);
    }

    public override unsafe string ToString()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayMap_to_string(Ptr);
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
        return obj is global::AWIroh.RelayMap other && Equals(other);
    }

    public static bool operator ==(global::AWIroh.RelayMap? left, global::AWIroh.RelayMap? right)
    {
        return left is null ? right is null : right is not null && left.Equals(right);
    }

    public static bool operator !=(global::AWIroh.RelayMap? left, global::AWIroh.RelayMap? right)
    {
        return !(left == right);
    }

    public override int GetHashCode()
    {
        return 0;
    }
}

/// <summary>
/// A custom transport address consisting of a transport id and opaque address data.
/// </summary>
/// <remarks>
/// <para>
/// This is a generic address type that allows external crates to implement custom transports for iroh.
/// </para>
/// <para>
/// Transport ids are freely chosen u64 numbers. A registry for well-known transport ids is maintained at <see href="https://github.com/n0-computer/iroh/blob/main/TRANSPORTS.md"/>. The opaque address data is not validated or size-limited in any way.
/// </para>
/// <para>
/// <b>String encoding</b>
/// </para>
/// <para>
/// Used by <c>Display</c> and <c>FromStr</c> implementations. Format: <c>&lt;id&gt;_&lt;data&gt;</c> where <c>&lt;id&gt;</c> is the transport id as lowercase hex (no <c>0x</c> prefix, no leading zeros) and <c>&lt;data&gt;</c> is the address bytes as lowercase hex, separated by <c>_</c>.
/// </para>
/// <para>
/// <b>Binary encoding</b>
/// </para>
/// <para>
/// Used by <c>ToVec</c> and <c>FromBytes</c>. Format: 8-byte little-endian <c>u64</c> transport id, followed by raw address data bytes. The minimum valid length is 8 bytes (id only with empty data).
/// </para>
/// </remarks>
public sealed unsafe partial class CustomAddr : global::System.IDisposable, global::System.IComparable<global::AWIroh.CustomAddr>, global::System.IEquatable<global::AWIroh.CustomAddr>
{
    private nint handle;
    private bool borrowed;

    internal CustomAddr(IrohSys.iroh_CustomAddr* handle)
    {
        this.handle = (nint)handle;
    }

    ~CustomAddr()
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
            IrohSys.iroh_CustomAddr_free((IrohSys.iroh_CustomAddr*)h);
    }

    internal IrohSys.iroh_CustomAddr* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(CustomAddr));
            return (IrohSys.iroh_CustomAddr*)h;
        }
    }

    internal IrohSys.iroh_CustomAddr* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This CustomAddr is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(CustomAddr));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_CustomAddr*)h;
    }

    internal static global::AWIroh.CustomAddr Take(ref IrohSys.iroh_CustomAddr* p)
    {
        var r = new global::AWIroh.CustomAddr(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.CustomAddr Borrow(IrohSys.iroh_CustomAddr* p)
    {
        var r = new global::AWIroh.CustomAddr(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Creates a new <see cref="AWIroh.CustomAddr"/> from a transport id and raw address data.
    /// </summary>
    public static unsafe global::AWIroh.CustomAddr FromParts(ulong @id, global::System.ReadOnlySpan<byte> @data)
    {
        using var __a = new IrohSys.Arena();
        fixed (byte* __a_data = @data)
        {
            var __r = IrohSys.iroh_CustomAddr_from_parts(@id, __a_data, (nuint)@data.Length);
            IrohSys.CheckPanic();
            return global::AWIroh.CustomAddr.Take(ref __r);
        }
    }

    /// <summary>
    /// Returns the transport id.
    /// </summary>
    /// <remarks>
    /// <para>
    /// You can freely choose this. There is a table of reserved custom transport ids in <see href="https://github.com/n0-computer/iroh/blob/main/TRANSPORTS.md"/>, where you could submit your transport for registration to get a reserved id.
    /// </para>
    /// <para>
    /// But this is only relevant if you care for interop.
    /// </para>
    /// </remarks>
    public unsafe ulong Id()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_CustomAddr_id(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Returns the opaque address data for this transport.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Below a certain size (currently 30 bytes) this is stored inline, otherwise on the heap.
    /// </para>
    /// <para>
    /// Note that there are no guarantees about the size of this data. When parsing custom addresses you must be prepared to handle unexpected sizes here.
    /// </para>
    /// </remarks>
    public unsafe byte[] Data()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_CustomAddr_data(Ptr);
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
    /// Serializes to the binary encoding.
    /// </summary>
    /// <remarks>
    /// <para>
    /// See <see cref="AWIroh.CustomAddr"/> docs for details on the encoding.
    /// </para>
    /// </remarks>
    public unsafe byte[] ToVec()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_CustomAddr_to_vec(Ptr);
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
    /// Parses from the binary encoding.
    /// </summary>
    /// <remarks>
    /// <para>
    /// See <see cref="AWIroh.CustomAddr"/> docs for details on the encoding.
    /// </para>
    /// </remarks>
    public static unsafe global::AWIroh.CustomAddr FromBytes(global::System.ReadOnlySpan<byte> @data)
    {
        using var __a = new IrohSys.Arena();
        fixed (byte* __a_data = @data)
        {
            var __r = IrohSys.iroh_CustomAddr_from_bytes(__a_data, (nuint)@data.Length);
            IrohSys.CheckPanic();
            try
            {
                return IrohSys.Take_awiroh_Result_iroh_CustomAddr_ptr_awiroh_String(ref __r);
            }
            finally
            {
                IrohSys.awiroh_drop_awiroh_Result_iroh_CustomAddr_ptr_awiroh_String(&__r);
            }
        }
    }

    public unsafe global::AWIroh.CustomAddr Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_CustomAddr_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.CustomAddr.Take(ref __r);
    }

    public bool Equals(global::AWIroh.CustomAddr? other)
    {
        return other is not null && EqualsCore(other);
    }

    private unsafe bool EqualsCore(global::AWIroh.CustomAddr @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_CustomAddr_eq(Ptr, __a.Keep(@other).Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    public int CompareTo(global::AWIroh.CustomAddr? other)
    {
        return other is null ? 1 : CompareToCore(other);
    }

    private unsafe sbyte CompareToCore(global::AWIroh.CustomAddr @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_CustomAddr_cmp(Ptr, __a.Keep(@other).Ptr);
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
        var __r = IrohSys.iroh_CustomAddr_hash(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    public override unsafe string ToString()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_CustomAddr_to_string(Ptr);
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
        return obj is global::AWIroh.CustomAddr other && Equals(other);
    }

    public static bool operator ==(global::AWIroh.CustomAddr? left, global::AWIroh.CustomAddr? right)
    {
        return left is null ? right is null : right is not null && left.Equals(right);
    }

    public static bool operator !=(global::AWIroh.CustomAddr? left, global::AWIroh.CustomAddr? right)
    {
        return !(left == right);
    }
}

/// <summary>
/// Network-level addressing information for an iroh endpoint.
/// </summary>
/// <remarks>
/// <para>
/// This combines an endpoint's identifier with network-level addressing information of how to contact the endpoint.
/// </para>
/// <para>
/// To establish a network connection to an endpoint both the <c>EndpointId</c> and one or more network paths are needed.  The network paths can come from various sources:
/// </para>
/// <list type="bullet">
/// <item><description>An <see href="https://docs.rs/iroh/*/iroh/index.html#address-lookup">Address Lookup</see> service which can provide routing information for a given <c>EndpointId</c>.</description></item>
/// </list>
/// <list type="bullet">
/// <item><description>A <see cref="AWIroh.RelayUrl"/> of the endpoint's <see href="https://docs.rs/iroh/*/iroh/relay/index.html">home relay</see>, this allows establishing the connection via the Relay server and is very reliable.</description></item>
/// </list>
/// <list type="bullet">
/// <item><description>One or more *IP based addresses* on which the endpoint might be reachable.  Depending on the network location of both endpoints it might not be possible to establish a direct connection without the help of a <see href="https://docs.rs/iroh/*/iroh/index.html#relay-servers">Relay server</see>.</description></item>
/// </list>
/// <para>
/// This structure will always contain the required <c>EndpointId</c> and will contain an optional number of other addressing information.  It is a generic addressing type used whenever a connection to other endpoints needs to be established.
/// </para>
/// </remarks>
public sealed unsafe partial record EndpointAddr
{
    /// <summary>
    /// The endpoint's identifier.
    /// </summary>
    public required global::AWIroh.PublicKey Id { get; init; }

    /// <summary>
    /// The endpoint's addresses.
    /// </summary>
    public required global::AWIroh.TransportAddr[] Addrs { get; init; }

    internal static global::AWIroh.EndpointAddr Take(ref IrohSys.iroh_EndpointAddr s)
    {
        return new global::AWIroh.EndpointAddr
        {
            Id = new global::AWIroh.PublicKey(s.id),
            Addrs = IrohSys.Take_awiroh_Vec_iroh_TransportAddr(ref s.addrs),
        };
    }

    internal IrohSys.iroh_EndpointAddr ToSys(IrohSys.Arena a)
    {
        var r = new IrohSys.iroh_EndpointAddr
        {
            id = Id.inner,
            addrs = IrohSys.ToSys_awiroh_Vec_iroh_TransportAddr(Addrs, a),
        };
        return r;
    }

    /// <summary>
    /// Creates a new <see cref="AWIroh.EndpointAddr"/> with no network level addresses.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This still is usable with e.g. an address lookup service to establish a connection, depending on the situation.
    /// </para>
    /// </remarks>
    public static unsafe global::AWIroh.EndpointAddr New(global::AWIroh.PublicKey @id)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_EndpointAddr_new(@id.inner);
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
    /// Creates a new <see cref="AWIroh.EndpointAddr"/> from its parts.
    /// </summary>
    public static unsafe global::AWIroh.EndpointAddr FromParts(global::AWIroh.PublicKey @id, global::AWIroh.TransportAddr[] @addrs)
    {
        using var __a = new IrohSys.Arena();
        var __a_addrs = IrohSys.ToSys_awiroh_Vec_iroh_TransportAddr(@addrs, __a);
        var __r = IrohSys.iroh_EndpointAddr_from_parts(@id.inner, &__a_addrs);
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
    /// Adds a <see cref="AWIroh.RelayUrl"/> address.
    /// </summary>
    public unsafe global::AWIroh.EndpointAddr WithRelayUrl(global::AWIroh.RelayUrl @relay_url)
    {
        using var __a = new IrohSys.Arena();
        var __self = ToSys(__a);
        var __r = IrohSys.iroh_EndpointAddr_with_relay_url(&__self, @relay_url.Release());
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
    /// Adds an IP based address.
    /// </summary>
    public unsafe global::AWIroh.EndpointAddr WithIpAddr(global::System.Net.IPEndPoint @addr)
    {
        using var __a = new IrohSys.Arena();
        var __self = ToSys(__a);
        var __r = IrohSys.iroh_EndpointAddr_with_ip_addr(&__self, IrohSys.FromIPEndPoint(@addr));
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
    /// Adds a list of addresses.
    /// </summary>
    public unsafe global::AWIroh.EndpointAddr WithAddrs(global::AWIroh.TransportAddr[] @addrs)
    {
        using var __a = new IrohSys.Arena();
        var __self = ToSys(__a);
        var __a_addrs = IrohSys.ToSys_awiroh_Vec_iroh_TransportAddr(@addrs, __a);
        var __r = IrohSys.iroh_EndpointAddr_with_addrs(&__self, &__a_addrs);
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
    /// Returns true if only an <c>EndpointId</c> is present.
    /// </summary>
    public unsafe bool IsEmpty()
    {
        using var __a = new IrohSys.Arena();
        var __self = ToSys(__a);
        var __r = IrohSys.iroh_EndpointAddr_is_empty(&__self);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Returns an iterator over the IP addresses of this endpoint address.
    /// </summary>
    public unsafe global::System.Net.IPEndPoint[] IpAddrs()
    {
        using var __a = new IrohSys.Arena();
        var __self = ToSys(__a);
        var __r = IrohSys.iroh_EndpointAddr_ip_addrs(&__self);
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
    /// Returns an iterator over the relay URLs of this endpoint address.
    /// </summary>
    /// <remarks>
    /// <para>
    /// In practice this is expected to be zero or one home relay for all known cases currently.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.RelayUrl[] RelayUrls()
    {
        using var __a = new IrohSys.Arena();
        var __self = ToSys(__a);
        var __r = IrohSys.iroh_EndpointAddr_relay_urls(&__self);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Vec_iroh_RelayUrl_ptr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Vec_iroh_RelayUrl_ptr(&__r);
        }
    }

    public static unsafe global::AWIroh.EndpointAddr From(global::AWIroh.PublicKey @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_EndpointAddr_from_0(@value.inner);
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
}

/// <summary>
/// Information on a specific relay server.
/// </summary>
/// <remarks>
/// <para>
/// Includes the Url where it can be dialed.
/// </para>
/// </remarks>
public sealed unsafe partial record RelayConfig
{
    /// <summary>
    /// The <see cref="AWIroh.RelayUrl"/> where this relay server can be dialed.
    /// </summary>
    public required global::AWIroh.RelayUrl Url { get; init; }

    /// <summary>
    /// Configuration to speak to the QUIC endpoint on the relay server.
    /// </summary>
    /// <remarks>
    /// <para>
    /// When <c>None</c>, we will not attempt to do QUIC address discovery with this relay server.
    /// </para>
    /// </remarks>
    public required global::AWIroh.RelayQuicConfig? Quic { get; init; }

    /// <summary>
    /// Optional authorization token sent to the relay.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Set via <c>RelayConfig.WithAuthToken</c>.
    /// </para>
    /// </remarks>
    public required string? AuthToken { get; init; }

    internal static global::AWIroh.RelayConfig Take(ref IrohSys.iroh_RelayConfig s)
    {
        return new global::AWIroh.RelayConfig
        {
            Url = global::AWIroh.RelayUrl.Take(ref s.url),
            Quic = IrohSys.Take_awiroh_Option_iroh_RelayQuicConfig(ref s.quic),
            AuthToken = IrohSys.Take_awiroh_Option_awiroh_String(ref s.auth_token),
        };
    }

    internal IrohSys.iroh_RelayConfig ToSys(IrohSys.Arena a)
    {
        var r = new IrohSys.iroh_RelayConfig
        {
            url = a.Keep(Url).Ptr,
            quic = IrohSys.ToSys_awiroh_Option_iroh_RelayQuicConfig(Quic, a),
            auth_token = IrohSys.ToSys_awiroh_Option_awiroh_String(AuthToken, a),
        };
        return r;
    }

    /// <summary>
    /// Creates a new relay configuration with the given URL and optional QUIC config.
    /// </summary>
    public static unsafe global::AWIroh.RelayConfig New(global::AWIroh.RelayUrl @url, global::AWIroh.RelayQuicConfig? @quic)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayConfig_new(@url.Release(), IrohSys.ToSys_awiroh_Option_iroh_RelayQuicConfig(@quic, __a));
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.RelayConfig.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_RelayConfig(&__r);
        }
    }

    public static unsafe global::AWIroh.RelayConfig From(global::AWIroh.RelayUrl @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayConfig_from_1(@value.Release());
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.RelayConfig.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_RelayConfig(&__r);
        }
    }
}

/// <summary>
/// Configuration for speaking to the QUIC endpoint on the relay server to do QUIC address discovery.
/// </summary>
/// <remarks>
/// <para>
/// Defaults to using <c>DEFAULT_RELAY_QUIC_PORT</c>.
/// </para>
/// </remarks>
public unsafe partial struct RelayQuicConfig
{
    internal IrohSys.iroh_RelayQuicConfig inner;

    internal RelayQuicConfig(IrohSys.iroh_RelayQuicConfig inner)
    {
        this.inner = inner;
    }

    /// <summary>
    /// The port on which the connection should be bound to.
    /// </summary>
    public ushort Port
    {
        readonly get { return inner.port; }
        set { inner.port = value; }
    }

    /// <summary>
    /// Creates a new QUIC address discovery configuration with the given port.
    /// </summary>
    public static unsafe global::AWIroh.RelayQuicConfig New(ushort @port)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayQuicConfig_new(@port);
        IrohSys.CheckPanic();
        return new global::AWIroh.RelayQuicConfig(__r);
    }

    public static unsafe global::AWIroh.RelayQuicConfig Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayQuicConfig_default();
        IrohSys.CheckPanic();
        return new global::AWIroh.RelayQuicConfig(__r);
    }
}

/// <summary>
/// A public key.
/// </summary>
/// <remarks>
/// <para>
/// The key itself is stored as the <c>CompressedEdwards</c> y-coordinate of the public key. It is verified to decompress into a valid key when created.
/// </para>
/// </remarks>
public unsafe partial struct PublicKey : global::System.IComparable<global::AWIroh.PublicKey>, global::System.IEquatable<global::AWIroh.PublicKey>
{
    internal IrohSys.iroh_PublicKey inner;

    internal PublicKey(IrohSys.iroh_PublicKey inner)
    {
        this.inner = inner;
    }

    public byte[] Bytes
    {
        readonly get
        {
            byte[] result = new byte[32];
            fixed (byte* src = inner.bytes)
                new ReadOnlySpan<byte>(src, 32).CopyTo(result);
            return result;
        }
        set
        {
            if (value.Length != 32)
                throw new ArgumentException("expected 32 bytes", nameof(value));
            fixed (byte* dst = inner.bytes)
                value.CopyTo(new Span<byte>(dst, 32));
        }
    }

    /// <summary>
    /// The length of an ed25519 <c>PublicKey</c>, in bytes.
    /// </summary>
    public const nuint Length = IrohSys.iroh_PublicKey_LENGTH;

    /// <summary>
    /// Get this public key as a byte array.
    /// </summary>
    public unsafe byte[] AsBytes()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_PublicKey_as_bytes(inner);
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
    /// Construct a <c>PublicKey</c> from a slice of bytes.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Warning</b>
    /// </para>
    /// <para>
    /// This will return a <see cref="AWIroh.SignatureError"/> if the bytes passed into this method do not represent a valid <c>ed25519_dalek</c> curve point. Will never fail for bytes return from <c>AsBytes</c>. See <c>VerifyingKey.FromBytes</c> for details.
    /// </para>
    /// </remarks>
    public static unsafe global::AWIroh.PublicKey FromBytes(byte[] @bytes)
    {
        using var __a = new IrohSys.Arena();
        if (@bytes.Length != 32) throw new global::System.ArgumentException("expected 32 bytes", nameof(@bytes));
        fixed (byte* __a_bytes = @bytes)
        {
            var __r = IrohSys.iroh_PublicKey_from_bytes(__a_bytes);
            IrohSys.CheckPanic();
            try
            {
                return IrohSys.Take_awiroh_Result_iroh_PublicKey_iroh_KeyParsingError(ref __r);
            }
            finally
            {
                IrohSys.awiroh_drop_awiroh_Result_iroh_PublicKey_iroh_KeyParsingError(&__r);
            }
        }
    }

    /// <summary>
    /// Verify a signature on a message with this public key.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Return</b>
    /// </para>
    /// <para>
    /// Returns <c>Ok(())</c> if the signature is valid, and <c>Err</c> otherwise.
    /// </para>
    /// </remarks>
    public unsafe void Verify(global::System.ReadOnlySpan<byte> @message, global::AWIroh.Signature @signature)
    {
        using var __a = new IrohSys.Arena();
        fixed (byte* __a_message = @message)
        {
            var __r = IrohSys.iroh_PublicKey_verify(inner, __a_message, (nuint)@message.Length, @signature.inner);
            IrohSys.CheckPanic();
            try
            {
                IrohSys.Take_awiroh_Result_awiroh_Unit_iroh_SignatureError_ptr(ref __r);
            }
            finally
            {
                IrohSys.awiroh_drop_awiroh_Result_awiroh_Unit_iroh_SignatureError_ptr(&__r);
            }
        }
    }

    /// <summary>
    /// Convert to a hex string limited to the first 5 bytes for a friendly string representation of the key.
    /// </summary>
    public unsafe string FmtShort()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_PublicKey_fmt_short(inner);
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

    /// <summary>
    /// Encodes this key in <see href="https://philzimmermann.com/docs/human-oriented-base-32-encoding.txt">z-base-32</see>, the encoding used by <see href="https://pkarr.org">pkarr</see> domain names.
    /// </summary>
    public unsafe string ToZ32()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_PublicKey_to_z32(inner);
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

    /// <summary>
    /// Parses a key from its <see href="https://philzimmermann.com/docs/human-oriented-base-32-encoding.txt">z-base-32</see> encoding.
    /// </summary>
    public static unsafe global::AWIroh.PublicKey FromZ32(string @s)
    {
        using var __a = new IrohSys.Arena();
        var __a_s = __a.String(@s);
        var __r = IrohSys.iroh_PublicKey_from_z32(&__a_s);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_PublicKey_iroh_KeyParsingError(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_PublicKey_iroh_KeyParsingError(&__r);
        }
    }

    public static unsafe global::AWIroh.PublicKey From(global::AWIroh.PublicKey @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_PublicKey_from_0(@value.inner);
        IrohSys.CheckPanic();
        return new global::AWIroh.PublicKey(__r);
    }

    public bool Equals(global::AWIroh.PublicKey other)
    {
        return EqualsCore(other);
    }

    private unsafe bool EqualsCore(global::AWIroh.PublicKey @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_PublicKey_eq(inner, @other.inner);
        IrohSys.CheckPanic();
        return __r;
    }

    public int CompareTo(global::AWIroh.PublicKey other)
    {
        return CompareToCore(other);
    }

    private unsafe sbyte CompareToCore(global::AWIroh.PublicKey @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_PublicKey_cmp(inner, @other.inner);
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
        var __r = IrohSys.iroh_PublicKey_hash(inner);
        IrohSys.CheckPanic();
        return __r;
    }

    public static unsafe global::AWIroh.PublicKey TryFrom(global::System.ReadOnlySpan<byte> @value)
    {
        using var __a = new IrohSys.Arena();
        fixed (byte* __a_value = @value)
        {
            var __r = IrohSys.iroh_PublicKey_try_from_0(__a_value, (nuint)@value.Length);
            IrohSys.CheckPanic();
            try
            {
                return IrohSys.Take_awiroh_Result_iroh_PublicKey_iroh_KeyParsingError(ref __r);
            }
            finally
            {
                IrohSys.awiroh_drop_awiroh_Result_iroh_PublicKey_iroh_KeyParsingError(&__r);
            }
        }
    }

    public static unsafe global::AWIroh.PublicKey TryFrom(byte[] @value)
    {
        using var __a = new IrohSys.Arena();
        if (@value.Length != 32) throw new global::System.ArgumentException("expected 32 bytes", nameof(@value));
        fixed (byte* __a_value = @value)
        {
            var __r = IrohSys.iroh_PublicKey_try_from_1(__a_value);
            IrohSys.CheckPanic();
            try
            {
                return IrohSys.Take_awiroh_Result_iroh_PublicKey_iroh_KeyParsingError(ref __r);
            }
            finally
            {
                IrohSys.awiroh_drop_awiroh_Result_iroh_PublicKey_iroh_KeyParsingError(&__r);
            }
        }
    }

    public override unsafe string ToString()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_PublicKey_to_string(inner);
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

    public static unsafe global::AWIroh.PublicKey Parse(string @s)
    {
        using var __a = new IrohSys.Arena();
        var __a_s = __a.String(@s);
        var __r = IrohSys.iroh_PublicKey_from_str(&__a_s);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_PublicKey_iroh_KeyParsingError(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_PublicKey_iroh_KeyParsingError(&__r);
        }
    }

    public override bool Equals(object? obj)
    {
        return obj is global::AWIroh.PublicKey other && Equals(other);
    }

    public static bool operator ==(global::AWIroh.PublicKey left, global::AWIroh.PublicKey right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(global::AWIroh.PublicKey left, global::AWIroh.PublicKey right)
    {
        return !(left == right);
    }
}

/// <summary>
/// Ed25519 signature.
/// </summary>
public unsafe partial struct Signature : global::System.IEquatable<global::AWIroh.Signature>
{
    internal IrohSys.iroh_Signature inner;

    internal Signature(IrohSys.iroh_Signature inner)
    {
        this.inner = inner;
    }

    public byte[] Bytes
    {
        readonly get
        {
            byte[] result = new byte[64];
            fixed (byte* src = inner.bytes)
                new ReadOnlySpan<byte>(src, 64).CopyTo(result);
            return result;
        }
        set
        {
            if (value.Length != 64)
                throw new ArgumentException("expected 64 bytes", nameof(value));
            fixed (byte* dst = inner.bytes)
                value.CopyTo(new Span<byte>(dst, 64));
        }
    }

    /// <summary>
    /// The length of an ed25519 <c>Signature</c>, in bytes.
    /// </summary>
    public const nuint Length = IrohSys.iroh_Signature_LENGTH;

    /// <summary>
    /// Return the inner byte array.
    /// </summary>
    public unsafe byte[] ToBytes()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_Signature_to_bytes(inner);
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
    /// Parse an Ed25519 signature from a byte slice.
    /// </summary>
    public static unsafe global::AWIroh.Signature FromBytes(byte[] @bytes)
    {
        using var __a = new IrohSys.Arena();
        if (@bytes.Length != 64) throw new global::System.ArgumentException("expected 64 bytes", nameof(@bytes));
        fixed (byte* __a_bytes = @bytes)
        {
            var __r = IrohSys.iroh_Signature_from_bytes(__a_bytes);
            IrohSys.CheckPanic();
            return new global::AWIroh.Signature(__r);
        }
    }

    public bool Equals(global::AWIroh.Signature other)
    {
        return EqualsCore(other);
    }

    private unsafe bool EqualsCore(global::AWIroh.Signature @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_Signature_eq(inner, @other.inner);
        IrohSys.CheckPanic();
        return __r;
    }

    public override unsafe string ToString()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_Signature_to_string(inner);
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
        return obj is global::AWIroh.Signature other && Equals(other);
    }

    public static bool operator ==(global::AWIroh.Signature left, global::AWIroh.Signature right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(global::AWIroh.Signature left, global::AWIroh.Signature right)
    {
        return !(left == right);
    }

    public override int GetHashCode()
    {
        return 0;
    }
}

/// <summary>
/// The relay protocol version negotiated between client and server.
/// </summary>
/// <remarks>
/// <para>
/// Sent as the websocket sub-protocol header <c>Sec-Websocket-Protocol</c> from the client. The server picks the best supported version and replies with it.
/// </para>
/// <para>
/// Variants are ordered by preference (highest first), so the <c>Ord</c> impl can be used during negotiation to pick the best version.
/// </para>
/// <para>
/// <c>ProtocolVersion.Default</c> returns <c>V2</c>, not the newest version, for backwards compatibility. It is considered deprecated, but cannot be marked as such: prefer naming the version you need instead, for example <c>V3</c> or <c>OLDEST</c>.
/// </para>
/// </remarks>
public enum RelayProtocolVersion : uint
{
    /// <summary>
    /// Version 1 (the only version supported until iroh 0.98.0)
    /// </summary>
    V1 = IrohSys.iroh_RelayProtocolVersion.V1,
    /// <summary>
    /// Version 2 (added in iroh 0.98.0)
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item><description>Removed <c>Health</c> frame (id 11)</description></item>
    /// <item><description>Added <c>Status</c> frame (id 13)</description></item>
    /// </list>
    /// </remarks>
    V2 = IrohSys.iroh_RelayProtocolVersion.V2,
    /// <summary>
    /// Version 3 (added in iroh-relay 1.6.0)
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item><description>The handshake challenge signature also covers the canonical relay URL the client dialed, preventing a malicious relay from replaying a client's signature to another relay.</description></item>
    /// </list>
    /// <para>
    /// Relay servers only offer this version when configured with their relay URLs.
    /// </para>
    /// </remarks>
    V3 = IrohSys.iroh_RelayProtocolVersion.V3,
}

public static unsafe partial class RelayProtocolVersionImpl
{
    /// <summary>
    /// All supported protocol versions, in order of preference (newest first).
    /// </summary>
    public static readonly global::AWIroh.RelayProtocolVersion[] All = global::System.Array.ConvertAll(IrohSys.iroh_RelayProtocolVersion_ALL, v => (global::AWIroh.RelayProtocolVersion)v);

    /// <summary>
    /// The oldest supported protocol version.
    /// </summary>
    public const global::AWIroh.RelayProtocolVersion Oldest = (global::AWIroh.RelayProtocolVersion)IrohSys.iroh_RelayProtocolVersion_OLDEST;

    /// <summary>
    /// Returns the identifiers of protocol versions before v3, in order of preference.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Excludes v3 and later because servers advertising them must run <c>handshake::serverside_url_bound</c> with configured relay URLs.
    /// </para>
    /// </remarks>
    [global::System.Obsolete("Only lists versions before v3. Use `ProtocolVersion::ALL` or `at_least` instead")]
    public static unsafe string[] AllMethod()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayProtocolVersion_all();
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Vec_awiroh_String(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Vec_awiroh_String(&__r);
        }
    }

    /// <summary>
    /// Returns all supported protocol versions at or above <c>min</c>, newest first.
    /// </summary>
    public static unsafe global::AWIroh.RelayProtocolVersion[] AtLeast(global::AWIroh.RelayProtocolVersion @min)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayProtocolVersion_at_least((IrohSys.iroh_RelayProtocolVersion)@min);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Vec_iroh_RelayProtocolVersion(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Vec_iroh_RelayProtocolVersion(&__r);
        }
    }

    /// <summary>
    /// Returns a comma-separated string of the version identifiers from <c>all</c>.
    /// </summary>
    [global::System.Obsolete("Only lists versions before v3. Use `ProtocolVersion::ALL` or `at_least` instead")]
    public static unsafe string AllJoined()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayProtocolVersion_all_joined();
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

    /// <summary>
    /// Returns the protocol version identifier string.
    /// </summary>
    public static unsafe string ToStr(this global::AWIroh.RelayProtocolVersion self)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayProtocolVersion_to_str((IrohSys.iroh_RelayProtocolVersion)self);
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

    /// <summary>
    /// Tries to parse a <c>ProtocolVersion</c> from <c>s</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Returns <c>None</c> if <c>s</c> is not a valid protocol version string.
    /// </para>
    /// </remarks>
    public static unsafe global::AWIroh.RelayProtocolVersion? MatchFromStr(string @s)
    {
        using var __a = new IrohSys.Arena();
        var __a_s = __a.String(@s);
        var __r = IrohSys.iroh_RelayProtocolVersion_match_from_str(&__a_s);
        IrohSys.CheckPanic();
        return IrohSys.Take_awiroh_Option_iroh_RelayProtocolVersion(ref __r);
    }

    public static unsafe global::AWIroh.RelayProtocolVersion Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayProtocolVersion_default();
        IrohSys.CheckPanic();
        return (global::AWIroh.RelayProtocolVersion)__r;
    }

    public static unsafe string ToDisplayString(this global::AWIroh.RelayProtocolVersion self)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayProtocolVersion_to_string((IrohSys.iroh_RelayProtocolVersion)self);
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

    public static unsafe global::AWIroh.RelayProtocolVersion From(global::AWIroh.RelayProtocolVersion @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_RelayProtocolVersion_from_0((IrohSys.iroh_RelayProtocolVersion)@value);
        IrohSys.CheckPanic();
        return (global::AWIroh.RelayProtocolVersion)__r;
    }
}

/// <summary>
/// Available address types.
/// </summary>
public unsafe partial struct TransportAddr
{
    public enum Kind : uint
    {
        /// <summary>
        /// A relay server address.
        /// </summary>
        Relay = IrohSys.iroh_TransportAddr_Tag.Relay,
        /// <summary>
        /// An IP based address.
        /// </summary>
        Ip = IrohSys.iroh_TransportAddr_Tag.Ip,
        /// <summary>
        /// Custom transport address
        /// </summary>
        Custom = IrohSys.iroh_TransportAddr_Tag.Custom,
    }

    public struct RelayBody
    {
        public global::AWIroh.RelayUrl Item1;
    }

    public struct IpBody
    {
        public global::System.Net.IPEndPoint Item1;
    }

    public struct CustomBody
    {
        public global::AWIroh.CustomAddr Item1;
    }

    public Kind Tag;

    /// <summary>
    /// A relay server address.
    /// </summary>
    public RelayBody Relay;

    /// <summary>
    /// An IP based address.
    /// </summary>
    public IpBody Ip;

    /// <summary>
    /// Custom transport address
    /// </summary>
    public CustomBody Custom;

    internal static global::AWIroh.TransportAddr Take(ref IrohSys.iroh_TransportAddr s)
    {
        var r = new global::AWIroh.TransportAddr { Tag = (Kind)s.tag };
        switch (s.tag)
        {
            case IrohSys.iroh_TransportAddr_Tag.Relay:
                r.Relay.Item1 = global::AWIroh.RelayUrl.Take(ref s.u.Relay._0);
                break;
            case IrohSys.iroh_TransportAddr_Tag.Ip:
                r.Ip.Item1 = IrohSys.ToIPEndPoint(s.u.Ip._0);
                break;
            case IrohSys.iroh_TransportAddr_Tag.Custom:
                r.Custom.Item1 = global::AWIroh.CustomAddr.Take(ref s.u.Custom._0);
                break;
        }
        return r;
    }

    internal readonly IrohSys.iroh_TransportAddr ToSys(IrohSys.Arena a)
    {
        var s = new IrohSys.iroh_TransportAddr { tag = (IrohSys.iroh_TransportAddr_Tag)Tag };
        switch (Tag)
        {
            case Kind.Relay:
                s.u.Relay._0 = a.Keep(Relay.Item1).Ptr;
                break;
            case Kind.Ip:
                s.u.Ip._0 = IrohSys.FromIPEndPoint(Ip.Item1);
                break;
            case Kind.Custom:
                s.u.Custom._0 = a.Keep(Custom.Item1).Ptr;
                break;
        }
        return s;
    }

    /// <summary>
    /// Whether this is a transport address via a relay server.
    /// </summary>
    public unsafe bool IsRelay()
    {
        using var __a = new IrohSys.Arena();
        var __self = ToSys(__a);
        var __r = IrohSys.iroh_TransportAddr_is_relay(&__self);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Whether this is an IP transport address.
    /// </summary>
    public unsafe bool IsIp()
    {
        using var __a = new IrohSys.Arena();
        var __self = ToSys(__a);
        var __r = IrohSys.iroh_TransportAddr_is_ip(&__self);
        IrohSys.CheckPanic();
        return __r;
    }

    /// <summary>
    /// Whether this is a custom transport address.
    /// </summary>
    public unsafe bool IsCustom()
    {
        using var __a = new IrohSys.Arena();
        var __self = ToSys(__a);
        var __r = IrohSys.iroh_TransportAddr_is_custom(&__self);
        IrohSys.CheckPanic();
        return __r;
    }

    public override unsafe string ToString()
    {
        using var __a = new IrohSys.Arena();
        var __self = ToSys(__a);
        var __r = IrohSys.iroh_TransportAddr_to_string(&__self);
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
/// Error returned when parsing a <see cref="AWIroh.PublicKey"/> or a <see cref="AWIroh.SecretKey"/>.
/// </summary>
public unsafe partial struct KeyParsingError : global::AWIroh.IIrohError
{
    public enum Kind : uint
    {
        /// <summary>
        /// The input string could not be decoded as hex.
        /// </summary>
        FailedToDecodeHex = IrohSys.iroh_KeyParsingError_Tag.FailedToDecodeHex,
        /// <summary>
        /// The input string could not be decoded as base32.
        /// </summary>
        FailedToDecodeBase32 = IrohSys.iroh_KeyParsingError_Tag.FailedToDecodeBase32,
        /// <summary>
        /// The input has invalid length.
        /// </summary>
        InvalidLength = IrohSys.iroh_KeyParsingError_Tag.InvalidLength,
        /// <summary>
        /// The decoded data is not a valid Ed25519 public key.
        /// </summary>
        InvalidKeyData = IrohSys.iroh_KeyParsingError_Tag.InvalidKeyData,
    }

    internal IrohSys.iroh_KeyParsingError inner;

    internal KeyParsingError(IrohSys.iroh_KeyParsingError inner)
    {
        this.inner = inner;
    }

    public Kind Tag
    {
        readonly get { return (Kind)inner.tag; }
        set { inner.tag = (IrohSys.iroh_KeyParsingError_Tag)value; }
    }

    public override readonly string ToString()
    {
        switch (Tag)
        {
            case Kind.FailedToDecodeHex:
                return $"failed to decode hex string";
            case Kind.FailedToDecodeBase32:
                return $"failed to decode base32 string";
            case Kind.InvalidLength:
                return $"invalid length";
            case Kind.InvalidKeyData:
                return $"data is not a valid public key";
            default:
                return Tag.ToString();
        }
    }

    public readonly global::System.Exception? ToInnerException()
    {
        return null;
    }
}

internal static unsafe class Closure_iroh_endpoint_info_AddrFilter_new_f
{
    internal static IrohSys.awiroh_Closure_iroh_endpoint_info_AddrFilter_new_f_VTable ToSys(global::System.Func<global::AWIroh.TransportAddr[], global::AWIroh.TransportAddr[]> f)
    {
        return new IrohSys.awiroh_Closure_iroh_endpoint_info_AddrFilter_new_f_VTable { user = IrohSys.Callbacks.NewUser(f ?? throw new global::System.ArgumentNullException(nameof(f))), drop = &IrohSys.Callbacks.Drop, call = &Cb };
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb(void* user, IrohSys.awiroh_Vec_iroh_TransportAddr* a0, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __f = IrohSys.Callbacks.Get<global::System.Func<global::AWIroh.TransportAddr[], global::AWIroh.TransportAddr[]>>(user);
            ref var __a0_raw = ref *a0;
            var __a0 = IrohSys.Take_awiroh_Vec_iroh_TransportAddr(ref __a0_raw);
            return IrohSys.Callbacks.Sync<global::AWIroh.TransportAddr[]>(__reply, false, () => __f(__a0), &Ok_Call);
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, false, __e);
            return null;
        }
    }

    private static void Ok_Call(nint reply, global::AWIroh.TransportAddr[] v)
    {
        using var __a = new IrohSys.Arena();
        var __raw = IrohSys.ToSys_awiroh_Vec_iroh_TransportAddr(v, __a);
        IrohSys.awiroh_reply((void*)reply, IrohSys.AWIROH_REPLY_OK, &__raw, null);
    }
}

internal static unsafe class Closure_iroh_protocol_RouterBuilder_incoming_filter_filter
{
    internal static IrohSys.awiroh_Closure_iroh_protocol_RouterBuilder_incoming_filter_filter_VTable ToSys(global::System.Func<global::AWIroh.Endpoint.Incoming, global::AWIroh.Protocol.IncomingFilterOutcome> f)
    {
        return new IrohSys.awiroh_Closure_iroh_protocol_RouterBuilder_incoming_filter_filter_VTable { user = IrohSys.Callbacks.NewUser(f ?? throw new global::System.ArgumentNullException(nameof(f))), drop = &IrohSys.Callbacks.Drop, call = &Cb };
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb(void* user, IrohSys.iroh_endpoint_Incoming* a0, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __f = IrohSys.Callbacks.Get<global::System.Func<global::AWIroh.Endpoint.Incoming, global::AWIroh.Protocol.IncomingFilterOutcome>>(user);
            var __a0 = global::AWIroh.Endpoint.Incoming.Borrow(a0);
            try
            {
                return IrohSys.Callbacks.Sync<global::AWIroh.Protocol.IncomingFilterOutcome>(__reply, false, () => __f(__a0), &Ok_Call);
            }
            finally
            {
                __a0.Invalidate();
            }
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, false, __e);
            return null;
        }
    }

    private static void Ok_Call(nint reply, global::AWIroh.Protocol.IncomingFilterOutcome v)
    {
        using var __a = new IrohSys.Arena();
        var __raw = (IrohSys.iroh_protocol_IncomingFilterOutcome)v;
        IrohSys.awiroh_reply((void*)reply, IrohSys.AWIROH_REPLY_OK, &__raw, null);
    }
}

internal sealed unsafe class Watcher_iroh_EndpointAddr : global::AWIroh.WatcherOps<global::AWIroh.EndpointAddr>
{
    internal static readonly Watcher_iroh_EndpointAddr Instance = new();

    internal static global::AWIroh.Watcher<global::AWIroh.EndpointAddr> Take(ref IrohSys.awiroh_Watcher_iroh_EndpointAddr* p)
    {
        var r = new global::AWIroh.Watcher<global::AWIroh.EndpointAddr>((nint)p, Instance);
        p = null;
        return r;
    }

    internal override global::AWIroh.EndpointAddr Get(nint h)
    {
        var __r = IrohSys.awiroh_Watcher_iroh_EndpointAddr_get((IrohSys.awiroh_Watcher_iroh_EndpointAddr*)h);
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

    internal override bool Update(nint h)
    {
        bool r = IrohSys.awiroh_Watcher_iroh_EndpointAddr_update((IrohSys.awiroh_Watcher_iroh_EndpointAddr*)h);
        IrohSys.CheckPanic();
        return r;
    }

    internal override global::AWIroh.EndpointAddr Peek(nint h)
    {
        var __r = IrohSys.awiroh_Watcher_iroh_EndpointAddr_peek((IrohSys.awiroh_Watcher_iroh_EndpointAddr*)h);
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

    internal override bool IsConnected(nint h)
    {
        bool r = IrohSys.awiroh_Watcher_iroh_EndpointAddr_is_connected((IrohSys.awiroh_Watcher_iroh_EndpointAddr*)h);
        IrohSys.CheckPanic();
        return r;
    }

    internal override nint Clone(nint h)
    {
        var r = IrohSys.awiroh_Watcher_iroh_EndpointAddr_clone((IrohSys.awiroh_Watcher_iroh_EndpointAddr*)h);
        IrohSys.CheckPanic();
        return (nint)r;
    }

    internal override global::System.Threading.Tasks.Task<global::AWIroh.EndpointAddr> Updated(global::AWIroh.Watcher<global::AWIroh.EndpointAddr> watcher, global::System.Threading.CancellationToken cancellationToken)
    {
        var __op = new IrohSys.Pending<global::AWIroh.EndpointAddr>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_iroh_EndpointAddr_awiroh_String*)__r;
            return IrohSys.Take_awiroh_Result_iroh_EndpointAddr_awiroh_String(ref __v);
        }, cancellationToken);
        __op.Keep(watcher);
        __op.Start(IrohSys.awiroh_Watcher_iroh_EndpointAddr_updated((IrohSys.awiroh_Watcher_iroh_EndpointAddr*)watcher.Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    internal override global::System.Collections.Generic.IAsyncEnumerable<global::AWIroh.EndpointAddr> Stream(nint h)
    {
        var __r = IrohSys.awiroh_Watcher_iroh_EndpointAddr_stream((IrohSys.awiroh_Watcher_iroh_EndpointAddr*)h);
        IrohSys.CheckPanic();
        return global::AWIroh.RStream_iroh_EndpointAddr.Take(ref __r);
    }

    internal override global::System.Collections.Generic.IAsyncEnumerable<global::AWIroh.EndpointAddr> StreamUpdatesOnly(nint h)
    {
        var __r = IrohSys.awiroh_Watcher_iroh_EndpointAddr_stream_updates_only((IrohSys.awiroh_Watcher_iroh_EndpointAddr*)h);
        IrohSys.CheckPanic();
        return global::AWIroh.RStream_iroh_EndpointAddr.Take(ref __r);
    }

    internal override void Free(nint h)
    {
        IrohSys.awiroh_Watcher_iroh_EndpointAddr_free((IrohSys.awiroh_Watcher_iroh_EndpointAddr*)h);
    }
}

internal sealed unsafe class Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr : global::AWIroh.WatcherOps<global::AWIroh.Endpoint.RelayStatus[]>
{
    internal static readonly Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr Instance = new();

    internal static global::AWIroh.Watcher<global::AWIroh.Endpoint.RelayStatus[]> Take(ref IrohSys.awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr* p)
    {
        var r = new global::AWIroh.Watcher<global::AWIroh.Endpoint.RelayStatus[]>((nint)p, Instance);
        p = null;
        return r;
    }

    internal override global::AWIroh.Endpoint.RelayStatus[] Get(nint h)
    {
        var __r = IrohSys.awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_get((IrohSys.awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr*)h);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Vec_iroh_endpoint_RelayStatus_ptr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Vec_iroh_endpoint_RelayStatus_ptr(&__r);
        }
    }

    internal override bool Update(nint h)
    {
        bool r = IrohSys.awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_update((IrohSys.awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr*)h);
        IrohSys.CheckPanic();
        return r;
    }

    internal override global::AWIroh.Endpoint.RelayStatus[] Peek(nint h)
    {
        var __r = IrohSys.awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_peek((IrohSys.awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr*)h);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Vec_iroh_endpoint_RelayStatus_ptr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Vec_iroh_endpoint_RelayStatus_ptr(&__r);
        }
    }

    internal override bool IsConnected(nint h)
    {
        bool r = IrohSys.awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_is_connected((IrohSys.awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr*)h);
        IrohSys.CheckPanic();
        return r;
    }

    internal override nint Clone(nint h)
    {
        var r = IrohSys.awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_clone((IrohSys.awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr*)h);
        IrohSys.CheckPanic();
        return (nint)r;
    }

    internal override global::System.Threading.Tasks.Task<global::AWIroh.Endpoint.RelayStatus[]> Updated(global::AWIroh.Watcher<global::AWIroh.Endpoint.RelayStatus[]> watcher, global::System.Threading.CancellationToken cancellationToken)
    {
        var __op = new IrohSys.Pending<global::AWIroh.Endpoint.RelayStatus[]>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_awiroh_String*)__r;
            return IrohSys.Take_awiroh_Result_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_awiroh_String(ref __v);
        }, cancellationToken);
        __op.Keep(watcher);
        __op.Start(IrohSys.awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_updated((IrohSys.awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr*)watcher.Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    internal override global::System.Collections.Generic.IAsyncEnumerable<global::AWIroh.Endpoint.RelayStatus[]> Stream(nint h)
    {
        var __r = IrohSys.awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_stream((IrohSys.awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr*)h);
        IrohSys.CheckPanic();
        return global::AWIroh.RStream_awiroh_Vec_iroh_endpoint_RelayStatus_ptr.Take(ref __r);
    }

    internal override global::System.Collections.Generic.IAsyncEnumerable<global::AWIroh.Endpoint.RelayStatus[]> StreamUpdatesOnly(nint h)
    {
        var __r = IrohSys.awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_stream_updates_only((IrohSys.awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr*)h);
        IrohSys.CheckPanic();
        return global::AWIroh.RStream_awiroh_Vec_iroh_endpoint_RelayStatus_ptr.Take(ref __r);
    }

    internal override void Free(nint h)
    {
        IrohSys.awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_free((IrohSys.awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr*)h);
    }
}

internal sealed unsafe class Watcher_awiroh_Option_iroh_unstable_net_report_NetReport : global::AWIroh.WatcherOps<global::AWIroh.UnstableNetReport.NetReport?>
{
    internal static readonly Watcher_awiroh_Option_iroh_unstable_net_report_NetReport Instance = new();

    internal static global::AWIroh.Watcher<global::AWIroh.UnstableNetReport.NetReport?> Take(ref IrohSys.awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport* p)
    {
        var r = new global::AWIroh.Watcher<global::AWIroh.UnstableNetReport.NetReport?>((nint)p, Instance);
        p = null;
        return r;
    }

    internal override global::AWIroh.UnstableNetReport.NetReport? Get(nint h)
    {
        var __r = IrohSys.awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport_get((IrohSys.awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport*)h);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Option_iroh_unstable_net_report_NetReport(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Option_iroh_unstable_net_report_NetReport(&__r);
        }
    }

    internal override bool Update(nint h)
    {
        bool r = IrohSys.awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport_update((IrohSys.awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport*)h);
        IrohSys.CheckPanic();
        return r;
    }

    internal override global::AWIroh.UnstableNetReport.NetReport? Peek(nint h)
    {
        var __r = IrohSys.awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport_peek((IrohSys.awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport*)h);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Option_iroh_unstable_net_report_NetReport(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Option_iroh_unstable_net_report_NetReport(&__r);
        }
    }

    internal override bool IsConnected(nint h)
    {
        bool r = IrohSys.awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport_is_connected((IrohSys.awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport*)h);
        IrohSys.CheckPanic();
        return r;
    }

    internal override nint Clone(nint h)
    {
        var r = IrohSys.awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport_clone((IrohSys.awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport*)h);
        IrohSys.CheckPanic();
        return (nint)r;
    }

    internal override global::System.Threading.Tasks.Task<global::AWIroh.UnstableNetReport.NetReport?> Updated(global::AWIroh.Watcher<global::AWIroh.UnstableNetReport.NetReport?> watcher, global::System.Threading.CancellationToken cancellationToken)
    {
        var __op = new IrohSys.Pending<global::AWIroh.UnstableNetReport.NetReport?>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Result_awiroh_Option_iroh_unstable_net_report_NetReport_awiroh_String*)__r;
            return IrohSys.Take_awiroh_Result_awiroh_Option_iroh_unstable_net_report_NetReport_awiroh_String(ref __v);
        }, cancellationToken);
        __op.Keep(watcher);
        __op.Start(IrohSys.awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport_updated((IrohSys.awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport*)watcher.Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    internal override global::System.Collections.Generic.IAsyncEnumerable<global::AWIroh.UnstableNetReport.NetReport?> Stream(nint h)
    {
        var __r = IrohSys.awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport_stream((IrohSys.awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport*)h);
        IrohSys.CheckPanic();
        return global::AWIroh.RStream_awiroh_Option_iroh_unstable_net_report_NetReport.Take(ref __r);
    }

    internal override global::System.Collections.Generic.IAsyncEnumerable<global::AWIroh.UnstableNetReport.NetReport?> StreamUpdatesOnly(nint h)
    {
        var __r = IrohSys.awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport_stream_updates_only((IrohSys.awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport*)h);
        IrohSys.CheckPanic();
        return global::AWIroh.RStream_awiroh_Option_iroh_unstable_net_report_NetReport.Take(ref __r);
    }

    internal override void Free(nint h)
    {
        IrohSys.awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport_free((IrohSys.awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport*)h);
    }

    internal global::System.Threading.Tasks.Task<global::AWIroh.UnstableNetReport.NetReport> Initialized(global::AWIroh.Watcher<global::AWIroh.UnstableNetReport.NetReport?> watcher, global::System.Threading.CancellationToken cancellationToken)
    {
        var __op = new IrohSys.Pending<global::AWIroh.UnstableNetReport.NetReport>(static __r =>
        {
            ref var __v = ref *(IrohSys.iroh_unstable_net_report_NetReport*)__r;
            return global::AWIroh.UnstableNetReport.NetReport.Take(ref __v);
        }, cancellationToken);
        __op.Keep(watcher);
        __op.Start(IrohSys.awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport_initialized((IrohSys.awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport*)watcher.Ptr, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }
}

/// <summary>
/// A handle to a value that's represented by one or more underlying <c>Watchable</c>s.
/// </summary>
/// <remarks>
/// <para>
/// A <c>Watcher</c> can get the current value, and will be notified when the value changes. Only the most recent value is accessible, and if the threads with the underlying <c>Watchable</c>s change the value faster than the threads with the <c>Watcher</c> can keep up with, then it'll miss in-between values. When the thread changing the <c>Watchable</c> pauses updating, the <c>Watcher</c> will always end up reporting the most recent state eventually.
/// </para>
/// <para>
/// Watchers can be modified via <c>Watcher.Map</c> to observe a value derived from the original value via a function.
/// </para>
/// <para>
/// Watchers can be combined via <c>Watcher.Or</c> to allow observing multiple values at once and getting an update in case any of the values updates.
/// </para>
/// <para>
/// One of the underlying <c>Watchable</c>s might already be dropped. In that case, the watcher will be "disconnected" and return <c>Err(Disconnected)</c> on some function calls or, when turned into a stream, that stream will end. This property can also be checked with <c>Watcher.IsConnected</c>.
/// </para>
/// </remarks>
public sealed class Watcher<T> : global::System.IDisposable
{
    private readonly WatcherOps<T> ops;
    private nint handle;

    internal Watcher(nint handle, WatcherOps<T> ops)
    {
        this.handle = handle;
        this.ops = ops;
    }

    ~Watcher()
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
        if (h != 0)
            ops.Free(h);
    }

    internal nint Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(Watcher<T>));
            return h;
        }
    }

    private nint Release()
    {
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(Watcher<T>));
        global::System.GC.SuppressFinalize(this);
        return h;
    }

    /// <summary>
    /// Updates the watcher to the latest value and returns that value.
    /// </summary>
    /// <remarks>
    /// <para>
    /// If any of the underlying <c>Watchable</c> values have been dropped, then this might return an outdated value for that watchable, specifically, the latest value that was fetched for that watchable, as opposed to the latest value that was set on the watchable before it was dropped.
    /// </para>
    /// <para>
    /// The default implementation for this is simply
    /// </para>
    /// <code>
    /// fn get(&amp;mut self) -&gt; Self::Value {
    ///     self.update();
    ///     self.peek().clone()
    /// }
    /// </code>
    /// </remarks>
    public T Get()
    {
        T r = ops.Get(Ptr);
        global::System.GC.KeepAlive(this);
        return r;
    }

    /// <summary>
    /// Updates the watcher to the latest value and returns whether it changed.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Watchers keep track of the "latest known" value they fetched. This function updates that internal value by looking up the latest value at the <c>Watchable</c>\(s\) that this watcher is linked to.
    /// </para>
    /// </remarks>
    public bool Update()
    {
        bool r = ops.Update(Ptr);
        global::System.GC.KeepAlive(this);
        return r;
    }

    /// <summary>
    /// Returns a reference to the value currently stored in the watcher.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Watchers keep track of the "latest known" value they fetched. Calling this won't update the latest value, unlike <c>Watcher.Get</c> or <c>Watcher.Update</c>.
    /// </para>
    /// <para>
    /// This can be useful if you want to avoid copying out the internal value frequently like what <c>Watcher.Get</c> will end up doing.
    /// </para>
    /// </remarks>
    public T Peek()
    {
        T r = ops.Peek(Ptr);
        global::System.GC.KeepAlive(this);
        return r;
    }

    /// <summary>
    /// Whether this watcher is still connected to all of its underlying <c>Watchable</c>s.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Returns false when any of the underlying watchables has been dropped.
    /// </para>
    /// </remarks>
    public bool IsConnected()
    {
        bool r = ops.IsConnected(Ptr);
        global::System.GC.KeepAlive(this);
        return r;
    }

    /// <summary>
    /// Returns a future completing with <c>Ok(value)</c> once a new value is set, or with <c>Err(Disconnected)</c> if the connected <c>Watchable</c> was dropped.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Cancel Safety</b>
    /// </para>
    /// <para>
    /// The returned future is cancel-safe.
    /// </para>
    /// </remarks>
    public global::System.Threading.Tasks.Task<T> Updated(global::System.Threading.CancellationToken cancellationToken = default)
    {
        return ops.Updated(this, cancellationToken);
    }

    public Watcher<T> Clone()
    {
        var r = new Watcher<T>(ops.Clone(Ptr), ops);
        global::System.GC.KeepAlive(this);
        return r;
    }

    /// <summary>
    /// Returns a stream which will yield the most recent values as items.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The first item of the stream is the current value, so that this stream can be easily used to operate on the most recent value.
    /// </para>
    /// <para>
    /// Note however, that only the last item is stored.  If the stream is not polled when an item is available it can be replaced with another item by the time it is polled.
    /// </para>
    /// <para>
    /// This stream ends once the original <c>Watchable</c> has been dropped.
    /// </para>
    /// <para>
    /// <b>Cancel Safety</b>
    /// </para>
    /// <para>
    /// The returned stream is cancel-safe.
    /// </para>
    /// </remarks>
    public global::System.Collections.Generic.IAsyncEnumerable<T> Stream()
    {
        return ops.Stream(Release());
    }

    /// <summary>
    /// Returns a stream which will yield the most recent values as items, starting from the next unobserved future value.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This means this stream will only yield values when the watched value changes, the value stored at the time the stream is created is not yielded.
    /// </para>
    /// <para>
    /// Note however, that only the last item is stored.  If the stream is not polled when an item is available it can be replaced with another item by the time it is polled.
    /// </para>
    /// <para>
    /// This stream ends once the original <c>Watchable</c> has been dropped.
    /// </para>
    /// <para>
    /// <b>Cancel Safety</b>
    /// </para>
    /// <para>
    /// The returned stream is cancel-safe.
    /// </para>
    /// </remarks>
    public global::System.Collections.Generic.IAsyncEnumerable<T> StreamUpdatesOnly()
    {
        return ops.StreamUpdatesOnly(Release());
    }
}

internal abstract class WatcherOps<T>
{
    internal abstract T Get(nint h);
    internal abstract bool Update(nint h);
    internal abstract T Peek(nint h);
    internal abstract bool IsConnected(nint h);
    internal abstract nint Clone(nint h);
    internal abstract global::System.Threading.Tasks.Task<T> Updated(Watcher<T> watcher, global::System.Threading.CancellationToken cancellationToken);
    internal abstract global::System.Collections.Generic.IAsyncEnumerable<T> Stream(nint h);
    internal abstract global::System.Collections.Generic.IAsyncEnumerable<T> StreamUpdatesOnly(nint h);
    internal abstract void Free(nint h);
}

public static class WatcherExtensions
{
    /// <summary>
    /// Returns a future completing once the value is set to <c>Some</c> value.
    /// </summary>
    /// <remarks>
    /// <para>
    /// If the current value is <c>Some</c> value, this future will resolve immediately.
    /// </para>
    /// <para>
    /// This is a utility for the common case of storing an <c>Option</c> inside a <c>Watchable</c>.
    /// </para>
    /// <para>
    /// <b>Cancel Safety</b>
    /// </para>
    /// <para>
    /// The returned future is cancel-safe.
    /// </para>
    /// </remarks>
    public static global::System.Threading.Tasks.Task<global::AWIroh.UnstableNetReport.NetReport> Initialized(this global::AWIroh.Watcher<global::AWIroh.UnstableNetReport.NetReport?> watcher, global::System.Threading.CancellationToken cancellationToken = default)
    {
        return global::AWIroh.Watcher_awiroh_Option_iroh_unstable_net_report_NetReport.Instance.Initialized(watcher, cancellationToken);
    }
}

internal sealed class CStream_iroh_address_lookup_Item
{
    private readonly global::System.Threading.CancellationTokenSource cts = new();
    private readonly global::System.Collections.Generic.IAsyncEnumerator<global::AWIroh.AddressLookup.Item> e;

    public CStream_iroh_address_lookup_Item(global::System.Collections.Generic.IAsyncEnumerable<global::AWIroh.AddressLookup.Item> s)
    {
        e = s.GetAsyncEnumerator(cts.Token);
    }

    internal unsafe IrohSys.awiroh_CStream_iroh_address_lookup_Item_VTable ToSys()
    {
        return new IrohSys.awiroh_CStream_iroh_address_lookup_Item_VTable { user = IrohSys.Callbacks.NewUser(this), drop = &Drop, next = &Next };
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static unsafe void Drop(void* user)
    {
        var h = global::System.Runtime.InteropServices.GCHandle.FromIntPtr((nint)user);
        var s = (CStream_iroh_address_lookup_Item)h.Target!;
        h.Free();
        try
        {
            s.cts.Cancel();
            _ = s.e.DisposeAsync();
        }
        catch (global::System.Exception x)
        {
            IrohSys.Callbacks.Report(x);
        }
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static unsafe void* Next(void* user, void* reply)
    {
        nint r = (nint)reply;
        try
        {
            var s = IrohSys.Callbacks.Get<CStream_iroh_address_lookup_Item>(user);
            return IrohSys.Callbacks.Async<global::AWIroh.AddressLookup.Item?>(r, true, ct => s.MoveNext(), &Ok);
        }
        catch (global::System.Exception x)
        {
            IrohSys.Callbacks.Fail(r, true, x);
            return null;
        }
    }

    private async global::System.Threading.Tasks.Task<global::AWIroh.AddressLookup.Item?> MoveNext()
    {
        return await e.MoveNextAsync() ? e.Current : null;
    }

    private static unsafe void Ok(nint reply, global::AWIroh.AddressLookup.Item? v)
    {
        IrohSys.awiroh_reply((void*)reply, IrohSys.AWIROH_REPLY_OK, v is null ? null : v.Release(), null);
    }
}

internal sealed class RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr : global::System.Collections.Generic.IAsyncEnumerable<global::AWIroh.AddressLookup.Item>
{
    private nint handle;

    private unsafe RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr(IrohSys.awiroh_RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr* handle)
    {
        this.handle = (nint)handle;
    }

    ~RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr()
    {
        Free();
    }

    private unsafe void Free()
    {
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h != 0)
            IrohSys.awiroh_RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_free((IrohSys.awiroh_RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr*)h);
    }

    internal static unsafe RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr Take(ref IrohSys.awiroh_RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr* p)
    {
        var r = new RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr(p);
        p = null;
        return r;
    }

    private unsafe global::System.Threading.Tasks.Task<(bool, global::AWIroh.AddressLookup.Item)> Next(global::System.Threading.CancellationToken cancellationToken)
    {
        var __op = new IrohSys.Pending<(bool, global::AWIroh.AddressLookup.Item)>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Option_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr*)__r;
            return __v.is_some ? (true, IrohSys.Take_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr(ref __v.value)) : (false, default!);
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.awiroh_RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_next((IrohSys.awiroh_RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr*)handle, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    public async global::System.Collections.Generic.IAsyncEnumerator<global::AWIroh.AddressLookup.Item> GetAsyncEnumerator(global::System.Threading.CancellationToken cancellationToken = default)
    {
        if (handle == 0)
            throw new global::System.InvalidOperationException("This stream has already been read.");
        try
        {
            while (true)
            {
                var (has, item) = await Next(cancellationToken);
                if (!has)
                    yield break;
                yield return item;
            }
        }
        finally
        {
            Free();
            global::System.GC.SuppressFinalize(this);
        }
    }
}

internal sealed class RStream_awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed : global::System.Collections.Generic.IAsyncEnumerable<global::AWIroh.AddressLookup.Item>
{
    private nint handle;

    private unsafe RStream_awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed(IrohSys.awiroh_RStream_awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed* handle)
    {
        this.handle = (nint)handle;
    }

    ~RStream_awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed()
    {
        Free();
    }

    private unsafe void Free()
    {
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h != 0)
            IrohSys.awiroh_RStream_awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed_free((IrohSys.awiroh_RStream_awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed*)h);
    }

    internal static unsafe RStream_awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed Take(ref IrohSys.awiroh_RStream_awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed* p)
    {
        var r = new RStream_awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed(p);
        p = null;
        return r;
    }

    private unsafe global::System.Threading.Tasks.Task<(bool, global::AWIroh.AddressLookup.Item)> Next(global::System.Threading.CancellationToken cancellationToken)
    {
        var __op = new IrohSys.Pending<(bool, global::AWIroh.AddressLookup.Item)>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Option_awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed*)__r;
            return __v.is_some ? (true, IrohSys.Take_awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed(ref __v.value)) : (false, default!);
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.awiroh_RStream_awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed_next((IrohSys.awiroh_RStream_awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed*)handle, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    public async global::System.Collections.Generic.IAsyncEnumerator<global::AWIroh.AddressLookup.Item> GetAsyncEnumerator(global::System.Threading.CancellationToken cancellationToken = default)
    {
        if (handle == 0)
            throw new global::System.InvalidOperationException("This stream has already been read.");
        try
        {
            while (true)
            {
                var (has, item) = await Next(cancellationToken);
                if (!has)
                    yield break;
                yield return item;
            }
        }
        finally
        {
            Free();
            global::System.GC.SuppressFinalize(this);
        }
    }
}

internal sealed class RStream_iroh_EndpointAddr : global::System.Collections.Generic.IAsyncEnumerable<global::AWIroh.EndpointAddr>
{
    private nint handle;

    private unsafe RStream_iroh_EndpointAddr(IrohSys.awiroh_RStream_iroh_EndpointAddr* handle)
    {
        this.handle = (nint)handle;
    }

    ~RStream_iroh_EndpointAddr()
    {
        Free();
    }

    private unsafe void Free()
    {
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h != 0)
            IrohSys.awiroh_RStream_iroh_EndpointAddr_free((IrohSys.awiroh_RStream_iroh_EndpointAddr*)h);
    }

    internal static unsafe RStream_iroh_EndpointAddr Take(ref IrohSys.awiroh_RStream_iroh_EndpointAddr* p)
    {
        var r = new RStream_iroh_EndpointAddr(p);
        p = null;
        return r;
    }

    private unsafe global::System.Threading.Tasks.Task<(bool, global::AWIroh.EndpointAddr)> Next(global::System.Threading.CancellationToken cancellationToken)
    {
        var __op = new IrohSys.Pending<(bool, global::AWIroh.EndpointAddr)>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Option_iroh_EndpointAddr*)__r;
            return __v.is_some ? (true, global::AWIroh.EndpointAddr.Take(ref __v.value)) : (false, default!);
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.awiroh_RStream_iroh_EndpointAddr_next((IrohSys.awiroh_RStream_iroh_EndpointAddr*)handle, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    public async global::System.Collections.Generic.IAsyncEnumerator<global::AWIroh.EndpointAddr> GetAsyncEnumerator(global::System.Threading.CancellationToken cancellationToken = default)
    {
        if (handle == 0)
            throw new global::System.InvalidOperationException("This stream has already been read.");
        try
        {
            while (true)
            {
                var (has, item) = await Next(cancellationToken);
                if (!has)
                    yield break;
                yield return item;
            }
        }
        finally
        {
            Free();
            global::System.GC.SuppressFinalize(this);
        }
    }
}

internal sealed class RStream_awiroh_Vec_iroh_endpoint_RelayStatus_ptr : global::System.Collections.Generic.IAsyncEnumerable<global::AWIroh.Endpoint.RelayStatus[]>
{
    private nint handle;

    private unsafe RStream_awiroh_Vec_iroh_endpoint_RelayStatus_ptr(IrohSys.awiroh_RStream_awiroh_Vec_iroh_endpoint_RelayStatus_ptr* handle)
    {
        this.handle = (nint)handle;
    }

    ~RStream_awiroh_Vec_iroh_endpoint_RelayStatus_ptr()
    {
        Free();
    }

    private unsafe void Free()
    {
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h != 0)
            IrohSys.awiroh_RStream_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_free((IrohSys.awiroh_RStream_awiroh_Vec_iroh_endpoint_RelayStatus_ptr*)h);
    }

    internal static unsafe RStream_awiroh_Vec_iroh_endpoint_RelayStatus_ptr Take(ref IrohSys.awiroh_RStream_awiroh_Vec_iroh_endpoint_RelayStatus_ptr* p)
    {
        var r = new RStream_awiroh_Vec_iroh_endpoint_RelayStatus_ptr(p);
        p = null;
        return r;
    }

    private unsafe global::System.Threading.Tasks.Task<(bool, global::AWIroh.Endpoint.RelayStatus[])> Next(global::System.Threading.CancellationToken cancellationToken)
    {
        var __op = new IrohSys.Pending<(bool, global::AWIroh.Endpoint.RelayStatus[])>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Option_awiroh_Vec_iroh_endpoint_RelayStatus_ptr*)__r;
            return __v.is_some ? (true, IrohSys.Take_awiroh_Vec_iroh_endpoint_RelayStatus_ptr(ref __v.value)) : (false, default!);
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.awiroh_RStream_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_next((IrohSys.awiroh_RStream_awiroh_Vec_iroh_endpoint_RelayStatus_ptr*)handle, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    public async global::System.Collections.Generic.IAsyncEnumerator<global::AWIroh.Endpoint.RelayStatus[]> GetAsyncEnumerator(global::System.Threading.CancellationToken cancellationToken = default)
    {
        if (handle == 0)
            throw new global::System.InvalidOperationException("This stream has already been read.");
        try
        {
            while (true)
            {
                var (has, item) = await Next(cancellationToken);
                if (!has)
                    yield break;
                yield return item;
            }
        }
        finally
        {
            Free();
            global::System.GC.SuppressFinalize(this);
        }
    }
}

internal sealed class RStream_awiroh_Option_iroh_unstable_net_report_NetReport : global::System.Collections.Generic.IAsyncEnumerable<global::AWIroh.UnstableNetReport.NetReport?>
{
    private nint handle;

    private unsafe RStream_awiroh_Option_iroh_unstable_net_report_NetReport(IrohSys.awiroh_RStream_awiroh_Option_iroh_unstable_net_report_NetReport* handle)
    {
        this.handle = (nint)handle;
    }

    ~RStream_awiroh_Option_iroh_unstable_net_report_NetReport()
    {
        Free();
    }

    private unsafe void Free()
    {
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h != 0)
            IrohSys.awiroh_RStream_awiroh_Option_iroh_unstable_net_report_NetReport_free((IrohSys.awiroh_RStream_awiroh_Option_iroh_unstable_net_report_NetReport*)h);
    }

    internal static unsafe RStream_awiroh_Option_iroh_unstable_net_report_NetReport Take(ref IrohSys.awiroh_RStream_awiroh_Option_iroh_unstable_net_report_NetReport* p)
    {
        var r = new RStream_awiroh_Option_iroh_unstable_net_report_NetReport(p);
        p = null;
        return r;
    }

    private unsafe global::System.Threading.Tasks.Task<(bool, global::AWIroh.UnstableNetReport.NetReport?)> Next(global::System.Threading.CancellationToken cancellationToken)
    {
        var __op = new IrohSys.Pending<(bool, global::AWIroh.UnstableNetReport.NetReport?)>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Option_awiroh_Option_iroh_unstable_net_report_NetReport*)__r;
            return __v.is_some ? (true, IrohSys.Take_awiroh_Option_iroh_unstable_net_report_NetReport(ref __v.value)) : (false, default!);
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.awiroh_RStream_awiroh_Option_iroh_unstable_net_report_NetReport_next((IrohSys.awiroh_RStream_awiroh_Option_iroh_unstable_net_report_NetReport*)handle, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    public async global::System.Collections.Generic.IAsyncEnumerator<global::AWIroh.UnstableNetReport.NetReport?> GetAsyncEnumerator(global::System.Threading.CancellationToken cancellationToken = default)
    {
        if (handle == 0)
            throw new global::System.InvalidOperationException("This stream has already been read.");
        try
        {
            while (true)
            {
                var (has, item) = await Next(cancellationToken);
                if (!has)
                    yield break;
                yield return item;
            }
        }
        finally
        {
            Free();
            global::System.GC.SuppressFinalize(this);
        }
    }
}

internal sealed class RStream_awiroh_Result_std_net_IpAddr_iroh_dns_DnsError : global::System.Collections.Generic.IAsyncEnumerable<global::System.Net.IPAddress>
{
    private nint handle;

    private unsafe RStream_awiroh_Result_std_net_IpAddr_iroh_dns_DnsError(IrohSys.awiroh_RStream_awiroh_Result_std_net_IpAddr_iroh_dns_DnsError* handle)
    {
        this.handle = (nint)handle;
    }

    ~RStream_awiroh_Result_std_net_IpAddr_iroh_dns_DnsError()
    {
        Free();
    }

    private unsafe void Free()
    {
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h != 0)
            IrohSys.awiroh_RStream_awiroh_Result_std_net_IpAddr_iroh_dns_DnsError_free((IrohSys.awiroh_RStream_awiroh_Result_std_net_IpAddr_iroh_dns_DnsError*)h);
    }

    internal static unsafe RStream_awiroh_Result_std_net_IpAddr_iroh_dns_DnsError Take(ref IrohSys.awiroh_RStream_awiroh_Result_std_net_IpAddr_iroh_dns_DnsError* p)
    {
        var r = new RStream_awiroh_Result_std_net_IpAddr_iroh_dns_DnsError(p);
        p = null;
        return r;
    }

    private unsafe global::System.Threading.Tasks.Task<(bool, global::System.Net.IPAddress)> Next(global::System.Threading.CancellationToken cancellationToken)
    {
        var __op = new IrohSys.Pending<(bool, global::System.Net.IPAddress)>(static __r =>
        {
            ref var __v = ref *(IrohSys.awiroh_Option_awiroh_Result_std_net_IpAddr_iroh_dns_DnsError*)__r;
            return __v.is_some ? (true, IrohSys.Take_awiroh_Result_std_net_IpAddr_iroh_dns_DnsError(ref __v.value)) : (false, default!);
        }, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.awiroh_RStream_awiroh_Result_std_net_IpAddr_iroh_dns_DnsError_next((IrohSys.awiroh_RStream_awiroh_Result_std_net_IpAddr_iroh_dns_DnsError*)handle, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }

    public async global::System.Collections.Generic.IAsyncEnumerator<global::System.Net.IPAddress> GetAsyncEnumerator(global::System.Threading.CancellationToken cancellationToken = default)
    {
        if (handle == 0)
            throw new global::System.InvalidOperationException("This stream has already been read.");
        try
        {
            while (true)
            {
                var (has, item) = await Next(cancellationToken);
                if (!has)
                    yield break;
                yield return item;
            }
        }
        finally
        {
            Free();
            global::System.GC.SuppressFinalize(this);
        }
    }
}
