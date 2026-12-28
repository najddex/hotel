using Hotel.Domain.Entities;

namespace Hotel.Application.Facturation;

public record LigneFacture(string Libelle, int Quantite, decimal PrixUnitaire)
{
    public decimal Montant => Quantite * PrixUnitaire;
}

public record MontantsFacture(decimal SousTotal, decimal Remise, decimal Total);

/// <summary>Règles de calcul, sans base de données : faciles à tester.</summary>
public static class CalculFacture
{
    public static List<LigneFacture> Lignes(Reservation reservation)
    {
        var lignes = new List<LigneFacture>();
        var jours = (reservation.DateFin.Date - reservation.DateDebut.Date).Days;

        // Chambre : par nuit. Salle : par jour, premier et dernier inclus.
        if (reservation.Espace is Chambre chambre)
            lignes.Add(new(chambre.Libelle + " (nuits)", Math.Max(1, jours), chambre.Tarif));
        else if (reservation.Espace is SalleReunion salle)
            lignes.Add(new(salle.Libelle + " (jours)", jours + 1, salle.Tarif));
        else if (reservation.ServiceHotel is not null && reservation.Consommations.Count == 0)
            lignes.Add(new(reservation.ServiceHotel.Nom, reservation.NbPersonnes, reservation.ServiceHotel.Prix));

        lignes.AddRange(reservation.Consommations
            .OrderBy(c => c.Date)
            .Select(c => new LigneFacture(c.ServiceHotel?.Nom ?? "Service", c.Quantite, c.PrixUnitaire)));

        return lignes;
    }

    public static MontantsFacture Calculer(IEnumerable<LigneFacture> lignes, decimal tauxRemise)
    {
        if (tauxRemise is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(tauxRemise));

        var sousTotal = lignes.Sum(l => l.Montant);
        var remise = Math.Round(sousTotal * tauxRemise, 2, MidpointRounding.AwayFromZero);
        return new(sousTotal, remise, sousTotal - remise);
    }
}
