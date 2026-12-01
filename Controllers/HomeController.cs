using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPortal.Data;
using TripPortal.Models;
using TripPortal.Services;
using TripPortal.ViewModels;

namespace TripPortal.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ITouristService _touristService;

    public HomeController(ApplicationDbContext context, ITouristService touristService)
    {
        _context = context;
        _touristService = touristService;
    }

    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var sessionKey = HttpContext.Session.Id;

        var baseQuery = _context.TouristPlaces
            .AsNoTracking()
            .Include(p => p.Country)
            .Include(p => p.State)
            .Include(p => p.City)
            .Include(p => p.Category);

        var vm = new HomeViewModel
        {
            PopularDestinations = await baseQuery
                .Where(p => p.IsPopular)
                .OrderByDescending(p => p.PopularityScore)
                .Take(6)
                .ToListAsync(),

            IncredibleIndia = await baseQuery
                .Where(p => p.Country!.IsoCode == "IND" && !p.IsBiharSpecial)
                .OrderByDescending(p => p.IsFeatured)
                .ThenByDescending(p => p.PopularityScore)
                .Take(6)
                .ToListAsync(),

            BiharHighlights = await baseQuery
                .Where(p => p.IsBiharSpecial)
                .OrderByDescending(p => p.IsFeatured)
                .ThenByDescending(p => p.PopularityScore)
                .Take(6)
                .ToListAsync(),

            WorldDestinations = await baseQuery
                .Where(p => p.Country!.IsoCode != "IND")
                .OrderByDescending(p => p.IsFeatured)
                .ThenByDescending(p => p.PopularityScore)
                .Take(6)
                .ToListAsync(),

            PopularCountries = await _context.Countries
                .AsNoTracking()
                .Include(c => c.Continent)
                .Include(c => c.TouristPlaces)
                .Where(c => c.IsFeatured)
                .OrderBy(c => c.Name)
                .Take(8)
                .ToListAsync(),

            TrendingDestinations = await baseQuery
                .Where(p => p.IsTrending)
                .OrderByDescending(p => p.PopularityScore)
                .Take(6)
                .ToListAsync(),

            Categories = await _context.Categories
                .AsNoTracking()
                .Include(c => c.TouristPlaces)
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync(),

            TopRatedPlaces = await baseQuery
                .OrderByDescending(p => p.AverageRating)
                .ThenByDescending(p => p.PopularityScore)
                .Take(6)
                .ToListAsync(),

            FeaturedReviews = await _context.Reviews
                .AsNoTracking()
                .Include(r => r.User)
                .Include(r => r.TouristPlace)
                .Where(r => r.IsApproved)
                .OrderByDescending(r => r.CreatedAt)
                .Take(4)
                .ToListAsync(),

            RecentlyViewed = await _touristService.GetRecentlyViewedAsync(userId, sessionKey, 4),
            AllCountries = await _context.Countries.AsNoTracking().OrderBy(c => c.Name).ToListAsync(),
            TotalDestinationsCount = await _context.TouristPlaces.CountAsync(),
            TotalCountriesCount = await _context.Countries.CountAsync(),
            TotalStatesCount = await _context.States.CountAsync()
        };

        return View(vm);
    }

    public async Task<IActionResult> Categories()
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .Include(c => c.TouristPlaces)
            .OrderBy(c => c.DisplayOrder)
            .ToListAsync();
        return View(categories);
    }

    public IActionResult About()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Contact()
    {
        return View(new ContactMessage());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact(ContactMessage model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        model.CreatedAt = DateTime.UtcNow;
        model.IsRead = false;
        _context.ContactMessages.Add(model);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Thank you for contacting TripPortal! Your message has been stored and will be reviewed by our team.";
        return RedirectToAction(nameof(Contact));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubscribeNewsletter(string email, string? name)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            TempData["ErrorMessage"] = "Please enter a valid email address.";
            return Redirect(Request.Headers.Referer.FirstOrDefault() ?? "/");
        }

        var normalized = email.Trim().ToLowerInvariant();
        var existing = await _context.NewsletterSubscribers
            .FirstOrDefaultAsync(s => s.Email.ToLower() == normalized);

        if (existing != null)
        {
            existing.IsActive = true;
            if (!string.IsNullOrWhiteSpace(name)) existing.Name = name.Trim();
            TempData["SuccessMessage"] = "You are already subscribed to TripPortal updates!";
        }
        else
        {
            _context.NewsletterSubscribers.Add(new NewsletterSubscriber
            {
                Email = normalized,
                Name = string.IsNullOrWhiteSpace(name) ? null : name.Trim(),
                IsActive = true,
                SubscribedAt = DateTime.UtcNow
            });
            TempData["SuccessMessage"] = "Subscribed successfully! Welcome to TripPortal travel insights.";
        }

        await _context.SaveChangesAsync();
        return Redirect(Request.Headers.Referer.FirstOrDefault() ?? "/");
    }

    public IActionResult WorldMap()
    {
        return View();
    }

    [Route("Home/StatusCode/{code}")]
    public IActionResult StatusCode(int code)
    {
        ViewData["StatusCode"] = code;
        if (code == 404)
        {
            return View("NotFound");
        }
        return View("Error");
    }

    public IActionResult Error()
    {
        return View();
    }
}
