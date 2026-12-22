using Day_16_LearnerProgress.Models;

namespace Day_16_LearnerProgress.Repositories;

public interface ILearnerProgressRepository
{
    Task<Learner> AddLearnerAsync(Learner learner, CancellationToken cancellationToken = default);
    Task UpdateLearnerAsync(Learner learner, CancellationToken cancellationToken = default);
    Task<bool> DeleteLearnerAsync(int learnerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Learner>> GetLearnersAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LearnerEnrollmentCount>> GetEnrollmentCountsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LearnerEnrollmentCount>> GetEnrollmentCountsWithIncludeAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LearnerEnrollmentCount>> GetEnrollmentCountsWithLazyLoadingAsync(CancellationToken cancellationToken = default);
    string GetEnrollmentCountsSql();
}
