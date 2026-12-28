using System.Diagnostics;
using Hotel.Infrastructure.Data;
using Hotel.Web.Models;
using Hotel.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Web.Controllers;

public class HomeController(HotelDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var chambres = await db.Chambres.AsNoTracking().Where(c => c.Actif).ToListAsync();

        return View(new AccueilViewModel
        {
            Chambres = chambres
                .GroupBy(c => c.Type)
                .OrderBy(g => g.Key)
                .Select(g => new OffreChambre(g.Key, g.Max(c => c.Capacite), g.Min(c => c.Tarif)))
                .ToList(),
            Services = await db.ServicesHotel.AsNoTracking().OrderBy(s => s.Categorie).ToListAsync()
        });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [IgnoreAntiforgeryToken]
    public IActionResult Error()
        => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
