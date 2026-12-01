using System.ComponentModel.DataAnnotations;

namespace TripPortal.Models;

/// <summary>
/// Gallery photograph associated with a TouristPlace.
/// </summary>
public class DestinationImage
{
    public int Id { get; set; }

    public int TouristPlaceId { get; set; }
    public TouristPlace? TouristPlace { get; set; }

    [Required]
    [MaxLength(350)]
    public string ImageUrl { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Caption { get; set; }

    [MaxLength(200)]
    public string? AltText { get; set; }

    public bool IsPrimary { get; set; }
    public int DisplayOrder { get; set; }
}
