using Microsoft.EntityFrameworkCore;
using TripPortal.Data;
using TripPortal.Models;
using TripPortal.ViewModels;

namespace TripPortal.Services;

public class TouristService : ITouristService
{
    private readonly ApplicationDbContext _context;

    public TouristService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ExploreViewModel> SearchAsync(ExploreFilterRequest filter)
    {
        var query = _context.TouristPlaces
            .AsNoTracking()
            .Include(p => p.Country)!.ThenInclude(c => c!.Continent)
            .Include(p => p.State)
            .Include(p => p.City)
            .Include(p => p.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Q))
        {
            var term = filter.Q.Trim();
            query = query.Where(p =>
                p.Name.Contains(term) ||
                p.ShortDescription.Contains(term) ||
                (p.Tagline != null && p.Tagline.Contains(term)) ||
                p.Country!.Name.Contains(term) ||
                (p.State != null && p.State.Name.Contains(term)) ||
                (p.City != null && (p.City.Name.Contains(term) || (p.City.District != null && p.City.District.Contains(term)))) ||
                p.Category!.Name.Contains(term) ||
                p.Country.Continent!.Name.Contains(term));
        }

        if (string.Equals(filter.Scope, "india", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(p => p.Country!.IsoCode == "IND");
        }
        else if (string.Equals(filter.Scope, "international", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(p => p.Country!.IsoCode != "IND");
        }
        else if (string.Equals(filter.Scope, "bihar", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(p => p.IsBiharSpecial || (p.State != null && p.State.Name == "Bihar"));
        }

        if (filter.ContinentId.HasValue)
            query = query.Where(p => p.Country!.ContinentId == filter.ContinentId.Value);

        if (filter.CountryId.HasValue)
            query = query.Where(p => p.CountryId == filter.CountryId.Value);

        if (filter.StateId.HasValue)
            query = query.Where(p => p.StateId == filter.StateId.Value);

        if (filter.CityId.HasValue)
            query = query.Where(p => p.CityId == filter.CityId.Value);

        if (filter.CategoryId.HasValue)
            query = query.Where(p => p.CategoryId == filter.CategoryId.Value);

        if (!string.IsNullOrWhiteSpace(filter.BudgetTier))
            query = query.Where(p => p.BudgetTier == filter.BudgetTier);

        if (!string.IsNullOrWhiteSpace(filter.Season))
        {
            var season = filter.Season.Trim();
            query = query.Where(p => p.BestTimeToVisit != null && p.BestTimeToVisit.Contains(season));
        }

        if (filter.MinRating.HasValue)
            query = query.Where(p => p.AverageRating >= filter.MinRating.Value);

        query = filter.SortBy switch
        {
            "rating" => query.OrderByDescending(p => p.AverageRating).ThenByDescending(p => p.PopularityScore),
            "name" => query.OrderBy(p => p.Name),
            "budget_low" => query.OrderBy(p => p.EstimatedBudgetMin ?? decimal.MaxValue),
            "budget_high" => query.OrderByDescending(p => p.EstimatedBudgetMax ?? 0),
            "newest" => query.OrderByDescending(p => p.CreatedAt),
            _ => query.OrderByDescending(p => p.PopularityScore).ThenByDescending(p => p.ViewCount)
        };

        const int pageSize = 12;
        var page = Math.Max(1, filter.Page);
        var totalCount = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
        if (page > totalPages) page = totalPages;

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var continents = await _context.Continents.AsNoTracking().OrderBy(c => c.DisplayOrder).ToListAsync();
        var countries = await _context.Countries.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
        var states = await _context.States.AsNoTracking()
            .Where(s => !filter.CountryId.HasValue || s.CountryId == filter.CountryId.Value)
            .OrderBy(s => s.Name)
            .ToListAsync();
        var categories = await _context.Categories.AsNoTracking().OrderBy(c => c.DisplayOrder).ToListAsync();

        return new ExploreViewModel
        {
            Filter = filter with { Page = page },
            Places = items,
            TotalCount = totalCount,
            CurrentPage = page,
            TotalPages = totalPages,
            Continents = continents,
            Countries = countries,
            States = states,
            Categories = categories
        };
    }

    public async Task<List<SearchSuggestionItem>> GetSuggestionsAsync(string term, int limit = 8)
    {
        if (string.IsNullOrWhiteSpace(term)) return new List<SearchSuggestionItem>();
        var q = term.Trim();

        var placeMatches = await _context.TouristPlaces
            .AsNoTracking()
            .Include(p => p.Country)
            .Include(p => p.State)
            .Where(p => p.Name.Contains(q) || p.Country!.Name.Contains(q) || (p.State != null && p.State.Name.Contains(q)))
            .OrderByDescending(p => p.PopularityScore)
            .Take(limit)
            .Select(p => new SearchSuggestionItem
            {
                Title = p.Name,
                Subtitle = p.State != null ? $"{p.State.Name}, {p.Country!.Name}" : p.Country!.Name,
                Slug = p.Slug,
                Type = p.IsBiharSpecial ? "Bihar Special" : "Destination"
            })
            .ToListAsync();

        return placeMatches;
    }

    public async Task<DestinationDetailsViewModel?> GetDestinationDetailsAsync(string slug, string? userId, string? sessionKey)
    {
        var place = await _context.TouristPlaces
            .Include(p => p.Country)!.ThenInclude(c => c!.Continent)
            .Include(p => p.State)
            .Include(p => p.City)
            .Include(p => p.Category)
            .Include(p => p.Images.OrderBy(i => i.DisplayOrder))
            .Include(p => p.Attractions)
            .Include(p => p.Hotels.OrderByDescending(h => h.StarRating))
            .Include(p => p.Reviews.Where(r => r.IsApproved).OrderByDescending(r => r.CreatedAt))
                .ThenInclude(r => r.User)
            .FirstOrDefaultAsync(p => p.Slug == slug);

        if (place == null) return null;

        await RecordViewAsync(place.Id, userId, sessionKey);

        var isFavorite = !string.IsNullOrEmpty(userId) &&
            await _context.Favorites.AnyAsync(f => f.UserId == userId && f.TouristPlaceId == place.Id);

        var nearby = await GetNearbyPlacesAsync(place, 4);

        return new DestinationDetailsViewModel
        {
            Place = place,
            IsFavorite = isFavorite,
            NearbyPlaces = nearby,
            NewReview = new SubmitReviewInput { TouristPlaceId = place.Id }
        };
    }

    public async Task RecordViewAsync(int placeId, string? userId, string? sessionKey)
    {
        var place = await _context.TouristPlaces.FindAsync(placeId);
        if (place != null)
        {
            place.ViewCount += 1;
        }

        if (!string.IsNullOrEmpty(userId) || !string.IsNullOrEmpty(sessionKey))
        {
            var existing = await _context.RecentlyViewed.FirstOrDefaultAsync(rv =>
                rv.TouristPlaceId == placeId &&
                ((userId != null && rv.UserId == userId) || (userId == null && rv.SessionKey == sessionKey)));

            if (existing != null)
            {
                existing.ViewedAt = DateTime.UtcNow;
            }
            else
            {
                _context.RecentlyViewed.Add(new RecentlyViewed
                {
                    TouristPlaceId = placeId,
                    UserId = userId,
                    SessionKey = sessionKey,
                    ViewedAt = DateTime.UtcNow
                });
            }
        }

        await _context.SaveChangesAsync();
    }

    public async Task<List<TouristPlace>> GetRecentlyViewedAsync(string? userId, string? sessionKey, int count = 6)
    {
        if (string.IsNullOrEmpty(userId) && string.IsNullOrEmpty(sessionKey))
            return new List<TouristPlace>();

        var query = _context.RecentlyViewed
            .AsNoTracking()
            .Include(rv => rv.TouristPlace)!.ThenInclude(p => p!.Country)
            .Include(rv => rv.TouristPlace)!.ThenInclude(p => p!.State)
            .Include(rv => rv.TouristPlace)!.ThenInclude(p => p!.Category)
            .Where(rv => (userId != null && rv.UserId == userId) || (userId == null && rv.SessionKey == sessionKey))
            .OrderByDescending(rv => rv.ViewedAt)
            .Take(count);

        return await query.Select(rv => rv.TouristPlace!).ToListAsync();
    }

    public async Task<List<TouristPlace>> GetNearbyPlacesAsync(TouristPlace origin, int count = 4)
    {
        var candidates = await _context.TouristPlaces
            .AsNoTracking()
            .Include(p => p.Country)
            .Include(p => p.State)
            .Include(p => p.Category)
            .Where(p => p.Id != origin.Id)
            .ToListAsync();

        if (!origin.Latitude.HasValue || !origin.Longitude.HasValue)
        {
            return candidates
                .Where(p => p.CountryId == origin.CountryId)
                .OrderByDescending(p => p.PopularityScore)
                .Take(count)
                .ToList();
        }

        return candidates
            .Where(p => p.Latitude.HasValue && p.Longitude.HasValue)
            .OrderBy(p => HaversineKm(origin.Latitude.Value, origin.Longitude.Value, p.Latitude!.Value, p.Longitude!.Value))
            .Take(count)
            .ToList();
    }

    public async Task<List<TouristPlace>> GetComparisonPlacesAsync(IEnumerable<int> ids)
    {
        var idList = ids.Distinct().Take(3).ToList();
        if (idList.Count == 0) return new List<TouristPlace>();

        return await _context.TouristPlaces
            .AsNoTracking()
            .Include(p => p.Country)
            .Include(p => p.State)
            .Include(p => p.City)
            .Include(p => p.Category)
            .Where(p => idList.Contains(p.Id))
            .ToListAsync();
    }

    public async Task RecalculateRatingAsync(int placeId)
    {
        var place = await _context.TouristPlaces.FindAsync(placeId);
        if (place == null) return;

        var approvedRatings = await _context.Reviews
            .Where(r => r.TouristPlaceId == placeId && r.IsApproved)
            .Select(r => r.Rating)
            .ToListAsync();

        place.ReviewCount = approvedRatings.Count;
        place.AverageRating = approvedRatings.Count > 0
            ? Math.Round((decimal)approvedRatings.Average(), 2)
            : 0m;

        await _context.SaveChangesAsync();
    }

    private static double HaversineKm(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371.0;
        var dLat = (lat2 - lat1) * Math.PI / 180.0;
        var dLon = (lon2 - lon1) * Math.PI / 180.0;
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(lat1 * Math.PI / 180.0) * Math.Cos(lat2 * Math.PI / 180.0) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }
}
