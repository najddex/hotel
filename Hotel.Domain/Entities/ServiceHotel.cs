using Hotel.Domain.Enums;

namespace Hotel.Domain.Entities;

public class ServiceHotel
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public CategorieService Categorie { get; set; }
    public decimal Prix { get; set; }
    public int CapaciteParCreneau { get; set; }
}
