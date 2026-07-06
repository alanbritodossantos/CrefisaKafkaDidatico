namespace CrefisaKafka.Application.LoanRequests;

public sealed record CreateLoanRequestCommand(
    string CustomerName,
    string Document,
    decimal MonthlyIncome,
    decimal RequestedAmount,
    int Installments);
