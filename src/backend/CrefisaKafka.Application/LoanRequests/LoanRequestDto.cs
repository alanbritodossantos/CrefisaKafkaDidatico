using CrefisaKafka.Domain.LoanRequests;

namespace CrefisaKafka.Application.LoanRequests;

public sealed record LoanRequestDto(
    Guid Id,
    string CustomerName,
    string Document,
    decimal MonthlyIncome,
    decimal RequestedAmount,
    int Installments,
    decimal InstallmentValue,
    string Status,
    string? DecisionReason,
    string IdempotencyKey,
    DateTimeOffset CreatedAt,
    DateTimeOffset? DecidedAt)
{
    public static LoanRequestDto FromDomain(LoanRequest loanRequest)
    {
        return new LoanRequestDto(
            loanRequest.Id,
            loanRequest.CustomerName,
            loanRequest.Document,
            loanRequest.MonthlyIncome,
            loanRequest.RequestedAmount,
            loanRequest.Installments,
            loanRequest.InstallmentValue,
            loanRequest.Status.ToString(),
            loanRequest.DecisionReason,
            loanRequest.IdempotencyKey,
            loanRequest.CreatedAt,
            loanRequest.DecidedAt);
    }
}
