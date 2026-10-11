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


def implementable_in(t):
    k, v = first(t)
    if k == 'impl_trait':
        for b in v:
            if 'trait_bound' in b:
                n = path_last(b['trait_bound']['trait'])
                if n in IMPLEMENTABLE:
                    return n, 'impl'
    if path_name(t) == 'Box':
        ik, iv = first(type_args(t)[0])
        if ik == 'dyn_trait':
            for x in iv['traits']:
                n = path_last(x['trait'])
                n = DYN_ALIAS.get(n, n)
                if n in IMPLEMENTABLE:
                    return n, 'box'
    return None


def arg_of(name, t, crate, generics, is_async):
    a = Arg()
    a.name = name.lstrip('_') or name
    a.rs_name = name
    try:
        m, conv = out_conv(t, crate, generics)
    except (Skip, Unmapped):
        m = None
    if m is not None:
        a.kind = 'value'
        a.m, a.conv = m, conv
        a.copy = first(t)[0] == 'borrowed_ref' or (m.pod and m.opaque is None)
        return a
    inner, refk = unref(t)
    b = bound_of(inner, crate)
    if refk == '&' and b is not None and b.kind == 'opaque':
        if is_async:
            raise Skip(f'parameter {name}: borrowed {b.name} in an async method')
        a.kind = 'borrow'
        a.b = b
        a.copy = True
        return a
    raise Skip(f'parameter {name}: {ty_str(t)}')


def ret_of(t, crate, generics):
    r = Ret()
    if t is None or first(t) == ('tuple', []):
        r.kind = 'unit'
        return r
    imp = implementable_in(t)
    if imp is not None:
        r.kind = 'trait'
        r.trait, r.wrap = imp
        return r
    if path_name(t) == 'BoxIter':
        r.kind = 'iter'
        r.m = m_vec(mt(type_args(t)[0], crate))
        if r.m.frm is None:
            raise Skip('iterator of unconvertible items')
        return r
    if path_name(t) == 'Option' and path_name(type_args(t)[0]) == 'BoxStream':
        r.kind = 'cstream'
        r.stream = cstream_for(type_args(type_args(t)[0])[0], crate)
        return r
    b = bound_of(t, crate)
    if b is not None and b.kind == 'opaque':
        r.kind = 'handle'
        r.b = b
        return r
    m = mt(t, crate)
    if m is SKIP or m.frm is None or m.tosys is None:
        raise Skip(f'return {ty_str(t)}')
    r.kind = 'value'
    r.m = m
    return r


def default_uses_self(it):
    span = it.get('span')
    if not span or not os.path.exists(span['filename']):
        return False
    lines = open(span['filename']).read().split('\n')[span['begin'][0] - 1:span['end'][0]]
    text = '\n'.join(lines)
    body = text[text.find('{', text.find(')')) + 1:] if ')' in text else ''
    return re.search(r'\bself\b', body) is not None


def analyse(tr, it):
    d = J[tr.crate]
    f = it['inner']['function']
    me = Method()
    me.name = it['name']
    me.docs = it['docs']
    me.has_body = f['has_body'] and not default_uses_self(it)
    me.generics = f['generics']
    me.sig = f['sig']
    me.self_t = f['sig']['inputs'][0][1]
    sk, sv = first(me.self_t)
    me.self_kind = 'value' if sk == 'generic' else (path_last(sv).lower() if sk == 'resolved_path' else 'ref')
    params = f['sig']['inputs'][1:]
    out = f['sig']['output']
    me.native = None
    if path_name(out) == 'Box' and first(type_args(out)[0])[0] == 'dyn_trait' and \
            [path_last(x['trait']) for x in first(type_args(out)[0])[1]['traits']] == ['Any']:
        me.native = 'self'
        me.args, me.ret, me.async_kind, me.fallible = [], None, None, False
        return me
    fut = future_of(out)
    me.async_kind = fut[0] if fut else None
    me.out_t = fut[1] if fut else out
    me.fallible = path_name(me.out_t) == 'Result'
    if me.fallible:
        ok_t, err_t = type_args(me.out_t)
        eb = bound_of(err_t, tr.crate)
        if eb is None or eb.path not in ERR_FROM_MSG:
            raise Skip(f'error type {ty_str(err_t)}')
        me.err = ERR_FROM_MSG[eb.path]
        me.ret = ret_of(ok_t, tr.crate, me.generics)
    else:
        me.ret = ret_of(me.out_t, tr.crate, me.generics)
    me.args = [arg_of(n, t, tr.crate, me.generics, me.async_kind is not None) for n, t in params]
    return me


def find_trait(crate, name):
    d = J[crate]
    for k, v in d['index'].items():
        if 'trait' in v['inner'] and v['name'] == name and v.get('crate_id') == 0:
            return v
    raise SystemExit(f'no trait {name}')


def collect_traits():
    out = OrderedDict()
    for name, (crate, path) in IMPLEMENTABLE.items():
        tr = Trait()
        tr.name, tr.crate, tr.path = name, crate, path
        tr.item = find_trait(crate, name)
        tr.docs = tr.item['docs']
        mods = mods_of(path.split('::'))
        tr.ns = ns_for(mods)
        tr.sys = '_'.join(path.split('::'))
        tr.vt = tr.sys + '_VTable'
        tr.adapter = tr.sys + '_Adapter'
        tr.dummy = tr.sys + '_Default'
        tr.cs_iface = f'global::{tr.ns}.{name}'
        tr.path_rs = RUST_TRAIT_PATHS.get(path, path)
        tr.cs_adapter = f'global::{tr.ns}.{name}Adapter'
        tr.methods = []
        tr.natives = []
        tr.items = [J[crate]['index'][str(i)] for i in tr.item['inner']['trait']['items']]
        out[name] = tr
    for tr in out.values():
        for it in tr.items:
            if 'function' not in it['inner']:
                continue
            try:
                me = analyse(tr, it)
            except (Skip, Unmapped) as e:
                raise SystemExit(f'{tr.path}::{it["name"]}: {e}')
            (tr.natives if me.native else tr.methods).append(me)
    return out


TRAITS = OrderedDict()


def cstream_for(item_t, crate):
    ok_t, err_t = type_args(item_t)
    eb = bound_of(err_t, crate)
    ob = bound_of(ok_t, crate)
    if eb is None or eb.path not in ERR_FROM_MSG or ob is None or ob.kind != 'opaque':
        raise Skip('stream item')
    n = 'awiroh_CStream_' + ob.sys
    STREAMS.setdefault(n, ('c', ob, ERR_FROM_MSG[eb.path], rs_ty(item_t, crate)))
    return n


