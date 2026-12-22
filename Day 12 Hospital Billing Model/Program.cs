
using System;
using System.Collections.Generic;

// Task 4: Interface for payment behaviour
interface IPayable
{
    void PayBill();
}

// Task 1: Abstract Visit class
abstract class Visit : IPayable, IDisposable
{
    public string VisitId { get; }
    private bool disposed;

    // Static constructor
    static Visit()
    {
        Console.WriteLine("Hospital Billing System Initialized");
    }

    // Instance constructor
    protected Visit(string visitId)
    {
        VisitId = visitId;
    }

    // Abstract method
    public abstract double CalculateBill();

    // Common billing method
    public void DisplayBill()
    {
        Console.WriteLine("Visit ID: " + VisitId);
        Console.WriteLine("Bill Amount: Rs." + CalculateBill());
    }

    public void PayBill()
    {
        Console.WriteLine("Payment completed for " + VisitId);
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposed)
            return;

        if (disposing)
            Console.WriteLine("Visit resources released: " + VisitId);

        disposed = true;
    }

    public string BillingType()
    {
        return "General Visit";
    }

    // Static factory method
    public static Visit CreateVisit(string type, string id)
    {
        switch (type.ToLower())
        {
            case "outpatient":
                return OutpatientVisit.Create(id);

            case "inpatient":
                return InpatientVisit.Create(id);

            case "emergency":
                return EmergencyVisit.Create(id);

            default:
                throw new ArgumentException("Invalid visit type");
        }
    }
}

// Task 1: Outpatient visit
class OutpatientVisit : Visit
{
    private double consultationFee;

    private OutpatientVisit(string id, double fee) : base(id)
    {
        consultationFee = fee;
    }

    public static OutpatientVisit Create(string id)
    {
        return new OutpatientVisit(id, 500);
    }

    public override double CalculateBill()
    {
        return consultationFee;
    }

    public new string BillingType()
    {
        return "Outpatient Visit";
    }
}

// Task 1: Inpatient visit
class InpatientVisit : Visit
{
    private int days;
    private double roomCharge;

    private InpatientVisit(string id, int days, double charge)
        : base(id)
    {
        this.days = days;
        roomCharge = charge;
    }

    public static InpatientVisit Create(string id)
    {
        return new InpatientVisit(id, 3, 2000);
    }

    public override double CalculateBill()
    {
        return days * roomCharge;
    }
}

// Task 1: Emergency visit
class EmergencyVisit : Visit
{
    private double treatmentFee;
    private double emergencyCharge;

    private EmergencyVisit(string id, double treatment, double emergency)
        : base(id)
    {
        treatmentFee = treatment;
        emergencyCharge = emergency;
    }

    public static EmergencyVisit Create(string id)
    {
        return new EmergencyVisit(id, 3000, 1000);
    }

    public override double CalculateBill()
    {
        return treatmentFee + emergencyCharge;
    }
}

// Task 2: Patient class
class Patient
{
    public string Name { get; set; }

    public Patient(string name) : this(name, "Not Assigned")
    {
    }

    public Patient(string name, string status)
    {
        Name = name;
        Console.WriteLine("Patient created: " + Name);
    }
}

// Task 2: Doctor class
class Doctor
{
    public string Name { get; set; }

    public Doctor(string name)
    {
        Name = name;
    }
}

// Task 2: Composition
class HospitalRecord
{
    private Patient patient;
    private Doctor doctor;
    private Visit visit;

    public HospitalRecord(Patient patient, Doctor doctor, Visit visit)
    {
        this.patient = patient;
        this.doctor = doctor;
        this.visit = visit;
    }

    // Method overloading - without discount
    public double CalculateBill()
    {
        return visit.CalculateBill();
    }

    // Method overloading - with discount
    public double CalculateBill(double discount)
    {
        return visit.CalculateBill() - discount;
    }

    public void DisplayRecord()
    {
        Console.WriteLine("Patient: " + patient.Name);
        Console.WriteLine("Doctor: " + doctor.Name);
        visit.DisplayBill();
    }
}

// Main program
class Program
{
    static void Main()
    {
        Console.WriteLine("\n===== HOSPITAL BILLING SYSTEM =====");

        Patient p1 = new Patient("Arun");
        Doctor d1 = new Doctor("Dr. Kumar");

        List<HospitalRecord> records = new List<HospitalRecord>();

        Visit v1 = Visit.CreateVisit("outpatient", "V101");
        Visit v2 = Visit.CreateVisit("inpatient", "V102");
        Visit v3 = Visit.CreateVisit("emergency", "V103");

        records.Add(new HospitalRecord(p1, d1, v1));
        records.Add(new HospitalRecord(
            new Patient("Priya"), new Doctor("Dr. Ravi"), v2));
        records.Add(new HospitalRecord(
            new Patient("Kavin"), new Doctor("Dr. John"), v3));

        Console.WriteLine("\n===== BILL SUMMARY =====");

        // Task 5: Polymorphic loop
        foreach (HospitalRecord record in records)
        {
            record.DisplayRecord();
            Console.WriteLine("Final Bill: Rs." + record.CalculateBill());
            Console.WriteLine("--------------------------");
        }

        // Method overloading demonstration
        Console.WriteLine("\n===== DISCOUNT BILL =====");
        Console.WriteLine("Original Bill: Rs." + records[0].CalculateBill());
        Console.WriteLine("Discounted Bill: Rs." + records[0].CalculateBill(100));

        // Interface demonstration
        Console.WriteLine("\n===== PAYMENT =====");
        v1.PayBill();

        Console.WriteLine("\n===== OOP EXPLANATION =====");
        Console.WriteLine(
            "Abstract class: Visit owns shared visit state and billing behavior.");
        Console.WriteLine(
            "Interface: IPayable defines payment capability without requiring a visit hierarchy.");
        Console.WriteLine(
            "Inheritance is wrong here for Patient or Doctor: a patient is not a doctor or visit.");
        Console.WriteLine(
            "Composition is used because a HospitalRecord contains a Patient, Doctor, and Visit.");
        Console.WriteLine(
            "Method hiding example: OutpatientVisit.BillingType() hides Visit.BillingType().");
        Console.WriteLine(
            "Base reference: " + ((Visit)v1).BillingType());
        Console.WriteLine(
            "Derived reference: " + ((OutpatientVisit)v1).BillingType());

        v1.Dispose();

        Console.WriteLine("\nProgram Completed");
    }
}
