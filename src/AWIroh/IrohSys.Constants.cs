namespace AWIroh;

#pragma warning disable CA1707
#pragma warning disable CA2211
#pragma warning disable CS1591
#pragma warning disable IDE1006

public abstract unsafe partial class IrohSys
{
    /// <summary>
    /// The n0 address lookup DNS origin, for production.
    /// </summary>
    public const string iroh_dns_N0_DNS_ENDPOINT_ORIGIN_PROD = "dns.iroh.link.";

    /// <summary>
    /// The n0 address lookup DNS origin, for testing.
    /// </summary>
    public const string iroh_dns_N0_DNS_ENDPOINT_ORIGIN_STAGING = "staging-dns.iroh.link.";

    /// <summary>
    /// The production pkarr relay run by <see href="https://n0.computer">number 0</see>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This server is both a pkarr relay server as well as a DNS resolver, see the module documentation.  However it does not interact with the Mainline DHT, so is a more central service.  It is a reliable service to use for address lookup.
    /// </para>
    /// </remarks>
    public const string iroh_address_lookup_pkarr_N0_DNS_PKARR_RELAY_PROD = "https://dns.iroh.link/pkarr";

    /// <summary>
    /// The testing pkarr relay run by <see href="https://n0.computer">number 0</see>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This server operates similarly to <c>N0_DNS_PKARR_RELAY_PROD</c> but is not as reliable. It is meant for more experimental use and testing purposes.
    /// </para>
    /// </remarks>
    public const string iroh_address_lookup_pkarr_N0_DNS_PKARR_RELAY_STAGING = "https://staging-dns.iroh.link/pkarr";

    /// <summary>
    /// Default TTL for the records in the pkarr signed packet.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The Time To Live (TTL) tells DNS caches how long to store a record. It is ignored by the <c>iroh-dns-server</c>, e.g. as running on <c>N0_DNS_PKARR_RELAY_PROD</c>, as the home server keeps the records for the domain. When using the pkarr relay no DNS is involved and the setting is ignored.
    /// </para>
    /// </remarks>
    public const uint iroh_address_lookup_pkarr_DEFAULT_PKARR_TTL = 30;

    /// <summary>
    /// Interval in which to republish the endpoint info even if unchanged: 5 minutes.
    /// </summary>
    public static readonly std_time_Duration iroh_address_lookup_pkarr_DEFAULT_REPUBLISH_INTERVAL = new std_time_Duration { secs = 300, nanos = 0 };

    /// <summary>
    /// Hostname of the default NA east relay.
    /// </summary>
    public const string iroh_defaults_prod_NA_EAST_RELAY_HOSTNAME = "use1-1.relay.n0.iroh.link.";

    /// <summary>
    /// Hostname of the default NA west relay.
    /// </summary>
    public const string iroh_defaults_prod_NA_WEST_RELAY_HOSTNAME = "usw1-1.relay.n0.iroh.link.";

    /// <summary>
    /// Hostname of the default EU relay.
    /// </summary>
    public const string iroh_defaults_prod_EU_RELAY_HOSTNAME = "euc1-1.relay.n0.iroh.link.";

    /// <summary>
    /// Hostname of the default Asia-Pacific relay.
    /// </summary>
    public const string iroh_defaults_prod_AP_RELAY_HOSTNAME = "aps1-1.relay.n0.iroh.link.";

    /// <summary>
    /// Hostname of the default NA relay.
    /// </summary>
    public const string iroh_defaults_staging_NA_EAST_RELAY_HOSTNAME = "use1-1.staging-relay.n0.iroh.link.";

    /// <summary>
    /// Hostname of the default EU relay.
    /// </summary>
    public const string iroh_defaults_staging_EU_RELAY_HOSTNAME = "euc1-1.staging-relay.n0.iroh.link.";

    /// <summary>
    /// The default QUIC port used by the Relay server to accept QUIC connections for QUIC address discovery
    /// </summary>
    /// <remarks>
    /// <para>
    /// The port is "QUIC" typed on a phone keypad.
    /// </para>
    /// </remarks>
    public const ushort iroh_defaults_DEFAULT_RELAY_QUIC_PORT = 7842;

    /// <summary>
    /// The default HTTP port used by the Relay server.
    /// </summary>
    public const ushort iroh_defaults_DEFAULT_HTTP_PORT = 80;

    /// <summary>
    /// The default HTTPS port used by the Relay server.
    /// </summary>
    public const ushort iroh_defaults_DEFAULT_HTTPS_PORT = 443;

    /// <summary>
    /// The default metrics port used by the Relay server.
    /// </summary>
    public const ushort iroh_defaults_DEFAULT_METRICS_PORT = 9090;

    /// <summary>
    /// Environment variable to force the use of staging relays.
    /// </summary>
    public const string iroh_endpoint_ENV_FORCE_STAGING_RELAYS = "IROH_FORCE_STAGING_RELAYS";