def emit_cstream(n, ob, err, item_rs):
    RS_OUT.append(f'''#[repr(C)]
#[derive(Clone, Copy)]
pub struct {n}_VTable {{
    pub user: *mut c_void,
    pub drop: unsafe extern "C" fn(*mut c_void),
    pub next: unsafe extern "C" fn(*mut c_void, *mut c_void) -> *mut c_void,
}}

pub struct {n}({n}_VTable);

unsafe impl Send for {n} {{}}
unsafe impl Sync for {n} {{}}

impl Drop for {n} {{
    fn drop(&mut self) {{
        unsafe {{ (self.0.drop)(self.0.user) }}
    }}
}}

impl {n} {{
    pub fn stream(self) -> impl n0_future::Stream<Item = {item_rs}> + Send + 'static {{
        futures_util::stream::unfold(self, |s| async move {{
            let (reply, rx) = crate::callbacks::channel(|p: *const c_void| unsafe {{
                if p.is_null() {{ None }} else {{ Some(*Box::from_raw(p as *mut {ob.sys})) }}
            }});
            let token = crate::callbacks::token(unsafe {{ (s.0.next)(s.0.user, reply) }});
            match crate::callbacks::wait(token.get(), rx).await {{
                Reply::Ok(Some(v)) => Some((Ok(v), s)),
                Reply::Err(m) => Some((Err({err.format(m="m")}), s)),
                _ => None,
            }}
        }})
    }}
}}''')
    CS_SYS.append(f'''    public struct {n}_VTable
    {{
        public void* user;
        public delegate* unmanaged<void*, void> drop;
        public delegate* unmanaged<void*, void*, void*> next;
    }}''')
    w = ob.wr
    CS_NS.setdefault('AWIroh', []).append(f'''internal sealed class {n[len("awiroh_"):]}
{{
    private readonly global::System.Threading.CancellationTokenSource cts = new();
    private readonly global::System.Collections.Generic.IAsyncEnumerator<{w}> e;

    public {n[len("awiroh_"):]}(global::System.Collections.Generic.IAsyncEnumerable<{w}> s)
    {{
        e = s.GetAsyncEnumerator(cts.Token);
    }}

    internal unsafe IrohSys.{n}_VTable ToSys()
    {{
        return new IrohSys.{n}_VTable {{ user = IrohSys.Callbacks.NewUser(this), drop = &Drop, next = &Next }};
    }}

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static unsafe void Drop(void* user)
    {{
        var h = global::System.Runtime.InteropServices.GCHandle.FromIntPtr((nint)user);
        var s = ({n[len("awiroh_"):]})h.Target!;
        h.Free();
        try
        {{
            s.cts.Cancel();
            _ = s.e.DisposeAsync();
        }}
        catch (global::System.Exception x)
        {{
            IrohSys.Callbacks.Report(x);
        }}
    }}

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static unsafe void* Next(void* user, void* reply)
    {{
        nint r = (nint)reply;
        try
        {{
            var s = IrohSys.Callbacks.Get<{n[len("awiroh_"):]}>(user);
            return IrohSys.Callbacks.Async<{w}?>(r, true, ct => s.MoveNext(), &Ok);
        }}
        catch (global::System.Exception x)
        {{
            IrohSys.Callbacks.Fail(r, true, x);
            return null;
        }}
    }}

    private async global::System.Threading.Tasks.Task<{w}?> MoveNext()
    {{
        return await e.MoveNextAsync() ? e.Current : null;
    }}

    private static unsafe void Ok(nint reply, {w}? v)
    {{
        IrohSys.awiroh_reply((void*)reply, IrohSys.AWIROH_REPLY_OK, v is null ? null : v.Release(), null);
    }}
}}''')


def vt_fields_rs(tr):
    o = ['    pub user: *mut c_void,', '    pub drop: unsafe extern "C" fn(*mut c_void),']
    for me in tr.methods:
        ps = ['*mut c_void'] + [arg_ptr_rs(a) for a in me.args] + ['*mut c_void']
        o.append(f'    pub {me.name}: unsafe extern "C" fn({", ".join(ps)}) -> *mut c_void,')
    return o


def arg_ptr_rs(a):
    if a.kind == 'borrow':
        return f'*mut {a.b.sys}'
    return f'*mut {a.m.rs}'


def arg_ptr_cs(a):
    if a.kind == 'borrow':
        return f'IrohSys.{a.b.sys}*'
    return raw_cs(a.m.cs) + '*'


def reply_conv(tr, me):
    r = me.ret
    if r.kind == 'unit':
        return 'crate::callbacks::no_value'
    if r.kind == 'handle':
        return f'|p: *const c_void| unsafe {{ *Box::from_raw(p as *mut {r.b.sys}) }}'
    if r.kind == 'trait':
        t2 = TRAITS[r.trait]
        v = f'{t2.adapter}(*(p as *const {t2.vt}))'
        if r.wrap == 'box':
            v = f'Box::new({v}) as Box<dyn {t2.path}>'
        return f'|p: *const c_void| unsafe {{ {v} }}'
    if r.kind == 'iter':
        return (f'|p: *const c_void| unsafe {{ let v = {r.m.frm(f"&*(p as *const {r.m.rs})")}; '
                f'Box::new(v.into_iter()) as iroh::dns::BoxIter<_> }}')
    if r.kind == 'cstream':
        return (f'|p: *const c_void| unsafe {{ if p.is_null() {{ None }} else {{ '
                f'Some(Box::pin({r.stream}(*(p as *const {r.stream}_VTable)).stream()) as n0_future::boxed::BoxStream<_>) }} }}')
    return f'|p: *const c_void| unsafe {{ {r.m.frm(f"&*(p as *const {r.m.rs})")} }}'


def dummy_recv(me):
    k, v = first(me.self_t)
    if k == 'borrowed_ref':
        return '&mut ' if v['is_mutable'] else '&'
    return ''


def fallback(tr, me):
    if me.has_body and all(a.copy for a in me.args):
        call = f'<{tr.dummy} as {tr.path}>::{me.name}({dummy_recv(me)}{tr.dummy}, {", ".join(a.rs_name for a in me.args)})'
        return call + ('.await' if me.async_kind else '')
    if me.ret.kind == 'unit':
        return '()'
    return f'panic!("{tr.name}::{me.name} failed in C#, and has no default to fall back on")'


