using CrefisaKafka.Application.LoanRequests;
using CrefisaKafka.Domain.LoanRequests;
using CrefisaKafka.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CrefisaKafka.Infrastructure.Repositories;

public sealed class LoanRequestRepository : ILoanRequestRepository
{
    private readonly CrefisaDbContext _dbContext;

    public LoanRequestRepository(CrefisaDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(LoanRequest loanRequest, CancellationToken cancellationToken)
    {
        await _dbContext.LoanRequests.AddAsync(loanRequest, cancellationToken);
    }

    public async Task<LoanRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _dbContext.LoanRequests
            .SingleOrDefaultAsync(loanRequest => loanRequest.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<LoanRequest>> ListLatestAsync(int take, CancellationToken cancellationToken)
    {
        return await _dbContext.LoanRequests
            .AsNoTracking()
            .OrderByDescending(loanRequest => loanRequest.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);
    }
}
