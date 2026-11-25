#pragma warning disable CS1591

namespace AWIroh.EndpointInfo;

/// <summary>
/// Data about an endpoint that may be published to and resolved from discovery services.
/// </summary>
/// <remarks>
/// <para>
/// This includes an optional <see cref="AWIroh.RelayUrl"/>, a set of direct addresses, and the optional <see cref="AWIroh.EndpointInfo.UserData"/>, a string that can be set by applications and is not parsed or used by iroh itself.
/// </para>
/// <para>
/// This struct does not include the endpoint's <c>EndpointId</c>, only the data *about* a certain endpoint. See <see cref="AWIroh.EndpointInfo.EndpointInfo"/> for a struct that contains a <c>EndpointId</c> with associated <see cref="AWIroh.EndpointInfo.EndpointData"/>.
/// </para>
/// </remarks>
public sealed unsafe partial class EndpointData : global::System.IDisposable, global::System.IEquatable<global::AWIroh.EndpointInfo.EndpointData>
{
    private nint handle;
    private bool borrowed;

    internal EndpointData(IrohSys.iroh_endpoint_info_EndpointData* handle)
    {
        this.handle = (nint)handle;
    }

    ~EndpointData()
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
            IrohSys.iroh_endpoint_info_EndpointData_free((IrohSys.iroh_endpoint_info_EndpointData*)h);
    }

    internal IrohSys.iroh_endpoint_info_EndpointData* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(EndpointData));
            return (IrohSys.iroh_endpoint_info_EndpointData*)h;
        }
    }

    internal IrohSys.iroh_endpoint_info_EndpointData* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This EndpointData is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(EndpointData));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_info_EndpointData*)h;
    }

    internal static global::AWIroh.EndpointInfo.EndpointData Take(ref IrohSys.iroh_endpoint_info_EndpointData* p)
    {
        var r = new global::AWIroh.EndpointInfo.EndpointData(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.EndpointInfo.EndpointData Borrow(IrohSys.iroh_endpoint_info_EndpointData* p)
    {
        var r = new global::AWIroh.EndpointInfo.EndpointData(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Creates a new <see cref="AWIroh.EndpointInfo.EndpointData"/> with given list of transport addresses.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The address order is preserved, so it can encode priority for address lookup services, should they not fit into e.g. a single DNS packet otherwise.
    /// </para>
    /// <para>
    /// If the addresses contain duplicate entries, those entries are removed.
    /// </para>
    /// </remarks>
    public static unsafe global::AWIroh.EndpointInfo.EndpointData New(global::AWIroh.TransportAddr[] @addrs)
    {
        using var __a = new IrohSys.Arena();
        var __a_addrs = IrohSys.ToSys_awiroh_Vec_iroh_TransportAddr(@addrs, __a);
        var __r = IrohSys.iroh_endpoint_info_EndpointData_new(&__a_addrs);
        IrohSys.CheckPanic();
        return global::AWIroh.EndpointInfo.EndpointData.Take(ref __r);
    }

    /// <summary>
    /// Sets the user-defined data and returns the updated endpoint info.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Useful for calling on construction after <c>EndpointData.New</c> or <c>EndpointData.FromIter</c>.
    /// </para>
    /// <para>
    /// See also <c>SetUserData</c>.
    /// </para>
    /// </remarks>
    public unsafe global::AWIroh.EndpointInfo.EndpointData WithUserData(global::AWIroh.EndpointInfo.UserData @user_data)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_info_EndpointData_with_user_data(Release(), @user_data.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.EndpointInfo.EndpointData.Take(ref __r);
    }

    /// <summary>
    /// Adds the relay URL to the end of the endpoint data, unless it already existed.
    /// </summary>
    public unsafe void AddRelayUrl(global::AWIroh.RelayUrl @relay_url)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_info_EndpointData_add_relay_url(Ptr, @relay_url.Release());
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Adds addresses in order with duplicates or already existing addresses filtered out.
    /// </summary>
    public unsafe void AddIpAddrs(global::System.Net.IPEndPoint[] @addresses)
    {
        using var __a = new IrohSys.Arena();
        var __a_addresses = IrohSys.ToSys_awiroh_Vec_std_net_SocketAddr(@addresses, __a);
        IrohSys.iroh_endpoint_info_EndpointData_add_ip_addrs(Ptr, &__a_addresses);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Adds addresses to the endpoint data in the given order, but with duplicates filtered.
    /// </summary>
    public unsafe void AddAddrs(global::AWIroh.TransportAddr[] @addrs)
    {
        using var __a = new IrohSys.Arena();
        var __a_addrs = IrohSys.ToSys_awiroh_Vec_iroh_TransportAddr(@addrs, __a);
        IrohSys.iroh_endpoint_info_EndpointData_add_addrs(Ptr, &__a_addrs);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Sets the user-defined data.
    /// </summary>
    public unsafe void SetUserData(global::AWIroh.EndpointInfo.UserData? @user_data)
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_info_EndpointData_set_user_data(Ptr, (@user_data == null ? null : __a.Keep(@user_data).Ptr));
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Removes all direct addresses from the endpoint data.
    /// </summary>
    public unsafe void ClearIpAddrs()
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_info_EndpointData_clear_ip_addrs(Ptr);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Removes all relay URLs from the endpoint data.
    /// </summary>
    public unsafe void ClearRelayUrls()
    {
        using var __a = new IrohSys.Arena();
        IrohSys.iroh_endpoint_info_EndpointData_clear_relay_urls(Ptr);
        IrohSys.CheckPanic();
    }

    /// <summary>
    /// Returns the relay URL of the endpoint.
    /// </summary>
    public unsafe global::AWIroh.RelayUrl[] RelayUrls()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_info_EndpointData_relay_urls(Ptr);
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

    /// <summary>
    /// Returns the optional user-defined data of the endpoint.
    /// </summary>
    public unsafe global::AWIroh.EndpointInfo.UserData? UserData()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_info_EndpointData_user_data(Ptr);
        IrohSys.CheckPanic();
        return (__r == null ? null : global::AWIroh.EndpointInfo.UserData.Take(ref __r));
    }

    /// <summary>
    /// Returns the direct addresses of the endpoint.
    /// </summary>
    public unsafe global::System.Net.IPEndPoint[] IpAddrs()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_info_EndpointData_ip_addrs(Ptr);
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
    /// Returns the full list of all known addresses.
    /// </summary>
    public unsafe global::AWIroh.TransportAddr[] Addrs()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_info_EndpointData_addrs(Ptr);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Vec_iroh_TransportAddr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Vec_iroh_TransportAddr(&__r);
        }
    }

    /// <summary>
    /// Returns whether this has any addresses.
    /// </summary>
    public unsafe bool HasAddrs()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_info_EndpointData_has_addrs(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    public unsafe global::AWIroh.EndpointInfo.EndpointData Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_info_EndpointData_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.EndpointInfo.EndpointData.Take(ref __r);
    }

    public static unsafe global::AWIroh.EndpointInfo.EndpointData Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_info_EndpointData_default();
        IrohSys.CheckPanic();
        return global::AWIroh.EndpointInfo.EndpointData.Take(ref __r);
    }

    public bool Equals(global::AWIroh.EndpointInfo.EndpointData? other)
    {
        return other is not null && EqualsCore(other);
    }

    private unsafe bool EqualsCore(global::AWIroh.EndpointInfo.EndpointData @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_info_EndpointData_eq(Ptr, __a.Keep(@other).Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    public static unsafe global::AWIroh.EndpointInfo.EndpointData From(global::AWIroh.TransportAddr[] @value)
    {
        using var __a = new IrohSys.Arena();
        var __a_value = IrohSys.ToSys_awiroh_Vec_iroh_TransportAddr(@value, __a);
        var __r = IrohSys.iroh_endpoint_info_EndpointData_from_0(&__a_value);
        IrohSys.CheckPanic();
        return global::AWIroh.EndpointInfo.EndpointData.Take(ref __r);
    }

    public static unsafe global::AWIroh.EndpointInfo.EndpointData From(global::System.Net.IPEndPoint[] @value)
    {
        using var __a = new IrohSys.Arena();
        var __a_value = IrohSys.ToSys_awiroh_Vec_std_net_SocketAddr(@value, __a);
        var __r = IrohSys.iroh_endpoint_info_EndpointData_from_1(&__a_value);
        IrohSys.CheckPanic();
        return global::AWIroh.EndpointInfo.EndpointData.Take(ref __r);
    }

    public static unsafe global::AWIroh.EndpointInfo.EndpointData From(global::AWIroh.EndpointAddr @value)
    {
        using var __a = new IrohSys.Arena();
        var __a_value = @value.ToSys(__a);
        var __r = IrohSys.iroh_endpoint_info_EndpointData_from_2(&__a_value);
        IrohSys.CheckPanic();
        return global::AWIroh.EndpointInfo.EndpointData.Take(ref __r);
    }

    public override bool Equals(object? obj)
    {
        return obj is global::AWIroh.EndpointInfo.EndpointData other && Equals(other);
    }

    public static bool operator ==(global::AWIroh.EndpointInfo.EndpointData? left, global::AWIroh.EndpointInfo.EndpointData? right)
    {
        return left is null ? right is null : right is not null && left.Equals(right);
    }

    public static bool operator !=(global::AWIroh.EndpointInfo.EndpointData? left, global::AWIroh.EndpointInfo.EndpointData? right)
    {
        return !(left == right);
    }

    public override int GetHashCode()
    {
        return 0;
    }
}

/// <summary>
/// A filter and/or reordering function applied to transport addresses, typically used by AddressLookup services in iroh before publishing.
/// </summary>
/// <remarks>
/// <para>
/// Takes the full set of transport addresses and returns them as an ordered <c>Vec</c>, allowing both filtering (by omitting addresses) and reordering (by controlling the output order). A <c>BTreeSet</c> cannot preserve a custom order, so the return type is <c>Vec</c> to make reordering possible.
/// </para>
/// <para>
/// See the documentation for each address lookup implementation for details on what additional filtering the implementation may perform on top.
/// </para>
/// </remarks>
public sealed unsafe partial class AddrFilter : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal AddrFilter(IrohSys.iroh_endpoint_info_AddrFilter* handle)
    {
        this.handle = (nint)handle;
    }

    ~AddrFilter()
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
            IrohSys.iroh_endpoint_info_AddrFilter_free((IrohSys.iroh_endpoint_info_AddrFilter*)h);
    }

    internal IrohSys.iroh_endpoint_info_AddrFilter* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(AddrFilter));
            return (IrohSys.iroh_endpoint_info_AddrFilter*)h;
        }
    }

    internal IrohSys.iroh_endpoint_info_AddrFilter* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This AddrFilter is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(AddrFilter));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_info_AddrFilter*)h;
    }

    internal static global::AWIroh.EndpointInfo.AddrFilter Take(ref IrohSys.iroh_endpoint_info_AddrFilter* p)
    {
        var r = new global::AWIroh.EndpointInfo.AddrFilter(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.EndpointInfo.AddrFilter Borrow(IrohSys.iroh_endpoint_info_AddrFilter* p)
    {
        var r = new global::AWIroh.EndpointInfo.AddrFilter(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Create a new <see cref="AWIroh.EndpointInfo.AddrFilter"/>
    /// </summary>
    public static unsafe global::AWIroh.EndpointInfo.AddrFilter New(global::System.Func<global::AWIroh.TransportAddr[], global::AWIroh.TransportAddr[]> @f)
    {
        using var __a = new IrohSys.Arena();
        var __a_f = global::AWIroh.Closure_iroh_endpoint_info_AddrFilter_new_f.ToSys(@f);
        var __r = IrohSys.iroh_endpoint_info_AddrFilter_new(&__a_f);
        IrohSys.CheckPanic();
        return global::AWIroh.EndpointInfo.AddrFilter.Take(ref __r);
    }

    /// <summary>
    /// Constructs a filter that doesn't filter addresses and passes all through.
    /// </summary>
    public static unsafe global::AWIroh.EndpointInfo.AddrFilter Unfiltered()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_info_AddrFilter_unfiltered();
        IrohSys.CheckPanic();
        return global::AWIroh.EndpointInfo.AddrFilter.Take(ref __r);
    }

    /// <summary>
    /// Only keep relay addresses.
    /// </summary>
    public static unsafe global::AWIroh.EndpointInfo.AddrFilter RelayOnly()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_info_AddrFilter_relay_only();
        IrohSys.CheckPanic();
        return global::AWIroh.EndpointInfo.AddrFilter.Take(ref __r);
    }

    /// <summary>
    /// Only keep direct IP addresses.
    /// </summary>
    public static unsafe global::AWIroh.EndpointInfo.AddrFilter IpOnly()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_info_AddrFilter_ip_only();
        IrohSys.CheckPanic();
        return global::AWIroh.EndpointInfo.AddrFilter.Take(ref __r);
    }

    public unsafe global::AWIroh.EndpointInfo.AddrFilter Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_info_AddrFilter_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.EndpointInfo.AddrFilter.Take(ref __r);
    }

    public static unsafe global::AWIroh.EndpointInfo.AddrFilter Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_info_AddrFilter_default();
        IrohSys.CheckPanic();
        return global::AWIroh.EndpointInfo.AddrFilter.Take(ref __r);
    }
}

