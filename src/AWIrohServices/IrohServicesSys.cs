using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[assembly: DisableRuntimeMarshalling]

namespace AWIrohServices;

public abstract partial class IrohServicesSys : global::AWIroh.IrohSys
{
    static IrohServicesSys()
    {
        global::AWIroh.IrohSys.EnsureInitialized();
        NativeLibrary.SetDllImportResolver(typeof(IrohServicesSys).Assembly, ResolveLibrary);
    }

    private protected IrohServicesSys()
    {
    }
}
