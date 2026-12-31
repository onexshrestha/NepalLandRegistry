
using LandMapping.Data;
using LandMapping.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace LandMapping.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Public historical location search

        public async Task<IActionResult> Index(
            string? district,
            string? oldMunicipalityName,
            string? oldWardNumber)
        {
            var query = _context.HistoricalAreas
                .Include(h => h.AreaMappings)
                    .ThenInclude(m => m.CurrentArea)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(district))
            {
                district = district.Trim();

                query = query.Where(h =>
                    h.District.Contains(district));
            }

            if (!string.IsNullOrWhiteSpace(oldMunicipalityName))
            {
                oldMunicipalityName = oldMunicipalityName.Trim();

                query = query.Where(h =>
                    h.OldMunicipalityName.Contains(oldMunicipalityName));
            }
            if (!string.IsNullOrWhiteSpace(oldWardNumber))
            {
                oldWardNumber = oldWardNumber.Trim();

                query = query.Where(h =>
                    h.OldWardNumber == oldWardNumber);
            }
            var results = await query
                .OrderBy(h => h.District)
                .ThenBy(h => h.OldMunicipalityName)
                .ThenBy(h => h.OldWardNumber)
                .ToListAsync();

            ViewBag.District = district;
            ViewBag.OldMunicipalityName = oldMunicipalityName;
            ViewBag.OldWardNumber = oldWardNumber;

            return View(results);
        }
        //Map view for displaying historical area details and its mappings to current areas
        public async Task<IActionResult> Map(int id)
        {
            var historicalArea = await _context.HistoricalAreas
                .Include(h => h.AreaBoundary)
                .Include(h => h.AreaMappings)
                    .ThenInclude(m => m.CurrentArea)
                .FirstOrDefaultAsync(h => h.Id == id);

            if (historicalArea == null || historicalArea.AreaBoundary == null)
            {
                return NotFound();
            }

            return View(historicalArea);
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}
