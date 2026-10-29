using System.Runtime.InteropServices;

namespace AWIroh;

#pragma warning disable CA1707
#pragma warning disable CS1591
#pragma warning disable IDE1006

public abstract unsafe partial class IrohSys
{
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
    public struct iroh_tls_CaTlsConfig { }

    /// <summary>
    /// DNS endpoint discovery
    /// </summary>
    /// <remarks>
    /// <para>
    /// When asked to resolve a <c>EndpointId</c>, this service performs a lookup in the Domain Name System (DNS).
    /// </para>
    /// <para>
    /// It uses the <see cref="AWIroh.Endpoint.Endpoint"/>'s DNS resolver to query for <c>TXT</c> records under the domain <c>_iroh.&lt;z32-endpoint-id&gt;.&lt;origin-domain&gt;</c>:
    /// </para>
    /// <list type="bullet">
    /// <item><description><c>_iroh</c>: is the record name</description></item>
    /// <item><description><c>&lt;z32-endpoint-id&gt;</c> is the <c>EndpointId</c> encoded in <see href="https://philzimmermann.com/docs/human-oriented-base-32-encoding.txt">z-base-32</see> format</description></item>
    /// <item><description><c>&lt;origin-domain&gt;</c> is the endpoint origin domain as set in <c>DnsAddressLookup.Builder</c>.</description></item>
    /// </list>
    /// <para>
    /// Each TXT record returned from the query is expected to contain a string in the format <c>&lt;name&gt;=&lt;value&gt;</c>. If a TXT record contains multiple character strings, they are concatenated first. The supported attributes are:
    /// </para>
    /// <list type="bullet">
    /// <item><description><c>relay=&lt;url&gt;</c>: The URL of the home relay server of the endpoint</description></item>
    /// </list>
    /// <para>
    /// The DNS resolver defaults to using the nameservers configured on the host system, but can be changed with <c>Builder.DnsResolver</c>.
    /// </para>
    /// </remarks>
    public struct iroh_address_lookup_dns_DnsAddressLookup { }

    /// <summary>
    /// Builder for <see cref="AWIroh.AddressLookup.Dns.DnsAddressLookup"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// See <c>DnsAddressLookup.Builder</c>.
    /// </para>
    /// </remarks>
    public struct iroh_address_lookup_dns_DnsAddressLookupBuilder { }

    /// <summary>
    /// An in-memory address lookup system to manually add endpoint addressing information.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Often an application might get endpoint addressing information out-of-band in an application-specific way.  <see href="https://docs.rs/iroh-tickets/latest/iroh_tickets/endpoint/struct.EndpointTicket.html">EndpointTicket</see>'s are one common way used to achieve this. This addressing information is often only usable for a limited time so needs to be able to be removed again once you know it is no longer useful.
    /// </para>
    /// <para>
    /// This is where the <see cref="AWIroh.AddressLookup.Memory.MemoryLookup"/> is useful: it allows applications to add and retract endpoint addressing information that is otherwise out-of-band to iroh.
    /// </para>
    /// <para>
    /// <b>Examples</b>
    /// </para>
    /// <code>
    /// use iroh::{
    ///     Endpoint, EndpointAddr, TransportAddr, address_lookup::memory::MemoryLookup,
    ///     endpoint::presets,
    /// };
    /// use iroh_base::SecretKey;
    ///
    /// // Create the Address Lookup and endpoint.
    /// let address_lookup = MemoryLookup::new();
    ///
    /// let _ep = Endpoint::builder(presets::N0)
    ///     .address_lookup(address_lookup.clone())
    ///     .bind()
    ///     .await?;
    ///
    /// // Sometime later add a RelayUrl for our endpoint.
    /// let id = SecretKey::generate().public();
    /// // You can pass either `EndpointInfo` or `EndpointAddr` to `add_endpoint_info`.
    /// address_lookup.add_endpoint_info(EndpointAddr {
    ///     id,
    ///     addrs: [TransportAddr::Relay("https://example.com".parse()?)]
    ///         .into_iter()
    ///         .collect(),
    /// });
    ///
    /// </code>
    /// </remarks>
    public struct iroh_address_lookup_memory_MemoryLookup { }

    /// <summary>
    /// Builder for <see cref="AWIroh.AddressLookup.Pkarr.PkarrPublisher"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// See <c>PkarrPublisher.Builder</c>.
    /// </para>
    /// </remarks>
    public struct iroh_address_lookup_pkarr_PkarrPublisherBuilder { }

    /// <summary>
    /// Publisher of address lookup information to a <see href="https://pkarr.org">pkarr</see> relay.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This publisher uses HTTP to publish address lookup information to a pkarr relay server, see the module docs for details.
    /// </para>
    /// <para>
    /// This implements the <c>AddressLookup</c> trait to be used as an address lookup service.  Note that it only publishes address lookup information, for the corresponding resolver use the <see cref="AWIroh.AddressLookup.Pkarr.PkarrResolver"/> together with <see cref="AWIroh.AddressLookup.AddressLookupServices"/>.
    /// </para>
    /// <para>
    /// By default this publisher only publishes the <see cref="AWIroh.RelayUrl"/>, to avoid leaking IP addresses to the public pkarr server.  Which addresses are published is controlled by the <see cref="AWIroh.EndpointInfo.AddrFilter"/> set via <c>PkarrPublisherBuilder.AddrFilter</c>.
    /// </para>
    /// </remarks>
    public struct iroh_address_lookup_pkarr_PkarrPublisher { }

    /// <summary>
    /// Builder for <see cref="AWIroh.AddressLookup.Pkarr.PkarrResolver"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// See <c>PkarrResolver.Builder</c>.
    /// </para>
    /// </remarks>
    public struct iroh_address_lookup_pkarr_PkarrResolverBuilder { }

    /// <summary>
    /// Resolver of address lookup information from a <see href="https://pkarr.org">pkarr</see> relay.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The resolver uses HTTP to query address lookup information from a pkarr relay server, see the module docs for details.
    /// </para>
    /// <para>
    /// This implements the <c>AddressLookup</c> trait to be used as an address lookup service.  Note that it only resolves address lookup information, for the corresponding publisher use the <see cref="AWIroh.AddressLookup.Pkarr.PkarrPublisher"/> together with <see cref="AWIroh.AddressLookup.AddressLookupServices"/>.
    /// </para>
    /// </remarks>
    public struct iroh_address_lookup_pkarr_PkarrResolver { }

    /// <summary>
    /// A <see href="https://pkarr.org">pkarr</see> client to publish <c>SignedPacket</c>s to a pkarr relay.
    /// </summary>
    public struct iroh_address_lookup_pkarr_PkarrRelayClient { }

    /// <summary>
    /// A builder for the <see cref="AWIroh.AddressLookup.Pkarr.PkarrRelayClient"/>
    /// </summary>
    public struct iroh_address_lookup_pkarr_PkarrRelayClientBuilder { }

    /// <summary>
    /// Error returned by address lookup services when failing to perform the lookup.
    /// </summary>
    public struct iroh_address_lookup_Error { }

    /// <summary>
    /// Address lookup results from <c>AddressLookup</c>s.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is the item in the streams returned from <c>AddressLookup.Resolve</c>. It contains the <see cref="AWIroh.EndpointInfo.EndpointData"/> about the resolved endpoint addresses, and some additional metadata about the address lookup system.
    /// </para>
    /// <para>
    /// This struct derefs to <see cref="AWIroh.EndpointInfo.EndpointData"/>, so you can access the methods from <see cref="AWIroh.EndpointInfo.EndpointData"/> directly from <see cref="AWIroh.AddressLookup.Item"/>.
    /// </para>
    /// </remarks>
    public struct iroh_address_lookup_Item { }

    /// <summary>
    /// Registry for address lookup services for an <see cref="AWIroh.Endpoint.Endpoint"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The endpoint will use this registry both for publishing its own <see cref="AWIroh.EndpointInfo.EndpointInfo"/> and for resolving addresses of remote endpoints.
    /// </para>
    /// <para>
    /// See <c>AddressLookup</c> and <c>resolve</c> for details.
    /// </para>
    /// </remarks>
    public struct iroh_address_lookup_AddressLookupServices { }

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
    public struct iroh_endpoint_info_EndpointData { }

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
    public struct iroh_endpoint_info_AddrFilter { }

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
    public struct iroh_endpoint_info_UserData { }

    /// <summary>
    /// Error returned when an input value is too long for <see cref="AWIroh.EndpointInfo.UserData"/>.
    /// </summary>
    public struct iroh_endpoint_info_MaxLengthExceededError { }

    /// <summary>
    /// A single path within a <see cref="AWIroh.Endpoint.PathList"/> snapshot.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Borrows from the enclosing <see cref="AWIroh.Endpoint.PathList"/> and from the <see cref="AWIroh.Endpoint.Connection"/> that produced it, so a <see cref="AWIroh.Endpoint.Path"/> cannot cross a task boundary. If you need to send path data to other tasks, you can clone <c>RemoteAddr</c> or <c>stats</c> into an owned value first.
    /// </para>
    /// </remarks>
    public struct iroh_endpoint_Path { }

    /// <summary>
    /// A <c>'static</c> stream of <see cref="AWIroh.Endpoint.PathEvent"/>s.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Returned by <c>Connection::path_events</c>.
    /// </para>
    /// </remarks>
    public struct iroh_endpoint_PathEventStream { }

    /// <summary>
    /// A borrowed snapshot of a connection's currently-open paths.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Returned by <c>Connection::paths</c>. The list is captured at call time and does not reflect later changes. Closed paths are not retained; to track per-path totals over the connection's lifetime, accumulate from <c>PathEvent.Closed</c>.
    /// </para>
    /// </remarks>
    public struct iroh_endpoint_PathList { }

    /// <summary>
    /// An iterator over the open paths in a <see cref="AWIroh.Endpoint.PathList"/> snapshot.
    /// </summary>
    public struct iroh_endpoint_PathListIter { }

    /// <summary>
    /// A stream of <see cref="AWIroh.Endpoint.PathList"/> snapshots for a connection.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Returned by <c>Connection::paths_stream</c>. Yields a snapshot taken at creation, then one whenever the open paths or the selected path change. Ends once the connection closes and keeps returning <c>None</c> after that.
    /// </para>
    /// <para>
    /// After a wait method returns, the next poll yields its snapshot again.
    /// </para>
    /// <para>
    /// <b>Cancel safety</b>
    /// </para>
    /// <para>
    /// The wait methods are cancel safe. If one is used in <c>tokio::select!</c> and another branch completes first, no snapshot is lost: the next poll of the stream yields the last snapshot the method checked, and calling it again checks the current paths before waiting.
    /// </para>
    /// </remarks>
    public struct iroh_endpoint_PathListStream { }

    /// <summary>
    /// Information about a remote endpoint.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This information is a snapshot in time, i.e. it is not updating and may already be outdated by the time you are reading this. Updated information can only be retrieved by calling <c>Endpoint::remote_info</c> again.
    /// </para>
    /// </remarks>
    public struct iroh_endpoint_RemoteInfo { }

    /// <summary>
    /// Address of a remote with some metadata
    /// </summary>
    public struct iroh_endpoint_TransportAddrInfo { }

    /// <summary>
    /// Options when configuring binding an IP socket.
    /// </summary>
    public struct iroh_endpoint_BindOpts { }

    /// <summary>
    /// Future produced by <c>Endpoint.Accept</c>.
    /// </summary>
    public struct iroh_endpoint_Accept { }

    /// <summary>
    /// In-progress connection attempt future
    /// </summary>
    public struct iroh_endpoint_Accepting { }

    /// <summary>
    /// An outgoing connection in progress.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This future resolves to a <see cref="AWIroh.Endpoint.Connection"/> once the handshake completes.
    /// </para>
    /// </remarks>
    public struct iroh_endpoint_Connecting { }

    /// <summary>
    /// A QUIC connection.
    /// </summary>
    /// <remarks>
    /// <para>
    /// If all references to a connection (including every clone of the Connection handle, streams of incoming streams, and the various stream types) have been dropped, then the connection will be automatically closed with an error_code of 0 and an empty reason. You can also close the connection explicitly by calling <c>Connection.Close</c>.
    /// </para>
    /// <para>
    /// Closing the connection immediately abandons efforts to deliver data to the peer. Upon receiving CONNECTION_CLOSE the peer may drop any stream data not yet delivered to the application. <c>Connection.Close</c> describes in more detail how to gracefully close a connection without losing application data.
    /// </para>
    /// <para>
    /// May be cloned to obtain another handle to the same connection.
    /// </para>
    /// </remarks>
    public struct iroh_endpoint_Connection { }

    /// <summary>
    /// An incoming connection for which the server has not yet begun its parts of the handshake.
    /// </summary>
    public struct iroh_endpoint_Incoming { }

    public struct iroh_endpoint_RemoteEndpointIdError { }

    /// <summary>
    /// Error for attempting to retry an <see cref="AWIroh.Endpoint.Incoming"/> which already bears a token from a previous retry
    /// </summary>
    public struct iroh_endpoint_RetryError { }

    /// <summary>
    /// A weak handle to a <see cref="AWIroh.Endpoint.Connection"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A <see cref="AWIroh.Endpoint.WeakConnectionHandle"/> does not keep the connection alive: holding one will not prevent the connection from being closed when the last <see cref="AWIroh.Endpoint.Connection"/> handle is dropped.
    /// </para>
    /// <para>
    /// Use <c>upgrade</c> to obtain a strong <see cref="AWIroh.Endpoint.Connection"/>, and <c>closed</c> to wait for the connection to be closed without keeping it alive.
    /// </para>
    /// </remarks>
    public struct iroh_endpoint_WeakConnectionHandle { }

    /// <summary>
    /// Future produced by <c>Connection.AcceptBi</c>
    /// </summary>
    public struct iroh_endpoint_AcceptBi { }

    /// <summary>
    /// Future produced by <c>Connection.AcceptUni</c>
    /// </summary>
    public struct iroh_endpoint_AcceptUni { }

    /// <summary>
    /// Parameters for controlling the peer's acknowledgement frequency
    /// </summary>
    /// <remarks>
    /// <para>
    /// The parameters provided in this config will be sent to the peer at the beginning of the connection, so it can take them into account when sending acknowledgements (see each parameter's description for details on how it influences acknowledgement frequency).
    /// </para>
    /// <para>
    /// noq's implementation follows the fourth draft of the <see href="https://datatracker.ietf.org/doc/html/draft-ietf-quic-ack-frequency-04">QUIC Acknowledgement Frequency extension</see>. The defaults produce behavior slightly different than the behavior without this extension, because they change the way reordered packets are handled (see <c>AckFrequencyConfig.ReorderingThreshold</c> for details).
    /// </para>
    /// </remarks>
    public struct iroh_endpoint_AckFrequencyConfig { }

    /// <summary>
    /// Error indicating that a stream has not been opened or has already been finished or reset
    /// </summary>
    public struct iroh_endpoint_ClosedStream { }

    /// <summary>
    /// Generic crypto errors
    /// </summary>
    public struct iroh_endpoint_CryptoError { }

    /// <summary>
    /// Error returned by <c>Session.ExportKeyingMaterial</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This error occurs if the requested output length is too large.
    /// </para>
    /// </remarks>
    public struct iroh_endpoint_ExportKeyingMaterialError { }

    /// <summary>
    /// Iterator over ALPN protocol names from a TLS ClientHello
    /// </summary>
    /// <remarks>
    /// <para>
    /// Yields protocol names as <c>Bytes</c> slices. On the common fast path (single CRYPTO frame), the only allocation is the payload clone for decryption.
    /// </para>
    /// </remarks>
    public struct iroh_endpoint_IncomingAlpns { }

    /// <summary>
    /// Parameters governing MTU discovery.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>The why of MTU discovery</b>
    /// </para>
    /// <para>
    /// By design, QUIC ensures during the handshake that the network path between the client and the server is able to transmit unfragmented UDP packets with a body of 1200 bytes. In other words, once the connection is established, we know that the network path's maximum transmission unit (MTU) is of at least 1200 bytes (plus IP and UDP headers). Because of this, a QUIC endpoint can split outgoing data in packets of 1200 bytes, with confidence that the network will be able to deliver them (if the endpoint were to send bigger packets, they could prove too big and end up being dropped).
    /// </para>
    /// <para>
    /// There is, however, a significant overhead associated to sending a packet. If the same information can be sent in fewer packets, that results in higher throughput. The amount of packets that need to be sent is inversely proportional to the MTU: the higher the MTU, the bigger the packets that can be sent, and the fewer packets that are needed to transmit a given amount of bytes.
    /// </para>
    /// <para>
    /// Most networks have an MTU higher than 1200. Through MTU discovery, endpoints can detect the path's MTU and, if it turns out to be higher, start sending bigger packets.
    /// </para>
    /// <para>
    /// <b>MTU discovery internals</b>
    /// </para>
    /// <para>
    /// noq implements MTU discovery through DPLPMTUD (Datagram Packetization Layer Path MTU Discovery), described in <see href="https://www.rfc-editor.org/rfc/rfc9000.html#section-14.3">section 14.3 of RFC 9000</see>. This method consists of sending QUIC packets padded to a particular size (called PMTU probes), and waiting to see if the remote peer responds with an ACK. If an ACK is received, that means the probe arrived at the remote peer, which in turn means that the network path's MTU is of at least the packet's size. If the probe is lost, it is sent another 2 times before concluding that the MTU is lower than the packet's size.
    /// </para>
    /// <para>
    /// MTU discovery runs on a schedule (e.g. every 600 seconds) specified through <c>MtuDiscoveryConfig.Interval</c>. The first run happens right after the handshake, and subsequent discoveries are scheduled to run when the interval has elapsed, starting from the last time when MTU discovery completed.
    /// </para>
    /// <para>
    /// Since the search space for MTUs is quite big (the smallest possible MTU is 1200, and the highest is 65527), noq performs a binary search to keep the number of probes as low as possible. The lower bound of the search is equal to <c>TransportConfig.InitialMtu</c> in the initial MTU discovery run, and is equal to the currently discovered MTU in subsequent runs. The upper bound is determined by the minimum of <c>MtuDiscoveryConfig.UpperBound</c> and the <c>max_udp_payload_size</c> transport parameter received from the peer during the handshake.
    /// </para>
    /// <para>
    /// <b>Black hole detection</b>
    /// </para>
    /// <para>
    /// If, at some point, the network path no longer accepts packets of the detected size, packet loss will eventually trigger black hole detection and reset the detected MTU to 1200. In that case, MTU discovery will be triggered after <c>MtuDiscoveryConfig.BlackHoleCooldown</c> (ignoring the timer that was set based on <c>MtuDiscoveryConfig.Interval</c>).
    /// </para>
    /// <para>
    /// <b>Interaction between peers</b>
    /// </para>
    /// <para>
    /// There is no guarantee that the MTU on the path between A and B is the same as the MTU of the path between B and A. Therefore, each peer in the connection needs to run MTU discovery independently in order to discover the path's MTU.
    /// </para>
    /// </remarks>
    public struct iroh_endpoint_MtuDiscoveryConfig { }

    /// <summary>
    /// Future produced by <c>Connection.OpenBi</c>
    /// </summary>
    public struct iroh_endpoint_OpenBi { }

    /// <summary>
    /// Future produced by <c>Connection.OpenUni</c>
    /// </summary>
    public struct iroh_endpoint_OpenUni { }

    /// <summary>
    /// Parameters governing the core QUIC state machine
    /// </summary>
    /// <remarks>
    /// <para>
    /// Default values should be suitable for most internet applications. Applications protocols which forbid remotely-initiated streams should set <c>max_concurrent_bidi_streams</c> and <c>max_concurrent_uni_streams</c> to zero.
    /// </para>
    /// <para>
    /// In some cases, performance or resource requirements can be improved by tuning these values to suit a particular application and/or network connection. In particular, data window sizes can be tuned for a particular expected round trip time, link capacity, and memory availability. Tuning for higher bandwidths and latencies increases worst-case memory consumption, but does not impair performance at lower bandwidths and latencies. The default configuration is tuned for a 100Mbps link with a 100ms round trip time.
    /// </para>
    /// <para>
    /// Use the <see cref="AWIroh.Endpoint.QuicTransportConfigBuilder"/> to customize these tunable fields.
    /// </para>
    /// <para>
    /// In iroh, the config has some specific default values that make iroh's holepunching work well with QUIC multipath. Adjusting those settings may cause suboptimal usage.
    /// </para>
    /// <para>
    /// Look at the following methods for more details:
    /// </para>
    /// <list type="bullet">
    /// <item><description><c>QuicTransportConfigBuilder.DefaultPathKeepAliveInterval</c></description></item>
    /// <item><description><c>QuicTransportConfigBuilder.DefaultPathMaxIdleTimeout</c></description></item>
    /// <item><description><c>QuicTransportConfigBuilder.MaxConcurrentMultipathPaths</c></description></item>
    /// <item><description><c>QuicTransportConfigBuilder.MaxRemoteNatTraversalAddresses</c></description></item>
    /// </list>
    /// <para>
    /// <b>Examples</b>
    /// </para>
    /// <code>
    /// use std::time::Duration;
    ///
    /// use iroh::endpoint::QuicTransportConfig;
    ///
    /// let _cfg = QuicTransportConfig::builder()
    ///     .send_observed_address_reports(true)
    ///     .build();
    /// </code>
    /// </remarks>
    public struct iroh_endpoint_QuicTransportConfig { }

    /// <summary>
    /// Builder for a <see cref="AWIroh.Endpoint.QuicTransportConfig"/>.
    /// </summary>
    public struct iroh_endpoint_QuicTransportConfigBuilder { }

    /// <summary>
    /// Future produced by <c>Connection.ReadDatagram</c>
    /// </summary>
    public struct iroh_endpoint_ReadDatagram { }

    /// <summary>
    /// Future returned from <c>SendStream.Stopped</c>.
    /// </summary>
    public struct iroh_endpoint_Stopped { }

    /// <summary>
    /// Future produced by <c>Connection.ReadManyDatagrams</c>
    /// </summary>
    public struct iroh_endpoint_ReadManyDatagrams { }

    /// <summary>
    /// A stream that can only be used to receive data
    /// </summary>
    /// <remarks>
    /// <para>
    /// <c>stop(0)</c> is implicitly called on drop unless:
    /// </para>
    /// <list type="bullet">
    /// <item><description>A variant of <see cref="AWIroh.Endpoint.ReadError"/> has been yielded by a read call</description></item>
    /// <item><description><c>stop()</c> was called explicitly</description></item>
    /// </list>
    /// <para>
    /// <b>Cancellation</b>
    /// </para>
    /// <para>
    /// A <c>read</c> method is said to be *cancel-safe* when dropping its future before the future becomes ready cannot lead to loss of stream data. This is true of methods which succeed immediately when any progress is made, and is not true of methods which might need to perform multiple reads internally before succeeding. Each <c>read</c> method documents whether it is cancel-safe.
    /// </para>
    /// <para>
    /// <b>Common issues</b>
    /// </para>
    /// <para>
    /// <b>Data never received on a locally-opened stream</b>
    /// </para>
    /// <para>
    /// Peers are not notified of streams until they or a later-numbered stream are used to send data. If a bidirectional stream is locally opened but never used to send, then the peer may never see it. Application protocols should always arrange for the endpoint which will first transmit on a stream to be the endpoint responsible for opening it.
    /// </para>
    /// <para>
    /// <b>Data never received on a remotely-opened stream</b>
    /// </para>
    /// <para>
    /// Verify that the stream you are receiving is the same one that the server is sending on, e.g. by logging the <c>id</c> of each. Streams are always accepted in the same order as they are created, i.e. ascending order by <see cref="AWIroh.Endpoint.StreamId"/>. For example, even if a sender first transmits on bidirectional stream 1, the first stream yielded by <c>Connection::accept_bi</c> on the receiver will be bidirectional stream 0.
    /// </para>
    /// </remarks>
    public struct iroh_endpoint_RecvStream { }

    /// <summary>
    /// RTT estimation for a particular network path
    /// </summary>
    public struct iroh_endpoint_RttEstimator { }

    /// <summary>
    /// Future produced by <c>Connection.SendDatagramWait</c>
    /// </summary>
    public struct iroh_endpoint_SendDatagram { }

    /// <summary>
    /// A stream that can only be used to send data
    /// </summary>
    /// <remarks>
    /// <para>
    /// If dropped, streams that haven't been explicitly <c>reset()</c> will be implicitly <c>finish()</c>ed, continuing to (re)transmit previously written data until it has been fully acknowledged or the connection is closed.
    /// </para>
    /// <para>
    /// <b>Cancellation</b>
    /// </para>
    /// <para>
    /// A <c>write</c> method is said to be *cancel-safe* when dropping its future before the future becomes ready will always result in no data being written to the stream. This is true of methods which succeed immediately when any progress is made, and is not true of methods which might need to perform multiple writes internally before succeeding. Each <c>write</c> method documents whether it is cancel-safe.
    /// </para>
    /// </remarks>
    public struct iroh_endpoint_SendStream { }

    /// <summary>
    /// Parameters governing incoming connections
    /// </summary>
    /// <remarks>
    /// <para>
    /// Default values should be suitable for most internet applications.
    /// </para>
    /// <para>
    /// Use a <see cref="AWIroh.Endpoint.ServerConfigBuilder"/> to adjust the default values.
    /// </para>
    /// <para>
    /// To create a <see cref="AWIroh.Endpoint.ServerConfig"/> compatible with your <see cref="AWIroh.Endpoint.Endpoint"/> identity, use the <c>Endpoint::create_server_config_builder</c> method.
    /// </para>
    /// </remarks>
    public struct iroh_endpoint_ServerConfig { }

    /// <summary>
    /// A builder for a <see cref="AWIroh.Endpoint.ServerConfig"/>.
    /// </summary>
    public struct iroh_endpoint_ServerConfigBuilder { }

    /// <summary>
    /// Error for when a validation token may have been reused
    /// </summary>
    public struct iroh_endpoint_TokenReuseError { }

    /// <summary>
    /// Transport parameters used to negotiate connection-level preferences between peers
    /// </summary>
    public struct iroh_endpoint_TransportParameters { }

    /// <summary>
    /// A stream that can be used to receive data out-of-order.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Obtained by converting a <see cref="AWIroh.Endpoint.RecvStream"/> via <c>RecvStream.IntoUnordered</c>.
    /// </para>
    /// <para>
    /// This variant of <c>RecvStream</c> allows reading chunks of data *exclusively* out of order. Once you have done an unordered read, ordered reads are no longer possible since data may have been consumed out of order.
    /// </para>
    /// <para>
    /// The stream state related fns like <c>id</c>, <c>Is0rtt</c>, <c>stop</c>, and <c>ReceivedReset</c> behave exactly as on <see cref="AWIroh.Endpoint.RecvStream"/>.
    /// </para>
    /// </remarks>
    public struct iroh_endpoint_UnorderedRecvStream { }

    /// <summary>
    /// Error indicating that the specified QUIC version is not supported
    /// </summary>
    public struct iroh_endpoint_UnsupportedVersion { }

