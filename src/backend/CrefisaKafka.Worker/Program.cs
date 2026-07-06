using CrefisaKafka.Application;
using CrefisaKafka.Infrastructure;
using CrefisaKafka.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

var builder = Host.CreateApplicationBuilder(args);

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddKafkaLoanRequestConsumer();

var host = builder.Build();

var logger = host.Services
    .GetRequiredService<ILoggerFactory>()
    .CreateLogger("Database");

await host.Services.EnsureDatabaseCreatedAsync(logger);

await host.RunAsync();
