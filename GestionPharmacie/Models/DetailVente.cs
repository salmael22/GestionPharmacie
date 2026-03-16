// Chemin : Models/DetailVente.cs

namespace GestionPharmacie.Models
{
    public class DetailVente
    {
        public int Id { get; set; }

        // Clé étrangère vers la Vente parente
        public int VenteId { get; set; }

        // Clé étrangère vers le Médicament vendu
        public int MedicamentId { get; set; }

        // Quantité vendue de ce médicament
        public int QuantiteVendue { get; set; }

        // Prix unitaire ENREGISTRÉ AU MOMENT DE LA VENTE
        public decimal PrixUnitaire { get; set; }

        // Navigation Properties (Marquées comme nullables)
        public Vente? Vente { get; set; }
        public Medicament? Medicament { get; set; }
    }
}