using CrefisaKafka.Application.Common.Abstractions;
using CrefisaKafka.Application.LoanRequests;
using CrefisaKafka.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CrefisaKafka.Infrastructure.ProcessedMessages;

public sealed class EventProcessingStore : IEventProcessingStore
{
    private readonly CrefisaDbContext _dbContext;
    private readonly IClock _clock;

    public EventProcessingStore(CrefisaDbContext dbContext, IClock clock)
    {
        _dbContext = dbContext;
        _clock = clock;
    }

    public async Task<bool> WasProcessedAsync(Guid messageId, CancellationToken cancellationToken)
    {
        return await _dbContext.ProcessedMessages
            .AsNoTracking()
            .AnyAsync(message => message.MessageId == messageId, cancellationToken);
    }

    public Task MarkProcessedAsync(Guid messageId, string messageType, CancellationToken cancellationToken)
    {
        _dbContext.ProcessedMessages.Add(
            ProcessedMessage.Create(messageId, messageType, _clock.UtcNow));

        return Task.CompletedTask;
    }
}
