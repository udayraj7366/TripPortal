using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPortal.Data;
using TripPortal.ViewModels;

namespace TripPortal.Controllers;

public class IndiaController : Controller
{
    private readonly ApplicationDbContext _context;

    public IndiaController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? stateId, int? cityId, int? categoryId, string? budgetTier, string? q)
    {
        var india = await _context.Countries.AsNoTracking().FirstOrDefaultAsync(c => c.IsoCode == "IND");
        if (india == null) return NotFound();

        var indianStates = await _context.States
            .AsNoTracking()
            .Where(s => s.CountryId == india.Id)
            .OrderBy(s => s.Name)
            .ToListAsync();

        var indianCitiesQuery = _context.Cities
            .AsNoTracking()
            .Include(c => c.State)
            .Where(c => c.State!.CountryId == india.Id);

        if (stateId.HasValue)
            indianCitiesQuery = indianCitiesQuery.Where(c => c.StateId == stateId.Value);

        var placesQuery = _context.TouristPlaces
            .AsNoTracking()
            .Include(p => p.Country)
            .Include(p => p.State)
            .Include(p => p.City)
            .Include(p => p.Category)
            .Where(p => p.CountryId == india.Id);

        if (stateId.HasValue) placesQuery = placesQuery.Where(p => p.StateId == stateId.Value);
        if (cityId.HasValue) placesQuery = placesQuery.Where(p => p.CityId == cityId.Value);
        if (categoryId.HasValue) placesQuery = placesQuery.Where(p => p.CategoryId == categoryId.Value);
        if (!string.IsNullOrWhiteSpace(budgetTier)) placesQuery = placesQuery.Where(p => p.BudgetTier == budgetTier);
        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            placesQuery = placesQuery.Where(p => p.Name.Contains(term) || (p.State != null && p.State.Name.Contains(term)));
        }

        var vm = new IndiaTourismViewModel
        {
            IndianStates = indianStates,
            IndianCities = await indianCitiesQuery.OrderBy(c => c.Name).ToListAsync(),
            Categories = await _context.Categories.AsNoTracking().OrderBy(c => c.DisplayOrder).ToListAsync(),
            Places = await placesQuery.OrderBy(p => p.State!.Name).ThenByDescending(p => p.PopularityScore).ToListAsync(),
            SelectedStateId = stateId,
            SelectedCityId = cityId,
            SelectedCategoryId = categoryId,
            SelectedBudgetTier = budgetTier,
            SearchQuery = q
        };

        return View(vm);
    }
}
