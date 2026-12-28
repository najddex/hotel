using Hotel.Domain.Entities;

namespace Hotel.Application.Interfaces;

public interface IFacturationService
{
    Task<Facture> GenererAsync(int reservationId);
}
