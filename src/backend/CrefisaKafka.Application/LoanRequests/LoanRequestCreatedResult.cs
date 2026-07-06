namespace CrefisaKafka.Application.LoanRequests;

public sealed record LoanRequestCreatedResult(
    LoanRequestDto LoanRequest,
    bool ReusedFromIdempotency);
