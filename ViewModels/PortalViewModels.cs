using System.ComponentModel.DataAnnotations;
using TripPortal.Models;

namespace TripPortal.ViewModels;

public record ExploreFilterRequest
{
    public string? Q { get; init; }
    public string? Scope { get; init; } // all, india, bihar, international
    public int? ContinentId { get; init; }
    public int? CountryId { get; init; }
    public int? StateId { get; init; }
    public int? CityId { get; init; }
    public int? CategoryId { get; init; }
    public string? BudgetTier { get; init; }
    public string? Season { get; init; }
    public decimal? MinRating { get; init; }
    public string SortBy { get; init; } = "popular";
    public int Page { get; init; } = 1;
}

public class SearchSuggestionItem
{
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Type { get; set; } = "Destination";
}

public class HomeViewModel
{
    public List<TouristPlace> PopularDestinations { get; set; } = new();
    public List<TouristPlace> IncredibleIndia { get; set; } = new();
    public List<TouristPlace> BiharHighlights { get; set; } = new();
    public List<TouristPlace> WorldDestinations { get; set; } = new();
    public List<Country> PopularCountries { get; set; } = new();
    public List<TouristPlace> TrendingDestinations { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public List<TouristPlace> TopRatedPlaces { get; set; } = new();
    public List<Review> FeaturedReviews { get; set; } = new();
    public List<TouristPlace> RecentlyViewed { get; set; } = new();
    public List<Country> AllCountries { get; set; } = new();
    public int TotalDestinationsCount { get; set; }
    public int TotalCountriesCount { get; set; }
    public int TotalStatesCount { get; set; }
}

public class ExploreViewModel
{
    public ExploreFilterRequest Filter { get; set; } = new();
    public List<TouristPlace> Places { get; set; } = new();
    public int TotalCount { get; set; }
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public List<Continent> Continents { get; set; } = new();
    public List<Country> Countries { get; set; } = new();
    public List<State> States { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
}

public class DestinationDetailsViewModel
{
    public TouristPlace Place { get; set; } = null!;
    public bool IsFavorite { get; set; }
    public List<TouristPlace> NearbyPlaces { get; set; } = new();
    public SubmitReviewInput NewReview { get; set; } = new();
}

public class SubmitReviewInput
{
    public int TouristPlaceId { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; } = 5;

    [Required]
    [MaxLength(140)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(1500)]
    public string Comment { get; set; } = string.Empty;

    public DateTime? VisitDate { get; set; }
}

public class IndiaTourismViewModel
{
    public List<State> IndianStates { get; set; } = new();
    public List<City> IndianCities { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public List<TouristPlace> Places { get; set; } = new();
    public int? SelectedStateId { get; set; }
    public int? SelectedCityId { get; set; }
    public int? SelectedCategoryId { get; set; }
    public string? SelectedBudgetTier { get; set; }
    public string? SearchQuery { get; set; }
}

public class BiharTourismViewModel
{
    public State? BiharState { get; set; }
    public List<City> Districts { get; set; } = new();
    public List<Category> BiharCategories { get; set; } = new();
    public List<TouristPlace> HistoricalPlaces { get; set; } = new();
    public List<TouristPlace> ReligiousPlaces { get; set; } = new();
    public List<TouristPlace> NatureWildlifePlaces { get; set; } = new();
    public List<TouristPlace> PopularPlaces { get; set; } = new();
    public List<TouristPlace> FilteredPlaces { get; set; } = new();
    public int? SelectedDistrictId { get; set; }
    public int? SelectedCategoryId { get; set; }
    public string? SelectedSection { get; set; }
}

public class InternationalTourismViewModel
{
    public List<ContinentGroupViewModel> Continents { get; set; } = new();
    public int? SelectedContinentId { get; set; }
    public int? SelectedCountryId { get; set; }
    public string? SearchQuery { get; set; }
}

public class ContinentGroupViewModel
{
    public Continent Continent { get; set; } = null!;
    public List<CountryCardViewModel> Countries { get; set; } = new();
}

public class CountryCardViewModel
{
    public Country Country { get; set; } = null!;
    public List<TouristPlace> Places { get; set; } = new();
}

public class CompareViewModel
{
    public List<TouristPlace> SelectedPlaces { get; set; } = new();
    public List<TouristPlace> AvailablePlaces { get; set; } = new();
    public int? Id1 { get; set; }
    public int? Id2 { get; set; }
    public int? Id3 { get; set; }
}
