namespace CrefisaKafka.Application.LoanRequests;

public interface IIdempotencyStore
{
    Task<IdempotencySnapshot?> FindAsync(string key, CancellationToken cancellationToken);

    Task SaveAsync(
        string key,
        string requestHash,
        string responseJson,
        int statusCode,
        CancellationToken cancellationToken);
}
