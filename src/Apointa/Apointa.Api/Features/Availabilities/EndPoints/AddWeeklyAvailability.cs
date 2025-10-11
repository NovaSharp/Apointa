using System.ComponentModel;
using System.Security.Claims;
using Apointa.Api.Database;
using Apointa.Api.Features.Availabilities.Model;
using Apointa.Api.Models.Entities;
using Immediate.Apis.Shared;
using Immediate.Handlers.Shared;
using Immediate.Validations.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Apointa.Api.Features.Availabilities.EndPoints;

[Handler]
[Authorize]
[MapPost("api/availabilities/AddAvailability")]
public static partial class AddWeeklyAvailability
{
    [Validate]
    public partial record AddWeeklyAvailabilityCommand : IValidationTarget<AddWeeklyAvailabilityCommand>
    {
        [NotEmpty]
        public required DayOfWeek DayOfWeek { get; init; }
        [NotEmpty]
        public required TimeOnly StartTime { get; init; }
        [NotEmpty]
        public required TimeOnly EndTime { get; init; }
   
    }
    private static async ValueTask<Results<BadRequest<string> , Ok<WeeklyAvailabilityResponse> , NotFound<string>>> HandleAsync(AddWeeklyAvailabilityCommand addWeeklyAvailabilityCommand,    [FromServices]AppDbContext context ,    [FromServices]IHttpContextAccessor httpContextAccessor, CancellationToken token)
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

        if (addWeeklyAvailabilityCommand.EndTime < addWeeklyAvailabilityCommand.StartTime)
        {
            return TypedResults.BadRequest("Start time cannot be earlier than end time");
        }

        var weeklyResult = await weeklyTimeavAailability(addWeeklyAvailabilityCommand , context,userId,token);
            if (weeklyResult is null)
            {
                return TypedResults.BadRequest("OverLap Time");
            }
            return TypedResults.Ok(weeklyResult.ToWeeklyDto());
            
      
    }

    private static async ValueTask<WeeklyTimeAvailability> weeklyTimeavAailability(AddWeeklyAvailabilityCommand command,AppDbContext context ,string userId ,CancellationToken token)
    {
        
        var availability = new WeeklyTimeAvailability()
        {
            DayOfWeek = command.DayOfWeek,
            StartTime = command.StartTime,
            EndTime = command.EndTime,
            UserId = userId,
        }; 
      var conflict =  context.WeeklyTimeAvailabilities.Select(x => x.UserId == userId && x.DayOfWeek == command.DayOfWeek &&
           (command.StartTime < x.EndTime && command.EndTime > x.EndTime) || 
           (command.StartTime < x.StartTime && command.EndTime > x.StartTime) || 
           (command.StartTime >= x.StartTime && command.EndTime <= x.EndTime)
           );
        
        if (await conflict.AnyAsync(x => x == true,token))
        {
               return null;
        }
        await context.WeeklyTimeAvailabilities.AddAsync(availability, token);
        await  context.SaveChangesAsync(token);
        return availability;
        
    }

    
    
}