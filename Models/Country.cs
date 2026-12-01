using System.ComponentModel.DataAnnotations;

namespace TripPortal.Models;

/// <summary>
/// Sovereign country belonging to a continent, containing states/regions and tourist destinations.
/// </summary>
public class Country
{
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(3)]
    public string IsoCode { get; set; } = string.Empty;

    [MaxLength(16)]
    public string? FlagEmoji { get; set; }

    [MaxLength(300)]
    public string? FlagImageUrl { get; set; }

    [MaxLength(120)]
    public string? Capital { get; set; }

    [MaxLength(20)]
    public string? CurrencyCode { get; set; }

    [MaxLength(80)]
    public string? CurrencyName { get; set; }

    [MaxLength(120)]
    public string? BestTravelSeason { get; set; }

    [MaxLength(150)]
    public string? Language { get; set; }

    [MaxLength(1200)]
    public string? TouristInfo { get; set; }

    [MaxLength(600)]
    public string? FamousAttractionsSummary { get; set; }

    [MaxLength(300)]
    public string? ImageUrl { get; set; }

    public bool IsFeatured { get; set; }

    public int ContinentId { get; set; }
    public Continent? Continent { get; set; }

    public ICollection<State> States { get; set; } = new List<State>();
    public ICollection<TouristPlace> TouristPlaces { get; set; } = new List<TouristPlace>();
}