    /// <summary>
    /// Configuration for sending and handling validation tokens in incoming connections
    /// </summary>
    /// <remarks>
    /// <para>
    /// Default values should be suitable for most internet applications.
    /// </para>
    /// <para>
    /// <b>QUIC Tokens</b>
    /// </para>
    /// <para>
    /// The QUIC protocol defines a concept of "<see href="https://www.rfc-editor.org/rfc/rfc9000.html#section-8">address validation</see>". Essentially, one side of a QUIC connection may appear to be receiving QUIC packets from a particular remote UDP address, but it will only consider that remote address "validated" once it has convincing evidence that the address is not being <see href="https://en.wikipedia.org/wiki/IP_address_spoofing">spoofed</see>.
    /// </para>
    /// <para>
    /// Validation is important primarily because of QUIC's "anti-amplification limit." This limit prevents a QUIC server from sending a client more than three times the number of bytes it has received from the client on a given address until that address is validated. This is designed to mitigate the ability of attackers to use QUIC-based servers as reflectors in <see href="https://en.wikipedia.org/wiki/Denial-of-service_attack#Amplification">amplification attacks</see>.
    /// </para>
    /// <para>
    /// A path may become validated in several ways. The server is always considered validated by the client. The client usually begins in an unvalidated state upon first connecting or migrating, but then becomes validated through various mechanisms that usually take one network round trip. However, in some cases, a client which has previously attempted to connect to a server may have been given a one-time use cryptographically secured "token" that it can send in a subsequent connection attempt to be validated immediately.
    /// </para>
    /// <para>
    /// There are two ways these tokens can originate:
    /// </para>
    /// <list type="bullet">
    /// <item><description>If the server responds to an incoming connection with <c>retry</c>, a "retry token" is minted and sent to the client, which the client immediately uses to attempt to connect again. Retry tokens operate on short timescales, such as 15 seconds.</description></item>
    /// <item><description>If a client's path within an active connection is validated, the server may send the client one or more "validation tokens," which the client may store for use in later connections to the same server. Validation tokens may be valid for much longer lifetimes than retry token.</description></item>
    /// </list>
    /// <para>
    /// The usage of validation tokens is most impactful in situations where 0-RTT data is also being used--in particular, in situations where the server sends the client more than three times more 0.5-RTT data than it has received 0-RTT data. Since the successful completion of a connection handshake implicitly causes the client's address to be validated, transmission of 0.5-RTT data is the main situation where a server might be sending application data to an address that could be validated by token usage earlier than it would become validated without token usage.
    /// </para>
    /// <para>
    /// These tokens should not be confused with "stateless reset tokens," which are similarly named but entirely unrelated.
    /// </para>
    /// </remarks>
    public struct iroh_endpoint_ValidationTokenConfig { }

    /// <summary>
    /// Error returned when constructing a <c>VarInt</c> from a value &gt;= 2^62
    /// </summary>
    public struct iroh_endpoint_VarIntBoundsExceeded { }

    /// <summary>
    /// Builder for <see cref="AWIroh.Endpoint.Endpoint"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// By default the endpoint will generate a new random <see cref="AWIroh.SecretKey"/>, which will result in a new <c>EndpointId</c>.
    /// </para>
    /// <para>
    /// To create the <see cref="AWIroh.Endpoint.Endpoint"/> call <c>Builder.Bind</c>.
    /// </para>
    /// </remarks>
    public struct iroh_endpoint_Builder { }

    /// <summary>
    /// Controls an iroh endpoint, establishing connections with other endpoints.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is the main API interface to create connections to, and accept connections from other iroh endpoints.  The connections are peer-to-peer and encrypted, a Relay server is used to make the connections reliable.  See the [crate docs] for a more detailed overview of iroh.
    /// </para>
    /// <para>
    /// It is recommended to only create a single instance per application.  This ensures all the connections made share the same peer-to-peer connections to other iroh endpoints, while still remaining independent connections.  This will result in more optimal network behaviour.
    /// </para>
    /// <para>
    /// The endpoint is created using the <see cref="AWIroh.Endpoint.Builder"/>, which can be created using <c>Endpoint.Builder</c>.
    /// </para>
    /// <para>
    /// Once an endpoint exists, new connections are typically created using the <c>Endpoint.Connect</c> and <c>Endpoint.Accept</c> methods.  Once established, the <see cref="AWIroh.Endpoint.Connection"/> gives access to most <see href="https://quicwg.org">QUIC</see> features.  Individual streams to send data to the peer are created using the <c>Connection.OpenBi</c>, <c>Connection.AcceptBi</c>, <c>Connection.OpenUni</c> and <c>Connection.AcceptUni</c> functions.
    /// </para>
    /// <para>
    /// Note that due to the light-weight properties of streams a stream will only be accepted once the initiating peer has sent some data on it.
    /// </para>
    /// <para>
    /// <b>Usage on Android</b>
    /// </para>
    /// <para>
    /// The endpoint's default <see cref="AWIroh.Dns.DnsResolver"/> reads the system DNS configuration through JNI, which needs a JVM context published to <see href="https://docs.rs/ndk-context">ndk_context</see>. Apps should initialize that context before constructing the endpoint. See <see href="https://docs.rs/iroh-dns/latest/iroh_dns/fn.install_android_jni_context.html">iroh_dns::install_android_jni_context</see> for details (the function is also exported as <c>iroh::dns::install_android_jni_context</c>).
    /// </para>
    /// <para>
    /// If no JNI context is installed, iroh relies on panic unwinding to detect the error, and will then use the fallback nameservers instead, subject to the resolver's <see cref="AWIroh.Dns.FallbackMode"/>. Note that if your compilation profile sets <c>panic = "abort"</c>, this can't work, and thus your app will panic if using a default <c>DnsResolver</c> without first initializing the JNI context.
    /// </para>
    /// </remarks>
    public struct iroh_endpoint_Endpoint { }

    /// <summary>
    /// Options for the <c>Endpoint.ConnectWithOpts</c> function.
    /// </summary>
    public struct iroh_endpoint_ConnectOptions { }

    /// <summary>
    /// Future returned from <c>Endpoint.Closed</c>.
    /// </summary>
    public struct iroh_endpoint_EndpointClosed { }

    /// <summary>
    /// Connection status of a single home relay.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Observed via <c>Endpoint.HomeRelayStatus</c>.
    /// </para>
    /// </remarks>
    public struct iroh_endpoint_RelayStatus { }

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
    public struct iroh_protocol_Router { }

    /// <summary>
    /// Builder for creating a <see cref="AWIroh.Protocol.Router"/> for accepting protocols.
    /// </summary>
    public struct iroh_protocol_RouterBuilder { }

    /// <summary>
    /// Latencies per relay endpoint.
    /// </summary>
    public struct iroh_unstable_net_report_RelayLatencies { }

    /// <summary>
    /// Error returned when a staggered call fails.
    /// </summary>
    public struct iroh_dns_StaggeredError { }

    /// <summary>
    /// Builder for <see cref="AWIroh.Dns.DnsResolver"/>.
    /// </summary>
    public struct iroh_dns_Builder { }

    /// <summary>
    /// A DNS nameserver configuration for a single server.
    /// </summary>
    public struct iroh_dns_NameserverConfig { }

    /// <summary>
    /// The DNS resolver used throughout <c>iroh</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// By default, we use a built-in resolver that reads the system's DNS configuration. The nameservers can be customized by constructing the resolver with <c>builder</c>. Alternatively, you can create a fully custom DNS resolver by implementing the <c>Resolver</c> trait and creating the resolver with <c>custom</c>.
    /// </para>
    /// <para>
    /// <b>Usage on Android</b>
    /// </para>
    /// <para>
    /// The system-defaults reader uses JNI through <see href="https://docs.rs/ndk-context">ndk_context</see>, which must be initialized with a <c>JavaVM</c> and <c>Application</c> context before the resolver is constructed. Glue crates like ndk-glue and android-activity do this before <c>main</c>. Apps that don't use either should call <c>install_android_jni_context</c> once at startup, see docs there for details.
    /// </para>
    /// <para>
    /// If <c>ndk_context</c> is not initialized, fetching the system config on Android will fail and the resolver will use the fallback nameservers instead, subject to the configured <see cref="AWIroh.Dns.FallbackMode"/>. Due to how things are implemented in <c>ndk_context</c>, detecting the failure relies on unwinding a panic. If your app uses <c>panic = "abort"</c> in its compilation profile, this doesn't work, so in that case your app will panic if no JNI context is initialized. Therefore, either make sure that the JNI context is installed, or don't use <c>panic = "abort"</c>.
    /// </para>
    /// </remarks>
    public struct iroh_dns_DnsResolver { }

    /// <summary>
    /// Record data for a TXT record.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This contains a list of character strings, as defined in <see href="https://datatracker.ietf.org/doc/html/rfc1035#section-3.3.14">RFC 1035 Section 3.3.14</see>.
    /// </para>
    /// <para>
    /// <see cref="AWIroh.Dns.TxtRecordData"/> implements <c>fmt.Display</c>, so you can call <c>ToString.ToString</c> to convert the record data into a string. This will parse each character string with <c>String.FromUtf8Lossy</c> and then concatenate all strings without a separator.
    /// </para>
    /// <para>
    /// If you want to process each character string individually, use <c>iter</c>.
    /// </para>
    /// </remarks>
    public struct iroh_dns_TxtRecordData { }

    /// <summary>
    /// A secret key.
    /// </summary>
    public struct iroh_SecretKey { }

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
    public struct iroh_RelayUrl { }

    /// <summary>
    /// Can occur when parsing a string into a <see cref="AWIroh.RelayUrl"/>.
    /// </summary>
    public struct iroh_RelayUrlParseError { }

    /// <summary>
    /// Verification of a signature failed.
    /// </summary>
    public struct iroh_SignatureError { }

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
    public struct iroh_RelayMap { }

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
    public struct iroh_CustomAddr { }

    /// <summary>
    /// Configuration for the <c>Cubic</c> congestion controller
    /// </summary>
    public struct iroh_endpoint_CubicConfig { }

    /// <summary>
    /// The RFC8312 congestion controller, as widely used for TCP
    /// </summary>
    public struct iroh_endpoint_Cubic { }

    /// <summary>
    /// Configuration for the <c>NewReno</c> congestion controller
    /// </summary>
    public struct iroh_endpoint_NewRenoConfig { }

    /// <summary>
    /// A simple, standard congestion controller
    /// </summary>
    public struct iroh_endpoint_NewReno { }

    /// <summary>
    /// Configuration for the <c>Bbr3</c> congestion controller Different pacing_gains can be set to modify the multiplier used to increase the sending rates. Different cwnd_gains can be set to modify the multiplier used to increase the congestion windows. All of these parameters are specific to different states of the algorithm: see <c>BbrState</c> <c>pacing_margin_percent</c> is used to set a margin when calculating the <c>pacing_rate</c> in order to not send at 100% capacity when calculating pacing.
    /// </summary>
    public struct iroh_endpoint_Bbr3Config { }

    /// <summary>
    /// Experimental! Use at your own risk.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Aims for reduced buffer bloat and improved performance over high bandwidth-delay product networks. Based on <see href="https://www.ietf.org/archive/id/draft-ietf-ccwg-bbr-05.html"/> equivalent to a combination of BBR and C states <see href="https://www.ietf.org/archive/id/draft-ietf-ccwg-bbr-05.html#section-2.4"/> <see href="https://www.ietf.org/archive/id/draft-ietf-ccwg-bbr-05.html#section-2.1"/>
    /// </para>
    /// </remarks>
    public struct iroh_endpoint_Bbr3 { }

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
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_EndpointAddr
    {
        /// <summary>
        /// The endpoint's identifier.
        /// </summary>
        public iroh_PublicKey id;
        /// <summary>
        /// The endpoint's addresses.
        /// </summary>
        public awiroh_Vec_iroh_TransportAddr addrs;
    }

    /// <summary>
    /// Information on a specific relay server.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Includes the Url where it can be dialed.
    /// </para>
    /// </remarks>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_RelayConfig
    {
        /// <summary>
        /// The <see cref="AWIroh.RelayUrl"/> where this relay server can be dialed.
        /// </summary>
        public iroh_RelayUrl* url;
        /// <summary>
        /// Configuration to speak to the QUIC endpoint on the relay server.
        /// </summary>
        /// <remarks>
        /// <para>
        /// When <c>None</c>, we will not attempt to do QUIC address discovery with this relay server.
        /// </para>
        /// </remarks>
        public awiroh_Option_iroh_RelayQuicConfig quic;
        /// <summary>
        /// Optional authorization token sent to the relay.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Set via <c>RelayConfig.WithAuthToken</c>.
        /// </para>
        /// </remarks>
        public awiroh_Option_awiroh_String auth_token;
    }

    /// <summary>
    /// Configuration for speaking to the QUIC endpoint on the relay server to do QUIC address discovery.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Defaults to using <c>DEFAULT_RELAY_QUIC_PORT</c>.
    /// </para>
    /// </remarks>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_RelayQuicConfig
    {
        /// <summary>
        /// The port on which the connection should be bound to.
        /// </summary>
        public ushort port;
    }

    /// <summary>
    /// Information about an endpoint that may be published to and resolved from discovery services.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This struct couples a <c>EndpointId</c> with its associated <see cref="AWIroh.EndpointInfo.EndpointData"/>.
    /// </para>
    /// </remarks>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_info_EndpointInfo
    {
        /// <summary>
        /// The <c>EndpointId</c> of the endpoint this is about.
        /// </summary>
        public iroh_PublicKey endpoint_id;
        /// <summary>
        /// The information published about the endpoint.
        /// </summary>
        public iroh_endpoint_info_EndpointData* data;
    }

    /// <summary>
    /// A *direct address* on which an iroh-endpoint might be contactable.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Direct addresses are UDP socket addresses on which an iroh endpoint could potentially be contacted.  These can come from various sources depending on the network topology of the iroh endpoint, see <see cref="AWIroh.Endpoint.DirectAddrType"/> for the several kinds of sources.
    /// </para>
    /// <para>
    /// This is essentially a combination of our local addresses combined with any reflexive transport addresses we discovered using QAD.
    /// </para>
    /// </remarks>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_DirectAddr
    {
        /// <summary>
        /// The address.
        /// </summary>
        public std_net_SocketAddr addr;
        /// <summary>
        /// The origin of this direct address.
        /// </summary>
        public iroh_endpoint_DirectAddrType typ;
    }

    /// <summary>
    /// Configuration for the net report component.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Controls which probes and checks are performed when generating network reports. All options default to <c>true</c>.
    /// </para>
    /// </remarks>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_NetReportConfig
    {
        /// <summary>
        /// Run HTTPS latency probes against relay servers.
        /// </summary>
        /// <remarks>
        /// <para>
        /// HTTPS latency probes perform an empty HTTPS GET request to each configured relay server and measure latency.
        /// </para>
        /// <para>
        /// They are performed in addition to the QUIC address discovery (QAD) probes. In networks that do not allow QUIC traffic, they are the only way to detect relay latencies and thus the preferred relay.
        /// </para>
        /// <para>
        /// Disabling them is harmless on networks that do allow QUIC traffic, but will completely prevent finding the home relay on networks that do block QUIC.
        /// </para>
        /// </remarks>
        public bool https_probes;
        /// <summary>
        /// Check for captive portals when generating the first report.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This is done by accessing a well-known URL that is available on each relay server, <c>/generate_204</c>. If a GET request to this URL returns anything else but a 204 No Content response, we assume we are behind a captive portal.
        /// </para>
        /// <para>
        /// When we have detected that we are behind a captive portal, we try to contact the relay servers more frequently in case the captive portal status changes.
        /// </para>
        /// </remarks>
        public bool captive_portal_check;
    }

    /// <summary>
    /// Reason given by an application for closing the connection
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_ApplicationClose
    {
        /// <summary>
        /// Application-specific reason code
        /// </summary>
        public iroh_endpoint_VarInt error_code;
        /// <summary>
        /// Human-readable reason for the close
        /// </summary>
        public awiroh_Vec_byte reason;
    }

    /// <summary>
    /// A chunk of data from the receive stream
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_Chunk
    {
        /// <summary>
        /// The offset in the stream
        /// </summary>
        public ulong offset;
        /// <summary>
        /// The contents of the chunk
        /// </summary>
        public awiroh_Vec_byte bytes;
    }

    /// <summary>
    /// State of a <see cref="AWIroh.Endpoint.Connection"/> at the moment it was closed.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Returned by the <c>OnClosed</c> future from <c>Connection.OnClosed</c>.
    /// </para>
    /// </remarks>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_Closed
    {
        /// <summary>
        /// The reason the connection was closed.
        /// </summary>
        public iroh_endpoint_ConnectionError reason;
        /// <summary>
        /// Aggregate connection statistics at the moment of close.
        /// </summary>
        public iroh_endpoint_ConnectionStats stats;
        /// <summary>
        /// Per-path statistics for every path the connection knew about at close time.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This includes paths that haven't been discarded at close time, plus any already-discarded paths whose final stats had been retained because a <see cref="AWIroh.Endpoint.Path"/> or <c>WeakPathHandle</c> handle was kept alive.
        /// </para>
        /// </remarks>
        public awiroh_Vec_awiroh_Tuple2_iroh_endpoint_PathId_iroh_endpoint_PathStats path_stats;
    }

    /// <summary>
    /// Reason given by the transport for closing the connection
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_ConnectionClose
    {
        /// <summary>
        /// Class of error as encoded in the specification
        /// </summary>
        public iroh_endpoint_TransportErrorCode error_code;
        /// <summary>
        /// Type of frame that caused the close
        /// </summary>
        public iroh_endpoint_MaybeFrame frame_type;
        /// <summary>
        /// Human-readable reason for the close
        /// </summary>
        public awiroh_Vec_byte reason;
    }

    /// <summary>
    /// Connection statistics.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The fields here are a sum of the respective fields in the <see cref="AWIroh.Endpoint.PathStats"/> for all the paths that exist as well as all paths that previously existed.
    /// </para>
    /// </remarks>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_ConnectionStats
    {
        /// <summary>
        /// Statistics about UDP datagrams transmitted on the connection.
        /// </summary>
        public iroh_endpoint_UdpStats udp_tx;
        /// <summary>
        /// Statistics about UDP datagrams received on the connection.
        /// </summary>
        public iroh_endpoint_UdpStats udp_rx;
        /// <summary>
        /// Statistics about frames transmitted on the connection.
        /// </summary>
        public iroh_endpoint_FrameStats frame_tx;
        /// <summary>
        /// Statistics about frames received on the connection.
        /// </summary>
        public iroh_endpoint_FrameStats frame_rx;
        /// <summary>
        /// The number of QUIC packets sent on the connection (sum across all paths).
        /// </summary>
        /// <remarks>
        /// <para>
        /// See also <c>PathStats.SentPackets</c>.
        /// </para>
        /// </remarks>
        public ulong sent_packets;
        /// <summary>
        /// The total number of QUIC bytes sent on the connection (sum across all paths).
        /// </summary>
        /// <remarks>
        /// <para>
        /// See also <c>PathStats.SentBytes</c>.
        /// </para>
        /// </remarks>
        public ulong sent_bytes;
        /// <summary>
        /// The number of packets lost on the connection.
        /// </summary>
        /// <remarks>
        /// <para>
        /// See also <c>PathStats.LostPackets</c>.
        /// </para>
        /// </remarks>
        public ulong lost_packets;
        /// <summary>
        /// The number of bytes lost on the connection.
        /// </summary>
        /// <remarks>
        /// <para>
        /// See also <c>PathStats.LostBytes</c>.
        /// </para>
        /// </remarks>
        public ulong lost_bytes;
    }

    /// <summary>
    /// Common congestion controller metrics used both for logging purposes but also to alter the pacing of the connection with <c>pacing_rate</c> and <c>send_quantum</c>
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_ControllerMetrics
    {
        /// <summary>
        /// Congestion window (bytes)
        /// </summary>
        public ulong congestion_window;
        /// <summary>
        /// Slow start threshold (bytes)
        /// </summary>
        public awiroh_Option_ulong ssthresh;
        /// <summary>
        /// Pacing rate (bytes/s)
        /// </summary>
        public awiroh_Option_ulong pacing_rate;
        /// <summary>
        /// Send Quantum (bytes) used to control the size of packet bursts
        /// </summary>
        public awiroh_Option_ulong send_quantum;
        /// <summary>
        /// Estimated sustainable path bandwidth (bits/s).
        /// </summary>
        public awiroh_Option_ulong bandwidth_estimate;
    }

    /// <summary>
    /// Number of frames transmitted or received of each frame type.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_FrameStats
    {
        public ulong acks;
        public ulong path_acks;
        public ulong ack_frequency;
        public ulong crypto;
        public ulong connection_close;
        public ulong data_blocked;
        public ulong datagram;
        public byte handshake_done;
        public ulong immediate_ack;
        public ulong max_data;
        public ulong max_stream_data;
        public ulong max_streams_bidi;
        public ulong max_streams_uni;
        public ulong new_connection_id;
        public ulong path_new_connection_id;
        public ulong new_token;
        public ulong path_challenge;
        public ulong path_response;
        public ulong ping;
        public ulong reset_stream;
        public ulong retire_connection_id;
        public ulong path_retire_connection_id;
        public ulong stream_data_blocked;
        public ulong streams_blocked_bidi;
        public ulong streams_blocked_uni;
        public ulong stop_sending;
        public ulong stream;
        public ulong observed_addr;
        public ulong path_abandon;
        public ulong path_status_available;
        public ulong path_status_backup;
        public ulong max_path_id;
        public ulong paths_blocked;
        public ulong path_cids_blocked;
        public ulong add_address;
        public ulong reach_out;
        public ulong remove_address;
    }

    /// <summary>
    /// Statistics related to a transmission path.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_PathStats
    {
        /// <summary>
        /// Current best estimate of this connection's latency (round-trip-time).
        /// </summary>
        public std_time_Duration rtt;
        /// <summary>
        /// Statistics about datagrams and bytes sent on this path.
        /// </summary>
        public iroh_endpoint_UdpStats udp_tx;
        /// <summary>
        /// Statistics about datagrams and bytes received on this path.
        /// </summary>
        public iroh_endpoint_UdpStats udp_rx;
        /// <summary>
        /// Statistics about frames transmitted on this path.
        /// </summary>
        public iroh_endpoint_FrameStats frame_tx;
        /// <summary>
        /// Statistics about frames received on this path.
        /// </summary>
        public iroh_endpoint_FrameStats frame_rx;
        /// <summary>
        /// Current congestion window of the connection.
        /// </summary>
        public ulong cwnd;
        /// <summary>
        /// Congestion controller's estimate of sustainable path bandwidth, in bits per second.
        /// </summary>
        /// <remarks>
        /// <para>
        /// <c>None</c> when the congestion controller does not provide an estimate.
        /// </para>
        /// </remarks>
        public awiroh_Option_ulong bandwidth_estimate;
        /// <summary>
        /// Congestion events on the connection.
        /// </summary>
        public ulong congestion_events;
        /// <summary>
        /// Spurious congestion events on the connection.
        /// </summary>
        public ulong spurious_congestion_events;
        /// <summary>
        /// The number of QUIC packets sent on this path.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This counts all packets that are tracked for acknowledgement, including MTUD probes and other probes. It does *not* count off-path packets (e.g. off-path path challenges, off-path path responses, or NAT traversal probes) which are sent via a different code path and are not tracked for acknowledgement.
        /// </para>
        /// <para>
        /// More specific counters such as <c>SentPlpmtudProbes</c> allow breaking this number down further. To get the number of non-probe packets sent, subtract <c>SentPlpmtudProbes</c> from this value.
        /// </para>
        /// <para>
        /// This counts individual QUIC packets, which may differ from <c>UdpStats.Datagrams</c> when packets are coalesced into a single UDP datagram.
        /// </para>
        /// </remarks>
        public ulong sent_packets;
        /// <summary>
        /// The total number of QUIC bytes sent on this path (sum of all sent packet sizes).
        /// </summary>
        /// <remarks>
        /// <para>
        /// This counts only the QUIC packet payload bytes, not UDP/IP header bytes. It does not count bytes for ACK-only (non-ack-eliciting, non-padded) packets, in an effort to stay consistent with <c>LostBytes</c>.
        /// </para>
        /// <para>
        /// If you're interested in the full amount of bytes transmitted, consider looking at <c>ConnectionStats.UdpTx</c>.
        /// </para>
        /// </remarks>
        public ulong sent_bytes;
        /// <summary>
        /// The number of packets lost on this path.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This counts all packets declared lost, including MTUD probes. More specific counters such as <c>LostPlpmtudProbes</c> allow breaking this number down further.
        /// </para>
        /// </remarks>
        public ulong lost_packets;
        /// <summary>
        /// The number of bytes lost on this path.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This does not count bytes for ACK-only (non-ack-eliciting, non-padded) packets.
        /// </para>
        /// </remarks>
        public ulong lost_bytes;
        /// <summary>
        /// The number of PLPMTUD probe packets sent on this path.
        /// </summary>
        /// <remarks>
        /// <para>
        /// These are also counted by <c>SentPackets</c> and <c>SentBytes</c>. They are also counted by <c>UdpStats.Datagrams</c>.
        /// </para>
        /// </remarks>
        public ulong sent_plpmtud_probes;
        /// <summary>
        /// The number of PLPMTUD probe packets lost on this path.
        /// </summary>
        /// <remarks>
        /// <para>
        /// These are also counted by <c>LostPackets</c> and <c>LostBytes</c>.
        /// </para>
        /// </remarks>
        public ulong lost_plpmtud_probes;
        /// <summary>
        /// The number of times a black hole was detected in the path.
        /// </summary>
        public ulong black_holes_detected;
        /// <summary>
        /// Largest UDP payload size the path currently supports.
        /// </summary>
        public ushort current_mtu;
    }

    /// <summary>
    /// Statistics about UDP datagrams transmitted or received on a connection.
    /// </summary>
    /// <remarks>
    /// <para>
    /// All QUIC packets are carried by UDP datagrams. Hence, these statistics cover all traffic on a connection.
    /// </para>
    /// </remarks>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_UdpStats
    {
        /// <summary>
        /// The number of UDP datagrams observed.
        /// </summary>
        public ulong datagrams;
        /// <summary>
        /// The total amount of bytes which have been transferred inside UDP datagrams.
        /// </summary>
        public ulong bytes;
        /// <summary>
        /// The number of I/O operations executed.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This can't be measured from this crate and will always be 0
        /// </para>
        /// </remarks>
        public ulong ios;
    }

    /// <summary>
    /// Transport-level errors occur when a peer violates the protocol specification
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Note</b>
    /// </para>
    /// <para>
    /// The <c>PartialEq</c> implementation for this type performs comparison on the <c>code</c> field only
    /// </para>
    /// </remarks>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_TransportError
    {
        /// <summary>
        /// Type of error
        /// </summary>
        public iroh_endpoint_TransportErrorCode code;
        /// <summary>
        /// Frame type that triggered the error
        /// </summary>
        public iroh_endpoint_MaybeFrame frame;
        /// <summary>
        /// Human-readable explanation of the reason
        /// </summary>
        public awiroh_String reason;
        /// <summary>
        /// An underlying crypto (e.g. TLS) layer error
        /// </summary>
        public awiroh_Option_awiroh_String crypto;
    }

    /// <summary>
    /// A net_report report.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_unstable_net_report_NetReport
    {
        /// <summary>
        /// A QAD IPv4 round trip completed.
        /// </summary>
        public bool udp_v4;
        /// <summary>
        /// A QAD IPv6 round trip completed.
        /// </summary>
        public bool udp_v6;
        /// <summary>
        /// Whether the reported public address differs when probing different servers (on IPv4).
        /// </summary>
        public awiroh_Option_bool mapping_varies_by_dest_ipv4;
        /// <summary>
        /// Whether the reported public address differs when probing different servers (on IPv6).
        /// </summary>
        public awiroh_Option_bool mapping_varies_by_dest_ipv6;
        /// <summary>
        /// The relay server with the lowest latency, if any.
        /// </summary>
        public iroh_RelayUrl* preferred_relay;
        /// <summary>
        /// The measured latency to each relay, keyed by relay URL.
        /// </summary>
        public iroh_unstable_net_report_RelayLatencies* relay_latency;
        /// <summary>
        /// The discovered global IPv4 address and port, if any.
        /// </summary>
        public awiroh_Option_std_net_SocketAddrV4 global_v4;
        /// <summary>
        /// The discovered global IPv6 address and port, if any.
        /// </summary>
        public awiroh_Option_std_net_SocketAddrV6 global_v6;
        /// <summary>
        /// CaptivePortal is set when we think there's a captive portal that is intercepting HTTP traffic.
        /// </summary>
        public awiroh_Option_bool captive_portal;
    }

    /// <summary>
    /// Labels identifying an address lookup service by its provenance string, see <c>Item.Provenance</c>.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_address_lookup_ServiceLabels
    {
        /// <summary>
        /// Provenance string of the service.
        /// </summary>
        public awiroh_String service;
    }

