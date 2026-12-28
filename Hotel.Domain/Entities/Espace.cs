using Hotel.Domain.Enums;

namespace Hotel.Domain.Entities;

public abstract class Espace
{
    public int Id { get; set; }
    public string Libelle { get; set; } = string.Empty;
    public int Capacite { get; set; }

    /// <summary>Prix en DH : par nuit (chambre) ou par jour (salle).</summary>
    public decimal Tarif { get; set; }

    /// <summary>État actuel. La disponibilité future se calcule avec les réservations et maintenances.</summary>
    public EtatEspace Etat { get; set; } = EtatEspace.Libre;

    /// <summary>false = désactivé (RF5) : plus réservable, mais l'historique est conservé.</summary>
    public bool Actif { get; set; } = true;

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    public ICollection<Maintenance> Maintenances { get; set; } = new List<Maintenance>();
}
