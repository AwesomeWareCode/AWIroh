#pragma warning disable CS1591

namespace AWIroh.Metrics;

/// <summary>
/// Metrics collected by address lookup.
/// </summary>
/// <remarks>
/// <para>
/// A lookup is one call to <c>AddressLookupServices::resolve</c> and queries all configured services at once. Each service can yield several results and errors per lookup; those are counted in the <c>service_*</c> counters, labeled by the service's provenance (e.g. <c>dns</c>, <c>pkarr</c>).
/// </para>
/// </remarks>
public unsafe partial struct AddressLookupMetrics
{
    internal IrohSys.iroh_metrics_AddressLookupMetrics inner;

    internal AddressLookupMetrics(IrohSys.iroh_metrics_AddressLookupMetrics inner)
    {
        this.inner = inner;
    }

    /// <summary>
    /// Lookups started.
    /// </summary>
    public ulong Lookups
    {
        readonly get { return inner.lookups; }
        set { inner.lookups = value; }
    }

    /// <summary>
    /// Lookups that ended without a single result.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Includes lookups with no services configured. Lookups abandoned early (e.g. once a connection is established) are not counted.
    /// </para>
    /// </remarks>
    public ulong LookupsFailed
    {
        readonly get { return inner.lookups_failed; }
        set { inner.lookups_failed = value; }
    }

    public static unsafe global::AWIroh.Metrics.AddressLookupMetrics Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_metrics_AddressLookupMetrics_default();
        IrohSys.CheckPanic();
        return new global::AWIroh.Metrics.AddressLookupMetrics(__r);
    }
}

/// <summary>
/// Enum of metrics for the module
/// </summary>
public unsafe partial struct NetReportMetrics
{
    internal IrohSys.iroh_metrics_NetReportMetrics inner;

    internal NetReportMetrics(IrohSys.iroh_metrics_NetReportMetrics inner)
    {
        this.inner = inner;
    }

    /// <summary>
    /// Number of reports executed by net_report, including full reports.
    /// </summary>
    public ulong Reports
    {
        readonly get { return inner.reports; }
        set { inner.reports = value; }
    }

    /// <summary>
    /// Number of full reports executed by net_report
    /// </summary>
    public ulong ReportsFull
    {
        readonly get { return inner.reports_full; }
        set { inner.reports_full = value; }
    }

    /// <summary>
    /// Number of port mapping attempts.
    /// </summary>
    public ulong PortmapAttempts
    {
        readonly get { return inner.portmap_attempts; }
        set { inner.portmap_attempts = value; }
    }

    /// <summary>
    /// Number of times an external address was obtained via port mapping.
    /// </summary>
    public ulong PortmapExternalAddressUpdated
    {
        readonly get { return inner.portmap_external_address_updated; }
        set { inner.portmap_external_address_updated = value; }
    }

    public static unsafe global::AWIroh.Metrics.NetReportMetrics Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_metrics_NetReportMetrics_default();
        IrohSys.CheckPanic();
        return new global::AWIroh.Metrics.NetReportMetrics(__r);
    }
}

/// <summary>
/// Metrics collected by the iroh socket.
/// </summary>
public unsafe partial struct SocketMetrics
{
    internal IrohSys.iroh_metrics_SocketMetrics inner;

    internal SocketMetrics(IrohSys.iroh_metrics_SocketMetrics inner)
    {
        this.inner = inner;
    }

    /// <summary>
    /// Intended to count updates to the local direct address set, but currently unused (never incremented).
    /// </summary>
    public ulong UpdateDirectAddrs
    {
        readonly get { return inner.update_direct_addrs; }
        set { inner.update_direct_addrs = value; }
    }

    /// <summary>
    /// Number of bytes sent over IPv4.
    /// </summary>
    public ulong SendIpv4
    {
        readonly get { return inner.send_ipv4; }
        set { inner.send_ipv4 = value; }
    }

