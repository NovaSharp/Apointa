using Apointa.Api.Database;
using Apointa.Api.Features.Users.Model;
using Apointa.Api.Models.Entities;
using Immediate.Apis.Shared;
using Immediate.Handlers.Shared;
using Immediate.Validations.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Apointa.Api.Features.Users.EndPoints;

//We USE auth0 for SignUp and this For Additional information
[Handler]
[Authorize]
[MapPost("api/Users/CreateUserProfile/{Token}")]
public static partial class CreateUserProfile 
{
    [Validate]
    public sealed partial record Command : IValidationTarget<Command>
    {
        [Validate]
        public sealed partial record Commandbody() : IValidationTarget<Commandbody>
        {
        [NotEmpty]
        public  required string FullName{get; set;}
        
        public string? Phone {get; set;}
        public IFormFile? Image {get; set;}
        public required string TimeZone {get; set;}
        }
        [FromRoute]
        public required string Token {get; set;}
        [FromBody]
        public required Commandbody CommandBody  { get; init; }
    }
    
    private static async  ValueTask<Ok<Response>> HandleAsync(Command  command, AppDbContext context,IHttpContextAccessor httpContextAccessor,IWebHostEnvironment env, CancellationToken token)
    {
        var currentuser = httpContextAccessor.HttpContext?.User ?? throw new Exception("User not authenticated");
        var userId = currentuser.FindFirst("sub")?.Value ?? throw new Exception("User not found");
        var email = currentuser.FindFirst("email")?.Value ?? throw new Exception("Email not found");    
        var userName = currentuser.FindFirst("name")?.Value ?? throw new Exception("UserName not found");
        string ? fileUrl =null;
        if (command.CommandBody.Image is not null)
        { 
            var uploadsFolder = Path.Combine(env.ContentRootPath, "profile-pictures");
        
        if (!Directory.Exists(uploadsFolder))
        {
            Directory.CreateDirectory(uploadsFolder);
        }
        
        var filePath = Path.Combine(uploadsFolder, command.CommandBody.Image.FileName);
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await command.CommandBody.Image.CopyToAsync(stream, token);
             fileUrl = $"https://5248/profile-pictures/{command.CommandBody.Image.FileName}";
        }
        }

        var user = new AppUser()
        {
            Id = userId,
            Email = email,
            UserName = userName,
            FullName = command.CommandBody.FullName,
            Phone = command.CommandBody.Phone,
            TimeZone = command.CommandBody.TimeZone,
            PictureUrl = fileUrl,
        };
        await context.AppUsers.AddAsync(user,token);
        await context.SaveChangesAsync(token);
        return TypedResults.Ok(user.ToResponseDto());
    }
}