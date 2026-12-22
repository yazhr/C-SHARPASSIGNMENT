#:property TargetFramework=net10.0

using System.Globalization;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: dotnet run --file FileBasedApp\\health-report.cs -- <csv-path>");
    return 2;
}

string[] lines = File.ReadAllLines(args[0]);
if (lines.Length == 0)
{
    Console.Error.WriteLine("The CSV file is empty.");
    return 1;
}

string[] expectedHeader = ["PatientId", "PatientName", "Condition", "Cost"];
string[] actualHeader = lines[0].Split(',');
if (!actualHeader.SequenceEqual(expectedHeader, StringComparer.Ordinal))
{
    Console.Error.WriteLine("Expected CSV header: PatientId,PatientName,Condition,Cost");
    return 1;
}

List<decimal> costs = [];
for (int lineNumber = 2; lineNumber <= lines.Length; lineNumber++)
{
    string line = lines[lineNumber - 1];
    if (string.IsNullOrWhiteSpace(line))
    {
        continue;
    }

    string[] columns = line.Split(',');
    if (columns.Length != expectedHeader.Length)
    {
        Console.Error.WriteLine($"Invalid column count on CSV line {lineNumber}.");
        return 1;
    }

    if (!decimal.TryParse(columns[3], NumberStyles.Number, CultureInfo.InvariantCulture, out decimal cost)
        || cost < 0)
    {
        Console.Error.WriteLine($"Invalid non-negative cost on CSV line {lineNumber}.");
        return 1;
    }

    costs.Add(cost);
}

decimal total = costs.Sum();
decimal average = costs.Count == 0 ? 0m : total / costs.Count;
Console.WriteLine($"Patients: {costs.Count}");
Console.WriteLine($"Total cost: {total:F2}");
Console.WriteLine($"Average cost: {average:F2}");
return 0;
