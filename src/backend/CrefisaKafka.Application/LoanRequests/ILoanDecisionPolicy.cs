using CrefisaKafka.Domain.LoanRequests;

namespace CrefisaKafka.Application.LoanRequests;

public interface ILoanDecisionPolicy
{
    LoanDecision Decide(LoanRequest request);
}
