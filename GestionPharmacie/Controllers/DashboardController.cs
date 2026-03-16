using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionPharmacie.Data;
using GestionPharmacie.Models.ViewModels;

namespace GestionPharmacie.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Dashboard
        public async Task<IActionResult> Index()
        {
            var viewModel = new DashboardViewModel();

            var dateActuelle = DateTime.Now;
            var debutMoisActuel = new DateTime(dateActuelle.Year, dateActuelle.Month, 1);
            var finMoisActuel = debutMoisActuel.AddMonths(1).AddDays(-1);

            // 1. Chiffre d'affaires total
            viewModel.ChiffreAffairesTotal = await _context.Ventes
                .SumAsync(v => v.MontantTotal);

            // 2. Chiffre d'affaires du mois actuel
            viewModel.ChiffreAffairesMoisActuel = await _context.Ventes
                .Where(v => v.DateVente >= debutMoisActuel && v.DateVente <= finMoisActuel)
                .SumAsync(v => v.MontantTotal);

            // 3. Nombre total de ventes
            viewModel.NombreTotalVentes = await _context.Ventes.CountAsync();

            // 4. Nombre de ventes du mois actuel
            viewModel.NombreVentesMoisActuel = await _context.Ventes
                .Where(v => v.DateVente >= debutMoisActuel && v.DateVente <= finMoisActuel)
                .CountAsync();

            // 5. Nombre de médicaments
            viewModel.NombreMedicaments = await _context.Medicaments.CountAsync();

            // 6. Nombre de fournisseurs
            viewModel.NombreFournisseurs = await _context.Fournisseurs.CountAsync();

            // 7. Valeur totale du stock
            var medicaments = await _context.Medicaments.ToListAsync();
            viewModel.ValeurTotaleStock = medicaments.Sum(m => m.QuantiteStock * m.PrixVente);

            // 8. Alertes stock (stock < 10)
            viewModel.MedicamentsStockFaible = await _context.Medicaments
                .Where(m => m.QuantiteStock < 10)
                .CountAsync();

            // 9. Médicaments périmés
            viewModel.MedicamentsPerimes = await _context.Medicaments
                .Where(m => m.DatePeremption < dateActuelle)
                .CountAsync();

            // 10. Médicaments proches de la péremption (30 jours)
            var dateLimite = dateActuelle.AddDays(30);
            viewModel.MedicamentsProchesPeremption = await _context.Medicaments
                .Where(m => m.DatePeremption >= dateActuelle && m.DatePeremption <= dateLimite)
                .CountAsync();

            // 11. Liste des médicaments avec alertes
            var medicamentsAlertes = await _context.Medicaments
                .Where(m => m.QuantiteStock < 10 || m.DatePeremption <= dateLimite)
                .OrderBy(m => m.QuantiteStock)
                .Take(5)
                .ToListAsync();

            viewModel.ListeMedicamentsAlertes = medicamentsAlertes.Select(m => new MedicamentAlerte
            {
                Id = m.Id,
                NomCommercial = m.NomCommercial,
                QuantiteStock = m.QuantiteStock,
                DatePeremption = m.DatePeremption,
                TypeAlerte = m.DatePeremption < dateActuelle ? "Périmé" :
                            m.DatePeremption <= dateLimite ? "Proche péremption" : "Stock faible"
            }).ToList();

            // 12. Top 5 médicaments les plus vendus
            var detailsVentes = await _context.DetailsVente
                .Include(dv => dv.Medicament)
                .ToListAsync();

            viewModel.TopMedicamentsVendus = detailsVentes
                .GroupBy(dv => new { dv.MedicamentId, NomCommercial = dv.Medicament!.NomCommercial })
                .Select(g => new TopMedicamentDto
                {
                    NomMedicament = g.Key.NomCommercial,
                    QuantiteTotaleVendue = g.Sum(dv => dv.QuantiteVendue),
                    ChiffreAffaires = g.Sum(dv => dv.QuantiteVendue * dv.PrixUnitaire)
                })
                .OrderByDescending(t => t.QuantiteTotaleVendue)
                .Take(5)
                .ToList();

            // 13. Ventes des 6 derniers mois (CORRIGÉ)
            var dateDebut6Mois = dateActuelle.AddMonths(-6);

            // Récupération des données depuis la base
            var ventesGroupees = await _context.Ventes
                .Where(v => v.DateVente >= dateDebut6Mois)
                .ToListAsync();

            // Traitement en mémoire
            viewModel.VentesParMois = ventesGroupees
                .GroupBy(v => new { v.DateVente.Year, v.DateVente.Month })
                .Select(g => new VenteParMoisDto
                {
                    Mois = g.Key.Year + "-" + g.Key.Month.ToString("00"),
                    MontantTotal = g.Sum(v => v.MontantTotal),
                    NombreVentes = g.Count()
                })
                .OrderBy(v => v.Mois)
                .ToList();

            return View(viewModel);
        }
    }
}