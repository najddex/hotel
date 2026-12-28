using Hotel.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Hotel.Infrastructure.Chambres;

public static class DependencyInjection
{
    public static IServiceCollection AddChambres(this IServiceCollection services)
    {
        services.AddScoped<IDisponibiliteService, DisponibiliteServiceProvisoire>();
        return services;
    }
}
