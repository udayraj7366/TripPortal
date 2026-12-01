using System.ComponentModel.DataAnnotations;

namespace TripPortal.Models;

/// <summary>
/// User-submitted review and 1-5 rating for a tourist destination.
/// </summary>
public class Review
{
    public int Id { get; set; }

    public int TouristPlaceId { get; set; }
    public TouristPlace? TouristPlace { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; } = 5;

    [Required]
    [MaxLength(140)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(1500)]
    public string Comment { get; set; } = string.Empty;

    public DateTime? VisitDate { get; set; }

    public bool IsApproved { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
