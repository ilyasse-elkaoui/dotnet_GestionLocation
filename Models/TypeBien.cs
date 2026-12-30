
using System.ComponentModel.DataAnnotations;

namespace GestionLocation.Models
{
    public class TypeBien
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Libelle { get; set; } = string.Empty;

        public ICollection<BienImmobilier> BiensImmobiliers { get; set; }
            = new List<BienImmobilier>();
    }
}
