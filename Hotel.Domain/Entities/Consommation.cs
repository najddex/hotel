namespace Hotel.Domain.Entities;

public class Consommation
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public int Quantite { get; set; }

    /// <summary>Prix figé au moment de la consommation.</summary>
    public decimal PrixUnitaire { get; set; }

    public int ReservationId { get; set; }
    public Reservation? Reservation { get; set; }

    public int ServiceHotelId { get; set; }
    public ServiceHotel? ServiceHotel { get; set; }
}
