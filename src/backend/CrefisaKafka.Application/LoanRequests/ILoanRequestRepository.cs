using CrefisaKafka.Domain.LoanRequests;

namespace CrefisaKafka.Application.LoanRequests;

public interface ILoanRequestRepository
{
    Task AddAsync(LoanRequest loanRequest, CancellationToken cancellationToken);

    Task<LoanRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<LoanRequest>> ListLatestAsync(int take, CancellationToken cancellationToken);
}
