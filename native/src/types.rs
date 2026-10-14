#![allow(non_camel_case_types)]
#![allow(dead_code)]
#![allow(clippy::all)]

use crate::ffi::*;

pub type iroh_tls_CaTlsConfig = iroh::tls::CaTlsConfig;

pub type iroh_address_lookup_dns_DnsAddressLookup = iroh::address_lookup::dns::DnsAddressLookup;

pub type iroh_address_lookup_dns_DnsAddressLookupBuilder = iroh::address_lookup::dns::DnsAddressLookupBuilder;

pub type iroh_address_lookup_memory_MemoryLookup = iroh::address_lookup::memory::MemoryLookup;

pub type iroh_address_lookup_pkarr_PkarrPublisherBuilder = iroh::address_lookup::pkarr::PkarrPublisherBuilder;

pub type iroh_address_lookup_pkarr_PkarrPublisher = iroh::address_lookup::pkarr::PkarrPublisher;

pub type iroh_address_lookup_pkarr_PkarrResolverBuilder = iroh::address_lookup::pkarr::PkarrResolverBuilder;

pub type iroh_address_lookup_pkarr_PkarrResolver = iroh::address_lookup::pkarr::PkarrResolver;

pub type iroh_address_lookup_pkarr_PkarrRelayClient = iroh::address_lookup::pkarr::PkarrRelayClient;

pub type iroh_address_lookup_pkarr_PkarrRelayClientBuilder = iroh::address_lookup::pkarr::PkarrRelayClientBuilder;

pub type iroh_address_lookup_Error = iroh::address_lookup::Error;

pub type iroh_address_lookup_Item = iroh::address_lookup::Item;

pub type iroh_address_lookup_AddressLookupServices = iroh::address_lookup::AddressLookupServices;

pub type iroh_endpoint_info_EndpointData = iroh::endpoint_info::EndpointData;

pub type iroh_endpoint_info_AddrFilter = iroh::endpoint_info::AddrFilter;

pub type iroh_endpoint_info_UserData = iroh::endpoint_info::UserData;

pub type iroh_endpoint_info_MaxLengthExceededError = iroh::endpoint_info::MaxLengthExceededError;

pub type iroh_endpoint_Path = iroh::endpoint::Path<'static>;

pub type iroh_endpoint_PathEventStream = iroh::endpoint::PathEventStream;

pub type iroh_endpoint_PathList = iroh::endpoint::PathList<'static>;

pub type iroh_endpoint_PathListIter = iroh::endpoint::PathListIter<'static>;

pub type iroh_endpoint_PathListStream = iroh::endpoint::PathListStream<'static>;

pub type iroh_endpoint_RemoteInfo = iroh::endpoint::RemoteInfo;

pub type iroh_endpoint_TransportAddrInfo = iroh::endpoint::TransportAddrInfo;

pub type iroh_endpoint_BindOpts = iroh::endpoint::BindOpts;

pub type iroh_endpoint_Accept = iroh::endpoint::Accept<'static>;

pub type iroh_endpoint_Accepting = iroh::endpoint::Accepting;

pub type iroh_endpoint_Connecting = iroh::endpoint::Connecting;

pub type iroh_endpoint_Connection = iroh::endpoint::Connection;

pub type iroh_endpoint_Incoming = iroh::endpoint::Incoming;

pub type iroh_endpoint_RemoteEndpointIdError = iroh::endpoint::RemoteEndpointIdError;

pub type iroh_endpoint_RetryError = iroh::endpoint::RetryError;

pub type iroh_endpoint_WeakConnectionHandle = iroh::endpoint::WeakConnectionHandle;

pub type iroh_endpoint_AcceptBi = iroh::endpoint::AcceptBi<'static>;

pub type iroh_endpoint_AcceptUni = iroh::endpoint::AcceptUni<'static>;

pub type iroh_endpoint_AckFrequencyConfig = iroh::endpoint::AckFrequencyConfig;

pub type iroh_endpoint_ClosedStream = iroh::endpoint::ClosedStream;

pub type iroh_endpoint_CryptoError = iroh::endpoint::CryptoError;

pub type iroh_endpoint_ExportKeyingMaterialError = iroh::endpoint::ExportKeyingMaterialError;

pub type iroh_endpoint_IncomingAlpns = iroh::endpoint::IncomingAlpns;

