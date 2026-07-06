using System.Text.Json;
using CrefisaKafka.Application.Common.Events;
using CrefisaKafka.Application.Common.Json;
using CrefisaKafka.Application.LoanRequests;
using CrefisaKafka.Infrastructure.Persistence;

namespace CrefisaKafka.Infrastructure.Outbox;

public sealed class OutboxStore : IOutbox
{
    private readonly CrefisaDbContext _dbContext;

    public OutboxStore(CrefisaDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(
        IntegrationEvent integrationEvent,
        Guid aggregateId,
        CancellationToken cancellationToken)
    {
        var payload = integrationEvent switch
        {
            LoanRequestCreatedIntegrationEvent loanRequestCreated =>
                JsonSerializer.Serialize(loanRequestCreated, JsonDefaults.Options),
            _ => throw new NotSupportedException($"Evento {integrationEvent.GetType().Name} nao suportado.")
        };

        var message = OutboxMessage.Create(
            integrationEvent.MessageId,
            aggregateId,
            integrationEvent.GetType().Name,
            payload,
            integrationEvent.OccurredAt);

        _dbContext.OutboxMessages.Add(message);

        return Task.CompletedTask;
    }
}
