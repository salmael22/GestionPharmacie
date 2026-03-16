using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionPharmacie.Data;
using GestionPharmacie.Models;
using GestionPharmacie.Models.ViewModels;
using System.Collections.Generic;

namespace GestionPharmacie.Controllers
{
    public class VentesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VentesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Ventes (Inclut le filtre par date)
        public async Task<IActionResult> Index(DateTime? DateDebut, DateTime? DateFin)
        {
            var ventes = from v in _context.Ventes
                         select v;

            // Filtrer par Date de Début
            if (DateDebut.HasValue)
            {
                ventes = ventes.Where(v => v.DateVente.Date >= DateDebut.Value.Date);
                ViewBag.DateDebut = DateDebut.Value.ToString("yyyy-MM-dd");
            }

            // Filtrer par Date de Fin
            if (DateFin.HasValue)
            {
                ventes = ventes.Where(v => v.DateVente.Date <= DateFin.Value.Date);
                ViewBag.DateFin = DateFin.Value.ToString("yyyy-MM-dd");
            }

            ventes = ventes.OrderByDescending(v => v.DateVente);

            return View(await ventes.ToListAsync());
        }

        // GET: Ventes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vente = await _context.Ventes
                .Include(v => v.DetailsVente)
                .ThenInclude(dv => dv.Medicament)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (vente == null)
            {
                return NotFound();
            }

