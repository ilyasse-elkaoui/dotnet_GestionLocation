using System.ComponentModel.DataAnnotations;

namespace GestionLocation.ViewModels;

public class LoginViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string MotDePasse { get; set; } = string.Empty;

    public bool SeSouvenirDeMoi { get; set; }

    public string? ReturnUrl { get; set; }
}
