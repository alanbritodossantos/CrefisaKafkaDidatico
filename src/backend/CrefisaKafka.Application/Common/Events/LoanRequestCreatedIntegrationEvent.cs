namespace CrefisaKafka.Application.Common.Events;

public sealed record LoanRequestCreatedIntegrationEvent(
    Guid MessageId,
    DateTimeOffset OccurredAt,
    Guid LoanRequestId,
    string CustomerName,
    string Document,
    decimal MonthlyIncome,
    decimal RequestedAmount,
    int Installments,
    string IdempotencyKey) : IntegrationEvent(MessageId, OccurredAt);
