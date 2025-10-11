using System.Security.Claims;
using Apointa.Api.Database;
using Apointa.Api.Features.Users.Helper;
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
[MapPut("api/users/UploadImage")]
public static partial class UploadImage 
{
    [Validate]
    public partial record UploadImageCommand : IValidationTarget<UploadImageCommand>
    {
        [NotEmpty]
        public required IFormFile Image { get; set; } 
    }
    [DisableAntiForgey]
    private static async ValueTask<Results<Ok<string>,NotFound<string> ,BadRequest<string>>> HandleAsync([FromForm] UploadImageCommand command,AppDbContext context,[FromServices]IHttpContextAccessor httpContextAccessor,[FromServices]IWebHostEnvironment env, CancellationToken token)
    {
        var currentuser =  httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier) ?? throw new Exception("User not authenticated");
        var userId = currentuser?.Value;
        var user = await context.AppUsers.FirstOrDefaultAsync(x => x.Id == userId, token);
        if (user is null)
        {
            return TypedResults.NotFound("User does not exist call the developer");
        }
        
        if (command.Image is null)
        {
            return TypedResults.NotFound("Image not found");
        }

        var validateImage = ValidateImage(command.Image);
        if (validateImage != ImageStatus.Success )
        {
            return TypedResults.BadRequest($"{validateImage.ToString()}");
        }
        string ? fileUrl =null;

        var uploadsFolder = Path.Combine(env.ContentRootPath, "profile-pictures");
        
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }
            //Change the guid to snowflakeid 
            var UniqueFileName = Guid.NewGuid().ToString() + command.Image.FileName;
            var filePath = Path.Combine(uploadsFolder, UniqueFileName);
            await using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await command.Image.CopyToAsync(stream, token);
                fileUrl = $"https://5248/profile-pictures/{UniqueFileName}";
            }

            if (fileUrl is null)
            {
                return TypedResults.BadRequest("something went wrong Try Again");
            }
        user.PictureUrl = fileUrl;
        context.AppUsers.Update(user);
        await context.SaveChangesAsync(token);
        return TypedResults.Ok($"Image save Successfully {fileUrl}");
            
    }

    public static  ImageStatus ValidateImage(IFormFile image)
    {
        var AllowedExtension  =new string[]  {".jpg", ".jpeg", ".png" };
        if (!AllowedExtension.Contains(Path.GetExtension(image.FileName)))
            return ImageStatus.WrongExtension;
        
        if (image.Length > 5000000)
            return ImageStatus.GreaterThan5Mb;
        
        return ImageStatus.Success;
        
    }
}