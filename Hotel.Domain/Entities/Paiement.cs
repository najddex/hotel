using Hotel.Domain.Enums;

namespace Hotel.Domain.Entities;

public class Paiement
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public decimal Montant { get; set; }
    public ModePaiement Mode { get; set; }

    public int FactureId { get; set; }
    public Facture? Facture { get; set; }
}
