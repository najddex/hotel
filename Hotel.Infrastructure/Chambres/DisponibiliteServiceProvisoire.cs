using Hotel.Application.Interfaces;
using Hotel.Domain.Enums;
using Hotel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure.Chambres;

/// <summary>PROVISOIRE (membre 2) : ne vérifie ni les chevauchements ni la maintenance.</summary>
public class DisponibiliteServiceProvisoire(HotelDbContext db) : IDisponibiliteService
{
    public Task<bool> EstDisponibleAsync(int espaceId, DateTime debut, DateTime fin, int? reservationIgnoreeId = null)
        => db.Espaces.AnyAsync(e => e.Id == espaceId && e.Actif);

    public async Task ChangerEtatAsync(int espaceId, EtatEspace etat)
    {
        var espace = await db.Espaces.FindAsync(espaceId)
            ?? throw new InvalidOperationException($"Espace {espaceId} introuvable.");
        espace.Etat = etat;
        await db.SaveChangesAsync();
    }
}
