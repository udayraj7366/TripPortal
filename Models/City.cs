using System.ComponentModel.DataAnnotations;

namespace TripPortal.Models;

/// <summary>
/// City or district within a state/administrative region.
/// </summary>
public class City
{
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(120)]
    public string? District { get; set; }

    [MaxLength(600)]
    public string? Description { get; set; }

    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    [MaxLength(150)]
    public string? NearestRailwayStation { get; set; }

    [MaxLength(150)]
    public string? NearestAirport { get; set; }

    public int StateId { get; set; }
    public State? State { get; set; }

    public ICollection<TouristPlace> TouristPlaces { get; set; } = new List<TouristPlace>();
}