pub type iroh_endpoint_MtuDiscoveryConfig = iroh::endpoint::MtuDiscoveryConfig;

pub type iroh_endpoint_OpenBi = iroh::endpoint::OpenBi<'static>;

pub type iroh_endpoint_OpenUni = iroh::endpoint::OpenUni<'static>;

pub type iroh_endpoint_QuicTransportConfig = iroh::endpoint::QuicTransportConfig;

pub type iroh_endpoint_QuicTransportConfigBuilder = iroh::endpoint::QuicTransportConfigBuilder;

pub type iroh_endpoint_ReadDatagram = iroh::endpoint::ReadDatagram<'static>;

pub type iroh_endpoint_Stopped = noq::Stopped;

pub type iroh_endpoint_ReadManyDatagrams = iroh::endpoint::ReadManyDatagrams<'static, 'static>;

pub type iroh_endpoint_RecvStream = iroh::endpoint::RecvStream;

pub type iroh_endpoint_RttEstimator = iroh::endpoint::RttEstimator;

pub type iroh_endpoint_SendDatagram = iroh::endpoint::SendDatagram<'static>;

pub type iroh_endpoint_SendStream = iroh::endpoint::SendStream;

pub type iroh_endpoint_ServerConfig = iroh::endpoint::ServerConfig;

pub type iroh_endpoint_ServerConfigBuilder = iroh::endpoint::ServerConfigBuilder;

pub type iroh_endpoint_TokenReuseError = iroh::endpoint::TokenReuseError;

pub type iroh_endpoint_TransportParameters = iroh::endpoint::TransportParameters;

pub type iroh_endpoint_UnorderedRecvStream = iroh::endpoint::UnorderedRecvStream;

pub type iroh_endpoint_UnsupportedVersion = iroh::endpoint::UnsupportedVersion;

pub type iroh_endpoint_ValidationTokenConfig = iroh::endpoint::ValidationTokenConfig;

pub type iroh_endpoint_VarIntBoundsExceeded = iroh::endpoint::VarIntBoundsExceeded;

pub type iroh_endpoint_Builder = iroh::endpoint::Builder;

pub type iroh_endpoint_Endpoint = iroh::endpoint::Endpoint;

pub type iroh_endpoint_ConnectOptions = iroh::endpoint::ConnectOptions;

pub type iroh_endpoint_EndpointClosed = iroh::endpoint::EndpointClosed;

pub type iroh_endpoint_RelayStatus = iroh::endpoint::RelayStatus;

pub type iroh_protocol_Router = iroh::protocol::Router;

pub type iroh_protocol_RouterBuilder = iroh::protocol::RouterBuilder;

pub type iroh_unstable_net_report_RelayLatencies = iroh::unstable_net_report::RelayLatencies;

pub type iroh_dns_StaggeredError = iroh::dns::StaggeredError<iroh::dns::DnsError>;

pub type iroh_dns_Builder = iroh::dns::Builder;

pub type iroh_dns_NameserverConfig = iroh::dns::NameserverConfig;

pub type iroh_dns_DnsResolver = iroh::dns::DnsResolver;

pub type iroh_dns_TxtRecordData = iroh::dns::TxtRecordData;

pub type iroh_SecretKey = iroh::SecretKey;

pub type iroh_RelayUrl = iroh::RelayUrl;

pub type iroh_RelayUrlParseError = iroh::RelayUrlParseError;

pub type iroh_SignatureError = iroh::SignatureError;

pub type iroh_RelayMap = iroh::RelayMap;

pub type iroh_CustomAddr = iroh_base::CustomAddr;

pub type iroh_services_api_secret_ApiSecret = iroh_services::api_secret::ApiSecret;

pub type iroh_services_caps_Caps = iroh_services::caps::Caps;

pub type iroh_services_caps_OpenSshKeyError = iroh_services::caps::OpenSshKeyError;

pub type iroh_services_ClientHost = iroh_services::ClientHost;

pub type iroh_services_ApiToken = iroh_services::ApiToken;

pub type iroh_services_Client = iroh_services::Client;

pub type iroh_services_ClientBuilder = iroh_services::ClientBuilder;

pub type iroh_services_IrohServicesPreset = iroh_services::IrohServicesPreset;

pub type iroh_services_PresetBuilder = iroh_services::PresetBuilder;

pub type iroh_endpoint_CubicConfig = noq_proto::congestion::CubicConfig;

