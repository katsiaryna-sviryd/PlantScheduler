using System.ComponentModel.DataAnnotations;

namespace PlantScheduler.Models;

public class Plant
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? LatinName { get; set; }

    public byte[]? Picture { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "WaterEveryNDays must be greater than 0")]
    public int WaterEveryNDays { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    // Navigation property
    public ICollection<Watering> Waterings { get; set; } = new List<Watering>();
}
