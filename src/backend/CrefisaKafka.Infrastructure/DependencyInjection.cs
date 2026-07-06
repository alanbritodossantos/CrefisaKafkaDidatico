using CrefisaKafka.Application.Common.Abstractions;
using CrefisaKafka.Application.LoanRequests;
using CrefisaKafka.Infrastructure.Common;
using CrefisaKafka.Infrastructure.Idempotency;
using CrefisaKafka.Infrastructure.Kafka;
using CrefisaKafka.Infrastructure.Outbox;
using CrefisaKafka.Infrastructure.Persistence;
using CrefisaKafka.Infrastructure.ProcessedMessages;
using CrefisaKafka.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CrefisaKafka.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SqlServer")
            ?? throw new InvalidOperationException("ConnectionStrings:SqlServer nao foi configurada.");

        services.Configure<KafkaOptions>(configuration.GetSection(KafkaOptions.SectionName));

        services.AddDbContext<CrefisaDbContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });

        services.AddScoped<IClock, SystemClock>();
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();
        services.AddScoped<ILoanRequestRepository, LoanRequestRepository>();
        services.AddScoped<IIdempotencyStore, IdempotencyStore>();
        services.AddScoped<IOutbox, OutboxStore>();
        services.AddScoped<IEventProcessingStore, EventProcessingStore>();

        return services;
    }

    public static IServiceCollection AddKafkaOutboxPublisher(this IServiceCollection services)
    {
        services.AddHostedService<OutboxPublisherHostedService>();
        return services;
    }

    public static IServiceCollection AddKafkaLoanRequestConsumer(this IServiceCollection services)
    {
        services.AddHostedService<LoanRequestKafkaConsumerHostedService>();
        return services;
    }
}
