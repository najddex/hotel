using Hotel.Domain.Entities;

namespace Hotel.Application.Interfaces;

public interface IReservationService
{
    /// <summary>Charge la réservation avec Espace et Consommations.</summary>
    Task<Reservation?> ObtenirAsync(int reservationId);
    Task TerminerAsync(int reservationId);
}
