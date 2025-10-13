using System.Security.Claims;
using Apointa.Api.Common.Utility;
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
        
        var user = await CheckUser.CheckUserAndReturnUser(httpContextAccessor, context,token);
        if (user is null)
        {
            return TypedResults.NotFound("User not found");
        }
       
        return TypedResults.Ok(user.ToAppUserDto());
        
        
    }
}