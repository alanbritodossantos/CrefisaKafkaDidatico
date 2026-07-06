using CrefisaKafka.Domain.LoanRequests;

namespace CrefisaKafka.Application.LoanRequests;

public sealed class SimpleLoanDecisionPolicy : ILoanDecisionPolicy
{
    public LoanDecision Decide(LoanRequest request)
    {
        var maximumSafeInstallment = request.MonthlyIncome * 0.30m;
        var maximumTotalCredit = request.MonthlyIncome * 10m;

        if (request.InstallmentValue > maximumSafeInstallment)
        {
            return new LoanDecision(
                Approved: false,
                Reason: $"Parcela de {request.InstallmentValue:C} passa de 30% da renda mensal.");
        }

        if (request.RequestedAmount > maximumTotalCredit)
        {
            return new LoanDecision(
                Approved: false,
                Reason: $"Valor solicitado passa de 10 vezes a renda mensal.");
        }

        return new LoanDecision(
            Approved: true,
            Reason: "Solicitacao aprovada pela regra didatica: parcela cabe na renda e valor total esta dentro do limite.");
    }
}
