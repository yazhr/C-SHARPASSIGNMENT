
public class DiscountService
{
    private const decimal MaximumCombinedDiscountPercent = 30m;

    public decimal CalculateFinalPrice(
        decimal originalPrice,
        decimal couponPercent,
        decimal loyaltyPercent)
    {
        if (originalPrice < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(originalPrice));
        }

        if (couponPercent is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(couponPercent));
        }

        if (loyaltyPercent is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(loyaltyPercent));
        }

        decimal priceAfterCoupon =
            originalPrice * (1 - couponPercent / 100m);

        decimal priceAfterLoyalty =
            priceAfterCoupon * (1 - loyaltyPercent / 100m);

        decimal minimumFinalPrice =
            originalPrice * (1 - MaximumCombinedDiscountPercent / 100m);

        return Math.Max(priceAfterLoyalty, minimumFinalPrice);
    }
}
