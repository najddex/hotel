using Microsoft.AspNetCore.Identity;

namespace Hotel.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    /// <summary>Renseigné seulement pour les comptes de rôle Client.</summary>
    public int? ClientId { get; set; }
}
