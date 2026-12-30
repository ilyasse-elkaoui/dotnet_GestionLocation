
using System.ComponentModel.DataAnnotations;

namespace GestionLocation.Models
{
    public class PhotoBien
    {
        public int Id { get; set; }

        [Required]
        public string Url { get; set; } = string.Empty;

        public string? Description { get; set; }

        // Foreign key
        public int BienImmobilierId { get; set; }

        // Navigation property
        public BienImmobilier BienImmobilier { get; set; } = null!;
    }
}
