namespace Day_17_HealthReport;

public static class HealthReportExtensions
{
    extension(HealthReport report)
    {
        public int PatientCount => report.Patients.Count;

        public decimal TotalCost => report.Patients.Sum(patient => patient.Cost);
    }
}
