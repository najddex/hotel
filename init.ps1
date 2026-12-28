# A lancer UNE SEULE FOIS par le membre 1, depuis la racine de la solution.
$ErrorActionPreference = "Stop"
function Run { param([scriptblock]$c) & $c; if ($LASTEXITCODE -ne 0) { throw "Echec : $c" } }

if (-not (Test-Path ".config/dotnet-tools.json") -and -not (Test-Path "dotnet-tools.json")) {
    Run { dotnet new tool-manifest }
    Run { dotnet tool install dotnet-ef --version "10.0.*" }
}
Run { dotnet restore }

$mdp = Read-Host "Mot de passe des comptes de test (8+, majuscule, minuscule, chiffre, symbole)"
Run { dotnet user-secrets set "Seed:MotDePasse" "$mdp" --project Hotel.Web }

Run { dotnet build }
Run { dotnet ef migrations add InitialCreate --project Hotel.Infrastructure --startup-project Hotel.Web --output-dir Data/Migrations }
Run { dotnet ef database update --project Hotel.Infrastructure --startup-project Hotel.Web }
Run { dotnet test }
Write-Host "Socle pret. Lancer : dotnet run --project Hotel.Web --launch-profile https" -ForegroundColor Green
