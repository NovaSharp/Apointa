using Apointa.Api.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Apointa.Api.Database;

public class AppDbContext : DbContext
{
    public DbSet<AppUser> AppUsers { get; set; }
}