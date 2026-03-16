// Chemin : Models/Vente.cs

using System;
using System.Collections.Generic; // NÉCESSAIRE POUR List<T>
using System.ComponentModel.DataAnnotations;

namespace GestionPharmacie.Models
{
    public class Vente
    {
        [Key]
        public int Id { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateVente { get; set; }

        public decimal MontantTotal { get; set; }

        public string NomVendeur { get; set; } = string.Empty; // Initialisation pour éviter CS8618

        // --- NOUVEAU : Propriété de navigation ---
        // Ceci établit la relation One-to-Many dans EF Core
        public List<DetailVente> DetailsVente { get; set; } = new List<DetailVente>();
    }
}