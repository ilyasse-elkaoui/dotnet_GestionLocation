
using System.ComponentModel.DataAnnotations;

namespace GestionLocation.Models
{
    public class DemandeLocation
    {
        public int Id { get; set; }

        public DateTime DateDemande { get; set; }
            = DateTime.Now;

        [Required]
        public string Statut { get; set; } = "En attente";

        public string? Message { get; set; }

        // Foreign keys
        public int UtilisateurId { get; set; }
        public int AnnonceId { get; set; }

        // Navigation properties
        public Utilisateur Utilisateur { get; set; } = null!;
        public Annonce Annonce { get; set; } = null!;

        public ICollection<Visite> Visites { get; set; }
            = new List<Visite>();

        public ContratLocation? ContratLocation { get; set; }
    }
}
