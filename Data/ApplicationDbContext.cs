
using Microsoft.EntityFrameworkCore;
using GestionLocation.Models;

namespace GestionLocation.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Utilisateur> Utilisateurs { get; set; }
        public DbSet<TypeBien> TypesBiens { get; set; }
        public DbSet<BienImmobilier> BiensImmobiliers { get; set; }
        public DbSet<Annonce> Annonces { get; set; }
        public DbSet<PhotoBien> PhotosBiens { get; set; }
        public DbSet<DemandeLocation> DemandesLocation { get; set; }
        public DbSet<Visite> Visites { get; set; }
        public DbSet<ContratLocation> ContratsLocation { get; set; }
        public DbSet<Paiement> Paiements { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Utilisateur>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // User owns properties
            modelBuilder.Entity<BienImmobilier>()
                .HasOne(b => b.Utilisateur)
                .WithMany(u => u.BiensImmobiliers)
                .HasForeignKey(b => b.UtilisateurId)
                .OnDelete(DeleteBehavior.Restrict);

            // User submits rental requests
            modelBuilder.Entity<DemandeLocation>()
                .HasOne(d => d.Utilisateur)
                .WithMany(u => u.DemandesLocation)
                .HasForeignKey(d => d.UtilisateurId)
                .OnDelete(DeleteBehavior.Restrict);

            // One rental request can have one contract
            modelBuilder.Entity<ContratLocation>()
                .HasOne(c => c.DemandeLocation)
                .WithOne(d => d.ContratLocation)
                .HasForeignKey<ContratLocation>(
                    c => c.DemandeLocationId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
