namespace Apointa.Api.Models.Entities;

public class Availability
{
    public required string UserId { get; set; }
    public AppUser AppUser { get; set; }
    public required List<DateTime> DayAndStartTime { get; set; }
    public required List<DateTime> DayAndEndTime { get; set; }
}