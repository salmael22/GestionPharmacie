using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GestionPharmacie.Models
{
    public class Reception
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Date de réception")]
        [DataType(DataType.Date)]
        public DateTime DateReception { get; set; }

        [Required]
        [Display(Name = "Fournisseur")]
        public int FournisseurId { get; set; }

        [Display(Name = "Montant total")]
        public decimal MontantTotal { get; set; }

        [Display(Name = "Numéro de facture")]
        [StringLength(100)]
        public string? NumeroFacture { get; set; }

        // Navigation
        public Fournisseur? Fournisseur { get; set; }
        public List<DetailReception> DetailsReception { get; set; } = new List<DetailReception>();
    }
}