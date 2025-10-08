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
[MapDelete("api/Users/DeleteUserProfile/{userId}")]
public static partial class DeleteUserProfile
{
 
    private static async ValueTask<Results<Ok<Response>,NotFound<Response>>> HandleAsync(AppDbContext context ,IHttpContextAccessor httpContextAccessor,CancellationToken token)
    { 
        var currentuser = httpContextAccessor.HttpContext?.User ?? throw new Exception("User not authenticated");
        var userId = currentuser.FindFirst("sub")?.Value ?? throw new Exception("User not found");
        var user = await context.AppUsers.FirstOrDefaultAsync(x => x.Id == userId, token) ?? throw new Exception("Contact with dev");
        
        context.AppUsers.Remove(user);
      await context.SaveChangesAsync(token);
      return TypedResults.Ok(user.ToResponseDto());
    }
}