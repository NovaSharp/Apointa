namespace Apointa.Api.Features.Availabilities.Model;

public record WeeklyAvailabilityResponse(string UserId ,DayOfWeek DayOfWeek,TimeOnly StartTime , TimeOnly EndTime );