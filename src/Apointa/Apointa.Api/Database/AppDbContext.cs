using Apointa.Api.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Apointa.Api.Database;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<AppUser> AppUsers { get; set; }
    public DbSet<WeeklyTimeAvailability>  WeeklyTimeAvailabilities { get; set; }
    public DbSet<SpecificTimeAvailability> SpecificTimeAvailabilities { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<WeeklyTimeAvailability>().HasKey(p => new { p.UserId, p.DayOfWeek, p.StartTime,p.EndTime});
        modelBuilder.Entity<WeeklyTimeAvailability>().HasOne(x => x.AppUser).WithMany().HasForeignKey(x => x.UserId);
       
        
        modelBuilder.Entity<SpecificTimeAvailability>().HasKey(p => new { p.UserId, p.Date, p.StartTime,p.EndTime});
        modelBuilder.Entity<SpecificTimeAvailability>().HasOne(x => x.AppUser).WithMany().HasForeignKey(x => x.UserId);

    }
}

