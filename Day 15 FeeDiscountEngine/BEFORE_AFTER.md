# Procedural to Delegate/LINQ Comparison

## Before

```csharp
decimal oldFee = 10000m;

if (oldFee >= 10000m)
{
    oldFee -= oldFee * 0.10m;
}
```

The procedural version uses an explicit conditional and mutates the fee variable.

## After

```csharp
Func<decimal, decimal> applyDiscount =
    fee => fee >= 10000m ? fee * 0.90m : fee;

decimal newFee = applyDiscount(10000m);
```

The refactored version separates the rule behind a delegate, makes the threshold and calculation explicit, and avoids fee mutation.

## Result

Both approaches produce `9000` for a `10000` fee. The delegate version is easier to reuse and compose with additional rules.

// Custom delegate with ref modifier
delegate void FeeUpdater(ref decimal fee);

// Custom delegate with default parameter
delegate decimal DiscountCalculator(
    decimal fee,
    decimal rate = 0.05m
);

// STUDENT CLASS

class Student
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string ClassName { get; set; }
    public decimal Fee { get; set; }
    public decimal DiscountAmount { get; set; }

    // Expression-bodied property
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
    // Expression-bodied member
    static decimal CalculateFinalFee(decimal fee, decimal discount)
        => fee - discount;

    static void Main()
    {
        // TASK 1: DISCOUNT ENGINE

        Console.WriteLine("TASK 1: DISCOUNT ENGINE");

        // Create discount rules using Func delegates

        Func<decimal, decimal> earlyBird =
            fee => fee * 0.90m;

        Func<decimal, decimal> sibling =
            fee => fee * 0.95m;

        Func<decimal, decimal> scholarship =
            fee => fee * 0.80m;

        // Store discount rules in a list

        List<Func<decimal, decimal>> discounts = new()
        {
            earlyBird,
            sibling,
            scholarship
        };

        // Original school fee

        decimal originalFee = 10000m;

        // Apply discounts using Aggregate

        decimal finalFee = discounts.Aggregate(
            originalFee,
            (currentFee, discount) => discount(currentFee)
        );

        Console.WriteLine($"Original Fee: {originalFee}");
        Console.WriteLine($"Final Fee: {finalFee}");

        Console.WriteLine("\nDiscount Order:");

        Console.WriteLine($"After Early Bird: {earlyBird(originalFee)}");

        decimal afterEarlyBird = earlyBird(originalFee);

        Console.WriteLine($"After Sibling: {sibling(afterEarlyBird)}");

        decimal afterSibling = sibling(afterEarlyBird);

        Console.WriteLine($"After Scholarship: {scholarship(afterSibling)}");


        // TASK 2: EXPRESSION-BODIED MEMBERS AND LAMBDAS

        Console.WriteLine("\nTASK 2: LAMBDA EXPRESSIONS");

        // Lambda with default parameter value

        DiscountCalculator calculateDiscount =
            (decimal fee, decimal rate = 0.05m) => fee * rate;

        Console.WriteLine(
            $"Default Discount: {calculateDiscount(10000m)}"
        );

        Console.WriteLine(
            $"Custom Discount: {calculateDiscount(10000m, 0.10m)}"
        );

        // Expression-bodied method

        decimal finalAmount = CalculateFinalFee(10000m, 500m);

        Console.WriteLine(
            $"Final Fee using expression-bodied method: {finalAmount}"
        );

        // Lambda with ref modifier

        decimal feeAmount = 10000m;

        FeeUpdater reduceFee = (ref decimal fee) =>
        {
            fee -= 500m;
        };

        reduceFee(ref feeAmount);

        Console.WriteLine($"Fee after modification: {feeAmount}");

        Predicate<decimal> hasScholarship =
            fee => fee >= 10000m;

        Action<string> printStatus =
            status => Console.WriteLine(
                $"Discount status: {status}");

        printStatus(
            hasScholarship(10000m)
                ? "Scholarship eligible"
                : "Not eligible");

        decimal bonus = 200m;
        Func<decimal, decimal> closureDiscount =
            fee => fee - bonus;

        Console.WriteLine(
            $"Closure discount: {closureDiscount(10000m)}");

        FeeEngine eventEngine =
            new FeeEngine(fee => fee * 0.90m);

        eventEngine.DiscountApplied +=
            discount => Console.WriteLine(
                $"Event: Discount applied = {discount}");

        decimal eventFee = eventEngine.Apply(10000m);
        Console.WriteLine(
            $"Fee after event engine: {eventFee}");


        // TASK 3: IENUMERABLE AND IQUERYABLE

        Console.WriteLine("\nTASK 3: IENUMERABLE AND IQUERYABLE");

        // Create fee collection

        List<int> fees = new()
        {
            5000, 8000, 10000, 12000, 15000
        };

        // 1. IENUMERABLE

        IEnumerable<int> enumerableResult =
            fees.Where(fee => fee >= 10000);

        Console.WriteLine("\nIEnumerable Result:");

        foreach (var fee in enumerableResult)
        {
            Console.WriteLine(fee);
        }

        // 2. IQUERYABLE

        IQueryable<int> queryableResult =
            fees.AsQueryable().Where(fee => fee >= 10000);

        Console.WriteLine("\nIQueryable Result:");

        foreach (var fee in queryableResult)
        {
            Console.WriteLine(fee);
        }

        Console.WriteLine(
            "\nIEnumerable: LINQ runs in memory and executes on the collection.");
        Console.WriteLine(
            "IQueryable: expression trees can be translated for the data provider.");
        Console.WriteLine(
            "ToList too early materializes all matching rows, so later filtering is no longer provider-side.");

        // 3. LINQ QUERY SYNTAX

        var querySyntaxResult =
            from fee in fees
            where fee >= 10000
            select fee;

        Console.WriteLine("\nLINQ Query Syntax:");

        foreach (var fee in querySyntaxResult)
        {
            Console.WriteLine(fee);
        }

        // 4. LINQ METHOD SYNTAX

        var methodSyntaxResult = fees
            .Where(fee => fee >= 10000)
            .Select(fee => fee);

        Console.WriteLine("\nLINQ Method Syntax:");

        foreach (var fee in methodSyntaxResult)
        {
            Console.WriteLine(fee);
        }

        // 5. DEFERRED EXECUTION

        var deferredQuery =
            fees.Where(fee => fee > 8000);

        // Add new fee after creating query

        fees.Add(20000);

        Console.WriteLine("\nDeferred Execution Result:");

        foreach (var fee in deferredQuery)
        {
            Console.WriteLine(fee);
        }

        // 6. TOLIST DEMONSTRATION

        var earlyList =
            fees.Where(fee => fee > 8000).ToList();

        // Add another fee after ToList()

        fees.Add(25000);

        Console.WriteLine("\nToList Demonstration:");

        Console.WriteLine($"ToList Count: {earlyList.Count}");

        Console.WriteLine($"Original List Count: {fees.Count}");


        // TASK 4: LINQ GROUPING AND AGGREGATION

        Console.WriteLine("\nTASK 4: CLASS-WISE FEE REPORT");

        // Create student records

        List<Student> students = new()
        {
            new Student
            {
                Id = 1,
                Name = "Arun",
                ClassName = "10A",
                Fee = 10000m,
                DiscountAmount = 1000m
            },

            new Student
            {
                Id = 2,
                Name = "Priya",
                ClassName = "10A",
                Fee = 12000m,
                DiscountAmount = 2000m
            },

            new Student
            {
                Id = 3,
                Name = "Kavin",
                ClassName = "10B",
                Fee = 15000m,
                DiscountAmount = 3000m
            },

            new Student
            {
                Id = 4,
                Name = "Meena",
                ClassName = "10B",
                Fee = 10000m,
                DiscountAmount = 1500m
            },

            new Student
            {
                Id = 5,
                Name = "Ravi",
                ClassName = "10A",
                Fee = 8000m,
                DiscountAmount = 500m
            }
        };

        // Group students and calculate fee report

        var classReport = students
            .GroupBy(student => student.ClassName)
            .Select(group => new
            {
                ClassName = group.Key,

                TotalFee = group.Sum(s => s.FinalFee),

                AverageDiscount = group.Average(s => s.DiscountAmount),

                HighestDiscount = group.Max(s => s.DiscountAmount)
            });

        // Display class-wise report

        foreach (var report in classReport)
        {
            Console.WriteLine($"\nClass: {report.ClassName}");

            Console.WriteLine($"Total Fee: {report.TotalFee}");

            Console.WriteLine($"Average Discount: {report.AverageDiscount:F2}");

            Console.WriteLine($"Highest Discount: {report.HighestDiscount}");
        }


        // TASK 5: PROCEDURAL CODE REFACTORING

        Console.WriteLine("\nTASK 5: BEFORE AND AFTER REFACTORING");

        // BEFORE: PROCEDURAL APPROACH

        decimal oldFee = 10000m;

        if (oldFee >= 10000m)
        {
            oldFee = oldFee - (oldFee * 0.10m);
        }

        Console.WriteLine($"Before Refactoring: {oldFee}");

        // AFTER: DELEGATE AND LAMBDA APPROACH

        Func<decimal, decimal> applyDiscount =
            fee => fee >= 10000m ? fee * 0.90m : fee;

        decimal newFee = applyDiscount(10000m);

        Console.WriteLine($"After Refactoring: {newFee}");
    }
}