    /// <summary>
    /// Number of bytes sent over IPv6.
    /// </summary>
    public ulong SendIpv6
    {
        readonly get { return inner.send_ipv6; }
        set { inner.send_ipv6 = value; }
    }

    /// <summary>
    /// Number of bytes sent over the relay transport.
    /// </summary>
    public ulong SendRelay
    {
        readonly get { return inner.send_relay; }
        set { inner.send_relay = value; }
    }

    /// <summary>
    /// Number of datagrams dropped because the send queue of a relay connection was full.
    /// </summary>
    public ulong SendRelayQueueFull
    {
        readonly get { return inner.send_relay_queue_full; }
        set { inner.send_relay_queue_full = value; }
    }

    /// <summary>
    /// Number of data bytes received over the relay transport.
    /// </summary>
    public ulong RecvDataRelay
    {
        readonly get { return inner.recv_data_relay; }
        set { inner.recv_data_relay = value; }
    }

    /// <summary>
    /// Number of data bytes received over any custom transport.
    /// </summary>
    public ulong RecvDataCustom
    {
        readonly get { return inner.recv_data_custom; }
        set { inner.recv_data_custom = value; }
    }

    /// <summary>
    /// Number of data bytes received over IPv4.
    /// </summary>
    public ulong RecvDataIpv4
    {
        readonly get { return inner.recv_data_ipv4; }
        set { inner.recv_data_ipv4 = value; }
    }

    /// <summary>
    /// Number of data bytes received over IPv6.
    /// </summary>
    public ulong RecvDataIpv6
    {
        readonly get { return inner.recv_data_ipv6; }
        set { inner.recv_data_ipv6 = value; }
    }

    /// <summary>
    /// Number of QUIC datagrams received.
    /// </summary>
    public ulong RecvDatagrams
    {
        readonly get { return inner.recv_datagrams; }
        set { inner.recv_datagrams = value; }
    }

    /// <summary>
    /// Number of receive events that used GRO (coalesced datagram batches).
    /// </summary>
    /// <remarks>
    /// <para>
    /// This counts batches, not the individual datagrams within them. See <c>RecvDatagrams</c> for the datagram count.
    /// </para>
    /// </remarks>
    public ulong RecvGroDatagrams
    {
        readonly get { return inner.recv_gro_datagrams; }
        set { inner.recv_gro_datagrams = value; }
    }

    /// <summary>
    /// Number of times the home relay changed to a different relay.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This includes the initial assignment from no home relay to a home relay.
    /// </para>
    /// </remarks>
    public ulong RelayHomeChange
    {
        readonly get { return inner.relay_home_change; }
        set { inner.relay_home_change = value; }
    }

    /// <summary>
    /// Number of connections to a relay server that were established.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Failed dial attempts are not counted. A relay that is reconnected to is counted once per connection, so this grows on every reconnect.
    /// </para>
    /// </remarks>
    public ulong RelayConnsSuccess
    {
        readonly get { return inner.relay_conns_success; }
        set { inner.relay_conns_success = value; }
    }

    /// <summary>
    /// Number of failed attempts to connect to a relay server.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Each attempt is counted, so an unreachable relay increments this on every retry.
    /// </para>
    /// </remarks>
    public ulong RelayConnsFailed
    {
        readonly get { return inner.relay_conns_failed; }
        set { inner.relay_conns_failed = value; }
    }

    /// <summary>
    /// Number of connections to a relay server that ended.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Paired with <c>RelayConnsSuccess</c>, so the number of current connections is <c>relay_conns_success</c> - <c>relay_conns_closed</c>.
    /// </para>
    /// </remarks>
    public ulong RelayConnsClosed
    {
        readonly get { return inner.relay_conns_closed; }
        set { inner.relay_conns_closed = value; }
    }

