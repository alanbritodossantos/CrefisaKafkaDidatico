namespace CrefisaKafka.Domain.LoanRequests;

public sealed record LoanDecision(bool Approved, string Reason);
