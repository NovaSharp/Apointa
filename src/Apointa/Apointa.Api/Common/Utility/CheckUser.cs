using System.Security.Claims;
using Apointa.Api.Database;
using Apointa.Api.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace Apointa.Api.Common.Utility;

public static class CheckUser
{
 
    public static async Task<AppUser> CheckUserAndReturnUser(IHttpContextAccessor httpContextAccessor,AppDbContext context ,CancellationToken token)
    {
        var currentuser =  httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException("User not authenticated");
        var userId = currentuser.Value ?? throw new Exception("Something went wrong");
        var user = await context.AppUsers.FirstOrDefaultAsync(x => x.Id == userId, token) ;
        return user;
    }
   
}