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

TAGGED = '''
iroh::TransportAddr
iroh::endpoint::RelayMode
iroh::endpoint::PathEvent
iroh::endpoint::LocalTransportAddr
iroh::endpoint::IncomingAddr
iroh::endpoint::AfterHandshakeOutcome
iroh::endpoint::ZeroRttStatus
iroh::endpoint::ConnectionError
iroh::endpoint::FrameType
iroh::endpoint::MaybeFrame
iroh::endpoint::ReadError
iroh::endpoint::ReadExactError
iroh::endpoint::ReadToEndError
iroh::endpoint::ResetError
iroh::endpoint::SendDatagramError
iroh::endpoint::StoppedError
iroh::endpoint::WriteError
iroh::endpoint::QuicConnectError
iroh::tls::TlsConfigError
iroh::address_lookup::pkarr::PkarrError
iroh::address_lookup::ParseError
iroh::address_lookup::AddressLookupBuilderError
iroh::address_lookup::AddressLookupFailed
iroh::endpoint::BindError
iroh::endpoint::InvalidSocketAddr
iroh::endpoint::AlpnError
iroh::endpoint::AuthenticationError
iroh::endpoint::ConnectingError
iroh::endpoint::ConnectWithOptsError
iroh::endpoint::ConnectError
iroh::endpoint::EndpointError
iroh::protocol::AcceptError
iroh::KeyParsingError
iroh::dns::DnsError
iroh::dns::LookupError
iroh_services::PresetError
iroh_services::BuildError
iroh_services::Error
iroh_services::ValidateNameError
iroh_services::api_secret::FromEnvError
iroh_services::ValidateAttributesError
iroh_services::RemoteError
'''.split()

EXTRA = {
    'iroh::CustomAddr': ('iroh_base', ['iroh_base', 'endpoint_addr', 'CustomAddr']),
    'iroh::RelayQuicConfig': ('iroh_relay', ['iroh_relay', 'relay_map', 'RelayQuicConfig']),
    'iroh::endpoint::MaybeFrame': ('noq_proto', ['noq_proto', 'frame', 'MaybeFrame']),
    'iroh::endpoint::StreamInfo': ('noq_proto', ['noq_proto', 'frame', 'StreamInfo']),
    'iroh::endpoint::DatagramInfo': ('noq_proto', ['noq_proto', 'frame', 'DatagramInfo']),
    'iroh::endpoint::Stopped': ('noq', ['noq', 'send_stream', 'Stopped']),
    'iroh::endpoint::CubicConfig': ('noq_proto', ['noq_proto', 'congestion', 'cubic', 'CubicConfig']),
    'iroh::endpoint::Cubic': ('noq_proto', ['noq_proto', 'congestion', 'cubic', 'Cubic']),
    'iroh::endpoint::NewRenoConfig': ('noq_proto', ['noq_proto', 'congestion', 'new_reno', 'NewRenoConfig']),
    'iroh::endpoint::NewReno': ('noq_proto', ['noq_proto', 'congestion', 'new_reno', 'NewReno']),
    'iroh::endpoint::Bbr3Config': ('noq_proto', ['noq_proto', 'congestion', 'bbr3', 'Bbr3Config']),
    'iroh::endpoint::Bbr3': ('noq_proto', ['noq_proto', 'congestion', 'bbr3', 'Bbr3']),
}
for p, (c, path) in EXTRA.items():
    for k, v in J[c]['paths'].items():
        if v['crate_id'] == 0 and v['path'] == path and k in J[c]['index']:
            BYPATH[p] = (c, int(k))
            break
    else:
        raise SystemExit('extra not found ' + p)


class T:
    def __init__(self, path, kind):
        self.path = path
        self.kind = kind
        self.key = BYPATH[path]
        self.item = item(self.key)
        segs = path.split('::')
        self.name = segs[-1]
        self.mods = mods_of(segs)
        self.sys = '_'.join(segs)
        self.ns = ns_for(self.mods)
        self.wr = 'global::' + self.ns + '.' + self.name
        self.is_error = False
        self.pod = None


