using Hotel.Domain.Entities;
using Hotel.Infrastructure.Data;
using Hotel.Infrastructure.Identity;
using Hotel.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Web.Controllers;

public class AccountController(
    UserManager<ApplicationUser> users,
    SignInManager<ApplicationUser> signIn,
    HotelDbContext db) : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
        => View(new LoginViewModel { ReturnUrl = returnUrl });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await signIn.PasswordSignInAsync(
            model.Email, model.MotDePasse, model.SeSouvenir, lockoutOnFailure: true);

        if (result.Succeeded)
        {
            // Url.IsLocalUrl évite une redirection vers un site externe.
            return Url.IsLocalUrl(model.ReturnUrl)
                ? LocalRedirect(model.ReturnUrl)
                : RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(string.Empty, result.IsLockedOut
            ? "Compte bloqué temporairement. Réessayez dans quelques minutes."
            : "Email ou mot de passe incorrect.");
        return View(model);
    }

    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        // On ne rattache jamais un compte à une fiche existante : sinon n'importe qui
        // connaissant l'email d'un client lirait son historique.
        if (await db.Clients.AnyAsync(c => c.Email == model.Email)
            || await users.FindByEmailAsync(model.Email) is not null)
        {
            ModelState.AddModelError(string.Empty, "Cet email est déjà connu. Contactez la réception.");
            return View(model);
        }

        await using var transaction = await db.Database.BeginTransactionAsync();

        var client = new Client
        {
            Nom = model.Nom, Prenom = model.Prenom,
            Email = model.Email, Telephone = model.Telephone
        };
        db.Clients.Add(client);
        await db.SaveChangesAsync();

        var user = new ApplicationUser { UserName = model.Email, Email = model.Email, ClientId = client.Id };
        var result = await users.CreateAsync(user, model.MotDePasse);
        if (result.Succeeded)
            result = await users.AddToRoleAsync(user, Roles.Client);

        if (!result.Succeeded)
        {
            // La transaction non validée est annulée : pas de fiche client orpheline.
            foreach (var erreur in result.Errors)
                ModelState.AddModelError(string.Empty, erreur.Description);
            return View(model);
        }

        await transaction.CommitAsync();
        await signIn.SignInAsync(user, isPersistent: false);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();
}
