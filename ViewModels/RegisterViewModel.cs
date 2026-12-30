using System.ComponentModel.DataAnnotations;

namespace GestionLocation.ViewModels;

public class RegisterViewModel
{
    [Required, StringLength(50)]
    public string Nom { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Prenom { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Phone]
    public string? Telephone { get; set; }

    [Required, DataType(DataType.Password), MinLength(8)]
    public string MotDePasse { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), Compare(nameof(MotDePasse), ErrorMessage = "Les mots de passe ne correspondent pas.")]
    public string ConfirmationMotDePasse { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = "Locataire";
}
