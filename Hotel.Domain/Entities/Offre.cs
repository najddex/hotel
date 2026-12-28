using Hotel.Domain.Enums;

namespace Hotel.Domain.Entities;

public class Offre
{
    public int Id { get; set; }
    public string Titre { get; set; } = string.Empty;

    /// <summary>Taux : 0.10 = 10 %.</summary>
    public decimal Remise { get; set; }

    public NiveauFidelite NiveauRequis { get; set; }
    public DateTime DateDebut { get; set; }
    public DateTime DateFin { get; set; }
}
