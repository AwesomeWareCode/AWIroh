import json

from core import *
from structs import *
from fns import *

IMPLEMENTABLE = OrderedDict([
    ('ProtocolHandler', ('iroh', 'iroh::protocol::ProtocolHandler')),
    ('EndpointHooks', ('iroh', 'iroh::endpoint::EndpointHooks')),
    ('AddressLookup', ('iroh', 'iroh::address_lookup::AddressLookup')),
    ('AddressLookupBuilder', ('iroh', 'iroh::address_lookup::AddressLookupBuilder')),
    ('Preset', ('iroh', 'iroh::endpoint::presets::Preset')),
    ('Resolver', ('iroh_dns', 'iroh::dns::Resolver')),
    ('Controller', ('noq_proto', 'iroh::endpoint::Controller')),
    ('ControllerFactory', ('noq_proto', 'iroh::endpoint::ControllerFactory')),
])

RUST_TRAIT_PATHS = {
    'iroh::endpoint::Controller': 'noq_proto::congestion::Controller',
    'iroh::endpoint::ControllerFactory': 'noq_proto::congestion::ControllerFactory',
}

DYN_ALIAS = {'DynProtocolHandler': 'ProtocolHandler'}

RUST_PATHS = {
    'Future': 'std::future::Future', 'Send': 'Send', 'Sync': 'Sync', 'Result': 'Result', 'Option': 'Option',
    'Box': 'Box', 'String': 'String', 'Vec': 'Vec', 'Arc': 'std::sync::Arc', 'Cow': 'std::borrow::Cow',
    'BoxStream': 'n0_future::boxed::BoxStream', 'BoxFuture': 'n0_future::boxed::BoxFuture',
    'BoxIter': 'iroh::dns::BoxIter', 'Ipv4Addr': 'std::net::Ipv4Addr', 'Ipv6Addr': 'std::net::Ipv6Addr',
    'Iterator': 'Iterator', 'Fn': 'Fn', 'FnMut': 'FnMut', 'FnOnce': 'FnOnce', 'Debug': 'std::fmt::Debug',
    'EndpointId': 'iroh::EndpointId', 'IpAddr': 'std::net::IpAddr', 'SocketAddr': 'std::net::SocketAddr', 'Stream': 'n0_future::Stream', 'Pin': 'std::pin::Pin',
    'DynProtocolHandler': 'iroh::protocol::DynProtocolHandler',
    'Any': 'std::any::Any', 'Instant': 'std::time::Instant', 'Duration': 'std::time::Duration',
}
RUST_PATHS.update({n: p for n, (_, p) in IMPLEMENTABLE.items()})

ERR_FROM_MSG = {
    'iroh::protocol::AcceptError': 'iroh::protocol::AcceptError::from_err(crate::callbacks::CallbackError({m}))',
    'iroh::address_lookup::AddressLookupBuilderError':
        'iroh::address_lookup::AddressLookupBuilderError::from_err("awiroh", crate::callbacks::CallbackError({m}))',
    'iroh::address_lookup::Error': 'iroh::address_lookup::Error::from_err("awiroh", crate::callbacks::CallbackError({m}))',
    'iroh::dns::DnsError': 'iroh::dns::DnsError::from(n0_error::AnyError::from_std(crate::callbacks::CallbackError({m})))',
}

RS_OUT = []
CS_SYS = []
CS_NS = OrderedDict()
STREAMS = OrderedDict()


def bound_of(t, crate):
    k, v = first(t)
    if k != 'resolved_path' or v['id'] is None:
        return None
    c2, it = canon(crate, v['id'])
    if it is None or '_ext' in it:
        return None
    return BYKEY.get((c2, it['id']))


def rs_ty(t, crate):
    k, v = first(t)
    if k == 'primitive':
        return v
    if k == 'borrowed_ref':
        lt = (v['lifetime'] + ' ') if v.get('lifetime') else ''
        return '&' + lt + ('mut ' if v['is_mutable'] else '') + rs_ty(v['type'], crate)
    if k == 'slice':
        return '[' + rs_ty(v, crate) + ']'
    if k == 'array':
        return f'[{rs_ty(v["type"], crate)}; {v["len"]}]'
    if k == 'tuple':
        return '(' + ', '.join(rs_ty(x, crate) for x in v) + (',' if len(v) == 1 else '') + ')'
    if k == 'generic':
        return v
    if k == 'impl_trait':
        return 'impl ' + ' + '.join(rs_bound(b, crate) for b in v)
    if k == 'dyn_trait':
        parts = [rs_path(x['trait'], crate) for x in v['traits']]
        if v.get('lifetime'):
            parts.append(v['lifetime'])
        return 'dyn ' + ' + '.join(parts)
    if k == 'resolved_path':
        return rs_path(v, crate)
    raise Skip(f'rust type {k}')


def rs_bound(b, crate):
    if 'trait_bound' in b:
        return rs_path(b['trait_bound']['trait'], crate)
    if 'outlives' in b:
        return b['outlives']
    raise Skip('bound')


def rs_path(v, crate):
    b = bound_of({'resolved_path': v}, crate)
    if b is not None:
        return rust_type_path(b)
    name = v['path'].split('::')[-1]
    if name not in RUST_PATHS:
        raise Skip(f'no Rust path for {name}')
    base = RUST_PATHS[name]
    a = v.get('args')
    if not a:
        return base
    if 'parenthesized' in a:
        p = a['parenthesized']
        out = f' -> {rs_ty(p["output"], crate)}' if p.get('output') else ''
        return f'{base}({", ".join(rs_ty(x, crate) for x in p["inputs"])}){out}'
    ab = a['angle_bracketed']
    parts = []
    for x in ab['args']:
        if 'lifetime' in x:
            parts.append(x['lifetime'])
        elif 'type' in x:
            parts.append(rs_ty(x['type'], crate))
    for c in ab['constraints']:
        if 'equality' in c['binding']:
            parts.append(f'{c["name"]} = {rs_ty(c["binding"]["equality"]["type"], crate)}')
    return base + ('<' + ', '.join(parts) + '>' if parts else '')


def rs_generics(g):
    ps = [p['name'] for p in g.get('params', []) if 'lifetime' in p['kind']]
    return '<' + ', '.join(ps) + '>' if ps else ''


def rs_self(t):
    k, v = first(t)
    if k == 'generic':
        return 'self'
    if k == 'resolved_path':
        return f'self: {RUST_PATHS[path_last(v)]}<Self>'
    lt = (v['lifetime'] + ' ') if v.get('lifetime') else ''
    return '&' + lt + ('mut ' if v['is_mutable'] else '') + 'self'


class Arg:
    pass


class Ret:
    pass


class Method:
    pass


class Trait:
    pass


def path_name(t):
    if t is None:
        return None
    k, v = first(t)
    return v['path'].split('::')[-1] if k == 'resolved_path' else None


def type_args(t):
    k, v = first(t)
    if k != 'resolved_path' or not v.get('args') or 'angle_bracketed' not in v['args']:
        return []
    return [a['type'] for a in v['args']['angle_bracketed']['args'] if 'type' in a]


def future_of(t):
    if t is None:
        return None
    k, v = first(t)
    if k == 'impl_trait':
        for b in v:
            if 'trait_bound' in b and path_last(b['trait_bound']['trait']) == 'Future':
                return ('impl', assoc_output(b['trait_bound']['trait'], 'Output'))
    if path_name(t) == 'BoxFuture':
        return ('box', type_args(t)[0])
    return None


