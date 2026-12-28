using Hotel.Domain.Enums;

namespace Hotel.Application.Interfaces;

public interface IPaiementService
{
    /// <summary>Enregistre un paiement. Quand la facture est soldée, le séjour est clôturé.</summary>
    Task EncaisserAsync(int factureId, decimal montant, ModePaiement mode);
}
