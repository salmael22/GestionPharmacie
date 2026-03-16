// Chemin : Models/Fournisseur.cs

using System;
using System.Collections.Generic; // NÉCESSAIRE pour ICollection

namespace GestionPharmacie.Models
{
    public class Fournisseur
    {
        public int Id { get; set; }

        public string Nom { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Adresse { get; set; } = string.Empty;

        // 🔑 AJOUT : Relation Un-à-Plusieurs (Un Fournisseur fait Plusieurs Achats)
      
    }
}