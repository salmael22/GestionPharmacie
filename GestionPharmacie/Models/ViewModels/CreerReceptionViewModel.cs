using System;
using System.ComponentModel.DataAnnotations;

namespace GestionPharmacie.Models.ViewModels
{
    public class CreerReceptionViewModel
    {
        [Required(ErrorMessage = "La date est obligatoire")]
        [DataType(DataType.Date)]
        [Display(Name = "Date de réception")]
        public DateTime DateReception { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Le fournisseur est obligatoire")]
        [Display(Name = "Fournisseur")]
        public int FournisseurId { get; set; }

        [Display(Name = "Numéro de facture")]
        [StringLength(100)]
        public string? NumeroFacture { get; set; }
    }
}