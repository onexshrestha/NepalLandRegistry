
using LandMapping.Data;
using LandMapping.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
namespace LandMapping.Controllers
{
    [Authorize(Roles = "Admin")]
    public class HistoricalAreaMappingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HistoricalAreaMappingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display all mappings
        public async Task<IActionResult> Index()
        {
            var mappings = await _context.HistoricalAreaMappings
                .Include(m => m.HistoricalArea)
                .Include(m => m.CurrentArea)
                .ToListAsync();

            return View(mappings);
        }

        // Display mapping deletion confirmation
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var mapping = await _context.HistoricalAreaMappings
                .Include(m => m.HistoricalArea)
                .Include(m => m.CurrentArea)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (mapping == null)
                return NotFound();

            return View(mapping);
        }

        // Delete the mapping record
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var mapping = await _context.HistoricalAreaMappings
                .FindAsync(id);

            if (mapping != null)
            {
                _context.HistoricalAreaMappings.Remove(mapping);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // Display mapping creation form
        [HttpGet]
        public IActionResult Create()
        {
            PopulateDropdowns();
            return View();
        }

        // Save a new mapping
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HistoricalAreaMapping mapping)
        {
            bool historicalAreaExists = await _context.HistoricalAreas
                .AnyAsync(h => h.Id == mapping.HistoricalAreaId);

            bool currentAreaExists = await _context.CurrentAreas
                .AnyAsync(c => c.Id == mapping.CurrentAreaId);

            if (!historicalAreaExists || !currentAreaExists)
            {
                ModelState.AddModelError("", "Please select valid areas.");
            }

            bool duplicateExists = await _context.HistoricalAreaMappings
                .AnyAsync(m =>
                    m.HistoricalAreaId == mapping.HistoricalAreaId &&
                    m.CurrentAreaId == mapping.CurrentAreaId);

            if (duplicateExists)
            {
                ModelState.AddModelError("", "This mapping already exists.");
            }

            if (ModelState.IsValid)
            {
                _context.HistoricalAreaMappings.Add(mapping);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            PopulateDropdowns(mapping);
            return View(mapping);
        }

        // Populate historical and current area dropdowns
        private void PopulateDropdowns(HistoricalAreaMapping? mapping = null)
        {
            ViewBag.HistoricalAreaId = new SelectList(
                _context.HistoricalAreas
                    .Select(h => new
                    {
                        h.Id,
                        DisplayName = h.District + " - " +
                                      h.OldMunicipalityName + " - Ward " +
                                      h.OldWardNumber
                    })
                    .ToList(),
                "Id",
                "DisplayName",
                mapping?.HistoricalAreaId);

            ViewBag.CurrentAreaId = new SelectList(
                _context.CurrentAreas
                    .Select(c => new
                    {
                        c.Id,
                        DisplayName = c.District + " - " +
                                      c.Municipality + " - Ward " +
                                      c.WardNumber
                    })
                    .ToList(),
                "Id",
                "DisplayName",
                mapping?.CurrentAreaId);
        }
    }
}
