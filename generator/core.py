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


def mt(t, crate):
    k, v = first(t)
    if k == 'primitive':
        if v == 'str':
            return m_string()
        return m_prim(v)
    if k == 'borrowed_ref':
        inner = v['type']
        if first(inner)[0] == 'slice':
            return m_vec(mt(first(inner)[1], crate), container='slice')
        return mt(inner, crate)
    if k == 'tuple':
        return m_tuple([mt(x, crate) for x in v])
    if k == 'dyn_trait':
        if any(x['trait']['path'].split('::')[-1] in ('Error', 'StdError', 'Display') for x in v['traits']):
            return m_stringly()
        raise Unmapped('dyn ' + '+'.join(x['trait']['path'] for x in v['traits']))
    if k == 'array':
        e = mt(v['type'], crate)
        n = int(v['len'])
        m = M(f'[{e.rs}; {v["len"]}]', None, e.wr + '[]', fixed=(e.cs, n),
              to=lambda x: x, frm=lambda x: f'*{x}')
        if e.cs == e.wr:
            m.take = lambda x: f'global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan(ref {x}[0], {n}).ToArray()'
        return m
    if k == 'generic' and v == 'Self' and CURRENT_SELF[0] is not None:
        return m_bound(CURRENT_SELF[0])
    if k != 'resolved_path':
        raise Unmapped(f'type {k}')
    args = []
    if v.get('args') and 'angle_bracketed' in v['args']:
        args = [a['type'] for a in v['args']['angle_bracketed']['args'] if 'type' in a]
    c2, it = canon(crate, v['id']) if v['id'] is not None else (crate, None)
    if it is not None and '_ext' not in it:
        key = (c2, it['id'])
        if key in BYKEY:
            for a in args:
                ak, av = first(a)
                if ak == 'resolved_path' and av['path'].split('::')[-1] not in IMPL_ARGS_OK:
                    raise Unmapped(f'{BYKEY[key].name}<{av["path"]}>')
            return m_bound(BYKEY[key])
        ik, iv = first(it['inner'])
        if ik == 'type_alias':
            return mt(iv['type'], c2)
    ep = ext_path(crate, v['id']) if v['id'] is not None else None
    last = (ep[1][-1] if ep else v['path'].split('::')[-1])
    if last in ('String',):
        return m_string()
    if last == 'Url':
        return m_url()
    if last == 'Vec':
        return m_vec(mt(args[0], crate))
    if last in ('BTreeSet', 'HashSet'):
        return m_vec(mt(args[0], crate), container=f'std::collections::{last}<_>')
    if last == 'Bytes':
        return m_vec(m_prim('u8'), bytes_=True)
    if last == 'Option':
        return m_option(mt(args[0], crate))
    if last == 'Box':
        if first(args[0])[0] == 'slice':
            return m_vec(mt(first(args[0])[1], crate), container='Box<[_]>')
        inner = mt(args[0], crate)
        if inner.ptr:
            return inner
        wr = inner.wr if inner.ref else f'global::System.Runtime.CompilerServices.StrongBox<{inner.wr}>'
        m = M(f'awiroh_Box<{inner.rs}>', f'{inner.cs}*', wr, ptr=True, pod=False, err=inner.err, ref=True)
        m.box = not inner.ref
        m.inner = inner
        m.to = compose(lambda e: f'awiroh_Box::new({inner.to("*" + e)})', inner.to)
        m.frm = compose(lambda e: f'Box::new({inner.frm("unsafe { " + e + ".as_ref() }")})', inner.frm)
        if m.box:
            m.take = lambda e: f'new {wr}({inner.take("(*" + e + ")")})'
            m.tosys = lambda e, a: f'{a}.Box({inner.tosys(e + ".Value", a)})'
        else:
            m.take = lambda e: f'{inner.take("(*" + e + ")")}'
            m.tosys = lambda e, a: f'{a}.Box({inner.tosys(e, a)})'
        return m
    if last == 'Arc':
        inner = mt(args[0], crate)
        m = M(inner.rs, inner.cs, inner.wr, ptr=inner.ptr, pod=inner.pod, err=inner.err, ref=inner.ref,
              fixed=inner.fixed, conv=inner.conv, take=inner.take, tosys=inner.tosys)
        m.box, m.inner, m.opaque = inner.box, inner.inner, inner.opaque
        if inner.opaque is not None:
            o = inner.opaque
            m.to = (lambda e: f'awiroh_Box::new((*{e}).clone())') if implements(o, 'Clone') else None
            m.frm = compose(lambda e: f'std::sync::Arc::new({inner.frm(e)})', inner.frm)
        elif inner.err and inner.wr == 'string':
            m.to = lambda e: f'awiroh_String::new(({e}).to_string())'
        elif inner.byref:
            m.to = compose(lambda e: inner.to(f'*{e}'), inner.to)
        else:
            m.to = compose(lambda e: inner.to(f'(*{e}).clone()'), inner.to)
            m.frm = compose(lambda e: f'std::sync::Arc::new({inner.frm(e)})', inner.frm)
        return m
    if last in STD:
        return STD[last]
    if last in ('Meta', 'Family'):
        return SKIP
    if last == 'Counter':
        m = m_prim('u64')
        m.to = lambda e: f'({e}).get()'
        m.frm = None
        return m
    if last == 'StatusCode':
        m = m_prim('u16')
        m.to = lambda e: f'({e}).as_u16()'
        m.frm = None
        return m
    if last in STRINGLY:
        return m_stringly()
    raise Unmapped(f'type {v["path"]}')


