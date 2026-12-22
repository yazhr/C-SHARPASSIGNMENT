
using System;

public sealed partial class AttendanceReport
{
    public void DisplayReport()
    {
        Console.WriteLine("\n--- Attendance Report ---");
        Console.WriteLine($"Student Name: {StudentName}");
        Console.WriteLine($"Attendance: {AttendancePercentage}%");
        Console.WriteLine($"Grade: {GetGrade()}");
    }

    public string GetGrade()
    {
        return AttendancePercentage switch
        {
            >= 90 => "Excellent",
            >= 75 => "Good",
            >= 60 => "Average",
            >= 40 => "Poor",
            _ => "Very Poor"
        };
    }
}
