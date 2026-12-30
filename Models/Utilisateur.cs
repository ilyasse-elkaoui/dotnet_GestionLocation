
using System.ComponentModel.DataAnnotations;

namespace GestionLocation.Models
{
    public class Utilisateur
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Prenom { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Phone]
        public string? Telephone { get; set; }

        [Required]
        public string MotDePasseHash { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "Locataire";

        // Navigation properties
        public ICollection<BienImmobilier> BiensImmobiliers { get; set; }
            = new List<BienImmobilier>();

        public ICollection<DemandeLocation> DemandesLocation { get; set; }
            = new List<DemandeLocation>();
    }
}
