using System.ComponentModel.DataAnnotations;

namespace TripPortal.Models;

/// <summary>
/// Newsletter subscription record stored in SQL Server.
/// </summary>
public class NewsletterSubscriber
{
    public int Id { get; set; }

    [Required]
    [EmailAddress]
    [MaxLength(180)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(120)]
    public string? Name { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime SubscribedAt { get; set; } = DateTime.UtcNow;
}
