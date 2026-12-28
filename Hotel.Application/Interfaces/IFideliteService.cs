namespace Hotel.Application.Interfaces;

public interface IFideliteService
{
    Task AjouterPointsAsync(int clientId, decimal montantPaye);

    /// <summary>Retourne 0, 0.05 ou 0.10.</summary>
    Task<decimal> ObtenirRemiseAsync(int clientId);
}
