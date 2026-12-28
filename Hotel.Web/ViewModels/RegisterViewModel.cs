using System.ComponentModel.DataAnnotations;

namespace Hotel.Web.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Le nom est obligatoire."), StringLength(60)]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prénom est obligatoire."), StringLength(60)]
    [Display(Name = "Prénom")]
    public string Prenom { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'email est obligatoire.")]
    [EmailAddress(ErrorMessage = "Email invalide."), StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Numéro invalide."), StringLength(20)]
    [Display(Name = "Téléphone")]
    public string? Telephone { get; set; }

    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "8 caractères minimum.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mot de passe")]
    public string MotDePasse { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Compare(nameof(MotDePasse), ErrorMessage = "Les mots de passe ne correspondent pas.")]
    [Display(Name = "Confirmation")]
    public string Confirmation { get; set; } = string.Empty;
}