class Unmapped(Exception):
    pass


IMPL_ARGS_OK = {'HandshakeCompleted', 'DnsError'}

DISABLED_FEATURES = {'qlog', 'platform-verifier', 'test-utils', 'server', 'unstable-custom-transports',
                     'tls-aws-lc-rs', 'axum', 'simple-dns'}


def cfg_disabled(it):
    for a in it.get('attrs', []):
        s = a.get('other', str(a)) if isinstance(a, dict) else str(a)
        if 'CfgTrace' not in s and '#[cfg' not in s:
            continue
        for f in re.findall(r'name: "feature", value: Some\("([^"]+)"\)', s) + re.findall(r'feature\s*=\s*"([^"]+)"', s):
            if f in DISABLED_FEATURES:
                return True
        if re.search(r'name: "test", value: None', s) and 'Any(' not in s and 'Not(' not in s:
            return True
    return False


CURRENT_SELF = [None]


def m_unit():
    return M('awiroh_Unit', 'awiroh_Unit', 'void', to=lambda e: 'awiroh_Unit::default()', frm=lambda e: '()',
             take=lambda e: '', tosys=lambda e, a: 'default')


def m_result(ok, err):
    okcs = 'awiroh_Unit' if ok is None else ok.cs
    n = 'awiroh_Result_' + mono_name(okcs) + '_' + mono_name(err.cs)
    MONO[n] = ('result', (ok, err))
    okrs = 'awiroh_Unit' if ok is None else ok.rs
    m = M(f'awiroh_Result<{okrs}, {err.rs}>', n, 'void' if ok is None else ok.wr, pod=False)
    okto = (lambda e: 'awiroh_Unit::default()') if ok is None else ok.to
    m.to = compose(lambda e: f'awiroh_Result::new(({e}).map(|v| {okto("v")}).map_err(|e| {err.to("e")}))', okto, err.to)
    m.take = lambda e: f'IrohSys.Take_{n}(ref {e})'
    m.result = (ok, err)
    return m


def implements(b, trait):
    d = J[b.key[0]]
    _, v = first(b.item['inner'])
    for iid in v.get('impls', []):
        im = d['index'][str(iid)]['inner']['impl']
        if im['trait'] is not None and im['trait']['path'].split('::')[-1] == trait and not im.get('is_synthetic') and im.get('blanket_impl') is None:
            return True
    return False


