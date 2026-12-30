
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionLocation.Models
{
    public class ContratLocation
    {
        public int Id { get; set; }

        public DateTime DateDebut { get; set; }

        public DateTime? DateFin { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal LoyerMensuel { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Caution { get; set; }

        [Required]
        public string Statut { get; set; } = "Actif";

        // Foreign key
        public int DemandeLocationId { get; set; }

        // Navigation properties
        public DemandeLocation DemandeLocation { get; set; } = null!;

        public ICollection<Paiement> Paiements { get; set; }
            = new List<Paiement>();
    }
}