/// <summary>
/// User-defined data that can be published and resolved through endpoint discovery.
/// </summary>
/// <remarks>
/// <para>
/// Under the hood this is a UTF-8 string no longer than <c>UserData.MAX_LENGTH</c> bytes.
/// </para>
/// <para>
/// Iroh does not keep track of or examine the user-defined data.
/// </para>
/// <para>
/// <c>UserData</c> implements <c>FromStr</c> and <c>TryFrom&lt;String&gt;</c>, so you can convert <c>&amp;str</c> and <c>String</c> into <c>UserData</c> easily.
/// </para>
/// </remarks>
public sealed unsafe partial class UserData : global::System.IDisposable, global::System.IComparable<global::AWIroh.EndpointInfo.UserData>, global::System.IEquatable<global::AWIroh.EndpointInfo.UserData>
{
    private nint handle;
    private bool borrowed;

    internal UserData(IrohSys.iroh_endpoint_info_UserData* handle)
    {
        this.handle = (nint)handle;
    }

    ~UserData()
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
            IrohSys.iroh_endpoint_info_UserData_free((IrohSys.iroh_endpoint_info_UserData*)h);
    }

    internal IrohSys.iroh_endpoint_info_UserData* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(UserData));
            return (IrohSys.iroh_endpoint_info_UserData*)h;
        }
    }

    internal IrohSys.iroh_endpoint_info_UserData* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This UserData is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(UserData));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_info_UserData*)h;
    }

    internal static global::AWIroh.EndpointInfo.UserData Take(ref IrohSys.iroh_endpoint_info_UserData* p)
    {
        var r = new global::AWIroh.EndpointInfo.UserData(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.EndpointInfo.UserData Borrow(IrohSys.iroh_endpoint_info_UserData* p)
    {
        var r = new global::AWIroh.EndpointInfo.UserData(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// The max byte length allowed for user-defined data.
    /// </summary>
    /// <remarks>
    /// <para>
    /// In DNS discovery services, the user-defined data is stored in a TXT record character string, which has a max length of 255 bytes. We need to subtract the <c>user-data=</c> prefix, which leaves 245 bytes for the actual user-defined data.
    /// </para>
    /// </remarks>
    public const nuint MaxLength = IrohSys.iroh_endpoint_info_UserData_MAX_LENGTH;

    public unsafe global::AWIroh.EndpointInfo.UserData Clone()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_info_UserData_clone(Ptr);
        IrohSys.CheckPanic();
        return global::AWIroh.EndpointInfo.UserData.Take(ref __r);
    }

    public bool Equals(global::AWIroh.EndpointInfo.UserData? other)
    {
        return other is not null && EqualsCore(other);
    }

    private unsafe bool EqualsCore(global::AWIroh.EndpointInfo.UserData @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_info_UserData_eq(Ptr, __a.Keep(@other).Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    public int CompareTo(global::AWIroh.EndpointInfo.UserData? other)
    {
        return other is null ? 1 : CompareToCore(other);
    }

    private unsafe sbyte CompareToCore(global::AWIroh.EndpointInfo.UserData @other)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_info_UserData_cmp(Ptr, __a.Keep(@other).Ptr);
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
        var __r = IrohSys.iroh_endpoint_info_UserData_hash(Ptr);
        IrohSys.CheckPanic();
        return __r;
    }

    public static unsafe global::AWIroh.EndpointInfo.UserData TryFrom(string @value)
    {
        using var __a = new IrohSys.Arena();
        var __a_value = __a.String(@value);
        var __r = IrohSys.iroh_endpoint_info_UserData_try_from_0(&__a_value);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_endpoint_info_UserData_ptr_iroh_endpoint_info_MaxLengthExceededError_ptr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_endpoint_info_UserData_ptr_iroh_endpoint_info_MaxLengthExceededError_ptr(&__r);
        }
    }

    public static unsafe global::AWIroh.EndpointInfo.UserData Parse(string @s)
    {
        using var __a = new IrohSys.Arena();
        var __a_s = __a.String(@s);
        var __r = IrohSys.iroh_endpoint_info_UserData_from_str(&__a_s);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Result_iroh_endpoint_info_UserData_ptr_iroh_endpoint_info_MaxLengthExceededError_ptr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Result_iroh_endpoint_info_UserData_ptr_iroh_endpoint_info_MaxLengthExceededError_ptr(&__r);
        }
    }

    public override unsafe string ToString()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_info_UserData_to_string(Ptr);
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
        return obj is global::AWIroh.EndpointInfo.UserData other && Equals(other);
    }

    public static bool operator ==(global::AWIroh.EndpointInfo.UserData? left, global::AWIroh.EndpointInfo.UserData? right)
    {
        return left is null ? right is null : right is not null && left.Equals(right);
    }

    public static bool operator !=(global::AWIroh.EndpointInfo.UserData? left, global::AWIroh.EndpointInfo.UserData? right)
    {
        return !(left == right);
    }
}

