namespace HealthcareReporting.Models;

public sealed class PatientReport
{
    public required string PatientId { get; init; }
    public required string Condition { get; init; }
    public required decimal Cost { get; init; }
}
