import json, re, sys, os, subprocess
from collections import OrderedDict

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = ROOT
RUSTDOC_TARGET = os.path.join(ROOT, 'build', 'rustdoc')
DOC = os.path.join(RUSTDOC_TARGET, 'doc') + os.sep


def write(path, text):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with open(path, 'w') as f:
        f.write(text)


def mod_pascal(m):
    return ''.join(p[:1].upper() + p[1:] for p in m.split('_') if p)


ROOT_NS = {'iroh_services': 'AWIrohServices'}


def ns_for(mods):
    mods = list(mods)
    root = 'AWIroh'
    if mods and mods[0] in ROOT_NS:
        root = ROOT_NS[mods.pop(0)]
    return '.'.join([root] + [mod_pascal(m) for m in mods])


def mods_of(path):
    segs = list(path)
    return segs[1:-1] if segs[0] == 'iroh' else segs[:-1]


CRATES = ['iroh', 'iroh_base', 'iroh_relay', 'iroh_dns', 'noq', 'noq_proto', 'iroh_services']
ROOTS = ['iroh', 'iroh_services']
J = {n: json.load(open(DOC + n + '.json')) for n in CRATES}


def first(d):
    return next(iter(d.items()))


def canon(crate, item_id):
    d = J[crate]
    it = d['index'].get(str(item_id))
    if it is not None and it['crate_id'] == 0:
        return crate, it
    p = d['paths'].get(str(item_id))
    if p is None:
        return None, None
    ext = crate if p['crate_id'] == 0 else d['external_crates'][str(p['crate_id'])]['name']
    if ext not in J:
        return ext, {'_ext': p}
    e = J[ext]
    for k, v in e['paths'].items():
        if v['crate_id'] == 0 and v['path'] == p['path'] and k in e['index']:
            return ext, e['index'][k]
    return ext, {'_ext': p}


def ext_path(crate, item_id):
    p = J[crate]['paths'].get(str(item_id))
    if p is None:
        return None
    ext = crate if p['crate_id'] == 0 else J[crate]['external_crates'][str(p['crate_id'])]['name']
    return ext, p['path']


REACH = OrderedDict()


def walk(crate, mod_id, path, seen):
    for cid in J[crate]['index'][str(mod_id)]['inner']['module']['items']:
        it = J[crate]['index'].get(str(cid))
        if it is None:
            continue
        k, v = first(it['inner'])
        if k == 'use':
            if v['id'] is None:
                continue
            c2, it2 = canon(crate, v['id'])
            if it2 is None or '_ext' in it2:
                continue
            if v['is_glob']:
                walk(c2, it2['id'], path, seen)
            else:
                visit(c2, it2, path + (v['name'],), seen)
        else:
            visit(crate, it, path + (it['name'],), seen)


def visit(crate, it, path, seen):
    k, _ = first(it['inner'])
    key = (crate, it['id'])
    if k == 'module':
        if key in seen:
            return
        seen.add(key)
        walk(crate, it['id'], path, seen)
    elif k in ('struct', 'enum', 'type_alias'):
        REACH.setdefault(key, []).append(path)


for r in ROOTS:
    walk(r, J[r]['root'], (r,), set())
BYPATH = {}
for key, paths in REACH.items():
    for p in paths:
        BYPATH['::'.join(p)] = key


def item(key):
    return J[key[0]]['index'][str(key[1])]