def m_bound(b):
    if b.kind == 'opaque':
        m = M(f'awiroh_Box<{b.sys}>', f'{b.sys}*', b.wr, ptr=True, pod=False, err=b.name.endswith('Error'), ref=True)
        m.opaque = b
        m.to = lambda e: f'awiroh_Box::new({e})'
        m.frm = (lambda e: f'unsafe {{ ({e}).as_ref() }}.clone()') if implements(b, 'Clone') else None
        m.take = lambda e: f'{b.wr}.Take(ref {e})'
        m.tosys = lambda e, a: f'{a}.Keep({e}).Ptr'
        return m
    if b.kind == 'cenum':
        constructible = all(not any('non_exhaustive' in str(a) for a in v['attrs']) for v in variants_of(b))
        return M(b.sys, b.sys, b.wr, conv=(lambda e: f'({b.wr}){e}', lambda e: f'(IrohSys.{b.sys}){e}'),
                 to=lambda e: f'{b.sys}_to({e})', frm=(lambda e: f'{b.sys}_from({e})') if constructible else None,
                 take=lambda e: f'({b.wr}){e}', tosys=lambda e, a: f'(IrohSys.{b.sys}){e}')
    pod = is_pod(b)
    conv = None
    if pod:
        conv = (lambda e: f'new {b.wr}({e})', lambda e: f'{e}.inner')
    m = M(b.sys, b.sys, b.wr, pod=bool(pod), err=b.is_error, ref=False, conv=conv)
    m.byref = is_byref(b)
    if m.byref:
        m.to = (lambda e: f'{b.sys}_to(&{e})') if conv_to_ok(b) else None
    else:
        m.to = (lambda e: f'{b.sys}_to({e})') if conv_to_ok(b) else None
    m.frm = (lambda e: f'{b.sys}_from({e})') if conv_from_ok(b) else None
    if pod:
        m.take = lambda e: f'new {b.wr}({e})'
        m.tosys = lambda e, a: f'{e}.inner'
    else:
        m.take = lambda e: f'{b.wr}.Take(ref {e})'
        m.tosys = lambda e, a: f'{e}.ToSys({a})'
    return m


def is_private_field(f):
    k, v = first(f[3])
    if k != 'resolved_path' or v['id'] is None:
        return False
    d = J[f[4]]
    if str(v['id']) in d['paths']:
        return False
    it = d['index'].get(str(v['id']))
    return it is None or it.get('visibility') != 'public'


def is_byref(b):
    return b.kind == 'value' and not implements(b, 'Clone')


def fields_of(b):
    d = J[b.key[0]]['index']
    kind = b.item['inner']['struct']['kind']
    if 'plain' not in kind:
        return []
    return [(d[str(f)]['name'], d[str(f)]['docs'], d[str(f)]['attrs'], d[str(f)]['inner']['struct_field'], b.key[0])
            for f in kind['plain']['fields']]


def all_fields(b):
    if b.kind == 'value':
        return fields_of(b)
    if b.kind == 'tagged':
        return [f for v in variants_of(b) for f in v['fields']]
    return []


def is_pod(b):
    if b.pod is not None:
        return b.pod
    if b.kind == 'newtype':
        b.pod = True
    elif b.kind in ('value', 'tagged'):
        b.pod = 'computing'
        ok = True
        for (_, _, _, ft, cr) in all_fields(b):
            m = mt(ft, cr)
            if m is SKIP:
                continue
            if not m.pod or m.conv is None or (b.kind == 'tagged' and m.fixed is not None):
                ok = False
        b.pod = ok
    else:
        b.pod = False
    return b.pod


CONV_TO = {}
CONV_FROM = {}

