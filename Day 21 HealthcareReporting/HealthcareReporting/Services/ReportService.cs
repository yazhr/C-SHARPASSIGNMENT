using HealthcareReporting.Models;

namespace HealthcareReporting.Services;

public sealed class ReportService
{
    public Report Generate(DateOnly reportingMonth, IReadOnlyCollection<PatientReport> patients)
    {
        ArgumentNullException.ThrowIfNull(patients);

        decimal totalCost = patients.Sum(patient => patient.Cost);

        return new Report
        {
            Id = Guid.NewGuid().ToString("N"),
            ReportName = $"Healthcare summary - {reportingMonth:yyyy-MM}",
            PatientCount = patients.Count,
            TotalCost = decimal.Round(totalCost, 2),
            ReportingMonth = reportingMonth
        };
    }
}
