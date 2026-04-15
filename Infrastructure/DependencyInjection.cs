using Application.Services;

using Application.Services.Interfaces;
using Domain.Interfaces;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration config)
    {
        // ─── Database ─────────────────────────────────────────────────────────
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(config.GetConnectionString("DefaultConnection")));

        // ─── Repositories ─────────────────────────────────────────────────────
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IResumeRepository, ResumeRepository>();
        services.AddScoped<IJobRepository, JobRepository>();
        services.AddScoped<IAuthService, AuthService>(); 
        services.AddScoped<IJobMatchRepository, JobMatchRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();

        // ─── Application Services ─────────────────────────────────────────────
        services.AddScoped<IResumeService, ResumeParserService>();
        services.AddScoped<IJobService, JobService>();
        services.AddScoped<IMatchingService, JobMatchingService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IResumeTailorService, ResumeTailorService>(); // ← this line

        return services;
    }
}