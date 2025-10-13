using System.ComponentModel;
using System.Security.Claims;
using Apointa.Api.Common.Utility;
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
[MapPost("api/availabilities/AddWeeklyAvailability")]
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
        private static void AdditionalValidations(ValidationResult errors, AddWeeklyAvailabilityCommand target)
        {
            
            if (target.StartTime > target.EndTime)
            {
                errors.Add(new ValidationError()
                {
                    PropertyName =$"{nameof(target.StartTime)} &&  {nameof(target.EndTime)}",
                    ErrorMessage = "Start time is greater than end time"
                });
            }
            
        }
    }
    private static async ValueTask<Results<BadRequest<string> , Ok<WeeklyAvailabilityResponse> , NotFound<string>>> HandleAsync(AddWeeklyAvailabilityCommand addWeeklyAvailabilityCommand,    [FromServices]AppDbContext context ,    [FromServices]IHttpContextAccessor httpContextAccessor, CancellationToken token)
    {
        var user = await CheckUser.CheckUserAndReturnUser(httpContextAccessor, context, token);
        if (user is null)
        {
            return TypedResults.NotFound("User not found");
        }
       

        var weeklyResult = await TryAddWeeklyAvailabilityAsync(addWeeklyAvailabilityCommand , context,user.Id,token);
            if (weeklyResult is null)
            {
                return TypedResults.BadRequest("OverLap Time");
            }
            return TypedResults.Ok(weeklyResult.ToWeeklyDto());
            
      
    }

    private static async ValueTask<WeeklyTimeAvailability> TryAddWeeklyAvailabilityAsync(AddWeeklyAvailabilityCommand command,AppDbContext context ,string userId ,CancellationToken token)
    {
        
        var availability = new WeeklyTimeAvailability()
        {
            DayOfWeek = command.DayOfWeek,
            StartTime = command.StartTime,
            EndTime = command.EndTime,
            UserId = userId,
        }; 
      var conflict =  context.WeeklyTimeAvailabilities.Select(x => x.UserId == userId && x.DayOfWeek == command.DayOfWeek &&
           ((command.StartTime < x.EndTime && command.EndTime > x.EndTime) || 
           (command.StartTime < x.StartTime && command.EndTime > x.StartTime) || 
           (command.StartTime >= x.StartTime && command.EndTime <= x.EndTime)
           ));
        
        if (await conflict.AnyAsync(x => x == true,token))
        {
               return null;
        }
        await context.WeeklyTimeAvailabilities.AddAsync(availability, token);
        await  context.SaveChangesAsync(token);
        return availability;
        
    }

    
    
}