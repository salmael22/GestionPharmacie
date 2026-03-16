using System.ComponentModel.DataAnnotations;

namespace GestionPharmacie.Models
{
    public class DetailReception
    {
        public int Id { get; set; }

        [Required]
        public int ReceptionId { get; set; }

        [Required]
        public int MedicamentId { get; set; }

        [Required]
        [Display(Name = "Quantité reçue")]
        public int QuantiteRecue { get; set; }

        [Required]
        [Display(Name = "Prix d'achat unitaire")]
        public decimal PrixAchat { get; set; }

        // Navigation
        public Reception? Reception { get; set; }
        public Medicament? Medicament { get; set; }
    }
}