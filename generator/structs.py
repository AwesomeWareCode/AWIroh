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


def result_struct(n, a):
    ok, err = a
    o = [f'    public enum {n}_Tag : uint', '    {', '        Ok,', '        Err,', '    }', '',
         '    [StructLayout(LayoutKind.Explicit)]', f'    public unsafe struct {n}_Union', '    {',
         f'        [FieldOffset(0)] public {"awiroh_Unit" if ok is None else ok.cs} Ok;',
         f'        [FieldOffset(0)] public {err.cs} Err;', '    }', '',
         '    [StructLayout(LayoutKind.Sequential)]', f'    public struct {n}', '    {',
         f'        public {n}_Tag tag;', f'        public {n}_Union u;', '    }']
    return o


def exception_for(m, e):
    if m.wr == 'string':
        return f'new global::AWIroh.IrohException({e})'
    b = BYWR.get(m.wr)
    if b is not None and b.kind == 'tagged' and b.is_error:
        return f'global::AWIroh.IrohException.From({e})'
    if b is not None and b.kind == 'opaque' and implements(b, 'Display'):
        return f'new global::AWIroh.IrohException<{m.wr}>({e}, {e}.ToString()!)'
    return f'new global::AWIroh.IrohException<{m.wr}>({e}, "{(b.name if b else m.wr)}")'


def wr_handle(t):
    s = f'IrohSys.{t.sys}'
    o = [f'public sealed unsafe partial class {t.name} : global::System.IDisposable', '{',
         '    private nint handle;',
         '    private bool borrowed;', '',
         f'    internal {t.name}({s}* handle)', '    {', '        this.handle = (nint)handle;', '    }', '',
         f'    ~{t.name}()', '    {', '        Free();', '    }', '',
         '    public void Dispose()', '    {', '        Free();', '        global::System.GC.SuppressFinalize(this);', '    }', '',
         '    private void Free()', '    {',
         '        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);', '        if (h != 0 && !borrowed)',
         f'            IrohSys.{t.sys}_free(({s}*)h);', '    }', '',
         f'    internal {s}* Ptr', '    {', '        get', '        {', '            nint h = handle;', '            if (h == 0)',
         f'                throw new global::System.ObjectDisposedException(nameof({t.name}));',
         f'            return ({s}*)h;', '        }', '    }', '',
         f'    internal {s}* Release()', '    {',
         '        if (borrowed)',
         f'            throw new global::System.InvalidOperationException("This {t.name} is only borrowed for the duration of a callback, and can\'t be moved into iroh.");',
         '        nint h = global::System.Threading.Interlocked.Exchange(ref handle, 0);', '        if (h == 0)',
         f'            throw new global::System.ObjectDisposedException(nameof({t.name}));',
         '        global::System.GC.SuppressFinalize(this);', f'        return ({s}*)h;', '    }', '',
         f'    internal static {t.wr} Take(ref {s}* p)', '    {', f'        var r = new {t.wr}(p);', '        p = null;', '        return r;', '    }', '',
         f'    internal static {t.wr} Borrow({s}* p)', '    {', f'        var r = new {t.wr}(p);', '        r.borrowed = true;',
         '        global::System.GC.SuppressFinalize(r);', '        return r;', '    }', '',
         '    internal void Invalidate()', '    {', '        handle = 0;', '    }',
         '}']
    return o


def record_conv(t):
    fs = mapped(fields_of(t))
    o = ['', f'    internal static {t.wr} Take(ref IrohSys.{t.sys} s)', '    {', f'        return new {t.wr}', '        {']
    for (n, docs, attrs, m) in fs:
        if m.take is None:
            raise SystemExit(f"{t.path}.{n}: no take for {m.wr}")
        o.append(f'            {prop_name(n, t.name)} = {m.take("s." + n)},')
    o += ['        };', '    }', '', f'    internal IrohSys.{t.sys} ToSys(IrohSys.Arena a)', '    {',
          f'        var r = new IrohSys.{t.sys}', '        {']
    for (n, docs, attrs, m) in fs:
        if not m.fixed:
            o.append(f'            {n} = {m.tosys(prop_name(n, t.name), "a")},')
    o.append('        };')
    for (n, docs, attrs, m) in fs:
        if m.fixed:
            o.append(f'        global::System.MemoryExtensions.AsSpan({prop_name(n, t.name)}, 0, global::System.Math.Min({prop_name(n, t.name)}.Length, {m.fixed[1]})).CopyTo(global::System.Runtime.InteropServices.MemoryMarshal.CreateSpan(ref r.{n}[0], {m.fixed[1]}));')
    o += ['        return r;', '    }']
    return o


