using System.Buffers;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Loader;
using System.Text;

[assembly: DisableRuntimeMarshalling]

namespace AWIroh;

#pragma warning disable CA1401
#pragma warning disable CA1707
#pragma warning disable CA1720
#pragma warning disable IDE1006

public abstract partial class IrohSys
{
    internal const string Lib = "awiroh_native";

    private protected IrohSys()
    {
    }

    public static string LibraryDirectory { get; set; } = DetectLibraryDirectory();

    static unsafe IrohSys()
    {
        NativeLibrary.SetDllImportResolver(typeof(IrohSys).Assembly, ResolveLibrary);
        awiroh_set_panic_handler(&OnPanic);
        awiroh_set_callback_handlers(&Callbacks.CancelToken, &Callbacks.ReleaseToken);
    }

    internal static void EnsureInitialized()
    {
    }

    internal static IntPtr ResolveLibrary(string name, Assembly assembly, DllImportSearchPath? searchPath)
    {
        if (name != Lib)
            return IntPtr.Zero;
        string file = OperatingSystem.IsWindows() ? "awiroh_native.dll"
                    : OperatingSystem.IsMacOS() ? "libawiroh_native.dylib"
                    : "libawiroh_native.so";
        return NativeLibrary.TryLoad(Path.Combine(LibraryDirectory, file), out IntPtr handle)
            ? handle
            : IntPtr.Zero;
    }

    private static string DetectLibraryDirectory()
    {
        Assembly asm = typeof(IrohSys).Assembly;
        if (!string.IsNullOrEmpty(asm.Location))
            return Path.GetDirectoryName(asm.Location)!;

        AssemblyLoadContext? alc = AssemblyLoadContext.GetLoadContext(asm);
        if (alc?.GetType().GetProperty("AssemblyLoadedPath")?.GetValue(alc) is string loadedPath && loadedPath.Length > 0)
            return Path.GetDirectoryName(loadedPath)!;

        return AppContext.BaseDirectory;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct awiroh_Unit
    {
        public byte _0;
    }

    public unsafe struct awiroh_String
    {
        public byte* ptr;
        public nuint len;
        public nuint cap;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct std_net_SocketAddrV4
    {
        public fixed byte ip[4];
        public ushort port;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct std_net_SocketAddrV6
    {
        public fixed byte ip[16];
        public ushort port;
        public uint flowinfo;
        public uint scope_id;
    }

    public enum std_net_SocketAddr_Tag : uint
    {
        V4,
        V6,
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct std_net_SocketAddr_Union
    {
        [FieldOffset(0)] public std_net_SocketAddrV4 V4;
        [FieldOffset(0)] public std_net_SocketAddrV6 V6;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct std_net_SocketAddr
    {
        public std_net_SocketAddr_Tag tag;
        public std_net_SocketAddr_Union u;
    }

    public enum std_net_IpAddr_Tag : uint
    {
        V4,
        V6,
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct std_net_IpAddr_Union
    {
        [FieldOffset(0)] public fixed byte V4[4];
        [FieldOffset(0)] public fixed byte V6[16];
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct std_net_IpAddr
    {
        public std_net_IpAddr_Tag tag;
        public std_net_IpAddr_Union u;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct std_time_Duration
    {
        public ulong secs;
        public uint nanos;
    }

    public static unsafe IPEndPoint ToIPEndPoint(std_net_SocketAddrV4 addr)
    {
        return new IPEndPoint(new IPAddress(new ReadOnlySpan<byte>(addr.ip, 4)), addr.port);
    }

    public static unsafe IPEndPoint ToIPEndPoint(std_net_SocketAddrV6 addr)
    {
        return new IPEndPoint(new IPAddress(new ReadOnlySpan<byte>(addr.ip, 16), addr.scope_id), addr.port);
    }

    public static IPEndPoint ToIPEndPoint(std_net_SocketAddr addr)
    {
        return addr.tag == std_net_SocketAddr_Tag.V4 ? ToIPEndPoint(addr.u.V4) : ToIPEndPoint(addr.u.V6);
    }

    public static unsafe std_net_SocketAddrV4 FromIPEndPointV4(IPEndPoint endpoint)
    {
        if (endpoint.AddressFamily != AddressFamily.InterNetwork)
            throw new ArgumentException("expected an IPv4 endpoint", nameof(endpoint));
        std_net_SocketAddrV4 addr = default;
        endpoint.Address.TryWriteBytes(new Span<byte>(addr.ip, 4), out _);
        addr.port = (ushort)endpoint.Port;
        return addr;
    }

    public static unsafe std_net_SocketAddrV6 FromIPEndPointV6(IPEndPoint endpoint)
    {
        if (endpoint.AddressFamily != AddressFamily.InterNetworkV6)
            throw new ArgumentException("expected an IPv6 endpoint", nameof(endpoint));
        std_net_SocketAddrV6 addr = default;
        endpoint.Address.TryWriteBytes(new Span<byte>(addr.ip, 16), out _);
        addr.port = (ushort)endpoint.Port;
        addr.scope_id = (uint)endpoint.Address.ScopeId;
        return addr;
    }

}
