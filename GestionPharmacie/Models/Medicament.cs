// Chemin : Models/Medicament.cs

using System;

namespace GestionPharmacie.Models
{
    public class Medicament
    {
        public int Id { get; set; }

        // Initialisation des chaînes
        public string NomCommercial { get; set; } = string.Empty;
        public string Dci { get; set; } = string.Empty;

        public int QuantiteStock { get; set; }
        public decimal PrixVente { get; set; }
        public DateTime DatePeremption { get; set; }
    }
}