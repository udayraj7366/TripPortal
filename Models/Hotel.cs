using System.ComponentModel.DataAnnotations;

namespace TripPortal.Models;

/// <summary>
/// Accommodation / hotel near or inside a tourist destination.
/// </summary>
public class Hotel
{
    public int Id { get; set; }

    public int TouristPlaceId { get; set; }
    public TouristPlace? TouristPlace { get; set; }

    [Required]
    [MaxLength(160)]
    public string Name { get; set; } = string.Empty;

    [Range(1, 5)]
    public int StarRating { get; set; } = 3;

    [MaxLength(300)]
    public string? Address { get; set; }

    [MaxLength(100)]
    public string? PriceRange { get; set; }

    [MaxLength(10)]
    public string CurrencyCode { get; set; } = "INR";

    [MaxLength(400)]
    public string? Amenities { get; set; }

    [MaxLength(250)]
    public string? BookingInfo { get; set; }

    [MaxLength(40)]
    public string? ContactPhone { get; set; }

    [MaxLength(300)]
    public string? WebsiteUrl { get; set; }

    [MaxLength(350)]
    public string? ImageUrl { get; set; }
}
