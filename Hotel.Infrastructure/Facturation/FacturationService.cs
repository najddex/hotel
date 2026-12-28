using System.Data;
using Hotel.Application.Facturation;
using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Hotel.Domain.Enums;
using Hotel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure.Facturation;

public class FacturationService(
    HotelDbContext db,
    IReservationService reservations,
    IFideliteService fidelite,
    IDisponibiliteService disponibilites) : IFacturationService, IPaiementService
{
    public async Task<Facture> GenererAsync(int reservationId)
    {
        var reservation = await reservations.ObtenirAsync(reservationId)
            ?? throw new InvalidOperationException("Réservation introuvable.");

        var facture = await db.Factures
            .Include(f => f.Paiements)
            .FirstOrDefaultAsync(f => f.ReservationId == reservationId);

        // Une facture déjà (partiellement) payée ne change plus.
        if (facture is not null && (facture.Statut == StatutFacture.Payee || facture.Paiements.Count > 0))
            return facture;

        // Un séjour doit être en cours ; un service seul peut être payé dès sa confirmation.
        var facturable = reservation.Statut == StatutReservation.EnCours
            || (reservation.ServiceHotelId is not null && reservation.Statut == StatutReservation.Confirmee);
        if (!facturable)
            throw new InvalidOperationException("Cette réservation n'est pas facturable (arrivée non enregistrée ?).");

        if (reservation.ServiceHotelId is int serviceId && reservation.ServiceHotel is null)
            reservation.ServiceHotel = await db.ServicesHotel.FindAsync(serviceId);

        var montants = CalculFacture.Calculer(
            CalculFacture.Lignes(reservation),
            await fidelite.ObtenirRemiseAsync(reservation.ClientId));

        if (facture is null)
        {
            facture = new Facture { ReservationId = reservationId };
            db.Factures.Add(facture);
        }

        facture.Date = DateTime.Now;
        facture.Remise = montants.Remise;
        facture.Total = montants.Total;
        await db.SaveChangesAsync();
        return facture;
    }

    public async Task EncaisserAsync(int factureId, decimal montant, ModePaiement mode)
    {
        // Sérialisable : deux encaissements simultanés ne peuvent pas dépasser le total.
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        var facture = await db.Factures
            .Include(f => f.Paiements)
            .Include(f => f.Reservation!).ThenInclude(r => r.Espace)
            .FirstOrDefaultAsync(f => f.Id == factureId)
            ?? throw new InvalidOperationException("Facture introuvable.");

        if (facture.Statut == StatutFacture.Payee)
            throw new InvalidOperationException("Cette facture est déjà payée.");

        var reste = facture.Total - facture.Paiements.Sum(p => p.Montant);
        if (montant <= 0 || montant > reste)
            throw new InvalidOperationException($"Le montant doit être compris entre 0,01 et {reste:N2} DH.");

        db.Paiements.Add(new Paiement { FactureId = factureId, Date = DateTime.Now, Montant = montant, Mode = mode });

        var soldee = montant == reste;
        if (soldee)
            facture.Statut = StatutFacture.Payee;
        await db.SaveChangesAsync();

        if (soldee)
        {
            var reservation = facture.Reservation!;
            await fidelite.AjouterPointsAsync(reservation.ClientId, facture.Total);
            await reservations.TerminerAsync(reservation.Id);
            if (reservation.Espace is Chambre)
                await disponibilites.ChangerEtatAsync(reservation.Espace.Id, EtatEspace.ANettoyer);
        }

        await transaction.CommitAsync();
    }
}