pub type iroh_endpoint_Cubic = noq_proto::congestion::Cubic;

pub type iroh_endpoint_NewRenoConfig = noq_proto::congestion::NewRenoConfig;

pub type iroh_endpoint_NewReno = noq_proto::congestion::NewReno;

pub type iroh_endpoint_Bbr3Config = noq_proto::congestion::Bbr3Config;

pub type iroh_endpoint_Bbr3 = noq_proto::congestion::Bbr3;

#[repr(C)]
pub struct iroh_EndpointAddr {
    pub id: iroh_PublicKey,
    pub addrs: awiroh_Vec<iroh_TransportAddr>,
}

#[repr(C)]
pub struct iroh_RelayConfig {
    pub url: awiroh_Box<iroh_RelayUrl>,
    pub quic: awiroh_Option<iroh_RelayQuicConfig>,
    pub auth_token: awiroh_Option<awiroh_String>,
}

#[repr(C)]
pub struct iroh_RelayQuicConfig {
    pub port: u16,
}

#[repr(C)]
pub struct iroh_endpoint_info_EndpointInfo {
    pub endpoint_id: iroh_PublicKey,
    pub data: awiroh_Box<iroh_endpoint_info_EndpointData>,
}

#[repr(C)]
pub struct iroh_endpoint_DirectAddr {
    pub addr: std_net_SocketAddr,
    pub typ: iroh_endpoint_DirectAddrType,
}

#[repr(C)]
pub struct iroh_endpoint_NetReportConfig {
    pub https_probes: bool,
    pub captive_portal_check: bool,
}

#[repr(C)]
pub struct iroh_endpoint_ApplicationClose {
    pub error_code: iroh_endpoint_VarInt,
    pub reason: awiroh_Vec<u8>,
}

#[repr(C)]
pub struct iroh_endpoint_Chunk {
    pub offset: u64,
    pub bytes: awiroh_Vec<u8>,
}

#[repr(C)]
pub struct iroh_endpoint_Closed {
    pub reason: iroh_endpoint_ConnectionError,
    pub stats: iroh_endpoint_ConnectionStats,
    pub path_stats: awiroh_Vec<awiroh_Tuple2<iroh_endpoint_PathId, iroh_endpoint_PathStats>>,
}

#[repr(C)]
pub struct iroh_endpoint_ConnectionClose {
    pub error_code: iroh_endpoint_TransportErrorCode,
    pub frame_type: iroh_endpoint_MaybeFrame,
    pub reason: awiroh_Vec<u8>,
}

#[repr(C)]
pub struct iroh_endpoint_ConnectionStats {
    pub udp_tx: iroh_endpoint_UdpStats,
    pub udp_rx: iroh_endpoint_UdpStats,
    pub frame_tx: iroh_endpoint_FrameStats,
    pub frame_rx: iroh_endpoint_FrameStats,
    pub sent_packets: u64,
    pub sent_bytes: u64,
    pub lost_packets: u64,
    pub lost_bytes: u64,
}

#[repr(C)]
pub struct iroh_endpoint_ControllerMetrics {
    pub congestion_window: u64,
    pub ssthresh: awiroh_Option<u64>,
    pub pacing_rate: awiroh_Option<u64>,
    pub send_quantum: awiroh_Option<u64>,
    pub bandwidth_estimate: awiroh_Option<u64>,
}

#[repr(C)]
pub struct iroh_endpoint_FrameStats {
    pub acks: u64,
    pub path_acks: u64,
    pub ack_frequency: u64,
    pub crypto: u64,
    pub connection_close: u64,
    pub data_blocked: u64,
    pub datagram: u64,
    pub handshake_done: u8,
    pub immediate_ack: u64,
    pub max_data: u64,
    pub max_stream_data: u64,
    pub max_streams_bidi: u64,
    pub max_streams_uni: u64,
    pub new_connection_id: u64,
    pub path_new_connection_id: u64,
    pub new_token: u64,
    pub path_challenge: u64,
    pub path_response: u64,
    pub ping: u64,
    pub reset_stream: u64,
    pub retire_connection_id: u64,
    pub path_retire_connection_id: u64,
    pub stream_data_blocked: u64,
    pub streams_blocked_bidi: u64,
    pub streams_blocked_uni: u64,
    pub stop_sending: u64,
    pub stream: u64,
    pub observed_addr: u64,
    pub path_abandon: u64,
    pub path_status_available: u64,
    pub path_status_backup: u64,
    pub max_path_id: u64,
    pub paths_blocked: u64,
    pub path_cids_blocked: u64,
    pub add_address: u64,
    pub reach_out: u64,
    pub remove_address: u64,
}

