using CrefisaKafka.Infrastructure.ProcessedMessages;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrefisaKafka.Infrastructure.Persistence.Configurations;

public sealed class ProcessedMessageConfiguration : IEntityTypeConfiguration<ProcessedMessage>
{
    public void Configure(EntityTypeBuilder<ProcessedMessage> builder)
    {
        builder.ToTable("ProcessedMessages");

        builder.HasKey(message => message.MessageId);

        builder.Property(message => message.MessageType)
            .HasMaxLength(200)
            .IsRequired();
    }
}
