using System;
using System.Collections.Generic;

namespace GestionPharmacie.Models.ViewModels
{
    public class DashboardViewModel
    {
        // Statistiques générales
        public decimal ChiffreAffairesTotal { get; set; }
        public decimal ChiffreAffairesMoisActuel { get; set; }
        public int NombreTotalVentes { get; set; }
        public int NombreVentesMoisActuel { get; set; }
        public int NombreMedicaments { get; set; }
        public int NombreFournisseurs { get; set; }

        // Alertes stock
        public int MedicamentsStockFaible { get; set; }
        public int MedicamentsPerimes { get; set; }
        public int MedicamentsProchesPeremption { get; set; }
        public List<MedicamentAlerte> ListeMedicamentsAlertes { get; set; } = new List<MedicamentAlerte>();

        // Top produits
        public List<TopMedicamentDto> TopMedicamentsVendus { get; set; } = new List<TopMedicamentDto>();

        // Ventes par mois (pour graphique)
        public List<VenteParMoisDto> VentesParMois { get; set; } = new List<VenteParMoisDto>();

        // Valeur totale du stock
        public decimal ValeurTotaleStock { get; set; }
    }

    // DTO pour les médicaments avec alertes
    public class MedicamentAlerte
    {
        public int Id { get; set; }
        public string NomCommercial { get; set; } = string.Empty;
        public int QuantiteStock { get; set; }
        public DateTime DatePeremption { get; set; }
        public string TypeAlerte { get; set; } = string.Empty; // "Stock Faible", "Périmé", "Proche péremption"
    }

    // DTO pour les top médicaments vendus
    public class TopMedicamentDto
    {
        public string NomMedicament { get; set; } = string.Empty;
        public int QuantiteTotaleVendue { get; set; }
        public decimal ChiffreAffaires { get; set; }
    }

    // DTO pour les ventes par mois
    public class VenteParMoisDto
    {
        public string Mois { get; set; } = string.Empty;
        public decimal MontantTotal { get; set; }
        public int NombreVentes { get; set; }
    }
}