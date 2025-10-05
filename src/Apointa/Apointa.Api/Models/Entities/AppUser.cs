using Microsoft.AspNetCore.Identity;

namespace Apointa.Api.Models.Entities;

public class AppUser 
{
    public int Id { get; set; }
    public required string UserName { get; set; }
    public required string Email { get; set; }
    public required string Phone { get; set; }
    public required string PictureUrl { get; set; }
    public required string FullName { get; set; }
    public required string TimeZone { get; set; }
    
    
    
}