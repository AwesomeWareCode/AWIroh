import os
import subprocess
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
RUSTDOC_TARGET = os.path.join(ROOT, 'build', 'rustdoc')


def run_rustdoc():
    env = dict(os.environ)
    env['RUSTC_BOOTSTRAP'] = '1'
    env['RUSTDOCFLAGS'] = '-Zunstable-options --output-format json --cap-lints warn'
    for pkg in ['iroh', 'iroh-base', 'iroh-relay', 'iroh-dns', 'noq', 'noq-proto']:
        features = ['--all-features'] if pkg.startswith('iroh') else []
        subprocess.run(['cargo', 'doc', '-p', pkg, '--no-deps', *features, '--target-dir', RUSTDOC_TARGET],
                       cwd=os.path.join(ROOT, 'iroh'), env=env, check=True)
    subprocess.run(['cargo', 'doc', '-p', 'n0-watcher', '--no-deps', '--target-dir', RUSTDOC_TARGET],
                   cwd=os.path.join(ROOT, 'iroh'), env=env, check=True)
    subprocess.run(['cargo', 'doc', '-p', 'iroh-services', '--no-deps', '--target-dir', RUSTDOC_TARGET],
                   cwd=os.path.join(ROOT, 'native'), env=env, check=True)


run_rustdoc()
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from core import *
from structs import *
from consts import *
from conv import *
from fns import *
from traits import *


LIBS = OrderedDict([
    ('AWIroh', ('src/AWIroh', 'IrohSys', 'Iroh')),
    ('AWIrohServices', ('src/AWIrohServices', 'IrohServicesSys', 'IrohServices')),
])


def lib_of_ns(ns):
    return ns.split('.')[0]


def lib_of_text(text):
    return 'AWIrohServices' if ('iroh_services' in text or 'AWIrohServices' in text) else 'AWIroh'


def lib_header(lib):
    if lib == 'AWIroh':
        return []
    return [f'using IrohSys = global::{lib}.{LIBS[lib][1]};', '']


def sys_file(lib, usings, pragmas, chunks):
    o = lib_header(lib) + usings + [f'namespace {lib};', ''] + [f'#pragma warning disable {p}' for p in pragmas] + ['']
    o += [f'public abstract unsafe partial class {LIBS[lib][1]}', '{']
    o.append('\n\n'.join(chunks))
    o.append('}')
    return '\n'.join(o) + '\n'


def by_lib(chunks):
    out = OrderedDict((lib, []) for lib in LIBS)
    for c in chunks:
        out[lib_of_text(c)].append(c)
    return out


def ext_class(owner, items):
    cls = ''.join(mod_pascal(m) for m in owner.mods) + owner.name + 'Extensions'
    o = [f'public static unsafe partial class {cls}', '{']
    for static, recv in [(True, f'extension({owner.wr})'), (False, f'extension({owner.wr} self)')]:
        ms = [lines for st, lines in items if st == static]
        if not ms:
            continue
        if o[-1] != '{':
            o.append('')
        o += ['    ' + recv, '    {']
        for i, lines in enumerate(ms):
            if i:
                o.append('')
            o += [('    ' + l) if l else l for l in lines]
        o.append('    }')
    o.append('}')
    return o


