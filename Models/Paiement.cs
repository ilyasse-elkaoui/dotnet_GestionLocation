
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionLocation.Models
{
    public class Paiement
    {
        public int Id { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Montant { get; set; }

        public DateTime DatePaiement { get; set; }

        [Required]
        public string MethodePaiement { get; set; } = "Espèces";

        public DateTime MoisConcerne { get; set; }

        [Required]
        public string Statut { get; set; } = "Payé";

        // Foreign key
        public int ContratLocationId { get; set; }

        // Navigation property
        public ContratLocation ContratLocation { get; set; } = null!;
    }
}
