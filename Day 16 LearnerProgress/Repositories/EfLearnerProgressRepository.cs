using Day_16_LearnerProgress.Data;
using Day_16_LearnerProgress.Models;
using Microsoft.EntityFrameworkCore;

namespace Day_16_LearnerProgress.Repositories;

public sealed class EfLearnerProgressRepository(LearnerProgressDbContext dbContext) : ILearnerProgressRepository
{
    public async Task<Learner> AddLearnerAsync(Learner learner, CancellationToken cancellationToken = default)
    {
        dbContext.Learners.Add(learner);
        await dbContext.SaveChangesAsync(cancellationToken);
        return learner;
    }

    public async Task UpdateLearnerAsync(Learner learner, CancellationToken cancellationToken = default)
    {
        dbContext.Learners.Update(learner);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteLearnerAsync(int learnerId, CancellationToken cancellationToken = default)
    {
        var learner = await dbContext.Learners.FindAsync([learnerId], cancellationToken);
        if (learner is null)
        {
            return false;
        }

        dbContext.Learners.Remove(learner);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<Learner>> GetLearnersAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Learners
            .AsNoTracking()
            .OrderBy(learner => learner.FullName)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<LearnerEnrollmentCount>> GetEnrollmentCountsAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Learners
            .AsNoTracking()
            .OrderBy(learner => learner.LearnerId)
            .Select(learner => new LearnerEnrollmentCount(
                learner.LearnerId,
                learner.FullName,
                learner.Enrollments.Count()))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<LearnerEnrollmentCount>> GetEnrollmentCountsWithIncludeAsync(CancellationToken cancellationToken = default)
    {
        var learners = await dbContext.Learners
            .AsNoTracking()
            .Include(learner => learner.Enrollments)
            .OrderBy(learner => learner.LearnerId)
            .ToListAsync(cancellationToken);

        return learners
            .Select(learner => new LearnerEnrollmentCount(
                learner.LearnerId,
                learner.FullName,
                learner.Enrollments.Count))
            .ToList();
    }

    public async Task<IReadOnlyList<LearnerEnrollmentCount>> GetEnrollmentCountsWithLazyLoadingAsync(CancellationToken cancellationToken = default)
    {
        var learners = await dbContext.Learners
            .AsTracking()
            .OrderBy(learner => learner.LearnerId)
            .ToListAsync(cancellationToken);

        return learners
            .Select(learner => new LearnerEnrollmentCount(
                learner.LearnerId,
                learner.FullName,
                learner.Enrollments.Count))
            .ToList();
    }

    public string GetEnrollmentCountsSql() => dbContext.Learners
        .AsNoTracking()
        .OrderBy(learner => learner.LearnerId)
        .Select(learner => new LearnerEnrollmentCount(
            learner.LearnerId,
            learner.FullName,
            learner.Enrollments.Count()))
        .ToQueryString();
}