    /// <summary>
    /// Metrics collected by address lookup.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A lookup is one call to <c>AddressLookupServices::resolve</c> and queries all configured services at once. Each service can yield several results and errors per lookup; those are counted in the <c>service_*</c> counters, labeled by the service's provenance (e.g. <c>dns</c>, <c>pkarr</c>).
    /// </para>
    /// </remarks>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_metrics_AddressLookupMetrics
    {
        /// <summary>
        /// Lookups started.
        /// </summary>
        public ulong lookups;
        /// <summary>
        /// Lookups that ended without a single result.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Includes lookups with no services configured. Lookups abandoned early (e.g. once a connection is established) are not counted.
        /// </para>
        /// </remarks>
        public ulong lookups_failed;
    }

    /// <summary>
    /// Enum of metrics for the module
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_metrics_NetReportMetrics
    {
        /// <summary>
        /// Number of reports executed by net_report, including full reports.
        /// </summary>
        public ulong reports;
        /// <summary>
        /// Number of full reports executed by net_report
        /// </summary>
        public ulong reports_full;
        /// <summary>
        /// Number of port mapping attempts.
        /// </summary>
        public ulong portmap_attempts;
        /// <summary>
        /// Number of times an external address was obtained via port mapping.
        /// </summary>
        public ulong portmap_external_address_updated;
    }

    /// <summary>
    /// Metrics collected by the iroh socket.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_metrics_SocketMetrics
    {
        /// <summary>
        /// Intended to count updates to the local direct address set, but currently unused (never incremented).
        /// </summary>
        public ulong update_direct_addrs;
        /// <summary>
        /// Number of bytes sent over IPv4.
        /// </summary>
        public ulong send_ipv4;
        /// <summary>
        /// Number of bytes sent over IPv6.
        /// </summary>
        public ulong send_ipv6;
        /// <summary>
        /// Number of bytes sent over the relay transport.
        /// </summary>
        public ulong send_relay;
        /// <summary>
        /// Number of datagrams dropped because the send queue of a relay connection was full.
        /// </summary>
        public ulong send_relay_queue_full;
        /// <summary>
        /// Number of data bytes received over the relay transport.
        /// </summary>
        public ulong recv_data_relay;
        /// <summary>
        /// Number of data bytes received over any custom transport.
        /// </summary>
        public ulong recv_data_custom;
        /// <summary>
        /// Number of data bytes received over IPv4.
        /// </summary>
        public ulong recv_data_ipv4;
        /// <summary>
        /// Number of data bytes received over IPv6.
        /// </summary>
        public ulong recv_data_ipv6;
        /// <summary>
        /// Number of QUIC datagrams received.
        /// </summary>
        public ulong recv_datagrams;
        /// <summary>
        /// Number of receive events that used GRO (coalesced datagram batches).
        /// </summary>
        /// <remarks>
        /// <para>
        /// This counts batches, not the individual datagrams within them. See <c>RecvDatagrams</c> for the datagram count.
        /// </para>
        /// </remarks>
        public ulong recv_gro_datagrams;
        /// <summary>
        /// Number of times the home relay changed to a different relay.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This includes the initial assignment from no home relay to a home relay.
        /// </para>
        /// </remarks>
        public ulong relay_home_change;
        /// <summary>
        /// Number of connections to a relay server that were established.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Failed dial attempts are not counted. A relay that is reconnected to is counted once per connection, so this grows on every reconnect.
        /// </para>
        /// </remarks>
        public ulong relay_conns_success;
        /// <summary>
        /// Number of failed attempts to connect to a relay server.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Each attempt is counted, so an unreachable relay increments this on every retry.
        /// </para>
        /// </remarks>
        public ulong relay_conns_failed;
        /// <summary>
        /// Number of connections to a relay server that ended.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Paired with <c>RelayConnsSuccess</c>, so the number of current connections is <c>relay_conns_success</c> - <c>relay_conns_closed</c>.
        /// </para>
        /// </remarks>
        public ulong relay_conns_closed;
        /// <summary>
        /// Number of relay connections on which the relay reported rate limiting.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This is incremented at most once per connection, so it counts the affected connections and not how often the relay reported the problem. Relate it to <c>RelayConnsSuccess</c> to see how many connections were affected.
        /// </para>
        /// </remarks>
        public ulong relay_conns_ratelimited;
        /// <summary>
        /// The number of times holepunching is initiated on a connection.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This can be incremented multiple times for a single connection. Note that only the client-side of a connection will increment this counter.
        /// </para>
        /// </remarks>
        public ulong holepunch_attempts;
        /// <summary>
        /// The number of network paths to peers that are direct.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This can be incremented multiple times for a single connection.
        /// </para>
        /// </remarks>
        public ulong paths_direct;
        /// <summary>
        /// The number of network paths to peers that are relayed.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This would typically only be incremented once for a single connection.
        /// </para>
        /// </remarks>
        public ulong paths_relay;
        /// <summary>
        /// The number of network paths to peers that are user defined.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This would typically only be incremented once for a single connection.
        /// </para>
        /// </remarks>
        public ulong paths_custom;
        /// <summary>
        /// The number of connections that have been direct connections.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This is only incremented once for each opened connection. See <c>num_conns_opened</c> for the number of opened connections.
        /// </para>
        /// </remarks>
        public ulong num_conns_direct;
        /// <summary>
        /// Number of connections opened (only handshaked connections are counted).
        /// </summary>
        public ulong num_conns_opened;
        /// <summary>
        /// Number of connections closed (only handshaked connections are counted).
        /// </summary>
        public ulong num_conns_closed;
        /// <summary>
        /// Number of IP transport paths opened.
        /// </summary>
        public ulong transport_ip_paths_added;
        /// <summary>
        /// Number of IP transport paths closed.
        /// </summary>
        public ulong transport_ip_paths_removed;
        /// <summary>
        /// Number of relay transport paths opened.
        /// </summary>
        public ulong transport_relay_paths_added;
        /// <summary>
        /// Number of relay transport paths closed.
        /// </summary>
        public ulong transport_relay_paths_removed;
        /// <summary>
        /// Number of custom transport paths opened.
        /// </summary>
        public ulong transport_custom_paths_added;
        /// <summary>
        /// Number of custom transport paths closed.
        /// </summary>
        public ulong transport_custom_paths_removed;
        /// <summary>
        /// Number of iterations of the main socket actor loop.
        /// </summary>
        public ulong actor_tick_main;
        /// <summary>
        /// Number of actor messages processed by the socket actor loop.
        /// </summary>
        public ulong actor_tick_msg;
        /// <summary>
        /// Number of periodic re-STUN timer ticks handled by the socket actor loop.
        /// </summary>
        public ulong actor_tick_re_stun;
        /// <summary>
        /// Number of port-mapping change events handled by the socket actor loop.
        /// </summary>
        public ulong actor_tick_portmap_changed;
        /// <summary>
        /// Intended to count direct address heartbeat ticks, but currently unused (never incremented).
        /// </summary>
        public ulong actor_tick_direct_addr_heartbeat;
        /// <summary>
        /// Number of local network interface (link) change events handled by the socket actor loop.
        /// </summary>
        public ulong actor_link_change;
        /// <summary>
        /// Number of times an input watcher or receiver closed in the socket actor loop.
        /// </summary>
        public ulong actor_tick_other;
    }

    /// <summary>
    /// Metrics collected by an <see cref="AWIroh.Endpoint.Endpoint"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// See <see cref="AWIroh.Endpoint.Endpoint"/> for details.
    /// </para>
    /// </remarks>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_metrics_EndpointMetrics
    {
        /// <summary>
        /// Metrics collected by the endpoint's socket.
        /// </summary>
        public iroh_metrics_SocketMetrics socket;
        /// <summary>
        /// Metrics collected by net reports.
        /// </summary>
        public iroh_metrics_NetReportMetrics net_report;
        /// <summary>
        /// Metrics collected by address lookup.
        /// </summary>
        public iroh_metrics_AddressLookupMetrics address_lookup;
    }

    /// <summary>
    /// A public key.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The key itself is stored as the <c>CompressedEdwards</c> y-coordinate of the public key. It is verified to decompress into a valid key when created.
    /// </para>
    /// </remarks>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_PublicKey
    {
        public fixed byte bytes[32];
    }

    /// <summary>
    /// Ed25519 signature.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_Signature
    {
        public fixed byte bytes[64];
    }

    /// <summary>
    /// An integer less than 2^62
    /// </summary>
    /// <remarks>
    /// <para>
    /// Values of this type are suitable for encoding as QUIC variable-length integer.
    /// </para>
    /// </remarks>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_VarInt
    {
        public ulong value;
    }

    /// <summary>
    /// Id representing different paths when using multipath extension
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_PathId
    {
        public uint value;
    }

    /// <summary>
    /// Identifier for a stream within a particular connection
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_StreamId
    {
        public ulong value;
    }

    /// <summary>
    /// Transport-level error code
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_TransportErrorCode
    {
        public ulong value;
    }

