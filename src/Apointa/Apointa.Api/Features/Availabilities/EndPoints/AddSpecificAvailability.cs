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
using Microsoft.EntityFrameworkCore;

namespace Apointa.Api.Features.Availabilities.EndPoints;

[Handler]
[MapPost("api/availabilities/AddSpecificAvailability")]
[Authorize]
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

        private static void AdditionalValidations(ValidationResult errors, AddSpecificAvailabilityCommand target)
        {
            if (target.Date < DateOnly.FromDateTime(DateTime.Now))
            {
                errors.Add(new ValidationError()
                {
                    PropertyName =nameof(target.Date),
                    ErrorMessage = "Date is less than the current date"
                });
            }
            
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
    private static async ValueTask<Results<Ok<SpecificAvailabilityResponse> ,NotFound<string> ,BadRequest<string>>> HandleAsync(AddSpecificAvailabilityCommand command ,AppDbContext context ,IHttpContextAccessor httpContextAccessor, CancellationToken token)
    {
        var user =await CheckUser.CheckUserAndReturnUser(httpContextAccessor, context ,token);
        if (user == null)
        {
            return TypedResults.NotFound("Cant Find User");
        }

      
      
        
        var specificTime =await TryAddSpecificAvailabilityAsync(command ,context,user.Id,token);
        if (specificTime is null)
        {
            return TypedResults.NotFound("overLap Time");
        }

        return TypedResults.Ok(specificTime.ToSpecificDto());
    }

    private static async ValueTask<SpecificTimeAvailability> TryAddSpecificAvailabilityAsync(AddSpecificAvailabilityCommand command ,AppDbContext context ,string userId , CancellationToken token)
    {
        var Availability = new SpecificTimeAvailability()
        {
            UserId = userId,
            Date = command.Date,
            StartTime = command.StartTime,
            EndTime = command.EndTime,
        };
        var conflict =  context.SpecificTimeAvailabilities.Select(x => x.UserId == userId && x.Date == command.Date &&
           ((command.StartTime < x.EndTime && command.EndTime > x.EndTime) || 
           (command.StartTime < x.StartTime && command.EndTime > x.StartTime) || 
           (command.StartTime >= x.StartTime && command.EndTime <= x.EndTime)
           ));
        if (await conflict.AnyAsync(x => x == true, token))
        {
            return null;
        }
        await context.SpecificTimeAvailabilities.AddAsync(Availability, token);
        await context.SaveChangesAsync(token);
        return Availability;
        
    }
}