#[repr(C)]
pub struct iroh_endpoint_PathStats {
    pub rtt: std_time_Duration,
    pub udp_tx: iroh_endpoint_UdpStats,
    pub udp_rx: iroh_endpoint_UdpStats,
    pub frame_tx: iroh_endpoint_FrameStats,
    pub frame_rx: iroh_endpoint_FrameStats,
    pub cwnd: u64,
    pub bandwidth_estimate: awiroh_Option<u64>,
    pub congestion_events: u64,
    pub spurious_congestion_events: u64,
    pub sent_packets: u64,
    pub sent_bytes: u64,
    pub lost_packets: u64,
    pub lost_bytes: u64,
    pub sent_plpmtud_probes: u64,
    pub lost_plpmtud_probes: u64,
    pub black_holes_detected: u64,
    pub current_mtu: u16,
}

#[repr(C)]
pub struct iroh_endpoint_UdpStats {
    pub datagrams: u64,
    pub bytes: u64,
    pub ios: u64,
}

#[repr(C)]
pub struct iroh_endpoint_TransportError {
    pub code: iroh_endpoint_TransportErrorCode,
    pub frame: iroh_endpoint_MaybeFrame,
    pub reason: awiroh_String,
    pub crypto: awiroh_Option<awiroh_String>,
}

#[repr(C)]
pub struct iroh_unstable_net_report_NetReport {
    pub udp_v4: bool,
    pub udp_v6: bool,
    pub mapping_varies_by_dest_ipv4: awiroh_Option<bool>,
    pub mapping_varies_by_dest_ipv6: awiroh_Option<bool>,
    pub preferred_relay: awiroh_Box<iroh_RelayUrl>,
    pub relay_latency: awiroh_Box<iroh_unstable_net_report_RelayLatencies>,
    pub global_v4: awiroh_Option<std_net_SocketAddrV4>,
    pub global_v6: awiroh_Option<std_net_SocketAddrV6>,
    pub captive_portal: awiroh_Option<bool>,
}

#[repr(C)]
pub struct iroh_address_lookup_ServiceLabels {
    pub service: awiroh_String,
}

#[repr(C)]
pub struct iroh_metrics_AddressLookupMetrics {
    pub lookups: u64,
    pub lookups_failed: u64,
}

#[repr(C)]
pub struct iroh_metrics_NetReportMetrics {
    pub reports: u64,
    pub reports_full: u64,
    pub portmap_attempts: u64,
    pub portmap_external_address_updated: u64,
}

#[repr(C)]
pub struct iroh_metrics_SocketMetrics {
    pub update_direct_addrs: u64,
    pub send_ipv4: u64,
    pub send_ipv6: u64,
    pub send_relay: u64,
    pub send_relay_queue_full: u64,
    pub recv_data_relay: u64,
    pub recv_data_custom: u64,
    pub recv_data_ipv4: u64,
    pub recv_data_ipv6: u64,
    pub recv_datagrams: u64,
    pub recv_gro_datagrams: u64,
    pub relay_home_change: u64,
    pub relay_conns_success: u64,
    pub relay_conns_failed: u64,
    pub relay_conns_closed: u64,
    pub relay_conns_ratelimited: u64,
    pub holepunch_attempts: u64,
    pub paths_direct: u64,
    pub paths_relay: u64,
    pub paths_custom: u64,
    pub num_conns_direct: u64,
    pub num_conns_opened: u64,
    pub num_conns_closed: u64,
    pub transport_ip_paths_added: u64,
    pub transport_ip_paths_removed: u64,
    pub transport_relay_paths_added: u64,
    pub transport_relay_paths_removed: u64,
    pub transport_custom_paths_added: u64,
    pub transport_custom_paths_removed: u64,
    pub actor_tick_main: u64,
    pub actor_tick_msg: u64,
    pub actor_tick_re_stun: u64,
    pub actor_tick_portmap_changed: u64,
    pub actor_tick_direct_addr_heartbeat: u64,
    pub actor_link_change: u64,
    pub actor_tick_other: u64,
}

