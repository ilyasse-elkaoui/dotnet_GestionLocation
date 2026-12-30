
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionLocation.Models
{
    public class Annonce
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Titre { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PrixMensuel { get; set; }

        public DateTime DatePublication { get; set; }
            = DateTime.Now;

        [Required]
        public string Statut { get; set; } = "Active";

        // Foreign key
        public int BienImmobilierId { get; set; }

        // Navigation properties
        public BienImmobilier BienImmobilier { get; set; } = null!;

        public ICollection<DemandeLocation> DemandesLocation { get; set; }
            = new List<DemandeLocation>();
    }
}
