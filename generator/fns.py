from core import *
from structs import *
from consts import screaming_to_pascal, cs_string

PRESETS = ['Empty', 'Minimal', 'N0', 'N0DisableRelay']
PRESET_PATH = 'iroh::endpoint::presets'
FUNC_SKIP_MODS = ('iroh::test_utils',)

IMPL_ARGS_OK = {'HandshakeCompleted', 'DnsError'}

RESERVED = {'ToString', 'Equals', 'GetHashCode', 'GetType', 'Dispose', 'Ptr', 'Release', 'Take', 'ToSys',
            'Free', 'Finalize', 'MemberwiseClone', 'ReferenceEquals'}

CB_RS = 'cb: crate::rt::Callback, user: *mut std::ffi::c_void'
CB_CS = 'delegate* unmanaged<void*, uint, void*, awiroh_String*, void> cb, void* user'

SKIPPED = []
EXT_MEMBERS = OrderedDict()
CURRENT_FN = [None]
CONST_NAMES = {}
DROPS = OrderedDict()


class Skip(Exception):
    pass


def ty_str(t):
    k, v = first(t)
    if k == 'primitive':
        return v
    if k == 'resolved_path':
        return v['path'].split('::')[-1]
    if k == 'borrowed_ref':
        return '&' + ty_str(v['type'])
    if k == 'generic':
        return v
    if k == 'impl_trait':
        return 'impl ' + '+'.join(b['trait_bound']['trait']['path'] for b in v if 'trait_bound' in b)
    return k


def path_last(v):
    return v['path'].split('::')[-1]


def angle_args(v):
    a = v.get('args')
    if a and 'angle_bracketed' in a:
        return a['angle_bracketed']
    return {'args': [], 'constraints': []}


def generic_bounds(name, generics):
    out = []
    for g in generics.get('params', []):
        if g['name'] == name and 'type' in g['kind']:
            for b in g['kind']['type']['bounds']:
                if 'trait_bound' in b:
                    out.append(b['trait_bound']['trait'])
    for wp in generics.get('where_predicates', []):
        if 'bound_predicate' in wp:
            bp = wp['bound_predicate']
            if first(bp['type']) == ('generic', name):
                for b in bp['bounds']:
                    if 'trait_bound' in b:
                        out.append(b['trait_bound']['trait'])
    return out


def trait_bounds_of(t, generics):
    k, v = first(t)
    if k == 'impl_trait':
        return [b['trait_bound']['trait'] for b in v if 'trait_bound' in b]
    if k == 'generic' and v != 'Self':
        return generic_bounds(v, generics)
    return None


def concrete(t, generics):
    k, v = first(t)
    if k == 'tuple':
        return {'tuple': [concrete(x, generics) for x in v]}
    bounds = trait_bounds_of(t, generics)
    if not bounds:
        return t
    for b in bounds:
        n = path_last(b)
        if n == 'Into':
            return angle_args(b)['args'][0]['type']
        if n == 'AsRef':
            target = angle_args(b)['args'][0]['type']
            if first(target) == ('primitive', 'str'):
                return {'resolved_path': {'path': 'String', 'id': None, 'args': None}}
            if first(target) == ('slice', {'primitive': 'u8'}):
                return {'resolved_path': {'path': 'Vec', 'id': None, 'args': {'angle_bracketed': {'args': [{'type': {'primitive': 'u8'}}], 'constraints': []}}}}
    return t


def choice_trait(bounds):
    from traits import IMPLEMENTABLE, DYN_ALIAS, RUST_PATHS
    for b in bounds:
        n = path_last(b)
        if n in IMPLEMENTABLE:
            return n, None
        if n == 'Into':
            target = angle_args(b)['args'][0]['type']
            k, v = first(target)
            if k == 'resolved_path' and path_last(v) == 'Box':
                ik, iv = first(angle_args(v)['args'][0]['type'])
                if ik == 'dyn_trait':
                    for x in iv['traits']:
                        dn = path_last(x['trait'])
                        if DYN_ALIAS.get(dn) in IMPLEMENTABLE:
                            return DYN_ALIAS[dn], f'Box::new({{x}}) as Box<dyn {RUST_PATHS[dn]}>'
    return None, None


def param_trait(t, generics, crate):
    inner, _ = unref(t)
    bounds = trait_bounds_of(inner, generics)
    if bounds is not None:
        return choice_trait(bounds)
    k, v = first(inner)
    if k == 'resolved_path' and path_last(v) in ('Arc', 'Box') and angle_args(v):
        a0 = angle_args(v)['args'][0]['type']
        ak, av = first(a0)
        if ak == 'dyn_trait':
            from traits import IMPLEMENTABLE, rs_ty
            for x in av['traits']:
                if path_last(x['trait']) in IMPLEMENTABLE:
                    w = 'std::sync::Arc' if path_last(v) == 'Arc' else 'Box'
                    return path_last(x['trait']), f'{w}::new({{x}}) as {w}<{rs_ty(a0, crate)}>'
    return None, None


def choices_for(tr):
    from traits import trait_choices
    if tr == 'Preset':
        return list(PRESETS) + trait_choices('Preset')
    return trait_choices(tr)


def choice_name(c):
    if isinstance(c, str):
        return c
    from traits import choice_suffix
    return choice_suffix(c)


def assoc_output(trait, name):
    for c in angle_args(trait)['constraints']:
        if c['name'] == name and 'equality' in c['binding']:
            return c['binding']['equality']['type']
    return None


class In:
    def __init__(self):
        self.rs_params = []
        self.rs_prep = []
        self.rs_inner = []
        self.rs_arg = None
        self.cs_sys = []
        self.cs_param = None
        self.cs_prep = []
        self.cs_fixed = []
        self.cs_args = []


def unref(t):
    k, v = first(t)
    if k == 'borrowed_ref':
        return v['type'], ('&mut' if v['is_mutable'] else '&')
    return t, None


