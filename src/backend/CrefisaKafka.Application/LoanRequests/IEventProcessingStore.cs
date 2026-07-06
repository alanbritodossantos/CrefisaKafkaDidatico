namespace CrefisaKafka.Application.LoanRequests;

public interface IEventProcessingStore
{
    Task<bool> WasProcessedAsync(Guid messageId, CancellationToken cancellationToken);

    Task MarkProcessedAsync(Guid messageId, string messageType, CancellationToken cancellationToken);
}
