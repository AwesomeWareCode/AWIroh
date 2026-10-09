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