def in_param(name, t, crate, generics, is_async, preset=None):
    p = In()
    rn = 'a_' + name
    cn = '@' + name
    inner, refk = unref(t)
    k, v = first(inner)

    from traits import closure_of, closure_param
    clo = closure_of(t, crate, generics)
    if clo is not None:
        f = CURRENT_FN[0]
        key = f'{f.owner.path}::{f.rust_name}' if f.owner else f'{f.module}::{f.rust_name}'
        return closure_param(p, name, clo, key)

    tr, wrap = param_trait(t, generics, crate)
    if tr is not None and trait_bounds_of(inner, generics) is None:
        if preset is None:
            raise Skip(f'parameter {name}: {tr}')
        from traits import choice_param
        return choice_param(p, name, preset, wrap, is_async)
    bounds = trait_bounds_of(inner, generics)
    if bounds is not None:
        names = [path_last(b) for b in bounds]
        if tr is not None:
            if preset is None:
                raise Skip(f'parameter {name}: {tr}')
            if isinstance(preset, str):
                p.rs_arg = f'{PRESET_PATH}::{preset}'
                p.cs_param = f'global::AWIroh.Endpoint.Presets.{preset} {cn}'
                return p
            from traits import choice_param
            return choice_param(p, name, preset, wrap, is_async)
        if 'Into' in names:
            b = bounds[names.index('Into')]
            target = angle_args(b)['args'][0]['type']
            return in_param(name, target, crate, generics, is_async)
        if 'AsRef' in names:
            b = bounds[names.index('AsRef')]
            target = angle_args(b)['args'][0]['type']
            if first(target) == ('slice', {'primitive': 'u8'}):
                return in_param(name, {'borrowed_ref': {'lifetime': None, 'is_mutable': False, 'type': target}}, crate, generics, is_async)
            if first(target) == ('primitive', 'str'):
                return in_param(name, {'borrowed_ref': {'lifetime': None, 'is_mutable': False, 'type': target}}, crate, generics, is_async)
            raise Skip(f'parameter {name}: AsRef<{ty_str(target)}>')
        if 'IntoIterator' in names:
            item = assoc_output(bounds[names.index('IntoIterator')], 'Item')
            if item is None:
                raise Skip(f'parameter {name}: IntoIterator without an Item')
            item = concrete(item, generics)
            borrowed = first(item)[0] == 'borrowed_ref'
            elem = first(item)[1]['type'] if borrowed else item
            vec = {'resolved_path': {'path': 'Vec', 'id': None, 'args': {'angle_bracketed': {'args': [{'type': elem}], 'constraints': []}}}}
            p = in_param(name, vec, crate, generics, is_async)
            if borrowed:
                p.rs_arg = f'{p.rs_arg}.iter()' + ('.map(|x| x.as_str())' if first(elem) == ('primitive', 'str') else '')
            return p
        if 'ToSocketAddr' in names:
            return in_param(name, {'resolved_path': {'path': 'SocketAddr', 'id': None, 'args': None}}, crate, generics, is_async)
        if names == ['ToString'] or names == ['Display']:
            return in_param(name, {'borrowed_ref': {'lifetime': None, 'is_mutable': False, 'type': {'primitive': 'str'}}}, crate, generics, is_async)
        raise Skip(f'parameter {name}: ' + '+'.join(names))

    if k == 'slice' and first(v) == ('primitive', 'u8') and refk is not None:
        mut = refk == '&mut'
        p.rs_params = [f'{rn}_ptr: *{"mut" if mut else "const"} u8', f'{rn}_len: usize']
        p.cs_sys = [f'byte* {rn}_ptr', f'nuint {rn}_len']
        if is_async:
            p.rs_prep.append(f'let {rn}_ptr = crate::rt::SendPtr({rn}_ptr as *mut u8);')
            p.rs_inner.append(f'let {rn} = unsafe {{ slice_from_raw{"_mut" if mut else ""}({rn}_ptr.get(), {rn}_len) }};')
            p.cs_param = f'global::System.{"Memory" if mut else "ReadOnlyMemory"}<byte> {cn}'
            p.cs_prep.append(f'byte* __{rn} = __op.Pin({cn});')
            p.cs_args = [f'__{rn}', f'(nuint){cn}.Length']
        else:
            p.rs_inner.append(f'let {rn} = unsafe {{ slice_from_raw{"_mut" if mut else ""}({rn}_ptr, {rn}_len) }};')
            p.cs_param = f'global::System.{"Span" if mut else "ReadOnlySpan"}<byte> {cn}'
            p.cs_fixed.append(f'fixed (byte* __{rn} = {cn})')
            p.cs_args = [f'__{rn}', f'(nuint){cn}.Length']
        p.rs_arg = rn
        return p

    if k == 'resolved_path':
        c2, it = canon(crate, v['id'])
        b = BYKEY.get((c2, it['id'])) if it is not None and '_ext' not in it else None
        if b is None and path_last(v) == 'Arc':
            a0 = angle_args(v)['args'][0]['type']
            ik, iv = first(a0)
            if ik == 'resolved_path':
                c3, it3 = canon(crate, iv['id'])
                b3 = BYKEY.get((c3, it3['id'])) if it3 is not None and '_ext' not in it3 else None
                if b3 is not None and b3.kind == 'opaque':
                    if not implements(b3, 'Clone'):
                        raise Skip(f'parameter {name}: Arc<{b3.name}> needs Clone')
                    p.rs_params = [f'{rn}: *const {b3.sys}']
                    p.cs_sys = [f'{b3.sys}* {rn}']
                    p.rs_prep.append(f'let {rn} = std::sync::Arc::new(unsafe {{ (*{rn}).clone() }});')
                    p.rs_arg = rn
                    p.cs_param = f'{b3.wr} {cn}'
                    p.cs_args = [f'{"__op" if is_async else "__a"}.Keep({cn}).Ptr']
                    return p
        if b is not None and b.kind == 'opaque':
            p.cs_param = f'{b.wr} {cn}'
            if refk is None:
                p.rs_params = [f'{rn}: *mut {b.sys}']
                p.cs_sys = [f'{b.sys}* {rn}']
                p.rs_prep.append(f'let {rn} = unsafe {{ *Box::from_raw({rn}) }};')
                p.rs_arg = rn
                p.cs_args = [f'{cn}.Release()']
                return p
            mut = refk == '&mut'
            p.rs_params = [f'{rn}: *{"mut" if mut else "const"} {b.sys}']
            p.cs_sys = [f'{b.sys}* {rn}']
            if is_async:
                if not mut and implements(b, 'Clone'):
                    p.rs_prep.append(f'let {rn} = unsafe {{ (*{rn}).clone() }};')
                    p.rs_arg = f'&{rn}'
                else:
                    p.rs_prep.append(f'let {rn} = crate::rt::SendPtr({rn} as *mut {b.sys});')
                    p.rs_inner.append(f'let {rn} = unsafe {{ &{"mut " if mut else ""}*{rn}.get() }};')
                    p.rs_arg = rn
                p.cs_args = [f'__op.Keep({cn}).Ptr']
            else:
                p.rs_inner.append(f'let {rn} = unsafe {{ &{"mut " if mut else ""}*{rn} }};')
                p.rs_arg = rn
                p.cs_args = [f'__a.Keep({cn}).Ptr']
            return p

    if k == 'array' and first(v['type']) == ('primitive', 'u8'):
        n = int(v['len'])
        p.rs_params = [f'{rn}_ptr: *const u8']
        p.cs_sys = [f'byte* {rn}_ptr']
        p.rs_prep.append(f'let {rn} = unsafe {{ *({rn}_ptr as *const [u8; {n}]) }};')
        p.rs_arg = f'&{rn}' if refk else rn
        p.cs_param = f'byte[] {cn}'
        p.cs_prep.append(f'if ({cn}.Length != {n}) throw new global::System.ArgumentException("expected {n} bytes", nameof({cn}));')
        p.cs_fixed.append(f'fixed (byte* __{rn} = {cn})')
        p.cs_args = [f'__{rn}']
        if is_async:
            raise Skip(f'parameter {name}: array in an async call')
        return p
    if refk == '&mut':
        raise Skip(f'parameter {name}: &mut {ty_str(inner)}')
    m = m_vec(mt(v, crate)) if k == 'slice' else mt(inner, crate)
    if m is not SKIP and (m.tosys is None or m.take is None):
        raise Skip(f'parameter {name}: {ty_str(inner)} has no C# conversion')
    if m is SKIP:
        raise Skip(f'parameter {name}: {ty_str(inner)}')
    if m.frm is None:
        raise Skip(f'parameter {name}: {ty_str(inner)} can\'t be built from C#')
    if m.ptr:
        if m.opaque is None:
            raise Skip(f'parameter {name}: {ty_str(inner)} (boxed)')
        p.rs_params = [f'{rn}: *mut {m.opaque.sys}']
        p.cs_sys = [f'{m.opaque.sys}* {rn}']
        p.rs_prep.append(f'let {rn} = std::mem::ManuallyDrop::new(awiroh_Box({rn}));')
        src = f'&*{rn}'
        by_value = True
    else:
        by_value = m.pod
        p.rs_params = [f'{rn}: {m.rs if by_value else "*const " + m.rs}']
        p.cs_sys = [f'{m.cs} {rn}' if by_value else f'{m.cs}* {rn}']
        src = f'&{rn}' if by_value else f'unsafe {{ &*{rn} }}'
    p.rs_prep.append(f'let {rn} = {m.frm(src)};')
    if refk is not None:
        sv = first(inner)
        if sv[0] == 'primitive' and sv[1] == 'str' and first(t)[1].get('lifetime') == "'static":
            p.rs_arg = f'Box::leak({rn}.into_boxed_str())'
        elif sv[0] == 'primitive' and sv[1] == 'str':
            p.rs_arg = f'{rn}.as_str()'
        else:
            p.rs_arg = f'&{rn}'
    else:
        p.rs_arg = rn
    p.cs_param = f'{m.wr} {cn}'
    arena = '__a'
    if by_value:
        p.cs_args = [m.tosys(cn, arena)]
    else:
        p.cs_prep.append(f'var __{rn} = {m.tosys(cn, arena)};')
        p.cs_args = [f'&__{rn}']
    return p