    /// <summary>
    /// Number of relay connections on which the relay reported rate limiting.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is incremented at most once per connection, so it counts the affected connections and not how often the relay reported the problem. Relate it to <c>RelayConnsSuccess</c> to see how many connections were affected.
    /// </para>
    /// </remarks>
    public ulong RelayConnsRatelimited
    {
        readonly get { return inner.relay_conns_ratelimited; }
        set { inner.relay_conns_ratelimited = value; }
    }

    /// <summary>
    /// The number of times holepunching is initiated on a connection.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This can be incremented multiple times for a single connection. Note that only the client-side of a connection will increment this counter.
    /// </para>
    /// </remarks>
    public ulong HolepunchAttempts
    {
        readonly get { return inner.holepunch_attempts; }
        set { inner.holepunch_attempts = value; }
    }

    /// <summary>
    /// The number of network paths to peers that are direct.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This can be incremented multiple times for a single connection.
    /// </para>
    /// </remarks>
    public ulong PathsDirect
    {
        readonly get { return inner.paths_direct; }
        set { inner.paths_direct = value; }
    }

    /// <summary>
    /// The number of network paths to peers that are relayed.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This would typically only be incremented once for a single connection.
    /// </para>
    /// </remarks>
    public ulong PathsRelay
    {
        readonly get { return inner.paths_relay; }
        set { inner.paths_relay = value; }
    }

    /// <summary>
    /// The number of network paths to peers that are user defined.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This would typically only be incremented once for a single connection.
    /// </para>
    /// </remarks>
    public ulong PathsCustom
    {
        readonly get { return inner.paths_custom; }
        set { inner.paths_custom = value; }
    }

    /// <summary>
    /// The number of connections that have been direct connections.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is only incremented once for each opened connection. See <c>num_conns_opened</c> for the number of opened connections.
    /// </para>
    /// </remarks>
    public ulong NumConnsDirect
    {
        readonly get { return inner.num_conns_direct; }
        set { inner.num_conns_direct = value; }
    }

    /// <summary>
    /// Number of connections opened (only handshaked connections are counted).
    /// </summary>
    public ulong NumConnsOpened
    {
        readonly get { return inner.num_conns_opened; }
        set { inner.num_conns_opened = value; }
    }

    /// <summary>
    /// Number of connections closed (only handshaked connections are counted).
    /// </summary>
    public ulong NumConnsClosed
    {
        readonly get { return inner.num_conns_closed; }
        set { inner.num_conns_closed = value; }
    }

    /// <summary>
    /// Number of IP transport paths opened.
    /// </summary>
    public ulong TransportIpPathsAdded
    {
        readonly get { return inner.transport_ip_paths_added; }
        set { inner.transport_ip_paths_added = value; }
    }

    /// <summary>
    /// Number of IP transport paths closed.
    /// </summary>
    public ulong TransportIpPathsRemoved
    {
        readonly get { return inner.transport_ip_paths_removed; }
        set { inner.transport_ip_paths_removed = value; }
    }

    /// <summary>
    /// Number of relay transport paths opened.
    /// </summary>
    public ulong TransportRelayPathsAdded
    {
        readonly get { return inner.transport_relay_paths_added; }
        set { inner.transport_relay_paths_added = value; }
    }

    /// <summary>
    /// Number of relay transport paths closed.
    /// </summary>
    public ulong TransportRelayPathsRemoved
    {
        readonly get { return inner.transport_relay_paths_removed; }
        set { inner.transport_relay_paths_removed = value; }
    }

    /// <summary>
    /// Number of custom transport paths opened.
    /// </summary>
    public ulong TransportCustomPathsAdded
    {
        readonly get { return inner.transport_custom_paths_added; }
        set { inner.transport_custom_paths_added = value; }
    }

    /// <summary>
    /// Number of custom transport paths closed.
    /// </summary>
    public ulong TransportCustomPathsRemoved
    {
        readonly get { return inner.transport_custom_paths_removed; }
        set { inner.transport_custom_paths_removed = value; }
    }

