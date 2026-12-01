using System.ComponentModel.DataAnnotations;

namespace TripPortal.Models;

/// <summary>
/// State, union territory, or administrative region belonging to a country (e.g., Bihar belongs to India).
/// </summary>
public class State
{
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(10)]
    public string? Code { get; set; }

    public bool IsUnionTerritory { get; set; }

    [MaxLength(120)]
    public string? Capital { get; set; }

    [MaxLength(1200)]
    public string? Description { get; set; }

    [MaxLength(120)]
    public string? BestSeason { get; set; }

    [MaxLength(300)]
    public string? ImageUrl { get; set; }

    public bool IsFeatured { get; set; }

    public int CountryId { get; set; }
    public Country? Country { get; set; }

    public ICollection<City> Cities { get; set; } = new List<City>();
    public ICollection<TouristPlace> TouristPlaces { get; set; } = new List<TouristPlace>();
}
