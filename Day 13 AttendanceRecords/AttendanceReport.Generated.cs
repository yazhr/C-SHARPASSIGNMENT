
using System;

public sealed partial class AttendanceReport
{
    public string StudentName { get; set; }
    public double AttendancePercentage { get; set; }

    public AttendanceReport(string studentName, double percentage)
    {
        StudentName = studentName;
        AttendancePercentage = percentage;
    }
}
