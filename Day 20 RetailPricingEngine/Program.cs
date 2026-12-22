using RetailPricingEngine;

Console.WriteLine("Retail Pricing Engine");
Console.WriteLine("Catalog: RetailCatalog");

var rules = new PriceRules();
decimal finalPrice = rules.CalculatePrice(100m, couponPercent: 10m, loyaltyPercent: 5m);
Console.WriteLine($"Sample final price: {finalPrice:F2}");

var festiveRules = new FestiveRules();
decimal festivePrice = festiveRules.ApplyFestiveDiscount(100m, 15m);
Console.WriteLine($"Festive sample price: {festivePrice:F2}");
