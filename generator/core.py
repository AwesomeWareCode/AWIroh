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


