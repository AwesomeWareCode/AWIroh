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


