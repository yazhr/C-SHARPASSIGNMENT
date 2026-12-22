using System.Diagnostics;
using Day_16_LearnerProgress.Data;
using Day_16_LearnerProgress.Models;
using Day_16_LearnerProgress.Repositories;
using Microsoft.Extensions.Logging;

namespace Day_16_LearnerProgress.Services;

public sealed class LearnerProgressService(
    ILearnerProgressRepository repository,
    IAdoLearnerProgressReader adoReader,
    ILogger<LearnerProgressService> logger)
{
    private const int BenchmarkIterations = 5;

    public async Task RunDemoAsync(CancellationToken cancellationToken = default)
    {
        await DemonstrateCrudAsync(cancellationToken);

        Console.WriteLine("\n--- EF Core generated SQL (learner enrollment counts) ---");
        Console.WriteLine(repository.GetEnrollmentCountsSql());
        Console.WriteLine("--- ADO.NET SQL (same result shape) ---");
        Console.WriteLine(adoReader.QuerySql);

        Console.WriteLine("--- N+1: lazy loading ---");
        var lazyCounts = await repository.GetEnrollmentCountsWithLazyLoadingAsync(cancellationToken);
        PrintCounts(lazyCounts);

        Console.WriteLine("--- Fixed: eager loading with Include ---");
        var includedCounts = await repository.GetEnrollmentCountsWithIncludeAsync(cancellationToken);
        PrintCounts(includedCounts);

        Console.WriteLine("--- Fixed: server-side projection ---");
        var projectedCounts = await repository.GetEnrollmentCountsAsync(cancellationToken);
        PrintCounts(projectedCounts);

        if (!includedCounts.SequenceEqual(projectedCounts))
        {
            throw new InvalidOperationException("The Include and projection queries returned different learner enrollment counts.");
        }

        await CompareQueryPerformanceAsync(cancellationToken);
    }

    private async Task DemonstrateCrudAsync(CancellationToken cancellationToken)
    {
        var learner = new Learner
        {
            FullName = "CRUD demonstration",
            Email = $"crud-demo-{Guid.NewGuid():N}@example.invalid",
            CreatedUtc = DateTime.UtcNow
        };

        await repository.AddLearnerAsync(learner, cancellationToken);
        learner.FullName = "CRUD demonstration (updated)";
        await repository.UpdateLearnerAsync(learner, cancellationToken);
        if (!await repository.DeleteLearnerAsync(learner.LearnerId, cancellationToken))
        {
            throw new InvalidOperationException("The CRUD demonstration learner could not be deleted.");
        }

        logger.LogInformation("EF Core add, update, and delete operations completed for learner {LearnerId}.", learner.LearnerId);
    }

    private async Task CompareQueryPerformanceAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine($"--- Query performance ({BenchmarkIterations} measured runs after warm-up) ---");

        await repository.GetEnrollmentCountsAsync(cancellationToken);
        await adoReader.GetEnrollmentCountsAsync(cancellationToken);

        var efElapsed = await MeasureAverageAsync(
            () => repository.GetEnrollmentCountsAsync(cancellationToken));
        var adoElapsed = await MeasureAverageAsync(
            () => adoReader.GetEnrollmentCountsAsync(cancellationToken));

        var efResult = await repository.GetEnrollmentCountsAsync(cancellationToken);
        var adoResult = await adoReader.GetEnrollmentCountsAsync(cancellationToken);
        if (!efResult.SequenceEqual(adoResult))
        {
            throw new InvalidOperationException("ADO.NET and EF Core returned different learner enrollment counts.");
        }

        Console.WriteLine($"EF Core projection average: {efElapsed.TotalMilliseconds:F2} ms");
        Console.WriteLine($"ADO.NET query average:      {adoElapsed.TotalMilliseconds:F2} ms");
        Console.WriteLine("Both approaches returned identical results. Timings are local, include client materialization/connection overhead, and are not a general benchmark.");
    }

    private static async Task<TimeSpan> MeasureAverageAsync(Func<Task<IReadOnlyList<LearnerEnrollmentCount>>> operation)
    {
        var stopwatch = Stopwatch.StartNew();
        for (var iteration = 0; iteration < BenchmarkIterations; iteration++)
        {
            await operation();
        }

        stopwatch.Stop();
        return TimeSpan.FromTicks(stopwatch.Elapsed.Ticks / BenchmarkIterations);
    }

    private static void PrintCounts(IEnumerable<LearnerEnrollmentCount> counts)
    {
        foreach (var count in counts)
        {
            Console.WriteLine($"{count.LearnerId}: {count.FullName} — {count.EnrollmentCount} enrolment(s)");
        }
    }
}
