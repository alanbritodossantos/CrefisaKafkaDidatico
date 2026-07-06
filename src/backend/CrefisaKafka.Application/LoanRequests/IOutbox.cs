using CrefisaKafka.Application.Common.Events;

namespace CrefisaKafka.Application.LoanRequests;

public interface IOutbox
{
    Task AddAsync(IntegrationEvent integrationEvent, Guid aggregateId, CancellationToken cancellationToken);
}
