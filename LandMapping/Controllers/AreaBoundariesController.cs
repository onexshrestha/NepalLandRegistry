
using System.Text.Json;
using LandMapping.Data;
using LandMapping.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
namespace LandMapping.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AreaBoundariesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AreaBoundariesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display all saved boundaries
        public async Task<IActionResult> Index()
        {
            var boundaries = await _context.AreaBoundaries
                .Include(b => b.HistoricalArea)
                .OrderBy(b => b.HistoricalArea.District)
                .ThenBy(b => b.HistoricalArea.OldMunicipalityName)
                .ThenBy(b => b.HistoricalArea.OldWardNumber)
                .ToListAsync();

            return View(boundaries);
        }

        // Display the create form
        public async Task<IActionResult> Create()
        {
            await PopulateHistoricalAreas();

            return View();
        }

        // Save a new boundary
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AreaBoundary boundary)
        {
            ModelState.Remove(nameof(AreaBoundary.HistoricalArea));

            if (!IsValidGeoJson(boundary.GeoJsonData))
            {
                ModelState.AddModelError(
                    nameof(boundary.GeoJsonData),
                    "Please draw a valid polygon on the map.");
            }

            bool areaExists = await _context.HistoricalAreas
                .AnyAsync(h => h.Id == boundary.HistoricalAreaId);

            if (!areaExists)
            {
                ModelState.AddModelError(
                    nameof(boundary.HistoricalAreaId),
                    "Please select a valid old administrative location.");
            }

            bool alreadyHasBoundary = await _context.AreaBoundaries
                .AnyAsync(b => b.HistoricalAreaId == boundary.HistoricalAreaId);

            if (alreadyHasBoundary)
            {
                ModelState.AddModelError(
                    nameof(boundary.HistoricalAreaId),
                    "This old administrative location already has a boundary.");
            }

            if (ModelState.IsValid)
            {
                boundary.CreatedAt = DateTime.UtcNow;

                _context.AreaBoundaries.Add(boundary);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await PopulateHistoricalAreas(boundary.HistoricalAreaId);

            return View(boundary);
        }

        // Display the edit form
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var boundary = await _context.AreaBoundaries
                .Include(b => b.HistoricalArea)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (boundary == null)
                return NotFound();

            ViewBag.HistoricalAreaName = GetAdministrativeLocationName(
                boundary.HistoricalArea);

            return View(boundary);
        }

        // Save edited boundary
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, AreaBoundary boundary)
        {
            if (id != boundary.Id)
                return NotFound();

            ModelState.Remove(nameof(AreaBoundary.HistoricalArea));

            if (!IsValidGeoJson(boundary.GeoJsonData))
            {
                ModelState.AddModelError(
                    nameof(boundary.GeoJsonData),
                    "Please draw a valid polygon on the map.");
            }

            if (!ModelState.IsValid)
            {
                var area = await _context.HistoricalAreas
                    .FindAsync(boundary.HistoricalAreaId);

                ViewBag.HistoricalAreaName =
                    area == null ? null : GetAdministrativeLocationName(area);

                return View(boundary);
            }

            var existingBoundary = await _context.AreaBoundaries
                .FindAsync(id);

            if (existingBoundary == null)
                return NotFound();

            // Update only the GeoJSON.
            existingBoundary.GeoJsonData = boundary.GeoJsonData;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        // Display boundary deletion confirmation
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var boundary = await _context.AreaBoundaries
                .Include(b => b.HistoricalArea)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (boundary == null)
                return NotFound();

            return View(boundary);
        }

        // Delete the selected boundary
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var boundary = await _context.AreaBoundaries
                .FindAsync(id);

            if (boundary == null)
                return NotFound();

            _context.AreaBoundaries.Remove(boundary);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        // Format the old administrative location
        private string GetAdministrativeLocationName(HistoricalArea area)
        {
            return $"{area.District} - {area.OldMunicipalityName} - Ward {area.OldWardNumber}";
        }

        // Validate GeoJSON Polygon or MultiPolygon data
        private bool IsValidGeoJson(string? geoJson)
        {
            if (string.IsNullOrWhiteSpace(geoJson))
                return false;

            try
            {
                using var document = JsonDocument.Parse(geoJson);

                JsonElement root = document.RootElement;

                if (!root.TryGetProperty("type", out var typeElement))
                    return false;

                string? rootType = typeElement.GetString();

                JsonElement geometry;

                if (rootType == "FeatureCollection")
                {
                    if (!root.TryGetProperty("features", out var features))
                        return false;

                    if (features.ValueKind != JsonValueKind.Array ||
                        features.GetArrayLength() != 1)
                        return false;

                    JsonElement feature = features[0];

                    if (!feature.TryGetProperty("geometry", out geometry))
                        return false;
                }
                else if (rootType == "Feature")
                {
                    if (!root.TryGetProperty("geometry", out geometry))
                        return false;
                }
                else if (rootType == "Polygon" || rootType == "MultiPolygon")
                {
                    geometry = root;
                }
                else
                {
                    return false;
                }

                if (!geometry.TryGetProperty("type", out var geometryType))
                    return false;

                string? type = geometryType.GetString();

                if (type != "Polygon" && type != "MultiPolygon")
                    return false;

                if (!geometry.TryGetProperty("coordinates", out var coordinates))
                    return false;

                if (coordinates.ValueKind != JsonValueKind.Array ||
                    coordinates.GetArrayLength() == 0)
                    return false;

                return true;
            }
            catch (JsonException)
            {
                return false;
            }
        }

        // Populate dropdown with old administrative locations without boundaries
        private async Task PopulateHistoricalAreas(int? selectedId = null)
        {
            var availableAreas = await _context.HistoricalAreas
                .Where(h => !_context.AreaBoundaries
                    .Any(b => b.HistoricalAreaId == h.Id))
                .OrderBy(h => h.District)
                .ThenBy(h => h.OldMunicipalityName)
                .ThenBy(h => h.OldWardNumber)
                .ToListAsync();

            var dropdownItems = availableAreas.Select(h => new
            {
                h.Id,
                DisplayName = GetAdministrativeLocationName(h)
            });

            ViewBag.HistoricalAreas = new SelectList(
                dropdownItems,
                "Id",
                "DisplayName",
                selectedId
            );
        }
    }
}