#[repr(C)]
pub struct iroh_metrics_EndpointMetrics {
    pub socket: iroh_metrics_SocketMetrics,
    pub net_report: iroh_metrics_NetReportMetrics,
    pub address_lookup: iroh_metrics_AddressLookupMetrics,
}

#[repr(C)]
pub struct iroh_services_net_diagnostics_PortMapProbe {
    pub upnp: bool,
    pub pcp: bool,
    pub nat_pmp: bool,
}

#[repr(C)]
pub struct iroh_services_Pong {
    pub req_id: [u8; 16],
}

#[repr(C)]
pub struct iroh_services_net_diagnostics_DiagnosticsReport {
    pub endpoint_id: iroh_PublicKey,
    pub net_report: awiroh_Option<iroh_unstable_net_report_NetReport>,
    pub direct_addrs: awiroh_Vec<std_net_SocketAddr>,
    pub portmap_probe: awiroh_Option<iroh_services_net_diagnostics_PortMapProbe>,
    pub iroh_version: awiroh_String,
    pub iroh_services_version: awiroh_String,
}

#[repr(C)]
#[derive(Clone, Copy)]
pub struct iroh_PublicKey {
    pub bytes: [u8; 32],
}

#[repr(C)]
#[derive(Clone, Copy)]
pub struct iroh_Signature {
    pub bytes: [u8; 64],
}

#[repr(C)]
#[derive(Clone, Copy)]
pub struct iroh_endpoint_VarInt {
    pub value: u64,
}

#[repr(C)]
#[derive(Clone, Copy)]
pub struct iroh_endpoint_PathId {
    pub value: u32,
}

#[repr(C)]
#[derive(Clone, Copy)]
pub struct iroh_endpoint_StreamId {
    pub value: u64,
}

#[repr(C)]
#[derive(Clone, Copy)]
pub struct iroh_endpoint_TransportErrorCode {
    pub value: u64,
}

#[repr(C)]
#[derive(Clone, Copy)]
pub struct iroh_endpoint_IdleTimeout {
    pub value: iroh_endpoint_VarInt,
}

#[repr(C)]
#[derive(Clone, Copy)]
pub struct iroh_endpoint_StreamInfo {
    pub value: u8,
}

#[repr(C)]
#[derive(Clone, Copy)]
pub struct iroh_endpoint_DatagramInfo {
    pub value: u8,
}

#[repr(u32)]
#[derive(Clone, Copy, PartialEq, Eq)]
pub enum iroh_endpoint_DirectAddrType {
    Unknown,
    Local,
    Qad,
    Portmapped,
    Qad4LocalPort,
    Config,
}

#[repr(u32)]
#[derive(Clone, Copy, PartialEq, Eq)]
pub enum iroh_endpoint_TransportAddrUsage {
    Active,
    Inactive,
}

#[repr(u32)]
#[derive(Clone, Copy, PartialEq, Eq)]
pub enum iroh_endpoint_PortmapperConfig {
    Enabled,
    Disabled,
}

#[repr(u32)]
#[derive(Clone, Copy, PartialEq, Eq)]
pub enum iroh_endpoint_BeforeConnectOutcome {
    Accept,
    Reject,
}

#[repr(u32)]
#[derive(Clone, Copy, PartialEq, Eq)]
pub enum iroh_protocol_IncomingFilterOutcome {
    Accept,
    Retry,
    Reject,
    Ignore,
}

#[repr(u32)]
#[derive(Clone, Copy, PartialEq, Eq)]
pub enum iroh_unstable_net_report_Probe {
    Https,
    QadIpv4,
    QadIpv6,
}

#[repr(u32)]
#[derive(Clone, Copy, PartialEq, Eq)]
pub enum iroh_dns_FallbackMode {
    Never,
    Eager,
    IfSystemEmpty,
    Deferred,
}

#[repr(u32)]
#[derive(Clone, Copy, PartialEq, Eq)]
pub enum iroh_dns_DnsProtocol {
    Udp,
    Tcp,
    Tls,
    Https,
}

#[repr(u32)]
#[derive(Clone, Copy, PartialEq, Eq)]
pub enum iroh_RelayProtocolVersion {
    V1,
    V2,
    V3,
}

#[repr(u32)]
#[derive(Clone, Copy, PartialEq, Eq)]
pub enum iroh_endpoint_Dir {
    Bi = 0,
    Uni = 1,
}

