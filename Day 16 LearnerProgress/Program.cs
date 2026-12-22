using Day_16_LearnerProgress.Data;
using Day_16_LearnerProgress.Models;
using Day_16_LearnerProgress.Repositories;
using Day_16_LearnerProgress.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Day_16_LearnerProgress;

internal static class Program
{
    private const string DefaultConnectionString = "Server=(localdb)\\MSSQLLocalDB;Database=LearnerProgress;Trusted_Connection=True;TrustServerCertificate=True";

    private static async Task Main(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("LEARNERPROGRESS_SQLSERVER_CONNECTION")
            ?? DefaultConnectionString;

        var builder = Host.CreateApplicationBuilder(args);
        builder.Logging.AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.Information);
        builder.Services.AddDbContext<LearnerProgressDbContext>(options =>
        {
            options.UseSqlServer(connectionString)
                .UseLazyLoadingProxies()
                .EnableDetailedErrors();
            options.LogTo(Console.WriteLine, LogLevel.Information);
        });
        builder.Services.AddScoped<ILearnerProgressRepository, EfLearnerProgressRepository>();
        builder.Services.AddScoped<IAdoLearnerProgressReader>(_ => new AdoLearnerProgressReader(connectionString));
        builder.Services.AddScoped<LearnerProgressService>();

        using var host = builder.Build();
        await using var scope = host.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<LearnerProgressDbContext>();
        await dbContext.Database.MigrateAsync();
        await SeedSampleDataAsync(dbContext);
        dbContext.ChangeTracker.Clear();

        var service = scope.ServiceProvider.GetRequiredService<LearnerProgressService>();
        await service.RunDemoAsync();
    }

    private static async Task SeedSampleDataAsync(LearnerProgressDbContext dbContext)
    {
        if (await dbContext.Learners.AnyAsync())
        {
            return;
        }

        var learners = new[]
        {
            new Learner { FullName = "Avery Morgan", Email = "avery.morgan@example.invalid", CreatedUtc = DateTime.UtcNow },
            new Learner { FullName = "Jordan Lee", Email = "jordan.lee@example.invalid", CreatedUtc = DateTime.UtcNow },
            new Learner { FullName = "Riley Chen", Email = "riley.chen@example.invalid", CreatedUtc = DateTime.UtcNow }
        };
        var courses = new[]
        {
            new Course { Title = "C# Fundamentals", Description = "Core language concepts" },
            new Course { Title = "Data Access with EF Core", Description = "Persistence and querying" }
        };

        dbContext.AddRange(learners);
        dbContext.AddRange(courses);
        await dbContext.SaveChangesAsync();

        dbContext.AddRange(
            new Enrollment { LearnerId = learners[0].LearnerId, CourseId = courses[0].CourseId, EnrolledUtc = DateTime.UtcNow, ProgressPercentage = 75.00m },
            new Enrollment { LearnerId = learners[0].LearnerId, CourseId = courses[1].CourseId, EnrolledUtc = DateTime.UtcNow, ProgressPercentage = 30.00m },
            new Enrollment { LearnerId = learners[1].LearnerId, CourseId = courses[0].CourseId, EnrolledUtc = DateTime.UtcNow, ProgressPercentage = 100.00m });
        await dbContext.SaveChangesAsync();
    }
}