def dyn_handle_of(t):
    k, v = first(t)
    if k != 'resolved_path' or path_last(v) != 'Box' or not angle_args(v):
        return None
    ik, iv = first(angle_args(v)['args'][0]['type'])
    if ik != 'dyn_trait':
        return None
    names = [path_last(x['trait']) for x in iv['traits']]
    for d in TYPES.values():
        if isinstance(d, DynT) and d.dyn_trait in names:
            return d
    return None


def out_conv(t, crate, generics):
    if t is None:
        return None, None
    d = dyn_handle_of(t)
    if d is not None:
        m = m_bound(d)
        return m, m.to
    k, v = first(t)
    if k == 'tuple' and not v:
        return None, None
    if k == 'borrowed_ref':
        it = v['type']
        ik, iv = first(it)
        if ik == 'slice':
            m = m_vec(mt(iv, crate))
            if m.to is None:
                raise Skip(f'return &[{ty_str(iv)}]')
            return m, lambda e: m.to(f'{e}.to_vec()')
        if ik == 'primitive' and iv == 'str':
            m = m_string()
            return m, lambda e: m.to(e)
        if ik == 'array':
            return out_conv(it, crate, generics)
        m = mt(it, crate)
        if m is SKIP or m.to is None:
            raise Skip(f'return &{ty_str(it)}')
        if m.opaque is not None and not implements(m.opaque, 'Clone'):
            raise Skip(f'return &{m.opaque.name} needs Clone')
        if m.byref:
            return m, lambda e: m.to(f'(*{e})')
        return m, lambda e: m.to(f'{e}.clone()')
    if k == 'tuple' and v:
        parts = [out_conv(x, crate, generics) for x in v]
        if any(pm is None for pm, _ in parts):
            raise Skip('return tuple with ()')
        m = m_tuple([pm for pm, _ in parts])
        names = [f't{i}' for i in range(len(parts))]
        return m, lambda e: (f'{{ let ({", ".join(names)}) = {e}; awiroh_Tuple{len(parts)} {{ '
                             + ', '.join(f'_{i}: {pc(names[i])}' for i, (_, pc) in enumerate(parts)) + ' } }')
    if k == 'array':
        m = m_vec(mt(v['type'], crate))
        if m.to is None:
            raise Skip(f'return [{ty_str(v["type"])}; N]')
        return m, lambda e: f'awiroh_Vec::new({e}.to_vec())'
    if k == 'impl_trait':
        bounds = [b['trait_bound']['trait'] for b in v if 'trait_bound' in b]
        names = [path_last(b) for b in bounds]
        if 'Watcher' in names:
            from traits import watcher_m
            m = watcher_m(assoc_output(bounds[names.index('Watcher')], 'Value'), crate)
            return m, m.to
        if 'Stream' in names:
            from traits import rstream_m
            m = rstream_m(assoc_output(bounds[names.index('Stream')], 'Item'), crate)
            return m, m.to
        if 'Display' in names:
            m = m_string()
            return m, lambda e: f'awiroh_String::new(({e}).to_string())'
        if 'Iterator' in names:
            item_t = assoc_output(bounds[names.index('Iterator')], 'Item')
            im, ic = out_conv(item_t, crate, generics)
            if im is None:
                raise Skip('return impl Iterator<Item = ()>')
            m = m_vec(im)
            return m, lambda e: f'awiroh_Vec::new({e}.map(|x| {ic("x")}).collect())'
        raise Skip('return impl ' + '+'.join(names))
    if k == 'resolved_path':
        last = path_last(v)
        args = angle_args(v)['args']
        if last == 'BoxStream' and args:
            from traits import rstream_m
            m = rstream_m(args[0]['type'], crate)
            return m, m.to
        if last == 'Option' and args and first(args[0]['type'])[0] == 'resolved_path' and path_last(first(args[0]['type'])[1]) == 'BoxStream':
            from traits import rstream_m
            m = m_option(rstream_m(angle_args(first(args[0]['type'])[1])['args'][0]['type'], crate))
            return m, m.to
        if last == 'Result' and args:
            okm, okc = out_conv(args[0]['type'], crate, generics)
            errm, errc = out_conv(args[1]['type'], crate, generics) if len(args) > 1 else (None, None)
            if errm is None:
                raise Skip('return Result<_, ()>')
            m = m_result(okm, errm)
            okc2 = okc if okm is not None else (lambda e: 'awiroh_Unit::default()')
            return m, lambda e: f'awiroh_Result::new({e}.map(|v| {okc2("v")}).map_err(|e| {errc("e")}))'
        if last == 'Option' and args:
            a0 = args[0]['type']
            direct = None
            if first(a0)[0] != 'borrowed_ref':
                try:
                    direct = mt(t, crate)
                except Unmapped:
                    direct = None
                if direct is SKIP or (direct is not None and (direct.to is None or direct.take is None)):
                    direct = None
            if first(a0)[0] == 'borrowed_ref' or direct is None:
                im, ic = out_conv(a0, crate, generics)
                m = m_option(im)
                if m.to is None:
                    raise Skip(f'return Option<{ty_str(a0)}>')
                if im.ptr:
                    return m, lambda e: f'match {e} {{ Some(x) => {ic("x")}, None => awiroh_Box::null() }}'
                return m, lambda e: f'awiroh_Option::new({e}.map(|x| {ic("x")}))'
    m = mt(t, crate)
    if m is SKIP or m.to is None or m.take is None:
        raise Skip(f'return {ty_str(t)}')
    return m, m.to


