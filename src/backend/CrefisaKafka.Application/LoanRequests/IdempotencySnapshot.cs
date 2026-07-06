namespace CrefisaKafka.Application.LoanRequests;

public sealed record IdempotencySnapshot(
    string Key,
    string RequestHash,
    string ResponseJson,
    int StatusCode);
