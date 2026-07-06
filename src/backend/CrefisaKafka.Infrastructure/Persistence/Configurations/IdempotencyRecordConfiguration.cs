using CrefisaKafka.Infrastructure.Idempotency;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrefisaKafka.Infrastructure.Persistence.Configurations;

public sealed class IdempotencyRecordConfiguration : IEntityTypeConfiguration<IdempotencyRecord>
{
    public void Configure(EntityTypeBuilder<IdempotencyRecord> builder)
    {
        builder.ToTable("IdempotencyRecords");

        builder.HasKey(record => record.Key);

        builder.Property(record => record.Key)
            .HasMaxLength(120);

        builder.Property(record => record.RequestHash)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(record => record.ResponseJson)
            .HasColumnType("nvarchar(max)")
            .IsRequired();
    }
}