NEWTYPE_CONV = {
    'iroh::PublicKey': ('*v.as_bytes()', 'iroh::PublicKey::from_bytes(&v.bytes).expect("invalid PublicKey")'),
    'iroh::Signature': ('v.to_bytes()', 'iroh::Signature::from_bytes(&v.bytes)'),
    'iroh::endpoint::VarInt': ('v.into_inner()', 'iroh::endpoint::VarInt::from_u64(v.value).expect("VarInt out of range")'),
    'iroh::endpoint::PathId': ('crate::rt::path_id_u32(v)', 'iroh::endpoint::PathId::from(v.value)'),
    'iroh::endpoint::StreamId': ('u64::from(v)', 'iroh::endpoint::StreamId::from(iroh::endpoint::VarInt::from_u64(v.value).expect("StreamId out of range"))'),
    'iroh::endpoint::TransportErrorCode': ('u64::from(v)', 'iroh::endpoint::TransportErrorCode::from(iroh::endpoint::VarInt::from_u64(v.value).expect("TransportErrorCode out of range"))'),
    'iroh::endpoint::IdleTimeout': ('unsafe { std::mem::transmute::<iroh::endpoint::IdleTimeout, iroh::endpoint::VarInt>(v) }', 'iroh::endpoint::IdleTimeout::from(iroh_endpoint_VarInt_from(&v.value))'),
    'iroh::endpoint::StreamInfo': ('unsafe { std::mem::transmute::<noq_proto::StreamInfo, u8>(v) }', None),
    'iroh::endpoint::DatagramInfo': ('unsafe { std::mem::transmute::<noq_proto::DatagramInfo, u8>(v) }', None),
}


def is_non_exhaustive(it):
    return any(a == 'non_exhaustive' or 'non_exhaustive' in str(a) for a in it.get('attrs', []))


def conv_to_ok(b):
    if b.path in CONV_TO:
        return CONV_TO[b.path]
    if b.kind == 'newtype':
        CONV_TO[b.path] = NEWTYPE_CONV[b.path][0] is not None
        return CONV_TO[b.path]
    CONV_TO[b.path] = True
    ok = True
    for (_, _, _, ft, cr) in all_fields(b):
        m = mt(ft, cr)
        if m is SKIP:
            continue
        if m.to is None:
            ok = False
    if b.kind == 'value' and b.item['inner']['struct']['kind'].get('plain', {}).get('has_stripped_fields'):
        pass
    CONV_TO[b.path] = ok
    return ok


def conv_from_ok(b):
    if b.path in CONV_FROM:
        return CONV_FROM[b.path]
    if b.kind == 'newtype':
        CONV_FROM[b.path] = NEWTYPE_CONV[b.path][1] is not None
        return CONV_FROM[b.path]
    if b.path in FROM_OVERRIDE:
        CONV_FROM[b.path] = True
        return True
    CONV_FROM[b.path] = True
    ok = True
    if b.kind == 'value':
        kind = b.item['inner']['struct']['kind']
        if kind.get('plain', {}).get('has_stripped_fields'):
            ok = False
        elif is_non_exhaustive(b.item):
            ok = implements(b, 'Default')
            if ok:
                FROM_DEFAULT.add(b.path)
    if b.kind == 'tagged':
        for v in variants_of(b):
            vi = v
            if any('non_exhaustive' in str(a) for a in v['attrs']):
                ok = False
    for (_, _, _, ft, cr) in all_fields(b):
        m = mt(ft, cr)
        if m is SKIP or m.frm is None:
            ok = False
    CONV_FROM[b.path] = ok
    return ok


FROM_DEFAULT = set()

FROM_OVERRIDE = {
    'iroh::EndpointAddr': 'iroh::EndpointAddr::from_parts({id}, {addrs})',
}


BYWR = {t.wr: t for t in TYPES.values()}
WRNAMES = {}
for t in TYPES.values():
    WRNAMES.setdefault(t.name, t)


def pascal(s):
    s = s.strip('_')
    return ''.join(p[:1].upper() + p[1:] for p in s.split('_') if p)


def esc(s):
    return s.replace('&', '&amp;').replace('<', '&lt;').replace('>', '&gt;')


