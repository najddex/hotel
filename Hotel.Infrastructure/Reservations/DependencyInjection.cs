using Hotel.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Hotel.Infrastructure.Reservations;

public static class DependencyInjection
{
    public static IServiceCollection AddReservations(this IServiceCollection services)
    {
        services.AddScoped<IReservationService, ReservationServiceProvisoire>();
        return services;
    }
}
