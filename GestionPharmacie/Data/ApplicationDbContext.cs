// Chemin : Data/ApplicationDbContext.cs

using GestionPharmacie.Models;
using Microsoft.EntityFrameworkCore;
// Le using pour StatistiquesViewModel n'est pas nécessaire ici si elles sont dans GestionPharmacie.Models

namespace GestionPharmacie.Data
{
    // ... (Votre ApplicationDbContext Class)
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        // ... (Vos DbSets) ...
        public DbSet<Medicament> Medicaments { get; set; }
        public DbSet<Fournisseur> Fournisseurs { get; set; }
        public DbSet<Vente> Ventes { get; set; }
        public DbSet<DetailVente> DetailsVente { get; set; }

        public DbSet<Reception> Receptions { get; set; }
        public DbSet<DetailReception> DetailsReception { get; set; }

    }
}