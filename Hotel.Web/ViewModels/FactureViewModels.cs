using System.ComponentModel.DataAnnotations;
using Hotel.Application.Facturation;
using Hotel.Domain.Enums;

namespace Hotel.Web.ViewModels;

public record SejourAFacturer(int ReservationId, string Client, string Objet, DateTime DateDebut, DateTime DateFin);

public record FactureResume(int Id, DateTime Date, string Client, decimal Total, StatutFacture Statut);

public class FactureIndexViewModel
{
    public List<SejourAFacturer> Sejours { get; set; } = [];
    public List<FactureResume> Factures { get; set; } = [];
}

public record PaiementLigne(DateTime Date, ModePaiement Mode, decimal Montant);

public class FactureDetailsViewModel
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public StatutFacture Statut { get; set; }
    public string Client { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime DateDebut { get; set; }
    public DateTime DateFin { get; set; }
    public List<LigneFacture> Lignes { get; set; } = [];
    public List<PaiementLigne> Paiements { get; set; } = [];
    public decimal Remise { get; set; }
    public decimal Total { get; set; }
    public decimal Reste => Total - Paiements.Sum(p => p.Montant);
}

public class PaiementViewModel
{
    public int FactureId { get; set; }

    [Range(typeof(decimal), "0.01", "1000000", ParseLimitsInInvariantCulture = true, ErrorMessage = "Montant invalide.")]
    public decimal Montant { get; set; }

    public ModePaiement Mode { get; set; }
}
