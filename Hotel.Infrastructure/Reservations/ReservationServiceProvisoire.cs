using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Hotel.Domain.Enums;
using Hotel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure.Reservations;

/// <summary>PROVISOIRE (membre 4) : lecture et clôture sans contrôle.</summary>
public class ReservationServiceProvisoire(HotelDbContext db) : IReservationService
{
    public Task<Reservation?> ObtenirAsync(int reservationId)
        => db.Reservations
            .Include(r => r.Espace)
            .Include(r => r.Consommations)
            .FirstOrDefaultAsync(r => r.Id == reservationId);

    public async Task TerminerAsync(int reservationId)
    {
        var reservation = await db.Reservations.FindAsync(reservationId)
            ?? throw new InvalidOperationException($"Réservation {reservationId} introuvable.");
        reservation.Statut = StatutReservation.Terminee;
        await db.SaveChangesAsync();
    }
}
