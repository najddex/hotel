using Hotel.Domain.Enums;

namespace Hotel.Domain.Entities;

public class Client
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telephone { get; set; }
    public string? Preferences { get; set; }
    public int Points { get; set; }
    public NiveauFidelite Niveau { get; set; } = NiveauFidelite.Bronze;

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
