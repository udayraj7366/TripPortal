namespace TripPortal.Models;

/// <summary>
/// Bookmark / favorite relation between an ApplicationUser and a TouristPlace.
/// </summary>
public class Favorite
{
    public int Id { get; set; }

    public int TouristPlaceId { get; set; }
    public TouristPlace? TouristPlace { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
