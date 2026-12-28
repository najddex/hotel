using Hotel.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Hotel.Infrastructure.Facturation;

public static class DependencyInjection
{
    public static IServiceCollection AddFacturation(this IServiceCollection services)
    {
        services.AddScoped<IFacturationService, FacturationService>();
        services.AddScoped<IPaiementService, FacturationService>();
        return services;
    }
}
