using Hotel.Domain.Enums;

namespace Hotel.Domain.Entities;

public class Chambre : Espace
{
    public string Numero { get; set; } = string.Empty;
    public TypeChambre Type { get; set; }
    public int Etage { get; set; }
}
