using System.ComponentModel.DataAnnotations;

namespace TripPortal.Models;

/// <summary>
/// Point of interest or landmark within a tourist destination.
/// </summary>
public class Attraction
{
    public int Id { get; set; }

    public int TouristPlaceId { get; set; }
    public TouristPlace? TouristPlace { get; set; }

    [Required]
    [MaxLength(160)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(80)]
    public string? Type { get; set; }

    [MaxLength(800)]
    public string? Description { get; set; }

    [MaxLength(180)]
    public string? OpeningHours { get; set; }

    [MaxLength(180)]
    public string? EntryFee { get; set; }

    [MaxLength(120)]
    public string? BestTime { get; set; }

    [MaxLength(350)]
    public string? ImageUrl { get; set; }
}
