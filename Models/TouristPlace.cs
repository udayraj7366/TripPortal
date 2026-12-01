using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TripPortal.Models;

/// <summary>
/// Core tourist destination entity linked to Country, optional State and City, and Category.
/// </summary>
public class TouristPlace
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

    [MaxLength(1200)]
    public string? FamousAttractions { get; set; }

    [MaxLength(160)]
    public string? BestTimeToVisit { get; set; }

    /// <summary>
    /// Verified opening hours only; null if unverified or varies seasonally.
    /// </summary>
    [MaxLength(200)]
    public string? OpeningHours { get; set; }

    /// <summary>
    /// Verified entry fee only; null if unverified or variable.
    /// </summary>
    [MaxLength(200)]
    public string? EntryFee { get; set; }

    [MaxLength(220)]
    public string? AverageWeather { get; set; }

    [MaxLength(150)]
    public string? CurrencyInfo { get; set; }

    [MaxLength(800)]
    public string? LocalFood { get; set; }

    [MaxLength(800)]
    public string? LocalTransportation { get; set; }

    [MaxLength(1000)]
    public string? TravelTips { get; set; }

    [MaxLength(800)]
    public string? SafetyInformation { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal? EstimatedBudgetMin { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal? EstimatedBudgetMax { get; set; }

    /// <summary>
    /// Budget tier: Budget, Moderate, or Luxury.
    /// </summary>
    [MaxLength(30)]
    public string BudgetTier { get; set; } = "Moderate";

    [MaxLength(10)]
    public string CurrencyCode { get; set; } = "INR";

    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    [MaxLength(350)]
    public string? MainImageUrl { get; set; }

    public bool IsFeatured { get; set; }
    public bool IsTrending { get; set; }
    public bool IsPopular { get; set; }
    public bool IsBiharSpecial { get; set; }

    /// <summary>
    /// Optional Bihar sub-section tag: Historical, Religious, Nature, Popular.
    /// </summary>
    [MaxLength(40)]
    public string? BiharSection { get; set; }

    public int PopularityScore { get; set; }
    public int ViewCount { get; set; }

    [Column(TypeName = "decimal(3,2)")]
    public decimal AverageRating { get; set; }

    public int ReviewCount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public int CountryId { get; set; }
    public Country? Country { get; set; }

    public int? StateId { get; set; }
    public State? State { get; set; }

    public int? CityId { get; set; }
    public City? City { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public ICollection<DestinationImage> Images { get; set; } = new List<DestinationImage>();
    public ICollection<Attraction> Attractions { get; set; } = new List<Attraction>();
    public ICollection<Hotel> Hotels { get; set; } = new List<Hotel>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    public ICollection<RecentlyViewed> RecentlyViewedEntries { get; set; } = new List<RecentlyViewed>();
}
