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
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Store the status as text ("Applied", "Interview"...) instead of a number,
        // so the data is readable when you look at the table directly.
        modelBuilder.Entity<JobApplication>()
            .Property(j => j.Status)
            .HasConversion<string>()
            .HasMaxLength(20);
        
        //no two users can have the same email address
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // one user -> many job applications. delete a user, delete their job applications
        modelBuilder.Entity<JobApplication>()
            .HasOne(j => j.User)
            .WithMany(u => u.JobApplications)
            .HasForeignKey(j => j.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}