class Fn:
    def __init__(self, owner, rust_name, docs, sig, generics, is_async, crate, call, export, cs_name,
                 self_kind=None, ret_t=None, static=False, module=None, trait=None, preset=None, trait_args=None):
        self.owner = owner
        self.rust_name = rust_name
        self.docs = docs
        self.sig = sig
        self.generics = generics
        self.is_async = is_async
        self.crate = crate
        self.call = call
        self.export = export
        self.cs_name = cs_name
        self.self_kind = self_kind
        self.ret_t = ret_t
        self.static = static
        self.module = module
        self.trait = trait
        self.preset = preset
        self.iface = None
        self.deprecation = None
        self.is_unsafe = False


def self_kind_of(sig):
    if not sig['inputs']:
        return None, []
    n, t = sig['inputs'][0]
    if n != 'self':
        return None, sig['inputs']
    k, v = first(t)
    if k == 'generic' and v == 'Self':
        return 'value', sig['inputs'][1:]
    if k == 'borrowed_ref' and first(v['type']) == ('generic', 'Self'):
        return ('mut' if v['is_mutable'] else 'ref'), sig['inputs'][1:]
    if k == 'resolved_path' and path_last(v) == 'Arc' and first(angle_args(v)['args'][0]['type']) == ('generic', 'Self'):
        return 'arc', sig['inputs'][1:]
    raise Skip('self: ' + ty_str(t))


def future_output(b):
    d = J[b.key[0]]
    _, v = first(b.item['inner'])
    for iid in v.get('impls', []):
        im = d['index'][str(iid)]['inner']['impl']
        if im['trait'] is not None and path_last(im['trait']) in ('Future', 'IntoFuture') and im.get('blanket_impl') is None:
            for x in im['items']:
                xi = d['index'][str(x)]
                if 'assoc_type' in xi['inner'] and xi['name'] == 'Output':
                    return xi['inner']['assoc_type']['type'], d
    return None, None


def has_lifetime(b):
    _, v = first(b.item['inner'])
    return any('lifetime' in g['kind'] for g in v.get('generics', {}).get('params', []))


def has_own_methods(b):
    d = J[b.key[0]]
    _, v = first(b.item['inner'])
    for iid in v.get('impls', []):
        im = d['index'][str(iid)]['inner']['impl']
        if im['trait'] is None and any('function' in d['index'][str(x)]['inner'] for x in im['items']):
            return True
    return False


def returned_future(ret_t, crate):
    if ret_t is None:
        return None
    k, v = first(ret_t)
    if k == 'impl_trait':
        for b in v:
            if 'trait_bound' in b and path_last(b['trait_bound']['trait']) == 'Future':
                return ('impl', assoc_output(b['trait_bound']['trait'], 'Output'), crate)
        return None
    if k != 'resolved_path' or v['id'] is None:
        return None
    c2, it = canon(crate, v['id'])
    if it is None or '_ext' in it:
        return None
    b = BYKEY.get((c2, it['id']))
    if b is None or b.kind != 'opaque':
        return None
    out, d = future_output(b)
    if out is None or has_own_methods(b):
        return None
    return ('type', out, b.key[0])


def impl_applies(im):
    for a in angle_args(first(im['for'])[1]).get('args', []) if first(im['for'])[0] == 'resolved_path' else []:
        if 'type' in a:
            ak, av = first(a['type'])
            if ak == 'resolved_path' and path_last(av) not in IMPL_ARGS_OK:
                return False
    return True


def impl_trait_fns(t, trait, rp):
    from traits import TRAITS
    tr = TRAITS[trait]
    out = []
    for me in tr.methods:
        try:
            sk, _ = self_kind_of(me.sig)
        except Skip as e:
            SKIPPED.append((f'{t.path}::{me.name} ({trait})', str(e)))
            continue
        if isinstance(t, DynT):
            recv = {'ref': '&**{0}', 'mut': '&mut **{0}'}.get(sk)
            if recv is None:
                SKIPPED.append((f'{t.path}::{me.name}', f'self: {sk} on a trait object'))
                continue
            call = lambda this, args, n=me.name, recv=recv: f'{tr.path_rs}::{n}({", ".join([recv.format(this)] + args)})'
        else:
            call = lambda this, args, n=me.name: f'<{rp} as {tr.path_rs}>::{n}({", ".join([this] + args)})'
        f = Fn(t, me.name, me.docs, me.sig, me.generics, me.async_kind is not None, tr.crate, call,
               f'{t.sys}_{trait}_{me.name}', pascal(me.name), self_kind=sk, ret_t=me.sig['output'], static=False)
        f.deprecation = None
        f.is_unsafe = False
        f.iface = trait
        out.append(f)
    return out


def collect():
    fns = []
    for t in TYPES.values():
        d = J[t.key[0]]
        _, v = first(t.item['inner'])
        rp = rust_type_path(t)
        traits_seen = {}
        for iid in v.get('impls', []):
            im = d['index'][str(iid)]['inner']['impl']
            if im.get('is_synthetic') or im.get('blanket_impl') is not None or not impl_applies(im):
                continue
            tr = path_last(im['trait']) if im['trait'] is not None else None
            if tr is None:
                for x in im['items']:
                    xi = d['index'][str(x)]
                    if 'function' not in xi['inner'] or xi['visibility'] != 'public':
                        continue
                    if cfg_disabled(xi) or cfg_disabled(d['index'][str(iid)]):
                        SKIPPED.append((f'{t.path}::{xi["name"]}', 'behind a disabled cargo feature'))
                        continue
                    f = xi['inner']['function']
                    gens = {'params': im['generics']['params'] + f['generics']['params'],
                            'where_predicates': im['generics']['where_predicates'] + f['generics']['where_predicates']}
                    try:
                        sk, _ = self_kind_of(f['sig'])
                    except Skip as e:
                        SKIPPED.append((f'{t.path}::{xi["name"]}', str(e)))
                        continue
                    name = xi['name']
                    trs = [param_trait(pt, gens, t.key[0])[0] for _, pt in f['sig']['inputs']]
                    trs = [x for x in trs if x is not None]
                    if len(trs) > 1:
                        SKIPPED.append((f'{t.path}::{xi["name"]}', 'more than one trait-typed parameter'))
                        continue
                    for preset in (choices_for(trs[0]) if trs else [None]):
                        call = (lambda this, args, name=name: f'{this}.{name}({", ".join(args)})') if sk else \
                               (lambda this, args, name=name, rp=rp: f'{rp}::{name}({", ".join(args)})')
                        fns.append(Fn(t, name, xi['docs'], f['sig'], gens, f['header']['is_async'], t.key[0], call,
                                      f'{t.sys}_{name}' + (f'_{choice_name(preset)}' if preset else ''), pascal(name),
                                      self_kind=sk, ret_t=f['sig']['output'], static=sk is None, preset=preset))
                        fns[-1].deprecation = xi.get('deprecation')
                        fns[-1].is_unsafe = f['header']['is_unsafe']
                continue
            from traits import IMPLEMENTABLE
            if tr in IMPLEMENTABLE and t.kind == 'opaque':
                fns += impl_trait_fns(t, tr, rp)
                continue
            fns += trait_fns(t, tr, im, d, rp, traits_seen)
        if isinstance(t, DynT):
            fns += impl_trait_fns(t, t.dyn_trait, rp)
    for (crate, it, path) in module_functions():
        if cfg_disabled(it):
            SKIPPED.append(('::'.join(path), 'behind a disabled cargo feature'))
            continue
        f = it['inner']['function']
        rp = '::'.join(path)
        fns.append(Fn(None, path[-1], it['docs'], f['sig'], f['generics'], f['header']['is_async'], crate,
                      lambda this, args, rp=rp: f'{rp}({", ".join(args)})', '_'.join(path), pascal(path[-1]),
                      ret_t=f['sig']['output'], static=True, module=ns_for(mods_of(path))))
        fns[-1].deprecation = it.get('deprecation')
        fns[-1].is_unsafe = f['header']['is_unsafe']
    return fns


