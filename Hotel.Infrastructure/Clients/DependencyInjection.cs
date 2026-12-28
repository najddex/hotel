using Hotel.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Hotel.Infrastructure.Clients;

public static class DependencyInjection
{
    public static IServiceCollection AddClients(this IServiceCollection services)
    {
        services.AddScoped<IFideliteService, FideliteServiceProvisoire>();
        return services;
    }
}