def rust_ref_to_cs(target):
    t = target.strip().strip('`')
    t = re.sub(r'\(\)$', '', t)
    t = re.sub(r'!$', '', t)
    t = re.sub(r'^(struct|enum|fn|mod|trait|type|macro|method|const|tymethod)@', '', t)
    segs = [s for s in t.split('::') if s not in ('crate', 'self', 'super', 'Self', 'iroh', 'iroh_base', 'iroh_relay', 'iroh_dns', 'noq', 'noq_proto', 'endpoint', 'address_lookup', 'protocol', 'dns', 'tls', 'metrics', 'endpoint_info', 'defaults', 'pkarr', 'memory', 'net_report', 'unstable_net_report', 'proto')]
    if not segs:
        return None, t
    if len(segs) == 1 and segs[0] in WRNAMES:
        return WRNAMES[segs[0]].wr[len('global::'):], None
    out = []
    for i, s in enumerate(segs):
        if s[:1].islower() and '_' in s or (i > 0 and s[:1].islower()):
            out.append(pascal(s))
        else:
            out.append(s)
    return None, '.'.join(out)


def link(text, target):
    cref, code = rust_ref_to_cs(target)
    plain = text.strip('`')
    is_code = text.startswith('`')
    if cref is not None:
        if plain == target.strip('`') or plain == cref.split('.')[-1]:
            return f'<see cref="{cref}"/>'
        return f'<see cref="{cref}">{esc(plain)}</see>'
    if re.match(r'^https?://', target):
        return f'<see href="{esc(target)}">{esc(plain)}</see>'
    if is_code or plain == target:
        if plain == target.strip('`'):
            return f'<c>{esc(code)}</c>'
        return f'<c>{esc(plain)}</c>'
    return esc(plain)


def inline(s, refs):
    out = []
    i = 0
    pat = re.compile(r'\[((?:`[^`]*`|[^\]\[])+)\](?:\(([^)\s]+)\)|\[([^\]]*)\])?|`([^`]+)`|<(https?://[^>]+)>')
    for mo in pat.finditer(s):
        out.append(esc(s[i:mo.start()]))
        i = mo.end()
        if mo.group(4) is not None:
            out.append(f'<c>{esc(mo.group(4))}</c>')
        elif mo.group(5) is not None:
            out.append(f'<see href="{esc(mo.group(5))}"/>')
        else:
            text, url, ref = mo.group(1), mo.group(2), mo.group(3)
            if url is not None:
                out.append(link(text, url))
            elif ref is not None:
                tgt = refs.get(ref or text, ref or text)
                out.append(link(text, tgt))
            elif text in refs:
                out.append(link(text, refs[text]))
            elif text.startswith('`') or '::' in text:
                out.append(link(text, text))
            else:
                out.append(esc(mo.group(0)))
    out.append(esc(s[i:]))
    return ''.join(out)


def md_blocks(md):
    lines = md.split('\n')
    refs = {}
    body = []
    for ln in lines:
        mo = re.match(r'^\s*\[([^\]]+)\]:\s*(\S+)\s*$', ln)
        if mo:
            refs[mo.group(1)] = mo.group(2)
        else:
            body.append(ln)
    blocks = []
    i = 0
    while i < len(body):
        ln = body[i]
        if ln.strip().startswith('```'):
            lang = ln.strip()[3:].strip()
            code = []
            i += 1
            while i < len(body) and not body[i].strip().startswith('```'):
                code.append(body[i])
                i += 1
            i += 1
            if lang in ('', 'rust', 'no_run', 'ignore', 'rust,no_run', 'rust,ignore', 'should_panic', 'compile_fail') or lang.startswith('rust'):
                code = [c for c in code if not re.match(r'^\s*#(\s|$)', c)]
            blocks.append(('code', code))
            continue
        if not ln.strip():
            i += 1
            continue
        if re.match(r'^\s*([-*]|\d+\.)\s+', ln):
            items = []
            while i < len(body) and body[i].strip():
                mo = re.match(r'^\s*([-*]|\d+\.)\s+(.*)$', body[i])
                if mo:
                    items.append([mo.group(2)])
                else:
                    items[-1].append(body[i].strip())
                i += 1
            ordered = re.match(r'^\s*\d+\.', ln) is not None
            blocks.append(('list', ordered, [' '.join(x) for x in items]))
            continue
        if ln.lstrip().startswith('#'):
            blocks.append(('head', ln.lstrip('# ').strip()))
            i += 1
            continue
        para = []
        while i < len(body) and body[i].strip() and not body[i].strip().startswith('```') and not re.match(r'^\s*([-*]|\d+\.)\s+', body[i]) and not body[i].lstrip().startswith('#'):
            para.append(body[i].strip())
            i += 1
        blocks.append(('para', ' '.join(para)))
    return blocks, refs