TYPES = OrderedDict()
for lst, kind in [(OPAQUE, 'opaque'), (VALUE, 'value'), (list(NEWTYPE), 'newtype'), (CENUM, 'cenum'), (TAGGED, 'tagged')]:
    for p in lst:
        if p in TYPES:
            raise SystemExit('dup ' + p)
        TYPES[p] = T(p, kind)
BYKEY = {}
for t in TYPES.values():
    if t.key in BYKEY:
        raise SystemExit(f'two paths for one type: {t.path} {BYKEY[t.key].path}')
    BYKEY[t.key] = t


class DynT(T):
    def __init__(self, path, rust, trait, docs):
        self.path = path
        self.kind = 'opaque'
        self.key = ('iroh', None)
        self.item = {'docs': docs, 'attrs': [], 'inner': {'struct': {'impls': [], 'generics': {'params': []},
                                                                      'kind': {'plain': {'fields': [], 'has_stripped_fields': True}}}}}
        segs = path.split('::')
        self.name = segs[-1]
        self.mods = mods_of(segs)
        self.sys = '_'.join(segs)
        self.ns = ns_for(self.mods)
        self.wr = 'global::' + self.ns + '.' + self.name
        self.is_error = False
        self.pod = None
        self.rust = rust
        self.dyn_trait = trait


DYN = {
    'iroh::endpoint::DynController': ('Box<dyn noq_proto::congestion::Controller>', 'Controller'),
}
for p, (rust, trait) in DYN.items():
    TYPES[p] = DynT(p, rust, trait, f'A congestion controller implemented in Rust, such as one built by a <see cref="ControllerFactory"/>.')

for t in TYPES.values():
    if t.kind == 'tagged':
        d = J[t.key[0]]['index']
        for vid in t.item['inner']['enum']['variants']:
            if any('#[error(' in str(a) for a in d[str(vid)]['attrs']):
                t.is_error = True


class M:
    def __init__(self, rs, cs, wr, ptr=False, pod=True, err=False, ref=False, fixed=None, conv=None,
                 to=None, frm=None, take=None, tosys=None, iroh=None):
        self.rs, self.cs, self.wr, self.ptr, self.pod, self.err, self.ref = rs, cs, wr, ptr, pod, err, ref
        self.fixed = fixed
        self.conv = conv
        self.box = False
        self.inner = None
        self.to, self.frm, self.take, self.tosys = to, frm, take, tosys
        self.iroh = iroh
        self.opaque = None
        self.byref = False


PRIM = {
    'u8': ('u8', 'byte', 'byte'), 'u16': ('u16', 'ushort', 'ushort'), 'u32': ('u32', 'uint', 'uint'),
    'u64': ('u64', 'ulong', 'ulong'), 'i8': ('i8', 'sbyte', 'sbyte'), 'i16': ('i16', 'short', 'short'),
    'i32': ('i32', 'int', 'int'), 'i64': ('i64', 'long', 'long'), 'usize': ('usize', 'nuint', 'nuint'),
    'isize': ('isize', 'nint', 'nint'), 'bool': ('bool', 'bool', 'bool'), 'f32': ('f32', 'float', 'float'),
    'f64': ('f64', 'double', 'double'),
}

MONO = OrderedDict()


def mono_name(s):
    return s.replace('*', '_ptr').replace('.', '_')


def opt(f, *a):
    return None if f is None else f


def compose(outer, *inner):
    if any(i is None for i in inner):
        return None
    return outer


def m_prim(name):
    if name not in PRIM:
        raise Unmapped(f'primitive {name}')
    r, c, w = PRIM[name]
    return M(r, c, w, conv=(lambda e: e, lambda e: e),
             to=lambda e: e, frm=lambda e: f'*{e}',
             take=lambda e: e, tosys=lambda e, a: e)


def m_string():
    return M('awiroh_String', 'awiroh_String', 'string', pod=False, ref=True,
             to=lambda e: f'awiroh_String::new(String::from({e}))',
             frm=lambda e: f'unsafe {{ ({e}).as_str() }}.to_owned()',
             take=lambda e: f'IrohSys.ToManagedString({e})',
             tosys=lambda e, a: f'{a}.String({e})')


