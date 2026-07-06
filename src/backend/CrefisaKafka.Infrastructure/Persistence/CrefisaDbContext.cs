using CrefisaKafka.Domain.LoanRequests;
using CrefisaKafka.Infrastructure.Idempotency;
using CrefisaKafka.Infrastructure.Outbox;
using CrefisaKafka.Infrastructure.ProcessedMessages;
using Microsoft.EntityFrameworkCore;

namespace CrefisaKafka.Infrastructure.Persistence;

public sealed class CrefisaDbContext : DbContext
{
    public CrefisaDbContext(DbContextOptions<CrefisaDbContext> options)
        : base(options)
    {
    }

    public DbSet<LoanRequest> LoanRequests => Set<LoanRequest>();
    public DbSet<IdempotencyRecord> IdempotencyRecords => Set<IdempotencyRecord>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    public DbSet<ProcessedMessage> ProcessedMessages => Set<ProcessedMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CrefisaDbContext).Assembly);
    }
}
