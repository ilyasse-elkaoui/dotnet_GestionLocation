
using System.ComponentModel.DataAnnotations;

namespace GestionLocation.Models
{
    public class Visite
    {
        public int Id { get; set; }

        public DateTime DateVisite { get; set; }

        [Required]
        public string Statut { get; set; } = "Planifiée";

        public string? Commentaire { get; set; }

        // Foreign key
        public int DemandeLocationId { get; set; }

        // Navigation property
        public DemandeLocation DemandeLocation { get; set; } = null!;
    }
}