def tagged_conv(t, vs):
    o = ['', f'    internal static {t.wr} Take(ref IrohSys.{t.sys} s)', '    {', f'        var r = new {t.wr} {{ Tag = (Kind)s.tag }};',
         '        switch (s.tag)', '        {']
    for v in vs:
        fs = mapped(v['fields'])
        if not fs:
            continue
        o.append(f'            case IrohSys.{t.sys}_Tag.{v["name"]}:')
        for (n, docs, attrs, m) in fs:
            o.append(f'                r.{v["name"]}.{prop_name(n, v["name"] + "Body")} = {m.take("s.u." + v["name"] + "." + n)};')
        o.append('                break;')
    o += ['        }', '        return r;', '    }', '',
          f'    internal readonly IrohSys.{t.sys} ToSys(IrohSys.Arena a)', '    {',
          f'        var s = new IrohSys.{t.sys} {{ tag = (IrohSys.{t.sys}_Tag)Tag }};', '        switch (Tag)', '        {']
    for v in vs:
        fs = mapped(v['fields'])
        if not fs:
            continue
        o.append(f'            case Kind.{v["name"]}:')
        for (n, docs, attrs, m) in fs:
            o.append(f'                s.u.{v["name"]}.{n} = {m.tosys(v["name"] + "." + prop_name(n, v["name"] + "Body"), "a")};')
        o.append('                break;')
    o += ['        }', '        return s;', '    }']
    return o


EXC_MEMBERS = {'Message', 'Source', 'Data', 'HelpLink', 'HResult', 'StackTrace', 'TargetSite', 'InnerException'}


def prop_name(n, owner, is_exc=False):
    if re.match(r'^_\d+$', n):
        p = 'Item' + str(int(n[1:]) + 1)
    else:
        p = pascal(n)
    if p == owner or (is_exc and p in EXC_MEMBERS):
        p += 'Value'
    return p


def ns_of(t):
    return t.ns


def wr_type(t):
    o = []
    doc = xmldoc(t.item['docs'], '')
    if t.kind == 'opaque':
        o += doc
        o += wr_handle(t)
    elif t.kind == 'cenum':
        o += doc
        o.append(f'public enum {t.name} : uint')
        o.append('{')
        for v in variants_of(t):
            o += xmldoc(v['docs'], '    ')
            o.append(f'    {v["name"]} = IrohSys.{t.sys}.{v["name"]},')
        o.append('}')
    elif t.kind == 'newtype':
        o += doc
        o.append(f'public unsafe partial struct {t.name}')
        o.append('{')
        o.append(f'    internal IrohSys.{t.sys} inner;')
        o.append('')
        o.append(f'    internal {t.name}(IrohSys.{t.sys} inner)')
        o.append('    {')
        o.append('        this.inner = inner;')
        o.append('    }')
        for (n, r, c, w) in NEWTYPE[t.path]:
            o.append('')
            if r == 'VarInt':
                o.append(f'    public global::AWIroh.Endpoint.VarInt {pascal(n)}')
                o.append('    {')
                o.append(f'        readonly get {{ return new global::AWIroh.Endpoint.VarInt(inner.{n}); }}')
                o.append(f'        set {{ inner.{n} = value.inner; }}')
                o.append('    }')
            elif c.endswith(']'):
                ln = int(c[:-1].split('[')[1])
                o.append(f'    public byte[] {pascal(n)}')
                o.append('    {')
                o.append('        readonly get')
                o.append('        {')
                o.append(f'            byte[] result = new byte[{ln}];')
                o.append(f'            fixed (byte* src = inner.{n})')
                o.append(f'                new ReadOnlySpan<byte>(src, {ln}).CopyTo(result);')
                o.append('            return result;')
                o.append('        }')
                o.append('        set')
                o.append('        {')
                o.append(f'            if (value.Length != {ln})')
                o.append(f'                throw new ArgumentException("expected {ln} bytes", nameof(value));')
                o.append(f'            fixed (byte* dst = inner.{n})')
                o.append(f'                value.CopyTo(new Span<byte>(dst, {ln}));')
                o.append('        }')
                o.append('    }')
            else:
                o.append(f'    public {w} {pascal(n)}')
                o.append('    {')
                o.append(f'        readonly get {{ return inner.{n}; }}')
                o.append(f'        set {{ inner.{n} = value; }}')
                o.append('    }')
        if t.path in DISPLAY_AS_NUMBER:
            o.append('')
            o.append(f'    public override readonly string ToString()')
            o.append('    {')
            o.append(f'        return inner.{NEWTYPE[t.path][0][0]}.ToString();')
            o.append('    }')
        o.append('}')
    elif t.kind == 'value' and is_pod(t):
        o += doc
        o.append(f'public unsafe partial struct {t.name}')
        o.append('{')
        o.append(f'    internal IrohSys.{t.sys} inner;')
        o.append('')
        o.append(f'    internal {t.name}(IrohSys.{t.sys} inner)')
        o.append('    {')
        o.append('        this.inner = inner;')
        o.append('    }')
        for (n, docs, attrs, m) in mapped(fields_of(t)):
            o.append('')
            o += xmldoc(docs, '    ')
            p = prop_name(n, t.name)
            tw, ts = m.conv
            o.append(f'    public {m.wr} {p}')
            o.append('    {')
            o.append(f'        readonly get {{ return {tw("inner." + n)}; }}')
            o.append(f'        set {{ inner.{n} = {ts("value")}; }}')
            o.append('    }')
        o.append('}')
    elif t.kind == 'value':
        o += doc
        o.append(f'public sealed unsafe partial record {t.name}')
        o.append('{')
        first_ = True
        for (n, docs, attrs, m) in mapped(fields_of(t)):
            if not first_:
                o.append('')
            first_ = False
            o += xmldoc(docs, '    ')
            o.append(f'    public required {m.wr} {prop_name(n, t.name)} {{ get; init; }}')
        o += record_conv(t)
        o.append('}')
    elif t.kind == 'tagged':
        o += wr_tagged(t, doc)
    return o


