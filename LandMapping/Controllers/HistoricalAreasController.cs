
using LandMapping.Data;
using LandMapping.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
namespace LandMapping.Controllers
{
    [Authorize(Roles = "Admin")]
    public class HistoricalAreasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HistoricalAreasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display all historical administrative locations
        public async Task<IActionResult> Index(string? searchString)
        {
            var historicalAreas = _context.HistoricalAreas
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                historicalAreas = historicalAreas.Where(a =>
                    a.District.Contains(searchString) ||
                    a.OldMunicipalityName.Contains(searchString) ||
                    a.OldWardNumber.Contains(searchString));
            }

            ViewData["CurrentFilter"] = searchString;

            return View(await historicalAreas.ToListAsync());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HistoricalArea historicalArea)
        {
            if (ModelState.IsValid)
            {
                var duplicateExists = await _context.HistoricalAreas.AnyAsync(a =>
                    a.District == historicalArea.District &&
                    a.OldMunicipalityName == historicalArea.OldMunicipalityName &&
                    a.OldWardNumber == historicalArea.OldWardNumber);

                if (duplicateExists)
                {
                    ModelState.AddModelError(string.Empty,
                        "This old administrative location already exists.");

                    return View(historicalArea);
                }

                _context.HistoricalAreas.Add(historicalArea);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(historicalArea);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var historicalArea = await _context.HistoricalAreas
                .FirstOrDefaultAsync(a => a.Id == id);

            if (historicalArea == null)
                return NotFound();

            return View(historicalArea);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var historicalArea = await _context.HistoricalAreas
                .FindAsync(id);

            if (historicalArea == null)
                return NotFound();

            return View(historicalArea);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, HistoricalArea historicalArea)
        {
            if (id != historicalArea.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                var duplicateExists = await _context.HistoricalAreas.AnyAsync(a =>
                    a.Id != historicalArea.Id &&
                    a.District == historicalArea.District &&
                    a.OldMunicipalityName == historicalArea.OldMunicipalityName &&
                    a.OldWardNumber == historicalArea.OldWardNumber);

                if (duplicateExists)
                {
                    ModelState.AddModelError(string.Empty,
                        "Another old administrative location with these details already exists.");

                    return View(historicalArea);
                }

                _context.Update(historicalArea);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(historicalArea);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var historicalArea = await _context.HistoricalAreas
                .FirstOrDefaultAsync(a => a.Id == id);

            if (historicalArea == null)
                return NotFound();

            return View(historicalArea);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var historicalArea = await _context.HistoricalAreas
                .FindAsync(id);

            if (historicalArea != null)
            {
                _context.HistoricalAreas.Remove(historicalArea);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
