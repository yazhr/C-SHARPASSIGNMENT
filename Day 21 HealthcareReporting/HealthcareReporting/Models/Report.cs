namespace HealthcareReporting.Models;

public sealed class Report
{
    public required string Id { get; init; }
    public required string ReportName { get; init; }
    public required int PatientCount { get; init; }
    public required decimal TotalCost { get; init; }
    public required DateOnly ReportingMonth { get; init; }
    public DateTimeOffset CreatedUtc { get; init; } = DateTimeOffset.UtcNow;
}
