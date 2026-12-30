
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionLocation.Models
{
    public class BienImmobilier
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Titre { get; set; } = string.Empty;

        [Required]
        public string Adresse { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Ville { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        public decimal Surface { get; set; }

        public int NombreChambres { get; set; }

        public string? Description { get; set; }

        public bool Disponible { get; set; } = true;

        // Foreign keys
        public int UtilisateurId { get; set; }
        public int TypeBienId { get; set; }

        // Navigation properties
        public Utilisateur Utilisateur { get; set; } = null!;
        public TypeBien TypeBien { get; set; } = null!;

        public ICollection<PhotoBien> Photos { get; set; }
            = new List<PhotoBien>();

        public ICollection<Annonce> Annonces { get; set; }
            = new List<Annonce>();
    }
}
