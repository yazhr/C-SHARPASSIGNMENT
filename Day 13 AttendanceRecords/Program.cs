
using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;

// Task 1: Positional record
public record AttendanceRecord(
    int StudentId,
    string StudentName,
    double AttendancePercentage
);

// Task 1: Readonly struct
public readonly struct Duration
{
    public int Minutes { get; }

    public Duration(int minutes)
    {
        Minutes = minutes;
    }
}

// Custom exception
public class InvalidAttendanceException : Exception
{
    public InvalidAttendanceException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

// Task 4: Attendance service
public class AttendanceService
{
    private readonly ILogger<AttendanceService> _logger;

    public AttendanceService(ILogger<AttendanceService> logger)
    {
        _logger = logger;
    }

    public void ValidateAttendance(double percentage)
    {
        try
        {
            // Guard clauses
            ArgumentOutOfRangeException.ThrowIfNegative(percentage);

            if (percentage > 100)
                throw new ArgumentOutOfRangeException(
                    nameof(percentage), "Attendance cannot exceed 100.");

            _logger.LogInformation(
                "Attendance validation successful: {Percentage}%",
                percentage);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            _logger.LogError(ex, "Invalid attendance data received.");

            throw new InvalidAttendanceException(
                "Attendance validation failed.", ex);
        }
    }
}

// Task 5: Covariance
public class Student
{
    public string Name { get; set; }

    public Student(string name)
    {
        Name = name;
    }
}

public class RegularStudent : Student
{
    public RegularStudent(string name) : base(name)
    {
    }
}

// Contravariance example
public class StudentProcessor
{
    public void ProcessStudent(Student student)
    {
        Console.WriteLine("Processing: " + student.Name);
    }
}

// Extension member example
public static class AttendanceExtensions
{
    public static string GetAttendanceStatus(
        this AttendanceRecord record)
    {
        return record.AttendancePercentage switch
        {
            >= 75 => "Eligible",
            _ => "Not Eligible"
        };
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("ATTENDANCE MANAGEMENT SYSTEM");

        // Task 1: Record equality
        Console.WriteLine("\nTASK 1: RECORD AND STRUCT");

        AttendanceRecord record1 =
            new(101, "Arun", 92);

        AttendanceRecord record2 =
            new(101, "Arun", 92);

        Console.WriteLine("Record equality: " +
            (record1 == record2));

        Duration d1 = new Duration(60);
        Duration d2 = new Duration(60);

        Console.WriteLine("Duration equality: " +
            (d1.Equals(d2)));
        Console.WriteLine(
            "Record: immutable value-like data with value equality.");
        Console.WriteLine(
            "Readonly struct: lightweight stack value with member-wise value behavior.");
        Console.WriteLine(
            "Class: mutable, reference identity-oriented report/service model.");

        // Task 2: Switch expression
        Console.WriteLine("\nTASK 2: GRADE CALCULATION");

        double percentage = 92;

        string grade = percentage switch
        {
            >= 90 => "Excellent",
            >= 75 => "Good",
            >= 60 => "Average",
            >= 40 => "Poor",
            _ => "Very Poor"
        };

        Console.WriteLine("Attendance: " + percentage + "%");
        Console.WriteLine("Grade: " + grade);

        // Task 3: Partial class
        Console.WriteLine("\nTASK 3: PARTIAL CLASS");

        AttendanceReport report =
            new AttendanceReport("Arun", 92);

        report.DisplayReport();

        // Task 4: Exception handling and ILogger
        Console.WriteLine("\nTASK 4: EXCEPTION HANDLING");

        using ILoggerFactory factory =
            LoggerFactory.Create(builder =>
                builder.AddConsole());

        ILogger<AttendanceService> logger =
            factory.CreateLogger<AttendanceService>();

        AttendanceService service =
            new AttendanceService(logger);

        try
        {
            service.ValidateAttendance(92);
            Console.WriteLine("Valid attendance data.");
        }
        catch (InvalidAttendanceException ex)
        {
            Console.WriteLine(ex.Message);
            Console.WriteLine("Reason: " + ex.InnerException?.Message);
        }

        try
        {
            service.ValidateAttendance(120);
        }
        catch (InvalidAttendanceException ex)
        {
            Console.WriteLine("Custom Exception: " + ex.Message);
            Console.WriteLine("Inner Exception: " +
                ex.InnerException?.Message);
        }

        // Task 5: Covariance
        Console.WriteLine("\nTASK 5: COVARIANCE");
        Console.WriteLine(
            "IEnumerable<T> is covariant: IEnumerable<RegularStudent> can be used as IEnumerable<Student>.");

        IEnumerable<RegularStudent> regularStudents =
            new List<RegularStudent>
            {
                new RegularStudent("Arun"),
                new RegularStudent("Priya")
            };

        IEnumerable<Student> students = regularStudents;

        foreach (Student student in students)
        {
            Console.WriteLine("Student: " + student.Name);
        }

        // Task 5: Contravariance
        Console.WriteLine("\nCONTRAVARIANCE");
        Console.WriteLine(
            "Action<T> is contravariant: an Action<Student> can process an assigned RegularStudent.");

        Action<Student> processStudent =
            student => Console.WriteLine(
                "Processed: " + student.Name);

        Action<RegularStudent> processRegularStudent =
            processStudent;

        processRegularStudent(new RegularStudent("Kumar"));

        Console.WriteLine("\nTASK 6: SEALED PARTIAL CLASS AND EXTENSION");
        Console.WriteLine(
            "AttendanceReport is sealed: it is a complete report model and not intended for inheritance.");
        Console.WriteLine(
            "Extension status: " +
            record1.GetAttendanceStatus());

        Console.WriteLine("\nALL TASKS COMPLETED");
    }
}