DISPLAY_AS_NUMBER = set()


def wr_tagged(t, doc):
    vs = variants_of(t)
    pod = is_pod(t)
    bodies = [v for v in vs if mapped(v['fields'])]
    for v in vs:
        if v['name'] in ('Tag', 'Kind', t.name):
            raise SystemExit(f'variant name clash in {t.path}: {v["name"]}')
    o = list(doc)
    o.append(f'public unsafe partial struct {t.name}' + (' : global::AWIroh.IIrohError' if t.is_error else ''))
    o.append('{')
    o.append('    public enum Kind : uint')
    o.append('    {')
    for v in vs:
        o += xmldoc(v['docs'], '        ')
        o.append(f'        {v["name"]} = IrohSys.{t.sys}_Tag.{v["name"]},')
    o.append('    }')
    for v in bodies:
        o.append('')
        bn = v['name'] + 'Body'
        fs = mapped(v['fields'])
        if pod:
            o.append(f'    public unsafe struct {bn}')
            o.append('    {')
            o.append(f'        internal IrohSys.{t.sys}_{v["name"]}_Body inner;')
            o.append('')
            o.append(f'        internal {bn}(IrohSys.{t.sys}_{v["name"]}_Body inner)')
            o.append('        {')
            o.append('            this.inner = inner;')
            o.append('        }')
            for (n, docs, attrs, m) in fs:
                o.append('')
                o += xmldoc(docs, '        ')
                tw, ts = m.conv
                o.append(f'        public {m.wr} {prop_name(n, bn)}')
                o.append('        {')
                o.append(f'            readonly get {{ return {tw("inner." + n)}; }}')
                o.append(f'            set {{ inner.{n} = {ts("value")}; }}')
                o.append('        }')
            o.append('    }')
        else:
            o.append(f'    public struct {bn}')
            o.append('    {')
            for i, (n, docs, attrs, m) in enumerate(fs):
                if i:
                    o.append('')
                o += xmldoc(docs, '        ')
                o.append(f'        public {m.wr} {prop_name(n, bn)};')
            o.append('    }')
    o.append('')
    if pod:
        o.append(f'    internal IrohSys.{t.sys} inner;')
        o.append('')
        o.append(f'    internal {t.name}(IrohSys.{t.sys} inner)')
        o.append('    {')
        o.append('        this.inner = inner;')
        o.append('    }')
        o.append('')
        o.append('    public Kind Tag')
        o.append('    {')
        o.append('        readonly get { return (Kind)inner.tag; }')
        o.append(f'        set {{ inner.tag = (IrohSys.{t.sys}_Tag)value; }}')
        o.append('    }')
        for v in bodies:
            o.append('')
            o += xmldoc(v['docs'], '    ')
            o.append(f'    public {v["name"]}Body {v["name"]}')
            o.append('    {')
            o.append(f'        readonly get {{ return new {v["name"]}Body(inner.u.{v["name"]}); }}')
            o.append(f'        set {{ inner.u.{v["name"]} = value.inner; }}')
            o.append('    }')
    else:
        o.append('    public Kind Tag;')
        for v in bodies:
            o.append('')
            o += xmldoc(v['docs'], '    ')
            o.append(f'    public {v["name"]}Body {v["name"]};')
        o += tagged_conv(t, vs)
    if t.is_error:
        o += error_members(t, vs)
    o.append('}')
    return o


_CRATE_SRC = {}


