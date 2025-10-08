using Apointa.Api.Database;
using Apointa.Api.Features.Users.Model;
using Immediate.Apis.Shared;
using Immediate.Handlers.Shared;
using Immediate.Validations.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Apointa.Api.Features.Users.EndPoints;
[Handler]
[Authorize]
[MapPut("api/Users/UpdateUserProfile/{userId}")]
public static partial class UpdateUserProfile
{
    [Validate]
    public sealed partial record Query : IValidationTarget<Query>
    {
     
            // Email And UserName maybe we let the user Dont Change it//
            [NotEmpty]
            public required string Email { get; init; }
            [NotEmpty]
            public required string UserName { get; init; }
            
            [NotEmpty]
            public  required string FullName{get; set;}
        
            public string? Phone {get; set;}
            public IFormFile? Image {get; set;}
            [NotEmpty]
            public required string TimeZone {get; set;}
         
        }
        
    
    private  static async  ValueTask<Results<Ok<Response>,NotFound<Response>>> HandleAsync(Query query ,IHttpContextAccessor httpContextAccessor,AppDbContext context, CancellationToken token)
    {
        
        var currentuser = httpContextAccessor.HttpContext?.User ?? throw new Exception("User not authenticated");
        var userId = currentuser.FindFirst("sub")?.Value ?? throw new Exception("User not found");
        var user = await context.AppUsers.FirstOrDefaultAsync(x => x.Id == userId, token) ?? throw new Exception("Contact with dev");
       
        user.Email = query.Email;
        user.UserName = query.UserName;
        user.FullName = query.FullName;
        user.Phone = query.Phone;
        user.TimeZone = query.TimeZone;
        
        context.AppUsers.Update(user);
        await context.SaveChangesAsync(token);
        
        return TypedResults.Ok(user.ToResponseDto());
    }
}