def method_rs(tr, me):
    params = [rs_self(me.self_t)] + [f'{a.rs_name}: {rs_ty(t, tr.crate)}' for a, (_, t) in zip(me.args, me.sig['inputs'][1:])]
    sig = f'    fn {me.name}{rs_generics(me.generics)}({", ".join(params)})'
    if me.sig['output'] is not None:
        sig += f' -> {rs_ty(me.sig["output"], tr.crate)}'
    o = [sig + ' {', f'        let (reply, rx) = crate::callbacks::channel({reply_conv(tr, me)});']
    cargs = []
    for a in me.args:
        if a.kind == 'borrow':
            cargs.append(f'{a.rs_name} as *const {a.b.sys} as *mut {a.b.sys}')
        else:
            src = a.rs_name
            o.append(f'        let mut __{a.name} = {a.conv(src)};')
            cargs.append(f'&mut __{a.name}')
    o.append(f'        let token = unsafe {{ (self.0.{me.name})(self.0.user, {"".join(c + ", " for c in cargs)}reply) }};')
    for a in me.args:
        if a.kind != 'borrow' and not a.m.pod:
            o.append(f'        drop(__{a.name});')
    if me.fallible:
        what = f'"{tr.name}::{me.name}"'
        arms = ['Reply::Ok(v) => Ok(v),', f'Reply::Err(m) => Err({me.err.format(m="m")}),',
                f'_ => Err({me.err.format(m=f"crate::callbacks::unanswered({what})")}),']
    else:
        arms = ['Reply::Ok(v) => v,', f'_ => {fallback(tr, me)},']
    if me.async_kind is None:
        o.append('        match crate::callbacks::now(rx) {')
        o += ['            ' + x for x in arms]
        o.append('        }')
    else:
        o.append('        let r = crate::callbacks::wait(token, rx);')
        o.append(('        Box::pin(' if me.async_kind == 'box' else '        ') + 'async move {')
        o.append('            match r.await {')
        o += ['                ' + x for x in arms]
        o.append('            }')
        o.append('        }' + (')' if me.async_kind == 'box' else ''))
    o.append('    }')
    return o


def dummy_rs(tr):
    if not any(me.has_body for me in tr.methods):
        return []
    o = ['#[derive(Debug)]', f'pub struct {tr.dummy};', '', f'impl {tr.path} for {tr.dummy} {{']
    for me in tr.methods:
        if me.has_body:
            continue
        params = [rs_self(me.self_t)] + [f'_: {rs_ty(t, tr.crate)}' for (_, t) in me.sig['inputs'][1:]]
        sig = f'    fn {me.name}{rs_generics(me.generics)}({", ".join(params)})'
        if me.sig['output'] is not None:
            sig += f' -> {rs_ty(me.sig["output"], tr.crate)}'
        body = 'unreachable!()'
        if me.async_kind == 'impl':
            body = 'async { unreachable!() }'
        elif me.async_kind == 'box':
            body = 'Box::pin(async { unreachable!() })'
        o += [sig + ' {', f'        {body}', '    }']
    for me in tr.natives:
        o += [f'    fn {me.name}({rs_self(me.self_t)}) -> {rs_ty(me.sig["output"], tr.crate)} {{', f'        {me.native}', '    }']
    o.append('}')
    return o


def emit_trait_rs(tr):
    o = ['#[repr(C)]', '#[derive(Clone, Copy)]', f'pub struct {tr.vt} {{'] + vt_fields_rs(tr) + ['}', '',
         f'pub struct {tr.adapter}(pub {tr.vt});', '',
         f'unsafe impl Send for {tr.adapter} {{}}', f'unsafe impl Sync for {tr.adapter} {{}}', '',
         f'impl std::fmt::Debug for {tr.adapter} {{',
         '    fn fmt(&self, f: &mut std::fmt::Formatter<\'_>) -> std::fmt::Result {',
         f'        f.write_str("{tr.name}Adapter")', '    }', '}', '',
         f'impl Drop for {tr.adapter} {{', '    fn drop(&mut self) {', '        unsafe { (self.0.drop)(self.0.user) }', '    }', '}', '',
         f'impl {tr.path} for {tr.adapter} {{']
    for i, me in enumerate(tr.methods):
        if i:
            o.append('')
        o += method_rs(tr, me)
    for me in tr.natives:
        o += ['', f'    fn {me.name}({rs_self(me.self_t)}) -> {rs_ty(me.sig["output"], tr.crate)} {{', f'        {me.native}', '    }']
    o.append('}')
    d = dummy_rs(tr)
    if d:
        o += [''] + d
    RS_OUT.append('\n'.join(o))


def cs_ret_type(r):
    if r.kind == 'unit':
        return None
    if r.kind == 'handle':
        return r.b.wr
    if r.kind == 'trait':
        return TRAITS[r.trait].cs_iface
    if r.kind == 'cstream':
        return f'global::System.Collections.Generic.IAsyncEnumerable<{STREAMS[r.stream][1].wr}>?'
    return r.m.wr


def cs_arg_type(a):
    return a.b.wr if a.kind == 'borrow' else a.m.wr


def iface_sig(me):
    rw = cs_ret_type(me.ret)
    ps = [f'{cs_arg_type(a)} @{a.name}' for a in me.args]
    if me.async_kind:
        ps.append('global::System.Threading.CancellationToken cancellationToken')
        rt = 'global::System.Threading.Tasks.Task' + (f'<{rw}>' if rw else '')
    else:
        rt = rw or 'void'
    return rt, pascal(me.name), ps


def ok_fn(tr, me):
    r = me.ret
    rw = cs_ret_type(r)
    name = f'Ok_{pascal(me.name)}'
    o = [f'    private static void {name}(nint reply, {rw} v)', '    {']
    if r.kind == 'handle':
        o.append('        IrohSys.awiroh_reply((void*)reply, IrohSys.AWIROH_REPLY_OK, v.Release(), null);')
    elif r.kind == 'trait':
        t2 = TRAITS[r.trait]
        o.append(f'        var __vt = new {t2.cs_adapter}(v).ToSys();')
        o.append('        IrohSys.awiroh_reply((void*)reply, IrohSys.AWIROH_REPLY_OK, &__vt, null);')
    elif r.kind == 'cstream':
        o.append('        if (v is null)')
        o.append('        {')
        o.append('            IrohSys.awiroh_reply((void*)reply, IrohSys.AWIROH_REPLY_OK, null, null);')
        o.append('            return;')
        o.append('        }')
        o.append(f'        var __vt = new global::AWIroh.{r.stream[len("awiroh_"):]}(v).ToSys();')
        o.append('        IrohSys.awiroh_reply((void*)reply, IrohSys.AWIROH_REPLY_OK, &__vt, null);')
    else:
        o.append('        using var __a = new IrohSys.Arena();')
        o.append(f'        var __raw = {r.m.tosys("v", "__a")};')
        o.append('        IrohSys.awiroh_reply((void*)reply, IrohSys.AWIROH_REPLY_OK, &__raw, null);')
    o.append('    }')
    return name, o