#[repr(u32)]
#[derive(Clone, Copy, PartialEq, Eq)]
pub enum iroh_endpoint_Side {
    Client = 0,
    Server = 1,
}

#[repr(C, u32)]
pub enum iroh_TransportAddr {
    Relay(awiroh_Box<iroh_RelayUrl>),
    Ip(std_net_SocketAddr),
    Custom(awiroh_Box<iroh_CustomAddr>),
}

#[repr(C, u32)]
pub enum iroh_endpoint_RelayMode {
    Disabled,
    Default,
    Staging,
    Custom(awiroh_Box<iroh_RelayMap>),
}

#[repr(C, u32)]
pub enum iroh_endpoint_PathEvent {
    Opened {
        id: iroh_endpoint_PathId,
        remote_addr: iroh_TransportAddr,
        local_addr: iroh_endpoint_LocalTransportAddr,
    },
    Closed {
        id: iroh_endpoint_PathId,
        remote_addr: iroh_TransportAddr,
        local_addr: iroh_endpoint_LocalTransportAddr,
        last_stats: awiroh_Box<iroh_endpoint_PathStats>,
    },
    Selected {
        id: iroh_endpoint_PathId,
        remote_addr: iroh_TransportAddr,
        local_addr: iroh_endpoint_LocalTransportAddr,
    },
    Lagged {
        missed: u64,
    },
}

#[repr(C, u32)]
pub enum iroh_endpoint_LocalTransportAddr {
    Ip(awiroh_Option<std_net_IpAddr>),
    Relay(awiroh_Box<iroh_RelayUrl>),
    Custom(awiroh_Box<iroh_CustomAddr>),
}

#[repr(C, u32)]
pub enum iroh_endpoint_IncomingAddr {
    Ip(std_net_SocketAddr),
    Relay {
        url: awiroh_Box<iroh_RelayUrl>,
        endpoint_id: iroh_PublicKey,
    },
    Custom(awiroh_Box<iroh_CustomAddr>),
}

#[repr(C, u32)]
pub enum iroh_endpoint_AfterHandshakeOutcome {
    Accept,
    Reject {
        error_code: iroh_endpoint_VarInt,
        reason: awiroh_Vec<u8>,
    },
}

#[repr(C, u32)]
pub enum iroh_endpoint_ZeroRttStatus {
    Accepted(awiroh_Box<iroh_endpoint_Connection>),
    Rejected(awiroh_Box<iroh_endpoint_Connection>),
}

#[repr(C, u32)]
pub enum iroh_endpoint_ConnectionError {
    VersionMismatch,
    TransportError(iroh_endpoint_TransportError),
    ConnectionClosed(iroh_endpoint_ConnectionClose),
    ApplicationClosed(iroh_endpoint_ApplicationClose),
    Reset,
    TimedOut,
    LocallyClosed,
    CidsExhausted,
}

