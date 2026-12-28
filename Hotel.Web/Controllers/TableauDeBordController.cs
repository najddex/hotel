using Hotel.Domain.Enums;
using Hotel.Infrastructure.Data;
using Hotel.Infrastructure.Identity;
using Hotel.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Web.Controllers;

[Authorize(Roles = Roles.Admin + "," + Roles.Receptionniste)]
public class TableauDeBordController(HotelDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var jour = DateTime.Today;
        var demain = jour.AddDays(1);
        var debutMois = new DateTime(jour.Year, jour.Month, 1);
        var debutSemaine = jour.AddDays(-6);
        var depuis = debutMois < debutSemaine ? debutMois : debutSemaine;

        var etats = await db.Chambres.AsNoTracking().Where(c => c.Actif).Select(c => c.Etat).ToListAsync();

        var arrivees = await db.Reservations.AsNoTracking()
            .Include(r => r.Client).Include(r => r.Espace)
            .Where(r => r.EspaceId != null && r.DateDebut >= jour && r.DateDebut < demain
                && (r.Statut == StatutReservation.Confirmee || r.Statut == StatutReservation.EnCours))
            .ToListAsync();

        var departs = await db.Reservations.AsNoTracking()
            .Include(r => r.Client).Include(r => r.Espace)
            .Where(r => r.EspaceId != null && r.DateFin >= jour && r.DateFin < demain
                && (r.Statut == StatutReservation.EnCours || r.Statut == StatutReservation.Terminee))
            .ToListAsync();

        var paiements = await db.Paiements.AsNoTracking()
            .Where(p => p.Date >= depuis && p.Date < demain)
            .ToListAsync();

        return View(new TableauDeBordViewModel
        {
            TotalChambres = etats.Count,
            ChambresOccupees = etats.Count(e => e == EtatEspace.Occupe),
            Etats = Enum.GetValues<EtatEspace>().ToDictionary(e => e, e => etats.Count(x => x == e)),
            Arrivees = arrivees.Select(r => new MouvementViewModel($"{r.Client!.Prenom} {r.Client.Nom}", r.Espace!.Libelle, r.Statut)).ToList(),
            Departs = departs.Select(r => new MouvementViewModel($"{r.Client!.Prenom} {r.Client.Nom}", r.Espace!.Libelle, r.Statut)).ToList(),
            SeptJours = Enumerable.Range(0, 7)
                .Select(i => debutSemaine.AddDays(i))
                .Select(d => new RevenuJour(d, paiements.Where(p => p.Date.Date == d).Sum(p => p.Montant)))
                .ToList(),
            RevenusMois = paiements.Where(p => p.Date >= debutMois).Sum(p => p.Montant)
        });
    }
}
