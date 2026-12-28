using Hotel.Domain.Enums;

namespace Hotel.Domain.Entities;

public class Facture
{
    public int Id { get; set; }
    public DateTime Date { get; set; }

    /// <summary>Net à payer en DH, remise déduite.</summary>
    public decimal Total { get; set; }

    /// <summary>Montant de la remise en DH.</summary>
    public decimal Remise { get; set; }

    public StatutFacture Statut { get; set; } = StatutFacture.Impayee;

    public int ReservationId { get; set; }
    public Reservation? Reservation { get; set; }

    public ICollection<Paiement> Paiements { get; set; } = new List<Paiement>();
}