def m_vec(inner, bytes_=False, container='Vec<_>'):
    n = 'awiroh_Vec_' + mono_name(inner.cs)
    MONO[n] = ('vec', inner)
    if bytes_:
        to = lambda e: f'awiroh_Vec::new(Vec::from({e}))'
        frm = lambda e: f'bytes::Bytes::copy_from_slice(unsafe {{ ({e}).as_slice() }})'
    else:
        to = compose(lambda e: f'awiroh_Vec::new(({e}).into_iter().map(|x| {inner.to("x")}).collect())', inner.to)
        frm = None if container == 'slice' else compose(
            lambda e: f'unsafe {{ ({e}).as_slice() }}.iter().map(|x| {inner.frm("x")}).collect::<{container}>()', inner.frm)
    return M(f'awiroh_Vec<{inner.rs}>', n, inner.wr + '[]', pod=False, ref=True, to=to, frm=frm,
             take=lambda e: f'IrohSys.Take_{n}(ref {e})', tosys=lambda e, a: f'IrohSys.ToSys_{n}({e}, {a})')


def m_option(inner):
    if inner.ptr:
        m = M(inner.rs, inner.cs, inner.wr + '?', ptr=True, pod=False, err=inner.err, ref=True)
        m.box, m.inner, m.opaque = inner.box, inner.inner, inner.opaque
        m.to = compose(lambda e: f'match {e} {{ Some(x) => {inner.to("x")}, None => awiroh_Box::null() }}', inner.to)
        m.frm = compose(lambda e: f'if ({e}).is_null() {{ None }} else {{ Some({inner.frm(e)}) }}', inner.frm)
        m.take = lambda e: f'({e} == null ? null : {inner.take(e)})'
        m.tosys = lambda e, a: f'({e} == null ? null : {inner.tosys(e if not inner.box else e, a)})'
        return m
    n = 'awiroh_Option_' + mono_name(inner.cs)
    MONO[n] = ('option', inner)
    conv = None
    if inner.pod and inner.conv:
        tw, ts = inner.conv
        conv = (lambda e, tw=tw: f'({e}.is_some ? {tw(e + ".value")} : null)',
                lambda e, ts=ts, n=n: f'({e} is {{ }} __v ? new IrohSys.{n} {{ is_some = true, value = {ts("__v")} }} : default)')
    m = M(f'awiroh_Option<{inner.rs}>', n, inner.wr + '?', pod=inner.pod, err=inner.err, ref=inner.ref, conv=conv)
    m.to = compose(lambda e: f'awiroh_Option::new(({e}).map(|x| {inner.to("x")}))', inner.to)
    m.frm = compose(lambda e: f'unsafe {{ ({e}).as_option() }}.map(|x| {inner.frm("x")})', inner.frm)
    m.take = lambda e: f'IrohSys.Take_{n}(ref {e})'
    m.tosys = lambda e, a: f'IrohSys.ToSys_{n}({e}, {a})'
    return m


def m_tuple(items):
    n = 'awiroh_Tuple' + str(len(items)) + '_' + '_'.join(mono_name(i.cs) for i in items)
    MONO[n] = ('tuple', items)
    m = M(f'awiroh_Tuple{len(items)}<{", ".join(i.rs for i in items)}>', n,
          '(' + ', '.join(i.wr for i in items) + ')', pod=False, ref=False)
    if all(i.to for i in items):
        names = [f't{i}' for i in range(len(items))]
        m.to = lambda e: (f'{{ let ({", ".join(names)}) = {e}; awiroh_Tuple{len(items)} {{ '
                          + ', '.join(f'_{i}: {it.to(names[i])}' for i, it in enumerate(items)) + ' } }')
    if all(i.frm for i in items):
        m.frm = lambda e: '(' + ', '.join(it.frm(f'&{e}._{i}') for i, it in enumerate(items)) + ')'
    m.take = lambda e: f'IrohSys.Take_{n}(ref {e})'
    m.tosys = lambda e, a: f'IrohSys.ToSys_{n}({e}, {a})'
    return m


