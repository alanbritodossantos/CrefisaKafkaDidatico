namespace CrefisaKafka.Application.Common.Exceptions;

public sealed class AppConflictException : Exception
{
    public AppConflictException(string message)
        : base(message)
    {
    }
}
