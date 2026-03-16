using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GestionPharmacie.Models.ViewModels
{
    public class CreerVenteViewModel
    {
        [Required(ErrorMessage = "La date est obligatoire")]
        [DataType(DataType.Date)]
        [Display(Name = "Date de vente")]
        public DateTime DateVente { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Le nom du vendeur est obligatoire")]
        [Display(Name = "Nom du vendeur")]
        public string NomVendeur { get; set; } = string.Empty;
    }
}