def trait_fns(t, tr, im, d, rp, seen):
    out = []
    sig_of = lambda name: next((d['index'][str(x)] for x in im['items'] if d['index'][str(x)]['name'] == name), None)
    targs = angle_args(im['trait'])['args']

    def mk(rust_name, call, export, cs_name, sig, self_kind, ret_t, static, docs=None, is_async=False):
        f = Fn(t, rust_name, docs, sig, im['generics'], is_async, t.key[0], call, export, cs_name, self_kind=self_kind,
               ret_t=ret_t, static=static, trait=tr)
        return f

    self_ref = {'borrowed_ref': {'lifetime': None, 'is_mutable': False, 'type': {'generic': 'Self'}}}
    string_t = {'resolved_path': {'path': 'String', 'id': STRING_ID[1], 'args': None}}
    if tr == 'Display':
        if t.kind == 'tagged' and t.is_error:
            return []
        out.append(mk('to_string', lambda this, a: f'{this}.to_string()', f'{t.sys}_to_string', 'ToString',
                      {'inputs': [['self', self_ref]], 'output': string_t}, 'ref', string_t, False))
    elif tr == 'FromStr':
        err = next((d['index'][str(x)]['inner']['assoc_type']['type'] for x in im['items']
                    if 'assoc_type' in d['index'][str(x)]['inner'] and d['index'][str(x)]['name'] == 'Err'), None)
        res = {'resolved_path': {'path': 'Result', 'id': None, 'args': {'angle_bracketed': {'args': [{'type': {'generic': 'Self'}}, {'type': err}], 'constraints': []}}}}
        strref = {'borrowed_ref': {'lifetime': None, 'is_mutable': False, 'type': {'primitive': 'str'}}}
        out.append(mk('from_str', lambda this, a: f'<{rp} as std::str::FromStr>::from_str({a[0]})', f'{t.sys}_from_str', 'Parse',
                      {'inputs': [['s', strref]], 'output': res}, None, res, True))
    elif tr == 'Clone' and t.kind == 'opaque':
        out.append(mk('clone', lambda this, a: f'{this}.clone()', f'{t.sys}_clone', 'Clone',
                      {'inputs': [['self', self_ref]], 'output': {'generic': 'Self'}}, 'ref', {'generic': 'Self'}, False))
    elif tr == 'PartialEq' and t.kind in ('opaque', 'newtype') and (not targs or first(targs[0]['type']) == ('generic', 'Self')
                                                                    or (first(targs[0]['type'])[0] == 'resolved_path' and canon(t.key[0], first(targs[0]['type'])[1]['id'])[1] is t.item)):
        out.append(mk('eq', lambda this, a: f'PartialEq::eq({this}, {a[0]})', f'{t.sys}_eq', 'Equals',
                      {'inputs': [['self', self_ref], ['other', self_ref]], 'output': {'primitive': 'bool'}}, 'ref', {'primitive': 'bool'}, False))
    elif tr == 'Hash' and t.kind in ('opaque', 'newtype'):
        out.append(mk('hash', lambda this, a: f'{{ use std::hash::{{Hash, Hasher}}; let mut h = std::collections::hash_map::DefaultHasher::new(); {this}.hash(&mut h); h.finish() }}',
                      f'{t.sys}_hash', 'GetHashCode', {'inputs': [['self', self_ref]], 'output': {'primitive': 'u64'}}, 'ref', {'primitive': 'u64'}, False))
    elif tr == 'Ord' and t.kind in ('opaque', 'newtype'):
        out.append(mk('cmp', lambda this, a: f'(Ord::cmp({this}, {a[0]}) as i8)', f'{t.sys}_cmp', 'CompareTo',
                      {'inputs': [['self', self_ref], ['other', self_ref]], 'output': {'primitive': 'i8'}}, 'ref', {'primitive': 'i8'}, False))
    elif tr == 'Default':
        out.append(mk('default', lambda this, a: f'<{rp} as Default>::default()', f'{t.sys}_default', 'Default',
                      {'inputs': [], 'output': {'generic': 'Self'}}, None, {'generic': 'Self'}, True))
    elif tr in ('From', 'TryFrom') and targs and not im['generics']['params']:
        src = targs[0]['type']
        n = seen.setdefault(tr, 0)
        seen[tr] = n + 1
        snake = 'from' if tr == 'From' else 'try_from'
        if tr == 'From':
            ret = {'generic': 'Self'}
        else:
            err = next((d['index'][str(x)]['inner']['assoc_type']['type'] for x in im['items']
                        if 'assoc_type' in d['index'][str(x)]['inner'] and d['index'][str(x)]['name'] == 'Error'), None)
            ret = {'resolved_path': {'path': 'Result', 'id': None, 'args': {'angle_bracketed': {'args': [{'type': {'generic': 'Self'}}, {'type': err}], 'constraints': []}}}}
        out.append(mk(snake, lambda this, a, tr=tr: f'<{rp} as {tr}<_>>::{"from" if tr == "From" else "try_from"}({a[0]})',
                      f'{t.sys}_{snake}_{n}', 'From' if tr == 'From' else 'TryFrom',
                      {'inputs': [['value', src]], 'output': ret}, None, ret, True))
    elif tr in ('Future', 'IntoFuture') and t.kind == 'opaque' and has_own_methods(t) and not has_lifetime(t):
        o, _ = future_output(t)
        if o is not None:
            out.append(mk('await', lambda this, a: f'{this}.await' if tr == 'Future' else f'{this}.into_future().await', f'{t.sys}_await', 'Await',
                          {'inputs': [['self', {'generic': 'Self'}]], 'output': o}, 'value', o, False, is_async=True,
                          docs=None))
            out[-1].future_self = True
    elif tr == 'Iterator' and t.kind == 'opaque':
        item_t = next((d['index'][str(x)]['inner']['assoc_type']['type'] for x in im['items']
                       if 'assoc_type' in d['index'][str(x)]['inner'] and d['index'][str(x)]['name'] == 'Item'), None)
        opt_t = {'resolved_path': {'path': 'Option', 'id': OPTION_ID[1], 'args': {'angle_bracketed': {'args': [{'type': item_t}], 'constraints': []}}}}
        out.append(mk('next', lambda this, a: f'Iterator::next({this})', f'{t.sys}_next', 'Next',
                      {'inputs': [['self', {'borrowed_ref': {'lifetime': None, 'is_mutable': True, 'type': {'generic': 'Self'}}}]], 'output': opt_t},
                      'mut', opt_t, False))
    elif tr == 'Stream' and t.kind == 'opaque':
        item_t = next((d['index'][str(x)]['inner']['assoc_type']['type'] for x in im['items']
                       if 'assoc_type' in d['index'][str(x)]['inner'] and d['index'][str(x)]['name'] == 'Item'), None)
        opt_t = {'resolved_path': {'path': 'Option', 'id': OPTION_ID[1], 'args': {'angle_bracketed': {'args': [{'type': item_t}], 'constraints': []}}}}
        out.append(mk('next', lambda this, a: f'futures_util::StreamExt::next({this})', f'{t.sys}_next', 'Next',
                      {'inputs': [['self', {'borrowed_ref': {'lifetime': None, 'is_mutable': True, 'type': {'generic': 'Self'}}}]], 'output': opt_t},
                      'mut', opt_t, False, is_async=True))
    return out


