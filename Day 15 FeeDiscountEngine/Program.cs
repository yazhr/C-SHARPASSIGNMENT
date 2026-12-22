using System;
using System.Collections.Generic;
using System.Linq;

delegate void FeeUpdater(ref decimal fee);

delegate decimal DiscountCalculator(
    decimal fee,
    decimal rate = 0.05m);

class Student
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string ClassName { get; set; }
    public decimal Fee { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalFee => Fee - DiscountAmount;
}

class FeeEngine
{
    public event Action<decimal>? DiscountApplied;

    public Func<decimal, decimal> Rule { get; }

    public FeeEngine(Func<decimal, decimal> rule)
    {
        Rule = rule;
    }

    public decimal Apply(decimal fee)
    {
        decimal finalFee = Rule(fee);
        DiscountApplied?.Invoke(fee - finalFee);
        return finalFee;
    }
}

class Program
{
    static decimal CalculateFinalFee(decimal fee, decimal discount)
        => fee - discount;

    static void Main()
    {
        Console.WriteLine("TASK 1: DISCOUNT ENGINE");

        Func<decimal, decimal> earlyBird = fee => fee * 0.90m;
        Func<decimal, decimal> sibling = fee => fee * 0.95m;
        Func<decimal, decimal> scholarship = fee => fee * 0.80m;

        List<Func<decimal, decimal>> discounts =
        [
            earlyBird,
            sibling,
            scholarship
        ];

        decimal originalFee = 10000m;
        decimal finalFee = discounts.Aggregate(
            originalFee,
            (currentFee, discount) => discount(currentFee));

        Console.WriteLine($"Original Fee: {originalFee}");
        Console.WriteLine($"Final Fee: {finalFee}");

        decimal afterEarlyBird = earlyBird(originalFee);
        decimal afterSibling = sibling(afterEarlyBird);

        Console.WriteLine($"After Early Bird: {afterEarlyBird}");
        Console.WriteLine($"After Sibling: {afterSibling}");
        Console.WriteLine(
            $"After Scholarship: {scholarship(afterSibling)}");

        Console.WriteLine("\nTASK 2: LAMBDA EXPRESSIONS");

        DiscountCalculator calculateDiscount =
            (decimal fee, decimal rate = 0.05m) => fee * rate;

        Console.WriteLine(
            $"Default Discount: {calculateDiscount(10000m)}");
        Console.WriteLine(
            $"Custom Discount: {calculateDiscount(10000m, 0.10m)}");
        Console.WriteLine(
            $"Expression-bodied result: {CalculateFinalFee(10000m, 500m)}");

        decimal feeAmount = 10000m;
        FeeUpdater reduceFee = (ref decimal fee) => fee -= 500m;
        reduceFee(ref feeAmount);
        Console.WriteLine($"Fee after ref update: {feeAmount}");

        Predicate<decimal> hasScholarship = fee => fee >= 10000m;
        Action<string> printStatus = status =>
            Console.WriteLine($"Discount status: {status}");

        printStatus(
            hasScholarship(10000m)
                ? "Scholarship eligible"
                : "Not eligible");

        decimal bonus = 200m;
        Func<decimal, decimal> closureDiscount =
            fee => fee - bonus;

        Console.WriteLine(
            $"Closure discount result: {closureDiscount(10000m)}");

        FeeEngine eventEngine =
            new FeeEngine(fee => fee * 0.90m);

        eventEngine.DiscountApplied += discount =>
            Console.WriteLine(
                $"Event: Discount applied = {discount}");

        Console.WriteLine(
            $"Fee after event engine: {eventEngine.Apply(10000m)}");

        Console.WriteLine("\nTASK 3: IENUMERABLE AND IQUERYABLE");

        List<int> fees =
        [
            5000,
            8000,
            10000,
            12000,
            15000
        ];

        IEnumerable<int> enumerableResult =
            fees.Where(fee => fee >= 10000);

        IQueryable<int> queryableResult =
            fees.AsQueryable().Where(fee => fee >= 10000);

        Console.WriteLine("IEnumerable result:");
        foreach (int fee in enumerableResult)
            Console.WriteLine(fee);

        Console.WriteLine("IQueryable result:");
        foreach (int fee in queryableResult)
            Console.WriteLine(fee);

        Console.WriteLine(
            "IEnumerable executes LINQ in memory.");
        Console.WriteLine(
            "IQueryable builds an expression for provider-side execution.");
        Console.WriteLine(
            "ToList too early materializes data and prevents later provider-side filtering.");

        var querySyntaxResult =
            from fee in fees
            where fee >= 10000
            select fee;

        Console.WriteLine("LINQ query syntax:");
        foreach (int fee in querySyntaxResult)
            Console.WriteLine(fee);

        var methodSyntaxResult =
            fees
                .Where(fee => fee >= 10000)
                .Select(fee => fee);

        Console.WriteLine("LINQ method syntax:");
        foreach (int fee in methodSyntaxResult)
            Console.WriteLine(fee);

        var deferredQuery =
            fees.Where(fee => fee > 8000);

        fees.Add(20000);

        Console.WriteLine("Deferred execution result:");
        foreach (int fee in deferredQuery)
            Console.WriteLine(fee);

        var earlyList =
            fees.Where(fee => fee > 8000).ToList();

        fees.Add(25000);

        Console.WriteLine($"ToList Count: {earlyList.Count}");
        Console.WriteLine($"Original List Count: {fees.Count}");

        Console.WriteLine("\nTASK 4: CLASS-WISE FEE REPORT");

        List<Student> students =
        [
            new Student { Id = 1, Name = "Arun", ClassName = "10A", Fee = 10000m, DiscountAmount = 1000m },
            new Student { Id = 2, Name = "Priya", ClassName = "10A", Fee = 12000m, DiscountAmount = 2000m },
            new Student { Id = 3, Name = "Kavin", ClassName = "10B", Fee = 15000m, DiscountAmount = 3000m },
            new Student { Id = 4, Name = "Meena", ClassName = "10B", Fee = 10000m, DiscountAmount = 1500m },
            new Student { Id = 5, Name = "Ravi", ClassName = "10A", Fee = 8000m, DiscountAmount = 500m }
        ];

        var classReport =
            students
                .GroupBy(student => student.ClassName)
                .Select(group => new
                {
                    ClassName = group.Key,
                    TotalFee = group.Sum(student => student.FinalFee),
                    AverageDiscount =
                        group.Average(student => student.DiscountAmount),
                    HighestDiscount =
                        group.Max(student => student.DiscountAmount)
                });

        foreach (var report in classReport)
        {
            Console.WriteLine($"\nClass: {report.ClassName}");
            Console.WriteLine($"Total Fee: {report.TotalFee}");
            Console.WriteLine(
                $"Average Discount: {report.AverageDiscount:F2}");
            Console.WriteLine(
                $"Highest Discount: {report.HighestDiscount}");
        }

        Console.WriteLine("\nTASK 5: BEFORE AND AFTER REFACTORING");

        decimal oldFee = 10000m;
        if (oldFee >= 10000m)
            oldFee -= oldFee * 0.10m;

        Func<decimal, decimal> applyDiscount =
            fee => fee >= 10000m ? fee * 0.90m : fee;

        decimal newFee = applyDiscount(10000m);

        Console.WriteLine($"Before Refactoring: {oldFee}");
        Console.WriteLine($"After Refactoring: {newFee}");
    }
}
