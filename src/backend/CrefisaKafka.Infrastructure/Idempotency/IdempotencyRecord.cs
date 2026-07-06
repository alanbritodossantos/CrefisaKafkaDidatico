namespace CrefisaKafka.Infrastructure.Idempotency;

public sealed class IdempotencyRecord
{
    private IdempotencyRecord()
    {
    }

    private IdempotencyRecord(
        string key,
        string requestHash,
        string responseJson,
        int statusCode,
        DateTimeOffset createdAt)
    {
        Key = key;
        RequestHash = requestHash;
        ResponseJson = responseJson;
        StatusCode = statusCode;
        CreatedAt = createdAt;
    }

    public string Key { get; private set; } = string.Empty;
    public string RequestHash { get; private set; } = string.Empty;
    public string ResponseJson { get; private set; } = string.Empty;
    public int StatusCode { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public static IdempotencyRecord Create(
        string key,
        string requestHash,
        string responseJson,
        int statusCode,
        DateTimeOffset createdAt)
    {
        return new IdempotencyRecord(key, requestHash, responseJson, statusCode, createdAt);
    }
}
