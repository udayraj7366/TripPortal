using System.ComponentModel.DataAnnotations;

namespace TripPortal.Models;

/// <summary>
/// Tracks recently viewed destinations per authenticated user or anonymous session.
/// </summary>
public class RecentlyViewed
{
    public int Id { get; set; }

    public int TouristPlaceId { get; set; }
    public TouristPlace? TouristPlace { get; set; }

    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }

    [MaxLength(100)]
    public string? SessionKey { get; set; }

    public DateTime ViewedAt { get; set; } = DateTime.UtcNow;
}