def find_path_id(crate, last):
    for k, v in J[crate]['paths'].items():
        if v['path'][-1] == last and v['kind'] in ('struct', 'enum'):
            return (crate, int(k))
    raise SystemExit(f'no id for {last} in {crate}')


STRING_ID = (None, None)
OPTION_ID = (None, None)
SOCKETADDR_ID = (None, None)


def module_functions():
    found = OrderedDict()

    def walk_f(crate, mod_id, path, seen):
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
                    walk_f(c2, it2['id'], path, seen)
                else:
                    vis_f(c2, it2, path + (v['name'],), seen)
            else:
                vis_f(crate, it, path + (it['name'],), seen)

    def vis_f(crate, it, path, seen):
        k, _ = first(it['inner'])
        if k == 'module':
            if (crate, it['id']) in seen:
                return
            seen.add((crate, it['id']))
            walk_f(crate, it['id'], path, seen)
        elif k == 'function':
            found.setdefault((crate, it['id']), (crate, it, []))[2].append(path)

    for r in ROOTS:
        walk_f(r, J[r]['root'], (r,), set())
    out = []
    for (crate, it, paths) in found.values():
        paths = [p for p in paths if not '::'.join(p).startswith(FUNC_SKIP_MODS)]
        if not paths:
            continue
        pref = [p for p in paths if crate == 'iroh_dns' and p[1] == 'dns']
        out.append((crate, it, pref[0] if pref else max(paths, key=len)))
    return out


class Bound:
    pass


def bind(f):
    CURRENT_SELF[0] = f.owner
    CURRENT_FN[0] = f
    crate = getattr(f, 'crate_override', None) or f.crate
    _, params = self_kind_of(f.sig) if f.sig['inputs'] and f.sig['inputs'][0][0] == 'self' else (None, f.sig['inputs'])
    if f.trait is not None:
        params = [p for p in f.sig['inputs'] if p[0] != 'self']
    ret_t = f.ret_t
    is_async = f.is_async
    fut = None if is_async else returned_future(ret_t, f.crate)
    if fut is not None:
        is_async = True
        ret_t = fut[1]
        crate = fut[2]
    if f.owner is not None and f.owner.kind != 'opaque' and f.self_kind == 'mut':
        raise Skip('&mut self on a value type')
    ins = [in_param(n, t, f.crate, f.generics, is_async, f.preset) for (n, t) in params]
    this = In()
    o = f.owner
    if f.self_kind is not None:
        if o.kind == 'opaque':
            this.rs_params = [f'this: *{"mut" if f.self_kind != "ref" else "const"} {o.sys}']
            this.cs_sys = [f'{o.sys}* self']
            if f.self_kind == 'value':
                this.rs_prep.append('let this = unsafe { *Box::from_raw(this) };')
                this.cs_args = ['Release()']
                this.rs_arg = 'this'
            elif f.self_kind == 'arc':
                if not implements(o, 'Clone'):
                    raise Skip(f'self: Arc<{o.name}> needs Clone')
                this.rs_prep.append('let this = std::sync::Arc::new(unsafe { (*this).clone() });')
                this.cs_args = ['Ptr']
                this.rs_arg = 'this'
            elif is_async:
                if f.self_kind == 'ref' and implements(o, 'Clone'):
                    this.rs_prep.append('let this = unsafe { (*this).clone() };')
                    this.rs_arg = '(&this)'
                else:
                    this.rs_prep.append(f'let this = crate::rt::SendPtr(this as *mut {o.sys});')
                    this.rs_inner.append(f'let this = unsafe {{ &{"mut " if f.self_kind == "mut" else ""}*this.get() }};')
                    this.rs_arg = 'this'
                this.cs_args = ['Ptr']
            else:
                this.rs_inner.append(f'let this = unsafe {{ &{"mut " if f.self_kind == "mut" else ""}*this }};')
                this.rs_arg = 'this'
                this.cs_args = ['Ptr']
        else:
            m = m_bound(o)
            if m.frm is None:
                raise Skip(f'self: {o.name} can\'t be built from C#')
            by_value = m.pod
            this.rs_params = [f'this: {m.rs if by_value else "*const " + m.rs}']
            this.cs_sys = [f'{m.cs} self' if by_value else f'{m.cs}* self']
            this.rs_prep.append(f'let this = {m.frm("&this" if by_value else "unsafe { &*this }")};')
            this.rs_arg = 'this' if f.self_kind == 'value' else '(&this)'
            if by_value:
                this.cs_args = ['inner']
            else:
                this.cs_prep.append('var __self = ToSys(__a);')
                this.cs_args = ['&__self']
    rm, rconv = out_conv(ret_t, crate, f.generics)
    if is_async and fut is not None and fut[0] == 'type':
        call = lambda: f'{f.call(this.rs_arg, [i.rs_arg for i in ins])}.await'
    elif is_async and getattr(f, 'future_self', False):
        call = lambda: f.call(this.rs_arg, [i.rs_arg for i in ins])
    elif is_async:
        call = lambda: f'{f.call(this.rs_arg, [i.rs_arg for i in ins])}.await'
    else:
        call = lambda: f.call(this.rs_arg, [i.rs_arg for i in ins])
    b = Bound()
    b.f, b.ins, b.this, b.rm, b.rconv, b.is_async, b.call = f, ins, this, rm, rconv, is_async, call()
    if f.is_unsafe:
        b.call = f'unsafe {{ {b.call} }}'
    return b


