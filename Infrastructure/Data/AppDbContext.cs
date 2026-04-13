using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Resume> Resumes => Set<Resume>();
    public DbSet<Job> Jobs => Set<Job>();
    public DbSet<JobMatch> JobMatches => Set<JobMatch>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // User
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email).IsUnique();

        // Resume → User
        modelBuilder.Entity<Resume>()
            .HasOne(r => r.User)
            .WithMany(u => u.Resumes)
            .HasForeignKey(r => r.UserId);

        // JobMatch → User
        modelBuilder.Entity<JobMatch>()
            .HasOne(m => m.User)
            .WithMany(u => u.JobMatches)
            .HasForeignKey(m => m.UserId);

        // JobMatch → Job
        modelBuilder.Entity<JobMatch>()
            .HasOne(m => m.Job)
            .WithMany(j => j.JobMatches)
            .HasForeignKey(m => m.JobId);

        // Notification → User
        modelBuilder.Entity<Notification>()
            .HasOne(n => n.User)
            .WithMany(u => u.Notifications)
            .HasForeignKey(n => n.UserId);

        // Seed sample jobs
        modelBuilder.Entity<Job>().HasData(
            new Job { Id = 1, Title = "Full Stack Developer", Company = "TechCorp", Location = "Remote",
                Description = "Build web apps", SkillsRequired = "c#,.net,angular,sql,git" },
            new Job { Id = 2, Title = "Frontend Developer", Company = "WebStudio", Location = "Bangalore",
                Description = "Build UI", SkillsRequired = "angular,typescript,html,css,javascript" },
            new Job { Id = 3, Title = "Backend Developer", Company = "DataSoft", Location = "Chennai",
                Description = "API development", SkillsRequired = "c#,.net,sql,rest api,entity framework" },
            new Job { Id = 4, Title = "Python Developer", Company = "AI Labs", Location = "Remote",
                Description = "ML pipelines", SkillsRequired = "python,sql,docker,aws,git" },
            new Job { Id = 5, Title = "DevOps Engineer", Company = "CloudBase", Location = "Hyderabad",
                Description = "CI/CD pipelines", SkillsRequired = "docker,kubernetes,azure,aws,git" }
        );
    }
}