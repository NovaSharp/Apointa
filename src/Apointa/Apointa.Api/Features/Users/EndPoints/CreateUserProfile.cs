using System.Security.Claims;
using Apointa.Api.Database;
using Apointa.Api.Features.Users.Model;
using Apointa.Api.Models.Entities;
using Auth0.ManagementApi.Models;
using Immediate.Apis.Shared;
using Immediate.Handlers.Shared;
using Immediate.Validations.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Apointa.Api.Features.Users.EndPoints;

//We USE auth0 for SignUp and this For Additional information
[Handler]
[Authorize]
[MapPost("api/Users/CreateUserProfile")]
public static partial class CreateUserProfile 
{
    [Validate]
    public sealed partial record CreateUserProfileCommand : IValidationTarget<CreateUserProfileCommand>
    {
            //Image null For now
        [NotEmpty]
        public required string Email { get; set; }
        [NotEmpty]
        public required string Username { get; set; }
        [NotEmpty]
        public  required string FullName{get; set;}
        public string? Phone {get; set;}
        public required string TimeZone {get; set;}
        

        
   
    }
    
    private static async  ValueTask<Results<Ok<Response>, NotFound<string>,BadRequest<string>>> HandleAsync(CreateUserProfileCommand  createUserProfileCommand,[FromServices] AppDbContext context,[FromServices]IHttpContextAccessor httpContextAccessor, CancellationToken token)
    {
        //Remove Exception 
        var currentuser =  httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException("User not authenticated");
        var userId = currentuser?.Value;
        if (userId is null)
        {
            return TypedResults.NotFound("User not found");
            
        }
        var IsUserExist = await context.AppUsers.AnyAsync(x => x.Id == userId,  token);
        if (IsUserExist)
        {
            return TypedResults.BadRequest("User already exist");
        }
        
        

        var user = new AppUser()
        {
            Id = userId,
            Email = createUserProfileCommand.Email,
            UserName = createUserProfileCommand.Username,
            FullName = createUserProfileCommand.FullName,
            Phone = createUserProfileCommand.Phone,
            TimeZone = createUserProfileCommand.TimeZone,
        };
        await context.AppUsers.AddAsync(user,token);
        await context.SaveChangesAsync(token);
        return TypedResults.Ok(user.ToResponseDto());
    }
}