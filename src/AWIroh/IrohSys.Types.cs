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

}
