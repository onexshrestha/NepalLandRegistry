
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LandMapping.Data;
using LandMapping.Models;
using Microsoft.AspNetCore.Authorization;

namespace LandMapping.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CurrentAreasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CurrentAreasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display all current areas
        public async Task<IActionResult> Index(string? searchString)
        {
            var currentAreas = _context.CurrentAreas.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                currentAreas = currentAreas.Where(a =>
                    a.Province.Contains(searchString) ||
                    a.District.Contains(searchString) ||
                    a.Municipality.Contains(searchString));
            }

            ViewData["CurrentFilter"] = searchString;

            return View(await currentAreas.ToListAsync());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CurrentArea currentArea)
        {
            if (ModelState.IsValid)
            {
                _context.CurrentAreas.Add(currentArea);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(currentArea);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var currentArea = await _context.CurrentAreas
                .FirstOrDefaultAsync(a => a.Id == id);

            if (currentArea == null)
            {
                return NotFound();
            }

            return View(currentArea);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var currentArea = await _context.CurrentAreas
                .FindAsync(id);

            if (currentArea == null)
            {
                return NotFound();
            }

            return View(currentArea);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, CurrentArea currentArea)
        {
            if (id != currentArea.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Update(currentArea);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(currentArea);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var currentArea = await _context.CurrentAreas
                .FirstOrDefaultAsync(a => a.Id == id);

            if (currentArea == null)
            {
                return NotFound();
            }

            return View(currentArea);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var currentArea = await _context.CurrentAreas
                .FindAsync(id);

            if (currentArea != null)
            {
                _context.CurrentAreas.Remove(currentArea);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

    }
}
