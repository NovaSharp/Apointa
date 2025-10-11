namespace Apointa.Api.Features.Availabilities.Model;

public record SpecificAvailabilityResponse(string UserId, DateOnly Date, TimeOnly StartTime, TimeOnly EndTime);
