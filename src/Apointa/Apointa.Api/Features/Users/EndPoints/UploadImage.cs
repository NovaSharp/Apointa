using System.Security.Claims;
using Apointa.Api.Common.Utility;
using Apointa.Api.Database;
using Apointa.Api.Features.Users.Model;
using Apointa.Api.Features.Users.Utility;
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
        var user = await CheckUser.CheckUserAndReturnUser(httpContextAccessor, context,token);
        if (user is null)
        {
            return TypedResults.NotFound("User not found");
        }
        
        var validateImage = ValidateImage(command.Image);
        if (validateImage != ImageStatus.Success )
        {
            return TypedResults.BadRequest($"{validateImage.ToString()}");
        }

        var uploadsFolder = Path.Combine(env.ContentRootPath, "profile-pictures");
        
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }
            //Change the guid to snowflakeid 
            var UniqueFileName = Guid.NewGuid() + command.Image.FileName;
            var filePath = Path.Combine(uploadsFolder, UniqueFileName);
            await using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await command.Image.CopyToAsync(stream, token);
            }
            string fileUrl = $"https://5248/profile-pictures/{UniqueFileName}";

         
        user.PictureUrl = fileUrl;
        context.AppUsers.Update(user);
        await context.SaveChangesAsync(token);
        return TypedResults.Ok($"Image save Successfully {fileUrl}");
            
    }

    public static  ImageStatus ValidateImage(IFormFile image)
    {
        var AllowedExtension  =new string[]  {".jpg", ".jpeg", ".png" };
        if (!AllowedExtension.Contains(Path.GetExtension(image.FileName).ToLowerInvariant()))
            return ImageStatus.WrongExtension;
        
        if (image.Length > 5000000)
            return ImageStatus.GreaterThan5Mb;
        
        return ImageStatus.Success;
        
    }
}