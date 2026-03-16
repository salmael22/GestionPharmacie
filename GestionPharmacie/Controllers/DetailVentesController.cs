using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionPharmacie.Data;
using GestionPharmacie.Models;

namespace GestionPharmacie.Controllers
{
    public class DetailVentesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DetailVentesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: DetailVentes
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.DetailsVente.Include(d => d.Medicament).Include(d => d.Vente);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: DetailVentes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detailVente = await _context.DetailsVente
                .Include(d => d.Medicament)
                .Include(d => d.Vente)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (detailVente == null)
            {
                return NotFound();
            }

            return View(detailVente);
        }

        // GET: DetailVentes/Create
        public IActionResult Create()
        {
            ViewData["MedicamentId"] = new SelectList(_context.Medicaments, "Id", "Id");
            ViewData["VenteId"] = new SelectList(_context.Ventes, "Id", "Id");
            return View();
        }

        // POST: DetailVentes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,VenteId,MedicamentId,QuantiteVendue,PrixUnitaire")] DetailVente detailVente)
        {
            if (ModelState.IsValid)
            {
                _context.Add(detailVente);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["MedicamentId"] = new SelectList(_context.Medicaments, "Id", "Id", detailVente.MedicamentId);
            ViewData["VenteId"] = new SelectList(_context.Ventes, "Id", "Id", detailVente.VenteId);
            return View(detailVente);
        }

        // GET: DetailVentes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detailVente = await _context.DetailsVente.FindAsync(id);
            if (detailVente == null)
            {
                return NotFound();
            }
            ViewData["MedicamentId"] = new SelectList(_context.Medicaments, "Id", "Id", detailVente.MedicamentId);
            ViewData["VenteId"] = new SelectList(_context.Ventes, "Id", "Id", detailVente.VenteId);
            return View(detailVente);
        }

        // POST: DetailVentes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,VenteId,MedicamentId,QuantiteVendue,PrixUnitaire")] DetailVente detailVente)
        {
            if (id != detailVente.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(detailVente);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DetailVenteExists(detailVente.Id))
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
            ViewData["MedicamentId"] = new SelectList(_context.Medicaments, "Id", "Id", detailVente.MedicamentId);
            ViewData["VenteId"] = new SelectList(_context.Ventes, "Id", "Id", detailVente.VenteId);
            return View(detailVente);
        }

        // GET: DetailVentes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detailVente = await _context.DetailsVente
                .Include(d => d.Medicament)
                .Include(d => d.Vente)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (detailVente == null)
            {
                return NotFound();
            }

            return View(detailVente);
        }

        // POST: DetailVentes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var detailVente = await _context.DetailsVente.FindAsync(id);
            if (detailVente != null)
            {
                _context.DetailsVente.Remove(detailVente);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DetailVenteExists(int id)
        {
            return _context.DetailsVente.Any(e => e.Id == id);
        }
    }
}
