namespace CrefisaKafka.Infrastructure.ProcessedMessages;

public sealed class ProcessedMessage
{
    private ProcessedMessage()
    {
    }

    private ProcessedMessage(Guid messageId, string messageType, DateTimeOffset processedAt)
    {
        MessageId = messageId;
        MessageType = messageType;
        ProcessedAt = processedAt;
    }

    public Guid MessageId { get; private set; }
    public string MessageType { get; private set; } = string.Empty;
    public DateTimeOffset ProcessedAt { get; private set; }

    public static ProcessedMessage Create(Guid messageId, string messageType, DateTimeOffset processedAt)
    {
        return new ProcessedMessage(messageId, messageType, processedAt);
    }
}
