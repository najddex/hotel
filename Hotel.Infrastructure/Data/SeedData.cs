using Hotel.Domain.Entities;
using Hotel.Domain.Enums;
using Hotel.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Hotel.Infrastructure.Data;

public static class SeedData
{
    public static async Task InitialiserAsync(IServiceProvider services, string? motDePasse)
    {
        var db = services.GetRequiredService<HotelDbContext>();
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var role in Roles.Tous)
        {
            if (!await roles.RoleExistsAsync(role))
                Verifier(await roles.CreateAsync(new IdentityRole(role)));
        }

        await AjouterDonneesAsync(db);
        await AjouterDemonstrationAsync(db);

        // Sans mot de passe dans les user-secrets, aucun compte de test n'est créé.
        if (string.IsNullOrWhiteSpace(motDePasse))
            return;

        await CreerCompteAsync(users, "admin@hotel.local", Roles.Admin, motDePasse);
        await CreerCompteAsync(users, "reception@hotel.local", Roles.Receptionniste, motDePasse);
        await CreerCompteAsync(users, "service@hotel.local", Roles.PersonnelService, motDePasse);
        await CreerCompteAsync(users, "maintenance@hotel.local", Roles.Maintenance, motDePasse);

        var client = await db.Clients.OrderBy(c => c.Id).FirstAsync();
        await CreerCompteAsync(users, client.Email, Roles.Client, motDePasse, client.Id);
    }

    private static async Task CreerCompteAsync(UserManager<ApplicationUser> users,
        string email, string role, string motDePasse, int? clientId = null)
    {
        if (await users.FindByEmailAsync(email) is not null)
            return;

        var user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true, ClientId = clientId };
        Verifier(await users.CreateAsync(user, motDePasse));
        Verifier(await users.AddToRoleAsync(user, role));
    }

    private static void Verifier(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(e => e.Description)));
    }

    private static async Task AjouterDonneesAsync(HotelDbContext db)
    {
        if (await db.Espaces.AnyAsync())
            return;

        var chambre101 = new Chambre { Numero = "101", Libelle = "Chambre 101", Type = TypeChambre.Simple, Etage = 1, Capacite = 1, Tarif = 400 };
        db.Chambres.AddRange(
            chambre101,
            new Chambre { Numero = "102", Libelle = "Chambre 102", Type = TypeChambre.Double, Etage = 1, Capacite = 2, Tarif = 600 },
            new Chambre { Numero = "103", Libelle = "Chambre 103", Type = TypeChambre.Double, Etage = 1, Capacite = 2, Tarif = 600, Etat = EtatEspace.ANettoyer },
            new Chambre { Numero = "201", Libelle = "Chambre 201", Type = TypeChambre.Double, Etage = 2, Capacite = 3, Tarif = 700 },
            new Chambre { Numero = "202", Libelle = "Suite 202", Type = TypeChambre.Suite, Etage = 2, Capacite = 4, Tarif = 1500 });

        db.SallesReunion.AddRange(
            new SalleReunion { Libelle = "Salle Atlas", Capacite = 20, Tarif = 2000, Equipements = "Vidéoprojecteur, Wi-Fi" },
            new SalleReunion { Libelle = "Salle Rif", Capacite = 8, Tarif = 900, Equipements = "Écran, Wi-Fi" });

        db.ServicesHotel.AddRange(
            new ServiceHotel { Nom = "Dîner", Categorie = CategorieService.Restaurant, Prix = 180, CapaciteParCreneau = 40 },
            new ServiceHotel { Nom = "Massage", Categorie = CategorieService.Spa, Prix = 350, CapaciteParCreneau = 2 },
            new ServiceHotel { Nom = "Salle de sport", Categorie = CategorieService.Sport, Prix = 60, CapaciteParCreneau = 10 });

        var amina = new Client { Nom = "Alaoui", Prenom = "Amina", Email = "amina@example.com", Telephone = "0600000001", Preferences = "Étage élevé", Points = 600, Niveau = NiveauFidelite.Argent };
        db.Clients.AddRange(
            amina,
            new Client { Nom = "Bennani", Prenom = "Youssef", Email = "youssef@example.com", Telephone = "0600000002" },
            new Client { Nom = "Tazi", Prenom = "Salma", Email = "salma@example.com", Telephone = "0600000003", Points = 1600, Niveau = NiveauFidelite.Or });

        var debut = DateTime.Today.AddDays(2);
        db.Reservations.Add(new Reservation
        {
            Client = amina, Espace = chambre101, NbPersonnes = 1,
            DateDebut = debut, DateFin = debut.AddDays(3), Statut = StatutReservation.Confirmee
        });

        var annee = DateTime.Today.Year;
        db.Offres.AddRange(
            new Offre { Titre = "Spa fidélité", Remise = 0.15m, NiveauRequis = NiveauFidelite.Argent, DateDebut = new DateTime(annee, 1, 1), DateFin = new DateTime(annee + 1, 12, 31) },
            new Offre { Titre = "Week-end Or", Remise = 0.20m, NiveauRequis = NiveauFidelite.Or, DateDebut = new DateTime(annee, 1, 1), DateFin = new DateTime(annee + 1, 12, 31) });

        await db.SaveChangesAsync();
    }

    /// <summary>Un séjour à facturer, une arrivée du jour et une facture payée, pour essayer le tableau de bord.</summary>
    private static async Task AjouterDemonstrationAsync(HotelDbContext db)
    {
        if (await db.Factures.AnyAsync() || await db.Reservations.AnyAsync(r => r.Statut == StatutReservation.EnCours))
            return;

        var c102 = await db.Chambres.FirstOrDefaultAsync(c => c.Numero == "102");
        var c201 = await db.Chambres.FirstOrDefaultAsync(c => c.Numero == "201");
        var c202 = await db.Chambres.FirstOrDefaultAsync(c => c.Numero == "202");
        var youssef = await db.Clients.FirstOrDefaultAsync(c => c.Email == "youssef@example.com");
        var salma = await db.Clients.FirstOrDefaultAsync(c => c.Email == "salma@example.com");
        var diner = await db.ServicesHotel.FirstOrDefaultAsync(s => s.Nom == "Dîner");
        var massage = await db.ServicesHotel.FirstOrDefaultAsync(s => s.Nom == "Massage");
        if (c102 is null || c201 is null || c202 is null || youssef is null || salma is null || diner is null || massage is null)
            return;

        var jour = DateTime.Today;

        var sejour = new Reservation
        {
            Client = youssef, Espace = c102, NbPersonnes = 2,
            DateDebut = jour.AddDays(-2), DateFin = jour, Statut = StatutReservation.EnCours
        };
        sejour.Consommations.Add(new Consommation { ServiceHotel = diner, Date = jour.AddDays(-1), Quantite = 2, PrixUnitaire = diner.Prix });
        sejour.Consommations.Add(new Consommation { ServiceHotel = massage, Date = jour.AddDays(-1), Quantite = 1, PrixUnitaire = massage.Prix });
        c102.Etat = EtatEspace.Occupe;

        var arrivee = new Reservation
        {
            Client = salma, Espace = c202, NbPersonnes = 2,
            DateDebut = jour, DateFin = jour.AddDays(2), Statut = StatutReservation.Confirmee
        };
        c202.Etat = EtatEspace.Reserve;

        var passe = new Reservation
        {
            Client = salma, Espace = c201, NbPersonnes = 2,
            DateDebut = jour.AddDays(-5), DateFin = jour.AddDays(-3), Statut = StatutReservation.Terminee
        };
        var facture = new Facture { Reservation = passe, Date = jour.AddDays(-3), Total = 1260, Remise = 140, Statut = StatutFacture.Payee };
        facture.Paiements.Add(new Paiement { Date = jour.AddDays(-3), Montant = 1260, Mode = ModePaiement.Carte });

        db.Reservations.AddRange(sejour, arrivee);
        db.Factures.Add(facture);
        await db.SaveChangesAsync();
    }
}
