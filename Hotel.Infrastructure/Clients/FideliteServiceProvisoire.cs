using Hotel.Application.Interfaces;

namespace Hotel.Infrastructure.Clients;

/// <summary>PROVISOIRE (membre 3) : aucun point, aucune remise.</summary>
public class FideliteServiceProvisoire : IFideliteService
{
    public Task AjouterPointsAsync(int clientId, decimal montantPaye) => Task.CompletedTask;

    public Task<decimal> ObtenirRemiseAsync(int clientId) => Task.FromResult(0m);
}