def callback_cs(tr, me):
    ps = ['void* user'] + [f'{arg_ptr_cs(a)} {a.name}' for a in me.args] + ['void* reply']
    fal = 'true' if me.fallible else 'false'
    o = ['    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]',
         f'    private static void* Cb_{pascal(me.name)}({", ".join(ps)})', '    {', '        nint __reply = (nint)reply;',
         '        try', '        {', f'            var __impl = IrohSys.Callbacks.Get<{tr.cs_iface}>(user);']
    borrows = []
    for a in me.args:
        if a.kind == 'borrow':
            o.append(f'            var __{a.name} = {a.b.wr}.Borrow({a.name});')
            borrows.append(a)
        else:
            o.append(f'            ref var __{a.name}_raw = ref *{a.name};')
            o.append(f'            var __{a.name} = {a.m.take(f"__{a.name}_raw")};')
    args = [f'__{a.name}' for a in me.args]
    rw = cs_ret_type(me.ret)
    extra = []
    if me.async_kind:
        lam = f'__ct => __impl.{pascal(me.name)}({", ".join(args + ["__ct"])})'
        fn = 'Async'
    else:
        lam = f'() => __impl.{pascal(me.name)}({", ".join(args)})'
        fn = 'Sync'
    if rw:
        oname, extra = ok_fn(tr, me)
        call = f'IrohSys.Callbacks.{fn}<{rw}>(__reply, {fal}, {lam}, &{oname})'
    else:
        call = f'IrohSys.Callbacks.{fn}(__reply, {fal}, {lam})'
    if borrows:
        o += ['            try', '            {', f'                return {call};', '            }', '            finally', '            {']
        o += [f'                __{a.name}.Invalidate();' for a in borrows]
        o.append('            }')
    else:
        o.append(f'            return {call};')
    o += ['        }', '        catch (global::System.Exception __e)', '        {',
          f'            IrohSys.Callbacks.Fail(__reply, {fal}, __e);', '            return null;', '        }', '    }']
    return o, extra


def default_fn(tr, me):
    sig = {'inputs': me.sig['inputs'][1:], 'output': me.sig['output']}
    f = Fn(None, me.name, None, sig, me.generics, False, tr.crate,
           lambda this, args, tr=tr, me=me: f'<crate::traits::{tr.dummy} as {tr.path}>::{me.name}({dummy_recv(me)}crate::traits::{tr.dummy}, {", ".join(args)})',
           f'{tr.sys}_default_{me.name}', 'Default' + pascal(me.name), static=True, module=tr.ns, ret_t=me.sig['output'])
    try:
        return bind(f)
    except (Skip, Unmapped) as e:
        SKIPPED.append((f'{tr.path}::{me.name} (default)', str(e)))
        return None


def emit_trait_cs(tr, rs_fns, cs_sys):
    vt = ['    public struct ' + tr.vt, '    {', '        public void* user;', '        public delegate* unmanaged<void*, void> drop;']
    for me in tr.methods:
        ps = ['void*'] + [arg_ptr_cs(a).replace('IrohSys.', '') for a in me.args] + ['void*', 'void*']
        vt.append(f'        public delegate* unmanaged<{", ".join(ps)}> {me.name};')
    vt.append('    }')
    CS_SYS.append('\n'.join(vt))

    iface = xmldoc(tr.docs, '')
    iface += [f'public interface {tr.name}', '{']
    adapter = [f'public sealed unsafe class {tr.name}Adapter', '{',
               f'    public {tr.name}Adapter({tr.cs_iface} implementation)', '    {',
               '        Implementation = implementation ?? throw new global::System.ArgumentNullException(nameof(implementation));', '    }', '',
               f'    public {tr.cs_iface} Implementation {{ get; }}', '',
               f'    internal IrohSys.{tr.vt} ToSys()', '    {', f'        return new IrohSys.{tr.vt}', '        {',
               '            user = IrohSys.Callbacks.NewUser(Implementation),', '            drop = &IrohSys.Callbacks.Drop,']
    adapter += [f'            {me.name} = &Cb_{pascal(me.name)},' for me in tr.methods]
    adapter += ['        };', '    }']
    for i, me in enumerate(tr.methods):
        rt, name, ps = iface_sig(me)
        if i:
            iface.append('')
        iface += xmldoc(me.docs, '    ')
        d = default_fn(tr, me) if me.has_body else None
        if d is not None:
            rs_fns.append('\n'.join(rs_fn(d)))
            cs_sys += cs_sys_fn(d)
            dname = 'Default' + pascal(me.name)
            call_args = [f'@{a.name}' for a in me.args] + (['cancellationToken'] if me.async_kind else [])
            iface.append(f'    {rt} {name}({", ".join(ps)}) => {tr.cs_adapter}.{dname}({", ".join(call_args)});')
            adapter += [''] + [l.replace(' Default', ' Default', 1) for l in cs_wr_fn(d, dname)]
        else:
            iface.append(f'    {rt} {name}({", ".join(ps)});')
        cb, extra = callback_cs(tr, me)
        adapter += [''] + cb
        if extra:
            adapter += [''] + extra
    iface.append('}')
    adapter.append('}')
    CS_NS.setdefault(tr.ns, []).append('\n'.join(iface))
    CS_NS[tr.ns].append('\n'.join(adapter))


def implementors(trait):
    names = [trait]
    if trait == 'AddressLookupBuilder':
        names.append('AddressLookup')
    bs = [t for t in TYPES.values() if t.kind == 'opaque' and any(implements(t, n) for n in names)]
    return names, bs


def trait_choices(trait):
    names, bs = implementors(trait)
    return [('adapter', n) for n in names] + [('bound', b) for b in bs]


def choice_suffix(c):
    if c[0] == 'adapter':
        return c[1] + 'Adapter'
    return c[1].name


def choice_param(p, name, choice, wrap, is_async):
    rn = 'a_' + name
    cn = '@' + name
    kind, v = choice
    if kind == 'adapter':
        tr = TRAITS[v]
        p.rs_params = [f'{rn}: *const crate::traits::{tr.vt}']
        p.cs_sys = [f'{tr.vt}* {rn}']
        p.rs_prep.append(f'let {rn} = crate::traits::{tr.adapter}(unsafe {{ *{rn} }});')
        p.cs_param = f'{tr.cs_adapter} {cn}'
        p.cs_prep.append(f'var __{rn} = {cn}.ToSys();')
        p.cs_args = [f'&__{rn}']
    else:
        b = v
        p.rs_params = [f'{rn}: *mut {b.sys}']
        p.cs_sys = [f'{b.sys}* {rn}']
        p.rs_prep.append(f'let {rn} = unsafe {{ *Box::from_raw({rn}) }};')
        p.cs_param = f'{b.wr} {cn}'
        p.cs_args = [f'{cn}.Release()']
    p.rs_arg = rn if wrap is None else wrap.format(x=rn)
    return p


def rstream_m(item_t, crate):
    im, ic = out_conv(item_t, crate, {})
    item_rs = rs_ty(item_t, crate)
    n = 'awiroh_RStream_' + mono_name(im.cs)
    on = 'awiroh_Option_' + mono_name(im.cs)
    MONO.setdefault(on, ('option', im))
    if n not in STREAMS:
        STREAMS[n] = ('r', im, ic, item_rs, on)
    m = M(f'awiroh_Box<crate::traits::{n}>', f'{n}*', f'global::System.Collections.Generic.IAsyncEnumerable<{im.wr}>', ptr=True, pod=False, ref=True)
    m.to = lambda e: f'awiroh_Box::new(crate::traits::{n}(Box::pin({e})))'
    m.take = lambda e: f'global::AWIroh.{n[len("awiroh_"):]}.Take(ref {e})'
    m.rstream = n
    return m