def m_std(rs, wr, rto, rfrm, cto, cfrm, pod=True, ref=True):
    return M(rs, rs, wr, pod=pod, ref=ref, conv=(cto, cfrm),
             to=lambda e: f'{rto}({e})', frm=lambda e: f'{rfrm}({e})',
             take=cto, tosys=lambda e, a: cfrm(e))


STD = {
    'SocketAddr': m_std('std_net_SocketAddr', 'global::System.Net.IPEndPoint', 'socket_addr_to_ffi', 'socket_addr_from_ffi',
                        lambda e: f'IrohSys.ToIPEndPoint({e})', lambda e: f'IrohSys.FromIPEndPoint({e})'),
    'SocketAddrV4': m_std('std_net_SocketAddrV4', 'global::System.Net.IPEndPoint', 'socket_addr_v4_to_ffi', 'socket_addr_v4_from_ffi',
                          lambda e: f'IrohSys.ToIPEndPoint({e})', lambda e: f'IrohSys.FromIPEndPointV4({e})'),
    'SocketAddrV6': m_std('std_net_SocketAddrV6', 'global::System.Net.IPEndPoint', 'socket_addr_v6_to_ffi', 'socket_addr_v6_from_ffi',
                          lambda e: f'IrohSys.ToIPEndPoint({e})', lambda e: f'IrohSys.FromIPEndPointV6({e})'),
    'IpAddr': m_std('std_net_IpAddr', 'global::System.Net.IPAddress', 'ip_addr_to_ffi', 'ip_addr_from_ffi',
                    lambda e: f'IrohSys.ToIPAddress({e})', lambda e: f'IrohSys.FromIPAddress({e})'),
    'Ipv4Addr': M('std_net_IpAddr', 'std_net_IpAddr', 'global::System.Net.IPAddress', pod=True, ref=True,
                  conv=(lambda e: f'IrohSys.ToIPAddress({e})', lambda e: f'IrohSys.FromIPAddress({e})'),
                  to=lambda e: f'ip_addr_to_ffi(std::net::IpAddr::V4({e}))', frm=lambda e: f'ipv4_addr_from_ffi({e})',
                  take=lambda e: f'IrohSys.ToIPAddress({e})', tosys=lambda e, a: f'IrohSys.FromIPAddress({e})'),
    'Ipv6Addr': M('std_net_IpAddr', 'std_net_IpAddr', 'global::System.Net.IPAddress', pod=True, ref=True,
                  conv=(lambda e: f'IrohSys.ToIPAddress({e})', lambda e: f'IrohSys.FromIPAddress({e})'),
                  to=lambda e: f'ip_addr_to_ffi(std::net::IpAddr::V6({e}))', frm=lambda e: f'ipv6_addr_from_ffi({e})',
                  take=lambda e: f'IrohSys.ToIPAddress({e})', tosys=lambda e, a: f'IrohSys.FromIPAddress({e})'),
    'Duration': m_std('std_time_Duration', 'global::System.TimeSpan', 'duration_to_ffi', 'duration_from_ffi',
                      lambda e: f'IrohSys.ToTimeSpan({e})', lambda e: f'IrohSys.FromTimeSpan({e})', ref=False),
    'Instant': m_std('std_time_Duration', 'global::System.TimeSpan', 'instant_to_ffi', 'instant_from_ffi',
                     lambda e: f'IrohSys.ToTimeSpan({e})', lambda e: f'IrohSys.FromTimeSpan({e})', ref=False),
}

STRINGLY = {'Error', 'JoinError', 'AnyError', 'Utf8Error', 'AddrParseError', 'Infallible', 'NoInitialCipherSuite',
            'SignedPacketVerifyError', 'EncodingError', 'RemoteStateActorStoppedError', 'ParseError'}

SKIP = object()


def m_url():
    m = m_string()
    m.to = lambda e: f'awiroh_String::new(({e}).to_string())'
    m.frm = lambda e: f'url::Url::parse(unsafe {{ ({e}).as_str() }}).expect("invalid URL")'
    return m


def m_stringly():
    m = m_string()
    m.err = True
    m.to = lambda e: f'awiroh_String::new(({e}).to_string())'
    m.frm = None
    return m


