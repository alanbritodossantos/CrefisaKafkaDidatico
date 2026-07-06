using CrefisaKafka.Application.Common.Abstractions;

namespace CrefisaKafka.Infrastructure.Common;

public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
