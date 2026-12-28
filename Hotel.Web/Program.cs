using Hotel.Infrastructure.Chambres;
using Hotel.Infrastructure.Clients;
using Hotel.Infrastructure.Data;
using Hotel.Infrastructure.Facturation;
using Hotel.Infrastructure.Identity;
using Hotel.Infrastructure.Reservations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connexion = builder.Configuration.GetConnectionString("HotelDb")
    ?? throw new InvalidOperationException("Chaîne de connexion 'HotelDb' manquante.");

builder.Services.AddDbContext<HotelDbContext>(options => options.UseSqlServer(connexion));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
        options.Lockout.MaxFailedAccessAttempts = 5;
    })
    .AddEntityFrameworkStores<HotelDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

builder.Services
    .AddChambres()
    .AddClients()
    .AddReservations()
    .AddFacturation();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<HotelDbContext>().Database.MigrateAsync();
    await SeedData.InitialiserAsync(scope.ServiceProvider, app.Configuration["Seed:MotDePasse"]);
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRequestLocalization(new RequestLocalizationOptions()
    .SetDefaultCulture("fr-FR")
    .AddSupportedCultures("fr-FR")
    .AddSupportedUICultures("fr-FR"));
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
