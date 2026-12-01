using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPortal.Data;
using TripPortal.Models;
using TripPortal.Services;
using TripPortal.ViewModels;

namespace TripPortal.Controllers;

public class TouristController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ITouristService _touristService;

    public TouristController(ApplicationDbContext context, ITouristService touristService)
    {
        _context = context;
        _touristService = touristService;
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] ExploreFilterRequest filter)
    {
        var vm = await _touristService.SearchAsync(filter);
        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Details(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug)) return NotFound();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var sessionKey = HttpContext.Session.Id;
        HttpContext.Session.SetString("tp_active", "1");

        var vm = await _touristService.GetDestinationDetailsAsync(slug, userId, sessionKey);
        if (vm == null) return NotFound();

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Suggestions(string term)
    {
        var suggestions = await _touristService.GetSuggestionsAsync(term, 8);
        return Json(suggestions);
    }

    [HttpGet]
    public async Task<IActionResult> MapData(string? scope = null, int? stateId = null, int? countryId = null)
    {
        var query = _context.TouristPlaces
            .AsNoTracking()
            .Include(p => p.Country)
            .Include(p => p.State)
            .Include(p => p.Category)
            .Where(p => p.Latitude.HasValue && p.Longitude.HasValue);

        if (string.Equals(scope, "india", StringComparison.OrdinalIgnoreCase))
            query = query.Where(p => p.Country!.IsoCode == "IND");
        else if (string.Equals(scope, "bihar", StringComparison.OrdinalIgnoreCase))
            query = query.Where(p => p.IsBiharSpecial || (p.State != null && p.State.Name == "Bihar"));

        if (stateId.HasValue) query = query.Where(p => p.StateId == stateId.Value);
        if (countryId.HasValue) query = query.Where(p => p.CountryId == countryId.Value);

        var markers = await query.Select(p => new
        {
            id = p.Id,
            name = p.Name,
            slug = p.Slug,
            lat = p.Latitude!.Value,
            lng = p.Longitude!.Value,
            country = p.Country!.Name,
            state = p.State != null ? p.State.Name : "",
            category = p.Category!.Name,
            rating = p.AverageRating,
            image = p.MainImageUrl
        }).ToListAsync();

        return Json(markers);
    }

    [HttpGet]
    public async Task<IActionResult> Compare(int? id1, int? id2, int? id3)
    {
        var ids = new[] { id1, id2, id3 }.Where(x => x.HasValue).Select(x => x!.Value).ToList();
        var selected = await _touristService.GetComparisonPlacesAsync(ids);
        var available = await _context.TouristPlaces
            .AsNoTracking()
            .Include(p => p.Country)
            .OrderBy(p => p.Name)
            .ToListAsync();

        var vm = new CompareViewModel
        {
            SelectedPlaces = selected,
            AvailablePlaces = available,
            Id1 = id1,
            Id2 = id2,
            Id3 = id3
        };
        return View(vm);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleFavorite(int touristPlaceId, string? returnUrl)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var existing = await _context.Favorites
            .FirstOrDefaultAsync(f => f.UserId == userId && f.TouristPlaceId == touristPlaceId);

        if (existing != null)
        {
            _context.Favorites.Remove(existing);
            TempData["InfoMessage"] = "Removed destination from your favorites.";
        }
        else
        {
            _context.Favorites.Add(new Favorite
            {
                UserId = userId,
                TouristPlaceId = touristPlaceId,
                CreatedAt = DateTime.UtcNow
            });
            TempData["SuccessMessage"] = "Added destination to your favorites!";
        }

        await _context.SaveChangesAsync();

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        var place = await _context.TouristPlaces.FindAsync(touristPlaceId);
        return place != null
            ? RedirectToAction(nameof(Details), new { slug = place.Slug })
            : RedirectToAction(nameof(Index));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(SubmitReviewInput input)
    {
        var place = await _context.TouristPlaces.FindAsync(input.TouristPlaceId);
        if (place == null) return NotFound();

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Please provide a valid rating (1–5), title, and review comment.";
            return RedirectToAction(nameof(Details), new { slug = place.Slug });
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var review = new Review
        {
            TouristPlaceId = input.TouristPlaceId,
            UserId = userId,
            Rating = input.Rating,
            Title = input.Title.Trim(),
            Comment = input.Comment.Trim(),
            VisitDate = input.VisitDate,
            IsApproved = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();
        await _touristService.RecalculateRatingAsync(input.TouristPlaceId);

        TempData["SuccessMessage"] = "Thank you! Your review has been published.";
        return RedirectToAction(nameof(Details), new { slug = place.Slug });
    }
}
