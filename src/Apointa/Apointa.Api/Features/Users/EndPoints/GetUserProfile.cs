using Apointa.Api.Database;
using Apointa.Api.Features.Users.Model;
using Immediate.Handlers.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Apointa.Api.Features.Users.EndPoints;

[Handler]
[Authorize]

public static partial class GetUserProfile
{
    
    private static async ValueTask<Ok<AppUserDTO>> HandleAsync(AppDbContext context ,IHttpContextAccessor httpContextAccessor, CancellationToken token)
    {
        var currentuser = httpContextAccessor.HttpContext?.User ?? throw new Exception("User not authenticated");
        var userId = currentuser.FindFirst("sub")?.Value ?? throw new Exception("User not found");
        var user = await context.AppUsers.FirstOrDefaultAsync(x => x.Id == userId, token) ?? throw new Exception("Contact with dev");
       
        return TypedResults.Ok(user.ToAppUserDto());
        
        
    }
}