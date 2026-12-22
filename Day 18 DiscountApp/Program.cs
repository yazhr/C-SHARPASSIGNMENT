namespace Day_18_DiscountApp
{
    internal class Program
    {
        static void Main()
        {
            DiscountService service = new();
            decimal finalPrice = service.CalculateFinalPrice(1000m, 20m, 10m);

            Console.WriteLine($"$1,000 with 20% coupon and 10% loyalty reward:");
            Console.WriteLine($"Final price: {finalPrice:F2}");
        }
    }
}