def emit_rstream(n, im, ic, item_rs, on):
    RS_OUT.append(f'''pub struct {n}(pub std::pin::Pin<Box<dyn n0_future::Stream<Item = {item_rs}> + Send>>);

#[unsafe(no_mangle)]
pub unsafe extern "C" fn {n}_next(this: *mut {n}, cb: crate::rt::Callback, user: *mut c_void) -> *mut crate::rt::awiroh_Task {{
    crate::rt::sync(|| {{
        let this = crate::rt::SendPtr(this);
        crate::rt::spawn(cb, user, async move {{
            let this = unsafe {{ &mut *this.get() }};
            let r = futures_util::StreamExt::next(&mut this.0).await;
            awiroh_Option::new(r.map(|x| {ic("x")}))
        }})
    }})
}}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn {n}_free(p: *mut {n}) {{
    crate::rt::sync(|| unsafe {{ drop(Box::from_raw(p)) }})
}}''')
    CS_SYS.append(f'''    public struct {n}
    {{
    }}

    [DllImport(Lib)] public static extern awiroh_Task* {n}_next({n}* self, delegate* unmanaged<void*, uint, void*, awiroh_String*, void> cb, void* user);

    [DllImport(Lib)] public static extern void {n}_free({n}* p);''')
    elem = im.wr
    cn = n[len('awiroh_'):]
    CS_NS.setdefault('AWIroh', []).append(f'''internal sealed class {cn} : global::System.Collections.Generic.IAsyncEnumerable<{elem}>
{{
    private nint handle;

    private unsafe {cn}(IrohSys.{n}* handle)
    {{
        this.handle = (nint)handle;
    }}

    ~{cn}()
    {{
        Free();
    }}

    private unsafe void Free()
    {{
        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);
        if (h != 0)
            IrohSys.{n}_free((IrohSys.{n}*)h);
    }}

    internal static unsafe {cn} Take(ref IrohSys.{n}* p)
    {{
        var r = new {cn}(p);
        p = null;
        return r;
    }}

    private unsafe global::System.Threading.Tasks.Task<(bool, {elem})> Next(global::System.Threading.CancellationToken cancellationToken)
    {{
        var __op = new IrohSys.Pending<(bool, {elem})>(static __r =>
        {{
            ref var __v = ref *(IrohSys.{on}*)__r;
            return __v.is_some ? (true, {im.take("__v.value")}) : (false, default!);
        }}, cancellationToken);
        __op.Keep(this);
        __op.Start(IrohSys.{n}_next((IrohSys.{n}*)handle, &IrohSys.OnComplete, __op.UserData));
        return __op.Task;
    }}

    public async global::System.Collections.Generic.IAsyncEnumerator<{elem}> GetAsyncEnumerator(global::System.Threading.CancellationToken cancellationToken = default)
    {{
        if (handle == 0)
            throw new global::System.InvalidOperationException("This stream has already been read.");
        try
        {{
            while (true)
            {{
                var (has, item) = await Next(cancellationToken);
                if (!has)
                    yield break;
                yield return item;
            }}
        }}
        finally
        {{
            Free();
            global::System.GC.SuppressFinalize(this);
        }}
    }}
}}''')


def is_value_type(wr):
    b = BYWR.get(wr)
    if b is not None:
        return b.kind != 'opaque' and not (b.kind == 'value' and not is_pod(b))
    return wr in CS_PRIMS or wr in ('global::System.TimeSpan',)


def main_traits():
    TRAITS.update(collect_traits())
    rs_fns, cs_sys = [], []
    for tr in TRAITS.values():
        emit_trait_rs(tr)
        emit_trait_cs(tr, rs_fns, cs_sys)
    return rs_fns, cs_sys


def emit_streams():
    for n, w in list(WATCHERS.items()):
        emit_watcher(n, *w)
    emit_watcher_class()
    for n, s in STREAMS.items():
        if s[0] == 'c':
            emit_cstream(n, *s[1:])
        else:
            emit_rstream(n, *s[1:])


def traits_rs():
    head = ['#![allow(non_camel_case_types)]', '#![allow(non_snake_case)]', '#![allow(unused_unsafe)]',
            '#![allow(unused_variables)]', '#![allow(unused_parens)]', '#![allow(unreachable_code)]', '#![allow(deprecated)]',
            '#![allow(clippy::all)]', '', 'use std::ffi::c_void;', '', 'use crate::callbacks::Reply;', 'use crate::conv::*;',
            'use crate::ffi::*;', 'use crate::types::*;', '']
    return '\n'.join(head) + '\n' + '\n\n'.join(RS_OUT) + '\n'


WATCHERS = OrderedDict()
WATCHER_DOCS = {}


def watcher_docs():
    if WATCHER_DOCS:
        return WATCHER_DOCS
    d = json.load(open(DOC + 'n0_watcher.json'))
    for v in d['index'].values():
        if 'trait' in v['inner'] and v['name'] == 'Watcher' and v.get('crate_id') == 0:
            WATCHER_DOCS[''] = v['docs']
            for i in v['inner']['trait']['items']:
                it = d['index'][str(i)]
                WATCHER_DOCS[it['name']] = it['docs']
    return WATCHER_DOCS


def watcher_m(value_t, crate):
    vm, vconv = out_conv(value_t, crate, {})
    n = 'awiroh_Watcher_' + mono_name(vm.cs)
    if n not in WATCHERS:
        inner = None
        if path_name(value_t) == 'Option':
            inner = out_conv(type_args(value_t)[0], crate, {})
        sm = rstream_m(value_t, crate)
        WATCHERS[n] = (vm, vconv, rs_ty(value_t, crate), inner, sm)
    m = M(f'awiroh_Box<crate::traits::{n}>', f'{n}*', f'global::AWIroh.Watcher<{vm.wr}>', ptr=True, pod=False, ref=True)
    m.to = lambda e: f'awiroh_Box::new(crate::traits::{n}(Box::new({e})))'
    m.take = lambda e: f'global::AWIroh.{n[len("awiroh_"):]}.Take(ref {e})'
    return m


