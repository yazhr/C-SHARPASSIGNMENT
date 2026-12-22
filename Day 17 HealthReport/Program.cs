namespace Day_17_HealthReport;

internal static class Program
{
    private static void Main()
    {
        ReportAudit audit = new();
        HealthReport report = new();
        report.AddPatients(
        [
            new PatientRecord("P-001", "Patient 001", "Wellness", 125.00m),
            new PatientRecord("P-002", "Patient 002", "Follow-up", 85.50m),
            new PatientRecord("P-003", "Patient 003", "Consultation", 210.00m)
        ]);

        ReportSummary summary = report.CreateSummary(audit);
        Console.WriteLine($"Patients: {summary.PatientCount}");
        Console.WriteLine($"Total cost: {summary.TotalCost:F2}");
        Console.WriteLine($"Average cost: {summary.AverageCost:F2}");
        Console.WriteLine($"Audit timestamp recorded: {audit.LastGeneratedAt is not null}");

        IReadOnlyList<PatientRecord> highCostPatients = report.Filter(
            (in patient) => patient.Cost >= 100m);
        Console.WriteLine($"Patients with cost >= 100.00: {highCostPatients.Count}");
    }
}
