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

