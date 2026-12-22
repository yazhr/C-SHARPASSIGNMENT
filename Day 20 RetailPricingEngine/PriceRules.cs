namespace RetailPricingEngine;

public sealed class PriceRules
{
    public decimal MinimumMarginPercent { get; } = 5m;

    public decimal CalculatePrice(
        decimal originalPrice,
        decimal couponPercent = 0m,
        decimal loyaltyPercent = 0m)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(originalPrice);
        ValidatePercent(couponPercent, nameof(couponPercent));
        ValidatePercent(loyaltyPercent, nameof(loyaltyPercent));

        decimal couponMultiplier = 1m - couponPercent / 100m;
        decimal loyaltyMultiplier = 1m - loyaltyPercent / 100m;
        decimal finalPrice = originalPrice * couponMultiplier * loyaltyMultiplier;

        return decimal.Round(finalPrice, 2);
    }

    private static void ValidatePercent(decimal percent, string parameterName)
    {
        if (percent is < 0m or > 100m)
            throw new ArgumentOutOfRangeException(parameterName);
    }
}