    /// <summary>
    /// Default DNS query timeout.
    /// </summary>
    public static readonly std_time_Duration iroh_dns_DNS_TIMEOUT = new std_time_Duration { secs = 3, nanos = 0 };

    /// <summary>
    /// The maximum amount of time, in seconds, the net_report will spend gathering a single report.
    /// </summary>
    public const ulong iroh_NET_REPORT_TIMEOUT = 5;

    /// <summary>
    /// The provenance string for this Address Lookup implementation.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is mostly used for debugging information and allows understanding the origin of addressing information used by an iroh <see cref="AWIroh.Endpoint.Endpoint"/>.
    /// </para>
    /// </remarks>
    public const string iroh_address_lookup_memory_MemoryLookup_PROVENANCE = "memory_lookup";

    /// <summary>
    /// The max byte length allowed for user-defined data.
    /// </summary>
    /// <remarks>
    /// <para>
    /// In DNS discovery services, the user-defined data is stored in a TXT record character string, which has a max length of 255 bytes. We need to subtract the <c>user-data=</c> prefix, which leaves 245 bytes for the actual user-defined data.
    /// </para>
    /// </remarks>
    public const nuint iroh_endpoint_info_UserData_MAX_LENGTH = 245;

    /// <summary>
    /// The length of an ed25519 <c>PublicKey</c>, in bytes.
    /// </summary>
    public const nuint iroh_PublicKey_LENGTH = 32;

    /// <summary>
    /// The length of an ed25519 <c>Signature</c>, in bytes.
    /// </summary>
    public const nuint iroh_Signature_LENGTH = 64;

    /// <summary>
    /// The largest representable value
    /// </summary>
    public static readonly iroh_endpoint_VarInt iroh_endpoint_VarInt_MAX = new iroh_endpoint_VarInt { value = 4611686018427387903 };

    /// <summary>
    /// The largest encoded value length
    /// </summary>
    public const nuint iroh_endpoint_VarInt_MAX_SIZE = 8;

    /// <summary>
    /// The maximum path ID allowed.
    /// </summary>
    public static readonly iroh_endpoint_PathId iroh_endpoint_PathId_MAX = new iroh_endpoint_PathId { value = 4294967295 };

    /// <summary>
    /// The 0 path id.
    /// </summary>
    public static readonly iroh_endpoint_PathId iroh_endpoint_PathId_ZERO = new iroh_endpoint_PathId { value = 0 };

    /// <summary>
    /// the connection is being closed abruptly in the absence of any error
    /// </summary>
    public static readonly iroh_endpoint_TransportErrorCode iroh_endpoint_TransportErrorCode_NO_ERROR = new iroh_endpoint_TransportErrorCode { value = 0 };

    /// <summary>
    /// the endpoint encountered an internal error and cannot continue with the connection
    /// </summary>
    public static readonly iroh_endpoint_TransportErrorCode iroh_endpoint_TransportErrorCode_INTERNAL_ERROR = new iroh_endpoint_TransportErrorCode { value = 1 };

    /// <summary>
    /// the server refused to accept a new connection
    /// </summary>
    public static readonly iroh_endpoint_TransportErrorCode iroh_endpoint_TransportErrorCode_CONNECTION_REFUSED = new iroh_endpoint_TransportErrorCode { value = 2 };

    /// <summary>
    /// received more data than permitted in advertised data limits
    /// </summary>
    public static readonly iroh_endpoint_TransportErrorCode iroh_endpoint_TransportErrorCode_FLOW_CONTROL_ERROR = new iroh_endpoint_TransportErrorCode { value = 3 };

    /// <summary>
    /// received a frame for a stream identifier that exceeded advertised the stream limit for the corresponding stream type
    /// </summary>
    public static readonly iroh_endpoint_TransportErrorCode iroh_endpoint_TransportErrorCode_STREAM_LIMIT_ERROR = new iroh_endpoint_TransportErrorCode { value = 4 };

    /// <summary>
    /// received a frame for a stream that was not in a state that permitted that frame
    /// </summary>
    public static readonly iroh_endpoint_TransportErrorCode iroh_endpoint_TransportErrorCode_STREAM_STATE_ERROR = new iroh_endpoint_TransportErrorCode { value = 5 };

    /// <summary>
    /// received a STREAM frame or a RESET_STREAM frame containing a different final size to the one already established
    /// </summary>
    public static readonly iroh_endpoint_TransportErrorCode iroh_endpoint_TransportErrorCode_FINAL_SIZE_ERROR = new iroh_endpoint_TransportErrorCode { value = 6 };