            return View(vente);
        }

        // GET: Ventes/Create
        public async Task<IActionResult> Create()
        {
            try
            {
                // Récupérer les médicaments avec stock > 0
                var medicaments = await _context.Medicaments
                    .Where(m => m.QuantiteStock > 0)
                    .OrderBy(m => m.NomCommercial)
                    .ToListAsync();

                // DEBUG - Afficher dans la console
                Console.WriteLine($"[DEBUG] Nombre de médicaments trouvés: {medicaments.Count}");
                foreach (var m in medicaments)
                {
                    Console.WriteLine($"  - {m.NomCommercial}: {m.QuantiteStock} en stock, Prix: {m.PrixVente} DH");
                }

                if (medicaments.Count == 0)
                {
                    TempData["ErrorMessage"] = "⚠️ Aucun médicament disponible en stock ! Veuillez d'abord ajouter des médicaments avec un stock > 0.";
                }

                ViewBag.MedicamentsDisponibles = medicaments;

                var viewModel = new CreerVenteViewModel
                {
                    DateVente = DateTime.Now
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERREUR] {ex.Message}");
                TempData["ErrorMessage"] = $"Erreur lors du chargement: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        // POST: Ventes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreerVenteViewModel model, List<int> MedicamentIds, List<int> Quantites)
        {
            try
            {
                Console.WriteLine("[DEBUG] === DÉBUT ENREGISTREMENT VENTE ===");
                Console.WriteLine($"[DEBUG] Date: {model.DateVente}, Vendeur: {model.NomVendeur}");
                Console.WriteLine($"[DEBUG] Nombre de lignes reçues: {MedicamentIds?.Count ?? 0}");

                // Validation : au moins un médicament
                if (MedicamentIds == null || MedicamentIds.Count == 0)
                {
                    TempData["ErrorMessage"] = "⚠️ Erreur système : aucune donnée reçue";

                    ViewBag.MedicamentsDisponibles = await _context.Medicaments
                        .Where(m => m.QuantiteStock > 0)
                        .OrderBy(m => m.NomCommercial)
                        .ToListAsync();

                    return View(model);
                }

                // Validation : vérifier les quantités
                if (Quantites == null || Quantites.Count != MedicamentIds.Count)
                {
                    TempData["ErrorMessage"] = "⚠️ Erreur dans les données du formulaire";

                    ViewBag.MedicamentsDisponibles = await _context.Medicaments
                        .Where(m => m.QuantiteStock > 0)
                        .OrderBy(m => m.NomCommercial)
                        .ToListAsync();

                    return View(model);
                }

                // Créer la vente
                var vente = new Vente
                {
                    DateVente = model.DateVente,
                    NomVendeur = model.NomVendeur,
                    MontantTotal = 0,
                    DetailsVente = new List<DetailVente>()
                };

                decimal montantTotal = 0;
                var erreurs = new List<string>();
                int medicamentsAjoutes = 0;

                // Traiter chaque médicament
                for (int i = 0; i < MedicamentIds.Count; i++)
                {
                    var medicamentId = MedicamentIds[i];
                    var quantite = Quantites[i];

                    Console.WriteLine($"[DEBUG] Ligne {i}: MedicamentId={medicamentId}, Quantité={quantite}");

                    // IGNORER les lignes vides (medicamentId = 0 OU quantité = 0)
                    if (medicamentId == 0 || quantite <= 0)
                    {
                        Console.WriteLine($"[DEBUG] Ligne {i} vide ou invalide - IGNORÉE");
                        continue;
                    }

                    // Récupérer le médicament
                    var medicament = await _context.Medicaments.FindAsync(medicamentId);

                    if (medicament == null)
                    {
                        erreurs.Add($"Médicament ID {medicamentId} introuvable");
                        Console.WriteLine($"[ERREUR] Médicament {medicamentId} introuvable");
                        continue;
                    }

                    Console.WriteLine($"[DEBUG] Médicament trouvé: {medicament.NomCommercial}, Stock: {medicament.QuantiteStock}");

                    // Vérifier le stock
                    if (medicament.QuantiteStock < quantite)
                    {
                        erreurs.Add($"❌ Stock insuffisant pour {medicament.NomCommercial}. Demandé: {quantite}, Disponible: {medicament.QuantiteStock}");
                        Console.WriteLine($"[ERREUR] Stock insuffisant pour {medicament.NomCommercial}");
                        continue;
                    }

                    // Créer le détail de vente
                    var detailVente = new DetailVente
                    {
                        MedicamentId = medicamentId,
                        QuantiteVendue = quantite,
                        PrixUnitaire = medicament.PrixVente
                    };

                    vente.DetailsVente.Add(detailVente);
                    medicamentsAjoutes++;
                    Console.WriteLine($"[DEBUG] Détail ajouté: {medicament.NomCommercial} x {quantite} = {quantite * medicament.PrixVente} DH");

                    // Mettre à jour le stock
                    medicament.QuantiteStock -= quantite;
                    Console.WriteLine($"[DEBUG] Stock mis à jour: {medicament.NomCommercial} -> {medicament.QuantiteStock}");

                    // Calculer le montant
                    montantTotal += quantite * medicament.PrixVente;
                }

                // S'il y a des erreurs, on ne sauvegarde pas
                if (erreurs.Count > 0)
                {
                    TempData["ErrorMessage"] = string.Join("<br/>", erreurs);
                    Console.WriteLine("[ERREUR] Erreurs détectées, annulation");

                    ViewBag.MedicamentsDisponibles = await _context.Medicaments
                        .Where(m => m.QuantiteStock > 0)
                        .OrderBy(m => m.NomCommercial)
                        .ToListAsync();

                    return View(model);
                }

                // Vérifier qu'au moins un médicament a été ajouté
                if (medicamentsAjoutes == 0)
                {
                    TempData["ErrorMessage"] = "⚠️ Veuillez sélectionner au moins un médicament avec une quantité valide";
                    Console.WriteLine("[ERREUR] Aucun médicament sélectionné");

                    ViewBag.MedicamentsDisponibles = await _context.Medicaments
                        .Where(m => m.QuantiteStock > 0)
                        .OrderBy(m => m.NomCommercial)
                        .ToListAsync();

                    return View(model);
                }

                // Mettre à jour le montant total
                vente.MontantTotal = montantTotal;
                Console.WriteLine($"[DEBUG] Montant total: {montantTotal:F2} DH");
                Console.WriteLine($"[DEBUG] Nombre de médicaments vendus: {medicamentsAjoutes}");

                // Sauvegarder dans la base de données
                _context.Ventes.Add(vente);
                await _context.SaveChangesAsync();

                Console.WriteLine("[DEBUG] === VENTE ENREGISTRÉE AVEC SUCCÈS ===");

                TempData["SuccessMessage"] = $"✅ Vente enregistrée avec succès ! {medicamentsAjoutes} médicament(s) vendu(s). Montant total: {montantTotal:N2} DH";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERREUR CRITIQUE] {ex.Message}");
                Console.WriteLine($"[STACK TRACE] {ex.StackTrace}");

                TempData["ErrorMessage"] = $"❌ Erreur lors de l'enregistrement: {ex.Message}";

                ViewBag.MedicamentsDisponibles = await _context.Medicaments
                    .Where(m => m.QuantiteStock > 0)
                    .OrderBy(m => m.NomCommercial)
                    .ToListAsync();

                return View(model);
            }
        }

        // GET: Ventes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vente = await _context.Ventes.FindAsync(id);
            if (vente == null)
            {
                return NotFound();
            }
            return View(vente);
        }

        // POST: Ventes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,DateVente,MontantTotal,NomVendeur")] Vente vente)
        {
            if (id != vente.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(vente);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VenteExists(vente.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(vente);
        }

        // GET: Ventes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vente = await _context.Ventes
                .Include(v => v.DetailsVente)
                .ThenInclude(dv => dv.Medicament)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (vente == null)
            {
                return NotFound();
            }

            return View(vente);
        }

        // POST: Ventes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var vente = await _context.Ventes
                .Include(v => v.DetailsVente)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (vente != null)
            {
                // Remettre le stock des médicaments
                foreach (var detail in vente.DetailsVente)
                {
                    var medicament = await _context.Medicaments.FindAsync(detail.MedicamentId);
                    if (medicament != null)
                    {
                        medicament.QuantiteStock += detail.QuantiteVendue;
                        Console.WriteLine($"[DEBUG] Stock restauré pour {medicament.NomCommercial}: +{detail.QuantiteVendue} -> {medicament.QuantiteStock}");
                    }
                }

                _context.Ventes.Remove(vente);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "✅ Vente supprimée et stock restauré avec succès";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool VenteExists(int id)
        {
            return _context.Ventes.Any(e => e.Id == id);
        }
    }
}