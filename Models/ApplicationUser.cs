using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace TripPortal.Models;

/// <summary>
/// Application user extending ASP.NET Core IdentityUser with travel profile fields.
/// </summary>
public class ApplicationUser : IdentityUser
{
    [Required]
    [MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Bio { get; set; }

    [MaxLength(300)]
    public string? ProfileImageUrl { get; set; }

    [MaxLength(100)]
    public string? Country { get; set; }

    [MaxLength(100)]
    public string? City { get; set; }

    [MaxLength(20)]
    public string PreferredTheme { get; set; } = "light";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    public ICollection<RecentlyViewed> RecentlyViewedPlaces { get; set; } = new List<RecentlyViewed>();
}
