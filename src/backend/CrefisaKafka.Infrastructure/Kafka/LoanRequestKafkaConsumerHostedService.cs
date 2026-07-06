using System.Text.Json;
using Confluent.Kafka;
using CrefisaKafka.Application.Common.Events;
using CrefisaKafka.Application.Common.Json;
using CrefisaKafka.Application.LoanRequests;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CrefisaKafka.Infrastructure.Kafka;

public sealed class LoanRequestKafkaConsumerHostedService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly KafkaOptions _options;
    private readonly ILogger<LoanRequestKafkaConsumerHostedService> _logger;

    public LoanRequestKafkaConsumerHostedService(
        IServiceScopeFactory scopeFactory,
        IOptions<KafkaOptions> options,
        ILogger<LoanRequestKafkaConsumerHostedService> logger)
    {
        _scopeFactory = scopeFactory;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = _options.BootstrapServers,
            GroupId = _options.ConsumerGroup,
            ClientId = "crefisa-worker-credit-analysis",
            EnableAutoCommit = false,
            AutoOffsetReset = AutoOffsetReset.Earliest
        };

        using var consumer = new ConsumerBuilder<string, string>(config).Build();
        consumer.Subscribe(_options.LoanRequestsTopic);

        _logger.LogInformation("Consumer Kafka ouvindo o topico {Topic}.", _options.LoanRequestsTopic);

        while (!stoppingToken.IsCancellationRequested)
        {
            ConsumeResult<string, string>? result = null;

            try
            {
                result = consumer.Consume(stoppingToken);
                var integrationEvent = JsonSerializer.Deserialize<LoanRequestCreatedIntegrationEvent>(
                    result.Message.Value,
                    JsonDefaults.Options);

                if (integrationEvent is null)
                {
                    _logger.LogWarning("Mensagem Kafka vazia ou invalida no offset {Offset}.", result.Offset);
                    consumer.Commit(result);
                    continue;
                }

                using var scope = _scopeFactory.CreateScope();
                var processor = scope.ServiceProvider.GetRequiredService<LoanRequestProcessingService>();

                await processor.ProcessAsync(integrationEvent, stoppingToken);

                consumer.Commit(result);

                _logger.LogInformation(
                    "Mensagem {MessageId} processada para a solicitacao {LoanRequestId}.",
                    integrationEvent.MessageId,
                    integrationEvent.LoanRequestId);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (JsonException exception) when (result is not null)
            {
                _logger.LogError(exception, "Mensagem Kafka com JSON invalido. Offset {Offset} sera confirmado para nao travar a aula.", result.Offset);
                consumer.Commit(result);
            }
            catch (ConsumeException exception)
            {
                _logger.LogError(exception, "Erro ao consumir mensagem do Kafka.");
                await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Nao foi possivel processar a mensagem. Ela sera lida novamente depois.");
                await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken);
            }
        }

        consumer.Close();
    }
}
