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


