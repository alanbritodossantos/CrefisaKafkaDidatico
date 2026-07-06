using CrefisaKafka.Application.Common.Abstractions;

namespace CrefisaKafka.Infrastructure.Persistence;

public sealed class EfUnitOfWork : IUnitOfWork
{
    private readonly CrefisaDbContext _dbContext;

    public EfUnitOfWork(CrefisaDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
