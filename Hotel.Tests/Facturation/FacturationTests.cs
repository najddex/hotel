using Hotel.Application.Facturation;
using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Hotel.Domain.Enums;
using Hotel.Infrastructure.Data;
using Hotel.Infrastructure.Facturation;
using Hotel.Tests.Commun;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Tests.Facturation;

public class FacturationTests
{
    private static Reservation Sejour() => new()
    {
        Client = new Client { Nom = "A", Prenom = "B", Email = "a@b.ma" },
        Espace = new Chambre { Numero = "1", Libelle = "C1", Capacite = 2, Tarif = 600, Etat = EtatEspace.Occupe },
        NbPersonnes = 2,
        DateDebut = new DateTime(2027, 1, 10, 14, 0, 0),
        DateFin = new DateTime(2027, 1, 12, 11, 0, 0),
        Statut = StatutReservation.EnCours
    };

    [Theory]
    [InlineData(0, 1200)]
    [InlineData(0.05, 1140)]
    [InlineData(0.10, 1080)]
    public void Calculer_AppliqueLaRemise(double taux, double attendu)
    {
        var montants = CalculFacture.Calculer(CalculFacture.Lignes(Sejour()), (decimal)taux);

        Assert.Equal((decimal)attendu, montants.Total);
    }

    [Fact]
    public void Calculer_AjouteLesConsommations()
    {
        var sejour = Sejour();
        sejour.Consommations.Add(new Consommation { Quantite = 2, PrixUnitaire = 180 });

        Assert.Equal(1560m, CalculFacture.Calculer(CalculFacture.Lignes(sejour), 0).Total);
    }

    [Fact]
    public async Task Encaisser_PaiementPartielPuisSolde_ClotureLeSejourUneSeuleFois()
    {
        using var test = new TestDb();
        using var db = test.CreerContexte();
        var sejour = Sejour();
        db.Reservations.Add(sejour);
        await db.SaveChangesAsync();

        var fidelite = new FideliteFactice();
        var service = new FacturationService(db, new ReservationFactice(db), fidelite, new DisponibiliteFactice(db));
        var facture = await service.GenererAsync(sejour.Id);

        await service.EncaisserAsync(facture.Id, 200, ModePaiement.Especes);
        Assert.Equal(StatutReservation.EnCours, sejour.Statut);
        Assert.Equal(0, fidelite.MontantCredite);

        await service.EncaisserAsync(facture.Id, 1000, ModePaiement.Carte);
        Assert.Equal(StatutFacture.Payee, facture.Statut);
        Assert.Equal(StatutReservation.Terminee, sejour.Statut);
        Assert.Equal(EtatEspace.ANettoyer, sejour.Espace!.Etat);
        Assert.Equal(1200m, fidelite.MontantCredite);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.EncaisserAsync(facture.Id, 1, ModePaiement.Carte));
    }

    private sealed class FideliteFactice : IFideliteService
    {
        public decimal MontantCredite { get; private set; }

        public Task AjouterPointsAsync(int clientId, decimal montantPaye)
        {
            MontantCredite += montantPaye;
            return Task.CompletedTask;
        }

        public Task<decimal> ObtenirRemiseAsync(int clientId) => Task.FromResult(0m);
    }

    private sealed class ReservationFactice(HotelDbContext db) : IReservationService
    {
        public Task<Reservation?> ObtenirAsync(int reservationId)
            => db.Reservations.Include(r => r.Espace).Include(r => r.Consommations)
                .FirstOrDefaultAsync(r => r.Id == reservationId);

        public async Task TerminerAsync(int reservationId)
        {
            (await db.Reservations.FindAsync(reservationId))!.Statut = StatutReservation.Terminee;
            await db.SaveChangesAsync();
        }
    }

    private sealed class DisponibiliteFactice(HotelDbContext db) : IDisponibiliteService
    {
        public Task<bool> EstDisponibleAsync(int espaceId, DateTime debut, DateTime fin, int? reservationIgnoreeId = null)
            => Task.FromResult(true);

        public async Task ChangerEtatAsync(int espaceId, EtatEspace etat)
        {
            (await db.Espaces.FindAsync(espaceId))!.Etat = etat;
            await db.SaveChangesAsync();
        }
    }
}
