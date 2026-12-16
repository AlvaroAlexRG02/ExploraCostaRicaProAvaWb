using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExploraCostaRica.Models.Entities;

public class PlaceOfInterest
{
    [Key]
    public int PlaceId { get; set; }
    public int DestinationId { get; set; }
    public string? ExternalId { get; set; }
    public string Name { get; set; } = null!;
    public string Category { get; set; } = null!;
    public string? Description { get; set; }

    [Column(TypeName = "decimal(9,6)")]
    public decimal Latitude { get; set; }

    [Column(TypeName = "decimal(9,6)")]
    public decimal Longitude { get; set; }

    public int? DistanceMeters { get; set; }
    public string? Url { get; set; }
    public string Source { get; set; } = "OpenStreetMap";
    public bool IsActive { get; set; } = true;
    public DateTime SavedAt { get; set; }
}