def emit_watcher(n, vm, vconv, val_rs, inner, sm):
    S = n
    o = [f'pub struct {S}(pub Box<dyn crate::watcher::DynWatcher<{val_rs}>>);', '',
         '#[unsafe(no_mangle)]', f'pub unsafe extern "C" fn {S}_get(this: *mut {S}) -> {vm.rs} {{',
         '    crate::rt::sync(|| {', '        let this = unsafe { &mut *this };', '        let r = this.0.get();', f'        {vconv("r")}', '    })', '}', '',
         '#[unsafe(no_mangle)]', f'pub unsafe extern "C" fn {S}_update(this: *mut {S}) -> bool {{',
         '    crate::rt::sync(|| unsafe { &mut *this }.0.update())', '}', '',
         '#[unsafe(no_mangle)]', f'pub unsafe extern "C" fn {S}_peek(this: *const {S}) -> {vm.rs} {{',
         '    crate::rt::sync(|| {', '        let this = unsafe { &*this };', '        let r = this.0.peek();', f'        {vconv("r")}', '    })', '}', '',
         '#[unsafe(no_mangle)]', f'pub unsafe extern "C" fn {S}_is_connected(this: *const {S}) -> bool {{',
         '    crate::rt::sync(|| unsafe { &*this }.0.is_connected())', '}', '',
         '#[unsafe(no_mangle)]', f'pub unsafe extern "C" fn {S}_clone(this: *const {S}) -> *mut {S} {{',
         f'    crate::rt::sync(|| Box::into_raw(Box::new({S}(unsafe {{ &*this }}.0.clone_box()))))', '}', '',
         '#[unsafe(no_mangle)]', f'pub unsafe extern "C" fn {S}_updated(this: *mut {S}, cb: crate::rt::Callback, user: *mut c_void) -> *mut crate::rt::awiroh_Task {{',
         '    crate::rt::sync(|| {', '        let this = crate::rt::SendPtr(this);', '        crate::rt::spawn(cb, user, async move {',
         '            let this = unsafe { &mut *this.get() };', '            let r = this.0.updated().await;',
         f'            awiroh_Result::new(r.map(|v| {vconv("v")}).map_err(|e| awiroh_String::new(e.to_string())))',
         '        })', '    })', '}', '']
    for which in ('stream', 'stream_updates_only'):
        o += ['#[unsafe(no_mangle)]', f'pub unsafe extern "C" fn {S}_{which}(this: *mut {S}) -> {sm.rs} {{',
              '    crate::rt::sync(|| {', '        let this = unsafe { *Box::from_raw(this) };', f'        let r = this.0.{which}();',
              f'        {sm.to("r")}', '    })', '}', '']
    if inner is not None:
        im, iconv = inner
        o += ['#[unsafe(no_mangle)]', f'pub unsafe extern "C" fn {S}_initialized(this: *mut {S}, cb: crate::rt::Callback, user: *mut c_void) -> *mut crate::rt::awiroh_Task {{',
              '    crate::rt::sync(|| {', '        let this = crate::rt::SendPtr(this);', '        crate::rt::spawn(cb, user, async move {',
              '            let this = unsafe { &mut *this.get() };', '            let r = crate::watcher::initialized(&mut *this.0).await;',
              f'            {iconv("r")}', '        })', '    })', '}', '']
    o += ['#[unsafe(no_mangle)]', f'pub unsafe extern "C" fn {S}_free(p: *mut {S}) {{',
          '    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })', '}']
    RS_OUT.append('\n'.join(o))

    res = m_result(vm, m_string())
    cb = 'delegate* unmanaged<void*, uint, void*, awiroh_String*, void> cb, void* user'
    sys = [f'    public struct {S}', '    {', '    }', '',
           f'    [DllImport(Lib)] public static extern {vm.cs} {S}_get({S}* self);',
           f'    [DllImport(Lib)] public static extern bool {S}_update({S}* self);',
           f'    [DllImport(Lib)] public static extern {vm.cs} {S}_peek({S}* self);',
           f'    [DllImport(Lib)] public static extern bool {S}_is_connected({S}* self);',
           f'    [DllImport(Lib)] public static extern {S}* {S}_clone({S}* self);',
           f'    [DllImport(Lib)] public static extern awiroh_Task* {S}_updated({S}* self, {cb});',
           f'    [DllImport(Lib)] public static extern {sm.cs} {S}_stream({S}* self);',
           f'    [DllImport(Lib)] public static extern {sm.cs} {S}_stream_updates_only({S}* self);',
           f'    [DllImport(Lib)] public static extern void {S}_free({S}* p);']
    if inner is not None:
        sys.append(f'    [DllImport(Lib)] public static extern awiroh_Task* {S}_initialized({S}* self, {cb});')
    CS_SYS.append('\n'.join(sys))

    T = vm.wr
    cn = S[len('awiroh_'):]
    if needs_drop(vm):
        DROPS[vm.cs] = vm.rs
        def ret(call):
            return ['        var __r = ' + call + ';', '        IrohSys.CheckPanic();', '        try', '        {', f'            return {vm.take("__r")};',
                    '        }', '        finally', '        {', f'            IrohSys.awiroh_drop_{vm.cs}(&__r);', '        }']
    else:
        def ret(call):
            return ['        var __r = ' + call + ';', '        IrohSys.CheckPanic();', f'        return {vm.take("__r")};']
    def pending(fn, rw, take_cs, take):
        return [f'        var __op = new IrohSys.Pending<{rw}>(static __r =>', '        {',
                f'            ref var __v = ref *({raw_cs(take_cs)}*)__r;', f'            return {take};', '        }, cancellationToken);',
                '        __op.Keep(watcher);', f'        __op.Start(IrohSys.{S}_{fn}((IrohSys.{S}*)watcher.Ptr, &IrohSys.OnComplete, __op.UserData));',
                '        return __op.Task;']
    c = [f'internal sealed unsafe class {cn} : global::AWIroh.WatcherOps<{T}>', '{', f'    internal static readonly {cn} Instance = new();', '',
         f'    internal static global::AWIroh.Watcher<{T}> Take(ref IrohSys.{S}* p)', '    {',
         f'        var r = new global::AWIroh.Watcher<{T}>((nint)p, Instance);', '        p = null;', '        return r;', '    }', '',
         f'    internal override {T} Get(nint h)', '    {'] + ret(f'IrohSys.{S}_get((IrohSys.{S}*)h)') + ['    }', '',
         '    internal override bool Update(nint h)', '    {', f'        bool r = IrohSys.{S}_update((IrohSys.{S}*)h);', '        IrohSys.CheckPanic();', '        return r;', '    }', '',
         f'    internal override {T} Peek(nint h)', '    {'] + ret(f'IrohSys.{S}_peek((IrohSys.{S}*)h)') + ['    }', '',
         '    internal override bool IsConnected(nint h)', '    {', f'        bool r = IrohSys.{S}_is_connected((IrohSys.{S}*)h);', '        IrohSys.CheckPanic();', '        return r;', '    }', '',
         '    internal override nint Clone(nint h)', '    {', f'        var r = IrohSys.{S}_clone((IrohSys.{S}*)h);', '        IrohSys.CheckPanic();', '        return (nint)r;', '    }', '',
         f'    internal override global::System.Threading.Tasks.Task<{T}> Updated(global::AWIroh.Watcher<{T}> watcher, global::System.Threading.CancellationToken cancellationToken)',
         '    {'] + pending('updated', T, res.cs, res.take('__v')) + ['    }', '']
    for which, nm in (('stream', 'Stream'), ('stream_updates_only', 'StreamUpdatesOnly')):
        c += [f'    internal override {sm.wr} {nm}(nint h)', '    {', f'        var __r = IrohSys.{S}_{which}((IrohSys.{S}*)h);', '        IrohSys.CheckPanic();',
              f'        return {sm.take("__r")};', '    }', '']
    c += ['    internal override void Free(nint h)', '    {', f'        IrohSys.{S}_free((IrohSys.{S}*)h);', '    }']
    if inner is not None:
        im, _ = inner
        c += ['', f'    internal global::System.Threading.Tasks.Task<{im.wr}> Initialized(global::AWIroh.Watcher<{T}> watcher, global::System.Threading.CancellationToken cancellationToken)',
              '    {'] + pending('initialized', im.wr, im.cs, im.take('__v')) + ['    }']
        ext = xmldoc(watcher_docs().get('initialized'), '    ') + [
            f'    public static global::System.Threading.Tasks.Task<{im.wr}> Initialized(this global::AWIroh.Watcher<{T}> watcher, global::System.Threading.CancellationToken cancellationToken = default)',
            '    {', f'        return global::AWIroh.{cn}.Instance.Initialized(watcher, cancellationToken);', '    }']
        WATCHER_EXT.append('\n'.join(ext))
    c.append('}')
    CS_NS.setdefault('AWIroh', []).append('\n'.join(c))


