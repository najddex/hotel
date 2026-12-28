# Gestion d'un hôtel

.NET 10, ASP.NET Core MVC, EF Core, SQL Server LocalDB, Identity, Bootstrap, xUnit.

## Membre 1, une seule fois

    powershell -ExecutionPolicy Bypass -File .\init.ps1
    git init -b main
    git add .
    git commit -m "socle: solution, entités, identity"
    git checkout -b develop
    git remote add origin <URL_DU_DEPOT>
    git push -u origin main develop

## Membres 2, 3 et 4, après le clone

    git checkout develop
    git checkout -b feature/mon-module
    dotnet tool restore
    dotnet user-secrets set "Seed:MotDePasse" "<mot de passe>" --project Hotel.Web
    dotnet run --project Hotel.Web --launch-profile https

La base est créée et remplie au premier lancement (environnement Development).

## Comptes de test

| Email | Rôle |
|---|---|
| admin@hotel.local | Admin |
| reception@hotel.local | Receptionniste |
| service@hotel.local | PersonnelService |
| maintenance@hotel.local | Maintenance |
| amina@example.com | Client |

Mot de passe : celui que chacun met dans ses user-secrets. Il n'est jamais dans le dépôt.

## Conventions à connaître

- `Espace.Etat` = état actuel. La disponibilité d'une période se calcule avec les réservations et les maintenances, pas avec `Etat`.
- `Espace.Actif = false` désactive une chambre ou une salle sans supprimer l'historique.
- Les services pris pendant un séjour sont des `Consommation` de la réservation de la chambre : une seule facture.
- `Facture.Remise` est un montant en DH ; `Offre.Remise` est un taux (0.10 = 10 %).
- Rôles : `[Authorize(Roles = Roles.Admin)]`, ou `Roles.Admin + "," + Roles.Receptionniste`.
- Client connecté : injecter `UserManager<ApplicationUser>`, puis `(await users.GetUserAsync(User))?.ClientId`.
- Tests : `using var test = new TestDb(); using var db = test.CreerContexte();`
- Chaque module remplace son service `...Provisoire` dans son `DependencyInjection.cs`.
