from core import *
from structs import *


CONST_SKIP_MODS = ('iroh::test_utils',)


class C:
    def __init__(self, rust, sys_name, name, docs, ty, owner_ns=None, owner=None):
        self.rust = rust
        self.sys = sys_name
        self.name = name
        self.docs = docs
        self.ty = ty
        self.owner_ns = owner_ns
        self.owner = owner
        self.value = None


def screaming_to_pascal(s):
    return ''.join(p[:1].upper() + p[1:].lower() for p in s.split('_') if p)


MODULE_CONSTS = {}


def collect_consts():
    found = OrderedDict()

    def walk_c(crate, mod_id, path, seen):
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
                    walk_c(c2, it2['id'], path, seen)
                else:
                    vis_c(c2, it2, path + (v['name'],), seen)
            else:
                vis_c(crate, it, path + (it['name'],), seen)

    def vis_c(crate, it, path, seen):
        k, _ = first(it['inner'])
        if k == 'module':
            if (crate, it['id']) in seen:
                return
            seen.add((crate, it['id']))
            walk_c(crate, it['id'], path, seen)
        elif k == 'constant':
            found.setdefault((crate, it['id']), (crate, it, []))[2].append(path)

    for r in ROOTS:
        walk_c(r, J[r]['root'], (r,), set())
    out = []
    for (crate, it, paths) in found.values():
        paths = [p for p in paths if not '::'.join(p).startswith(CONST_SKIP_MODS)]
        if not paths:
            continue
        pref = [p for p in paths if crate == 'iroh_dns' and p[1] == 'dns']
        path = pref[0] if pref else max(paths, key=len)
        ns = ns_for(mods_of(path))
        out.append(C('::'.join(path), '_'.join(path), path[-1], it['docs'], first(it['inner'])[1]['type'], owner_ns=ns))
        MODULE_CONSTS.setdefault((path[0], path[-1]), out[-1])
    for t in TYPES.values():
        d = J[t.key[0]]
        _, v = first(t.item['inner'])
        for iid in v.get('impls', []):
            im = d['index'][str(iid)]['inner']['impl']
            if im['trait'] is not None:
                continue
            for x in im['items']:
                xi = d['index'][str(x)]
                if 'assoc_const' in xi['inner'] and xi['visibility'] == 'public':
                    out.append(C(rust_type_path(t) + '::' + xi['name'], t.sys + '_' + xi['name'], xi['name'],
                                 xi['docs'], xi['inner']['assoc_const']['type'], owner=t))
    return out


def const_shape(c):
    k, v = first(c.ty)
    if k == 'borrowed_ref':
        ik, iv = first(v['type'])
        if ik == 'primitive' and iv == 'str':
            return ('str', None)
        if ik == 'slice' and first(iv) == ('primitive', 'u8'):
            return ('bytes', None)
        if ik == 'slice' and first(iv) == ('generic', 'Self'):
            return ('self_slice', c.owner)
    if k == 'primitive':
        return ('int', v)
    if k == 'generic' and v == 'Self':
        return ('self', c.owner)
    if k == 'resolved_path' and v['path'].split('::')[-1] == 'Duration':
        return ('duration', None)
    raise SystemExit(f'unhandled constant type {c.rust} {c.ty}')


def newtype_getter(t, expr):
    return {
        'iroh::endpoint::VarInt': f'{expr}.into_inner()',
        'iroh::endpoint::TransportErrorCode': f'u64::from({expr})',
        'iroh::endpoint::PathId': f'path_id_u32({expr})',
    }[t.path]