WATCHER_EXT = []


def emit_watcher_class():
    if not WATCHERS:
        return
    wd = watcher_docs()
    T = 'T'

    def doc(name):
        return xmldoc(wd.get(name), '    ')
    o = xmldoc(wd.get(''), '') + ['public sealed class Watcher<T> : global::System.IDisposable', '{',
         '    private readonly WatcherOps<T> ops;', '    private nint handle;', '',
         '    internal Watcher(nint handle, WatcherOps<T> ops)', '    {', '        this.handle = handle;', '        this.ops = ops;', '    }', '',
         '    ~Watcher()', '    {', '        Free();', '    }', '',
         '    public void Dispose()', '    {', '        Free();', '        global::System.GC.SuppressFinalize(this);', '    }', '',
         '    private void Free()', '    {', '        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);', '        if (h != 0)', '            ops.Free(h);', '    }', '',
         '    internal nint Ptr', '    {', '        get', '        {', '            nint h = handle;', '            if (h == 0)',
         '                throw new global::System.ObjectDisposedException(nameof(Watcher<T>));', '            return h;', '        }', '    }', '',
         '    private nint Release()', '    {', '        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);', '        if (h == 0)',
         '            throw new global::System.ObjectDisposedException(nameof(Watcher<T>));', '        global::System.GC.SuppressFinalize(this);', '        return h;', '    }', '']
    o += doc('get') + ['    public T Get()', '    {', '        T r = ops.Get(Ptr);', '        global::System.GC.KeepAlive(this);', '        return r;', '    }', '']
    o += doc('update') + ['    public bool Update()', '    {', '        bool r = ops.Update(Ptr);', '        global::System.GC.KeepAlive(this);', '        return r;', '    }', '']
    o += doc('peek') + ['    public T Peek()', '    {', '        T r = ops.Peek(Ptr);', '        global::System.GC.KeepAlive(this);', '        return r;', '    }', '']
    o += doc('is_connected') + ['    public bool IsConnected()', '    {', '        bool r = ops.IsConnected(Ptr);', '        global::System.GC.KeepAlive(this);', '        return r;', '    }', '']
    o += doc('updated') + ['    public global::System.Threading.Tasks.Task<T> Updated(global::System.Threading.CancellationToken cancellationToken = default)', '    {',
                           '        return ops.Updated(this, cancellationToken);', '    }', '']
    o += ['    public Watcher<T> Clone()', '    {', '        var r = new Watcher<T>(ops.Clone(Ptr), ops);', '        global::System.GC.KeepAlive(this);', '        return r;', '    }', '']
    o += doc('stream') + ['    public global::System.Collections.Generic.IAsyncEnumerable<T> Stream()', '    {', '        return ops.Stream(Release());', '    }', '']
    o += doc('stream_updates_only') + ['    public global::System.Collections.Generic.IAsyncEnumerable<T> StreamUpdatesOnly()', '    {',
                                       '        return ops.StreamUpdatesOnly(Release());', '    }', '}']
    ops = ['internal abstract class WatcherOps<T>', '{',
           '    internal abstract T Get(nint h);', '    internal abstract bool Update(nint h);', '    internal abstract T Peek(nint h);',
           '    internal abstract bool IsConnected(nint h);', '    internal abstract nint Clone(nint h);',
           '    internal abstract global::System.Threading.Tasks.Task<T> Updated(Watcher<T> watcher, global::System.Threading.CancellationToken cancellationToken);',
           '    internal abstract global::System.Collections.Generic.IAsyncEnumerable<T> Stream(nint h);',
           '    internal abstract global::System.Collections.Generic.IAsyncEnumerable<T> StreamUpdatesOnly(nint h);',
           '    internal abstract void Free(nint h);', '}']
    CS_NS.setdefault('AWIroh', []).append('\n'.join(o))
    CS_NS['AWIroh'].append('\n'.join(ops))
    if WATCHER_EXT:
        CS_NS['AWIroh'].append('\n'.join(['public static class WatcherExtensions', '{',
                                          '\n\n'.join(WATCHER_EXT), '}']))


CLOSURE_FALLBACK = {
    'iroh::endpoint_info::AddrFilter::new': 'std::borrow::Cow::Borrowed(a0)',
    'iroh::protocol::RouterBuilder::incoming_filter': 'iroh::protocol::IncomingFilterOutcome::Accept',
}
CLOSURES = OrderedDict()


def closure_of(t, crate, generics):
    inner, _ = unref(t)
    for b in trait_bounds_of(inner, generics) or []:
        if path_last(b) in ('Fn', 'FnMut'):
            return 'impl', b, crate
    k, v = first(inner)
    if k != 'resolved_path':
        return None
    if path_name(inner) in ('Arc', 'Box'):
        ak, av = first(type_args(inner)[0])
        if ak == 'dyn_trait':
            for x in av['traits']:
                if path_last(x['trait']) in ('Fn', 'FnMut'):
                    return path_name(inner).lower(), x['trait'], crate
        return None
    if v['id'] is not None:
        c2, it = canon(crate, v['id'])
        if it is not None and '_ext' not in it and 'type_alias' in it['inner']:
            return closure_of(it['inner']['type_alias']['type'], c2, generics)
    return None


