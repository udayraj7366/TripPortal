using System.ComponentModel.DataAnnotations;

namespace TripPortal.Models;

/// <summary>
/// Travel category such as Buddhist Tourism, Historical Places, Waterfalls, Wildlife, Beaches, etc.
/// </summary>
public class Category
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(110)]
    public string Slug { get; set; } = string.Empty;

    [MaxLength(60)]
    public string IconClass { get; set; } = "bi-compass";

    [MaxLength(400)]
    public string? Description { get; set; }

    [MaxLength(30)]
    public string BannerColor { get; set; } = "#0EA5E9";

    public bool IsBiharCategory { get; set; }

    public int DisplayOrder { get; set; }

    public ICollection<TouristPlace> TouristPlaces { get; set; } = new List<TouristPlace>();
}
