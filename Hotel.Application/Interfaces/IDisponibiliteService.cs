using Hotel.Domain.Enums;

namespace Hotel.Application.Interfaces;

public interface IDisponibiliteService
{
    Task<bool> EstDisponibleAsync(int espaceId, DateTime debut, DateTime fin, int? reservationIgnoreeId = null);
    Task ChangerEtatAsync(int espaceId, EtatEspace etat);
}
