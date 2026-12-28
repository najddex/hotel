using Hotel.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Tests.Commun;

public class SocleTests
{
    [Fact]
    public async Task Espaces_ChambreEtSalle_PartagentLaMemeTable()
    {
        using var test = new TestDb();
        using (var db = test.CreerContexte())
        {
            db.Chambres.Add(new Chambre { Numero = "1", Libelle = "C1", Capacite = 2, Tarif = 500 });
            db.SallesReunion.Add(new SalleReunion { Libelle = "S1", Capacite = 10, Tarif = 900 });
            await db.SaveChangesAsync();
        }

        using var lecture = test.CreerContexte();
        Assert.Equal(2, await lecture.Espaces.CountAsync());
        Assert.Single(await lecture.Chambres.ToListAsync());
    }

    [Fact]
    public async Task Reservation_DateFinAvantDateDebut_EstRefusee()
    {
        using var test = new TestDb();
        using var db = test.CreerContexte();
        var jour = new DateTime(2027, 1, 10);
        db.Reservations.Add(new Reservation
        {
            Client = new Client { Nom = "A", Prenom = "B", Email = "a@b.ma" },
            Espace = new Chambre { Numero = "1", Libelle = "C1", Capacite = 1, Tarif = 400 },
            NbPersonnes = 1,
            DateDebut = jour,
            DateFin = jour.AddDays(-1)
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }
}
