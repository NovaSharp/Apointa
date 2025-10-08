using Apointa.Api.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Apointa.Api.Database;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AppUser> AppUsers { get; set; }
    public DbSet<Availability>  Availabilities { get; set; }
   
}