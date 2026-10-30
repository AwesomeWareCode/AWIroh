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

}