#[repr(C, u32)]
pub enum iroh_endpoint_FrameType {
    Padding,
    Ping,
    Ack,
    AckEcn,
    ResetStream,
    StopSending,
    Crypto,
    NewToken,
    Stream(iroh_endpoint_StreamInfo),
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
    Datagram(iroh_endpoint_DatagramInfo),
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

#[repr(C, u32)]
pub enum iroh_endpoint_MaybeFrame {
    None,
    Unknown(u64),
    Known(iroh_endpoint_FrameType),
}

#[repr(C, u32)]
pub enum iroh_endpoint_ReadError {
    Reset(iroh_endpoint_VarInt),
    ConnectionLost(iroh_endpoint_ConnectionError),
    ClosedStream,
    ZeroRttRejected,
}

#[repr(C, u32)]
pub enum iroh_endpoint_ReadExactError {
    FinishedEarly(usize),
    ReadError(iroh_endpoint_ReadError),
}

#[repr(C, u32)]
pub enum iroh_endpoint_ReadToEndError {
    Read(iroh_endpoint_ReadError),
    TooLong,
}

#[repr(C, u32)]
pub enum iroh_endpoint_ResetError {
    ConnectionLost(iroh_endpoint_ConnectionError),
    ZeroRttRejected,
}

#[repr(C, u32)]
pub enum iroh_endpoint_SendDatagramError {
    UnsupportedByPeer,
    Disabled,
    TooLarge,
    ConnectionLost(iroh_endpoint_ConnectionError),
}

#[repr(C, u32)]
pub enum iroh_endpoint_StoppedError {
    ConnectionLost(iroh_endpoint_ConnectionError),
    ZeroRttRejected,
}

#[repr(C, u32)]
pub enum iroh_endpoint_WriteError {
    Stopped(iroh_endpoint_VarInt),
    ConnectionLost(iroh_endpoint_ConnectionError),
    ClosedStream,
    ZeroRttRejected,
}

#[repr(C, u32)]
pub enum iroh_endpoint_QuicConnectError {
    EndpointStopping,
    CidsExhausted,
    InvalidServerName(awiroh_String),
    InvalidRemoteAddress(std_net_SocketAddr),
    NoDefaultClientConfig,
    UnsupportedVersion,
}

#[repr(C, u32)]
pub enum iroh_tls_TlsConfigError {
    CryptoProviderNoInitialCipherSuite {
        source: awiroh_String,
    },
    CryptoProviderIncompatible {
        source: awiroh_String,
    },
}

#[repr(C, u32)]
pub enum iroh_address_lookup_pkarr_PkarrError {
    PublicKey {
        source: iroh_KeyParsingError,
    },
    Verify {
        source: awiroh_String,
    },
    InvalidRelayUrl {
        url: awiroh_Box<iroh_RelayUrl>,
    },
    HttpSend {
        source: awiroh_String,
    },
    HttpRequest {
        status: u16,
    },
    HttpPayload {
        source: awiroh_String,
    },
    Encoding {
        source: awiroh_String,
    },
}

#[repr(C, u32)]
pub enum iroh_address_lookup_ParseError {
    UnexpectedFormat {
        s: awiroh_String,
    },
    AttrFromString {
        key: awiroh_String,
    },
    NumLabels {
        num_labels: usize,
    },
    Utf8 {
        source: awiroh_String,
    },
    NotAnIrohRecord {
        label: awiroh_String,
    },
    DecodingError {
        source: iroh_KeyParsingError,
    },
}

#[repr(C, u32)]
pub enum iroh_address_lookup_AddressLookupBuilderError {
    User {
        provenance: awiroh_String,
        source: awiroh_String,
    },
    EndpointClosed {
        source: iroh_endpoint_EndpointError,
    },
}

#[repr(C, u32)]
pub enum iroh_address_lookup_AddressLookupFailed {
    NoServiceConfigured,
    NoResults {
        errors: awiroh_Vec<awiroh_Box<iroh_address_lookup_Error>>,
    },
}

#[repr(C, u32)]
pub enum iroh_endpoint_BindError {
    Sockets {
        source: awiroh_String,
    },
    CreateQuicEndpoint {
        source: awiroh_String,
    },
    CreateNetmonMonitor {
        source: awiroh_String,
    },
    InvalidTransportConfig,
    InvalidCaRootConfig {
        source: awiroh_String,
    },
    AddressLookup {
        source: iroh_address_lookup_AddressLookupBuilderError,
    },
    InvalidCryptoProvider,
    TlsConfigError {
        source: iroh_tls_TlsConfigError,
    },
}

#[repr(C, u32)]
pub enum iroh_endpoint_InvalidSocketAddr {
    AddrParse {
        source: awiroh_String,
    },
    InvalidPrefixLength,
    Infallible {
        source: awiroh_String,
    },
    DuplicateDefaultAddr,
}

#[repr(C, u32)]
pub enum iroh_endpoint_AlpnError {
    ConnectionError {
        source: iroh_endpoint_ConnectionError,
    },
    Unavailable,
    UnknownHandshake,
}

#[repr(C, u32)]
pub enum iroh_endpoint_AuthenticationError {
    RemoteId {
        source: awiroh_Box<iroh_endpoint_RemoteEndpointIdError>,
    },
    NoAlpn,
}

#[repr(C, u32)]
pub enum iroh_endpoint_ConnectingError {
    ConnectionError {
        source: iroh_endpoint_ConnectionError,
    },
    HandshakeFailure {
        source: iroh_endpoint_AuthenticationError,
    },
    InternalConsistencyError {
        source: awiroh_String,
    },
    LocallyRejected,
}

#[repr(C, u32)]
pub enum iroh_endpoint_ConnectWithOptsError {
    SelfConnect,
    NoAddress {
        source: iroh_address_lookup_AddressLookupFailed,
    },
    Noq {
        source: iroh_endpoint_QuicConnectError,
    },
    InternalConsistencyError {
        source: awiroh_String,
    },
    LocallyRejected,
    EndpointClosed,
    InvalidAlpn,
}

#[repr(C, u32)]
pub enum iroh_endpoint_ConnectError {
    Connect {
        source: iroh_endpoint_ConnectWithOptsError,
    },
    Connecting {
        source: iroh_endpoint_ConnectingError,
    },
    Connection {
        source: iroh_endpoint_ConnectionError,
    },
}

#[repr(u32)]
pub enum iroh_endpoint_EndpointError {
    Closed,
}

#[repr(C, u32)]
pub enum iroh_protocol_AcceptError {
    Connecting {
        source: iroh_endpoint_ConnectingError,
    },
    Connection {
        source: iroh_endpoint_ConnectionError,
    },
    MissingRemoteEndpointId {
        source: awiroh_Box<iroh_endpoint_RemoteEndpointIdError>,
    },
    NotAllowed,
    User {
        source: awiroh_String,
    },
}

#[repr(u32)]
pub enum iroh_KeyParsingError {
    FailedToDecodeHex,
    FailedToDecodeBase32,
    InvalidLength,
    InvalidKeyData,
}

#[repr(C, u32)]
pub enum iroh_dns_DnsError {
    Timeout,
    NoResponse,
    ResolveBoth {
        ipv4: awiroh_Box<iroh_dns_DnsError>,
        ipv6: awiroh_Box<iroh_dns_DnsError>,
    },
    MissingHost,
    Resolve {
        source: awiroh_String,
    },
    InvalidResponse,
    NxDomain,
}

#[repr(C, u32)]
pub enum iroh_dns_LookupError {
    ParseError {
        source: iroh_address_lookup_ParseError,
    },
    LookupFailed {
        source: iroh_dns_DnsError,
    },
}

#[repr(C, u32)]
pub enum iroh_services_PresetError {
    InvalidRelayUrl {
        url: awiroh_String,
        source: awiroh_Box<iroh_RelayUrlParseError>,
    },
    ApiSecretEnv {
        source: iroh_services_api_secret_FromEnvError,
    },
    ApiSecretParse {
        source: awiroh_String,
    },
    MissingApiSecret,
}

#[repr(C, u32)]
pub enum iroh_services_BuildError {
    MissingRemote,
    MissingCapability,
    Unauthorized,
    Remote {
        source: iroh_services_RemoteError,
    },
    InvalidName {
        source: iroh_services_ValidateNameError,
    },
    InvalidGroup {
        source: iroh_services_ValidateNameError,
    },
    InvalidAttributes {
        source: iroh_services_ValidateAttributesError,
    },
    ApiSecretEnv {
        source: iroh_services_api_secret_FromEnvError,
    },
    ApiSecretParse {
        source: awiroh_String,
    },
    SshKey {
        source: awiroh_Box<iroh_services_caps_OpenSshKeyError>,
    },
    SshKeyFile {
        source: awiroh_String,
    },
}

#[repr(C, u32)]
pub enum iroh_services_Error {
    InvalidName {
        source: iroh_services_ValidateNameError,
    },
    InvalidGroup {
        source: iroh_services_ValidateNameError,
    },
    InvalidAttributes {
        source: iroh_services_ValidateAttributesError,
    },
    Remote {
        source: iroh_services_RemoteError,
    },
    Connect {
        source: iroh_endpoint_ConnectError,
    },
    Rpc {
        source: awiroh_String,
    },
    ActorStopped,
}

#[repr(u32)]
pub enum iroh_services_ValidateNameError {
    TooLong,
    TooShort,
}

#[repr(C, u32)]
pub enum iroh_services_api_secret_FromEnvError {
    NotSet,
    Invalid {
        source: awiroh_String,
    },
}

#[repr(C, u32)]
pub enum iroh_services_ValidateAttributesError {
    TooManyEntries,
    InvalidKey {
        source: iroh_services_ValidateNameError,
    },
    ValueTooLong,
}

#[repr(C, u32)]
pub enum iroh_services_RemoteError {
    MissingCapability(awiroh_Box<iroh_services_caps_Caps>),
    AuthError(awiroh_String),
    InternalServerError,
    InvalidInput(awiroh_String),
    RateLimited,
}

pub type iroh_endpoint_DynController = Box<dyn noq_proto::congestion::Controller>;