def closure_param(p, name, clo, key):
    kind, fn_trait, crate = clo
    if key not in CLOSURE_FALLBACK:
        raise Skip(f'parameter {name}: closure with no known fallback')
    pa = fn_trait['args']['parenthesized']
    n = 'awiroh_Closure_' + key.replace('::', '_') + '_' + name
    if n not in CLOSURES:
        me = Method()
        me.name = 'call'
        me.args = [arg_of(f'a{i}', t, crate, {}, False) for i, t in enumerate(pa['inputs'])]
        out = pa.get('output')
        me.cow = path_name(out) == 'Cow'
        me.ret = ret_of(type_args(out)[0] if me.cow else out, crate, {})
        me.fallible = False
        me.async_kind = None
        me.inputs = pa['inputs']
        me.output = out
        me.crate = crate
        me.fallback = CLOSURE_FALLBACK[key]
        CLOSURES[n] = me
        emit_closure(n, me)
    me = CLOSURES[n]
    rn = 'a_' + name
    cn = '@' + name
    p.rs_params = [f'{rn}: *const crate::traits::{n}_VTable']
    p.cs_sys = [f'{n}_VTable* {rn}']
    p.rs_prep.append(f'let {rn} = crate::traits::{n}(unsafe {{ *{rn} }});')
    names = [a.rs_name for a in me.args]
    if kind == 'impl':
        p.rs_arg = f'move |{", ".join(names)}| {rn}.call({", ".join(names)})'
    else:
        typed = ', '.join(f'{a.rs_name}: {rs_ty(t, crate)}' for a, t in zip(me.args, me.inputs))
        wrap = 'std::sync::Arc' if kind == 'arc' else 'Box'
        p.rs_arg = f'{wrap}::new(move |{typed}| {rn}.call({", ".join(names)}))'
    p.cs_param = f'{closure_delegate(me)} {cn}'
    p.cs_prep.append(f'var __{rn} = global::AWIroh.{n[len("awiroh_"):]}.ToSys({cn});')
    p.cs_args = [f'&__{rn}']
    return p


def closure_delegate(me):
    rw = cs_ret_type(me.ret)
    ts = [cs_arg_type(a) for a in me.args]
    if rw is None:
        return 'global::System.Action' + (f'<{", ".join(ts)}>' if ts else '')
    return f'global::System.Func<{", ".join(ts + [rw])}>'


def emit_closure(n, me):
    crate = me.crate
    lt = "'a"
    ps = []
    for a, t in zip(me.args, me.inputs):
        s = rs_ty(t, crate)
        if s.startswith('&') and not s.startswith("&'"):
            s = f"&{lt} " + s[1:]
        ps.append(f'{a.rs_name}: {s}')
    out = rs_ty(me.output, crate).replace("'_", lt) if me.output is not None else None
    tr = Trait()
    tr.name = n
    o = ['#[repr(C)]', '#[derive(Clone, Copy)]', f'pub struct {n}_VTable {{', '    pub user: *mut c_void,', '    pub drop: unsafe extern "C" fn(*mut c_void),',
         f'    pub call: unsafe extern "C" fn({", ".join(["*mut c_void"] + [arg_ptr_rs(a) for a in me.args] + ["*mut c_void"])}) -> *mut c_void,', '}', '',
         f'pub struct {n}(pub {n}_VTable);', '', f'unsafe impl Send for {n} {{}}', f'unsafe impl Sync for {n} {{}}', '',
         f'impl Drop for {n} {{', '    fn drop(&mut self) {', '        unsafe { (self.0.drop)(self.0.user) }', '    }', '}', '',
         f'impl {n} {{', f'    pub fn call<{lt}>(&self, {", ".join(ps)})' + (f' -> {out}' if out else '') + ' {',
         f'        let (reply, rx) = crate::callbacks::channel({reply_conv(tr, me)});']
    cargs = []
    for a in me.args:
        if a.kind == 'borrow':
            cargs.append(f'{a.rs_name} as *const {a.b.sys} as *mut {a.b.sys}')
        else:
            o.append(f'        let mut __{a.name} = {a.conv(a.rs_name)};')
            cargs.append(f'&mut __{a.name}')
    o.append(f'        let _ = unsafe {{ (self.0.call)(self.0.user, {"".join(c + ", " for c in cargs)}reply) }};')
    for a in me.args:
        if a.kind != 'borrow' and not a.m.pod:
            o.append(f'        drop(__{a.name});')
    ok = 'std::borrow::Cow::Owned(v)' if me.cow else 'v'
    o += ['        match crate::callbacks::now(rx) {', f'            Reply::Ok(v) => {ok},', f'            _ => {me.fallback},', '        }', '    }', '}']
    RS_OUT.append('\n'.join(o))

    CS_SYS.append('\n'.join([f'    public struct {n}_VTable', '    {', '        public void* user;', '        public delegate* unmanaged<void*, void> drop;',
                             f'        public delegate* unmanaged<{", ".join(["void*"] + [arg_ptr_cs(a).replace("IrohSys.", "") for a in me.args] + ["void*", "void*"])}> call;', '    }']))
    cn = n[len('awiroh_'):]
    dt = closure_delegate(me)
    ps = ['void* user'] + [f'{arg_ptr_cs(a)} {a.name}' for a in me.args] + ['void* reply']
    c = [f'internal static unsafe class {cn}', '{',
         f'    internal static IrohSys.{n}_VTable ToSys({dt} f)', '    {',
         f'        return new IrohSys.{n}_VTable {{ user = IrohSys.Callbacks.NewUser(f ?? throw new global::System.ArgumentNullException(nameof(f))), drop = &IrohSys.Callbacks.Drop, call = &Cb }};',
         '    }', '', '    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]', f'    private static void* Cb({", ".join(ps)})', '    {',
         '        nint __reply = (nint)reply;', '        try', '        {', f'            var __f = IrohSys.Callbacks.Get<{dt}>(user);']
    borrows = []
    for a in me.args:
        if a.kind == 'borrow':
            c.append(f'            var __{a.name} = {a.b.wr}.Borrow({a.name});')
            borrows.append(a)
        else:
            c.append(f'            ref var __{a.name}_raw = ref *{a.name};')
            c.append(f'            var __{a.name} = {a.m.take(f"__{a.name}_raw")};')
    args = ', '.join(f'__{a.name}' for a in me.args)
    rw = cs_ret_type(me.ret)
    extra = []
    if rw:
        me.name = 'call'
        oname, extra = ok_fn(tr, me)
        call = f'IrohSys.Callbacks.Sync<{rw}>(__reply, false, () => __f({args}), &{oname})'
    else:
        call = f'IrohSys.Callbacks.Sync(__reply, false, () => __f({args}))'
    if borrows:
        c += ['            try', '            {', f'                return {call};', '            }', '            finally', '            {']
        c += [f'                __{a.name}.Invalidate();' for a in borrows]
        c.append('            }')
    else:
        c.append(f'            return {call};')
    c += ['        }', '        catch (global::System.Exception __e)', '        {', '            IrohSys.Callbacks.Fail(__reply, false, __e);', '            return null;', '        }', '    }']
    if extra:
        c += [''] + extra
    c.append('}')
    CS_NS.setdefault('AWIroh', []).append('\n'.join(c))
