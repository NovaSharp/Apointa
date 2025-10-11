namespace Apointa.Api.Features.Availabilities.Model;

public static class Mapping
{
    public static WeeklyAvailabilityResponse ToWeeklyDto(this Api.Models.Entities.WeeklyTimeAvailability weeklyTimeAvailability ) =>
        new(weeklyTimeAvailability.UserId, weeklyTimeAvailability.DayOfWeek ,weeklyTimeAvailability.StartTime, weeklyTimeAvailability.EndTime);
    public static SpecificAvailabilityResponse ToSpecificDto(this Api.Models.Entities.SpecificTimeAvailability specificTimeAvailability) => 
        new(specificTimeAvailability.UserId,specificTimeAvailability.Date, specificTimeAvailability.StartTime, specificTimeAvailability.EndTime);
}