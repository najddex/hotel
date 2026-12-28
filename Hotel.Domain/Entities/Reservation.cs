using Hotel.Domain.Enums;

namespace Hotel.Domain.Entities;

/// <summary>Porte soit sur un espace (EspaceId), soit sur un service (ServiceHotelId), jamais les deux.</summary>
public class Reservation
{
    public int Id { get; set; }
    public DateTime DateDebut { get; set; }
    public DateTime DateFin { get; set; }
    public int NbPersonnes { get; set; }
    public StatutReservation Statut { get; set; } = StatutReservation.EnAttente;

    public int ClientId { get; set; }
    public Client? Client { get; set; }

    public int? EspaceId { get; set; }
    public Espace? Espace { get; set; }

    public int? ServiceHotelId { get; set; }
    public ServiceHotel? ServiceHotel { get; set; }

    public ICollection<Consommation> Consommations { get; set; } = new List<Consommation>();
    public Facture? Facture { get; set; }
}
