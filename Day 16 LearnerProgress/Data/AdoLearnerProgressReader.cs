using Day_16_LearnerProgress.Models;
using Microsoft.Data.SqlClient;

namespace Day_16_LearnerProgress.Data;

public interface IAdoLearnerProgressReader
{
    string QuerySql { get; }
    Task<IReadOnlyList<LearnerEnrollmentCount>> GetEnrollmentCountsAsync(CancellationToken cancellationToken = default);
}

public sealed class AdoLearnerProgressReader(string connectionString) : IAdoLearnerProgressReader
{
    public const string Sql = """
        SELECT l.LearnerId, l.FullName, COUNT(e.EnrollmentId) AS EnrollmentCount
        FROM dbo.Learners AS l
        LEFT JOIN dbo.Enrollments AS e ON e.LearnerId = l.LearnerId
        GROUP BY l.LearnerId, l.FullName
        ORDER BY l.LearnerId;
        """;

    public string QuerySql => Sql;

    public async Task<IReadOnlyList<LearnerEnrollmentCount>> GetEnrollmentCountsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(Sql, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var results = new List<LearnerEnrollmentCount>();
        while (await reader.ReadAsync(cancellationToken))
        {
            results.Add(new LearnerEnrollmentCount(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetInt32(2)));
        }

        return results;
    }
}
