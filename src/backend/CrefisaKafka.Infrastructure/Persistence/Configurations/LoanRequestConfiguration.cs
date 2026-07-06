using CrefisaKafka.Domain.LoanRequests;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrefisaKafka.Infrastructure.Persistence.Configurations;

public sealed class LoanRequestConfiguration : IEntityTypeConfiguration<LoanRequest>
{
    public void Configure(EntityTypeBuilder<LoanRequest> builder)
    {
        builder.ToTable("LoanRequests");

        builder.HasKey(loanRequest => loanRequest.Id);

        builder.Property(loanRequest => loanRequest.CustomerName)
            .HasMaxLength(160)
            .IsRequired();

        builder.Property(loanRequest => loanRequest.Document)
            .HasMaxLength(11)
            .IsRequired();

        builder.Property(loanRequest => loanRequest.MonthlyIncome)
            .HasPrecision(18, 2);

        builder.Property(loanRequest => loanRequest.RequestedAmount)
            .HasPrecision(18, 2);

        builder.Property(loanRequest => loanRequest.Status)
            .HasConversion<string>()
            .HasMaxLength(40)
            .IsRequired();

        builder.Property(loanRequest => loanRequest.DecisionReason)
            .HasMaxLength(500);

        builder.Property(loanRequest => loanRequest.IdempotencyKey)
            .HasMaxLength(120)
            .IsRequired();

        builder.Ignore(loanRequest => loanRequest.InstallmentValue);

        builder.HasIndex(loanRequest => loanRequest.IdempotencyKey)
            .IsUnique();
    }
}
