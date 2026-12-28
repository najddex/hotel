using Hotel.Domain.Entities;
using Hotel.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure.Data;

public class HotelDbContext(DbContextOptions<HotelDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Espace> Espaces => Set<Espace>();
    public DbSet<Chambre> Chambres => Set<Chambre>();
    public DbSet<SalleReunion> SallesReunion => Set<SalleReunion>();
    public DbSet<ServiceHotel> ServicesHotel => Set<ServiceHotel>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<Consommation> Consommations => Set<Consommation>();
    public DbSet<Facture> Factures => Set<Facture>();
    public DbSet<Paiement> Paiements => Set<Paiement>();
    public DbSet<Maintenance> Maintenances => Set<Maintenance>();
    public DbSet<Offre> Offres => Set<Offre>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Client>(e =>
        {
            e.Property(c => c.Nom).HasMaxLength(60).IsRequired();
            e.Property(c => c.Prenom).HasMaxLength(60).IsRequired();
            e.Property(c => c.Email).HasMaxLength(256).IsRequired();
            e.Property(c => c.Telephone).HasMaxLength(20);
            e.Property(c => c.Preferences).HasMaxLength(500);
            e.HasIndex(c => c.Email).IsUnique();
        });

        builder.Entity<ApplicationUser>()
            .HasOne<Client>()
            .WithOne()
            .HasForeignKey<ApplicationUser>(u => u.ClientId)
            .OnDelete(DeleteBehavior.SetNull);

        // Héritage TPH : une seule table, la colonne "Type" distingue chambres et salles.
        builder.Entity<Espace>(e =>
        {
            e.HasDiscriminator<string>("TypeEspace")
                .HasValue<Chambre>("Chambre")
                .HasValue<SalleReunion>("SalleReunion");
            e.Property<string>("TypeEspace").HasColumnName("Type").HasMaxLength(20);
            e.Property(x => x.Libelle).HasMaxLength(100).IsRequired();
            e.Property(x => x.Tarif).HasPrecision(10, 2);
        });

        builder.Entity<Chambre>(e =>
        {
            e.Property(c => c.Numero).HasMaxLength(10);
            e.Property(c => c.Type).HasColumnName("TypeChambre");
            e.HasIndex(c => c.Numero).IsUnique();
        });

        builder.Entity<SalleReunion>().Property(s => s.Equipements).HasMaxLength(500);

        builder.Entity<ServiceHotel>(e =>
        {
            e.Property(s => s.Nom).HasMaxLength(100).IsRequired();
            e.Property(s => s.Prix).HasPrecision(10, 2);
        });

        builder.Entity<Reservation>(e =>
        {
            e.HasOne(r => r.Client).WithMany(c => c.Reservations)
                .HasForeignKey(r => r.ClientId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(r => r.Espace).WithMany(x => x.Reservations)
                .HasForeignKey(r => r.EspaceId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(r => r.ServiceHotel).WithMany()
                .HasForeignKey(r => r.ServiceHotelId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(r => new { r.EspaceId, r.DateDebut, r.DateFin });
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Reservation_Dates", "[DateFin] > [DateDebut]");
                t.HasCheckConstraint("CK_Reservation_NbPersonnes", "[NbPersonnes] > 0");
                t.HasCheckConstraint("CK_Reservation_Cible",
                    "([EspaceId] IS NULL AND [ServiceHotelId] IS NOT NULL) OR ([EspaceId] IS NOT NULL AND [ServiceHotelId] IS NULL)");
            });
        });

        builder.Entity<Consommation>(e =>
        {
            e.Property(c => c.PrixUnitaire).HasPrecision(10, 2);
            e.HasOne(c => c.Reservation).WithMany(r => r.Consommations)
                .HasForeignKey(c => c.ReservationId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(c => c.ServiceHotel).WithMany()
                .HasForeignKey(c => c.ServiceHotelId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Facture>(e =>
        {
            e.Property(f => f.Total).HasPrecision(10, 2);
            e.Property(f => f.Remise).HasPrecision(10, 2);
            e.HasOne(f => f.Reservation).WithOne(r => r.Facture)
                .HasForeignKey<Facture>(f => f.ReservationId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Paiement>(e =>
        {
            e.Property(p => p.Montant).HasPrecision(10, 2);
            e.HasOne(p => p.Facture).WithMany(f => f.Paiements)
                .HasForeignKey(p => p.FactureId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Maintenance>(e =>
        {
            e.Property(m => m.Description).HasMaxLength(500).IsRequired();
            e.HasOne(m => m.Espace).WithMany(x => x.Maintenances)
                .HasForeignKey(m => m.EspaceId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Offre>(e =>
        {
            e.Property(o => o.Titre).HasMaxLength(100).IsRequired();
            e.Property(o => o.Remise).HasPrecision(4, 2);
        });
    }
}
