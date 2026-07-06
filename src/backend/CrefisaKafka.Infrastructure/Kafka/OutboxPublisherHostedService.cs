using System.Text;
using Confluent.Kafka;
using CrefisaKafka.Application.Common.Abstractions;
using CrefisaKafka.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CrefisaKafka.Infrastructure.Kafka;

public sealed class OutboxPublisherHostedService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly KafkaOptions _options;
    private readonly ILogger<OutboxPublisherHostedService> _logger;

    public OutboxPublisherHostedService(
        IServiceScopeFactory scopeFactory,
        IOptions<KafkaOptions> options,
        ILogger<OutboxPublisherHostedService> logger)
    {
        _scopeFactory = scopeFactory;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var producerConfig = new ProducerConfig
        {
            BootstrapServers = _options.BootstrapServers,
            ClientId = "crefisa-api-outbox-publisher",
            EnableIdempotence = true,
            Acks = Acks.All,
            MessageSendMaxRetries = 5
        };

        using var producer = new ProducerBuilder<string, string>(producerConfig).Build();

        _logger.LogInformation("Outbox publisher enviando eventos para o topico {Topic}.", _options.LoanRequestsTopic);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await PublishPendingMessagesAsync(producer, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Erro inesperado ao publicar outbox.");
            }

            await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
        }
    }

    private async Task PublishPendingMessagesAsync(
        IProducer<string, string> producer,
        CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<CrefisaDbContext>();
        var clock = scope.ServiceProvider.GetRequiredService<IClock>();

        var messages = await dbContext.OutboxMessages
            .Where(message => message.PublishedAt == null)
            .OrderBy(message => message.OccurredAt)
            .Take(10)
            .ToListAsync(cancellationToken);

        foreach (var outboxMessage in messages)
        {
            try
            {
                var kafkaMessage = new Message<string, string>
                {
                    Key = outboxMessage.AggregateId.ToString(),
                    Value = outboxMessage.Payload,
                    Headers = new Headers
                    {
                        { "message-id", Encoding.UTF8.GetBytes(outboxMessage.Id.ToString()) },
                        { "message-type", Encoding.UTF8.GetBytes(outboxMessage.MessageType) }
                    }
                };

                await producer.ProduceAsync(_options.LoanRequestsTopic, kafkaMessage, cancellationToken);

                outboxMessage.MarkPublished(clock.UtcNow);

                _logger.LogInformation(
                    "Outbox {MessageId} publicado no Kafka.",
                    outboxMessage.Id);
            }
            catch (Exception exception)
            {
                outboxMessage.RegisterFailure(exception.Message);

                _logger.LogWarning(
                    exception,
                    "Outbox {MessageId} nao foi publicado. O servico tentara novamente.",
                    outboxMessage.Id);
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
