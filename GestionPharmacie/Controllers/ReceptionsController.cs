using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionPharmacie.Data;
using GestionPharmacie.Models;
using GestionPharmacie.Models.ViewModels;
using System.Collections.Generic;

namespace GestionPharmacie.Controllers
{
    public class ReceptionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReceptionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Receptions
        public async Task<IActionResult> Index()
        {
            var receptions = await _context.Receptions
                .Include(r => r.Fournisseur)
                .Include(r => r.DetailsReception)
                .OrderByDescending(r => r.DateReception)
                .ToListAsync();

            return View(receptions);
        }

        // GET: Receptions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reception = await _context.Receptions
                .Include(r => r.Fournisseur)
                .Include(r => r.DetailsReception)
                .ThenInclude(dr => dr.Medicament)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (reception == null)
            {
                return NotFound();
            }

            return View(reception);
        }

        // GET: Receptions/Create
        public async Task<IActionResult> Create()
        {
            var fournisseurs = await _context.Fournisseurs
                .OrderBy(f => f.Nom)
                .ToListAsync();

            var medicaments = await _context.Medicaments
                .OrderBy(m => m.NomCommercial)
                .ToListAsync();

            ViewBag.Fournisseurs = fournisseurs;
            ViewBag.Medicaments = medicaments;

            var viewModel = new CreerReceptionViewModel
            {
                DateReception = DateTime.Now
            };

            return View(viewModel);
        }

        // POST: Receptions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreerReceptionViewModel model, List<int> MedicamentIds, List<int> Quantites, List<decimal> PrixAchats)
        {
            try
            {
                Console.WriteLine("[DEBUG] === CRÉATION RÉCEPTION ===");

                if (MedicamentIds == null || MedicamentIds.Count == 0)
                {
                    TempData["ErrorMessage"] = "⚠️ Aucun médicament sélectionné";

                    ViewBag.Fournisseurs = await _context.Fournisseurs.OrderBy(f => f.Nom).ToListAsync();
                    ViewBag.Medicaments = await _context.Medicaments.OrderBy(m => m.NomCommercial).ToListAsync();

                    return View(model);
                }

                // Créer la réception
                var reception = new Reception
                {
                    DateReception = model.DateReception,
                    FournisseurId = model.FournisseurId,
                    NumeroFacture = model.NumeroFacture,
                    MontantTotal = 0,
                    DetailsReception = new List<DetailReception>()
                };

                decimal montantTotal = 0;
                int medicamentsAjoutes = 0;

                // Traiter chaque médicament
                for (int i = 0; i < MedicamentIds.Count; i++)
                {
                    var medicamentId = MedicamentIds[i];
                    var quantite = Quantites[i];
                    var prixAchat = PrixAchats[i];

                    // Ignorer les lignes vides
                    if (medicamentId == 0 || quantite <= 0 || prixAchat <= 0)
                    {
                        Console.WriteLine($"[DEBUG] Ligne {i} vide - IGNORÉE");
                        continue;
                    }

                    var medicament = await _context.Medicaments.FindAsync(medicamentId);

                    if (medicament == null)
                    {
                        Console.WriteLine($"[ERREUR] Médicament {medicamentId} introuvable");
                        continue;
                    }

                    // Créer le détail
                    var detail = new DetailReception
                    {
                        MedicamentId = medicamentId,
                        QuantiteRecue = quantite,
                        PrixAchat = prixAchat
                    };

                    reception.DetailsReception.Add(detail);
                    medicamentsAjoutes++;

                    // METTRE À JOUR LE STOCK (Augmenter)
                    medicament.QuantiteStock += quantite;
                    Console.WriteLine($"[DEBUG] Stock mis à jour: {medicament.NomCommercial} +{quantite} = {medicament.QuantiteStock}");

                    montantTotal += quantite * prixAchat;
                }

                if (medicamentsAjoutes == 0)
                {
                    TempData["ErrorMessage"] = "⚠️ Veuillez ajouter au moins un médicament valide";

                    ViewBag.Fournisseurs = await _context.Fournisseurs.OrderBy(f => f.Nom).ToListAsync();
                    ViewBag.Medicaments = await _context.Medicaments.OrderBy(m => m.NomCommercial).ToListAsync();

                    return View(model);
                }

                reception.MontantTotal = montantTotal;

                _context.Receptions.Add(reception);
                await _context.SaveChangesAsync();

                Console.WriteLine("[DEBUG] Réception enregistrée avec succès");

                TempData["SuccessMessage"] = $"✅ Réception enregistrée ! {medicamentsAjoutes} médicament(s) reçus. Stock mis à jour automatiquement. Montant: {montantTotal:N2} DH";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERREUR] {ex.Message}");
                TempData["ErrorMessage"] = $"❌ Erreur: {ex.Message}";

                ViewBag.Fournisseurs = await _context.Fournisseurs.OrderBy(f => f.Nom).ToListAsync();
                ViewBag.Medicaments = await _context.Medicaments.OrderBy(m => m.NomCommercial).ToListAsync();

                return View(model);
            }
        }

        // GET: Receptions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reception = await _context.Receptions
                .Include(r => r.Fournisseur)
                .Include(r => r.DetailsReception)
                .ThenInclude(dr => dr.Medicament)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (reception == null)
            {
                return NotFound();
            }

            return View(reception);
        }

        // POST: Receptions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reception = await _context.Receptions
                .Include(r => r.DetailsReception)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reception != null)
            {
                // REMETTRE LE STOCK (Diminuer car on annule la réception)
                foreach (var detail in reception.DetailsReception)
                {
                    var medicament = await _context.Medicaments.FindAsync(detail.MedicamentId);
                    if (medicament != null)
                    {
                        medicament.QuantiteStock -= detail.QuantiteRecue;
                        Console.WriteLine($"[DEBUG] Stock restauré: {medicament.NomCommercial} -{detail.QuantiteRecue} = {medicament.QuantiteStock}");
                    }
                }

                _context.Receptions.Remove(reception);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "✅ Réception supprimée et stock restauré";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}