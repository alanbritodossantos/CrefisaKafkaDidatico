using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CrefisaKafka.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    public static async Task EnsureDatabaseCreatedAsync(
        this IServiceProvider services,
        ILogger logger)
    {
        try
        {
            using var scope = services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<CrefisaDbContext>();

            await dbContext.Database.EnsureCreatedAsync();

            logger.LogInformation("Banco SQL Server pronto para o projeto didatico.");
        }
        catch (Exception exception)
        {
            logger.LogWarning(
                exception,
                "Nao foi possivel preparar o banco agora. Verifique se o SQL Server do docker-compose esta rodando.");
        }
    }
}
