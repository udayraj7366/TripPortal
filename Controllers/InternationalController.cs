using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPortal.Data;
using TripPortal.ViewModels;

namespace TripPortal.Controllers;

public class InternationalController : Controller
{
    private readonly ApplicationDbContext _context;

    public InternationalController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? continentId, int? countryId, string? q)
    {
        var continents = await _context.Continents
            .AsNoTracking()
            .OrderBy(c => c.DisplayOrder)
            .ToListAsync();

        var countriesQuery = _context.Countries
            .AsNoTracking()
            .Include(c => c.Continent)
            .Include(c => c.TouristPlaces)!.ThenInclude(p => p.Category)
            .Where(c => c.IsoCode != "IND");

        if (continentId.HasValue)
            countriesQuery = countriesQuery.Where(c => c.ContinentId == continentId.Value);

        if (countryId.HasValue)
            countriesQuery = countriesQuery.Where(c => c.Id == countryId.Value);

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            countriesQuery = countriesQuery.Where(c =>
                c.Name.Contains(term) ||
                (c.Capital != null && c.Capital.Contains(term)) ||
                (c.FamousAttractionsSummary != null && c.FamousAttractionsSummary.Contains(term)) ||
                c.TouristPlaces.Any(p => p.Name.Contains(term)));
        }

        var countries = await countriesQuery.OrderBy(c => c.Name).ToListAsync();

        var grouped = continents
            .Select(cont => new ContinentGroupViewModel
            {
                Continent = cont,
                Countries = countries
                    .Where(c => c.ContinentId == cont.Id)
                    .Select(c => new CountryCardViewModel
                    {
                        Country = c,
                        Places = c.TouristPlaces.OrderByDescending(p => p.PopularityScore).ToList()
                    })
                    .ToList()
            })
            .Where(g => g.Countries.Any())
            .ToList();

        var vm = new InternationalTourismViewModel
        {
            Continents = grouped,
            SelectedContinentId = continentId,
            SelectedCountryId = countryId,
            SearchQuery = q
        };

        ViewBag.AllContinents = continents;
        ViewBag.AllCountries = await _context.Countries.AsNoTracking()
            .Where(c => c.IsoCode != "IND")
            .OrderBy(c => c.Name)
            .ToListAsync();

        return View(vm);
    }
}