def rs_fn(b):
    f = b.f
    params = [p for i in [b.this] + b.ins for p in i.rs_params]
    prep = [s for i in [b.this] + b.ins for s in i.rs_prep]
    inner = [s for i in [b.this] + b.ins for s in i.rs_inner]
    o = ['#[unsafe(no_mangle)]']
    if b.is_async:
        params.append(CB_RS)
        o.append(f'pub unsafe extern "C" fn {f.export}({", ".join(params)}) -> *mut crate::rt::awiroh_Task {{')
        o.append('    crate::rt::sync(|| {')
        o += ['        ' + s for s in prep]
        o.append('        crate::rt::spawn(cb, user, async move {')
        o += ['            ' + s for s in inner]
        o.append(f'            let r = {b.call};')
        o.append(f'            {b.rconv("r") if b.rm is not None else "let _ = r; awiroh_Unit::default()"}')
        o.append('        })')
        o.append('    })')
        o.append('}')
    else:
        ret = f' -> {b.rm.rs}' if b.rm is not None else ''
        o.append(f'pub unsafe extern "C" fn {f.export}({", ".join(params)}){ret} {{')
        o.append('    crate::rt::sync(|| {')
        o += ['        ' + s for s in prep + inner]
        if b.rm is not None:
            o.append(f'        let r = {b.call};')
            o.append(f'        {b.rconv("r")}')
        else:
            o.append(f'        {b.call};')
        o.append('    })')
        o.append('}')
    return o


CS_PRIMS = {'bool', 'byte', 'sbyte', 'short', 'ushort', 'int', 'uint', 'long', 'ulong', 'nint', 'nuint', 'float', 'double'}


def raw_cs(cs):
    return cs if cs in CS_PRIMS else 'IrohSys.' + cs


def needs_drop(m):
    return m is not None and not m.pod and not m.ptr


def cs_sys_fn(b):
    f = b.f
    params = [p for i in [b.this] + b.ins for p in i.cs_sys]
    if b.is_async:
        params.append(CB_CS)
        return [f'    [DllImport(Lib)] public static extern awiroh_Task* {f.export}({", ".join(params)});']
    ret = b.rm.cs if b.rm is not None else 'void'
    return [f'    [DllImport(Lib)] public static extern {ret} {f.export}({", ".join(params)});']


def cs_wr_fn(b, name, recv=None):
    f = b.f
    params = [i.cs_param for i in b.ins if i.cs_param is not None]
    args = [a for i in [b.this] + b.ins for a in i.cs_args]
    prep = [s for i in [b.this] + b.ins for s in i.cs_prep]
    fixed = [s for i in b.ins for s in i.cs_fixed]
    static = f.static or (f.owner is not None and f.owner.kind == 'cenum')
    ext_this = ''
    if recv is not None:
        rcv = {'Release()': f'{recv}.Release()', 'Ptr': f'{recv}.Ptr', 'inner': f'{recv}.inner'}
        args = [rcv.get(a, a) if i < len(b.this.cs_args) else a for i, a in enumerate(args)]
        prep = [x.replace('= ToSys(__a);', f'= {recv}.ToSys(__a);') for x in prep]
    if f.owner is not None and f.owner.kind == 'cenum' and f.self_kind is not None:
        params.insert(0, f'this {f.owner.wr} self')
        args = [f'(IrohSys.{f.owner.sys})self' if a == 'inner' else a for a in args]
    o = xmldoc(f.docs, '    ')
    if f.deprecation is not None:
        note = f.deprecation.get('note')
        o.append(f'    [global::System.Obsolete({cs_string(note)})]' if note else '    [global::System.Obsolete]')
    mods = 'public ' + ('static ' if static else '') + 'unsafe '
    if f.trait == 'Display' and f.owner.kind == 'cenum':
        name = 'ToDisplayString'
    elif f.trait == 'Display':
        mods = 'public override unsafe '
    if b.is_async:
        rw = b.rm.wr if b.rm is not None else None
        if rw == 'void':
            rw = None
        tret = 'global::System.Threading.Tasks.Task' + (f'<{rw}>' if rw else '')
        params.append('global::System.Threading.CancellationToken cancellationToken = default')
        o.append(f'    {mods}{tret} {name}({ext_this}{", ".join(params)})')
        o.append('    {')
        o.append('        using var __a = new IrohSys.Arena();')
        take = b.rm.take('__v') if b.rm is not None else None
        if rw:
            o.append(f'        var __op = new IrohSys.Pending<{rw}>(static __r =>')
            o.append('        {')
            o.append(f'            ref var __v = ref *({raw_cs(b.rm.cs)}*)__r;')
            o.append(f'            return {take};')
            o.append('        }, cancellationToken);')
        else:
            o.append('        var __op = new IrohSys.Pending<object?>(static __r =>')
            o.append('        {')
            if b.rm is not None and take:
                o.append(f'            ref var __v = ref *({raw_cs(b.rm.cs)}*)__r;')
                o.append(f'            {take};')
            o.append('            return null;')
            o.append('        }, cancellationToken);')
        if f.self_kind is not None and f.owner.kind == 'opaque' and f.self_kind != 'value':
            o.append(f'        __op.Keep({recv or "this"});')
        o += ['        ' + s for s in prep]
        args.append('&IrohSys.OnComplete')
        args.append('__op.UserData')
        o.append(f'        __op.Start(IrohSys.{f.export}({", ".join(args)}));')
        o.append('        return __op.Task;')
        o.append('    }')
        return o
    rw = b.rm.wr if b.rm is not None else 'void'
    if f.trait == 'Display':
        rw = 'string'
    nullable = f.owner is not None and f.owner.kind != 'newtype' and not is_pod(f.owner)
    if f.trait == 'Hash':
        o += ['    public override int GetHashCode()', '    {', '        ulong h = HashCore();', '        return (int)h ^ (int)(h >> 32);', '    }', '']
        name = 'HashCore'
        mods = 'private unsafe '
    if f.trait == 'PartialEq':
        o += [f'    public bool Equals({f.owner.wr}{"?" if nullable else ""} other)', '    {',
              '        return ' + ('other is not null && EqualsCore(other);' if nullable else 'EqualsCore(other);'), '    }', '']
        name = 'EqualsCore'
        mods = 'private unsafe '
    if f.trait == 'Ord':
        w = f.owner.wr
        o.append(f'    public int CompareTo({w}{"?" if f.owner.kind != "newtype" and not is_pod(f.owner) else ""} other)')
        o.append('    {')
        if f.owner.kind != 'newtype' and not is_pod(f.owner):
            o.append('        return other is null ? 1 : CompareToCore(other);')
        else:
            o.append('        return CompareToCore(other);')
        o.append('    }')
        o.append('')
        name = 'CompareToCore'
        mods = 'private unsafe '
    o.append(f'    {mods}{rw} {name}({ext_this}{", ".join(params)})')
    o.append('    {')
    o.append('        using var __a = new IrohSys.Arena();')
    o += ['        ' + s for s in prep]
    ind = '        '
    if fixed:
        o += [ind + s for s in fixed]
        o.append(ind + '{')
        ind += '    '
    call = f'IrohSys.{f.export}({", ".join(args)})'
    if b.rm is None:
        o.append(f'{ind}{call};')
        o.append(f'{ind}IrohSys.CheckPanic();')
    else:
        o.append(f'{ind}var __r = {call};')
        o.append(f'{ind}IrohSys.CheckPanic();')
        if b.rm.take is None:
            raise SystemExit(f'no take for {f.export}: {b.rm.rs} {b.rm.wr}')
        tk = b.rm.take('__r')
        if needs_drop(b.rm):
            DROPS[b.rm.cs] = b.rm.rs
            o.append(f'{ind}try')
            o.append(f'{ind}{{')
            o.append(f'{ind}    {"return " if rw != "void" else ""}{tk};')
            o.append(f'{ind}}}')
            o.append(f'{ind}finally')
            o.append(f'{ind}{{')
            o.append(f'{ind}    IrohSys.awiroh_drop_{b.rm.cs}(&__r);')
            o.append(f'{ind}}}')
        else:
            o.append(f'{ind}return {tk};')
    if fixed:
        o.append('        }')
    o.append('    }')
    return o


