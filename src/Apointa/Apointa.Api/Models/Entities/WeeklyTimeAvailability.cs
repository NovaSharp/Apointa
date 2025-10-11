using System.ComponentModel.DataAnnotations;

namespace Apointa.Api.Models.Entities;

public class WeeklyTimeAvailability
{
    [Key]
    public required string UserId { get; set; }
    public AppUser AppUser { get; set; }
    [Key]
    public required DayOfWeek DayOfWeek { get; set; }
    [Key]
    public TimeOnly StartTime { get; set; }
    [Key]
    public TimeOnly EndTime { get; set; }
}