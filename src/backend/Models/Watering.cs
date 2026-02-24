using System.ComponentModel.DataAnnotations;

namespace PlantScheduler.Models;

public class Watering
{
    public int Id { get; set; }

    [Required]
    public int PlantId { get; set; }

    [Required]
    public DateTime WateringDate { get; set; }

    [MaxLength(1000)]
    public string? Notes { get; set; }

    // Navigation property
    public Plant Plant { get; set; } = null!;
}