/// <summary>
/// Error returned when an input value is too long for <see cref="AWIroh.EndpointInfo.UserData"/>.
/// </summary>
public sealed unsafe partial class MaxLengthExceededError : global::System.IDisposable
{
    private nint handle;
    private bool borrowed;

    internal MaxLengthExceededError(IrohSys.iroh_endpoint_info_MaxLengthExceededError* handle)
    {
        this.handle = (nint)handle;
    }

    ~MaxLengthExceededError()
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
            IrohSys.iroh_endpoint_info_MaxLengthExceededError_free((IrohSys.iroh_endpoint_info_MaxLengthExceededError*)h);
    }

    internal IrohSys.iroh_endpoint_info_MaxLengthExceededError* Ptr
    {
        get
        {
            nint h = handle;
            if (h == 0)
                throw new global::System.ObjectDisposedException(nameof(MaxLengthExceededError));
            return (IrohSys.iroh_endpoint_info_MaxLengthExceededError*)h;
        }
    }

    internal IrohSys.iroh_endpoint_info_MaxLengthExceededError* Release()
    {
        if (borrowed)
            throw new global::System.InvalidOperationException("This MaxLengthExceededError is only borrowed for the duration of a callback, and can't be moved into iroh.");
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h == 0)
            throw new global::System.ObjectDisposedException(nameof(MaxLengthExceededError));
        global::System.GC.SuppressFinalize(this);
        return (IrohSys.iroh_endpoint_info_MaxLengthExceededError*)h;
    }

    internal static global::AWIroh.EndpointInfo.MaxLengthExceededError Take(ref IrohSys.iroh_endpoint_info_MaxLengthExceededError* p)
    {
        var r = new global::AWIroh.EndpointInfo.MaxLengthExceededError(p);
        p = null;
        return r;
    }

    internal static global::AWIroh.EndpointInfo.MaxLengthExceededError Borrow(IrohSys.iroh_endpoint_info_MaxLengthExceededError* p)
    {
        var r = new global::AWIroh.EndpointInfo.MaxLengthExceededError(p);
        r.borrowed = true;
        global::System.GC.SuppressFinalize(r);
        return r;
    }

    internal void Invalidate()
    {
        handle = 0;
    }

    /// <summary>
    /// Creates a new <see cref="AWIroh.EndpointInfo.MaxLengthExceededError"/> error.
    /// </summary>
    public static unsafe global::AWIroh.EndpointInfo.MaxLengthExceededError New()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_info_MaxLengthExceededError_new();
        IrohSys.CheckPanic();
        return global::AWIroh.EndpointInfo.MaxLengthExceededError.Take(ref __r);
    }

    public static unsafe global::AWIroh.EndpointInfo.MaxLengthExceededError From(global::AWIroh.EndpointInfo.MaxLengthExceededError @value)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_info_MaxLengthExceededError_from_0(@value.Release());
        IrohSys.CheckPanic();
        return global::AWIroh.EndpointInfo.MaxLengthExceededError.Take(ref __r);
    }

    public override unsafe string ToString()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_info_MaxLengthExceededError_to_string(Ptr);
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
/// Information about an endpoint that may be published to and resolved from discovery services.
/// </summary>
/// <remarks>
/// <para>
/// This struct couples a <c>EndpointId</c> with its associated <see cref="AWIroh.EndpointInfo.EndpointData"/>.
/// </para>
/// </remarks>
public sealed unsafe partial record EndpointInfo
{
    /// <summary>
    /// The <c>EndpointId</c> of the endpoint this is about.
    /// </summary>
    public required global::AWIroh.PublicKey EndpointId { get; init; }