def iface_forwarders(t, bs):
    from traits import iface_sig, cs_ret_type
    o = []
    for tr in iface_impls(t, bs):
        for me in tr.methods:
            if me.ret.kind != 'trait':
                continue
            rt, name, ps = iface_sig(me)
            args = [p.split(' ')[-1] for p in ps]
            o += ['', f'    {rt} {tr.cs_iface}.{name}({", ".join(ps)}) => {name}({", ".join(args)});']
    return o


def cs_trait_extras(t, names):
    o = []
    w = t.wr
    if 'Equals' in names:
        o += ['', f'    public override bool Equals(object? obj)', '    {', f'        return obj is {w} other && Equals(other);', '    }',
              '', f'    public static bool operator ==({w}? left, {w}? right)' if t.kind == 'opaque' else f'    public static bool operator ==({w} left, {w} right)', '    {',
              '        return ' + ('left is null ? right is null : right is not null && left.Equals(right);' if t.kind == 'opaque' else 'left.Equals(right);'), '    }',
              '', f'    public static bool operator !=({w}? left, {w}? right)' if t.kind == 'opaque' else f'    public static bool operator !=({w} left, {w} right)', '    {',
              '        return !(left == right);', '    }']
        if 'GetHashCode' not in names:
            o += ['', '    public override int GetHashCode()', '    {', '        return 0;', '    }']
    return o


def main_fns(consts=()):
    for c in consts:
        if c.owner is not None:
            CONST_NAMES.setdefault(c.owner.path, set()).add(screaming_to_pascal(c.name))
    fns = collect()
    bound = []
    for f in fns:
        try:
            bound.append(bind(f))
        except (Skip, Unmapped) as e:
            where = f'{f.owner.path}::{f.rust_name}' if f.owner else f'{f.module}::{f.rust_name}'
            SKIPPED.append((where + (f' ({choice_name(f.preset)})' if f.preset else ''), str(e)))
    CURRENT_SELF[0] = None
    seen = set()
    for b in bound:
        n = b.f.export
        i = 2
        while b.f.export in seen:
            b.f.export = f'{n}_{i}'
            i += 1
        seen.add(b.f.export)
    rs = []
    cs_sys = []
    by_owner = OrderedDict()
    for b in bound:
        rs.append('\n'.join(rs_fn(b)))
        cs_sys += cs_sys_fn(b)
        key = b.f.owner.path if b.f.owner else '::' + b.f.module
        by_owner.setdefault(key, []).append(b)
    for t in TYPES.values():
        if t.kind == 'opaque':
            rs.append('\n'.join(['#[unsafe(no_mangle)]', f'pub unsafe extern "C" fn {t.sys}_free(p: *mut {t.sys}) {{',
                                 '    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })', '}']))
            cs_sys.append(f'    [DllImport(Lib)] public static extern void {t.sys}_free({t.sys}* p);')
    members_by = OrderedDict()
    for key, bs in by_owner.items():
        owner = None if key.startswith('::') else TYPES[key]
        bases = bases_for(owner, bs) if owner is not None else []
        used = set()
        members = []
        names = set()
        taken = member_names(owner) if owner else set()
        for b in bs:
            name = b.f.cs_name
            if b.f.trait is None and (name in RESERVED or name in taken or (owner and name == owner.name)):
                name += 'Method'
            sig = (name, tuple(i.cs_param.split(' ')[0] for i in b.ins if i.cs_param), b.f.static)
            if sig in used:
                SKIPPED.append((f'{key}::{b.f.rust_name}', f'C# overload clash for {name}'))
                continue
            used.add(sig)
            names.add(name)
            if members:
                members.append('')
            lines = cs_wr_fn(b, name)
            if owner is not None and owner.path.split('::')[0] not in ROOT_NS and any('AWIrohServices' in l for l in lines):
                EXT_MEMBERS.setdefault(owner.path, (owner, []))[1].append(
                    (b.f.static, cs_wr_fn(b, name, None if b.f.static else 'self')))
                if members and members[-1] == '':
                    members.pop()
                continue
            members += lines
        if owner is not None and owner.kind in ('opaque', 'newtype'):
            members += cs_trait_extras(owner, names)
        if owner is not None:
            members += iface_forwarders(owner, bs)
        if owner is not None and any(b.f.cs_name == 'Await' and b.f.trait in ('Future', 'IntoFuture') for b in bs):
            aw = next(b for b in bs if b.f.cs_name == 'Await')
            rw = aw.rm.wr if aw.rm is not None else None
            members += ['', '    public global::System.Runtime.CompilerServices.TaskAwaiter' + (f'<{rw}>' if rw and rw != 'void' else '') + ' GetAwaiter()',
                        '    {', '        return Await().GetAwaiter();', '    }']
        members_by[key] = (bases, members)
    return rs, cs_sys, members_by


def member_names(t):
    names = {'Kind', 'Tag'} if t.kind == 'tagged' else set()
    names |= CONST_NAMES.get(t.path, set())
    if t.kind in ('value',):
        names |= {prop_name(n, t.name) for (n, _, _, m) in mapped(fields_of(t))}
    if t.kind == 'newtype':
        names |= {pascal(n) for (n, _, _, _) in NEWTYPE[t.path]}
    if t.kind == 'tagged':
        names |= {v['name'] for v in variants_of(t)} | {v['name'] + 'Body' for v in variants_of(t)}
    return names


def iface_impls(t, bs):
    from traits import TRAITS
    out = []
    for tr in TRAITS.values():
        got = {b.f.rust_name for b in bs if b.f.iface == tr.name}
        if got and got == {me.name for me in tr.methods}:
            out.append(tr)
    return out


def bases_for(t, bs):
    names = {b.f.cs_name for b in bs}
    bases = [tr.cs_iface for tr in iface_impls(t, bs)] if t is not None else []
    if t.kind == 'opaque' or t.kind == 'newtype' or (t.kind == 'value' and is_pod(t)):
        if 'CompareTo' in names:
            bases.append(f'global::System.IComparable<{t.wr}>')
        if 'Equals' in names:
            bases.append(f'global::System.IEquatable<{t.wr}>')
    return bases


def preset_decls():
    o = []
    for p in PRESETS:
        key = None
        for k2, v in J['iroh']['paths'].items():
            if v['crate_id'] == 0 and v['path'] == ['iroh', 'endpoint', 'presets', p]:
                key = k2
        docs = J['iroh']['index'][key]['docs'] if key in J['iroh']['index'] else None
        o.append('\n'.join(xmldoc(docs, '') + [f'public readonly struct {p}', '{', '}']))
    return o