def xml_block(b, refs):
    if b[0] == 'para':
        return [inline(b[1], refs)]
    if b[0] == 'head':
        return ['<b>' + inline(b[1], refs) + '</b>']
    if b[0] == 'code':
        return ['<code>'] + [esc(c) for c in b[1]] + ['</code>']
    if b[0] == 'list':
        out = [f'<list type="{"number" if b[1] else "bullet"}">']
        for it in b[2]:
            out.append(f'<item><description>{inline(it, refs)}</description></item>')
        out.append('</list>')
        return out


def xmldoc(md, indent):
    if not md or not md.strip():
        return []
    blocks, refs = md_blocks(md)
    if not blocks:
        return []
    out = []
    if blocks[0][0] == 'para':
        out.append('<summary>')
        out += xml_block(blocks[0], refs)
        out.append('</summary>')
        rest = blocks[1:]
    else:
        out.append('<summary>')
        out.append('</summary>')
        rest = blocks
    if rest:
        out.append('<remarks>')
        for b in rest:
            if b[0] in ('para', 'head'):
                out.append('<para>')
                out += xml_block(b, refs)
                out.append('</para>')
            else:
                out += xml_block(b, refs)
        out.append('</remarks>')
    return [indent + '/// ' + l if l else indent + '///' for l in out]


def rsdoc(md, indent):
    return []
    return [indent + ('/// ' + l if l.strip() else '///') for l in md.split('\n')]


def variants_of(b):
    d = J[b.key[0]]['index']
    out = []
    for vid in b.item['inner']['enum']['variants']:
        vi = d[str(vid)]
        vk = vi['inner']['variant']['kind']
        fields = []
        tup = False
        if vk == 'plain':
            pass
        elif 'tuple' in vk:
            tup = True
            for n, f in enumerate(vk['tuple']):
                if f is None:
                    raise SystemExit(f'private tuple field in {b.path}::{vi["name"]}')
                fi = d[str(f)]
                fields.append((f'_{n}', fi['docs'], fi['attrs'], fi['inner']['struct_field'], b.key[0]))
        else:
            for f in vk['struct']['fields']:
                fi = d[str(f)]
                fields.append((fi['name'], fi['docs'], fi['attrs'], fi['inner']['struct_field'], b.key[0]))
        disc = vi['inner']['variant'].get('discriminant')
        out.append(dict(name=vi['name'], docs=vi['docs'], attrs=vi['attrs'], fields=fields, tuple=tup,
                        disc=disc['value'] if disc else None))
    return out


def mapped(fields):
    out = []
    for (n, docs, attrs, ft, cr) in fields:
        m = mt(ft, cr)
        if m is SKIP:
            continue
        out.append((n, docs, attrs, m))
    return out


def error_fmt(attrs):
    for a in attrs:
        s = a.get('other', str(a)) if isinstance(a, dict) else str(a)
        mo = re.match(r'^#\[error\((.*)\)\]$', s, re.S)
        if mo:
            inner = mo.group(1).strip()
            if inner.startswith('"'):
                return ('fmt', json.loads(re.match(r'^("(?:[^"\\]|\\.)*")', inner).group(1)))
            if inner == 'transparent':
                return ('transparent', None)
    return None


def is_source(n, attrs, m):
    s = ' '.join(str(a) for a in attrs)
    return n == 'source' or '#[from]' in s or '#[source]' in s or 'error(from)' in s or 'error(source)' in s