    /// <summary>
    /// The information published about the endpoint.
    /// </summary>
    public required global::AWIroh.EndpointInfo.EndpointData Data { get; init; }

    internal static global::AWIroh.EndpointInfo.EndpointInfo Take(ref IrohSys.iroh_endpoint_info_EndpointInfo s)
    {
        return new global::AWIroh.EndpointInfo.EndpointInfo
        {
            EndpointId = new global::AWIroh.PublicKey(s.endpoint_id),
            Data = global::AWIroh.EndpointInfo.EndpointData.Take(ref s.data),
        };
    }

    internal IrohSys.iroh_endpoint_info_EndpointInfo ToSys(IrohSys.Arena a)
    {
        var r = new IrohSys.iroh_endpoint_info_EndpointInfo
        {
            endpoint_id = EndpointId.inner,
            data = a.Keep(Data).Ptr,
        };
        return r;
    }

    /// <summary>
    /// Creates a new <see cref="AWIroh.EndpointInfo.EndpointInfo"/> with an empty <see cref="AWIroh.EndpointInfo.EndpointData"/>.
    /// </summary>
    public static unsafe global::AWIroh.EndpointInfo.EndpointInfo New(global::AWIroh.PublicKey @endpoint_id)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_info_EndpointInfo_new(@endpoint_id.inner);
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.EndpointInfo.EndpointInfo.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_endpoint_info_EndpointInfo(&__r);
        }
    }

    /// <summary>
    /// Creates a new <see cref="AWIroh.EndpointInfo.EndpointInfo"/> from its parts.
    /// </summary>
    public static unsafe global::AWIroh.EndpointInfo.EndpointInfo FromParts(global::AWIroh.PublicKey @endpoint_id, global::AWIroh.EndpointInfo.EndpointData @data)
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_endpoint_info_EndpointInfo_from_parts(@endpoint_id.inner, @data.Release());
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.EndpointInfo.EndpointInfo.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_endpoint_info_EndpointInfo(&__r);
        }
    }

    /// <summary>
    /// Adds the relay URL and returns the updated endpoint info.
    /// </summary>
    public unsafe global::AWIroh.EndpointInfo.EndpointInfo WithRelayUrl(global::AWIroh.RelayUrl @relay_url)
    {
        using var __a = new IrohSys.Arena();
        var __self = ToSys(__a);
        var __r = IrohSys.iroh_endpoint_info_EndpointInfo_with_relay_url(&__self, @relay_url.Release());
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.EndpointInfo.EndpointInfo.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_endpoint_info_EndpointInfo(&__r);
        }
    }

    /// <summary>
    /// Sets the IP based addresses and returns the updated endpoint info.
    /// </summary>
    public unsafe global::AWIroh.EndpointInfo.EndpointInfo WithIpAddrs(global::System.Net.IPEndPoint[] @addrs)
    {
        using var __a = new IrohSys.Arena();
        var __self = ToSys(__a);
        var __a_addrs = IrohSys.ToSys_awiroh_Vec_std_net_SocketAddr(@addrs, __a);
        var __r = IrohSys.iroh_endpoint_info_EndpointInfo_with_ip_addrs(&__self, &__a_addrs);
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.EndpointInfo.EndpointInfo.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_endpoint_info_EndpointInfo(&__r);
        }
    }

    /// <summary>
    /// Sets the user-defined data and returns the updated endpoint info.
    /// </summary>
    public unsafe global::AWIroh.EndpointInfo.EndpointInfo WithUserData(global::AWIroh.EndpointInfo.UserData? @user_data)
    {
        using var __a = new IrohSys.Arena();
        var __self = ToSys(__a);
        var __r = IrohSys.iroh_endpoint_info_EndpointInfo_with_user_data(&__self, (@user_data == null ? null : __a.Keep(@user_data).Ptr));
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.EndpointInfo.EndpointInfo.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_endpoint_info_EndpointInfo(&__r);
        }
    }

    /// <summary>
    /// Converts into a <see cref="AWIroh.EndpointAddr"/> by cloning the needed fields.
    /// </summary>
    public unsafe global::AWIroh.EndpointAddr ToEndpointAddr()
    {
        using var __a = new IrohSys.Arena();
        var __self = ToSys(__a);
        var __r = IrohSys.iroh_endpoint_info_EndpointInfo_to_endpoint_addr(&__self);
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
    /// Converts into a <see cref="AWIroh.EndpointAddr"/>.
    /// </summary>
    public unsafe global::AWIroh.EndpointAddr IntoEndpointAddr()
    {
        using var __a = new IrohSys.Arena();
        var __self = ToSys(__a);
        var __r = IrohSys.iroh_endpoint_info_EndpointInfo_into_endpoint_addr(&__self);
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
    /// Returns the transport addr information.
    /// </summary>
    public unsafe global::AWIroh.TransportAddr[] Addrs()
    {
        using var __a = new IrohSys.Arena();
        var __self = ToSys(__a);
        var __r = IrohSys.iroh_endpoint_info_EndpointInfo_addrs(&__self);
        IrohSys.CheckPanic();
        try
        {
            return IrohSys.Take_awiroh_Vec_iroh_TransportAddr(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_awiroh_Vec_iroh_TransportAddr(&__r);
        }
    }

    /// <summary>
    /// Returns the relay URL of the endpoint.
    /// </summary>
    public unsafe global::AWIroh.RelayUrl[] RelayUrls()
    {
        using var __a = new IrohSys.Arena();
        var __self = ToSys(__a);
        var __r = IrohSys.iroh_endpoint_info_EndpointInfo_relay_urls(&__self);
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

    /// <summary>
    /// Returns user data information, if set.
    /// </summary>
    public unsafe global::AWIroh.EndpointInfo.UserData? UserData()
    {
        using var __a = new IrohSys.Arena();
        var __self = ToSys(__a);
        var __r = IrohSys.iroh_endpoint_info_EndpointInfo_user_data(&__self);
        IrohSys.CheckPanic();
        return (__r == null ? null : global::AWIroh.EndpointInfo.UserData.Take(ref __r));
    }

    /// <summary>
    /// Returns the direct addresses of the endpoint.
    /// </summary>
    public unsafe global::System.Net.IPEndPoint[] IpAddrs()
    {
        using var __a = new IrohSys.Arena();
        var __self = ToSys(__a);
        var __r = IrohSys.iroh_endpoint_info_EndpointInfo_ip_addrs(&__self);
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
    /// Converts into a list of <c>{key}={value}</c> strings.
    /// </summary>
    public unsafe string[] ToTxtStrings()
    {
        using var __a = new IrohSys.Arena();
        var __self = ToSys(__a);
        var __r = IrohSys.iroh_endpoint_info_EndpointInfo_to_txt_strings(&__self);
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

    public static unsafe global::AWIroh.EndpointInfo.EndpointInfo From(global::AWIroh.EndpointInfo.EndpointInfo @value)
    {
        using var __a = new IrohSys.Arena();
        var __a_value = @value.ToSys(__a);
        var __r = IrohSys.iroh_endpoint_info_EndpointInfo_from_0(&__a_value);
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.EndpointInfo.EndpointInfo.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_endpoint_info_EndpointInfo(&__r);
        }
    }

    public static unsafe global::AWIroh.EndpointInfo.EndpointInfo From(global::AWIroh.EndpointAddr @value)
    {
        using var __a = new IrohSys.Arena();
        var __a_value = @value.ToSys(__a);
        var __r = IrohSys.iroh_endpoint_info_EndpointInfo_from_1(&__a_value);
        IrohSys.CheckPanic();
        try
        {
            return global::AWIroh.EndpointInfo.EndpointInfo.Take(ref __r);
        }
        finally
        {
            IrohSys.awiroh_drop_iroh_endpoint_info_EndpointInfo(&__r);
        }
    }
}
