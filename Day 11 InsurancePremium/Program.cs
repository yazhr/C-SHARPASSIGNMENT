
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

class Applicant
{
    public required string Name { get; init; }
    public required int Age { get; init; }
    public required bool IsSmoker { get; init; }
    public required double HeightMeters { get; init; }
    public required double WeightKg { get; init; }
    public required int PolicyTermYears { get; init; }
    public int? PriorClaims { get; init; }

    public override string ToString()
    {
        return $"Applicant {{ Name = {Name}, Age = {Age}, " +
               $"Smoker = {IsSmoker}, PriorClaims = {PriorClaims} }}";
    }
}

// Record version of Applicant
record ApplicantRecord(
    string Name,
    int Age,
    bool IsSmoker,
    double HeightMeters,
    double WeightKg,
    int PolicyTermYears,
    int? PriorClaims
);

// BMI result using record struct
record struct BmiResult(double Value);

// Struct for Task 5
struct PremiumSnapshot
{
    public int BandCode;
    public double BMI;
}

// Class for Task 5
class ApplicantNote
{
    public string Status { get; set; } = "";
}

class Program
{
    // QUESTION 1:
    // Calculate BMI and classify it using a switch expression
    // with property patterns and relational patterns.

    static BmiResult CalculateBMI(double weight, double height)
    {
        double bmi = weight / (height * height);
        return new BmiResult(bmi);
    }

    static string ClassifyBMI(BmiResult bmi)
    {
        return bmi switch
        {
            { Value: < 18.5 } => "Underweight",
            { Value: >= 18.5 and < 25 } => "Normal",
            { Value: >= 25 and < 30 } => "Overweight",
            { Value: >= 30 } => "Obese",
            _ => "Invalid"
        };
    }
    // QUESTION 2:
    // Create an init-only Applicant class with required
    // members and a record version.
    // Compare the output of printing both.

    static void CompareApplicant(Applicant applicant)
    {
        ApplicantRecord record = new ApplicantRecord(
            applicant.Name,
            applicant.Age,
            applicant.IsSmoker,
            applicant.HeightMeters,
            applicant.WeightKg,
            applicant.PolicyTermYears,
            applicant.PriorClaims
        );

        Console.WriteLine("\nCLASS OBJECT OUTPUT:");
        Console.WriteLine(applicant);

        Console.WriteLine("\nRECORD OBJECT OUTPUT:");
        Console.WriteLine(record);
    }
    // QUESTION 3:
    // Use nullable value types (int?) for optional fields
    // and demonstrate ?? and ??= operators.

    static int GetPriorClaims(Applicant applicant)
    {
        int claims = applicant.PriorClaims ?? 0;

        int? optionalClaims = applicant.PriorClaims;
        optionalClaims ??= claims;

        return optionalClaims.Value;
    }

    // Calculate insurance premium band using:
    // Age, Smoker Status, BMI, Policy Term and Claims.

    static string CalculatePremium(
        Applicant applicant,
        BmiResult bmi)
    {
        int risk = 0;

        if (applicant.Age < 25 || applicant.Age > 60)
            risk++;

        if (applicant.IsSmoker)
            risk += 2;

        if (bmi.Value >= 30)
            risk += 2;
        else if (bmi.Value >= 25)
            risk++;

        if (applicant.PolicyTermYears >= 20)
            risk++;

        int claims = GetPriorClaims(applicant);

        if (claims >= 2)
            risk++;

        return risk switch
        {
            <= 1 => "Standard",
            <= 3 => "Elevated",
            _ => "High"
        };
    }

   
    // QUESTION 4:
    // Process eight applicants using a loop.
    // Handle command-line arguments for batch filename
    // and validation mode.
    static Applicant ReadApplicant(string line, int lineNumber)
    {
        string[] data = line.Split(',');

        if (data.Length != 7)
            throw new FormatException(
                $"Invalid number of fields at line {lineNumber}");

        if (string.IsNullOrWhiteSpace(data[0]))
            throw new FormatException(
                $"Applicant name is missing at line {lineNumber}");

        if (!int.TryParse(data[1], out int age) ||
            !bool.TryParse(data[2], out bool smoker) ||
            !double.TryParse(data[3], CultureInfo.InvariantCulture, out double height) ||
            !double.TryParse(data[4], CultureInfo.InvariantCulture, out double weight) ||
            !int.TryParse(data[5], out int term))
        {
            throw new FormatException(
                $"Invalid applicant details at line {lineNumber}");
        }

        int? claims = null;

        if (!string.IsNullOrWhiteSpace(data[6]))
        {
            if (!int.TryParse(data[6], out int parsedClaims) ||
                parsedClaims < 0)
            {
                throw new FormatException(
                    $"Invalid prior claims at line {lineNumber}");
            }

            claims = parsedClaims;
        }

        if (age <= 0 || height <= 0 || weight <= 0 || term <= 0)
            throw new FormatException(
                $"Invalid age, height, weight or policy term at line {lineNumber}");

        return new Applicant
        {
            Name = data[0],
            Age = age,
            IsSmoker = smoker,
            HeightMeters = height,
            WeightKg = weight,
            PolicyTermYears = term,
            PriorClaims = claims
        };
    }

