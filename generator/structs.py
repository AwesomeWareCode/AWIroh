from core import *
import os, re


def rs_types():
    out = []
    for t in TYPES.values():
        o = []
        o += rsdoc(t.item['docs'], '')
        if t.kind == 'opaque':
            rust_path = rust_type_path(t)
            o.append(f'pub type {t.sys} = {rust_path};')
        elif t.kind == 'newtype':
            o.append('#[repr(C)]')
            o.append('#[derive(Clone, Copy)]')
            o.append(f'pub struct {t.sys} {{')
            for (n, r, c, w) in NEWTYPE[t.path]:
                if r == 'VarInt':
                    r = 'iroh_endpoint_VarInt'
                o.append(f'    pub {n}: {r},')
            o.append('}')
        elif t.kind == 'value':
            o.append('#[repr(C)]')
            o.append(f'pub struct {t.sys} {{')
            for (n, docs, attrs, m) in mapped(fields_of(t)):
                o += rsdoc(docs, '    ')
                o.append(f'    pub {n}: {m.rs},')
            o.append('}')
        elif t.kind == 'cenum':
            o.append('#[repr(u32)]')
            o.append('#[derive(Clone, Copy, PartialEq, Eq)]')
            o.append(f'pub enum {t.sys} {{')
            for v in variants_of(t):
                o += rsdoc(v['docs'], '    ')
                o.append(f'    {v["name"]}' + (f' = {v["disc"]}' if v['disc'] is not None else '') + ',')
            o.append('}')
        elif t.kind == 'tagged':
            vs_ = variants_of(t)
            o.append('#[repr(C, u32)]' if any(mapped(v['fields']) for v in vs_) else '#[repr(u32)]')
            o.append(f'pub enum {t.sys} {{')
            for v in variants_of(t):
                o += rsdoc(v['docs'], '    ')
                fs = mapped(v['fields'])
                if not fs:
                    o.append(f'    {v["name"]},')
                elif v['tuple']:
                    o.append(f'    {v["name"]}(' + ', '.join(m.rs for (_, _, _, m) in fs) + '),')
                else:
                    o.append(f'    {v["name"]} {{')
                    for (n, docs, attrs, m) in fs:
                        o += rsdoc(docs, '        ')
                        o.append(f'        {n}: {m.rs},')
                    o.append('    },')
            o.append('}')
        out.append('\n'.join(o))
    return out


def rust_type_path(t):
    if getattr(t, 'rust', None):
        return t.rust
    p = t.path
    fix = {
        'iroh::endpoint::MaybeFrame': 'noq_proto::MaybeFrame',
        'iroh::endpoint::StreamInfo': 'noq_proto::StreamInfo',
        'iroh::endpoint::DatagramInfo': 'noq_proto::DatagramInfo',
        'iroh::CustomAddr': 'iroh_base::CustomAddr',
        'iroh::RelayQuicConfig': 'iroh_relay::RelayQuicConfig',
        'iroh::dns::StaggeredError': 'iroh::dns::StaggeredError<iroh::dns::DnsError>',
        'iroh::endpoint::Stopped': 'noq::Stopped',
        'iroh::endpoint::CubicConfig': 'noq_proto::congestion::CubicConfig',
        'iroh::endpoint::Cubic': 'noq_proto::congestion::Cubic',
        'iroh::endpoint::NewRenoConfig': 'noq_proto::congestion::NewRenoConfig',
        'iroh::endpoint::NewReno': 'noq_proto::congestion::NewReno',
        'iroh::endpoint::Bbr3Config': 'noq_proto::congestion::Bbr3Config',
        'iroh::endpoint::Bbr3': 'noq_proto::congestion::Bbr3',
    }
    p = fix.get(p, p)
    k, v = first(t.item['inner'])
    params = v.get('generics', {}).get('params', [])
    lts = ["'static" for g in params if 'lifetime' in g['kind']]
    if lts:
        p += '<' + ', '.join(lts) + '>'
    return p


def cs_field(name, m, indent):
    if m.fixed:
        return f'{indent}public fixed {m.fixed[0]} {name}[{m.fixed[1]}];'
    return f'{indent}public {m.cs} {name};'


