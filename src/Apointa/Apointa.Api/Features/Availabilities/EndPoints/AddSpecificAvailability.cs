using System.Security.Claims;
using Apointa.Api.Database;
using Apointa.Api.Features.Availabilities.Model;
using Apointa.Api.Models.Entities;
using Immediate.Apis.Shared;
using Immediate.Handlers.Shared;
using Immediate.Validations.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Apointa.Api.Features.Availabilities.EndPoints;

[Handler]
[MapPost("api/availabilities/AddSpecificAvailability")]
public static partial class AddSpecificAvailability 
{
    [Validate]
    public partial record AddSpecificAvailabilityCommand : IValidationTarget<AddSpecificAvailabilityCommand>
    {
        [NotEmpty]
        public required DateOnly Date { get; set;}
        [NotEmpty]
        public required TimeOnly StartTime { get; set;}
        [NotEmpty]
        public required TimeOnly EndTime { get; set;}
        
        
    }
    private static async ValueTask<Results<Ok<SpecificAvailabilityResponse> ,NotFound<string> ,BadRequest<string>>> HandleAsync(AddSpecificAvailabilityCommand command ,AppDbContext context ,IHttpContextAccessor httpContextAccessor, CancellationToken token)
    {
        var currentuser =  httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier) ?? throw new Exception("User not authenticated");
        var userId = currentuser.Value;
        if (userId is null)
        {
            return TypedResults.NotFound("Cant Find user id");
        }
        var user = await context.AppUsers.FirstOrDefaultAsync(x => x.Id == userId, token) ;
        if (user is null)
        {
            return TypedResults.NotFound("call the Developer");
        }

        if (command.Date < DateOnly.FromDateTime(DateTime.Now))
        {
             return TypedResults.BadRequest("cant select Old Date");            
        }
        if (command.StartTime > command.EndTime)
        {
            return TypedResults.BadRequest("Start time is greater than end time");
        }
        
        var specificTime =await specificTimeavailability(command ,context,userId ,token);
        if (specificTime is null)
        {
            return TypedResults.NotFound("overLap Time");
        }

        return TypedResults.Ok(specificTime.ToSpecificDto());
    }

    private static async ValueTask<SpecificTimeAvailability> specificTimeavailability(AddSpecificAvailabilityCommand command ,AppDbContext context ,string userId , CancellationToken token)
    {
        var Availability = new SpecificTimeAvailability()
        {
            UserId = userId,
            Date = command.Date,
            StartTime = command.StartTime,
            EndTime = command.EndTime,
        };
        var conflict = context.SpecificTimeAvailabilities
        .Select(x => x.UserId == userId && x.Date == command.Date && 
        (command.StartTime < x.EndTime && command.EndTime > x.EndTime) || 
        (command.StartTime < x.StartTime && command.EndTime > x.StartTime) || 
        (command.StartTime >= x.StartTime && command.EndTime <= x.EndTime));
        if (await conflict.AnyAsync(x => x == true, token))
        {
            return null;
        }
        await context.SpecificTimeAvailabilities.AddAsync(Availability, token);
        await context.SaveChangesAsync(token);
        return Availability;
        
    }
}