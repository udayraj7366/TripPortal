using TripPortal.Models;
using TripPortal.ViewModels;

namespace TripPortal.Services;

/// <summary>
/// Provides SQL Server-backed querying, search suggestions, nearby distance calculations, and view tracking.
/// </summary>
public interface ITouristService
{
    Task<ExploreViewModel> SearchAsync(ExploreFilterRequest filter);
    Task<List<SearchSuggestionItem>> GetSuggestionsAsync(string term, int limit = 8);
    Task<DestinationDetailsViewModel?> GetDestinationDetailsAsync(string slug, string? userId, string? sessionKey);
    Task RecordViewAsync(int placeId, string? userId, string? sessionKey);
    Task<List<TouristPlace>> GetRecentlyViewedAsync(string? userId, string? sessionKey, int count = 6);
    Task<List<TouristPlace>> GetNearbyPlacesAsync(TouristPlace origin, int count = 4);
    Task<List<TouristPlace>> GetComparisonPlacesAsync(IEnumerable<int> ids);
    Task RecalculateRatingAsync(int placeId);
}
