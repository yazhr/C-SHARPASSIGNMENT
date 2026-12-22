namespace Day_17_HealthReport;

public sealed class PatientRecord
{
    public PatientRecord(string patientId, string patientName, string condition, decimal cost)
    {
        PatientId = patientId;
        PatientName = patientName;
        Condition = condition;
        Cost = cost;
    }

    public string PatientId
    {
        get;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Patient ID is required.", nameof(value));
            }

            field = value.Trim();
        }
    }

    public string PatientName
    {
        get;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Patient name is required.", nameof(value));
            }

            field = value.Trim();
        }
    }

    public string Condition
    {
        get;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Condition is required.", nameof(value));
            }

            field = value.Trim();
        }
    }

    public decimal Cost
    {
        get;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Cost cannot be negative.");
            }

            field = value;
        }
    }
}

public delegate bool PatientFilter(in PatientRecord patient);

public sealed class ReportAudit
{
    public DateTimeOffset? LastGeneratedAt { get; set; }
}

public sealed record ReportSummary(
    int PatientCount,
    decimal TotalCost,
    decimal AverageCost,
    DateTimeOffset GeneratedAt);

public partial class HealthReport
{
    private readonly List<PatientRecord> _patients;

    public partial HealthReport();

    public IReadOnlyList<PatientRecord> Patients => _patients;

    public void AddPatients(IEnumerable<PatientRecord> patients)
    {
        ArgumentNullException.ThrowIfNull(patients);
        _patients.AddRange(patients);
    }

    public IReadOnlyList<PatientRecord> Filter(PatientFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);

        List<PatientRecord> matches = [];
        foreach (PatientRecord patient in _patients)
        {
            if (filter(in patient))
            {
                matches.Add(patient);
            }
        }

        return matches;
    }

    public ReportSummary CreateSummary(ReportAudit? audit = null)
    {
        DateTimeOffset generatedAt = DateTimeOffset.UtcNow;
        audit?.LastGeneratedAt = generatedAt;

        decimal totalCost = this.TotalCost;
        int patientCount = this.PatientCount;
        decimal averageCost = patientCount == 0 ? 0m : totalCost / patientCount;
        return new ReportSummary(patientCount, totalCost, averageCost, generatedAt);
    }
}
