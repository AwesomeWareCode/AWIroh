#pragma warning disable CS1591

namespace AWIroh.AddressLookup.Pkarr;

public static unsafe partial class Module
{
    /// <summary>
    /// The production pkarr relay run by <see href="https://n0.computer">number 0</see>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This server is both a pkarr relay server as well as a DNS resolver, see the module documentation.  However it does not interact with the Mainline DHT, so is a more central service.  It is a reliable service to use for address lookup.
    /// </para>
    /// </remarks>
    public const string N0DnsPkarrRelayProd = IrohSys.iroh_address_lookup_pkarr_N0_DNS_PKARR_RELAY_PROD;

    /// <summary>
    /// The testing pkarr relay run by <see href="https://n0.computer">number 0</see>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This server operates similarly to <c>N0_DNS_PKARR_RELAY_PROD</c> but is not as reliable. It is meant for more experimental use and testing purposes.
    /// </para>
    /// </remarks>
    public const string N0DnsPkarrRelayStaging = IrohSys.iroh_address_lookup_pkarr_N0_DNS_PKARR_RELAY_STAGING;

    /// <summary>
    /// Default TTL for the records in the pkarr signed packet.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The Time To Live (TTL) tells DNS caches how long to store a record. It is ignored by the <c>iroh-dns-server</c>, e.g. as running on <c>N0_DNS_PKARR_RELAY_PROD</c>, as the home server keeps the records for the domain. When using the pkarr relay no DNS is involved and the setting is ignored.
    /// </para>
    /// </remarks>
    public const uint DefaultPkarrTtl = IrohSys.iroh_address_lookup_pkarr_DEFAULT_PKARR_TTL;

    /// <summary>
    /// Interval in which to republish the endpoint info even if unchanged: 5 minutes.
    /// </summary>
    public static readonly global::System.TimeSpan DefaultRepublishInterval = IrohSys.ToTimeSpan(IrohSys.iroh_address_lookup_pkarr_DEFAULT_REPUBLISH_INTERVAL);
}

/// <summary>
/// Builder for <see cref="AWIroh.AddressLookup.Pkarr.PkarrPublisher"/>.
/// </summary>
/// <remarks>
/// <para>
/// See <c>PkarrPublisher.Builder</c>.
/// </para>
/// </remarks>
public sealed unsafe partial class PkarrPublisherBuilder : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal PkarrPublisherBuilder(IrohSys.iroh_address_lookup_pkarr_PkarrPublisherBuilder* handle)
    {
        this.handle = (nint)handle;
    }

    ~PkarrPublisherBuilder()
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
            IrohSys.iroh_address_lookup_pkarr_PkarrPublisherBuilder_free((IrohSys.iroh_address_lookup_pkarr_PkarrPublisherBuilder*)h);
    }

    internal IrohSys.iroh_address_lookup_pkarr_PkarrPublisherBuilder* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(PkarrPublisherBuilder));
            return (IrohSys.iroh_address_lookup_pkarr_PkarrPublisherBuilder*)h;
        }
    }

    internal IrohSys.iroh_address_lookup_pkarr_PkarrPublisherBuilder* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This PkarrPublisherBuilder is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(PkarrPublisherBuilder));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_address_lookup_pkarr_PkarrPublisherBuilder*)h;
    }

    internal static global::AWIroh.AddressLookup.Pkarr.PkarrPublisherBuilder Take(ref IrohSys.iroh_address_lookup_pkarr_PkarrPublisherBuilder* p)
    {
        var r = new global::AWIroh.AddressLookup.Pkarr.PkarrPublisherBuilder(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.AddressLookup.Pkarr.PkarrPublisherBuilder Borrow(IrohSys.iroh_address_lookup_pkarr_PkarrPublisherBuilder* p)
    {
        var r = new global::AWIroh.AddressLookup.Pkarr.PkarrPublisherBuilder(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

}