OPAQUE = '''
iroh::tls::CaTlsConfig
iroh::address_lookup::dns::DnsAddressLookup
iroh::address_lookup::dns::DnsAddressLookupBuilder
iroh::address_lookup::memory::MemoryLookup
iroh::address_lookup::pkarr::PkarrPublisherBuilder
iroh::address_lookup::pkarr::PkarrPublisher
iroh::address_lookup::pkarr::PkarrResolverBuilder
iroh::address_lookup::pkarr::PkarrResolver
iroh::address_lookup::pkarr::PkarrRelayClient
iroh::address_lookup::pkarr::PkarrRelayClientBuilder
iroh::address_lookup::Error
iroh::address_lookup::Item
iroh::address_lookup::AddressLookupServices
iroh::endpoint_info::EndpointData
iroh::endpoint_info::AddrFilter
iroh::endpoint_info::UserData
iroh::endpoint_info::MaxLengthExceededError
iroh::endpoint::Path
iroh::endpoint::PathEventStream
iroh::endpoint::PathList
iroh::endpoint::PathListIter
iroh::endpoint::PathListStream
iroh::endpoint::RemoteInfo
iroh::endpoint::TransportAddrInfo
iroh::endpoint::BindOpts
iroh::endpoint::Accept
iroh::endpoint::Accepting
iroh::endpoint::Connecting
iroh::endpoint::Connection
iroh::endpoint::Incoming
iroh::endpoint::RemoteEndpointIdError
iroh::endpoint::RetryError
iroh::endpoint::WeakConnectionHandle
iroh::endpoint::AcceptBi
iroh::endpoint::AcceptUni
iroh::endpoint::AckFrequencyConfig
iroh::endpoint::ClosedStream
iroh::endpoint::CryptoError
iroh::endpoint::ExportKeyingMaterialError
iroh::endpoint::IncomingAlpns
iroh::endpoint::MtuDiscoveryConfig
iroh::endpoint::OpenBi
iroh::endpoint::OpenUni
iroh::endpoint::QuicTransportConfig
iroh::endpoint::QuicTransportConfigBuilder
iroh::endpoint::ReadDatagram
iroh::endpoint::Stopped
iroh::endpoint::ReadManyDatagrams
iroh::endpoint::RecvStream
iroh::endpoint::RttEstimator
iroh::endpoint::SendDatagram
iroh::endpoint::SendStream
iroh::endpoint::ServerConfig
iroh::endpoint::ServerConfigBuilder
iroh::endpoint::TokenReuseError
iroh::endpoint::TransportParameters
iroh::endpoint::UnorderedRecvStream
iroh::endpoint::UnsupportedVersion
iroh::endpoint::ValidationTokenConfig
iroh::endpoint::VarIntBoundsExceeded
iroh::endpoint::Builder
iroh::endpoint::Endpoint
iroh::endpoint::ConnectOptions
iroh::endpoint::EndpointClosed
iroh::endpoint::RelayStatus
iroh::protocol::Router
iroh::protocol::RouterBuilder
iroh::unstable_net_report::RelayLatencies
iroh::dns::StaggeredError
iroh::dns::Builder
iroh::dns::NameserverConfig
iroh::dns::DnsResolver
iroh::dns::TxtRecordData
iroh::SecretKey
iroh::RelayUrl
iroh::RelayUrlParseError
iroh::SignatureError
iroh::RelayMap
iroh::CustomAddr
iroh_services::api_secret::ApiSecret
iroh_services::caps::Caps
iroh_services::caps::OpenSshKeyError
iroh_services::ClientHost
iroh_services::ApiToken
iroh_services::Client
iroh_services::ClientBuilder
iroh_services::IrohServicesPreset
iroh_services::PresetBuilder
iroh::endpoint::CubicConfig
iroh::endpoint::Cubic
iroh::endpoint::NewRenoConfig
iroh::endpoint::NewReno
iroh::endpoint::Bbr3Config
iroh::endpoint::Bbr3
'''.split()

VALUE = '''
iroh::EndpointAddr
iroh::RelayConfig
iroh::RelayQuicConfig
iroh::endpoint_info::EndpointInfo
iroh::endpoint::DirectAddr
iroh::endpoint::NetReportConfig
iroh::endpoint::ApplicationClose
iroh::endpoint::Chunk
iroh::endpoint::Closed
iroh::endpoint::ConnectionClose
iroh::endpoint::ConnectionStats
iroh::endpoint::ControllerMetrics
iroh::endpoint::FrameStats
iroh::endpoint::PathStats
iroh::endpoint::UdpStats
iroh::endpoint::TransportError
iroh::unstable_net_report::NetReport
iroh::address_lookup::ServiceLabels
iroh::metrics::AddressLookupMetrics
iroh::metrics::NetReportMetrics
iroh::metrics::SocketMetrics
iroh::metrics::EndpointMetrics
iroh_services::net_diagnostics::PortMapProbe
iroh_services::Pong
iroh_services::net_diagnostics::DiagnosticsReport
'''.split()

NEWTYPE = {
    'iroh::PublicKey': [('bytes', '[u8; 32]', 'byte[32]', 'byte[]')],
    'iroh::Signature': [('bytes', '[u8; 64]', 'byte[64]', 'byte[]')],
    'iroh::endpoint::VarInt': [('value', 'u64', 'ulong', 'ulong')],
    'iroh::endpoint::PathId': [('value', 'u32', 'uint', 'uint')],
    'iroh::endpoint::StreamId': [('value', 'u64', 'ulong', 'ulong')],
    'iroh::endpoint::TransportErrorCode': [('value', 'u64', 'ulong', 'ulong')],
    'iroh::endpoint::IdleTimeout': [('value', 'VarInt', None, None)],
    'iroh::endpoint::StreamInfo': [('value', 'u8', 'byte', 'byte')],
    'iroh::endpoint::DatagramInfo': [('value', 'u8', 'byte', 'byte')],
}

CENUM = '''
iroh::endpoint::DirectAddrType
iroh::endpoint::TransportAddrUsage
iroh::endpoint::PortmapperConfig
iroh::endpoint::BeforeConnectOutcome
iroh::protocol::IncomingFilterOutcome
iroh::unstable_net_report::Probe
iroh::dns::FallbackMode
iroh::dns::DnsProtocol
iroh::RelayProtocolVersion
iroh::endpoint::Dir
iroh::endpoint::Side
'''.split()

