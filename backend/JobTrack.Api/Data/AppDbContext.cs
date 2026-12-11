using JobTrack.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace JobTrack.Api.Data;

// The DbContext is your connection to the database.
// Each DbSet<T> represents one table.
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<JobApplication> JobApplications => Set<JobApplication>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Store the status as text ("Applied", "Interview"...) instead of a number,
        // so the data is readable when you look at the table directly.
        modelBuilder.Entity<JobApplication>()
            .Property(j => j.Status)
            .HasConversion<string>()
            .HasMaxLength(20);
    }
}