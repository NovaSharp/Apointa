namespace Apointa.Api.Features.Users.Model;

public static class Mapping
{
    public static Response ToResponseDto(this Models.Entities.AppUser user) => new(user.Id, user.Email, user.UserName, false);
    public static AppUserDTO ToAppUserDto(this Models.Entities.AppUser user) => new(user.Id, user.Email, user.UserName ,
        user.FullName,user.Phone,user.PictureUrl,user.TimeZone);
}