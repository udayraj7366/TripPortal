using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPortal.Data;
using TripPortal.ViewModels;

namespace TripPortal.Controllers;

public class BiharController : Controller
{
    private readonly ApplicationDbContext _context;

    public BiharController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? districtId, int? categoryId, string? section)
    {
        var biharState = await _context.States
            .AsNoTracking()
            .Include(s => s.Country)
            .FirstOrDefaultAsync(s => s.Name == "Bihar" && s.Country!.IsoCode == "IND");

        if (biharState == null) return NotFound();

        var allBiharPlaces = await _context.TouristPlaces
            .AsNoTracking()
            .Include(p => p.Country)
            .Include(p => p.State)
            .Include(p => p.City)
            .Include(p => p.Category)
            .Where(p => p.StateId == biharState.Id || p.IsBiharSpecial)
            .OrderByDescending(p => p.IsFeatured)
            .ThenByDescending(p => p.PopularityScore)
            .ToListAsync();

        var filtered = allBiharPlaces.AsEnumerable();
        if (districtId.HasValue)
            filtered = filtered.Where(p => p.CityId == districtId.Value);
        if (categoryId.HasValue)
            filtered = filtered.Where(p => p.CategoryId == categoryId.Value);
        if (!string.IsNullOrWhiteSpace(section))
            filtered = filtered.Where(p => string.Equals(p.BiharSection, section, StringComparison.OrdinalIgnoreCase));

        var vm = new BiharTourismViewModel
        {
            BiharState = biharState,
            Districts = await _context.Cities
                .AsNoTracking()
                .Where(c => c.StateId == biharState.Id)
                .OrderBy(c => c.District ?? c.Name)
                .ThenBy(c => c.Name)
                .ToListAsync(),
            BiharCategories = await _context.Categories
                .AsNoTracking()
                .Where(c => c.IsBiharCategory)
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync(),
            HistoricalPlaces = allBiharPlaces.Where(p => p.BiharSection == "Historical").ToList(),
            ReligiousPlaces = allBiharPlaces.Where(p => p.BiharSection == "Religious").ToList(),
            NatureWildlifePlaces = allBiharPlaces.Where(p => p.BiharSection == "Nature").ToList(),
            PopularPlaces = allBiharPlaces.Where(p => p.BiharSection == "Popular" || p.IsFeatured).ToList(),
            FilteredPlaces = filtered.ToList(),
            SelectedDistrictId = districtId,
            SelectedCategoryId = categoryId,
            SelectedSection = section
        };

        return View(vm);
    }
}
