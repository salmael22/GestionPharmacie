// Chemin : Models/StatistiquesViewModel.cs

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema; // NÉCESSAIRE pour [NotMapped]

namespace GestionPharmacie.Models
{
    // [NotMapped] est CRUCIAL : EF Core doit ignorer cette classe
    [NotMapped]
    public class StatistiquesViewModel
    {
        // Chiffres Clés
        public int TotalMedicamentsEnStock { get; set; }
        public int TotalFournisseurs { get; set; }
        public decimal MontantTotalVentes { get; set; }
        public int NombreTotalTransactions { get; set; }

        // Rapports (Initialisation pour éviter l'avertissement CS8618)
        public List<MedicamentVenduStat> TopMedicamentsVendus { get; set; } = new List<MedicamentVenduStat>();
    }

    // [NotMapped] est CRUCIAL : EF Core doit ignorer cette classe de rapport
    [NotMapped]
    public class MedicamentVenduStat
    {
        // Initialisation pour éviter l'avertissement CS8618
        public string NomMedicament { get; set; } = string.Empty;
        public int QuantiteTotaleVendue { get; set; }
    }
}
namespace GestionPharmacie.Models
{
    
}