    /// <summary>
    /// Number of iterations of the main socket actor loop.
    /// </summary>
    public ulong ActorTickMain
    {
        readonly get { return inner.actor_tick_main; }
        set { inner.actor_tick_main = value; }
    }

    /// <summary>
    /// Number of actor messages processed by the socket actor loop.
    /// </summary>
    public ulong ActorTickMsg
    {
        readonly get { return inner.actor_tick_msg; }
        set { inner.actor_tick_msg = value; }
    }

    /// <summary>
    /// Number of periodic re-STUN timer ticks handled by the socket actor loop.
    /// </summary>
    public ulong ActorTickReStun
    {
        readonly get { return inner.actor_tick_re_stun; }
        set { inner.actor_tick_re_stun = value; }
    }

    /// <summary>
    /// Number of port-mapping change events handled by the socket actor loop.
    /// </summary>
    public ulong ActorTickPortmapChanged
    {
        readonly get { return inner.actor_tick_portmap_changed; }
        set { inner.actor_tick_portmap_changed = value; }
    }

    /// <summary>
    /// Intended to count direct address heartbeat ticks, but currently unused (never incremented).
    /// </summary>
    public ulong ActorTickDirectAddrHeartbeat
    {
        readonly get { return inner.actor_tick_direct_addr_heartbeat; }
        set { inner.actor_tick_direct_addr_heartbeat = value; }
    }

    /// <summary>
    /// Number of local network interface (link) change events handled by the socket actor loop.
    /// </summary>
    public ulong ActorLinkChange
    {
        readonly get { return inner.actor_link_change; }
        set { inner.actor_link_change = value; }
    }

    /// <summary>
    /// Number of times an input watcher or receiver closed in the socket actor loop.
    /// </summary>
    public ulong ActorTickOther
    {
        readonly get { return inner.actor_tick_other; }
        set { inner.actor_tick_other = value; }
    }

    public static unsafe global::AWIroh.Metrics.SocketMetrics Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_metrics_SocketMetrics_default();
        IrohSys.CheckPanic();
        return new global::AWIroh.Metrics.SocketMetrics(__r);
    }
}

/// <summary>
/// Metrics collected by an <see cref="AWIroh.Endpoint.Endpoint"/>.
/// </summary>
/// <remarks>
/// <para>
/// See <see cref="AWIroh.Endpoint.Endpoint"/> for details.
/// </para>
/// </remarks>
public unsafe partial struct EndpointMetrics
{
    internal IrohSys.iroh_metrics_EndpointMetrics inner;

    internal EndpointMetrics(IrohSys.iroh_metrics_EndpointMetrics inner)
    {
        this.inner = inner;
    }

    /// <summary>
    /// Metrics collected by the endpoint's socket.
    /// </summary>
    public global::AWIroh.Metrics.SocketMetrics Socket
    {
        readonly get { return new global::AWIroh.Metrics.SocketMetrics(inner.socket); }
        set { inner.socket = value.inner; }
    }

    /// <summary>
    /// Metrics collected by net reports.
    /// </summary>
    public global::AWIroh.Metrics.NetReportMetrics NetReport
    {
        readonly get { return new global::AWIroh.Metrics.NetReportMetrics(inner.net_report); }
        set { inner.net_report = value.inner; }
    }

    /// <summary>
    /// Metrics collected by address lookup.
    /// </summary>
    public global::AWIroh.Metrics.AddressLookupMetrics AddressLookup
    {
        readonly get { return new global::AWIroh.Metrics.AddressLookupMetrics(inner.address_lookup); }
        set { inner.address_lookup = value.inner; }
    }

    public static unsafe global::AWIroh.Metrics.EndpointMetrics Default()
    {
        using var __a = new IrohSys.Arena();
        var __r = IrohSys.iroh_metrics_EndpointMetrics_default();
        IrohSys.CheckPanic();
        return new global::AWIroh.Metrics.EndpointMetrics(__r);
    }
}