    static void ProcessApplicants(List<Applicant> applicants)
    {
        Console.WriteLine("\nINSURANCE PREMIUM REPORT");
        Console.WriteLine("------------------------------------------------------------");
        Console.WriteLine(
            "Name\tBMI\tCategory\tPremium Band\tClaims");
        Console.WriteLine("------------------------------------------------------------");

        // Loop through all applicants
        foreach (Applicant applicant in applicants)
        {
            BmiResult bmi = CalculateBMI(
                applicant.WeightKg,
                applicant.HeightMeters);

            string category = ClassifyBMI(bmi);

            string premium = CalculatePremium(applicant, bmi);

            int claims = applicant.PriorClaims ?? 0;

            Console.WriteLine(
                $"{applicant.Name}\t{bmi.Value:F2}\t{category}\t{premium}\t\t{claims}");
        }

        Console.WriteLine("------------------------------------------------------------");
        Console.WriteLine(
            $"Total Applicants Processed: {applicants.Count}");
    }

    // QUESTION 5:
    // Explain value types versus reference types.
    // Show the effect of copying a struct and a class.

    static void DemonstrateCopying()
    {
        Console.WriteLine("\nVALUE TYPES VS REFERENCE TYPES:");
        Console.WriteLine(
            "Value types (for example, struct) store their data directly and copy by value.");
        Console.WriteLine(
            "Reference types (for example, class) store references to shared object data.");

        Console.WriteLine("\nSTRUCT COPY:");

        PremiumSnapshot originalStruct = new PremiumSnapshot
        {
            BandCode = 1,
            BMI = 22.5
        };

        PremiumSnapshot copiedStruct = originalStruct;

        copiedStruct.BandCode = 3;

        Console.WriteLine(
            $"Original Struct: {originalStruct.BandCode}");

        Console.WriteLine(
            $"Copied Struct: {copiedStruct.BandCode}");

        Console.WriteLine("\nCLASS COPY:");

        ApplicantNote originalClass = new ApplicantNote
        {
            Status = "Standard"
        };

        ApplicantNote copiedClass = originalClass;

        copiedClass.Status = "High";

        Console.WriteLine(
            $"Original Class: {originalClass.Status}");

        Console.WriteLine(
            $"Copied Class: {copiedClass.Status}");
    }

    static string ResolveBatchFile(string batchFile)
    {
        if (Path.IsPathRooted(batchFile))
            return batchFile;

        string workingDirectoryPath = Path.Combine(
            Directory.GetCurrentDirectory(),
            batchFile);

        if (File.Exists(workingDirectoryPath))
            return workingDirectoryPath;

        string outputPath = Path.Combine(
            AppContext.BaseDirectory,
            batchFile);

        return File.Exists(outputPath)
            ? outputPath
            : workingDirectoryPath;
    }

    // ======================================================
    // MAIN METHOD
    // ======================================================

    static void Main(string[] args)
    {
        Console.WriteLine("INSURANCE PREMIUM BANDS");
        Console.WriteLine("=======================");

        // Read command-line arguments
        string batchFile = args.FirstOrDefault(
            a => !a.StartsWith("--")) ?? "applicants.csv";

        bool validationMode = args.Contains(
            "--validate",
            StringComparer.OrdinalIgnoreCase);

        string resolvedBatchFile = ResolveBatchFile(batchFile);
        Console.WriteLine($"Batch File: {resolvedBatchFile}");

        try
        {
            string[] lines = File.ReadAllLines(resolvedBatchFile);

            if (lines.Length <= 1)
            {
                Console.WriteLine("No applicant records found.");
                return;
            }

            List<Applicant> applicants = new List<Applicant>();

            for (int i = 1; i < lines.Length; i++)
            {
                if (!string.IsNullOrWhiteSpace(lines[i]))
                {
                    applicants.Add(
                        ReadApplicant(lines[i], i + 1));
                }
            }

            if (validationMode)
            {
                Console.WriteLine("\nVALIDATION MODE");
                Console.WriteLine("All applicant records are valid.");
                Console.WriteLine(
                    $"Total Valid Applicants: {applicants.Count}");

                return;
            }

            ProcessApplicants(applicants);

            // Compare class and record
            CompareApplicant(applicants[0]);

            // Demonstrate struct and class copying
            DemonstrateCopying();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
