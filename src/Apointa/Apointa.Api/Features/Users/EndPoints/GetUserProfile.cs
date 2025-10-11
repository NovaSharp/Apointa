using System.Security.Claims;
using Apointa.Api.Database;
using Apointa.Api.Features.Users.Model;
using Immediate.Apis.Shared;
using Immediate.Handlers.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Apointa.Api.Features.Users.EndPoints;

[Handler]
[Authorize]
[MapGet("api/Users/GetUserProfile")]

public static partial class GetUserProfile
{
    
    private static async ValueTask<Results<Ok<AppUserDTO> ,NotFound<string>>> HandleAsync(object _, [FromServices]AppDbContext context ,[FromServices]IHttpContextAccessor httpContextAccessor, CancellationToken token)
    {
        var currentuser =  httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier) ?? throw new Exception("User not authenticated");
        var userId = currentuser.Value;
        if (userId is null)
        {
            return TypedResults.NotFound("Cant Find user id");
        }
        var user = await context.AppUsers.FirstOrDefaultAsync(x => x.Id == userId, token) ?? throw new Exception("Contact with dev");
        if (user is null)
        {
            return TypedResults.NotFound("call the Developer");
        }
       
        return TypedResults.Ok(user.ToAppUserDto());
        
        
    }
}