using CrefisaKafka.Application.Common.Abstractions;
using CrefisaKafka.Application.LoanRequests;
using CrefisaKafka.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CrefisaKafka.Infrastructure.Idempotency;

public sealed class IdempotencyStore : IIdempotencyStore
{
    private readonly CrefisaDbContext _dbContext;
    private readonly IClock _clock;

    public IdempotencyStore(CrefisaDbContext dbContext, IClock clock)
    {
        _dbContext = dbContext;
        _clock = clock;
    }

    public async Task<IdempotencySnapshot?> FindAsync(string key, CancellationToken cancellationToken)
    {
        return await _dbContext.IdempotencyRecords
            .AsNoTracking()
            .Where(record => record.Key == key)
            .Select(record => new IdempotencySnapshot(
                record.Key,
                record.RequestHash,
                record.ResponseJson,
                record.StatusCode))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public Task SaveAsync(
        string key,
        string requestHash,
        string responseJson,
        int statusCode,
        CancellationToken cancellationToken)
    {
        _dbContext.IdempotencyRecords.Add(
            IdempotencyRecord.Create(key, requestHash, responseJson, statusCode, _clock.UtcNow));

        return Task.CompletedTask;
    }
}
