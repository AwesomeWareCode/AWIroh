from core import *
from structs import *


def rs_conv():
    out = []
    for t in TYPES.values():
        if t.kind == 'opaque':
            continue
        p = rust_type_path(t)
        if t.kind == 'newtype':
            to, frm = NEWTYPE_CONV[t.path]
            field = NEWTYPE[t.path][0][0]
            if to is not None:
                inner = to
                if NEWTYPE[t.path][0][1] == 'VarInt':
                    inner = f'iroh_endpoint_VarInt_to({to})'
                out.append(f'pub fn {t.sys}_to(v: {p}) -> {t.sys} {{\n    {t.sys} {{ {field}: {inner} }}\n}}')
            if frm is not None:
                out.append(f'pub fn {t.sys}_from(v: &{t.sys}) -> {p} {{\n    {frm}\n}}')
            continue
        if t.kind == 'cenum':
            vs = variants_of(t)
            o = [f'pub fn {t.sys}_to(v: {p}) -> {t.sys} {{', '    #[allow(unreachable_patterns)]', '    match v {']
            for v in vs:
                o.append(f'        {p}::{v["name"]} {{ .. }} => {t.sys}::{v["name"]},')
            o += ['        _ => unreachable!(),', '    }', '}']
            out.append('\n'.join(o))
            if all(not any('non_exhaustive' in str(a) for a in v['attrs']) for v in vs):
                o = [f'pub fn {t.sys}_from(v: &{t.sys}) -> {p} {{', '    match v {']
                for v in vs:
                    o.append(f'        {t.sys}::{v["name"]} => {p}::{v["name"]},')
                o += ['    }', '}']
                out.append('\n'.join(o))
            continue
        if t.kind == 'value':
            fs = mapped(fields_of(t))
            if conv_to_ok(t):
                o = [f'pub fn {t.sys}_to(v: {"&" if is_byref(t) else ""}{p}) -> {t.sys} {{', f'    {t.sys} {{']
                for (n, _, _, m) in fs:
                    src = f'v.{n}.clone()' if is_byref(t) and not m.pod else f'v.{n}'
                    o.append(f'        {n}: {m.to(src)},')
                o += ['    }', '}']
                out.append('\n'.join(o))
            if conv_from_ok(t):
                if t.path in FROM_OVERRIDE:
                    body = FROM_OVERRIDE[t.path].format(**{n: m.frm('&v.' + n) for (n, _, _, m) in fs})
                elif t.path in FROM_DEFAULT:
                    body = (f'let mut r = <{p} as Default>::default();\n' + ''.join(f'    r.{n} = {m.frm("&v." + n)};\n' for (n, _, _, m) in fs)
                            + '    r')
                else:
                    body = f'{p} {{\n' + ''.join(f'        {n}: {m.frm("&v." + n)},\n' for (n, _, _, m) in fs) + '    }'
                out.append(f'pub fn {t.sys}_from(v: &{t.sys}) -> {p} {{\n    {body}\n}}')
            continue
        if t.kind == 'tagged':
            vs = variants_of(t)
            if conv_to_ok(t):
                o = [f'pub fn {t.sys}_to(v: {p}) -> {t.sys} {{']
                priv = {n for v in vs for f in v['fields'] if is_private_field(f) for n in [f[0]]}
                if priv:
                    o.append('    let __source = std::error::Error::source(&v).map(|s| s.to_string()).unwrap_or_default();')
                o += ['    #[allow(unreachable_patterns)]', '    match v {']
                for v in vs:
                    fs = mapped(v['fields'])
                    privs = {f[0] for f in v['fields'] if is_private_field(f)}
                    if v['tuple']:
                        pat = ', '.join(f'{n[1:]}: {n}' for (n, _, _, m) in fs if n not in privs)
                    else:
                        pat = ', '.join(n for (n, _, _, m) in fs if n not in privs)
                    pat = f'{p}::{v["name"]} {{ {pat + ", " if pat else ""}.. }}'
                    if not fs:
                        val = f'{t.sys}::{v["name"]}'
                    elif v['tuple']:
                        val = f'{t.sys}::{v["name"]}(' + ', '.join(m.to(n) for (n, _, _, m) in fs) + ')'
                    else:
                        val = f'{t.sys}::{v["name"]} {{ ' + ', '.join(f'{n}: ' + ('awiroh_String::new(__source.clone())' if n in privs else m.to(n)) for (n, _, _, m) in fs) + ' }'
                    o.append(f'        {pat} => {val},')
                o += ['        _ => unreachable!(),', '    }', '}']
                out.append('\n'.join(o))
            if conv_from_ok(t):
                o = [f'pub fn {t.sys}_from(v: &{t.sys}) -> {p} {{', '    match v {']
                for v in vs:
                    fs = mapped(v['fields'])
                    if not fs:
                        o.append(f'        {t.sys}::{v["name"]} => {p}::{v["name"]},')
                    elif v['tuple']:
                        names = ', '.join(n for (n, _, _, m) in fs)
                        vals = ', '.join(m.frm(n) for (n, _, _, m) in fs)
                        o.append(f'        {t.sys}::{v["name"]}({names}) => {p}::{v["name"]}({vals}),')
                    else:
                        names = ', '.join(n for (n, _, _, m) in fs)
                        vals = ', '.join(f'{n}: {m.frm(n)}' for (n, _, _, m) in fs)
                        o.append(f'        {t.sys}::{v["name"]} {{ {names} }} => {p}::{v["name"]} {{ {vals} }},')
                o += ['    }', '}']
                out.append('\n'.join(o))
    head = ['#![allow(non_snake_case)]', '#![allow(unused_unsafe)]', '#![allow(unused_variables)]', '#![allow(unused_parens)]',
            '#![allow(deprecated)]', '#![allow(unreachable_code)]',
            '#![allow(clippy::all)]', '', 'use crate::ffi::*;', 'use crate::types::*;', '']
    return '\n'.join(head) + '\n' + '\n\n'.join(out) + '\n'
