using System.ComponentModel.DataAnnotations;

namespace TripPortal.Models;

/// <summary>
/// Geographic continent grouping countries for international tourism discovery.
/// </summary>
public class Continent
{
    public int Id { get; set; }

    [Required]
    [MaxLength(80)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(10)]
    public string Code { get; set; } = string.Empty;

    [MaxLength(600)]
    public string? Description { get; set; }

    [MaxLength(300)]
    public string? ImageUrl { get; set; }

    public int DisplayOrder { get; set; }

    public ICollection<Country> Countries { get; set; } = new List<Country>();
}
