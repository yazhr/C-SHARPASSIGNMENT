
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Collections.Frozen;
using System.Collections.Concurrent;
using System.Linq;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

// LEARNER CLASS

public class Learner
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public string Course { get; set; }
    public int Score { get; set; }
    public DateTime RegistrationDate { get; set; }

    public Learner(int id, string name, int age,
        string course, DateTime registrationDate)
    {
        Id = id;
        Name = name;
        Age = age;
        Course = course;
        RegistrationDate = registrationDate;
    }
}

public sealed class LearnerRegistry<TLearner>
    where TLearner : Learner
{
    private readonly List<TLearner> learners = new();

    public void Add(TLearner learner)
    {
        learners.Add(learner);
    }

    public IReadOnlyList<TLearner> Items => learners;
}

// TASK 3: CUSTOM COMPARER

class LearnerComparer : IComparer<Learner>
{
    public int Compare(Learner? x, Learner? y)
    {
        if (ReferenceEquals(x, y))
            return 0;
        if (x is null)
            return -1;
        if (y is null)
            return 1;

        // First: Sort by course name
        int result = string.Compare(
            x.Course, y.Course,
            StringComparison.OrdinalIgnoreCase);

        if (result != 0)
            return result;

        // Second: Highest score first
        result = y.Score.CompareTo(x.Score);

        if (result != 0)
            return result;

        // Third: Sort by learner name
        return string.Compare(
            x.Name, y.Name,
            StringComparison.OrdinalIgnoreCase);
    }
}

// TASK 4: JSON SOURCE GENERATION

[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(List<Learner>))]
public partial class LearnerJsonContext : JsonSerializerContext
{
}

// MAIN PROGRAM