def eval_consts(consts):
    lines = []
    for i, c in enumerate(consts):
        kind, d = const_shape(c)
        if kind == 'str':
            lines.append(f'    println!("{i}\\t{{}}", hex({c.rust}.as_bytes()));')
        elif kind == 'bytes':
            lines.append(f'    println!("{i}\\t{{}}", hex({c.rust}));')
        elif kind == 'int':
            lines.append(f'    println!("{i}\\t{{}}", {c.rust} as u128);')
        elif kind == 'duration':
            lines.append(f'    println!("{i}\\t{{}} {{}}", {c.rust}.as_secs(), {c.rust}.subsec_nanos());')
        elif kind == 'self' and d.kind == 'newtype':
            lines.append(f'    println!("{i}\\t{{}}", {newtype_getter(d, c.rust)});')
        elif kind == 'self' and d.kind == 'cenum':
            lines.append(f'    println!("{i}\\t{{:?}}", {c.rust});')
        elif kind == 'self_slice' and d.kind == 'cenum':
            lines.append(f'    println!("{i}\\t{{}}", {c.rust}.iter().map(|v| format!("{{v:?}}")).collect::<Vec<_>>().join(" "));')
        else:
            raise SystemExit(f'unhandled constant {c.rust}')
    main_rs = '''use std::hash::{Hash, Hasher};

fn hex(b: &[u8]) -> String {
    b.iter().map(|x| format!("{x:02x}")).collect()
}

// PathId has no public accessor for its u32; its Hash impl writes exactly that.
struct U32Capture(u32);

impl Hasher for U32Capture {
    fn finish(&self) -> u64 {
        0
    }
    fn write(&mut self, _: &[u8]) {
        panic!("unexpected write");
    }
    fn write_u32(&mut self, v: u32) {
        self.0 = v;
    }
}

fn path_id_u32(p: iroh::endpoint::PathId) -> u32 {
    let mut h = U32Capture(0);
    p.hash(&mut h);
    h.0
}

fn main() {
''' + '\n'.join(lines) + '\n}\n'
    native = os.path.join(ROOT, 'native')
    cargo = open(os.path.join(native, 'Cargo.toml')).read()
    cargo = cargo.replace('name = "awiroh"', 'name = "constdump"', 1)
    cargo = re.sub(r'\[lib\]\n[^\[]*', '', cargo)
    cargo = cargo.replace('path = "../', 'path = "../../')
    d = os.path.join(ROOT, 'build', 'constdump')
    write(os.path.join(d, 'Cargo.toml'), cargo)
    write(os.path.join(d, 'src', 'main.rs'), main_rs)
    lock = os.path.join(native, 'Cargo.lock')
    if os.path.exists(lock):
        write(os.path.join(d, 'Cargo.lock'), open(lock).read())
    r = subprocess.run(['cargo', 'run', '-q', '--manifest-path', os.path.join(d, 'Cargo.toml'),
                        '--target-dir', os.path.join(ROOT, 'build', 'cargo')],
                       check=True, capture_output=True, text=True)
    for ln in r.stdout.splitlines():
        i, val = ln.split('\t', 1)
        consts[int(i)].value = val


def cs_string(s):
    return '"' + s.replace('\\', '\\\\').replace('"', '\\"').replace('\n', '\\n') + '"'


PRIM_CS = {k: v[1] for k, v in PRIM.items()}


def sys_const(c):
    kind, d = const_shape(c)
    doc = xmldoc(c.docs, '    ')
    if kind == 'str':
        s = bytes.fromhex(c.value).decode('utf-8')
        return doc + [f'    public const string {c.sys} = {cs_string(s)};']
    if kind == 'bytes':
        items = ', '.join(f'0x{b:02x}' for b in bytes.fromhex(c.value))
        return doc + [f'    public static global::System.ReadOnlySpan<byte> {c.sys} => new byte[] {{ {items} }};']
    if kind == 'int':
        return doc + [f'    public const {PRIM_CS[d]} {c.sys} = {c.value};']
    if kind == 'duration':
        secs, nanos = c.value.split()
        return doc + [f'    public static readonly std_time_Duration {c.sys} = new std_time_Duration {{ secs = {secs}, nanos = {nanos} }};']
    if kind == 'self' and d.kind == 'newtype':
        field = NEWTYPE[d.path][0][0]
        return doc + [f'    public static readonly {d.sys} {c.sys} = new {d.sys} {{ {field} = {c.value} }};']
    if kind == 'self' and d.kind == 'cenum':
        return doc + [f'    public const {d.sys} {c.sys} = {d.sys}.{c.value};']
    if kind == 'self_slice':
        items = ', '.join(f'{d.sys}.{v}' for v in c.value.split())
        return doc + [f'    public static readonly {d.sys}[] {c.sys} = {{ {items} }};']


def wr_const(c, indent):
    kind, d = const_shape(c)
    doc = xmldoc(c.docs, indent)
    n = screaming_to_pascal(c.name)
    if kind == 'str':
        return doc + [f'{indent}public const string {n} = IrohSys.{c.sys};']
    if kind == 'bytes':
        return doc + [f'{indent}public static global::System.ReadOnlySpan<byte> {n} => IrohSys.{c.sys};']
    if kind == 'int':
        return doc + [f'{indent}public const {PRIM_CS[d]} {n} = IrohSys.{c.sys};']
    if kind == 'duration':
        return doc + [f'{indent}public static readonly global::System.TimeSpan {n} = IrohSys.ToTimeSpan(IrohSys.{c.sys});']
    if kind == 'self' and d.kind == 'newtype':
        return doc + [f'{indent}public static readonly {d.wr} {n} = new {d.wr}(IrohSys.{c.sys});']
    if kind == 'self' and d.kind == 'cenum':
        return doc + [f'{indent}public const {d.wr} {n} = ({d.wr})IrohSys.{c.sys};']
    if kind == 'self_slice':
        return doc + [f'{indent}public static readonly {d.wr}[] {n} = global::System.Array.ConvertAll(IrohSys.{c.sys}, v => ({d.wr})v);']


