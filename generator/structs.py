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


def cs_sys():
    out = []
    for t in TYPES.values():
        o = []
        doc = xmldoc(t.item['docs'], '    ')
        if t.kind == 'opaque':
            o += doc
            o.append(f'    public struct {t.sys} {{ }}')
        elif t.kind == 'newtype':
            o += doc
            o.append('    [StructLayout(LayoutKind.Sequential)]')
            o.append(f'    public unsafe struct {t.sys}')
            o.append('    {')
            for (n, r, c, w) in NEWTYPE[t.path]:
                if r == 'VarInt':
                    o.append(f'        public iroh_endpoint_VarInt {n};')
                elif c.endswith(']'):
                    e, ln = c[:-1].split('[')
                    o.append(f'        public fixed {e} {n}[{ln}];')
                else:
                    o.append(f'        public {c} {n};')
            o.append('    }')
        elif t.kind == 'value':
            o += doc
            o.append('    [StructLayout(LayoutKind.Sequential)]')
            o.append(f'    public unsafe struct {t.sys}')
            o.append('    {')
            for (n, docs, attrs, m) in mapped(fields_of(t)):
                o += xmldoc(docs, '        ')
                o.append(cs_field(n, m, '        '))
            o.append('    }')
        elif t.kind == 'cenum':
            o += doc
            o.append(f'    public enum {t.sys} : uint')
            o.append('    {')
            for v in variants_of(t):
                o += xmldoc(v['docs'], '        ')
                o.append(f'        {v["name"]}' + (f' = {v["disc"]}' if v['disc'] is not None else '') + ',')
            o.append('    }')
        elif t.kind == 'tagged':
            vs = variants_of(t)
            o.append(f'    public enum {t.sys}_Tag : uint')
            o.append('    {')
            for v in vs:
                o += xmldoc(v['docs'], '        ')
                o.append(f'        {v["name"]},')
            o.append('    }')
            o.append('')
            bodies = []
            for v in vs:
                fs = mapped(v['fields'])
                if not fs:
                    continue
                bodies.append(v)
                o.append('    [StructLayout(LayoutKind.Sequential)]')
                o.append(f'    public unsafe struct {t.sys}_{v["name"]}_Body')
                o.append('    {')
                for (n, docs, attrs, m) in fs:
                    o += xmldoc(docs, '        ')
                    o.append(cs_field(n, m, '        '))
                o.append('    }')
                o.append('')
            o.append('    [StructLayout(LayoutKind.Explicit)]')
            o.append(f'    public struct {t.sys}_Union')
            o.append('    {')
            for v in bodies:
                o.append(f'        [FieldOffset(0)] public {t.sys}_{v["name"]}_Body {v["name"]};')
            o.append('    }')
            o.append('')
            o += doc
            o.append('    [StructLayout(LayoutKind.Sequential)]')
            o.append(f'    public struct {t.sys}')
            o.append('    {')
            o.append(f'        public {t.sys}_Tag tag;')
            if bodies:
                o.append(f'        public {t.sys}_Union u;')
            o.append('    }')
        out.append('\n'.join(o))
    mono = []
    for n, (kind, a) in MONO.items():
        o = ['    [StructLayout(LayoutKind.Sequential)]', f'    public unsafe struct {n}', '    {']
        if kind == 'vec':
            o += [f'        public {a.cs}* ptr;', '        public nuint len;', '        public nuint cap;']
        elif kind == 'option':
            o += ['        public bool is_some;', f'        public {a.cs} value;']
        elif kind == 'tuple':
            for i, x in enumerate(a):
                o.append(f'        public {x.cs} _{i};')
        elif kind == 'result':
            pass
        o.append('    }')
        if kind == 'result':
            o = result_struct(n, a)
        o += mono_helpers(n, kind, a)
        mono.append('\n'.join(o))
    return out, mono


def mono_helpers(n, kind, a):
    o = ['']
    if kind == 'vec':
        if a.cs == 'byte':
            o.append(f'    internal static byte[] Take_{n}(ref {n} v)')
            o.append('    {')
            o.append('        return new ReadOnlySpan<byte>(v.ptr, (int)v.len).ToArray();')
            o.append('    }')
            o.append('')
            o.append(f'    internal static {n} ToSys_{n}(byte[] w, Arena a)')
            o.append('    {')
            o.append('        byte* p = (byte*)a.Alloc((nuint)w.Length);')
            o.append('        w.CopyTo(new Span<byte>(p, w.Length));')
            o.append(f'        return new {n} {{ ptr = p, len = (nuint)w.Length, cap = 0 }};')
            o.append('    }')
            return o
        o.append(f'    internal static {a.wr}[] Take_{n}(ref {n} v)')
        o.append('    {')
        ai = a.wr.find('[]') if a.wr.endswith('[]') else -1
        o.append(f'        var r = new {a.wr[:ai]}[(int)v.len]{a.wr[ai:]};' if ai >= 0 else f'        var r = new {a.wr}[(int)v.len];')
        o.append('        for (int i = 0; i < r.Length; i++)')
        o.append(f'            r[i] = {a.take("v.ptr[i]")};')
        o.append('        return r;')
        o.append('    }')
        if a.tosys is None:
            return o
        o.append('')
        o.append(f'    internal static {n} ToSys_{n}({a.wr}[] w, Arena a)')
        o.append('    {')
        o.append(f'        var p = ({a.cs}*)a.Alloc((nuint)(sizeof({a.cs}) * w.Length));')
        o.append('        for (int i = 0; i < w.Length; i++)')
        o.append(f'            p[i] = {a.tosys("w[i]", "a")};')
        o.append(f'        return new {n} {{ ptr = p, len = (nuint)w.Length, cap = 0 }};')
        o.append('    }')
    elif kind == 'option':
        if a.wr.endswith('?'):
            return o
        o.append(f'    internal static {a.wr}? Take_{n}(ref {n} o)')
        o.append('    {')
        o.append(f'        return o.is_some ? {a.take("o.value")} : null;')
        o.append('    }')
        if a.tosys is None:
            return o
        o.append('')
        o.append(f'    internal static {n} ToSys_{n}({a.wr}? w, Arena a)')
        o.append('    {')
        o.append(f'        return w is {{ }} v ? new {n} {{ is_some = true, value = {a.tosys("v", "a")} }} : default;')
        o.append('    }')
    elif kind == 'tuple':
        wr = '(' + ', '.join(x.wr for x in a) + ')'
        o.append(f'    internal static {wr} Take_{n}(ref {n} t)')
        o.append('    {')
        o.append('        return (' + ', '.join(x.take(f't._{i}') for i, x in enumerate(a)) + ');')
        o.append('    }')
        if any(x.tosys is None for x in a):
            return o
        o.append('')
        o.append(f'    internal static {n} ToSys_{n}({wr} w, Arena a)')
        o.append('    {')
        o.append(f'        return new {n} {{ ' + ', '.join(f'_{i} = {x.tosys(f"w.Item{i + 1}", "a")}' for i, x in enumerate(a)) + ' };')
        o.append('    }')
    elif kind == 'result':
        ok, err = a
        ret = 'void' if ok is None else ok.wr
        o.append(f'    internal static {ret} Take_{n}(ref {n} r)')
        o.append('    {')
        o.append(f'        if (r.tag == {n}_Tag.Err)')
        o.append('        {')
        o.append(f'            var e = {err.take("r.u.Err")};')
        o.append(f'            throw {exception_for(err, "e")};')
        o.append('        }')
        if ok is not None:
            o.append(f'        return {ok.take("r.u.Ok")};')
        o.append('    }')
    return o


