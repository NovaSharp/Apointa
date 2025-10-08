namespace Apointa.Api.Features.Users.Model;

public  record Response(string? Id, string? Email, string? UserName, bool IsError);