    /// <summary>
    /// received a frame that was badly formatted
    /// </summary>
    public static readonly iroh_endpoint_TransportErrorCode iroh_endpoint_TransportErrorCode_FRAME_ENCODING_ERROR = new iroh_endpoint_TransportErrorCode { value = 7 };

    /// <summary>
    /// received transport parameters that were badly formatted, included an invalid value, was absent even though it is mandatory, was present though it is forbidden, or is otherwise in error
    /// </summary>
    public static readonly iroh_endpoint_TransportErrorCode iroh_endpoint_TransportErrorCode_TRANSPORT_PARAMETER_ERROR = new iroh_endpoint_TransportErrorCode { value = 8 };

    /// <summary>
    /// the number of connection IDs provided by the peer exceeds the advertised active_connection_id_limit
    /// </summary>
    public static readonly iroh_endpoint_TransportErrorCode iroh_endpoint_TransportErrorCode_CONNECTION_ID_LIMIT_ERROR = new iroh_endpoint_TransportErrorCode { value = 9 };

    /// <summary>
    /// detected an error with protocol compliance that was not covered by more specific error codes
    /// </summary>
    public static readonly iroh_endpoint_TransportErrorCode iroh_endpoint_TransportErrorCode_PROTOCOL_VIOLATION = new iroh_endpoint_TransportErrorCode { value = 10 };

    /// <summary>
    /// received an invalid Retry Token in a client Initial
    /// </summary>
    public static readonly iroh_endpoint_TransportErrorCode iroh_endpoint_TransportErrorCode_INVALID_TOKEN = new iroh_endpoint_TransportErrorCode { value = 11 };

    /// <summary>
    /// the application or application protocol caused the connection to be closed during the handshake
    /// </summary>
    public static readonly iroh_endpoint_TransportErrorCode iroh_endpoint_TransportErrorCode_APPLICATION_ERROR = new iroh_endpoint_TransportErrorCode { value = 12 };

    /// <summary>
    /// received more data in CRYPTO frames than can be buffered
    /// </summary>
    public static readonly iroh_endpoint_TransportErrorCode iroh_endpoint_TransportErrorCode_CRYPTO_BUFFER_EXCEEDED = new iroh_endpoint_TransportErrorCode { value = 13 };

    /// <summary>
    /// key update error
    /// </summary>
    public static readonly iroh_endpoint_TransportErrorCode iroh_endpoint_TransportErrorCode_KEY_UPDATE_ERROR = new iroh_endpoint_TransportErrorCode { value = 14 };

    /// <summary>
    /// the endpoint has reached the confidentiality or integrity limit for the AEAD algorithm
    /// </summary>
    public static readonly iroh_endpoint_TransportErrorCode iroh_endpoint_TransportErrorCode_AEAD_LIMIT_REACHED = new iroh_endpoint_TransportErrorCode { value = 15 };

    /// <summary>
    /// no viable network path exists
    /// </summary>
    public static readonly iroh_endpoint_TransportErrorCode iroh_endpoint_TransportErrorCode_NO_VIABLE_PATH = new iroh_endpoint_TransportErrorCode { value = 16 };

    /// <summary>
    /// Path abandoned at the application's request
    /// </summary>
    public static readonly iroh_endpoint_TransportErrorCode iroh_endpoint_TransportErrorCode_APPLICATION_ABANDON_PATH = new iroh_endpoint_TransportErrorCode { value = 62 };

    /// <summary>
    /// Path abandoned due to resource limitations in the transport
    /// </summary>
    public static readonly iroh_endpoint_TransportErrorCode iroh_endpoint_TransportErrorCode_PATH_RESOURCE_LIMIT_REACHED = new iroh_endpoint_TransportErrorCode { value = 15989 };

    /// <summary>
    /// Path abandoned due to unstable interfaces
    /// </summary>
    public static readonly iroh_endpoint_TransportErrorCode iroh_endpoint_TransportErrorCode_PATH_UNSTABLE_OR_POOR = new iroh_endpoint_TransportErrorCode { value = 15990 };

    /// <summary>
    /// Path abandoned due to no available connection IDs for the path
    /// </summary>
    public static readonly iroh_endpoint_TransportErrorCode iroh_endpoint_TransportErrorCode_NO_CID_AVAILABLE_FOR_PATH = new iroh_endpoint_TransportErrorCode { value = 15991 };

    /// <summary>
    /// All supported protocol versions, in order of preference (newest first).
    /// </summary>
    public static readonly iroh_RelayProtocolVersion[] iroh_RelayProtocolVersion_ALL = { iroh_RelayProtocolVersion.V3, iroh_RelayProtocolVersion.V2, iroh_RelayProtocolVersion.V1 };

    /// <summary>
    /// The oldest supported protocol version.
    /// </summary>
    public const iroh_RelayProtocolVersion iroh_RelayProtocolVersion_OLDEST = iroh_RelayProtocolVersion.V1;
}
