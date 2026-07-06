using CrefisaKafka.Application.LoanRequests;
using CrefisaKafka.Domain.LoanRequests;

namespace CrefisaKafka.UnitTests;

public sealed class LoanRequestTests
{
    [Fact]
    public void Create_Should_Normalize_Document()
    {
        var loanRequest = LoanRequest.Create(
            Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
            "Ana Souza",
            "123.456.789-01",
            2500,
            8000,
            24,
            "aula-001",
            DateTimeOffset.Parse("2026-01-01T00:00:00Z"));

        Assert.Equal("12345678901", loanRequest.Document);
        Assert.Equal(LoanRequestStatus.Received, loanRequest.Status);
    }

    [Fact]
    public void DecisionPolicy_Should_Approve_When_Installment_Fits_Income()
    {
        var loanRequest = LoanRequest.Create(
            Guid.NewGuid(),
            "Ana Souza",
            "12345678901",
            3000,
            6000,
            24,
            "aula-002",
            DateTimeOffset.UtcNow);

        var decision = new SimpleLoanDecisionPolicy().Decide(loanRequest);

        Assert.True(decision.Approved);
    }

    [Fact]
    public void DecisionPolicy_Should_Reject_When_Installment_Is_Too_High()
    {
        var loanRequest = LoanRequest.Create(
            Guid.NewGuid(),
            "Ana Souza",
            "12345678901",
            2000,
            12000,
            6,
            "aula-003",
            DateTimeOffset.UtcNow);

        var decision = new SimpleLoanDecisionPolicy().Decide(loanRequest);

        Assert.False(decision.Approved);
        Assert.Contains("30%", decision.Reason);
    }
}
