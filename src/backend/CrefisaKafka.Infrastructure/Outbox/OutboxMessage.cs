namespace CrefisaKafka.Infrastructure.Outbox;

public sealed class OutboxMessage
{
    private OutboxMessage()
    {
    }

    private OutboxMessage(
        Guid id,
        Guid aggregateId,
        string messageType,
        string payload,
        DateTimeOffset occurredAt)
    {
        Id = id;
        AggregateId = aggregateId;
        MessageType = messageType;
        Payload = payload;
        OccurredAt = occurredAt;
    }

    public Guid Id { get; private set; }
    public Guid AggregateId { get; private set; }
    public string MessageType { get; private set; } = string.Empty;
    public string Payload { get; private set; } = string.Empty;
    public DateTimeOffset OccurredAt { get; private set; }
    public DateTimeOffset? PublishedAt { get; private set; }
    public string? LastError { get; private set; }

    public static OutboxMessage Create(
        Guid id,
        Guid aggregateId,
        string messageType,
        string payload,
        DateTimeOffset occurredAt)
    {
        return new OutboxMessage(id, aggregateId, messageType, payload, occurredAt);
    }

    public void MarkPublished(DateTimeOffset publishedAt)
    {
        PublishedAt = publishedAt;
        LastError = null;
    }

    public void RegisterFailure(string error)
    {
        LastError = error.Length > 1000 ? error[..1000] : error;
    }
}
