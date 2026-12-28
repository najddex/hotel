using Hotel.Domain.Entities;
using Hotel.Domain.Enums;

namespace Hotel.Web.ViewModels;

public record OffreChambre(TypeChambre Type, int CapaciteMax, decimal PrixMin);

public class AccueilViewModel
{
    public List<OffreChambre> Chambres { get; set; } = [];
    public List<ServiceHotel> Services { get; set; } = [];
}