    /// <summary>
    /// Maximum duration of inactivity to accept before timing out the connection
    /// </summary>
    /// <remarks>
    /// <para>
    /// This wraps an underlying <see cref="AWIroh.Endpoint.VarInt"/>, representing the duration in milliseconds. Values can be constructed by converting directly from <c>VarInt</c>, or using <c>TryFrom&lt;Duration&gt;</c>.
    /// </para>
    /// <code>
    /// // A `VarInt`-encoded value in milliseconds
    /// let timeout = IdleTimeout::from(VarInt::from_u32(10_000));
    ///
    /// // Try to convert a `Duration` into a `VarInt`-encoded timeout
    /// let timeout = IdleTimeout::try_from(Duration::from_secs(10))?;
    /// </code>
    /// </remarks>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_IdleTimeout
    {
        public iroh_endpoint_VarInt value;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_StreamInfo
    {
        public byte value;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_DatagramInfo
    {
        public byte value;
    }

    /// <summary>
    /// The type of direct address.
    /// </summary>
    /// <remarks>
    /// <para>
    /// These are the various sources or origins from which an iroh endpoint might have found a possible <see cref="AWIroh.Endpoint.DirectAddr"/>.
    /// </para>
    /// </remarks>
    public enum iroh_endpoint_DirectAddrType : uint
    {
        /// <summary>
        /// Not yet determined..
        /// </summary>
        Unknown,
        /// <summary>
        /// A locally bound socket address.
        /// </summary>
        Local,
        /// <summary>
        /// Public internet address discovered via QAD.
        /// </summary>
        /// <remarks>
        /// <para>
        /// When possible an iroh endpoint will perform QAD to discover which is the address from which it sends data on the public internet.  This can be different from locally bound addresses when the endpoint is on a local network which performs NAT or similar.
        /// </para>
        /// </remarks>
        Qad,
        /// <summary>
        /// An address assigned by the router using port mapping.
        /// </summary>
        /// <remarks>
        /// <para>
        /// When possible an iroh endpoint will request a port mapping from the local router to get a publicly routable direct address.
        /// </para>
        /// </remarks>
        Portmapped,
        /// <summary>
        /// Hard NAT: QAD'ed IPv4 address + local fixed port.
        /// </summary>
        /// <remarks>
        /// <para>
        /// It is possible to configure iroh to bound to a specific port and independently configure the router to forward this port to the iroh endpoint.  This indicates a situation like this, which still uses QAD to discover the public address.
        /// </para>
        /// </remarks>
        Qad4LocalPort,
        /// <summary>
        /// An address explicitly provided by the user via configuration.
        /// </summary>
        Config,
    }

    /// <summary>
    /// Information how a transport address is used.
    /// </summary>
    public enum iroh_endpoint_TransportAddrUsage : uint
    {
        /// <summary>
        /// The address is in active use.
        /// </summary>
        Active,
        /// <summary>
        /// The address is not currently used.
        /// </summary>
        Inactive,
    }

    /// <summary>
    /// Configuration for the portmapper service (UPnP, PCP, NAT-PMP).
    /// </summary>
    /// <remarks>
    /// <para>
    /// Port mapping asks the local router to open an external port so peers can reach this endpoint directly, improving connectivity behind NATs. The discovery step (UPnP uses SSDP multicast) can, however, trigger firewall prompts on some networks — see <c>PortmapperConfig.Disabled</c>.
    /// </para>
    /// <para>
    /// Used with <c>Builder.PortmapperConfig</c>.
    /// </para>
    /// </remarks>
    public enum iroh_endpoint_PortmapperConfig : uint
    {
        /// <summary>
        /// Enable portmapping with default settings.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This is the default.
        /// </para>
        /// </remarks>
        Enabled,
        /// <summary>
        /// Disable portmapping.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Skips the UPnP/PCP/NAT-PMP gateway probing. Use this to avoid the SSDP multicast discovery that can raise firewall dialogs (notably on macOS), at the cost of potentially worse direct connectivity behind some NATs.
        /// </para>
        /// </remarks>
        Disabled,
    }

    /// <summary>
    /// Outcome of <c>EndpointHooks.BeforeConnect</c>
    /// </summary>
    public enum iroh_endpoint_BeforeConnectOutcome : uint
    {
        /// <summary>
        /// Accept the connect attempt.
        /// </summary>
        Accept,
        /// <summary>
        /// Reject the connect attempt.
        /// </summary>
        Reject,
    }

    /// <summary>
    /// Verdict from a <c>IncomingFilter</c> for an incoming connection.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The filter can accept the connection, send a retry token to validate the source address, actively refuse the connection, or silently drop it.
    /// </para>
    /// </remarks>
    public enum iroh_protocol_IncomingFilterOutcome : uint
    {
        /// <summary>
        /// Accept the connection.
        /// </summary>
        Accept,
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
        Retry,
        /// <summary>
        /// Actively refuse the connection. The remote will receive a CONNECTION_REFUSED error immediately.
        /// </summary>
        Reject,
        /// <summary>
        /// Ignore the connection entirely. The remote gets no response and will eventually time out.
        /// </summary>
        Ignore,
    }

    /// <summary>
    /// The protocol used to time an endpoint's latency.
    /// </summary>
    public enum iroh_unstable_net_report_Probe : uint
    {
        /// <summary>
        /// HTTPS
        /// </summary>
        Https,
        /// <summary>
        /// QUIC Address Discovery Ipv4
        /// </summary>
        QadIpv4,
        /// <summary>
        /// QUIC Address Discovery Ipv6
        /// </summary>
        QadIpv6,
    }

    /// <summary>
    /// How the resolver uses its fallback nameservers relative to the primary ones.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The *primary* nameservers come from the system DNS configuration and the nameservers added on the <see cref="AWIroh.Endpoint.Builder"/>. The *fallback* nameservers default to a set of public resolvers, which <c>Builder.FallbackNameserverConfigs</c> can override. Select the mode with <c>Builder.WithFallbackMode</c>.
    /// </para>
    /// </remarks>
    public enum iroh_dns_FallbackMode : uint
    {
        /// <summary>
        /// Never queries the fallback nameservers.
        /// </summary>
        Never,
        /// <summary>
        /// Races the fallback nameservers alongside the primary ones from the start.
        /// </summary>
        Eager,
        /// <summary>
        /// Uses the fallback nameservers only when the system configuration is empty.
        /// </summary>
        /// <remarks>
        /// <para>
        /// A system configuration counts as empty when it yields no nameservers, whether because it could not be read or because it listed none. One that did yield nameservers is never supplemented: if those fail at query time the lookup fails rather than escalating. Without <c>Builder.WithSystemDefaults</c> there is no configuration at all, which also counts as empty, so this behaves like <c>Eager</c> then.
        /// </para>
        /// </remarks>
        IfSystemEmpty,
        /// <summary>
        /// Keeps the fallback nameservers as a lower-priority tier.
        /// </summary>
        /// <remarks>
        /// <para>
        /// They are queried only once every primary nameserver has failed or timed out. This is the default.
        /// </para>
        /// </remarks>
        Deferred,
    }

    /// <summary>
    /// Protocols over which DNS records can be resolved.
    /// </summary>
    public enum iroh_dns_DnsProtocol : uint
    {
        /// <summary>
        /// DNS over UDP
        /// </summary>
        /// <remarks>
        /// <para>
        /// This is the classic DNS protocol and supported by most DNS servers.
        /// </para>
        /// </remarks>
        Udp,
        /// <summary>
        /// DNS over TCP
        /// </summary>
        /// <remarks>
        /// <para>
        /// This is specified in the original DNS RFCs, but is not supported by all DNS servers.
        /// </para>
        /// </remarks>
        Tcp,
        /// <summary>
        /// DNS over TLS
        /// </summary>
        /// <remarks>
        /// <para>
        /// Performs DNS lookups over TLS-encrypted TCP connections, as defined in <see href="https://www.rfc-editor.org/rfc/rfc7858.html">RFC 7858</see>.
        /// </para>
        /// </remarks>
        Tls,
        /// <summary>
        /// DNS over HTTPS
        /// </summary>
        /// <remarks>
        /// <para>
        /// Performs DNS lookups over HTTPS, as defined in <see href="https://www.rfc-editor.org/rfc/rfc8484.html">RFC 8484</see>.
        /// </para>
        /// </remarks>
        Https,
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
    public enum iroh_RelayProtocolVersion : uint
    {
        /// <summary>
        /// Version 1 (the only version supported until iroh 0.98.0)
        /// </summary>
        V1,
        /// <summary>
        /// Version 2 (added in iroh 0.98.0)
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Removed <c>Health</c> frame (id 11)</description></item>
        /// <item><description>Added <c>Status</c> frame (id 13)</description></item>
        /// </list>
        /// </remarks>
        V2,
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
        V3,
    }

    /// <summary>
    /// Whether a stream communicates data in both directions or only from the initiator
    /// </summary>
    public enum iroh_endpoint_Dir : uint
    {
        /// <summary>
        /// Data flows in both directions
        /// </summary>
        Bi = 0,
        /// <summary>
        /// Data flows only from the stream's initiator
        /// </summary>
        Uni = 1,
    }

    /// <summary>
    /// Whether an endpoint was the initiator of a connection
    /// </summary>
    public enum iroh_endpoint_Side : uint
    {
        /// <summary>
        /// The initiator of a connection
        /// </summary>
        Client = 0,
        /// <summary>
        /// The acceptor of a connection
        /// </summary>
        Server = 1,
    }

    public enum iroh_TransportAddr_Tag : uint
    {
        /// <summary>
        /// A relay server address.
        /// </summary>
        Relay,
        /// <summary>
        /// An IP based address.
        /// </summary>
        Ip,
        /// <summary>
        /// Custom transport address
        /// </summary>
        Custom,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_TransportAddr_Relay_Body
    {
        public iroh_RelayUrl* _0;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_TransportAddr_Ip_Body
    {
        public std_net_SocketAddr _0;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_TransportAddr_Custom_Body
    {
        public iroh_CustomAddr* _0;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_TransportAddr_Union
    {
        [FieldOffset(0)] public iroh_TransportAddr_Relay_Body Relay;
        [FieldOffset(0)] public iroh_TransportAddr_Ip_Body Ip;
        [FieldOffset(0)] public iroh_TransportAddr_Custom_Body Custom;
    }

    /// <summary>
    /// Available address types.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_TransportAddr
    {
        public iroh_TransportAddr_Tag tag;
        public iroh_TransportAddr_Union u;
    }

    public enum iroh_endpoint_RelayMode_Tag : uint
    {
        /// <summary>
        /// Disable relay servers completely. This means that neither listening nor dialing relays will be available.
        /// </summary>
        Disabled,
        /// <summary>
        /// Use the default relay map, with production relay servers from n0.
        /// </summary>
        /// <remarks>
        /// <para>
        /// See <c>prod</c> for the severs used.
        /// </para>
        /// </remarks>
        Default,
        /// <summary>
        /// Use the staging relay servers from n0.
        /// </summary>
        Staging,
        /// <summary>
        /// Use a custom relay map.
        /// </summary>
        Custom,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_RelayMode_Custom_Body
    {
        public iroh_RelayMap* _0;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_endpoint_RelayMode_Union
    {
        [FieldOffset(0)] public iroh_endpoint_RelayMode_Custom_Body Custom;
    }

    /// <summary>
    /// Configuration of the relay servers for an <see cref="AWIroh.Endpoint.Endpoint"/>.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_endpoint_RelayMode
    {
        public iroh_endpoint_RelayMode_Tag tag;
        public iroh_endpoint_RelayMode_Union u;
    }

    public enum iroh_endpoint_PathEvent_Tag : uint
    {
        /// <summary>
        /// A new network path was opened.
        /// </summary>
        Opened,
        /// <summary>
        /// A network path was closed.
        /// </summary>
        Closed,
        /// <summary>
        /// This path was selected for transmission of application data.
        /// </summary>
        Selected,
        /// <summary>
        /// Events were dropped before the subscriber received them.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Yielded when the subscriber does not poll the stream fast enough to keep up with the writer. The current set of open paths and the selected path remain accessible via <c>Connection::paths</c>.
        /// </para>
        /// </remarks>
        Lagged,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_PathEvent_Opened_Body
    {
        /// <summary>
        /// Path identifier.
        /// </summary>
        public iroh_endpoint_PathId id;
        /// <summary>
        /// Remote transport address.
        /// </summary>
        public iroh_TransportAddr remote_addr;
        /// <summary>
        /// Local address of the path, if known.
        /// </summary>
        public iroh_endpoint_LocalTransportAddr local_addr;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_PathEvent_Closed_Body
    {
        /// <summary>
        /// Path identifier.
        /// </summary>
        public iroh_endpoint_PathId id;
        /// <summary>
        /// Remote transport address.
        /// </summary>
        public iroh_TransportAddr remote_addr;
        /// <summary>
        /// Local address of the path, if known.
        /// </summary>
        public iroh_endpoint_LocalTransportAddr local_addr;
        /// <summary>
        /// Path statistics captured at close time.
        /// </summary>
        public iroh_endpoint_PathStats* last_stats;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_PathEvent_Selected_Body
    {
        /// <summary>
        /// Path identifier of the newly selected path.
        /// </summary>
        public iroh_endpoint_PathId id;
        /// <summary>
        /// Remote transport address of the newly selected path.
        /// </summary>
        public iroh_TransportAddr remote_addr;
        /// <summary>
        /// The local address of the newly selected path, if known.
        /// </summary>
        public iroh_endpoint_LocalTransportAddr local_addr;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_PathEvent_Lagged_Body
    {
        /// <summary>
        /// Number of events dropped since the last delivered event.
        /// </summary>
        public ulong missed;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_endpoint_PathEvent_Union
    {
        [FieldOffset(0)] public iroh_endpoint_PathEvent_Opened_Body Opened;
        [FieldOffset(0)] public iroh_endpoint_PathEvent_Closed_Body Closed;
        [FieldOffset(0)] public iroh_endpoint_PathEvent_Selected_Body Selected;
        [FieldOffset(0)] public iroh_endpoint_PathEvent_Lagged_Body Lagged;
    }

    /// <summary>
    /// Lifecycle notifications for a transmission paths in a connection.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_endpoint_PathEvent
    {
        public iroh_endpoint_PathEvent_Tag tag;
        public iroh_endpoint_PathEvent_Union u;
    }

    public enum iroh_endpoint_LocalTransportAddr_Tag : uint
    {
        /// <summary>
        /// The local IP.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This is almost always present, only some very old operating systems do not support it.
        /// </para>
        /// </remarks>
        Ip,
        /// <summary>
        /// The relay over which this network path is connected.
        /// </summary>
        Relay,
        /// <summary>
        /// The local custom address, if the transport reports one.
        /// </summary>
        Custom,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_LocalTransportAddr_Ip_Body
    {
        public awiroh_Option_std_net_IpAddr _0;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_LocalTransportAddr_Relay_Body
    {
        public iroh_RelayUrl* _0;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_LocalTransportAddr_Custom_Body
    {
        public iroh_CustomAddr* _0;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_endpoint_LocalTransportAddr_Union
    {
        [FieldOffset(0)] public iroh_endpoint_LocalTransportAddr_Ip_Body Ip;
        [FieldOffset(0)] public iroh_endpoint_LocalTransportAddr_Relay_Body Relay;
        [FieldOffset(0)] public iroh_endpoint_LocalTransportAddr_Custom_Body Custom;
    }

    /// <summary>
    /// The local address of a network path.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_endpoint_LocalTransportAddr
    {
        public iroh_endpoint_LocalTransportAddr_Tag tag;
        public iroh_endpoint_LocalTransportAddr_Union u;
    }

    public enum iroh_endpoint_IncomingAddr_Tag : uint
    {
        /// <summary>
        /// A direct connection from an IP address.
        /// </summary>
        Ip,
        /// <summary>
        /// A connection via a relay.
        /// </summary>
        Relay,
        /// <summary>
        /// A connection via a custom transport.
        /// </summary>
        Custom,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_IncomingAddr_Ip_Body
    {
        public std_net_SocketAddr _0;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_IncomingAddr_Relay_Body
    {
        /// <summary>
        /// The URL of the relay.
        /// </summary>
        public iroh_RelayUrl* url;
        /// <summary>
        /// The endpoint ID of the remote peer.
        /// </summary>
        public iroh_PublicKey endpoint_id;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_IncomingAddr_Custom_Body
    {
        public iroh_CustomAddr* _0;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_endpoint_IncomingAddr_Union
    {
        [FieldOffset(0)] public iroh_endpoint_IncomingAddr_Ip_Body Ip;
        [FieldOffset(0)] public iroh_endpoint_IncomingAddr_Relay_Body Relay;
        [FieldOffset(0)] public iroh_endpoint_IncomingAddr_Custom_Body Custom;
    }

    /// <summary>
    /// The remote address for an incoming connection.
    /// </summary>
    /// <remarks>
    /// <para>
    /// When the incoming connection is a direct connection, this is a SocketAddr. When it is a relay connection, we know both the relay URL and the endpoint ID.
    /// </para>
    /// </remarks>
    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_endpoint_IncomingAddr
    {
        public iroh_endpoint_IncomingAddr_Tag tag;
        public iroh_endpoint_IncomingAddr_Union u;
    }

    public enum iroh_endpoint_AfterHandshakeOutcome_Tag : uint
    {
        /// <summary>
        /// Accept the connection.
        /// </summary>
        Accept,
        /// <summary>
        /// Reject and close the connection.
        /// </summary>
        /// <remarks>
        /// <para>
        /// See <c>Connection::close</c> for details on <c>error_code</c> and <c>reason</c>.
        /// </para>
        /// </remarks>
        Reject,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_AfterHandshakeOutcome_Reject_Body
    {
        /// <summary>
        /// Error code to send with the connection close frame.
        /// </summary>
        public iroh_endpoint_VarInt error_code;
        /// <summary>
        /// Close reason to send with the connection close frame.
        /// </summary>
        public awiroh_Vec_byte reason;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_endpoint_AfterHandshakeOutcome_Union
    {
        [FieldOffset(0)] public iroh_endpoint_AfterHandshakeOutcome_Reject_Body Reject;
    }

    /// <summary>
    /// Outcome of <c>EndpointHooks.AfterHandshake</c>
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_endpoint_AfterHandshakeOutcome
    {
        public iroh_endpoint_AfterHandshakeOutcome_Tag tag;
        public iroh_endpoint_AfterHandshakeOutcome_Union u;
    }

    public enum iroh_endpoint_ZeroRttStatus_Tag : uint
    {
        /// <summary>
        /// If the 0-RTT data was accepted, you can continue to use any streams that were created before the handshake was completed.
        /// </summary>
        Accepted,
        /// <summary>
        /// If the 0-RTT data was rejected, any streams that were created before the handshake was completed will error and any data that was previously sent on those streams will need to be resent.
        /// </summary>
        Rejected,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_ZeroRttStatus_Accepted_Body
    {
        public iroh_endpoint_Connection* _0;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_ZeroRttStatus_Rejected_Body
    {
        public iroh_endpoint_Connection* _0;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_endpoint_ZeroRttStatus_Union
    {
        [FieldOffset(0)] public iroh_endpoint_ZeroRttStatus_Accepted_Body Accepted;
        [FieldOffset(0)] public iroh_endpoint_ZeroRttStatus_Rejected_Body Rejected;
    }

    /// <summary>
    /// Returned from <c>OutgoingZeroRttConnection.HandshakeCompleted</c>.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_endpoint_ZeroRttStatus
    {
        public iroh_endpoint_ZeroRttStatus_Tag tag;
        public iroh_endpoint_ZeroRttStatus_Union u;
    }

    public enum iroh_endpoint_ConnectionError_Tag : uint
    {
        /// <summary>
        /// The peer doesn't implement any supported version
        /// </summary>
        VersionMismatch,
        /// <summary>
        /// The peer violated the QUIC specification as understood by this implementation
        /// </summary>
        TransportError,
        /// <summary>
        /// The peer's QUIC stack aborted the connection automatically
        /// </summary>
        ConnectionClosed,
        /// <summary>
        /// The peer closed the connection
        /// </summary>
        ApplicationClosed,
        /// <summary>
        /// The peer is unable to continue processing this connection, usually due to having restarted
        /// </summary>
        Reset,
        /// <summary>
        /// Communication with the peer has lapsed for longer than the negotiated idle timeout
        /// </summary>
        /// <remarks>
        /// <para>
        /// If neither side is sending keep-alives, a connection will time out after a long enough idle period even if the peer is still reachable. See also <c>TransportConfig.MaxIdleTimeout</c> and <c>TransportConfig.KeepAliveInterval</c>.
        /// </para>
        /// </remarks>
        TimedOut,
        /// <summary>
        /// The local application closed the connection
        /// </summary>
        LocallyClosed,
        /// <summary>
        /// The connection could not be created because not enough of the CID space is available
        /// </summary>
        /// <remarks>
        /// <para>
        /// Try using longer connection IDs.
        /// </para>
        /// </remarks>
        CidsExhausted,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_ConnectionError_TransportError_Body
    {
        public iroh_endpoint_TransportError _0;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_ConnectionError_ConnectionClosed_Body
    {
        public iroh_endpoint_ConnectionClose _0;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_ConnectionError_ApplicationClosed_Body
    {
        public iroh_endpoint_ApplicationClose _0;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_endpoint_ConnectionError_Union
    {
        [FieldOffset(0)] public iroh_endpoint_ConnectionError_TransportError_Body TransportError;
        [FieldOffset(0)] public iroh_endpoint_ConnectionError_ConnectionClosed_Body ConnectionClosed;
        [FieldOffset(0)] public iroh_endpoint_ConnectionError_ApplicationClosed_Body ApplicationClosed;
    }

    /// <summary>
    /// Reasons why a connection might be lost
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_endpoint_ConnectionError
    {
        public iroh_endpoint_ConnectionError_Tag tag;
        public iroh_endpoint_ConnectionError_Union u;
    }

    public enum iroh_endpoint_FrameType_Tag : uint
    {
        Padding,
        Ping,
        Ack,
        AckEcn,
        ResetStream,
        StopSending,
        Crypto,
        NewToken,
        Stream,
        MaxData,
        MaxStreamData,
        MaxStreamsBidi,
        MaxStreamsUni,
        DataBlocked,
        StreamDataBlocked,
        StreamsBlockedBidi,
        StreamsBlockedUni,
        NewConnectionId,
        RetireConnectionId,
        PathChallenge,
        PathResponse,
        ConnectionClose,
        ApplicationClose,
        HandshakeDone,
        AckFrequency,
        ImmediateAck,
        Datagram,
        ObservedIpv4Addr,
        ObservedIpv6Addr,
        PathAck,
        PathAckEcn,
        PathAbandon,
        PathStatusBackup,
        PathStatusAvailable,
        PathNewConnectionId,
        PathRetireConnectionId,
        MaxPathId,
        PathsBlocked,
        PathCidsBlocked,
        AddIpv4Address,
        AddIpv6Address,
        ReachOutAtIpv4,
        ReachOutAtIpv6,
        RemoveAddress,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_FrameType_Stream_Body
    {
        public iroh_endpoint_StreamInfo _0;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_FrameType_Datagram_Body
    {
        public iroh_endpoint_DatagramInfo _0;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_endpoint_FrameType_Union
    {
        [FieldOffset(0)] public iroh_endpoint_FrameType_Stream_Body Stream;
        [FieldOffset(0)] public iroh_endpoint_FrameType_Datagram_Body Datagram;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_endpoint_FrameType
    {
        public iroh_endpoint_FrameType_Tag tag;
        public iroh_endpoint_FrameType_Union u;
    }

    public enum iroh_endpoint_MaybeFrame_Tag : uint
    {
        /// <summary>
        /// Not attributed to any particular <see cref="AWIroh.Endpoint.FrameType"/>.
        /// </summary>
        None,
        /// <summary>
        /// Attributed to some frame type this implementation does not recognize.
        /// </summary>
        Unknown,
        /// <summary>
        /// Attributed to a specific <see cref="AWIroh.Endpoint.FrameType"/>, never <c>FrameType.Padding</c>.
        /// </summary>
        Known,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_MaybeFrame_Unknown_Body
    {
        public ulong _0;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_MaybeFrame_Known_Body
    {
        public iroh_endpoint_FrameType _0;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_endpoint_MaybeFrame_Union
    {
        [FieldOffset(0)] public iroh_endpoint_MaybeFrame_Unknown_Body Unknown;
        [FieldOffset(0)] public iroh_endpoint_MaybeFrame_Known_Body Known;
    }

    /// <summary>
    /// The type used to refer to <see cref="AWIroh.Endpoint.FrameType"/>s in closing and transport errors.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_endpoint_MaybeFrame
    {
        public iroh_endpoint_MaybeFrame_Tag tag;
        public iroh_endpoint_MaybeFrame_Union u;
    }

    public enum iroh_endpoint_ReadError_Tag : uint
    {
        /// <summary>
        /// The peer abandoned transmitting data on this stream
        /// </summary>
        /// <remarks>
        /// <para>
        /// Carries an application-defined error code.
        /// </para>
        /// </remarks>
        Reset,
        /// <summary>
        /// The connection was lost
        /// </summary>
        ConnectionLost,
        /// <summary>
        /// The stream has already been stopped, finished, or reset
        /// </summary>
        ClosedStream,
        /// <summary>
        /// This was a 0-RTT stream and the server rejected it
        /// </summary>
        /// <remarks>
        /// <para>
        /// Can only occur on clients for 0-RTT streams, which can be opened using <c>Connecting::into_0rtt()</c>.
        /// </para>
        /// </remarks>
        ZeroRttRejected,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_ReadError_Reset_Body
    {
        public iroh_endpoint_VarInt _0;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_ReadError_ConnectionLost_Body
    {
        public iroh_endpoint_ConnectionError _0;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_endpoint_ReadError_Union
    {
        [FieldOffset(0)] public iroh_endpoint_ReadError_Reset_Body Reset;
        [FieldOffset(0)] public iroh_endpoint_ReadError_ConnectionLost_Body ConnectionLost;
    }

    /// <summary>
    /// Errors that arise from reading from a stream.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_endpoint_ReadError
    {
        public iroh_endpoint_ReadError_Tag tag;
        public iroh_endpoint_ReadError_Union u;
    }

    public enum iroh_endpoint_ReadExactError_Tag : uint
    {
        /// <summary>
        /// The stream finished before all bytes were read
        /// </summary>
        FinishedEarly,
        /// <summary>
        /// A read error occurred
        /// </summary>
        ReadError,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_ReadExactError_FinishedEarly_Body
    {
        public nuint _0;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_ReadExactError_ReadError_Body
    {
        public iroh_endpoint_ReadError _0;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_endpoint_ReadExactError_Union
    {
        [FieldOffset(0)] public iroh_endpoint_ReadExactError_FinishedEarly_Body FinishedEarly;
        [FieldOffset(0)] public iroh_endpoint_ReadExactError_ReadError_Body ReadError;
    }

    /// <summary>
    /// Errors that arise from reading from a stream.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_endpoint_ReadExactError
    {
        public iroh_endpoint_ReadExactError_Tag tag;
        public iroh_endpoint_ReadExactError_Union u;
    }

    public enum iroh_endpoint_ReadToEndError_Tag : uint
    {
        /// <summary>
        /// An error occurred during reading
        /// </summary>
        Read,
        /// <summary>
        /// The stream is larger than the user-supplied limit
        /// </summary>
        TooLong,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_ReadToEndError_Read_Body
    {
        public iroh_endpoint_ReadError _0;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_endpoint_ReadToEndError_Union
    {
        [FieldOffset(0)] public iroh_endpoint_ReadToEndError_Read_Body Read;
    }

    /// <summary>
    /// Errors from <c>RecvStream.ReadToEnd</c>
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_endpoint_ReadToEndError
    {
        public iroh_endpoint_ReadToEndError_Tag tag;
        public iroh_endpoint_ReadToEndError_Union u;
    }

    public enum iroh_endpoint_ResetError_Tag : uint
    {
        /// <summary>
        /// The connection was lost
        /// </summary>
        ConnectionLost,
        /// <summary>
        /// This was a 0-RTT stream and the server rejected it
        /// </summary>
        /// <remarks>
        /// <para>
        /// Can only occur on clients for 0-RTT streams, which can be opened using <c>Connecting::into_0rtt()</c>.
        /// </para>
        /// </remarks>
        ZeroRttRejected,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_ResetError_ConnectionLost_Body
    {
        public iroh_endpoint_ConnectionError _0;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_endpoint_ResetError_Union
    {
        [FieldOffset(0)] public iroh_endpoint_ResetError_ConnectionLost_Body ConnectionLost;
    }

    /// <summary>
    /// Errors that arise while waiting for a stream to be reset
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_endpoint_ResetError
    {
        public iroh_endpoint_ResetError_Tag tag;
        public iroh_endpoint_ResetError_Union u;
    }

    public enum iroh_endpoint_SendDatagramError_Tag : uint
    {
        /// <summary>
        /// The peer does not support receiving datagram frames
        /// </summary>
        UnsupportedByPeer,
        /// <summary>
        /// Datagram support is disabled locally
        /// </summary>
        Disabled,
        /// <summary>
        /// The datagram is larger than the connection can currently accommodate
        /// </summary>
        /// <remarks>
        /// <para>
        /// Indicates that the path MTU minus overhead or the limit advertised by the peer has been exceeded.
        /// </para>
        /// </remarks>
        TooLarge,
        /// <summary>
        /// The connection was lost
        /// </summary>
        ConnectionLost,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_SendDatagramError_ConnectionLost_Body
    {
        public iroh_endpoint_ConnectionError _0;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_endpoint_SendDatagramError_Union
    {
        [FieldOffset(0)] public iroh_endpoint_SendDatagramError_ConnectionLost_Body ConnectionLost;
    }

    /// <summary>
    /// Errors that can arise when sending a datagram
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_endpoint_SendDatagramError
    {
        public iroh_endpoint_SendDatagramError_Tag tag;
        public iroh_endpoint_SendDatagramError_Union u;
    }

    public enum iroh_endpoint_StoppedError_Tag : uint
    {
        /// <summary>
        /// The connection was lost
        /// </summary>
        ConnectionLost,
        /// <summary>
        /// This was a 0-RTT stream and the server rejected it
        /// </summary>
        /// <remarks>
        /// <para>
        /// Can only occur on clients for 0-RTT streams, which can be opened using <c>Connecting::into_0rtt()</c>.
        /// </para>
        /// </remarks>
        ZeroRttRejected,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_StoppedError_ConnectionLost_Body
    {
        public iroh_endpoint_ConnectionError _0;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_endpoint_StoppedError_Union
    {
        [FieldOffset(0)] public iroh_endpoint_StoppedError_ConnectionLost_Body ConnectionLost;
    }

    /// <summary>
    /// Errors that arise while monitoring for a send stream stop from the peer
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_endpoint_StoppedError
    {
        public iroh_endpoint_StoppedError_Tag tag;
        public iroh_endpoint_StoppedError_Union u;
    }

    public enum iroh_endpoint_WriteError_Tag : uint
    {
        /// <summary>
        /// The peer is no longer accepting data on this stream
        /// </summary>
        /// <remarks>
        /// <para>
        /// Carries an application-defined error code.
        /// </para>
        /// </remarks>
        Stopped,
        /// <summary>
        /// The connection was lost
        /// </summary>
        ConnectionLost,
        /// <summary>
        /// The stream has already been finished or reset
        /// </summary>
        ClosedStream,
        /// <summary>
        /// This was a 0-RTT stream and the server rejected it
        /// </summary>
        /// <remarks>
        /// <para>
        /// Can only occur on clients for 0-RTT streams, which can be opened using <c>Connecting::into_0rtt()</c>.
        /// </para>
        /// </remarks>
        ZeroRttRejected,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_WriteError_Stopped_Body
    {
        public iroh_endpoint_VarInt _0;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_WriteError_ConnectionLost_Body
    {
        public iroh_endpoint_ConnectionError _0;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_endpoint_WriteError_Union
    {
        [FieldOffset(0)] public iroh_endpoint_WriteError_Stopped_Body Stopped;
        [FieldOffset(0)] public iroh_endpoint_WriteError_ConnectionLost_Body ConnectionLost;
    }

    /// <summary>
    /// Errors that arise from writing to a stream
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_endpoint_WriteError
    {
        public iroh_endpoint_WriteError_Tag tag;
        public iroh_endpoint_WriteError_Union u;
    }

    public enum iroh_endpoint_QuicConnectError_Tag : uint
    {
        /// <summary>
        /// The endpoint can no longer create new connections
        /// </summary>
        /// <remarks>
        /// <para>
        /// Indicates that a necessary component of the endpoint has been dropped or otherwise disabled.
        /// </para>
        /// </remarks>
        EndpointStopping,
        /// <summary>
        /// The connection could not be created because not enough of the CID space is available
        /// </summary>
        /// <remarks>
        /// <para>
        /// Try using longer connection IDs
        /// </para>
        /// </remarks>
        CidsExhausted,
        /// <summary>
        /// The given server name was malformed
        /// </summary>
        InvalidServerName,
        /// <summary>
        /// The remote <c>SocketAddr</c> supplied was malformed
        /// </summary>
        /// <remarks>
        /// <para>
        /// Examples include attempting to connect to port 0, or using an inappropriate address family.
        /// </para>
        /// </remarks>
        InvalidRemoteAddress,
        /// <summary>
        /// No default client configuration was set up
        /// </summary>
        /// <remarks>
        /// <para>
        /// Use <c>Endpoint::connect_with</c> to specify a client configuration.
        /// </para>
        /// </remarks>
        NoDefaultClientConfig,
        /// <summary>
        /// The local endpoint does not support the QUIC version specified in the client configuration
        /// </summary>
        UnsupportedVersion,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_QuicConnectError_InvalidServerName_Body
    {
        public awiroh_String _0;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_QuicConnectError_InvalidRemoteAddress_Body
    {
        public std_net_SocketAddr _0;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_endpoint_QuicConnectError_Union
    {
        [FieldOffset(0)] public iroh_endpoint_QuicConnectError_InvalidServerName_Body InvalidServerName;
        [FieldOffset(0)] public iroh_endpoint_QuicConnectError_InvalidRemoteAddress_Body InvalidRemoteAddress;
    }

    /// <summary>
    /// Errors in the parameters being used to create a new connection
    /// </summary>
    /// <remarks>
    /// <para>
    /// These arise before any I/O has been performed.
    /// </para>
    /// </remarks>
    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_endpoint_QuicConnectError
    {
        public iroh_endpoint_QuicConnectError_Tag tag;
        public iroh_endpoint_QuicConnectError_Union u;
    }

    public enum iroh_tls_TlsConfigError_Tag : uint
    {
        CryptoProviderNoInitialCipherSuite,
        CryptoProviderIncompatible,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_tls_TlsConfigError_CryptoProviderNoInitialCipherSuite_Body
    {
        public awiroh_String source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_tls_TlsConfigError_CryptoProviderIncompatible_Body
    {
        public awiroh_String source;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_tls_TlsConfigError_Union
    {
        [FieldOffset(0)] public iroh_tls_TlsConfigError_CryptoProviderNoInitialCipherSuite_Body CryptoProviderNoInitialCipherSuite;
        [FieldOffset(0)] public iroh_tls_TlsConfigError_CryptoProviderIncompatible_Body CryptoProviderIncompatible;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_tls_TlsConfigError
    {
        public iroh_tls_TlsConfigError_Tag tag;
        public iroh_tls_TlsConfigError_Union u;
    }

    public enum iroh_address_lookup_pkarr_PkarrError_Tag : uint
    {
        PublicKey,
        Verify,
        InvalidRelayUrl,
        HttpSend,
        HttpRequest,
        HttpPayload,
        Encoding,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_address_lookup_pkarr_PkarrError_PublicKey_Body
    {
        public iroh_KeyParsingError source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_address_lookup_pkarr_PkarrError_Verify_Body
    {
        public awiroh_String source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_address_lookup_pkarr_PkarrError_InvalidRelayUrl_Body
    {
        public iroh_RelayUrl* url;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_address_lookup_pkarr_PkarrError_HttpSend_Body
    {
        public awiroh_String source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_address_lookup_pkarr_PkarrError_HttpRequest_Body
    {
        public ushort status;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_address_lookup_pkarr_PkarrError_HttpPayload_Body
    {
        public awiroh_String source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_address_lookup_pkarr_PkarrError_Encoding_Body
    {
        public awiroh_String source;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_address_lookup_pkarr_PkarrError_Union
    {
        [FieldOffset(0)] public iroh_address_lookup_pkarr_PkarrError_PublicKey_Body PublicKey;
        [FieldOffset(0)] public iroh_address_lookup_pkarr_PkarrError_Verify_Body Verify;
        [FieldOffset(0)] public iroh_address_lookup_pkarr_PkarrError_InvalidRelayUrl_Body InvalidRelayUrl;
        [FieldOffset(0)] public iroh_address_lookup_pkarr_PkarrError_HttpSend_Body HttpSend;
        [FieldOffset(0)] public iroh_address_lookup_pkarr_PkarrError_HttpRequest_Body HttpRequest;
        [FieldOffset(0)] public iroh_address_lookup_pkarr_PkarrError_HttpPayload_Body HttpPayload;
        [FieldOffset(0)] public iroh_address_lookup_pkarr_PkarrError_Encoding_Body Encoding;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_address_lookup_pkarr_PkarrError
    {
        public iroh_address_lookup_pkarr_PkarrError_Tag tag;
        public iroh_address_lookup_pkarr_PkarrError_Union u;
    }

    public enum iroh_address_lookup_ParseError_Tag : uint
    {
        UnexpectedFormat,
        AttrFromString,
        NumLabels,
        Utf8,
        NotAnIrohRecord,
        DecodingError,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_address_lookup_ParseError_UnexpectedFormat_Body
    {
        public awiroh_String s;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_address_lookup_ParseError_AttrFromString_Body
    {
        public awiroh_String key;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_address_lookup_ParseError_NumLabels_Body
    {
        public nuint num_labels;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_address_lookup_ParseError_Utf8_Body
    {
        public awiroh_String source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_address_lookup_ParseError_NotAnIrohRecord_Body
    {
        public awiroh_String label;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_address_lookup_ParseError_DecodingError_Body
    {
        public iroh_KeyParsingError source;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_address_lookup_ParseError_Union
    {
        [FieldOffset(0)] public iroh_address_lookup_ParseError_UnexpectedFormat_Body UnexpectedFormat;
        [FieldOffset(0)] public iroh_address_lookup_ParseError_AttrFromString_Body AttrFromString;
        [FieldOffset(0)] public iroh_address_lookup_ParseError_NumLabels_Body NumLabels;
        [FieldOffset(0)] public iroh_address_lookup_ParseError_Utf8_Body Utf8;
        [FieldOffset(0)] public iroh_address_lookup_ParseError_NotAnIrohRecord_Body NotAnIrohRecord;
        [FieldOffset(0)] public iroh_address_lookup_ParseError_DecodingError_Body DecodingError;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_address_lookup_ParseError
    {
        public iroh_address_lookup_ParseError_Tag tag;
        public iroh_address_lookup_ParseError_Union u;
    }

    public enum iroh_address_lookup_AddressLookupBuilderError_Tag : uint
    {
        User,
        EndpointClosed,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_address_lookup_AddressLookupBuilderError_User_Body
    {
        public awiroh_String provenance;
        public awiroh_String source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_address_lookup_AddressLookupBuilderError_EndpointClosed_Body
    {
        public iroh_endpoint_EndpointError source;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_address_lookup_AddressLookupBuilderError_Union
    {
        [FieldOffset(0)] public iroh_address_lookup_AddressLookupBuilderError_User_Body User;
        [FieldOffset(0)] public iroh_address_lookup_AddressLookupBuilderError_EndpointClosed_Body EndpointClosed;
    }

    /// <summary>
    /// <c>AddressLookupBuilder</c> errors
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_address_lookup_AddressLookupBuilderError
    {
        public iroh_address_lookup_AddressLookupBuilderError_Tag tag;
        public iroh_address_lookup_AddressLookupBuilderError_Union u;
    }

    public enum iroh_address_lookup_AddressLookupFailed_Tag : uint
    {
        NoServiceConfigured,
        NoResults,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_address_lookup_AddressLookupFailed_NoResults_Body
    {
        public awiroh_Vec_iroh_address_lookup_Error_ptr errors;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_address_lookup_AddressLookupFailed_Union
    {
        [FieldOffset(0)] public iroh_address_lookup_AddressLookupFailed_NoResults_Body NoResults;
    }

    /// <summary>
    /// <c>AddressLookup</c> errors
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_address_lookup_AddressLookupFailed
    {
        public iroh_address_lookup_AddressLookupFailed_Tag tag;
        public iroh_address_lookup_AddressLookupFailed_Union u;
    }

    public enum iroh_endpoint_BindError_Tag : uint
    {
        Sockets,
        CreateQuicEndpoint,
        CreateNetmonMonitor,
        InvalidTransportConfig,
        InvalidCaRootConfig,
        AddressLookup,
        InvalidCryptoProvider,
        TlsConfigError,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_BindError_Sockets_Body
    {
        public awiroh_String source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_BindError_CreateQuicEndpoint_Body
    {
        public awiroh_String source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_BindError_CreateNetmonMonitor_Body
    {
        public awiroh_String source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_BindError_InvalidCaRootConfig_Body
    {
        public awiroh_String source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_BindError_AddressLookup_Body
    {
        public iroh_address_lookup_AddressLookupBuilderError source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_BindError_TlsConfigError_Body
    {
        public iroh_tls_TlsConfigError source;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_endpoint_BindError_Union
    {
        [FieldOffset(0)] public iroh_endpoint_BindError_Sockets_Body Sockets;
        [FieldOffset(0)] public iroh_endpoint_BindError_CreateQuicEndpoint_Body CreateQuicEndpoint;
        [FieldOffset(0)] public iroh_endpoint_BindError_CreateNetmonMonitor_Body CreateNetmonMonitor;
        [FieldOffset(0)] public iroh_endpoint_BindError_InvalidCaRootConfig_Body InvalidCaRootConfig;
        [FieldOffset(0)] public iroh_endpoint_BindError_AddressLookup_Body AddressLookup;
        [FieldOffset(0)] public iroh_endpoint_BindError_TlsConfigError_Body TlsConfigError;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_endpoint_BindError
    {
        public iroh_endpoint_BindError_Tag tag;
        public iroh_endpoint_BindError_Union u;
    }

    public enum iroh_endpoint_InvalidSocketAddr_Tag : uint
    {
        AddrParse,
        InvalidPrefixLength,
        Infallible,
        DuplicateDefaultAddr,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_InvalidSocketAddr_AddrParse_Body
    {
        public awiroh_String source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_InvalidSocketAddr_Infallible_Body
    {
        public awiroh_String source;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_endpoint_InvalidSocketAddr_Union
    {
        [FieldOffset(0)] public iroh_endpoint_InvalidSocketAddr_AddrParse_Body AddrParse;
        [FieldOffset(0)] public iroh_endpoint_InvalidSocketAddr_Infallible_Body Infallible;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_endpoint_InvalidSocketAddr
    {
        public iroh_endpoint_InvalidSocketAddr_Tag tag;
        public iroh_endpoint_InvalidSocketAddr_Union u;
    }

    public enum iroh_endpoint_AlpnError_Tag : uint
    {
        ConnectionError,
        Unavailable,
        UnknownHandshake,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_AlpnError_ConnectionError_Body
    {
        public iroh_endpoint_ConnectionError source;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_endpoint_AlpnError_Union
    {
        [FieldOffset(0)] public iroh_endpoint_AlpnError_ConnectionError_Body ConnectionError;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_endpoint_AlpnError
    {
        public iroh_endpoint_AlpnError_Tag tag;
        public iroh_endpoint_AlpnError_Union u;
    }

    public enum iroh_endpoint_AuthenticationError_Tag : uint
    {
        RemoteId,
        NoAlpn,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_AuthenticationError_RemoteId_Body
    {
        public iroh_endpoint_RemoteEndpointIdError* source;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_endpoint_AuthenticationError_Union
    {
        [FieldOffset(0)] public iroh_endpoint_AuthenticationError_RemoteId_Body RemoteId;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_endpoint_AuthenticationError
    {
        public iroh_endpoint_AuthenticationError_Tag tag;
        public iroh_endpoint_AuthenticationError_Union u;
    }

    public enum iroh_endpoint_ConnectingError_Tag : uint
    {
        ConnectionError,
        HandshakeFailure,
        InternalConsistencyError,
        LocallyRejected,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_ConnectingError_ConnectionError_Body
    {
        public iroh_endpoint_ConnectionError source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_ConnectingError_HandshakeFailure_Body
    {
        public iroh_endpoint_AuthenticationError source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_ConnectingError_InternalConsistencyError_Body
    {
        /// <summary>
        /// Private source type, cannot be created publicly.
        /// </summary>
        public awiroh_String source;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_endpoint_ConnectingError_Union
    {
        [FieldOffset(0)] public iroh_endpoint_ConnectingError_ConnectionError_Body ConnectionError;
        [FieldOffset(0)] public iroh_endpoint_ConnectingError_HandshakeFailure_Body HandshakeFailure;
        [FieldOffset(0)] public iroh_endpoint_ConnectingError_InternalConsistencyError_Body InternalConsistencyError;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_endpoint_ConnectingError
    {
        public iroh_endpoint_ConnectingError_Tag tag;
        public iroh_endpoint_ConnectingError_Union u;
    }

    public enum iroh_endpoint_ConnectWithOptsError_Tag : uint
    {
        SelfConnect,
        NoAddress,
        Noq,
        InternalConsistencyError,
        LocallyRejected,
        EndpointClosed,
        InvalidAlpn,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_ConnectWithOptsError_NoAddress_Body
    {
        public iroh_address_lookup_AddressLookupFailed source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_ConnectWithOptsError_Noq_Body
    {
        public iroh_endpoint_QuicConnectError source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_ConnectWithOptsError_InternalConsistencyError_Body
    {
        /// <summary>
        /// Private source type, cannot be created publicly.
        /// </summary>
        public awiroh_String source;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_endpoint_ConnectWithOptsError_Union
    {
        [FieldOffset(0)] public iroh_endpoint_ConnectWithOptsError_NoAddress_Body NoAddress;
        [FieldOffset(0)] public iroh_endpoint_ConnectWithOptsError_Noq_Body Noq;
        [FieldOffset(0)] public iroh_endpoint_ConnectWithOptsError_InternalConsistencyError_Body InternalConsistencyError;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_endpoint_ConnectWithOptsError
    {
        public iroh_endpoint_ConnectWithOptsError_Tag tag;
        public iroh_endpoint_ConnectWithOptsError_Union u;
    }

    public enum iroh_endpoint_ConnectError_Tag : uint
    {
        Connect,
        Connecting,
        Connection,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_ConnectError_Connect_Body
    {
        public iroh_endpoint_ConnectWithOptsError source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_ConnectError_Connecting_Body
    {
        public iroh_endpoint_ConnectingError source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_endpoint_ConnectError_Connection_Body
    {
        public iroh_endpoint_ConnectionError source;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_endpoint_ConnectError_Union
    {
        [FieldOffset(0)] public iroh_endpoint_ConnectError_Connect_Body Connect;
        [FieldOffset(0)] public iroh_endpoint_ConnectError_Connecting_Body Connecting;
        [FieldOffset(0)] public iroh_endpoint_ConnectError_Connection_Body Connection;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_endpoint_ConnectError
    {
        public iroh_endpoint_ConnectError_Tag tag;
        public iroh_endpoint_ConnectError_Union u;
    }

    public enum iroh_endpoint_EndpointError_Tag : uint
    {
        Closed,
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_endpoint_EndpointError_Union
    {
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_endpoint_EndpointError
    {
        public iroh_endpoint_EndpointError_Tag tag;
    }

    public enum iroh_protocol_AcceptError_Tag : uint
    {
        Connecting,
        Connection,
        MissingRemoteEndpointId,
        NotAllowed,
        User,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_protocol_AcceptError_Connecting_Body
    {
        public iroh_endpoint_ConnectingError source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_protocol_AcceptError_Connection_Body
    {
        public iroh_endpoint_ConnectionError source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_protocol_AcceptError_MissingRemoteEndpointId_Body
    {
        public iroh_endpoint_RemoteEndpointIdError* source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_protocol_AcceptError_User_Body
    {
        public awiroh_String source;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_protocol_AcceptError_Union
    {
        [FieldOffset(0)] public iroh_protocol_AcceptError_Connecting_Body Connecting;
        [FieldOffset(0)] public iroh_protocol_AcceptError_Connection_Body Connection;
        [FieldOffset(0)] public iroh_protocol_AcceptError_MissingRemoteEndpointId_Body MissingRemoteEndpointId;
        [FieldOffset(0)] public iroh_protocol_AcceptError_User_Body User;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_protocol_AcceptError
    {
        public iroh_protocol_AcceptError_Tag tag;
        public iroh_protocol_AcceptError_Union u;
    }

    public enum iroh_KeyParsingError_Tag : uint
    {
        /// <summary>
        /// The input string could not be decoded as hex.
        /// </summary>
        FailedToDecodeHex,
        /// <summary>
        /// The input string could not be decoded as base32.
        /// </summary>
        FailedToDecodeBase32,
        /// <summary>
        /// The input has invalid length.
        /// </summary>
        InvalidLength,
        /// <summary>
        /// The decoded data is not a valid Ed25519 public key.
        /// </summary>
        InvalidKeyData,
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_KeyParsingError_Union
    {
    }

    /// <summary>
    /// Error returned when parsing a <see cref="AWIroh.PublicKey"/> or a <see cref="AWIroh.SecretKey"/>.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_KeyParsingError
    {
        public iroh_KeyParsingError_Tag tag;
    }

    public enum iroh_dns_DnsError_Tag : uint
    {
        Timeout,
        NoResponse,
        ResolveBoth,
        MissingHost,
        /// <summary>
        /// A resolution failure not covered by another variant.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Downcast the source (see the type-level docs) to recover the specific cause.
        /// </para>
        /// </remarks>
        Resolve,
        InvalidResponse,
        /// <summary>
        /// The domain name does not exist (NXDOMAIN).
        /// </summary>
        /// <remarks>
        /// <para>
        /// A nameserver authoritatively reported that the name does not exist, as opposed to a transient transport or timeout failure, so retrying will not make the lookup succeed.
        /// </para>
        /// </remarks>
        NxDomain,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_dns_DnsError_ResolveBoth_Body
    {
        public iroh_dns_DnsError* ipv4;
        public iroh_dns_DnsError* ipv6;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_dns_DnsError_Resolve_Body
    {
        public awiroh_String source;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_dns_DnsError_Union
    {
        [FieldOffset(0)] public iroh_dns_DnsError_ResolveBoth_Body ResolveBoth;
        [FieldOffset(0)] public iroh_dns_DnsError_Resolve_Body Resolve;
    }

    /// <summary>
    /// Potential errors related to DNS operations.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Distinct, matchable causes have their own variant, such as <c>NxDomain</c> (a nameserver reported the name does not exist, unlike a transient transport or timeout failure). Any other cause is reported as <c>Resolve</c>, whose <c>AnyError</c> source carries the underlying error.
    /// </para>
    /// <para>
    /// The resolver backing this crate is an implementation detail and its error types are not part of the public API. If you depend on <c>n0-dns-resolver</c> directly and need the exact reason, downcast a <c>Resolve</c> source:
    /// </para>
    /// <code>
    /// if let DnsError::Resolve { source, .. } = &amp;err {
    ///     if let Some(inner) = source.downcast_ref::&lt;n0_dns_resolver::Error&gt;() {
    ///         // match on `inner` for the specific failure
    ///     }
    /// }
    /// </code>
    /// </remarks>
    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_dns_DnsError
    {
        public iroh_dns_DnsError_Tag tag;
        public iroh_dns_DnsError_Union u;
    }

    public enum iroh_dns_LookupError_Tag : uint
    {
        ParseError,
        LookupFailed,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_dns_LookupError_ParseError_Body
    {
        public iroh_address_lookup_ParseError source;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct iroh_dns_LookupError_LookupFailed_Body
    {
        public iroh_dns_DnsError source;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct iroh_dns_LookupError_Union
    {
        [FieldOffset(0)] public iroh_dns_LookupError_ParseError_Body ParseError;
        [FieldOffset(0)] public iroh_dns_LookupError_LookupFailed_Body LookupFailed;
    }

    /// <summary>
    /// Potential errors related to DNS endpoint address lookups.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct iroh_dns_LookupError
    {
        public iroh_dns_LookupError_Tag tag;
        public iroh_dns_LookupError_Union u;
    }

    /// <summary>
    /// A congestion controller implemented in Rust, such as one built by a &lt;see cref="ControllerFactory"/&gt;.
    /// </summary>
    public struct iroh_endpoint_DynController { }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Vec_iroh_TransportAddr
    {
        public iroh_TransportAddr* ptr;
        public nuint len;
        public nuint cap;
    }

    internal static global::AWIroh.TransportAddr[] Take_awiroh_Vec_iroh_TransportAddr(ref awiroh_Vec_iroh_TransportAddr v)
    {
        var r = new global::AWIroh.TransportAddr[(int)v.len];
        for (int i = 0; i < r.Length; i++)
            r[i] = global::AWIroh.TransportAddr.Take(ref v.ptr[i]);
        return r;
    }

    internal static awiroh_Vec_iroh_TransportAddr ToSys_awiroh_Vec_iroh_TransportAddr(global::AWIroh.TransportAddr[] w, Arena a)
    {
        var p = (iroh_TransportAddr*)a.Alloc((nuint)(sizeof(iroh_TransportAddr) * w.Length));
        for (int i = 0; i < w.Length; i++)
            p[i] = w[i].ToSys(a);
        return new awiroh_Vec_iroh_TransportAddr { ptr = p, len = (nuint)w.Length, cap = 0 };
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Option_iroh_RelayQuicConfig
    {
        public bool is_some;
        public iroh_RelayQuicConfig value;
    }

    internal static global::AWIroh.RelayQuicConfig? Take_awiroh_Option_iroh_RelayQuicConfig(ref awiroh_Option_iroh_RelayQuicConfig o)
    {
        return o.is_some ? new global::AWIroh.RelayQuicConfig(o.value) : null;
    }

    internal static awiroh_Option_iroh_RelayQuicConfig ToSys_awiroh_Option_iroh_RelayQuicConfig(global::AWIroh.RelayQuicConfig? w, Arena a)
    {
        return w is { } v ? new awiroh_Option_iroh_RelayQuicConfig { is_some = true, value = v.inner } : default;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Option_awiroh_String
    {
        public bool is_some;
        public awiroh_String value;
    }

    internal static string? Take_awiroh_Option_awiroh_String(ref awiroh_Option_awiroh_String o)
    {
        return o.is_some ? IrohSys.ToManagedString(o.value) : null;
    }

    internal static awiroh_Option_awiroh_String ToSys_awiroh_Option_awiroh_String(string? w, Arena a)
    {
        return w is { } v ? new awiroh_Option_awiroh_String { is_some = true, value = a.String(v) } : default;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Vec_byte
    {
        public byte* ptr;
        public nuint len;
        public nuint cap;
    }

    internal static byte[] Take_awiroh_Vec_byte(ref awiroh_Vec_byte v)
    {
        return new ReadOnlySpan<byte>(v.ptr, (int)v.len).ToArray();
    }

    internal static awiroh_Vec_byte ToSys_awiroh_Vec_byte(byte[] w, Arena a)
    {
        byte* p = (byte*)a.Alloc((nuint)w.Length);
        w.CopyTo(new Span<byte>(p, w.Length));
        return new awiroh_Vec_byte { ptr = p, len = (nuint)w.Length, cap = 0 };
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Option_ulong
    {
        public bool is_some;
        public ulong value;
    }

    internal static ulong? Take_awiroh_Option_ulong(ref awiroh_Option_ulong o)
    {
        return o.is_some ? o.value : null;
    }

    internal static awiroh_Option_ulong ToSys_awiroh_Option_ulong(ulong? w, Arena a)
    {
        return w is { } v ? new awiroh_Option_ulong { is_some = true, value = v } : default;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Tuple2_iroh_endpoint_PathId_iroh_endpoint_PathStats
    {
        public iroh_endpoint_PathId _0;
        public iroh_endpoint_PathStats _1;
    }

    internal static (global::AWIroh.Endpoint.PathId, global::AWIroh.Endpoint.PathStats) Take_awiroh_Tuple2_iroh_endpoint_PathId_iroh_endpoint_PathStats(ref awiroh_Tuple2_iroh_endpoint_PathId_iroh_endpoint_PathStats t)
    {
        return (new global::AWIroh.Endpoint.PathId(t._0), new global::AWIroh.Endpoint.PathStats(t._1));
    }

    internal static awiroh_Tuple2_iroh_endpoint_PathId_iroh_endpoint_PathStats ToSys_awiroh_Tuple2_iroh_endpoint_PathId_iroh_endpoint_PathStats((global::AWIroh.Endpoint.PathId, global::AWIroh.Endpoint.PathStats) w, Arena a)
    {
        return new awiroh_Tuple2_iroh_endpoint_PathId_iroh_endpoint_PathStats { _0 = w.Item1.inner, _1 = w.Item2.inner };
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Vec_awiroh_Tuple2_iroh_endpoint_PathId_iroh_endpoint_PathStats
    {
        public awiroh_Tuple2_iroh_endpoint_PathId_iroh_endpoint_PathStats* ptr;
        public nuint len;
        public nuint cap;
    }

    internal static (global::AWIroh.Endpoint.PathId, global::AWIroh.Endpoint.PathStats)[] Take_awiroh_Vec_awiroh_Tuple2_iroh_endpoint_PathId_iroh_endpoint_PathStats(ref awiroh_Vec_awiroh_Tuple2_iroh_endpoint_PathId_iroh_endpoint_PathStats v)
    {
        var r = new (global::AWIroh.Endpoint.PathId, global::AWIroh.Endpoint.PathStats)[(int)v.len];
        for (int i = 0; i < r.Length; i++)
            r[i] = IrohSys.Take_awiroh_Tuple2_iroh_endpoint_PathId_iroh_endpoint_PathStats(ref v.ptr[i]);
        return r;
    }

    internal static awiroh_Vec_awiroh_Tuple2_iroh_endpoint_PathId_iroh_endpoint_PathStats ToSys_awiroh_Vec_awiroh_Tuple2_iroh_endpoint_PathId_iroh_endpoint_PathStats((global::AWIroh.Endpoint.PathId, global::AWIroh.Endpoint.PathStats)[] w, Arena a)
    {
        var p = (awiroh_Tuple2_iroh_endpoint_PathId_iroh_endpoint_PathStats*)a.Alloc((nuint)(sizeof(awiroh_Tuple2_iroh_endpoint_PathId_iroh_endpoint_PathStats) * w.Length));
        for (int i = 0; i < w.Length; i++)
            p[i] = IrohSys.ToSys_awiroh_Tuple2_iroh_endpoint_PathId_iroh_endpoint_PathStats(w[i], a);
        return new awiroh_Vec_awiroh_Tuple2_iroh_endpoint_PathId_iroh_endpoint_PathStats { ptr = p, len = (nuint)w.Length, cap = 0 };
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Option_bool
    {
        public bool is_some;
        public bool value;
    }

    internal static bool? Take_awiroh_Option_bool(ref awiroh_Option_bool o)
    {
        return o.is_some ? o.value : null;
    }

    internal static awiroh_Option_bool ToSys_awiroh_Option_bool(bool? w, Arena a)
    {
        return w is { } v ? new awiroh_Option_bool { is_some = true, value = v } : default;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Option_std_net_SocketAddrV4
    {
        public bool is_some;
        public std_net_SocketAddrV4 value;
    }

    internal static global::System.Net.IPEndPoint? Take_awiroh_Option_std_net_SocketAddrV4(ref awiroh_Option_std_net_SocketAddrV4 o)
    {
        return o.is_some ? IrohSys.ToIPEndPoint(o.value) : null;
    }

    internal static awiroh_Option_std_net_SocketAddrV4 ToSys_awiroh_Option_std_net_SocketAddrV4(global::System.Net.IPEndPoint? w, Arena a)
    {
        return w is { } v ? new awiroh_Option_std_net_SocketAddrV4 { is_some = true, value = IrohSys.FromIPEndPointV4(v) } : default;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Option_std_net_SocketAddrV6
    {
        public bool is_some;
        public std_net_SocketAddrV6 value;
    }

    internal static global::System.Net.IPEndPoint? Take_awiroh_Option_std_net_SocketAddrV6(ref awiroh_Option_std_net_SocketAddrV6 o)
    {
        return o.is_some ? IrohSys.ToIPEndPoint(o.value) : null;
    }

    internal static awiroh_Option_std_net_SocketAddrV6 ToSys_awiroh_Option_std_net_SocketAddrV6(global::System.Net.IPEndPoint? w, Arena a)
    {
        return w is { } v ? new awiroh_Option_std_net_SocketAddrV6 { is_some = true, value = IrohSys.FromIPEndPointV6(v) } : default;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Option_iroh_unstable_net_report_NetReport
    {
        public bool is_some;
        public iroh_unstable_net_report_NetReport value;
    }

    internal static global::AWIroh.UnstableNetReport.NetReport? Take_awiroh_Option_iroh_unstable_net_report_NetReport(ref awiroh_Option_iroh_unstable_net_report_NetReport o)
    {
        return o.is_some ? global::AWIroh.UnstableNetReport.NetReport.Take(ref o.value) : null;
    }

    internal static awiroh_Option_iroh_unstable_net_report_NetReport ToSys_awiroh_Option_iroh_unstable_net_report_NetReport(global::AWIroh.UnstableNetReport.NetReport? w, Arena a)
    {
        return w is { } v ? new awiroh_Option_iroh_unstable_net_report_NetReport { is_some = true, value = v.ToSys(a) } : default;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Vec_std_net_SocketAddr
    {
        public std_net_SocketAddr* ptr;
        public nuint len;
        public nuint cap;
    }

    internal static global::System.Net.IPEndPoint[] Take_awiroh_Vec_std_net_SocketAddr(ref awiroh_Vec_std_net_SocketAddr v)
    {
        var r = new global::System.Net.IPEndPoint[(int)v.len];
        for (int i = 0; i < r.Length; i++)
            r[i] = IrohSys.ToIPEndPoint(v.ptr[i]);
        return r;
    }

    internal static awiroh_Vec_std_net_SocketAddr ToSys_awiroh_Vec_std_net_SocketAddr(global::System.Net.IPEndPoint[] w, Arena a)
    {
        var p = (std_net_SocketAddr*)a.Alloc((nuint)(sizeof(std_net_SocketAddr) * w.Length));
        for (int i = 0; i < w.Length; i++)
            p[i] = IrohSys.FromIPEndPoint(w[i]);
        return new awiroh_Vec_std_net_SocketAddr { ptr = p, len = (nuint)w.Length, cap = 0 };
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Option_std_net_IpAddr
    {
        public bool is_some;
        public std_net_IpAddr value;
    }

    internal static global::System.Net.IPAddress? Take_awiroh_Option_std_net_IpAddr(ref awiroh_Option_std_net_IpAddr o)
    {
        return o.is_some ? IrohSys.ToIPAddress(o.value) : null;
    }

    internal static awiroh_Option_std_net_IpAddr ToSys_awiroh_Option_std_net_IpAddr(global::System.Net.IPAddress? w, Arena a)
    {
        return w is { } v ? new awiroh_Option_std_net_IpAddr { is_some = true, value = IrohSys.FromIPAddress(v) } : default;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Vec_iroh_address_lookup_Error_ptr
    {
        public iroh_address_lookup_Error** ptr;
        public nuint len;
        public nuint cap;
    }

    internal static global::AWIroh.AddressLookup.Error[] Take_awiroh_Vec_iroh_address_lookup_Error_ptr(ref awiroh_Vec_iroh_address_lookup_Error_ptr v)
    {
        var r = new global::AWIroh.AddressLookup.Error[(int)v.len];
        for (int i = 0; i < r.Length; i++)
            r[i] = global::AWIroh.AddressLookup.Error.Take(ref v.ptr[i]);
        return r;
    }

    internal static awiroh_Vec_iroh_address_lookup_Error_ptr ToSys_awiroh_Vec_iroh_address_lookup_Error_ptr(global::AWIroh.AddressLookup.Error[] w, Arena a)
    {
        var p = (iroh_address_lookup_Error**)a.Alloc((nuint)(sizeof(iroh_address_lookup_Error*) * w.Length));
        for (int i = 0; i < w.Length; i++)
            p[i] = a.Keep(w[i]).Ptr;
        return new awiroh_Vec_iroh_address_lookup_Error_ptr { ptr = p, len = (nuint)w.Length, cap = 0 };
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Vec_std_net_IpAddr
    {
        public std_net_IpAddr* ptr;
        public nuint len;
        public nuint cap;
    }

    internal static global::System.Net.IPAddress[] Take_awiroh_Vec_std_net_IpAddr(ref awiroh_Vec_std_net_IpAddr v)
    {
        var r = new global::System.Net.IPAddress[(int)v.len];
        for (int i = 0; i < r.Length; i++)
            r[i] = IrohSys.ToIPAddress(v.ptr[i]);
        return r;
    }

    internal static awiroh_Vec_std_net_IpAddr ToSys_awiroh_Vec_std_net_IpAddr(global::System.Net.IPAddress[] w, Arena a)
    {
        var p = (std_net_IpAddr*)a.Alloc((nuint)(sizeof(std_net_IpAddr) * w.Length));
        for (int i = 0; i < w.Length; i++)
            p[i] = IrohSys.FromIPAddress(w[i]);
        return new awiroh_Vec_std_net_IpAddr { ptr = p, len = (nuint)w.Length, cap = 0 };
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Vec_iroh_dns_TxtRecordData_ptr
    {
        public iroh_dns_TxtRecordData** ptr;
        public nuint len;
        public nuint cap;
    }

    internal static global::AWIroh.Dns.TxtRecordData[] Take_awiroh_Vec_iroh_dns_TxtRecordData_ptr(ref awiroh_Vec_iroh_dns_TxtRecordData_ptr v)
    {
        var r = new global::AWIroh.Dns.TxtRecordData[(int)v.len];
        for (int i = 0; i < r.Length; i++)
            r[i] = global::AWIroh.Dns.TxtRecordData.Take(ref v.ptr[i]);
        return r;
    }

    internal static awiroh_Vec_iroh_dns_TxtRecordData_ptr ToSys_awiroh_Vec_iroh_dns_TxtRecordData_ptr(global::AWIroh.Dns.TxtRecordData[] w, Arena a)
    {
        var p = (iroh_dns_TxtRecordData**)a.Alloc((nuint)(sizeof(iroh_dns_TxtRecordData*) * w.Length));
        for (int i = 0; i < w.Length; i++)
            p[i] = a.Keep(w[i]).Ptr;
        return new awiroh_Vec_iroh_dns_TxtRecordData_ptr { ptr = p, len = (nuint)w.Length, cap = 0 };
    }

    public enum awiroh_Result_iroh_endpoint_Connection_ptr_iroh_protocol_AcceptError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_endpoint_Connection_ptr_iroh_protocol_AcceptError_Union
    {
        [FieldOffset(0)] public iroh_endpoint_Connection* Ok;
        [FieldOffset(0)] public iroh_protocol_AcceptError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_endpoint_Connection_ptr_iroh_protocol_AcceptError
    {
        public awiroh_Result_iroh_endpoint_Connection_ptr_iroh_protocol_AcceptError_Tag tag;
        public awiroh_Result_iroh_endpoint_Connection_ptr_iroh_protocol_AcceptError_Union u;
    }

    internal static global::AWIroh.Endpoint.Connection Take_awiroh_Result_iroh_endpoint_Connection_ptr_iroh_protocol_AcceptError(ref awiroh_Result_iroh_endpoint_Connection_ptr_iroh_protocol_AcceptError r)
    {
        if (r.tag == awiroh_Result_iroh_endpoint_Connection_ptr_iroh_protocol_AcceptError_Tag.Err)
        {
            var e = global::AWIroh.Protocol.AcceptError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return global::AWIroh.Endpoint.Connection.Take(ref r.u.Ok);
    }

    public enum awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_Union
    {
        [FieldOffset(0)] public iroh_address_lookup_Item* Ok;
        [FieldOffset(0)] public iroh_address_lookup_Error* Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr
    {
        public awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_Tag tag;
        public awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_Union u;
    }

    internal static global::AWIroh.AddressLookup.Item Take_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr(ref awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr r)
    {
        if (r.tag == awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_Tag.Err)
        {
            var e = global::AWIroh.AddressLookup.Error.Take(ref r.u.Err);
            throw new global::AWIroh.IrohException<global::AWIroh.AddressLookup.Error>(e, e.ToString()!);
        }
        return global::AWIroh.AddressLookup.Item.Take(ref r.u.Ok);
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Option_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr
    {
        public bool is_some;
        public awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr value;
    }

    internal static global::AWIroh.AddressLookup.Item? Take_awiroh_Option_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr(ref awiroh_Option_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr o)
    {
        return o.is_some ? IrohSys.Take_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr(ref o.value) : null;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Vec_iroh_endpoint_info_EndpointInfo
    {
        public iroh_endpoint_info_EndpointInfo* ptr;
        public nuint len;
        public nuint cap;
    }

    internal static global::AWIroh.EndpointInfo.EndpointInfo[] Take_awiroh_Vec_iroh_endpoint_info_EndpointInfo(ref awiroh_Vec_iroh_endpoint_info_EndpointInfo v)
    {
        var r = new global::AWIroh.EndpointInfo.EndpointInfo[(int)v.len];
        for (int i = 0; i < r.Length; i++)
            r[i] = global::AWIroh.EndpointInfo.EndpointInfo.Take(ref v.ptr[i]);
        return r;
    }

    internal static awiroh_Vec_iroh_endpoint_info_EndpointInfo ToSys_awiroh_Vec_iroh_endpoint_info_EndpointInfo(global::AWIroh.EndpointInfo.EndpointInfo[] w, Arena a)
    {
        var p = (iroh_endpoint_info_EndpointInfo*)a.Alloc((nuint)(sizeof(iroh_endpoint_info_EndpointInfo) * w.Length));
        for (int i = 0; i < w.Length; i++)
            p[i] = w[i].ToSys(a);
        return new awiroh_Vec_iroh_endpoint_info_EndpointInfo { ptr = p, len = (nuint)w.Length, cap = 0 };
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Option_iroh_endpoint_info_EndpointInfo
    {
        public bool is_some;
        public iroh_endpoint_info_EndpointInfo value;
    }

    internal static global::AWIroh.EndpointInfo.EndpointInfo? Take_awiroh_Option_iroh_endpoint_info_EndpointInfo(ref awiroh_Option_iroh_endpoint_info_EndpointInfo o)
    {
        return o.is_some ? global::AWIroh.EndpointInfo.EndpointInfo.Take(ref o.value) : null;
    }

    internal static awiroh_Option_iroh_endpoint_info_EndpointInfo ToSys_awiroh_Option_iroh_endpoint_info_EndpointInfo(global::AWIroh.EndpointInfo.EndpointInfo? w, Arena a)
    {
        return w is { } v ? new awiroh_Option_iroh_endpoint_info_EndpointInfo { is_some = true, value = v.ToSys(a) } : default;
    }

    public enum awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed_Union
    {
        [FieldOffset(0)] public awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr Ok;
        [FieldOffset(0)] public iroh_address_lookup_AddressLookupFailed Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed
    {
        public awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed_Tag tag;
        public awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed_Union u;
    }

    internal static global::AWIroh.AddressLookup.Item Take_awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed(ref awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed r)
    {
        if (r.tag == awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed_Tag.Err)
        {
            var e = global::AWIroh.AddressLookup.AddressLookupFailed.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return IrohSys.Take_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr(ref r.u.Ok);
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Option_awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed
    {
        public bool is_some;
        public awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed value;
    }

    internal static global::AWIroh.AddressLookup.Item? Take_awiroh_Option_awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed(ref awiroh_Option_awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed o)
    {
        return o.is_some ? IrohSys.Take_awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed(ref o.value) : null;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Vec_iroh_RelayUrl_ptr
    {
        public iroh_RelayUrl** ptr;
        public nuint len;
        public nuint cap;
    }

    internal static global::AWIroh.RelayUrl[] Take_awiroh_Vec_iroh_RelayUrl_ptr(ref awiroh_Vec_iroh_RelayUrl_ptr v)
    {
        var r = new global::AWIroh.RelayUrl[(int)v.len];
        for (int i = 0; i < r.Length; i++)
            r[i] = global::AWIroh.RelayUrl.Take(ref v.ptr[i]);
        return r;
    }

    internal static awiroh_Vec_iroh_RelayUrl_ptr ToSys_awiroh_Vec_iroh_RelayUrl_ptr(global::AWIroh.RelayUrl[] w, Arena a)
    {
        var p = (iroh_RelayUrl**)a.Alloc((nuint)(sizeof(iroh_RelayUrl*) * w.Length));
        for (int i = 0; i < w.Length; i++)
            p[i] = a.Keep(w[i]).Ptr;
        return new awiroh_Vec_iroh_RelayUrl_ptr { ptr = p, len = (nuint)w.Length, cap = 0 };
    }

    public enum awiroh_Result_iroh_endpoint_info_UserData_ptr_iroh_endpoint_info_MaxLengthExceededError_ptr_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_endpoint_info_UserData_ptr_iroh_endpoint_info_MaxLengthExceededError_ptr_Union
    {
        [FieldOffset(0)] public iroh_endpoint_info_UserData* Ok;
        [FieldOffset(0)] public iroh_endpoint_info_MaxLengthExceededError* Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_endpoint_info_UserData_ptr_iroh_endpoint_info_MaxLengthExceededError_ptr
    {
        public awiroh_Result_iroh_endpoint_info_UserData_ptr_iroh_endpoint_info_MaxLengthExceededError_ptr_Tag tag;
        public awiroh_Result_iroh_endpoint_info_UserData_ptr_iroh_endpoint_info_MaxLengthExceededError_ptr_Union u;
    }

    internal static global::AWIroh.EndpointInfo.UserData Take_awiroh_Result_iroh_endpoint_info_UserData_ptr_iroh_endpoint_info_MaxLengthExceededError_ptr(ref awiroh_Result_iroh_endpoint_info_UserData_ptr_iroh_endpoint_info_MaxLengthExceededError_ptr r)
    {
        if (r.tag == awiroh_Result_iroh_endpoint_info_UserData_ptr_iroh_endpoint_info_MaxLengthExceededError_ptr_Tag.Err)
        {
            var e = global::AWIroh.EndpointInfo.MaxLengthExceededError.Take(ref r.u.Err);
            throw new global::AWIroh.IrohException<global::AWIroh.EndpointInfo.MaxLengthExceededError>(e, e.ToString()!);
        }
        return global::AWIroh.EndpointInfo.UserData.Take(ref r.u.Ok);
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Option_iroh_endpoint_PathEvent
    {
        public bool is_some;
        public iroh_endpoint_PathEvent value;
    }

    internal static global::AWIroh.Endpoint.PathEvent? Take_awiroh_Option_iroh_endpoint_PathEvent(ref awiroh_Option_iroh_endpoint_PathEvent o)
    {
        return o.is_some ? global::AWIroh.Endpoint.PathEvent.Take(ref o.value) : null;
    }

    internal static awiroh_Option_iroh_endpoint_PathEvent ToSys_awiroh_Option_iroh_endpoint_PathEvent(global::AWIroh.Endpoint.PathEvent? w, Arena a)
    {
        return w is { } v ? new awiroh_Option_iroh_endpoint_PathEvent { is_some = true, value = v.ToSys(a) } : default;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Vec_iroh_endpoint_TransportAddrInfo_ptr
    {
        public iroh_endpoint_TransportAddrInfo** ptr;
        public nuint len;
        public nuint cap;
    }

    internal static global::AWIroh.Endpoint.TransportAddrInfo[] Take_awiroh_Vec_iroh_endpoint_TransportAddrInfo_ptr(ref awiroh_Vec_iroh_endpoint_TransportAddrInfo_ptr v)
    {
        var r = new global::AWIroh.Endpoint.TransportAddrInfo[(int)v.len];
        for (int i = 0; i < r.Length; i++)
            r[i] = global::AWIroh.Endpoint.TransportAddrInfo.Take(ref v.ptr[i]);
        return r;
    }

    internal static awiroh_Vec_iroh_endpoint_TransportAddrInfo_ptr ToSys_awiroh_Vec_iroh_endpoint_TransportAddrInfo_ptr(global::AWIroh.Endpoint.TransportAddrInfo[] w, Arena a)
    {
        var p = (iroh_endpoint_TransportAddrInfo**)a.Alloc((nuint)(sizeof(iroh_endpoint_TransportAddrInfo*) * w.Length));
        for (int i = 0; i < w.Length; i++)
            p[i] = a.Keep(w[i]).Ptr;
        return new awiroh_Vec_iroh_endpoint_TransportAddrInfo_ptr { ptr = p, len = (nuint)w.Length, cap = 0 };
    }

    public enum awiroh_Result_awiroh_Vec_byte_iroh_endpoint_AlpnError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_awiroh_Vec_byte_iroh_endpoint_AlpnError_Union
    {
        [FieldOffset(0)] public awiroh_Vec_byte Ok;
        [FieldOffset(0)] public iroh_endpoint_AlpnError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_awiroh_Vec_byte_iroh_endpoint_AlpnError
    {
        public awiroh_Result_awiroh_Vec_byte_iroh_endpoint_AlpnError_Tag tag;
        public awiroh_Result_awiroh_Vec_byte_iroh_endpoint_AlpnError_Union u;
    }

    internal static byte[] Take_awiroh_Result_awiroh_Vec_byte_iroh_endpoint_AlpnError(ref awiroh_Result_awiroh_Vec_byte_iroh_endpoint_AlpnError r)
    {
        if (r.tag == awiroh_Result_awiroh_Vec_byte_iroh_endpoint_AlpnError_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.AlpnError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return IrohSys.Take_awiroh_Vec_byte(ref r.u.Ok);
    }

    public enum awiroh_Result_iroh_endpoint_Connection_ptr_iroh_endpoint_ConnectingError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_endpoint_Connection_ptr_iroh_endpoint_ConnectingError_Union
    {
        [FieldOffset(0)] public iroh_endpoint_Connection* Ok;
        [FieldOffset(0)] public iroh_endpoint_ConnectingError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_endpoint_Connection_ptr_iroh_endpoint_ConnectingError
    {
        public awiroh_Result_iroh_endpoint_Connection_ptr_iroh_endpoint_ConnectingError_Tag tag;
        public awiroh_Result_iroh_endpoint_Connection_ptr_iroh_endpoint_ConnectingError_Union u;
    }

    internal static global::AWIroh.Endpoint.Connection Take_awiroh_Result_iroh_endpoint_Connection_ptr_iroh_endpoint_ConnectingError(ref awiroh_Result_iroh_endpoint_Connection_ptr_iroh_endpoint_ConnectingError r)
    {
        if (r.tag == awiroh_Result_iroh_endpoint_Connection_ptr_iroh_endpoint_ConnectingError_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.ConnectingError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return global::AWIroh.Endpoint.Connection.Take(ref r.u.Ok);
    }

    public enum awiroh_Result_iroh_endpoint_SendStream_ptr_iroh_endpoint_ConnectionError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_endpoint_SendStream_ptr_iroh_endpoint_ConnectionError_Union
    {
        [FieldOffset(0)] public iroh_endpoint_SendStream* Ok;
        [FieldOffset(0)] public iroh_endpoint_ConnectionError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_endpoint_SendStream_ptr_iroh_endpoint_ConnectionError
    {
        public awiroh_Result_iroh_endpoint_SendStream_ptr_iroh_endpoint_ConnectionError_Tag tag;
        public awiroh_Result_iroh_endpoint_SendStream_ptr_iroh_endpoint_ConnectionError_Union u;
    }

    internal static global::AWIroh.Endpoint.SendStream Take_awiroh_Result_iroh_endpoint_SendStream_ptr_iroh_endpoint_ConnectionError(ref awiroh_Result_iroh_endpoint_SendStream_ptr_iroh_endpoint_ConnectionError r)
    {
        if (r.tag == awiroh_Result_iroh_endpoint_SendStream_ptr_iroh_endpoint_ConnectionError_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.ConnectionError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return global::AWIroh.Endpoint.SendStream.Take(ref r.u.Ok);
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Tuple2_iroh_endpoint_SendStream_ptr_iroh_endpoint_RecvStream_ptr
    {
        public iroh_endpoint_SendStream* _0;
        public iroh_endpoint_RecvStream* _1;
    }

    internal static (global::AWIroh.Endpoint.SendStream, global::AWIroh.Endpoint.RecvStream) Take_awiroh_Tuple2_iroh_endpoint_SendStream_ptr_iroh_endpoint_RecvStream_ptr(ref awiroh_Tuple2_iroh_endpoint_SendStream_ptr_iroh_endpoint_RecvStream_ptr t)
    {
        return (global::AWIroh.Endpoint.SendStream.Take(ref t._0), global::AWIroh.Endpoint.RecvStream.Take(ref t._1));
    }

    internal static awiroh_Tuple2_iroh_endpoint_SendStream_ptr_iroh_endpoint_RecvStream_ptr ToSys_awiroh_Tuple2_iroh_endpoint_SendStream_ptr_iroh_endpoint_RecvStream_ptr((global::AWIroh.Endpoint.SendStream, global::AWIroh.Endpoint.RecvStream) w, Arena a)
    {
        return new awiroh_Tuple2_iroh_endpoint_SendStream_ptr_iroh_endpoint_RecvStream_ptr { _0 = a.Keep(w.Item1).Ptr, _1 = a.Keep(w.Item2).Ptr };
    }

    public enum awiroh_Result_awiroh_Tuple2_iroh_endpoint_SendStream_ptr_iroh_endpoint_RecvStream_ptr_iroh_endpoint_ConnectionError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_awiroh_Tuple2_iroh_endpoint_SendStream_ptr_iroh_endpoint_RecvStream_ptr_iroh_endpoint_ConnectionError_Union
    {
        [FieldOffset(0)] public awiroh_Tuple2_iroh_endpoint_SendStream_ptr_iroh_endpoint_RecvStream_ptr Ok;
        [FieldOffset(0)] public iroh_endpoint_ConnectionError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_awiroh_Tuple2_iroh_endpoint_SendStream_ptr_iroh_endpoint_RecvStream_ptr_iroh_endpoint_ConnectionError
    {
        public awiroh_Result_awiroh_Tuple2_iroh_endpoint_SendStream_ptr_iroh_endpoint_RecvStream_ptr_iroh_endpoint_ConnectionError_Tag tag;
        public awiroh_Result_awiroh_Tuple2_iroh_endpoint_SendStream_ptr_iroh_endpoint_RecvStream_ptr_iroh_endpoint_ConnectionError_Union u;
    }

    internal static (global::AWIroh.Endpoint.SendStream, global::AWIroh.Endpoint.RecvStream) Take_awiroh_Result_awiroh_Tuple2_iroh_endpoint_SendStream_ptr_iroh_endpoint_RecvStream_ptr_iroh_endpoint_ConnectionError(ref awiroh_Result_awiroh_Tuple2_iroh_endpoint_SendStream_ptr_iroh_endpoint_RecvStream_ptr_iroh_endpoint_ConnectionError r)
    {
        if (r.tag == awiroh_Result_awiroh_Tuple2_iroh_endpoint_SendStream_ptr_iroh_endpoint_RecvStream_ptr_iroh_endpoint_ConnectionError_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.ConnectionError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return IrohSys.Take_awiroh_Tuple2_iroh_endpoint_SendStream_ptr_iroh_endpoint_RecvStream_ptr(ref r.u.Ok);
    }

    public enum awiroh_Result_iroh_endpoint_RecvStream_ptr_iroh_endpoint_ConnectionError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_endpoint_RecvStream_ptr_iroh_endpoint_ConnectionError_Union
    {
        [FieldOffset(0)] public iroh_endpoint_RecvStream* Ok;
        [FieldOffset(0)] public iroh_endpoint_ConnectionError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_endpoint_RecvStream_ptr_iroh_endpoint_ConnectionError
    {
        public awiroh_Result_iroh_endpoint_RecvStream_ptr_iroh_endpoint_ConnectionError_Tag tag;
        public awiroh_Result_iroh_endpoint_RecvStream_ptr_iroh_endpoint_ConnectionError_Union u;
    }

    internal static global::AWIroh.Endpoint.RecvStream Take_awiroh_Result_iroh_endpoint_RecvStream_ptr_iroh_endpoint_ConnectionError(ref awiroh_Result_iroh_endpoint_RecvStream_ptr_iroh_endpoint_ConnectionError r)
    {
        if (r.tag == awiroh_Result_iroh_endpoint_RecvStream_ptr_iroh_endpoint_ConnectionError_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.ConnectionError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return global::AWIroh.Endpoint.RecvStream.Take(ref r.u.Ok);
    }

    public enum awiroh_Result_awiroh_Vec_byte_iroh_endpoint_ConnectionError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_awiroh_Vec_byte_iroh_endpoint_ConnectionError_Union
    {
        [FieldOffset(0)] public awiroh_Vec_byte Ok;
        [FieldOffset(0)] public iroh_endpoint_ConnectionError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_awiroh_Vec_byte_iroh_endpoint_ConnectionError
    {
        public awiroh_Result_awiroh_Vec_byte_iroh_endpoint_ConnectionError_Tag tag;
        public awiroh_Result_awiroh_Vec_byte_iroh_endpoint_ConnectionError_Union u;
    }

    internal static byte[] Take_awiroh_Result_awiroh_Vec_byte_iroh_endpoint_ConnectionError(ref awiroh_Result_awiroh_Vec_byte_iroh_endpoint_ConnectionError r)
    {
        if (r.tag == awiroh_Result_awiroh_Vec_byte_iroh_endpoint_ConnectionError_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.ConnectionError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return IrohSys.Take_awiroh_Vec_byte(ref r.u.Ok);
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Option_iroh_endpoint_ConnectionError
    {
        public bool is_some;
        public iroh_endpoint_ConnectionError value;
    }

    internal static global::AWIroh.Endpoint.ConnectionError? Take_awiroh_Option_iroh_endpoint_ConnectionError(ref awiroh_Option_iroh_endpoint_ConnectionError o)
    {
        return o.is_some ? global::AWIroh.Endpoint.ConnectionError.Take(ref o.value) : null;
    }

    internal static awiroh_Option_iroh_endpoint_ConnectionError ToSys_awiroh_Option_iroh_endpoint_ConnectionError(global::AWIroh.Endpoint.ConnectionError? w, Arena a)
    {
        return w is { } v ? new awiroh_Option_iroh_endpoint_ConnectionError { is_some = true, value = v.ToSys(a) } : default;
    }

    public enum awiroh_Result_awiroh_Unit_iroh_endpoint_SendDatagramError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_awiroh_Unit_iroh_endpoint_SendDatagramError_Union
    {
        [FieldOffset(0)] public awiroh_Unit Ok;
        [FieldOffset(0)] public iroh_endpoint_SendDatagramError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_awiroh_Unit_iroh_endpoint_SendDatagramError
    {
        public awiroh_Result_awiroh_Unit_iroh_endpoint_SendDatagramError_Tag tag;
        public awiroh_Result_awiroh_Unit_iroh_endpoint_SendDatagramError_Union u;
    }

    internal static void Take_awiroh_Result_awiroh_Unit_iroh_endpoint_SendDatagramError(ref awiroh_Result_awiroh_Unit_iroh_endpoint_SendDatagramError r)
    {
        if (r.tag == awiroh_Result_awiroh_Unit_iroh_endpoint_SendDatagramError_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.SendDatagramError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Vec_awiroh_Vec_byte
    {
        public awiroh_Vec_byte* ptr;
        public nuint len;
        public nuint cap;
    }

    internal static byte[][] Take_awiroh_Vec_awiroh_Vec_byte(ref awiroh_Vec_awiroh_Vec_byte v)
    {
        var r = new byte[(int)v.len][];
        for (int i = 0; i < r.Length; i++)
            r[i] = IrohSys.Take_awiroh_Vec_byte(ref v.ptr[i]);
        return r;
    }

    internal static awiroh_Vec_awiroh_Vec_byte ToSys_awiroh_Vec_awiroh_Vec_byte(byte[][] w, Arena a)
    {
        var p = (awiroh_Vec_byte*)a.Alloc((nuint)(sizeof(awiroh_Vec_byte) * w.Length));
        for (int i = 0; i < w.Length; i++)
            p[i] = IrohSys.ToSys_awiroh_Vec_byte(w[i], a);
        return new awiroh_Vec_awiroh_Vec_byte { ptr = p, len = (nuint)w.Length, cap = 0 };
    }

    public enum awiroh_Result_nuint_iroh_endpoint_SendDatagramError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_nuint_iroh_endpoint_SendDatagramError_Union
    {
        [FieldOffset(0)] public nuint Ok;
        [FieldOffset(0)] public iroh_endpoint_SendDatagramError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_nuint_iroh_endpoint_SendDatagramError
    {
        public awiroh_Result_nuint_iroh_endpoint_SendDatagramError_Tag tag;
        public awiroh_Result_nuint_iroh_endpoint_SendDatagramError_Union u;
    }

    internal static nuint Take_awiroh_Result_nuint_iroh_endpoint_SendDatagramError(ref awiroh_Result_nuint_iroh_endpoint_SendDatagramError r)
    {
        if (r.tag == awiroh_Result_nuint_iroh_endpoint_SendDatagramError_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.SendDatagramError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return r.u.Ok;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Option_nuint
    {
        public bool is_some;
        public nuint value;
    }

    internal static nuint? Take_awiroh_Option_nuint(ref awiroh_Option_nuint o)
    {
        return o.is_some ? o.value : null;
    }

    internal static awiroh_Option_nuint ToSys_awiroh_Option_nuint(nuint? w, Arena a)
    {
        return w is { } v ? new awiroh_Option_nuint { is_some = true, value = v } : default;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Option_std_time_Duration
    {
        public bool is_some;
        public std_time_Duration value;
    }

    internal static global::System.TimeSpan? Take_awiroh_Option_std_time_Duration(ref awiroh_Option_std_time_Duration o)
    {
        return o.is_some ? IrohSys.ToTimeSpan(o.value) : null;
    }

    internal static awiroh_Option_std_time_Duration ToSys_awiroh_Option_std_time_Duration(global::System.TimeSpan? w, Arena a)
    {
        return w is { } v ? new awiroh_Option_std_time_Duration { is_some = true, value = IrohSys.FromTimeSpan(v) } : default;
    }

    public enum awiroh_Result_awiroh_Unit_iroh_endpoint_ExportKeyingMaterialError_ptr_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_awiroh_Unit_iroh_endpoint_ExportKeyingMaterialError_ptr_Union
    {
        [FieldOffset(0)] public awiroh_Unit Ok;
        [FieldOffset(0)] public iroh_endpoint_ExportKeyingMaterialError* Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_awiroh_Unit_iroh_endpoint_ExportKeyingMaterialError_ptr
    {
        public awiroh_Result_awiroh_Unit_iroh_endpoint_ExportKeyingMaterialError_ptr_Tag tag;
        public awiroh_Result_awiroh_Unit_iroh_endpoint_ExportKeyingMaterialError_ptr_Union u;
    }

    internal static void Take_awiroh_Result_awiroh_Unit_iroh_endpoint_ExportKeyingMaterialError_ptr(ref awiroh_Result_awiroh_Unit_iroh_endpoint_ExportKeyingMaterialError_ptr r)
    {
        if (r.tag == awiroh_Result_awiroh_Unit_iroh_endpoint_ExportKeyingMaterialError_ptr_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.ExportKeyingMaterialError.Take(ref r.u.Err);
            throw new global::AWIroh.IrohException<global::AWIroh.Endpoint.ExportKeyingMaterialError>(e, "ExportKeyingMaterialError");
        }
    }

    public enum awiroh_Result_iroh_endpoint_Accepting_ptr_iroh_endpoint_ConnectionError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_endpoint_Accepting_ptr_iroh_endpoint_ConnectionError_Union
    {
        [FieldOffset(0)] public iroh_endpoint_Accepting* Ok;
        [FieldOffset(0)] public iroh_endpoint_ConnectionError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_endpoint_Accepting_ptr_iroh_endpoint_ConnectionError
    {
        public awiroh_Result_iroh_endpoint_Accepting_ptr_iroh_endpoint_ConnectionError_Tag tag;
        public awiroh_Result_iroh_endpoint_Accepting_ptr_iroh_endpoint_ConnectionError_Union u;
    }

    internal static global::AWIroh.Endpoint.Accepting Take_awiroh_Result_iroh_endpoint_Accepting_ptr_iroh_endpoint_ConnectionError(ref awiroh_Result_iroh_endpoint_Accepting_ptr_iroh_endpoint_ConnectionError r)
    {
        if (r.tag == awiroh_Result_iroh_endpoint_Accepting_ptr_iroh_endpoint_ConnectionError_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.ConnectionError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return global::AWIroh.Endpoint.Accepting.Take(ref r.u.Ok);
    }

    public enum awiroh_Result_awiroh_Unit_iroh_endpoint_RetryError_ptr_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_awiroh_Unit_iroh_endpoint_RetryError_ptr_Union
    {
        [FieldOffset(0)] public awiroh_Unit Ok;
        [FieldOffset(0)] public iroh_endpoint_RetryError* Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_awiroh_Unit_iroh_endpoint_RetryError_ptr
    {
        public awiroh_Result_awiroh_Unit_iroh_endpoint_RetryError_ptr_Tag tag;
        public awiroh_Result_awiroh_Unit_iroh_endpoint_RetryError_ptr_Union u;
    }

    internal static void Take_awiroh_Result_awiroh_Unit_iroh_endpoint_RetryError_ptr(ref awiroh_Result_awiroh_Unit_iroh_endpoint_RetryError_ptr r)
    {
        if (r.tag == awiroh_Result_awiroh_Unit_iroh_endpoint_RetryError_ptr_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.RetryError.Take(ref r.u.Err);
            throw new global::AWIroh.IrohException<global::AWIroh.Endpoint.RetryError>(e, e.ToString()!);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Option_iroh_endpoint_Closed
    {
        public bool is_some;
        public iroh_endpoint_Closed value;
    }

    internal static global::AWIroh.Endpoint.Closed? Take_awiroh_Option_iroh_endpoint_Closed(ref awiroh_Option_iroh_endpoint_Closed o)
    {
        return o.is_some ? global::AWIroh.Endpoint.Closed.Take(ref o.value) : null;
    }

    internal static awiroh_Option_iroh_endpoint_Closed ToSys_awiroh_Option_iroh_endpoint_Closed(global::AWIroh.Endpoint.Closed? w, Arena a)
    {
        return w is { } v ? new awiroh_Option_iroh_endpoint_Closed { is_some = true, value = v.ToSys(a) } : default;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Option_iroh_endpoint_IdleTimeout
    {
        public bool is_some;
        public iroh_endpoint_IdleTimeout value;
    }

    internal static global::AWIroh.Endpoint.IdleTimeout? Take_awiroh_Option_iroh_endpoint_IdleTimeout(ref awiroh_Option_iroh_endpoint_IdleTimeout o)
    {
        return o.is_some ? new global::AWIroh.Endpoint.IdleTimeout(o.value) : null;
    }

    internal static awiroh_Option_iroh_endpoint_IdleTimeout ToSys_awiroh_Option_iroh_endpoint_IdleTimeout(global::AWIroh.Endpoint.IdleTimeout? w, Arena a)
    {
        return w is { } v ? new awiroh_Option_iroh_endpoint_IdleTimeout { is_some = true, value = v.inner } : default;
    }

    public enum awiroh_Result_awiroh_Option_nuint_iroh_endpoint_ReadError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_awiroh_Option_nuint_iroh_endpoint_ReadError_Union
    {
        [FieldOffset(0)] public awiroh_Option_nuint Ok;
        [FieldOffset(0)] public iroh_endpoint_ReadError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_awiroh_Option_nuint_iroh_endpoint_ReadError
    {
        public awiroh_Result_awiroh_Option_nuint_iroh_endpoint_ReadError_Tag tag;
        public awiroh_Result_awiroh_Option_nuint_iroh_endpoint_ReadError_Union u;
    }

    internal static nuint? Take_awiroh_Result_awiroh_Option_nuint_iroh_endpoint_ReadError(ref awiroh_Result_awiroh_Option_nuint_iroh_endpoint_ReadError r)
    {
        if (r.tag == awiroh_Result_awiroh_Option_nuint_iroh_endpoint_ReadError_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.ReadError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return IrohSys.Take_awiroh_Option_nuint(ref r.u.Ok);
    }

    public enum awiroh_Result_awiroh_Unit_iroh_endpoint_ReadExactError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_awiroh_Unit_iroh_endpoint_ReadExactError_Union
    {
        [FieldOffset(0)] public awiroh_Unit Ok;
        [FieldOffset(0)] public iroh_endpoint_ReadExactError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_awiroh_Unit_iroh_endpoint_ReadExactError
    {
        public awiroh_Result_awiroh_Unit_iroh_endpoint_ReadExactError_Tag tag;
        public awiroh_Result_awiroh_Unit_iroh_endpoint_ReadExactError_Union u;
    }

    internal static void Take_awiroh_Result_awiroh_Unit_iroh_endpoint_ReadExactError(ref awiroh_Result_awiroh_Unit_iroh_endpoint_ReadExactError r)
    {
        if (r.tag == awiroh_Result_awiroh_Unit_iroh_endpoint_ReadExactError_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.ReadExactError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Option_awiroh_Vec_byte
    {
        public bool is_some;
        public awiroh_Vec_byte value;
    }

    internal static byte[]? Take_awiroh_Option_awiroh_Vec_byte(ref awiroh_Option_awiroh_Vec_byte o)
    {
        return o.is_some ? IrohSys.Take_awiroh_Vec_byte(ref o.value) : null;
    }

    internal static awiroh_Option_awiroh_Vec_byte ToSys_awiroh_Option_awiroh_Vec_byte(byte[]? w, Arena a)
    {
        return w is { } v ? new awiroh_Option_awiroh_Vec_byte { is_some = true, value = IrohSys.ToSys_awiroh_Vec_byte(v, a) } : default;
    }

    public enum awiroh_Result_awiroh_Option_awiroh_Vec_byte_iroh_endpoint_ReadError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_awiroh_Option_awiroh_Vec_byte_iroh_endpoint_ReadError_Union
    {
        [FieldOffset(0)] public awiroh_Option_awiroh_Vec_byte Ok;
        [FieldOffset(0)] public iroh_endpoint_ReadError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_awiroh_Option_awiroh_Vec_byte_iroh_endpoint_ReadError
    {
        public awiroh_Result_awiroh_Option_awiroh_Vec_byte_iroh_endpoint_ReadError_Tag tag;
        public awiroh_Result_awiroh_Option_awiroh_Vec_byte_iroh_endpoint_ReadError_Union u;
    }

    internal static byte[]? Take_awiroh_Result_awiroh_Option_awiroh_Vec_byte_iroh_endpoint_ReadError(ref awiroh_Result_awiroh_Option_awiroh_Vec_byte_iroh_endpoint_ReadError r)
    {
        if (r.tag == awiroh_Result_awiroh_Option_awiroh_Vec_byte_iroh_endpoint_ReadError_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.ReadError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return IrohSys.Take_awiroh_Option_awiroh_Vec_byte(ref r.u.Ok);
    }

    public enum awiroh_Result_awiroh_Vec_byte_iroh_endpoint_ReadToEndError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_awiroh_Vec_byte_iroh_endpoint_ReadToEndError_Union
    {
        [FieldOffset(0)] public awiroh_Vec_byte Ok;
        [FieldOffset(0)] public iroh_endpoint_ReadToEndError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_awiroh_Vec_byte_iroh_endpoint_ReadToEndError
    {
        public awiroh_Result_awiroh_Vec_byte_iroh_endpoint_ReadToEndError_Tag tag;
        public awiroh_Result_awiroh_Vec_byte_iroh_endpoint_ReadToEndError_Union u;
    }

    internal static byte[] Take_awiroh_Result_awiroh_Vec_byte_iroh_endpoint_ReadToEndError(ref awiroh_Result_awiroh_Vec_byte_iroh_endpoint_ReadToEndError r)
    {
        if (r.tag == awiroh_Result_awiroh_Vec_byte_iroh_endpoint_ReadToEndError_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.ReadToEndError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return IrohSys.Take_awiroh_Vec_byte(ref r.u.Ok);
    }

    public enum awiroh_Result_awiroh_Unit_iroh_endpoint_ClosedStream_ptr_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_awiroh_Unit_iroh_endpoint_ClosedStream_ptr_Union
    {
        [FieldOffset(0)] public awiroh_Unit Ok;
        [FieldOffset(0)] public iroh_endpoint_ClosedStream* Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_awiroh_Unit_iroh_endpoint_ClosedStream_ptr
    {
        public awiroh_Result_awiroh_Unit_iroh_endpoint_ClosedStream_ptr_Tag tag;
        public awiroh_Result_awiroh_Unit_iroh_endpoint_ClosedStream_ptr_Union u;
    }

    internal static void Take_awiroh_Result_awiroh_Unit_iroh_endpoint_ClosedStream_ptr(ref awiroh_Result_awiroh_Unit_iroh_endpoint_ClosedStream_ptr r)
    {
        if (r.tag == awiroh_Result_awiroh_Unit_iroh_endpoint_ClosedStream_ptr_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.ClosedStream.Take(ref r.u.Err);
            throw new global::AWIroh.IrohException<global::AWIroh.Endpoint.ClosedStream>(e, e.ToString()!);
        }
    }

    public enum awiroh_Result_ulong_iroh_endpoint_ClosedStream_ptr_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_ulong_iroh_endpoint_ClosedStream_ptr_Union
    {
        [FieldOffset(0)] public ulong Ok;
        [FieldOffset(0)] public iroh_endpoint_ClosedStream* Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_ulong_iroh_endpoint_ClosedStream_ptr
    {
        public awiroh_Result_ulong_iroh_endpoint_ClosedStream_ptr_Tag tag;
        public awiroh_Result_ulong_iroh_endpoint_ClosedStream_ptr_Union u;
    }

    internal static ulong Take_awiroh_Result_ulong_iroh_endpoint_ClosedStream_ptr(ref awiroh_Result_ulong_iroh_endpoint_ClosedStream_ptr r)
    {
        if (r.tag == awiroh_Result_ulong_iroh_endpoint_ClosedStream_ptr_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.ClosedStream.Take(ref r.u.Err);
            throw new global::AWIroh.IrohException<global::AWIroh.Endpoint.ClosedStream>(e, e.ToString()!);
        }
        return r.u.Ok;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Option_iroh_endpoint_VarInt
    {
        public bool is_some;
        public iroh_endpoint_VarInt value;
    }

    internal static global::AWIroh.Endpoint.VarInt? Take_awiroh_Option_iroh_endpoint_VarInt(ref awiroh_Option_iroh_endpoint_VarInt o)
    {
        return o.is_some ? new global::AWIroh.Endpoint.VarInt(o.value) : null;
    }

    internal static awiroh_Option_iroh_endpoint_VarInt ToSys_awiroh_Option_iroh_endpoint_VarInt(global::AWIroh.Endpoint.VarInt? w, Arena a)
    {
        return w is { } v ? new awiroh_Option_iroh_endpoint_VarInt { is_some = true, value = v.inner } : default;
    }

    public enum awiroh_Result_awiroh_Option_iroh_endpoint_VarInt_iroh_endpoint_ResetError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_awiroh_Option_iroh_endpoint_VarInt_iroh_endpoint_ResetError_Union
    {
        [FieldOffset(0)] public awiroh_Option_iroh_endpoint_VarInt Ok;
        [FieldOffset(0)] public iroh_endpoint_ResetError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_awiroh_Option_iroh_endpoint_VarInt_iroh_endpoint_ResetError
    {
        public awiroh_Result_awiroh_Option_iroh_endpoint_VarInt_iroh_endpoint_ResetError_Tag tag;
        public awiroh_Result_awiroh_Option_iroh_endpoint_VarInt_iroh_endpoint_ResetError_Union u;
    }

    internal static global::AWIroh.Endpoint.VarInt? Take_awiroh_Result_awiroh_Option_iroh_endpoint_VarInt_iroh_endpoint_ResetError(ref awiroh_Result_awiroh_Option_iroh_endpoint_VarInt_iroh_endpoint_ResetError r)
    {
        if (r.tag == awiroh_Result_awiroh_Option_iroh_endpoint_VarInt_iroh_endpoint_ResetError_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.ResetError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return IrohSys.Take_awiroh_Option_iroh_endpoint_VarInt(ref r.u.Ok);
    }

    public enum awiroh_Result_nuint_iroh_endpoint_WriteError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_nuint_iroh_endpoint_WriteError_Union
    {
        [FieldOffset(0)] public nuint Ok;
        [FieldOffset(0)] public iroh_endpoint_WriteError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_nuint_iroh_endpoint_WriteError
    {
        public awiroh_Result_nuint_iroh_endpoint_WriteError_Tag tag;
        public awiroh_Result_nuint_iroh_endpoint_WriteError_Union u;
    }

    internal static nuint Take_awiroh_Result_nuint_iroh_endpoint_WriteError(ref awiroh_Result_nuint_iroh_endpoint_WriteError r)
    {
        if (r.tag == awiroh_Result_nuint_iroh_endpoint_WriteError_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.WriteError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return r.u.Ok;
    }

    public enum awiroh_Result_awiroh_Unit_iroh_endpoint_WriteError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_awiroh_Unit_iroh_endpoint_WriteError_Union
    {
        [FieldOffset(0)] public awiroh_Unit Ok;
        [FieldOffset(0)] public iroh_endpoint_WriteError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_awiroh_Unit_iroh_endpoint_WriteError
    {
        public awiroh_Result_awiroh_Unit_iroh_endpoint_WriteError_Tag tag;
        public awiroh_Result_awiroh_Unit_iroh_endpoint_WriteError_Union u;
    }

    internal static void Take_awiroh_Result_awiroh_Unit_iroh_endpoint_WriteError(ref awiroh_Result_awiroh_Unit_iroh_endpoint_WriteError r)
    {
        if (r.tag == awiroh_Result_awiroh_Unit_iroh_endpoint_WriteError_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.WriteError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
    }

    public enum awiroh_Result_int_iroh_endpoint_ClosedStream_ptr_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_int_iroh_endpoint_ClosedStream_ptr_Union
    {
        [FieldOffset(0)] public int Ok;
        [FieldOffset(0)] public iroh_endpoint_ClosedStream* Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_int_iroh_endpoint_ClosedStream_ptr
    {
        public awiroh_Result_int_iroh_endpoint_ClosedStream_ptr_Tag tag;
        public awiroh_Result_int_iroh_endpoint_ClosedStream_ptr_Union u;
    }

    internal static int Take_awiroh_Result_int_iroh_endpoint_ClosedStream_ptr(ref awiroh_Result_int_iroh_endpoint_ClosedStream_ptr r)
    {
        if (r.tag == awiroh_Result_int_iroh_endpoint_ClosedStream_ptr_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.ClosedStream.Take(ref r.u.Err);
            throw new global::AWIroh.IrohException<global::AWIroh.Endpoint.ClosedStream>(e, e.ToString()!);
        }
        return r.u.Ok;
    }

    public enum awiroh_Result_bool_iroh_endpoint_ClosedStream_ptr_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_bool_iroh_endpoint_ClosedStream_ptr_Union
    {
        [FieldOffset(0)] public bool Ok;
        [FieldOffset(0)] public iroh_endpoint_ClosedStream* Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_bool_iroh_endpoint_ClosedStream_ptr
    {
        public awiroh_Result_bool_iroh_endpoint_ClosedStream_ptr_Tag tag;
        public awiroh_Result_bool_iroh_endpoint_ClosedStream_ptr_Union u;
    }

    internal static bool Take_awiroh_Result_bool_iroh_endpoint_ClosedStream_ptr(ref awiroh_Result_bool_iroh_endpoint_ClosedStream_ptr r)
    {
        if (r.tag == awiroh_Result_bool_iroh_endpoint_ClosedStream_ptr_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.ClosedStream.Take(ref r.u.Err);
            throw new global::AWIroh.IrohException<global::AWIroh.Endpoint.ClosedStream>(e, e.ToString()!);
        }
        return r.u.Ok;
    }

    public enum awiroh_Result_awiroh_Option_iroh_endpoint_VarInt_iroh_endpoint_StoppedError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_awiroh_Option_iroh_endpoint_VarInt_iroh_endpoint_StoppedError_Union
    {
        [FieldOffset(0)] public awiroh_Option_iroh_endpoint_VarInt Ok;
        [FieldOffset(0)] public iroh_endpoint_StoppedError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_awiroh_Option_iroh_endpoint_VarInt_iroh_endpoint_StoppedError
    {
        public awiroh_Result_awiroh_Option_iroh_endpoint_VarInt_iroh_endpoint_StoppedError_Tag tag;
        public awiroh_Result_awiroh_Option_iroh_endpoint_VarInt_iroh_endpoint_StoppedError_Union u;
    }

    internal static global::AWIroh.Endpoint.VarInt? Take_awiroh_Result_awiroh_Option_iroh_endpoint_VarInt_iroh_endpoint_StoppedError(ref awiroh_Result_awiroh_Option_iroh_endpoint_VarInt_iroh_endpoint_StoppedError r)
    {
        if (r.tag == awiroh_Result_awiroh_Option_iroh_endpoint_VarInt_iroh_endpoint_StoppedError_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.StoppedError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return IrohSys.Take_awiroh_Option_iroh_endpoint_VarInt(ref r.u.Ok);
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Option_iroh_endpoint_Chunk
    {
        public bool is_some;
        public iroh_endpoint_Chunk value;
    }

    internal static global::AWIroh.Endpoint.Chunk? Take_awiroh_Option_iroh_endpoint_Chunk(ref awiroh_Option_iroh_endpoint_Chunk o)
    {
        return o.is_some ? global::AWIroh.Endpoint.Chunk.Take(ref o.value) : null;
    }

    internal static awiroh_Option_iroh_endpoint_Chunk ToSys_awiroh_Option_iroh_endpoint_Chunk(global::AWIroh.Endpoint.Chunk? w, Arena a)
    {
        return w is { } v ? new awiroh_Option_iroh_endpoint_Chunk { is_some = true, value = v.ToSys(a) } : default;
    }

    public enum awiroh_Result_awiroh_Option_iroh_endpoint_Chunk_iroh_endpoint_ReadError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_awiroh_Option_iroh_endpoint_Chunk_iroh_endpoint_ReadError_Union
    {
        [FieldOffset(0)] public awiroh_Option_iroh_endpoint_Chunk Ok;
        [FieldOffset(0)] public iroh_endpoint_ReadError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_awiroh_Option_iroh_endpoint_Chunk_iroh_endpoint_ReadError
    {
        public awiroh_Result_awiroh_Option_iroh_endpoint_Chunk_iroh_endpoint_ReadError_Tag tag;
        public awiroh_Result_awiroh_Option_iroh_endpoint_Chunk_iroh_endpoint_ReadError_Union u;
    }

    internal static global::AWIroh.Endpoint.Chunk? Take_awiroh_Result_awiroh_Option_iroh_endpoint_Chunk_iroh_endpoint_ReadError(ref awiroh_Result_awiroh_Option_iroh_endpoint_Chunk_iroh_endpoint_ReadError r)
    {
        if (r.tag == awiroh_Result_awiroh_Option_iroh_endpoint_Chunk_iroh_endpoint_ReadError_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.ReadError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return IrohSys.Take_awiroh_Option_iroh_endpoint_Chunk(ref r.u.Ok);
    }

    public enum awiroh_Result_iroh_endpoint_Endpoint_ptr_iroh_endpoint_BindError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_endpoint_Endpoint_ptr_iroh_endpoint_BindError_Union
    {
        [FieldOffset(0)] public iroh_endpoint_Endpoint* Ok;
        [FieldOffset(0)] public iroh_endpoint_BindError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_endpoint_Endpoint_ptr_iroh_endpoint_BindError
    {
        public awiroh_Result_iroh_endpoint_Endpoint_ptr_iroh_endpoint_BindError_Tag tag;
        public awiroh_Result_iroh_endpoint_Endpoint_ptr_iroh_endpoint_BindError_Union u;
    }

    internal static global::AWIroh.Endpoint.Endpoint Take_awiroh_Result_iroh_endpoint_Endpoint_ptr_iroh_endpoint_BindError(ref awiroh_Result_iroh_endpoint_Endpoint_ptr_iroh_endpoint_BindError r)
    {
        if (r.tag == awiroh_Result_iroh_endpoint_Endpoint_ptr_iroh_endpoint_BindError_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.BindError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return global::AWIroh.Endpoint.Endpoint.Take(ref r.u.Ok);
    }

    public enum awiroh_Result_iroh_endpoint_Builder_ptr_iroh_endpoint_InvalidSocketAddr_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_endpoint_Builder_ptr_iroh_endpoint_InvalidSocketAddr_Union
    {
        [FieldOffset(0)] public iroh_endpoint_Builder* Ok;
        [FieldOffset(0)] public iroh_endpoint_InvalidSocketAddr Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_endpoint_Builder_ptr_iroh_endpoint_InvalidSocketAddr
    {
        public awiroh_Result_iroh_endpoint_Builder_ptr_iroh_endpoint_InvalidSocketAddr_Tag tag;
        public awiroh_Result_iroh_endpoint_Builder_ptr_iroh_endpoint_InvalidSocketAddr_Union u;
    }

    internal static global::AWIroh.Endpoint.Builder Take_awiroh_Result_iroh_endpoint_Builder_ptr_iroh_endpoint_InvalidSocketAddr(ref awiroh_Result_iroh_endpoint_Builder_ptr_iroh_endpoint_InvalidSocketAddr r)
    {
        if (r.tag == awiroh_Result_iroh_endpoint_Builder_ptr_iroh_endpoint_InvalidSocketAddr_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.InvalidSocketAddr.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return global::AWIroh.Endpoint.Builder.Take(ref r.u.Ok);
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Option_iroh_RelayConfig
    {
        public bool is_some;
        public iroh_RelayConfig value;
    }

    internal static global::AWIroh.RelayConfig? Take_awiroh_Option_iroh_RelayConfig(ref awiroh_Option_iroh_RelayConfig o)
    {
        return o.is_some ? global::AWIroh.RelayConfig.Take(ref o.value) : null;
    }

    internal static awiroh_Option_iroh_RelayConfig ToSys_awiroh_Option_iroh_RelayConfig(global::AWIroh.RelayConfig? w, Arena a)
    {
        return w is { } v ? new awiroh_Option_iroh_RelayConfig { is_some = true, value = v.ToSys(a) } : default;
    }

    public enum awiroh_Result_iroh_endpoint_Connection_ptr_iroh_endpoint_ConnectError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_endpoint_Connection_ptr_iroh_endpoint_ConnectError_Union
    {
        [FieldOffset(0)] public iroh_endpoint_Connection* Ok;
        [FieldOffset(0)] public iroh_endpoint_ConnectError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_endpoint_Connection_ptr_iroh_endpoint_ConnectError
    {
        public awiroh_Result_iroh_endpoint_Connection_ptr_iroh_endpoint_ConnectError_Tag tag;
        public awiroh_Result_iroh_endpoint_Connection_ptr_iroh_endpoint_ConnectError_Union u;
    }

    internal static global::AWIroh.Endpoint.Connection Take_awiroh_Result_iroh_endpoint_Connection_ptr_iroh_endpoint_ConnectError(ref awiroh_Result_iroh_endpoint_Connection_ptr_iroh_endpoint_ConnectError r)
    {
        if (r.tag == awiroh_Result_iroh_endpoint_Connection_ptr_iroh_endpoint_ConnectError_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.ConnectError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return global::AWIroh.Endpoint.Connection.Take(ref r.u.Ok);
    }

    public enum awiroh_Result_iroh_endpoint_Connecting_ptr_iroh_endpoint_ConnectWithOptsError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_endpoint_Connecting_ptr_iroh_endpoint_ConnectWithOptsError_Union
    {
        [FieldOffset(0)] public iroh_endpoint_Connecting* Ok;
        [FieldOffset(0)] public iroh_endpoint_ConnectWithOptsError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_endpoint_Connecting_ptr_iroh_endpoint_ConnectWithOptsError
    {
        public awiroh_Result_iroh_endpoint_Connecting_ptr_iroh_endpoint_ConnectWithOptsError_Tag tag;
        public awiroh_Result_iroh_endpoint_Connecting_ptr_iroh_endpoint_ConnectWithOptsError_Union u;
    }

    internal static global::AWIroh.Endpoint.Connecting Take_awiroh_Result_iroh_endpoint_Connecting_ptr_iroh_endpoint_ConnectWithOptsError(ref awiroh_Result_iroh_endpoint_Connecting_ptr_iroh_endpoint_ConnectWithOptsError r)
    {
        if (r.tag == awiroh_Result_iroh_endpoint_Connecting_ptr_iroh_endpoint_ConnectWithOptsError_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.ConnectWithOptsError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return global::AWIroh.Endpoint.Connecting.Take(ref r.u.Ok);
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Option_iroh_EndpointAddr
    {
        public bool is_some;
        public iroh_EndpointAddr value;
    }

    internal static global::AWIroh.EndpointAddr? Take_awiroh_Option_iroh_EndpointAddr(ref awiroh_Option_iroh_EndpointAddr o)
    {
        return o.is_some ? global::AWIroh.EndpointAddr.Take(ref o.value) : null;
    }

    internal static awiroh_Option_iroh_EndpointAddr ToSys_awiroh_Option_iroh_EndpointAddr(global::AWIroh.EndpointAddr? w, Arena a)
    {
        return w is { } v ? new awiroh_Option_iroh_EndpointAddr { is_some = true, value = v.ToSys(a) } : default;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Vec_iroh_endpoint_RelayStatus_ptr
    {
        public iroh_endpoint_RelayStatus** ptr;
        public nuint len;
        public nuint cap;
    }

    internal static global::AWIroh.Endpoint.RelayStatus[] Take_awiroh_Vec_iroh_endpoint_RelayStatus_ptr(ref awiroh_Vec_iroh_endpoint_RelayStatus_ptr v)
    {
        var r = new global::AWIroh.Endpoint.RelayStatus[(int)v.len];
        for (int i = 0; i < r.Length; i++)
            r[i] = global::AWIroh.Endpoint.RelayStatus.Take(ref v.ptr[i]);
        return r;
    }

    internal static awiroh_Vec_iroh_endpoint_RelayStatus_ptr ToSys_awiroh_Vec_iroh_endpoint_RelayStatus_ptr(global::AWIroh.Endpoint.RelayStatus[] w, Arena a)
    {
        var p = (iroh_endpoint_RelayStatus**)a.Alloc((nuint)(sizeof(iroh_endpoint_RelayStatus*) * w.Length));
        for (int i = 0; i < w.Length; i++)
            p[i] = a.Keep(w[i]).Ptr;
        return new awiroh_Vec_iroh_endpoint_RelayStatus_ptr { ptr = p, len = (nuint)w.Length, cap = 0 };
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Option_awiroh_Vec_iroh_endpoint_RelayStatus_ptr
    {
        public bool is_some;
        public awiroh_Vec_iroh_endpoint_RelayStatus_ptr value;
    }

    internal static global::AWIroh.Endpoint.RelayStatus[]? Take_awiroh_Option_awiroh_Vec_iroh_endpoint_RelayStatus_ptr(ref awiroh_Option_awiroh_Vec_iroh_endpoint_RelayStatus_ptr o)
    {
        return o.is_some ? IrohSys.Take_awiroh_Vec_iroh_endpoint_RelayStatus_ptr(ref o.value) : null;
    }

    internal static awiroh_Option_awiroh_Vec_iroh_endpoint_RelayStatus_ptr ToSys_awiroh_Option_awiroh_Vec_iroh_endpoint_RelayStatus_ptr(global::AWIroh.Endpoint.RelayStatus[]? w, Arena a)
    {
        return w is { } v ? new awiroh_Option_awiroh_Vec_iroh_endpoint_RelayStatus_ptr { is_some = true, value = IrohSys.ToSys_awiroh_Vec_iroh_endpoint_RelayStatus_ptr(v, a) } : default;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Option_awiroh_Option_iroh_unstable_net_report_NetReport
    {
        public bool is_some;
        public awiroh_Option_iroh_unstable_net_report_NetReport value;
    }


    public enum awiroh_Result_iroh_dns_DnsResolver_ptr_iroh_endpoint_EndpointError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_dns_DnsResolver_ptr_iroh_endpoint_EndpointError_Union
    {
        [FieldOffset(0)] public iroh_dns_DnsResolver* Ok;
        [FieldOffset(0)] public iroh_endpoint_EndpointError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_dns_DnsResolver_ptr_iroh_endpoint_EndpointError
    {
        public awiroh_Result_iroh_dns_DnsResolver_ptr_iroh_endpoint_EndpointError_Tag tag;
        public awiroh_Result_iroh_dns_DnsResolver_ptr_iroh_endpoint_EndpointError_Union u;
    }

    internal static global::AWIroh.Dns.DnsResolver Take_awiroh_Result_iroh_dns_DnsResolver_ptr_iroh_endpoint_EndpointError(ref awiroh_Result_iroh_dns_DnsResolver_ptr_iroh_endpoint_EndpointError r)
    {
        if (r.tag == awiroh_Result_iroh_dns_DnsResolver_ptr_iroh_endpoint_EndpointError_Tag.Err)
        {
            var e = new global::AWIroh.Endpoint.EndpointError(r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return global::AWIroh.Dns.DnsResolver.Take(ref r.u.Ok);
    }

    public enum awiroh_Result_iroh_address_lookup_AddressLookupServices_ptr_iroh_endpoint_EndpointError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_address_lookup_AddressLookupServices_ptr_iroh_endpoint_EndpointError_Union
    {
        [FieldOffset(0)] public iroh_address_lookup_AddressLookupServices* Ok;
        [FieldOffset(0)] public iroh_endpoint_EndpointError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_address_lookup_AddressLookupServices_ptr_iroh_endpoint_EndpointError
    {
        public awiroh_Result_iroh_address_lookup_AddressLookupServices_ptr_iroh_endpoint_EndpointError_Tag tag;
        public awiroh_Result_iroh_address_lookup_AddressLookupServices_ptr_iroh_endpoint_EndpointError_Union u;
    }

    internal static global::AWIroh.AddressLookup.AddressLookupServices Take_awiroh_Result_iroh_address_lookup_AddressLookupServices_ptr_iroh_endpoint_EndpointError(ref awiroh_Result_iroh_address_lookup_AddressLookupServices_ptr_iroh_endpoint_EndpointError r)
    {
        if (r.tag == awiroh_Result_iroh_address_lookup_AddressLookupServices_ptr_iroh_endpoint_EndpointError_Tag.Err)
        {
            var e = new global::AWIroh.Endpoint.EndpointError(r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return global::AWIroh.AddressLookup.AddressLookupServices.Take(ref r.u.Ok);
    }

    public enum awiroh_Result_awiroh_Unit_awiroh_String_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_awiroh_Unit_awiroh_String_Union
    {
        [FieldOffset(0)] public awiroh_Unit Ok;
        [FieldOffset(0)] public awiroh_String Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_awiroh_Unit_awiroh_String
    {
        public awiroh_Result_awiroh_Unit_awiroh_String_Tag tag;
        public awiroh_Result_awiroh_Unit_awiroh_String_Union u;
    }

    internal static void Take_awiroh_Result_awiroh_Unit_awiroh_String(ref awiroh_Result_awiroh_Unit_awiroh_String r)
    {
        if (r.tag == awiroh_Result_awiroh_Unit_awiroh_String_Tag.Err)
        {
            var e = IrohSys.ToManagedString(r.u.Err);
            throw new global::AWIroh.IrohException(e);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Tuple3_iroh_unstable_net_report_Probe_iroh_RelayUrl_ptr_std_time_Duration
    {
        public iroh_unstable_net_report_Probe _0;
        public iroh_RelayUrl* _1;
        public std_time_Duration _2;
    }

    internal static (global::AWIroh.UnstableNetReport.Probe, global::AWIroh.RelayUrl, global::System.TimeSpan) Take_awiroh_Tuple3_iroh_unstable_net_report_Probe_iroh_RelayUrl_ptr_std_time_Duration(ref awiroh_Tuple3_iroh_unstable_net_report_Probe_iroh_RelayUrl_ptr_std_time_Duration t)
    {
        return ((global::AWIroh.UnstableNetReport.Probe)t._0, global::AWIroh.RelayUrl.Take(ref t._1), IrohSys.ToTimeSpan(t._2));
    }

    internal static awiroh_Tuple3_iroh_unstable_net_report_Probe_iroh_RelayUrl_ptr_std_time_Duration ToSys_awiroh_Tuple3_iroh_unstable_net_report_Probe_iroh_RelayUrl_ptr_std_time_Duration((global::AWIroh.UnstableNetReport.Probe, global::AWIroh.RelayUrl, global::System.TimeSpan) w, Arena a)
    {
        return new awiroh_Tuple3_iroh_unstable_net_report_Probe_iroh_RelayUrl_ptr_std_time_Duration { _0 = (IrohSys.iroh_unstable_net_report_Probe)w.Item1, _1 = a.Keep(w.Item2).Ptr, _2 = IrohSys.FromTimeSpan(w.Item3) };
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Vec_awiroh_Tuple3_iroh_unstable_net_report_Probe_iroh_RelayUrl_ptr_std_time_Duration
    {
        public awiroh_Tuple3_iroh_unstable_net_report_Probe_iroh_RelayUrl_ptr_std_time_Duration* ptr;
        public nuint len;
        public nuint cap;
    }

    internal static (global::AWIroh.UnstableNetReport.Probe, global::AWIroh.RelayUrl, global::System.TimeSpan)[] Take_awiroh_Vec_awiroh_Tuple3_iroh_unstable_net_report_Probe_iroh_RelayUrl_ptr_std_time_Duration(ref awiroh_Vec_awiroh_Tuple3_iroh_unstable_net_report_Probe_iroh_RelayUrl_ptr_std_time_Duration v)
    {
        var r = new (global::AWIroh.UnstableNetReport.Probe, global::AWIroh.RelayUrl, global::System.TimeSpan)[(int)v.len];
        for (int i = 0; i < r.Length; i++)
            r[i] = IrohSys.Take_awiroh_Tuple3_iroh_unstable_net_report_Probe_iroh_RelayUrl_ptr_std_time_Duration(ref v.ptr[i]);
        return r;
    }

    internal static awiroh_Vec_awiroh_Tuple3_iroh_unstable_net_report_Probe_iroh_RelayUrl_ptr_std_time_Duration ToSys_awiroh_Vec_awiroh_Tuple3_iroh_unstable_net_report_Probe_iroh_RelayUrl_ptr_std_time_Duration((global::AWIroh.UnstableNetReport.Probe, global::AWIroh.RelayUrl, global::System.TimeSpan)[] w, Arena a)
    {
        var p = (awiroh_Tuple3_iroh_unstable_net_report_Probe_iroh_RelayUrl_ptr_std_time_Duration*)a.Alloc((nuint)(sizeof(awiroh_Tuple3_iroh_unstable_net_report_Probe_iroh_RelayUrl_ptr_std_time_Duration) * w.Length));
        for (int i = 0; i < w.Length; i++)
            p[i] = IrohSys.ToSys_awiroh_Tuple3_iroh_unstable_net_report_Probe_iroh_RelayUrl_ptr_std_time_Duration(w[i], a);
        return new awiroh_Vec_awiroh_Tuple3_iroh_unstable_net_report_Probe_iroh_RelayUrl_ptr_std_time_Duration { ptr = p, len = (nuint)w.Length, cap = 0 };
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Tuple2_std_net_SocketAddr_iroh_dns_DnsProtocol
    {
        public std_net_SocketAddr _0;
        public iroh_dns_DnsProtocol _1;
    }

    internal static (global::System.Net.IPEndPoint, global::AWIroh.Dns.DnsProtocol) Take_awiroh_Tuple2_std_net_SocketAddr_iroh_dns_DnsProtocol(ref awiroh_Tuple2_std_net_SocketAddr_iroh_dns_DnsProtocol t)
    {
        return (IrohSys.ToIPEndPoint(t._0), (global::AWIroh.Dns.DnsProtocol)t._1);
    }

    internal static awiroh_Tuple2_std_net_SocketAddr_iroh_dns_DnsProtocol ToSys_awiroh_Tuple2_std_net_SocketAddr_iroh_dns_DnsProtocol((global::System.Net.IPEndPoint, global::AWIroh.Dns.DnsProtocol) w, Arena a)
    {
        return new awiroh_Tuple2_std_net_SocketAddr_iroh_dns_DnsProtocol { _0 = IrohSys.FromIPEndPoint(w.Item1), _1 = (IrohSys.iroh_dns_DnsProtocol)w.Item2 };
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Vec_awiroh_Tuple2_std_net_SocketAddr_iroh_dns_DnsProtocol
    {
        public awiroh_Tuple2_std_net_SocketAddr_iroh_dns_DnsProtocol* ptr;
        public nuint len;
        public nuint cap;
    }

    internal static (global::System.Net.IPEndPoint, global::AWIroh.Dns.DnsProtocol)[] Take_awiroh_Vec_awiroh_Tuple2_std_net_SocketAddr_iroh_dns_DnsProtocol(ref awiroh_Vec_awiroh_Tuple2_std_net_SocketAddr_iroh_dns_DnsProtocol v)
    {
        var r = new (global::System.Net.IPEndPoint, global::AWIroh.Dns.DnsProtocol)[(int)v.len];
        for (int i = 0; i < r.Length; i++)
            r[i] = IrohSys.Take_awiroh_Tuple2_std_net_SocketAddr_iroh_dns_DnsProtocol(ref v.ptr[i]);
        return r;
    }

    internal static awiroh_Vec_awiroh_Tuple2_std_net_SocketAddr_iroh_dns_DnsProtocol ToSys_awiroh_Vec_awiroh_Tuple2_std_net_SocketAddr_iroh_dns_DnsProtocol((global::System.Net.IPEndPoint, global::AWIroh.Dns.DnsProtocol)[] w, Arena a)
    {
        var p = (awiroh_Tuple2_std_net_SocketAddr_iroh_dns_DnsProtocol*)a.Alloc((nuint)(sizeof(awiroh_Tuple2_std_net_SocketAddr_iroh_dns_DnsProtocol) * w.Length));
        for (int i = 0; i < w.Length; i++)
            p[i] = IrohSys.ToSys_awiroh_Tuple2_std_net_SocketAddr_iroh_dns_DnsProtocol(w[i], a);
        return new awiroh_Vec_awiroh_Tuple2_std_net_SocketAddr_iroh_dns_DnsProtocol { ptr = p, len = (nuint)w.Length, cap = 0 };
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Vec_iroh_dns_NameserverConfig_ptr
    {
        public iroh_dns_NameserverConfig** ptr;
        public nuint len;
        public nuint cap;
    }

    internal static global::AWIroh.Dns.NameserverConfig[] Take_awiroh_Vec_iroh_dns_NameserverConfig_ptr(ref awiroh_Vec_iroh_dns_NameserverConfig_ptr v)
    {
        var r = new global::AWIroh.Dns.NameserverConfig[(int)v.len];
        for (int i = 0; i < r.Length; i++)
            r[i] = global::AWIroh.Dns.NameserverConfig.Take(ref v.ptr[i]);
        return r;
    }

    internal static awiroh_Vec_iroh_dns_NameserverConfig_ptr ToSys_awiroh_Vec_iroh_dns_NameserverConfig_ptr(global::AWIroh.Dns.NameserverConfig[] w, Arena a)
    {
        var p = (iroh_dns_NameserverConfig**)a.Alloc((nuint)(sizeof(iroh_dns_NameserverConfig*) * w.Length));
        for (int i = 0; i < w.Length; i++)
            p[i] = a.Keep(w[i]).Ptr;
        return new awiroh_Vec_iroh_dns_NameserverConfig_ptr { ptr = p, len = (nuint)w.Length, cap = 0 };
    }

    public enum awiroh_Result_awiroh_Vec_iroh_dns_TxtRecordData_ptr_iroh_dns_DnsError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_awiroh_Vec_iroh_dns_TxtRecordData_ptr_iroh_dns_DnsError_Union
    {
        [FieldOffset(0)] public awiroh_Vec_iroh_dns_TxtRecordData_ptr Ok;
        [FieldOffset(0)] public iroh_dns_DnsError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_awiroh_Vec_iroh_dns_TxtRecordData_ptr_iroh_dns_DnsError
    {
        public awiroh_Result_awiroh_Vec_iroh_dns_TxtRecordData_ptr_iroh_dns_DnsError_Tag tag;
        public awiroh_Result_awiroh_Vec_iroh_dns_TxtRecordData_ptr_iroh_dns_DnsError_Union u;
    }

    internal static global::AWIroh.Dns.TxtRecordData[] Take_awiroh_Result_awiroh_Vec_iroh_dns_TxtRecordData_ptr_iroh_dns_DnsError(ref awiroh_Result_awiroh_Vec_iroh_dns_TxtRecordData_ptr_iroh_dns_DnsError r)
    {
        if (r.tag == awiroh_Result_awiroh_Vec_iroh_dns_TxtRecordData_ptr_iroh_dns_DnsError_Tag.Err)
        {
            var e = global::AWIroh.Dns.DnsError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return IrohSys.Take_awiroh_Vec_iroh_dns_TxtRecordData_ptr(ref r.u.Ok);
    }

    public enum awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_DnsError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_DnsError_Union
    {
        [FieldOffset(0)] public awiroh_Vec_std_net_IpAddr Ok;
        [FieldOffset(0)] public iroh_dns_DnsError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_DnsError
    {
        public awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_DnsError_Tag tag;
        public awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_DnsError_Union u;
    }

    internal static global::System.Net.IPAddress[] Take_awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_DnsError(ref awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_DnsError r)
    {
        if (r.tag == awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_DnsError_Tag.Err)
        {
            var e = global::AWIroh.Dns.DnsError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return IrohSys.Take_awiroh_Vec_std_net_IpAddr(ref r.u.Ok);
    }

    public enum awiroh_Result_std_net_IpAddr_iroh_dns_DnsError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_std_net_IpAddr_iroh_dns_DnsError_Union
    {
        [FieldOffset(0)] public std_net_IpAddr Ok;
        [FieldOffset(0)] public iroh_dns_DnsError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_std_net_IpAddr_iroh_dns_DnsError
    {
        public awiroh_Result_std_net_IpAddr_iroh_dns_DnsError_Tag tag;
        public awiroh_Result_std_net_IpAddr_iroh_dns_DnsError_Union u;
    }

    internal static global::System.Net.IPAddress Take_awiroh_Result_std_net_IpAddr_iroh_dns_DnsError(ref awiroh_Result_std_net_IpAddr_iroh_dns_DnsError r)
    {
        if (r.tag == awiroh_Result_std_net_IpAddr_iroh_dns_DnsError_Tag.Err)
        {
            var e = global::AWIroh.Dns.DnsError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return IrohSys.ToIPAddress(r.u.Ok);
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Option_awiroh_Result_std_net_IpAddr_iroh_dns_DnsError
    {
        public bool is_some;
        public awiroh_Result_std_net_IpAddr_iroh_dns_DnsError value;
    }

    internal static global::System.Net.IPAddress? Take_awiroh_Option_awiroh_Result_std_net_IpAddr_iroh_dns_DnsError(ref awiroh_Option_awiroh_Result_std_net_IpAddr_iroh_dns_DnsError o)
    {
        return o.is_some ? IrohSys.Take_awiroh_Result_std_net_IpAddr_iroh_dns_DnsError(ref o.value) : null;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Vec_ulong
    {
        public ulong* ptr;
        public nuint len;
        public nuint cap;
    }

    internal static ulong[] Take_awiroh_Vec_ulong(ref awiroh_Vec_ulong v)
    {
        var r = new ulong[(int)v.len];
        for (int i = 0; i < r.Length; i++)
            r[i] = v.ptr[i];
        return r;
    }

    internal static awiroh_Vec_ulong ToSys_awiroh_Vec_ulong(ulong[] w, Arena a)
    {
        var p = (ulong*)a.Alloc((nuint)(sizeof(ulong) * w.Length));
        for (int i = 0; i < w.Length; i++)
            p[i] = w[i];
        return new awiroh_Vec_ulong { ptr = p, len = (nuint)w.Length, cap = 0 };
    }

    public enum awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_StaggeredError_ptr_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_StaggeredError_ptr_Union
    {
        [FieldOffset(0)] public awiroh_Vec_std_net_IpAddr Ok;
        [FieldOffset(0)] public iroh_dns_StaggeredError* Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_StaggeredError_ptr
    {
        public awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_StaggeredError_ptr_Tag tag;
        public awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_StaggeredError_ptr_Union u;
    }

    internal static global::System.Net.IPAddress[] Take_awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_StaggeredError_ptr(ref awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_StaggeredError_ptr r)
    {
        if (r.tag == awiroh_Result_awiroh_Vec_std_net_IpAddr_iroh_dns_StaggeredError_ptr_Tag.Err)
        {
            var e = global::AWIroh.Dns.StaggeredError.Take(ref r.u.Err);
            throw new global::AWIroh.IrohException<global::AWIroh.Dns.StaggeredError>(e, e.ToString()!);
        }
        return IrohSys.Take_awiroh_Vec_std_net_IpAddr(ref r.u.Ok);
    }

    public enum awiroh_Result_iroh_endpoint_info_EndpointInfo_iroh_dns_LookupError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_endpoint_info_EndpointInfo_iroh_dns_LookupError_Union
    {
        [FieldOffset(0)] public iroh_endpoint_info_EndpointInfo Ok;
        [FieldOffset(0)] public iroh_dns_LookupError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_endpoint_info_EndpointInfo_iroh_dns_LookupError
    {
        public awiroh_Result_iroh_endpoint_info_EndpointInfo_iroh_dns_LookupError_Tag tag;
        public awiroh_Result_iroh_endpoint_info_EndpointInfo_iroh_dns_LookupError_Union u;
    }

    internal static global::AWIroh.EndpointInfo.EndpointInfo Take_awiroh_Result_iroh_endpoint_info_EndpointInfo_iroh_dns_LookupError(ref awiroh_Result_iroh_endpoint_info_EndpointInfo_iroh_dns_LookupError r)
    {
        if (r.tag == awiroh_Result_iroh_endpoint_info_EndpointInfo_iroh_dns_LookupError_Tag.Err)
        {
            var e = global::AWIroh.Dns.LookupError.Take(ref r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return global::AWIroh.EndpointInfo.EndpointInfo.Take(ref r.u.Ok);
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Vec_awiroh_String
    {
        public awiroh_String* ptr;
        public nuint len;
        public nuint cap;
    }

    internal static string[] Take_awiroh_Vec_awiroh_String(ref awiroh_Vec_awiroh_String v)
    {
        var r = new string[(int)v.len];
        for (int i = 0; i < r.Length; i++)
            r[i] = IrohSys.ToManagedString(v.ptr[i]);
        return r;
    }

    internal static awiroh_Vec_awiroh_String ToSys_awiroh_Vec_awiroh_String(string[] w, Arena a)
    {
        var p = (awiroh_String*)a.Alloc((nuint)(sizeof(awiroh_String) * w.Length));
        for (int i = 0; i < w.Length; i++)
            p[i] = a.String(w[i]);
        return new awiroh_Vec_awiroh_String { ptr = p, len = (nuint)w.Length, cap = 0 };
    }

    public enum awiroh_Result_iroh_SecretKey_ptr_iroh_KeyParsingError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_SecretKey_ptr_iroh_KeyParsingError_Union
    {
        [FieldOffset(0)] public iroh_SecretKey* Ok;
        [FieldOffset(0)] public iroh_KeyParsingError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_SecretKey_ptr_iroh_KeyParsingError
    {
        public awiroh_Result_iroh_SecretKey_ptr_iroh_KeyParsingError_Tag tag;
        public awiroh_Result_iroh_SecretKey_ptr_iroh_KeyParsingError_Union u;
    }

    internal static global::AWIroh.SecretKey Take_awiroh_Result_iroh_SecretKey_ptr_iroh_KeyParsingError(ref awiroh_Result_iroh_SecretKey_ptr_iroh_KeyParsingError r)
    {
        if (r.tag == awiroh_Result_iroh_SecretKey_ptr_iroh_KeyParsingError_Tag.Err)
        {
            var e = new global::AWIroh.KeyParsingError(r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return global::AWIroh.SecretKey.Take(ref r.u.Ok);
    }

    public enum awiroh_Result_iroh_RelayUrl_ptr_iroh_RelayUrlParseError_ptr_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_RelayUrl_ptr_iroh_RelayUrlParseError_ptr_Union
    {
        [FieldOffset(0)] public iroh_RelayUrl* Ok;
        [FieldOffset(0)] public iroh_RelayUrlParseError* Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_RelayUrl_ptr_iroh_RelayUrlParseError_ptr
    {
        public awiroh_Result_iroh_RelayUrl_ptr_iroh_RelayUrlParseError_ptr_Tag tag;
        public awiroh_Result_iroh_RelayUrl_ptr_iroh_RelayUrlParseError_ptr_Union u;
    }

    internal static global::AWIroh.RelayUrl Take_awiroh_Result_iroh_RelayUrl_ptr_iroh_RelayUrlParseError_ptr(ref awiroh_Result_iroh_RelayUrl_ptr_iroh_RelayUrlParseError_ptr r)
    {
        if (r.tag == awiroh_Result_iroh_RelayUrl_ptr_iroh_RelayUrlParseError_ptr_Tag.Err)
        {
            var e = global::AWIroh.RelayUrlParseError.Take(ref r.u.Err);
            throw new global::AWIroh.IrohException<global::AWIroh.RelayUrlParseError>(e, e.ToString()!);
        }
        return global::AWIroh.RelayUrl.Take(ref r.u.Ok);
    }

    public enum awiroh_Result_iroh_RelayMap_ptr_iroh_RelayUrlParseError_ptr_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_RelayMap_ptr_iroh_RelayUrlParseError_ptr_Union
    {
        [FieldOffset(0)] public iroh_RelayMap* Ok;
        [FieldOffset(0)] public iroh_RelayUrlParseError* Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_RelayMap_ptr_iroh_RelayUrlParseError_ptr
    {
        public awiroh_Result_iroh_RelayMap_ptr_iroh_RelayUrlParseError_ptr_Tag tag;
        public awiroh_Result_iroh_RelayMap_ptr_iroh_RelayUrlParseError_ptr_Union u;
    }

    internal static global::AWIroh.RelayMap Take_awiroh_Result_iroh_RelayMap_ptr_iroh_RelayUrlParseError_ptr(ref awiroh_Result_iroh_RelayMap_ptr_iroh_RelayUrlParseError_ptr r)
    {
        if (r.tag == awiroh_Result_iroh_RelayMap_ptr_iroh_RelayUrlParseError_ptr_Tag.Err)
        {
            var e = global::AWIroh.RelayUrlParseError.Take(ref r.u.Err);
            throw new global::AWIroh.IrohException<global::AWIroh.RelayUrlParseError>(e, e.ToString()!);
        }
        return global::AWIroh.RelayMap.Take(ref r.u.Ok);
    }

    public enum awiroh_Result_iroh_CustomAddr_ptr_awiroh_String_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_CustomAddr_ptr_awiroh_String_Union
    {
        [FieldOffset(0)] public iroh_CustomAddr* Ok;
        [FieldOffset(0)] public awiroh_String Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_CustomAddr_ptr_awiroh_String
    {
        public awiroh_Result_iroh_CustomAddr_ptr_awiroh_String_Tag tag;
        public awiroh_Result_iroh_CustomAddr_ptr_awiroh_String_Union u;
    }

    internal static global::AWIroh.CustomAddr Take_awiroh_Result_iroh_CustomAddr_ptr_awiroh_String(ref awiroh_Result_iroh_CustomAddr_ptr_awiroh_String r)
    {
        if (r.tag == awiroh_Result_iroh_CustomAddr_ptr_awiroh_String_Tag.Err)
        {
            var e = IrohSys.ToManagedString(r.u.Err);
            throw new global::AWIroh.IrohException(e);
        }
        return global::AWIroh.CustomAddr.Take(ref r.u.Ok);
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Tuple2_ulong_awiroh_Vec_byte
    {
        public ulong _0;
        public awiroh_Vec_byte _1;
    }

    internal static (ulong, byte[]) Take_awiroh_Tuple2_ulong_awiroh_Vec_byte(ref awiroh_Tuple2_ulong_awiroh_Vec_byte t)
    {
        return (t._0, IrohSys.Take_awiroh_Vec_byte(ref t._1));
    }

    internal static awiroh_Tuple2_ulong_awiroh_Vec_byte ToSys_awiroh_Tuple2_ulong_awiroh_Vec_byte((ulong, byte[]) w, Arena a)
    {
        return new awiroh_Tuple2_ulong_awiroh_Vec_byte { _0 = w.Item1, _1 = IrohSys.ToSys_awiroh_Vec_byte(w.Item2, a) };
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Tuple2_awiroh_String_awiroh_String
    {
        public awiroh_String _0;
        public awiroh_String _1;
    }

    internal static (string, string) Take_awiroh_Tuple2_awiroh_String_awiroh_String(ref awiroh_Tuple2_awiroh_String_awiroh_String t)
    {
        return (IrohSys.ToManagedString(t._0), IrohSys.ToManagedString(t._1));
    }

    internal static awiroh_Tuple2_awiroh_String_awiroh_String ToSys_awiroh_Tuple2_awiroh_String_awiroh_String((string, string) w, Arena a)
    {
        return new awiroh_Tuple2_awiroh_String_awiroh_String { _0 = a.String(w.Item1), _1 = a.String(w.Item2) };
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Vec_awiroh_Tuple2_awiroh_String_awiroh_String
    {
        public awiroh_Tuple2_awiroh_String_awiroh_String* ptr;
        public nuint len;
        public nuint cap;
    }

    internal static (string, string)[] Take_awiroh_Vec_awiroh_Tuple2_awiroh_String_awiroh_String(ref awiroh_Vec_awiroh_Tuple2_awiroh_String_awiroh_String v)
    {
        var r = new (string, string)[(int)v.len];
        for (int i = 0; i < r.Length; i++)
            r[i] = IrohSys.Take_awiroh_Tuple2_awiroh_String_awiroh_String(ref v.ptr[i]);
        return r;
    }

    internal static awiroh_Vec_awiroh_Tuple2_awiroh_String_awiroh_String ToSys_awiroh_Vec_awiroh_Tuple2_awiroh_String_awiroh_String((string, string)[] w, Arena a)
    {
        var p = (awiroh_Tuple2_awiroh_String_awiroh_String*)a.Alloc((nuint)(sizeof(awiroh_Tuple2_awiroh_String_awiroh_String) * w.Length));
        for (int i = 0; i < w.Length; i++)
            p[i] = IrohSys.ToSys_awiroh_Tuple2_awiroh_String_awiroh_String(w[i], a);
        return new awiroh_Vec_awiroh_Tuple2_awiroh_String_awiroh_String { ptr = p, len = (nuint)w.Length, cap = 0 };
    }

    public enum awiroh_Result_iroh_PublicKey_iroh_KeyParsingError_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_PublicKey_iroh_KeyParsingError_Union
    {
        [FieldOffset(0)] public iroh_PublicKey Ok;
        [FieldOffset(0)] public iroh_KeyParsingError Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_PublicKey_iroh_KeyParsingError
    {
        public awiroh_Result_iroh_PublicKey_iroh_KeyParsingError_Tag tag;
        public awiroh_Result_iroh_PublicKey_iroh_KeyParsingError_Union u;
    }

    internal static global::AWIroh.PublicKey Take_awiroh_Result_iroh_PublicKey_iroh_KeyParsingError(ref awiroh_Result_iroh_PublicKey_iroh_KeyParsingError r)
    {
        if (r.tag == awiroh_Result_iroh_PublicKey_iroh_KeyParsingError_Tag.Err)
        {
            var e = new global::AWIroh.KeyParsingError(r.u.Err);
            throw global::AWIroh.IrohException.From(e);
        }
        return new global::AWIroh.PublicKey(r.u.Ok);
    }

    public enum awiroh_Result_awiroh_Unit_iroh_SignatureError_ptr_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_awiroh_Unit_iroh_SignatureError_ptr_Union
    {
        [FieldOffset(0)] public awiroh_Unit Ok;
        [FieldOffset(0)] public iroh_SignatureError* Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_awiroh_Unit_iroh_SignatureError_ptr
    {
        public awiroh_Result_awiroh_Unit_iroh_SignatureError_ptr_Tag tag;
        public awiroh_Result_awiroh_Unit_iroh_SignatureError_ptr_Union u;
    }

    internal static void Take_awiroh_Result_awiroh_Unit_iroh_SignatureError_ptr(ref awiroh_Result_awiroh_Unit_iroh_SignatureError_ptr r)
    {
        if (r.tag == awiroh_Result_awiroh_Unit_iroh_SignatureError_ptr_Tag.Err)
        {
            var e = global::AWIroh.SignatureError.Take(ref r.u.Err);
            throw new global::AWIroh.IrohException<global::AWIroh.SignatureError>(e, e.ToString()!);
        }
    }

    public enum awiroh_Result_iroh_endpoint_VarInt_iroh_endpoint_VarIntBoundsExceeded_ptr_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_endpoint_VarInt_iroh_endpoint_VarIntBoundsExceeded_ptr_Union
    {
        [FieldOffset(0)] public iroh_endpoint_VarInt Ok;
        [FieldOffset(0)] public iroh_endpoint_VarIntBoundsExceeded* Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_endpoint_VarInt_iroh_endpoint_VarIntBoundsExceeded_ptr
    {
        public awiroh_Result_iroh_endpoint_VarInt_iroh_endpoint_VarIntBoundsExceeded_ptr_Tag tag;
        public awiroh_Result_iroh_endpoint_VarInt_iroh_endpoint_VarIntBoundsExceeded_ptr_Union u;
    }

    internal static global::AWIroh.Endpoint.VarInt Take_awiroh_Result_iroh_endpoint_VarInt_iroh_endpoint_VarIntBoundsExceeded_ptr(ref awiroh_Result_iroh_endpoint_VarInt_iroh_endpoint_VarIntBoundsExceeded_ptr r)
    {
        if (r.tag == awiroh_Result_iroh_endpoint_VarInt_iroh_endpoint_VarIntBoundsExceeded_ptr_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.VarIntBoundsExceeded.Take(ref r.u.Err);
            throw new global::AWIroh.IrohException<global::AWIroh.Endpoint.VarIntBoundsExceeded>(e, e.ToString()!);
        }
        return new global::AWIroh.Endpoint.VarInt(r.u.Ok);
    }

    public enum awiroh_Result_iroh_endpoint_IdleTimeout_iroh_endpoint_VarIntBoundsExceeded_ptr_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_endpoint_IdleTimeout_iroh_endpoint_VarIntBoundsExceeded_ptr_Union
    {
        [FieldOffset(0)] public iroh_endpoint_IdleTimeout Ok;
        [FieldOffset(0)] public iroh_endpoint_VarIntBoundsExceeded* Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_endpoint_IdleTimeout_iroh_endpoint_VarIntBoundsExceeded_ptr
    {
        public awiroh_Result_iroh_endpoint_IdleTimeout_iroh_endpoint_VarIntBoundsExceeded_ptr_Tag tag;
        public awiroh_Result_iroh_endpoint_IdleTimeout_iroh_endpoint_VarIntBoundsExceeded_ptr_Union u;
    }

    internal static global::AWIroh.Endpoint.IdleTimeout Take_awiroh_Result_iroh_endpoint_IdleTimeout_iroh_endpoint_VarIntBoundsExceeded_ptr(ref awiroh_Result_iroh_endpoint_IdleTimeout_iroh_endpoint_VarIntBoundsExceeded_ptr r)
    {
        if (r.tag == awiroh_Result_iroh_endpoint_IdleTimeout_iroh_endpoint_VarIntBoundsExceeded_ptr_Tag.Err)
        {
            var e = global::AWIroh.Endpoint.VarIntBoundsExceeded.Take(ref r.u.Err);
            throw new global::AWIroh.IrohException<global::AWIroh.Endpoint.VarIntBoundsExceeded>(e, e.ToString()!);
        }
        return new global::AWIroh.Endpoint.IdleTimeout(r.u.Ok);
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Vec_iroh_RelayProtocolVersion
    {
        public iroh_RelayProtocolVersion* ptr;
        public nuint len;
        public nuint cap;
    }

    internal static global::AWIroh.RelayProtocolVersion[] Take_awiroh_Vec_iroh_RelayProtocolVersion(ref awiroh_Vec_iroh_RelayProtocolVersion v)
    {
        var r = new global::AWIroh.RelayProtocolVersion[(int)v.len];
        for (int i = 0; i < r.Length; i++)
            r[i] = (global::AWIroh.RelayProtocolVersion)v.ptr[i];
        return r;
    }

    internal static awiroh_Vec_iroh_RelayProtocolVersion ToSys_awiroh_Vec_iroh_RelayProtocolVersion(global::AWIroh.RelayProtocolVersion[] w, Arena a)
    {
        var p = (iroh_RelayProtocolVersion*)a.Alloc((nuint)(sizeof(iroh_RelayProtocolVersion) * w.Length));
        for (int i = 0; i < w.Length; i++)
            p[i] = (IrohSys.iroh_RelayProtocolVersion)w[i];
        return new awiroh_Vec_iroh_RelayProtocolVersion { ptr = p, len = (nuint)w.Length, cap = 0 };
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct awiroh_Option_iroh_RelayProtocolVersion
    {
        public bool is_some;
        public iroh_RelayProtocolVersion value;
    }

    internal static global::AWIroh.RelayProtocolVersion? Take_awiroh_Option_iroh_RelayProtocolVersion(ref awiroh_Option_iroh_RelayProtocolVersion o)
    {
        return o.is_some ? (global::AWIroh.RelayProtocolVersion)o.value : null;
    }

    internal static awiroh_Option_iroh_RelayProtocolVersion ToSys_awiroh_Option_iroh_RelayProtocolVersion(global::AWIroh.RelayProtocolVersion? w, Arena a)
    {
        return w is { } v ? new awiroh_Option_iroh_RelayProtocolVersion { is_some = true, value = (IrohSys.iroh_RelayProtocolVersion)v } : default;
    }

    public enum awiroh_Result_iroh_EndpointAddr_awiroh_String_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_iroh_EndpointAddr_awiroh_String_Union
    {
        [FieldOffset(0)] public iroh_EndpointAddr Ok;
        [FieldOffset(0)] public awiroh_String Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_iroh_EndpointAddr_awiroh_String
    {
        public awiroh_Result_iroh_EndpointAddr_awiroh_String_Tag tag;
        public awiroh_Result_iroh_EndpointAddr_awiroh_String_Union u;
    }

    internal static global::AWIroh.EndpointAddr Take_awiroh_Result_iroh_EndpointAddr_awiroh_String(ref awiroh_Result_iroh_EndpointAddr_awiroh_String r)
    {
        if (r.tag == awiroh_Result_iroh_EndpointAddr_awiroh_String_Tag.Err)
        {
            var e = IrohSys.ToManagedString(r.u.Err);
            throw new global::AWIroh.IrohException(e);
        }
        return global::AWIroh.EndpointAddr.Take(ref r.u.Ok);
    }

    public enum awiroh_Result_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_awiroh_String_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_awiroh_String_Union
    {
        [FieldOffset(0)] public awiroh_Vec_iroh_endpoint_RelayStatus_ptr Ok;
        [FieldOffset(0)] public awiroh_String Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_awiroh_String
    {
        public awiroh_Result_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_awiroh_String_Tag tag;
        public awiroh_Result_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_awiroh_String_Union u;
    }

    internal static global::AWIroh.Endpoint.RelayStatus[] Take_awiroh_Result_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_awiroh_String(ref awiroh_Result_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_awiroh_String r)
    {
        if (r.tag == awiroh_Result_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_awiroh_String_Tag.Err)
        {
            var e = IrohSys.ToManagedString(r.u.Err);
            throw new global::AWIroh.IrohException(e);
        }
        return IrohSys.Take_awiroh_Vec_iroh_endpoint_RelayStatus_ptr(ref r.u.Ok);
    }

    public enum awiroh_Result_awiroh_Option_iroh_unstable_net_report_NetReport_awiroh_String_Tag : uint
    {
        Ok,
        Err,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct awiroh_Result_awiroh_Option_iroh_unstable_net_report_NetReport_awiroh_String_Union
    {
        [FieldOffset(0)] public awiroh_Option_iroh_unstable_net_report_NetReport Ok;
        [FieldOffset(0)] public awiroh_String Err;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Result_awiroh_Option_iroh_unstable_net_report_NetReport_awiroh_String
    {
        public awiroh_Result_awiroh_Option_iroh_unstable_net_report_NetReport_awiroh_String_Tag tag;
        public awiroh_Result_awiroh_Option_iroh_unstable_net_report_NetReport_awiroh_String_Union u;
    }

    internal static global::AWIroh.UnstableNetReport.NetReport? Take_awiroh_Result_awiroh_Option_iroh_unstable_net_report_NetReport_awiroh_String(ref awiroh_Result_awiroh_Option_iroh_unstable_net_report_NetReport_awiroh_String r)
    {
        if (r.tag == awiroh_Result_awiroh_Option_iroh_unstable_net_report_NetReport_awiroh_String_Tag.Err)
        {
            var e = IrohSys.ToManagedString(r.u.Err);
            throw new global::AWIroh.IrohException(e);
        }
        return IrohSys.Take_awiroh_Option_iroh_unstable_net_report_NetReport(ref r.u.Ok);
    }
}