def main():
    for t in TYPES.values():
        is_pod(t)
    rs = rs_types()
    sys_types, _ = cs_sys()
    consts = collect_consts()
    eval_consts(consts)
    byns = OrderedDict()
    for t in TYPES.values():
        byns.setdefault(t.ns, []).append(t)
    mod_consts = OrderedDict()
    for c in consts:
        if c.owner_ns is not None:
            mod_consts.setdefault(c.owner_ns, []).append(c)
            byns.setdefault(c.owner_ns, [])
    trait_rs_fns, trait_cs_fns = main_traits()
    CS_NS['AWIroh.Endpoint.Presets'][0:0] = preset_decls()
    rs_fns, cs_fns, fn_members = main_fns(consts)
    rs_fns += trait_rs_fns
    cs_fns += trait_cs_fns
    emit_streams()
    for key in fn_members:
        if key.startswith('::'):
            byns.setdefault(key[2:], [])
    for ns in CS_NS:
        byns.setdefault(ns, [])
    ext_by_lib = OrderedDict()
    for owner, items in EXT_MEMBERS.values():
        for st, lines in items:
            lib = lib_of_text('\n'.join(lines))
            ext_by_lib.setdefault(lib, OrderedDict()).setdefault(owner.path, (owner, []))[1].append((st, lines))
    for lib in ext_by_lib:
        byns.setdefault(lib, [])
    wr_files = {}
    for ns, ts in byns.items():
        lib = lib_of_ns(ns)
        o = lib_header(lib) + ['#pragma warning disable CS1591', '', f'namespace {ns};', '']
        mod_fns = fn_members.get('::' + ns, ([], []))[1]
        if ns in mod_consts or mod_fns:
            o.append('public static unsafe partial class Module')
            o.append('{')
            for i, c in enumerate(mod_consts.get(ns, [])):
                if i:
                    o.append('')
                o += wr_const(c, '    ')
            if mod_fns and ns in mod_consts:
                o.append('')
            o += mod_fns
            o.append('}')
            o.append('')
        for t in ts:
            body = wr_type(t)
            assoc = [c for c in consts if c.owner is t]
            bases, methods = fn_members.get(t.path, ([], []))
            if t.kind == 'cenum':
                if assoc or methods:
                    body.append('')
                    body.append(f'public static unsafe partial class {t.name}Impl')
                    body.append('{')
                    for i, c in enumerate(assoc):
                        if i:
                            body.append('')
                        body += wr_const(c, '    ')
                    if assoc and methods:
                        body.append('')
                    body += methods
                    body.append('}')
            else:
                assert body[-1] == '}'
                extra = []
                for c in assoc:
                    extra.append('')
                    extra += wr_const(c, '    ')
                if methods:
                    extra.append('')
                    extra += methods
                body = body[:-1] + extra + ['}']
                if bases:
                    i = next(i for i, l in enumerate(body) if l.startswith('public ') and f' {t.name}' in l)
                    body[i] += (', ' if ' : ' in body[i] else ' : ') + ', '.join(bases)
            o += body
            o.append('')
        for decl in CS_NS.get(ns, []):
            o.append(decl)
            o.append('')
        if ns in ext_by_lib:
            for owner, items in ext_by_lib[ns].values():
                o += ext_class(owner, items)
                o.append('')
        fname = LIBS[lib][2] + ('.' + '.'.join(ns.split('.')[1:]) if '.' in ns else '') + '.cs'
        wr_files[os.path.join(LIBS[lib][0], fname)] = '\n'.join(o).rstrip() + '\n'
    _, mono = cs_sys()

    drops = []
    cs_drops = []
    for cs_t, rs_t in DROPS.items():
        drops.append('\n'.join(['#[unsafe(no_mangle)]', f'pub unsafe extern "C" fn awiroh_drop_{cs_t}(p: *mut {rs_t}) {{',
                                 '    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })', '}']))
        cs_drops.append(f'    [DllImport(Lib)] public static extern void awiroh_drop_{cs_t}({cs_t}* p);')
    write(os.path.join(OUT, 'native/src/fns.rs'), '\n'.join([
        '#![allow(non_snake_case)]', '#![allow(unused_unsafe)]', '#![allow(unused_variables)]', '#![allow(unused_parens)]',
        '#![allow(unreachable_code)]', '#![allow(deprecated)]', '#![allow(noop_method_call)]', '#![allow(clippy::all)]', '',
        'use crate::conv::*;', 'use crate::ffi::*;', 'use crate::types::*;', '']) + '\n' + '\n\n'.join(rs_fns + drops) + '\n')
    write(os.path.join(OUT, 'native/src/conv.rs'), rs_conv())
    write(os.path.join(OUT, 'native/src/traits.rs'), traits_rs())
    fn_chunks = by_lib(cs_fns + cs_drops)
    vt_chunks = by_lib(CS_SYS)
    for lib, (d, cls, _) in LIBS.items():
        write(os.path.join(OUT, d, cls + '.Functions.cs'), sys_file(
            lib, ['using System.Runtime.InteropServices;', ''], ['CA1401', 'CA1707', 'CS1591', 'IDE1006'],
            ['\n'.join(fn_chunks[lib])] + vt_chunks[lib]))
    write(os.path.join(ROOT, 'generator', 'skipped.txt'), ''.join(f'{w}: {r}\n' for w, r in sorted(SKIPPED)))
    print('functions:', len(rs_fns), 'skipped:', len(SKIPPED))

    rs_out = ['#![allow(non_camel_case_types)]',
              '#![allow(dead_code)]',
              '#![allow(clippy::all)]',
              '',
              'use crate::ffi::*;',
              '']
    rs_out.append('\n\n'.join(rs))
    write(os.path.join(OUT, 'native/src/types.rs'), '\n'.join(rs_out) + '\n')

    type_chunks = by_lib(sys_types)
    mono_chunks = by_lib(mono)
    const_chunks = by_lib(['\n'.join(sys_const(c)) for c in consts])
    for lib, (d, cls, _) in LIBS.items():
        write(os.path.join(OUT, d, cls + '.Types.cs'), sys_file(
            lib, ['using System.Runtime.InteropServices;', ''], ['CA1707', 'CS1591', 'IDE1006'],
            type_chunks[lib] + mono_chunks[lib]))
        write(os.path.join(OUT, d, cls + '.Constants.cs'), sys_file(lib, [], ['CA1707', 'CA2211', 'CS1591', 'IDE1006'], const_chunks[lib]))
    for f, text in wr_files.items():
        write(os.path.join(OUT, f), text)
    print('consts:', len(consts), 'types:', len(TYPES), 'mono:', len(MONO), 'files:', list(wr_files))


main()