def crate_sources():
    if not _CRATE_SRC:
        import json, subprocess
        host = re.search(r'^host: (\S+)', subprocess.run(['rustc', '-vV'], check=True, capture_output=True, text=True).stdout, re.M).group(1)
        meta = json.loads(subprocess.run(['cargo', 'metadata', '--offline', '--format-version', '1', '--filter-platform', host], cwd=os.path.join(ROOT, 'native'),
                                         check=True, capture_output=True, text=True).stdout)
        for pk in meta['packages']:
            _CRATE_SRC[pk['name']] = (os.path.dirname(pk['manifest_path']), [d['name'] for d in pk['dependencies']])
    return _CRATE_SRC


def private_const(t, name):
    srcs = crate_sources()
    pkg = t.path.split('::')[0].replace('_', '-')
    if pkg not in srcs:
        return None
    pat = re.compile(r'\bconst\s+' + re.escape(name) + r'\s*:\s*[^=]+=\s*([0-9_]+|"(?:[^"\\]|\\.)*")\s*;')
    for p in [pkg] + srcs[pkg][1]:
        if p not in srcs:
            continue
        for d, _, files in os.walk(os.path.join(srcs[p][0], 'src')):
            for f in sorted(files):
                if f.endswith('.rs'):
                    mo = pat.search(open(os.path.join(d, f)).read())
                    if mo:
                        v = mo.group(1)
                        return v[1:-1].replace('\\"', '"') if v.startswith('"') else v.replace('_', '')
    return None


def error_members(t, vs):
    msg = []
    inner = []
    for v in vs:
        fs = mapped(v['fields'])
        byname = {n: (prop_name(n, v['name'] + 'Body'), m) for (n, _, _, m) in fs}

        def ref(n, v=v, byname=byname):
            p, m = byname[n]
            e = f'{v["name"]}.{p}'
            return e + '.Value' if m.box else e
        src = [(n, m) for (n, _, attrs, m) in fs if is_source(n, attrs, m)]
        fmt = error_fmt(v['attrs'])
        if fmt is not None and fmt[0] == 'fmt':
            s = fmt[1]

            def sub(mo):
                k = mo.group(1)
                k = '_' + k if k.isdigit() else k
                if k not in byname:
                    from consts import MODULE_CONSTS
                    c = MODULE_CONSTS.get((t.path.split('::')[0], k))
                    if c is not None:
                        return '{IrohSys.' + c.sys + '}'
                    lit = private_const(t, k)
                    if lit is None:
                        raise SystemExit(f'{t.path}::{v["name"]}: format names unknown field {k}')
                    return lit.replace('{', '{{').replace('}', '}}')
                return '{' + ref(k) + '}'
            s = re.sub(r'(?<!\{)\{(:[^}]*)?\}(?!\})', '', s)
            s = s.replace('\\', '\\\\').replace('"', '\\"')
            s = re.sub(r'(?<!\{)\{([A-Za-z_0-9]+)(?::[^}]*)?\}(?!\})', sub, s)
            expr = '$"' + s + '"'
        elif fmt is not None and src:
            expr = ref(src[0][0]) + '.ToString()!'
        else:
            expr = '"' + v['name'] + '"'
        msg.append(f'            case Kind.{v["name"]}:')
        msg.append(f'                return {expr};')
        for (n, m) in src:
            e = ref(n)
            base = m.inner if m.box else m
            if base.wr == 'string':
                ie = f'new global::AWIroh.IrohException({e})'
            elif base.wr == 'string?':
                ie = f'({e} is null ? null : new global::AWIroh.IrohException({e}))'
            elif BYWR.get(base.wr.rstrip('?')) is not None and BYWR[base.wr.rstrip('?')].is_error:
                if base.wr.endswith('?'):
                    ie = f'({e} is {{ }} __s ? global::AWIroh.IrohException.From(__s) : null)'
                else:
                    ie = f'global::AWIroh.IrohException.From({e})'
            elif BYWR.get(base.wr.rstrip('?')) is not None and BYWR[base.wr.rstrip('?')].kind == 'opaque' and implements(BYWR[base.wr.rstrip('?')], 'Display'):
                w = base.wr.rstrip('?')
                if base.wr.endswith('?'):
                    ie = f'({e} is {{ }} __s ? new global::AWIroh.IrohException<{w}>(__s, __s.ToString()!) : null)'
                else:
                    ie = f'new global::AWIroh.IrohException<{w}>({e}, {e}.ToString()!)'
            else:
                continue
            inner.append(f'            case Kind.{v["name"]}:')
            inner.append(f'                return {ie};')
            break
    o = ['', '    public override readonly string ToString()', '    {', '        switch (Tag)', '        {']
    o += msg
    o += ['            default:', '                return Tag.ToString();', '        }', '    }', '']
    o += ['    public readonly global::System.Exception? ToInnerException()', '    {']
    if inner:
        o += ['        switch (Tag)', '        {'] + inner + ['        }']
    o += ['        return null;', '    }']
    return o


