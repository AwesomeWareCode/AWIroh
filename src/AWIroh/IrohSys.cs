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

    public static std_net_SocketAddr FromIPEndPoint(IPEndPoint endpoint)
    {
        std_net_SocketAddr addr = default;
        if (endpoint.AddressFamily == AddressFamily.InterNetwork)
        {
            addr.tag = std_net_SocketAddr_Tag.V4;
            addr.u.V4 = FromIPEndPointV4(endpoint);
        }
        else
        {
            addr.tag = std_net_SocketAddr_Tag.V6;
            addr.u.V6 = FromIPEndPointV6(endpoint);
        }
        return addr;
    }

    public static unsafe IPAddress ToIPAddress(std_net_IpAddr addr)
    {
        return addr.tag == std_net_IpAddr_Tag.V4
            ? new IPAddress(new ReadOnlySpan<byte>(addr.u.V4, 4))
            : new IPAddress(new ReadOnlySpan<byte>(addr.u.V6, 16));
    }

    public static unsafe std_net_IpAddr FromIPAddress(IPAddress address)
    {
        std_net_IpAddr addr = default;
        if (address.AddressFamily == AddressFamily.InterNetwork)
        {
            addr.tag = std_net_IpAddr_Tag.V4;
            address.TryWriteBytes(new Span<byte>(addr.u.V4, 4), out _);
        }
        else
        {
            addr.tag = std_net_IpAddr_Tag.V6;
            address.TryWriteBytes(new Span<byte>(addr.u.V6, 16), out _);
        }
        return addr;
    }

    public static TimeSpan ToTimeSpan(std_time_Duration duration)
    {
        return TimeSpan.FromTicks((long)(duration.secs * TimeSpan.TicksPerSecond) + duration.nanos / 100);
    }

    public static std_time_Duration FromTimeSpan(TimeSpan span)
    {
        if (span < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(span), "a Duration can't be negative");
        long ticks = span.Ticks;
        return new std_time_Duration
        {
            secs = (ulong)(ticks / TimeSpan.TicksPerSecond),
            nanos = (uint)(ticks % TimeSpan.TicksPerSecond * 100),
        };
    }

    public static string ToManagedString(awiroh_String s)
    {
        unsafe
        {
            return s.len == 0 ? "" : Encoding.UTF8.GetString(s.ptr, (int)s.len);
        }
    }

    [ThreadStatic]
    private static string? pendingPanic;

    [DllImport(Lib)] private static extern unsafe void awiroh_set_panic_handler(delegate* unmanaged<awiroh_String*, void> handler);

    [UnmanagedCallersOnly]
    private static unsafe void OnPanic(awiroh_String* message)
    {
        pendingPanic = ToManagedString(*message);
    }

    internal static void CheckPanic()
    {
        string? message = pendingPanic;
        if (message != null)
        {
            pendingPanic = null;
            throw new IrohPanicException(message);
        }
    }

    internal sealed unsafe class Arena : IDisposable
    {
        private List<IntPtr>? allocations;
        private List<object>? kept;

        public void* Alloc(nuint size)
        {
            void* p = NativeMemory.AllocZeroed(size == 0 ? 1 : size);
            (allocations ??= new List<IntPtr>()).Add((IntPtr)p);
            return p;
        }

        public awiroh_String String(string s)
        {
            int n = Encoding.UTF8.GetByteCount(s);
            byte* p = (byte*)Alloc((nuint)n);
            Encoding.UTF8.GetBytes(s, new Span<byte>(p, n));
            return new awiroh_String { ptr = p, len = (nuint)n, cap = 0 };
        }

        public T* Box<T>(T value)
            where T : unmanaged
        {
            T* p = (T*)Alloc((nuint)sizeof(T));
            *p = value;
            return p;
        }

        public T Keep<T>(T o)
            where T : class
        {
            (kept ??= new List<object>()).Add(o);
            return o;
        }

        public void Dispose()
        {
            if (allocations != null)
            {
                foreach (IntPtr p in allocations)
                    NativeMemory.Free((void*)p);
                allocations = null;
            }
            if (kept != null)
            {
                GC.KeepAlive(kept);
                kept = null;
            }
        }
    }

    public const uint AWIROH_COMPLETED = 0;
    public const uint AWIROH_CANCELLED = 1;
    public const uint AWIROH_PANICKED = 2;

    public struct awiroh_Task
    {
    }

    [DllImport(Lib)] public static extern unsafe void awiroh_Task_abort(awiroh_Task* task);

    [DllImport(Lib)] public static extern unsafe void awiroh_Task_free(awiroh_Task* task);

    internal abstract class PendingBase
    {
        internal abstract void Complete(uint status, IntPtr result, string? panic);
    }

    internal sealed unsafe class Pending<T> : PendingBase
    {
        private readonly TaskCompletionSource<T> tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly Func<IntPtr, T> take;
        private readonly CancellationToken cancellationToken;
        private GCHandle self;
        private List<object>? kept;
        private List<MemoryHandle>? pins;
        private awiroh_Task* task;
        private bool completed;
        private CancellationTokenRegistration registration;

        public Pending(Func<IntPtr, T> take, CancellationToken cancellationToken)
        {
            this.take = take;
            this.cancellationToken = cancellationToken;
            self = GCHandle.Alloc(this);
        }

        public Task<T> Task => tcs.Task;

        public void* UserData => (void*)GCHandle.ToIntPtr(self);

        public TObj Keep<TObj>(TObj o)
            where TObj : class
        {
            (kept ??= new List<object>()).Add(o);
            return o;
        }

        public byte* Pin(ReadOnlyMemory<byte> memory)
        {
            MemoryHandle h = memory.Pin();
            (pins ??= new List<MemoryHandle>()).Add(h);
            return (byte*)h.Pointer;
        }

        public void Start(awiroh_Task* started)
        {
            if (started == null)
            {
                Release();
                CheckPanic();
                throw new InvalidOperationException("iroh call failed to start");
            }
            lock (this)
            {
                if (completed)
                {
                    awiroh_Task_free(started);
                    return;
                }
                task = started;
            }
            if (cancellationToken.CanBeCanceled)
                registration = cancellationToken.Register(Abort);
        }

        private void Abort()
        {
            lock (this)
            {
                if (!completed && task != null)
                    awiroh_Task_abort(task);
            }
        }

        internal override void Complete(uint status, IntPtr result, string? panic)
        {
            try
            {
                switch (status)
                {
                    case AWIROH_COMPLETED:
                        tcs.TrySetResult(take(result));
                        break;
                    case AWIROH_CANCELLED:
                        tcs.TrySetCanceled(cancellationToken);
                        break;
                    default:
                        tcs.TrySetException(new IrohPanicException(panic ?? "panic"));
                        break;
                }
            }
            catch (Exception e)
            {
                tcs.TrySetException(e);
            }
            finally
            {
                lock (this)
                {
                    completed = true;
                    if (task != null)
                    {
                        awiroh_Task_free(task);
                        task = null;
                    }
                }
                registration.Dispose();
                Release();
            }
        }

        private void Release()
        {
            if (pins != null)
            {
                foreach (MemoryHandle h in pins)
                    h.Dispose();
                pins = null;
            }
            kept = null;
            if (self.IsAllocated)
                self.Free();
        }
    }

    [UnmanagedCallersOnly]
    internal static unsafe void OnComplete(void* user, uint status, void* result, awiroh_String* panic)
    {
        var op = (PendingBase)GCHandle.FromIntPtr((IntPtr)user).Target!;
        op.Complete(status, (IntPtr)result, panic == null ? null : ToManagedString(*panic));
    }

    public const uint AWIROH_REPLY_OK = 0;
    public const uint AWIROH_REPLY_ERR = 1;
    public const uint AWIROH_REPLY_DEFAULT = 2;
    public const uint AWIROH_REPLY_CANCELLED = 3;

    [DllImport(Lib)] private static extern unsafe void awiroh_set_callback_handlers(delegate* unmanaged<void*, void> cancel, delegate* unmanaged<void*, void> release);

    [DllImport(Lib)] public static extern unsafe void awiroh_reply(void* reply, uint status, void* value, awiroh_String* err);

    internal static unsafe class Callbacks
    {
        public static void* NewUser(object target)
        {
            return (void*)GCHandle.ToIntPtr(GCHandle.Alloc(target));
        }

        public static T Get<T>(void* user)
        {
            return (T)GCHandle.FromIntPtr((IntPtr)user).Target!;
        }

        [UnmanagedCallersOnly]
        public static void Drop(void* user)
        {
            GCHandle.FromIntPtr((IntPtr)user).Free();
        }

        [UnmanagedCallersOnly]
        public static void CancelToken(void* token)
        {
            try
            {
                ((CancellationTokenSource)GCHandle.FromIntPtr((IntPtr)token).Target!).Cancel();
            }
            catch (Exception e)
            {
                Report(e);
            }
        }

        [UnmanagedCallersOnly]
        public static void ReleaseToken(void* token)
        {
            GCHandle.FromIntPtr((IntPtr)token).Free();
        }

        public static void Report(Exception e)
        {
            try
            {
                global::AWIroh.IrohCallbacks.RaiseUnhandledException(e);
            }
            catch
            {
            }
        }

        public static void Status(nint reply, uint status)
        {
            awiroh_reply((void*)reply, status, null, null);
            ClearPanic();
        }

        public static void Fail(nint reply, bool fallible, Exception e)
        {
            if (!fallible)
            {
                Report(e);
                Status(reply, AWIROH_REPLY_DEFAULT);
                return;
            }
            using var a = new Arena();
            awiroh_String m = a.String(e.Message);
            awiroh_reply((void*)reply, AWIROH_REPLY_ERR, null, &m);
            ClearPanic();
        }

        public static void ClearPanic()
        {
            try
            {
                CheckPanic();
            }
            catch (Exception e)
            {
                Report(e);
            }
        }

        public static void* Sync<T>(nint reply, bool fallible, Func<T> body, delegate*<nint, T, void> ok)
        {
            T v;
            try
            {
                v = body();
            }
            catch (Exception e)
            {
                Fail(reply, fallible, e);
                return null;
            }
            Answer(reply, fallible, v, ok);
            return null;
        }

        public static void* Sync(nint reply, bool fallible, Action body)
        {
            try
            {
                body();
            }
            catch (Exception e)
            {
                Fail(reply, fallible, e);
                return null;
            }
            Status(reply, AWIROH_REPLY_OK);
            return null;
        }

        public static void* Async<T>(nint reply, bool fallible, Func<CancellationToken, Task<T>> body, delegate*<nint, T, void> ok)
        {
            var cts = new CancellationTokenSource();
            void* token = NewUser(cts);
            Task<T> task;
            try
            {
                task = body(cts.Token);
            }
            catch (Exception e)
            {
                Fail(reply, fallible, e);
                return token;
            }
            IntPtr okp = (IntPtr)ok;
            task.ContinueWith(t =>
            {
                if (t.IsCanceled)
                    Status(reply, AWIROH_REPLY_CANCELLED);
                else if (t.IsFaulted)
                    Fail(reply, fallible, t.Exception!.InnerExceptions.Count == 1 ? t.Exception.InnerException! : t.Exception);
                else
                    Answer(reply, fallible, t.Result, (delegate*<nint, T, void>)okp);
            }, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
            return token;
        }

        public static void* Async(nint reply, bool fallible, Func<CancellationToken, Task> body)
        {
            var cts = new CancellationTokenSource();
            void* token = NewUser(cts);
            Task task;
            try
            {
                task = body(cts.Token);
            }
            catch (Exception e)
            {
                Fail(reply, fallible, e);
                return token;
            }
            task.ContinueWith(t =>
            {
                if (t.IsCanceled)
                    Status(reply, AWIROH_REPLY_CANCELLED);
                else if (t.IsFaulted)
                    Fail(reply, fallible, t.Exception!.InnerExceptions.Count == 1 ? t.Exception.InnerException! : t.Exception);
                else
                    Status(reply, AWIROH_REPLY_OK);
            }, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
            return token;
        }

        private static void Answer<T>(nint reply, bool fallible, T v, delegate*<nint, T, void> ok)
        {
            bool answered = false;
            try
            {
                ok(reply, v);
                answered = true;
                ClearPanic();
            }
            catch (Exception e)
            {
                if (!answered)
                    Fail(reply, fallible, e);
                else
                    Report(e);
            }
        }
    }
}
