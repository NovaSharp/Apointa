namespace Apointa.Api.Models.Entities;

public class AppUser 
{
    public string Id { get; set; }
    public required string UserName { get; set; }
    public required string FullName { get; set; }
    public required string Email { get; set; }
    public string? Phone { get; set; }
    public string?  PictureUrl { get; set; }
    public required string TimeZone { get; set; }
    
    
    
}