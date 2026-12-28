using Hotel.Application.Facturation;
using Hotel.Application.Interfaces;
using Hotel.Domain.Enums;
using Hotel.Infrastructure.Data;
using Hotel.Infrastructure.Identity;
using Hotel.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Web.Controllers;

[Authorize(Roles = Roles.Admin + "," + Roles.Receptionniste)]
public class FactureController(
    HotelDbContext db,
    IFacturationService facturation,
    IPaiementService paiements) : Controller
{
    public async Task<IActionResult> Index()
    {
        var sejours = await db.Reservations.AsNoTracking()
            .Include(r => r.Client).Include(r => r.Espace).Include(r => r.ServiceHotel)
            .Where(r => r.Facture == null
                && (r.Statut == StatutReservation.EnCours
                    || (r.ServiceHotelId != null && r.Statut == StatutReservation.Confirmee)))
            .OrderBy(r => r.DateFin)
            .ToListAsync();

        var factures = await db.Factures.AsNoTracking()
            .Include(f => f.Reservation!).ThenInclude(r => r.Client)
            .OrderByDescending(f => f.Date)
            .ToListAsync();

        return View(new FactureIndexViewModel
        {
            Sejours = sejours.Select(r => new SejourAFacturer(
                r.Id, $"{r.Client!.Prenom} {r.Client.Nom}",
                r.Espace?.Libelle ?? r.ServiceHotel?.Nom ?? "-", r.DateDebut, r.DateFin)).ToList(),
            Factures = factures.Select(f => new FactureResume(
                f.Id, f.Date, $"{f.Reservation!.Client!.Prenom} {f.Reservation.Client.Nom}", f.Total, f.Statut)).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Generer(int reservationId)
    {
        try
        {
            var facture = await facturation.GenererAsync(reservationId);
            return RedirectToAction(nameof(Details), new { id = facture.Id });
        }
        catch (InvalidOperationException ex)
        {
            TempData["Erreur"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    public async Task<IActionResult> Details(int id)
    {
        var facture = await db.Factures.AsNoTracking()
            .Include(f => f.Paiements)
            .Include(f => f.Reservation!).ThenInclude(r => r.Client)
            .Include(f => f.Reservation!).ThenInclude(r => r.Espace)
            .Include(f => f.Reservation!).ThenInclude(r => r.ServiceHotel)
            .Include(f => f.Reservation!).ThenInclude(r => r.Consommations).ThenInclude(c => c.ServiceHotel)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (facture is null)
            return NotFound();

        var reservation = facture.Reservation!;
        return View(new FactureDetailsViewModel
        {
            Id = facture.Id,
            Date = facture.Date,
            Statut = facture.Statut,
            Client = $"{reservation.Client!.Prenom} {reservation.Client.Nom}",
            Email = reservation.Client.Email,
            DateDebut = reservation.DateDebut,
            DateFin = reservation.DateFin,
            Lignes = CalculFacture.Lignes(reservation),
            Paiements = facture.Paiements.OrderBy(p => p.Date)
                .Select(p => new PaiementLigne(p.Date, p.Mode, p.Montant)).ToList(),
            Remise = facture.Remise,
            Total = facture.Total
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Payer(PaiementViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Erreur"] = "Montant ou mode de paiement invalide.";
        }
        else
        {
            try
            {
                await paiements.EncaisserAsync(model.FactureId, model.Montant, model.Mode);
                TempData["Succes"] = "Paiement enregistré.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Erreur"] = ex.Message;
            }
        }

        return RedirectToAction(nameof(Details), new { id = model.FactureId });
    }
}
