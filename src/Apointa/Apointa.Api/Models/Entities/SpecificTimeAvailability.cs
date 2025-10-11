using System.ComponentModel.DataAnnotations;

namespace Apointa.Api.Models.Entities;

public class SpecificTimeAvailability
{
    [Required]
    [Key]
    public string UserId { get; set; }
    public AppUser AppUser { get; set; }
    [Key]
    public DateOnly Date { get; set; }
    [Key]
    public TimeOnly StartTime { get; set;}
    [Key]
    public TimeOnly EndTime { get; set; }
}