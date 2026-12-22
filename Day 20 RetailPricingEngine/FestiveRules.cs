namespace RetailPricingEngine;

public sealed class FestiveRules
{
    // Stash drill: unfinished validation note.
    public const decimal MaximumFestiveDiscountPercent = 20m;

    public decimal ApplyFestiveDiscount(decimal price, decimal festivePercent)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(price);

        if (festivePercent is < 0m or > MaximumFestiveDiscountPercent)
            throw new ArgumentOutOfRangeException(
                nameof(festivePercent),
                $"Festive discount must be from 0% to {MaximumFestiveDiscountPercent}%.");

        return decimal.Round(price * (1m - festivePercent / 100m), 2);
    }
}
