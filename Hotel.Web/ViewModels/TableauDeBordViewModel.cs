using Hotel.Domain.Enums;

namespace Hotel.Web.ViewModels;

public record MouvementViewModel(string Client, string Espace, StatutReservation Statut);

public record RevenuJour(DateTime Jour, decimal Montant);

public class TableauDeBordViewModel
{
    public int TotalChambres { get; set; }
    public int ChambresOccupees { get; set; }
    public Dictionary<EtatEspace, int> Etats { get; set; } = [];
    public List<MouvementViewModel> Arrivees { get; set; } = [];
    public List<MouvementViewModel> Departs { get; set; } = [];
    public List<RevenuJour> SeptJours { get; set; } = [];
    public decimal RevenusMois { get; set; }

    public int TauxOccupation => TotalChambres == 0 ? 0 : (int)Math.Round(100.0 * ChambresOccupees / TotalChambres);
    public decimal RevenusJour => SeptJours.Count == 0 ? 0 : SeptJours[^1].Montant;
}
