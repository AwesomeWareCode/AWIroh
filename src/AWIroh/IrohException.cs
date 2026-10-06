namespace AWIroh;

public class IrohException : Exception
{
    public IrohException(string message)
        : base(message)
    {
    }

    public IrohException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }

    public static IrohException<T> From<T>(T error)
        where T : struct, IIrohError
    {
        return new IrohException<T>(error, error.ToString()!, error.ToInnerException());
    }
}

public interface IIrohError
{
    Exception? ToInnerException();
}

public class IrohException<T> : IrohException
    where T : notnull
{
    public IrohException(T error, string message, Exception? innerException = null)
        : base(message, innerException)
    {
        Error = error;
    }

    public T Error { get; }
}

public sealed class IrohPanicException : IrohException
{
    public IrohPanicException(string message)
        : base(message)
    {
    }
}

public static class IrohCallbacks
{
    public static event EventHandler<UnhandledExceptionEventArgs>? UnhandledException;

    internal static void RaiseUnhandledException(Exception e)
    {
        UnhandledException?.Invoke(null, new UnhandledExceptionEventArgs(e, false));
    }
}
