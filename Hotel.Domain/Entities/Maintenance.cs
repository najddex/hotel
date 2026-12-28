namespace Hotel.Domain.Entities;

public class Maintenance
{
    public int Id { get; set; }
    public DateTime DateDebut { get; set; }
    public DateTime DateFin { get; set; }
    public string Description { get; set; } = string.Empty;

    public int EspaceId { get; set; }
    public Espace? Espace { get; set; }
}
