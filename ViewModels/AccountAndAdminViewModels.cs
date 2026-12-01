using System.ComponentModel.DataAnnotations;
using TripPortal.Models;

namespace TripPortal.ViewModels;

public class RegisterViewModel
{
    [Required]
    [MaxLength(120)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Country { get; set; }

    [MaxLength(100)]
    public string? City { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 6)]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Passwords do not match.")]
    [Display(Name = "Confirm Password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class LoginViewModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Remember me")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}

public class ProfileViewModel
{
    [Required]
    [MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Bio { get; set; }

    [MaxLength(100)]
    public string? Country { get; set; }

    [MaxLength(100)]
    public string? City { get; set; }

    public string PreferredTheme { get; set; } = "light";

    public List<Favorite> Favorites { get; set; } = new();
    public List<Review> Reviews { get; set; } = new();
    public List<TouristPlace> RecentlyViewed { get; set; } = new();
}

public class AdminDashboardViewModel
{
    public int TotalUsers { get; set; }
    public int TotalContinents { get; set; }
    public int TotalCountries { get; set; }
    public int TotalStates { get; set; }
    public int TotalCities { get; set; }
    public int TotalCategories { get; set; }
    public int TotalDestinations { get; set; }
    public int TotalBiharDestinations { get; set; }
    public int TotalReviews { get; set; }
    public int TotalHotels { get; set; }
    public int UnreadMessages { get; set; }
    public int ActiveSubscribers { get; set; }
    public List<TouristPlace> RecentDestinations { get; set; } = new();
    public List<Review> RecentReviews { get; set; } = new();
    public List<ContactMessage> RecentMessages { get; set; } = new();
}

public class DestinationFormViewModel
{
    public int Id { get; set; }

    [Required]
    [MaxLength(160)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(180)]
    public string Slug { get; set; } = string.Empty;

    [MaxLength(220)]
    public string? Tagline { get; set; }

    [Required]
    [MaxLength(500)]
    public string ShortDescription { get; set; } = string.Empty;

    [Required]
    public string FullDescription { get; set; } = string.Empty;

    public string? HistoryAndCulture { get; set; }
    public string? FamousAttractions { get; set; }
    public string? BestTimeToVisit { get; set; }
    public string? OpeningHours { get; set; }
    public string? EntryFee { get; set; }
    public string? AverageWeather { get; set; }
    public string? CurrencyInfo { get; set; }
    public string? LocalFood { get; set; }
    public string? LocalTransportation { get; set; }
    public string? TravelTips { get; set; }
    public string? SafetyInformation { get; set; }
    public decimal? EstimatedBudgetMin { get; set; }
    public decimal? EstimatedBudgetMax { get; set; }
    public string BudgetTier { get; set; } = "Moderate";
    public string CurrencyCode { get; set; } = "INR";
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? MainImageUrl { get; set; }

    public IFormFile? ImageUpload { get; set; }

    public bool IsFeatured { get; set; }
    public bool IsTrending { get; set; }
    public bool IsPopular { get; set; } = true;
    public bool IsBiharSpecial { get; set; }
    public string? BiharSection { get; set; }
    public int PopularityScore { get; set; } = 80;

    [Required]
    public int CountryId { get; set; }
    public int? StateId { get; set; }
    public int? CityId { get; set; }

    [Required]
    public int CategoryId { get; set; }

    public List<Country> Countries { get; set; } = new();
    public List<State> States { get; set; } = new();
    public List<City> Cities { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
}