class Program
{
    static void Main()
    {
        Console.WriteLine("COURSE WAITLIST AND ROSTER SYSTEM");
        Console.WriteLine("--------------------------------");

        // CREATE SAMPLE LEARNERS

        Learner l1 = new Learner(101, "Arun", 22, "CSharp",
            new DateTime(2026, 11, 25));

        Learner l2 = new Learner(102, "Priya", 35, "Java",
            new DateTime(2026, 11, 24));

        Learner l3 = new Learner(103, "Kumar", 45, "Python",
            new DateTime(2026, 11, 24));

        Learner l4 = new Learner(104, "Divya", 28, "CSharp",
            new DateTime(2026, 11, 26));

        // Assign learner scores

        l1.Score = 85;
        l2.Score = 92;
        l3.Score = 88;
        l4.Score = 95;

        // TASK 1: PRIORITY QUEUE

        Console.WriteLine("\nTASK 1: PRIORITY QUEUE");

        PriorityQueue<Learner, (DateTime, int)> waitlist = new();

        waitlist.Enqueue(l1, (l1.RegistrationDate, -l1.Age));
        waitlist.Enqueue(l2, (l2.RegistrationDate, -l2.Age));
        waitlist.Enqueue(l3, (l3.RegistrationDate, -l3.Age));
        waitlist.Enqueue(l4, (l4.RegistrationDate, -l4.Age));

        Console.WriteLine("Learners added to waitlist.");

        int seats = 2;

        Console.WriteLine("\nPromoted Learners:");

        while (seats > 0 && waitlist.Count > 0)
        {
            Learner learner = waitlist.Dequeue();
            Console.WriteLine(learner.Name);
            seats--;
        }

        Console.WriteLine("Remaining Waitlist:");

        foreach (var item in waitlist.UnorderedItems)
        {
            Console.WriteLine(item.Element.Name);
        }

        // TASK 2: HASHSET - REMOVE DUPLICATES

        Console.WriteLine("\nTASK 2: HASHSET DUPLICATE REMOVAL");

        List<Learner> registrations = new List<Learner>
        {
            l1,
            l2,
            l3,
            l2,
            l4
        };

        HashSet<int> registeredIds = new HashSet<int>();

        List<Learner> uniqueRegistrations = new List<Learner>();

        int duplicatesRemoved = 0;

        foreach (Learner learner in registrations)
        {
            if (registeredIds.Add(learner.Id))
            {
                uniqueRegistrations.Add(learner);
            }
            else
            {
                duplicatesRemoved++;
            }
        }

        Console.WriteLine("Total Registrations: " + registrations.Count);
        Console.WriteLine("Unique Registrations: " + uniqueRegistrations.Count);
        Console.WriteLine("Duplicates Removed: " + duplicatesRemoved);

        Console.WriteLine("\nUnique Learners:");

        foreach (Learner learner in uniqueRegistrations)
        {
            Console.WriteLine(learner.Id + " - " + learner.Name);
        }

        // TASK 2: IMMUTABLE LIST

        Console.WriteLine("\nIMMUTABLE PREREQUISITE COURSE LIST");

        ImmutableList<string> prerequisites =
            ImmutableList.Create(
                "Programming Basics",
                "Object Oriented Programming",
                "Database Fundamentals"
            );

        foreach (string course in prerequisites)
        {
            Console.WriteLine(course);
        }

        FrozenSet<string> frozenPrerequisites =
            FrozenSet.ToFrozenSet(prerequisites);

        Console.WriteLine(
            "Frozen prerequisite lookup: " +
            frozenPrerequisites.Contains("Database Fundamentals"));

        LearnerRegistry<Learner> registry = new LearnerRegistry<Learner>();
        registry.Add(l1);
        registry.Add(l2);

        ConcurrentDictionary<int, Learner> learnerIndex = new();
        learnerIndex.TryAdd(l1.Id, l1);
        learnerIndex.TryAdd(l2.Id, l2);

        Console.WriteLine(
            "Generic constraint registry count: " + registry.Items.Count);
        Console.WriteLine(
            "Concurrent dictionary count: " + learnerIndex.Count);

        
        // TASK 3: CUSTOM COMPARER AND SORTING

        Console.WriteLine("\nTASK 3: CUSTOM COMPARER AND SORTING");

        List<Learner> roster =
            new List<Learner>(uniqueRegistrations);

        // METHOD 1: List.Sort()

        List<Learner> sortRoster =
            new List<Learner>(roster);

        sortRoster.Sort(new LearnerComparer());

        Console.WriteLine("\nSorting using List.Sort():");

        foreach (Learner learner in sortRoster)
        {
            Console.WriteLine(
                $"{learner.Course} - {learner.Score} - {learner.Name}");
        }

        // METHOD 2: LINQ OrderBy()

        var linqRoster = roster
            .OrderBy(x => x.Course)
            .ThenByDescending(x => x.Score)
            .ThenBy(x => x.Name);

        Console.WriteLine("\nSorting using LINQ OrderBy():");

        foreach (Learner learner in linqRoster)
        {
            Console.WriteLine(
                $"{learner.Course} - {learner.Score} - {learner.Name}");
        }

        // Compare sorting stability

        Console.WriteLine("\nSORTING STABILITY COMPARISON");

        Console.WriteLine("List.Sort(): Unstable sorting.");
        Console.WriteLine("LINQ OrderBy(): Stable sorting.");

        // TASK 4: JSON SERIALIZATION AND CSV EXPORT

        Console.WriteLine("\nTASK 4: JSON AND CSV EXPORT");

        // Create project-level Exports folder

        string exportFolder = Path.GetFullPath(
            Path.Combine(
                AppContext.BaseDirectory,
                "..", "..", "..", "Exports"
            )
        );

        Directory.CreateDirectory(exportFolder);

        // Prepare sorted roster

        List<Learner> exportRoster = linqRoster.ToList();

        // JSON EXPORT USING SOURCE GENERATION

        string json = JsonSerializer.Serialize(
            exportRoster,
            LearnerJsonContext.Default.ListLearner);

        string jsonPath = Path.Combine(
            exportFolder, "Roster.json");

        File.WriteAllText(
            jsonPath, json, new UTF8Encoding(false));

        Console.WriteLine("\nJSON Export Successful!");
        Console.WriteLine("File: " + jsonPath);

        // CSV EXPORT

        StringBuilder csv = new StringBuilder();

        // CSV headings

        csv.AppendLine("ID,Name,Age,Course,Score,RegistrationDate");

        foreach (Learner learner in exportRoster)
        {
            string name = EscapeCsv(learner.Name);
            string course = EscapeCsv(learner.Course);

            csv.AppendLine(
                $"{learner.Id},{name},{learner.Age}," +
                $"{course},{learner.Score}," +
                $"{learner.RegistrationDate:yyyy-MM-dd}");
        }

        string csvPath = Path.Combine(
            exportFolder, "Roster.csv");

        // Save CSV file

        File.WriteAllText(
            csvPath, csv.ToString(), new UTF8Encoding(true));

        Console.WriteLine("\nCSV Export Successful!");
        Console.WriteLine("File: " + csvPath);

        Console.WriteLine("\nTask 4 Completed.");

        // TASK 5: FILE AND DIRECTORY ARCHIVING

        Console.WriteLine("\nTASK 5: FILE AND DIRECTORY ARCHIVING");

        // Get yesterday's date

        DateTime yesterday = DateTime.Today.AddDays(-1);

        string archiveDate = yesterday.ToString("yyyy-MM-dd");

        // Create Archive directory

        string archiveRootPath = Path.GetFullPath(
            Path.Combine(
                AppContext.BaseDirectory,
                "..", "..", "..", "Archive"
            )
        );

        DirectoryInfo archiveRoot =
            new DirectoryInfo(archiveRootPath);

        if (!archiveRoot.Exists)
        {
            archiveRoot.Create();
        }

        // Create dated archive folder

        DirectoryInfo datedArchive =
            new DirectoryInfo(
                Path.Combine(archiveRoot.FullName, archiveDate));

        if (!datedArchive.Exists)
        {
            datedArchive.Create();
        }

        // Get information about exported files

        FileInfo jsonFile = new FileInfo(jsonPath);
        FileInfo csvFile = new FileInfo(csvPath);

        Console.WriteLine("\nChecking exported files...");

        // Archive JSON file

        if (jsonFile.Exists)
        {
            string destination = Path.Combine(
                datedArchive.FullName, jsonFile.Name);

            jsonFile.CopyTo(destination, true);

            Console.WriteLine("JSON file archived successfully.");
        }
        else
        {
            Console.WriteLine("JSON file not found.");
        }

        // Archive CSV file

        if (csvFile.Exists)
        {
            string destination = Path.Combine(
                datedArchive.FullName, csvFile.Name);

            csvFile.CopyTo(destination, true);

            Console.WriteLine("CSV file archived successfully.");
        }
        else
        {
            Console.WriteLine("CSV file not found.");
        }

        // Display archive details

        Console.WriteLine("\nARCHIVE DETAILS");

        Console.WriteLine("Archive Folder: " +
            datedArchive.FullName);

        Console.WriteLine("Archive Date: " + archiveDate);

        Console.WriteLine("\nTask 5 Completed!");

        Console.WriteLine(
            "\nALL DAY 14 TASKS COMPLETED SUCCESSFULLY!");
    }

    // CSV SPECIAL CHARACTER HANDLING

    static string EscapeCsv(string value)
    {
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}
