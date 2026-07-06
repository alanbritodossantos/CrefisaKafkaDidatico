namespace CrefisaKafka.Application.Common.Events;

public abstract record IntegrationEvent(Guid MessageId, DateTimeOffset OccurredAt);
