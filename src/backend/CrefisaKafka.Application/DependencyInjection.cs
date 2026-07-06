using CrefisaKafka.Application.LoanRequests;
using Microsoft.Extensions.DependencyInjection;

namespace CrefisaKafka.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<LoanRequestAppService>();
        services.AddScoped<LoanRequestProcessingService>();
        services.AddScoped<ILoanDecisionPolicy, SimpleLoanDecisionPolicy>();

        return services;
    }
}
