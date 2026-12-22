
using NUnit.Framework;

[TestFixture]
public class DiscountServiceTests
{
    [Test]
    public void CalculateFinalPrice_AppliesLoyaltyAfterCoupon()
    {
        var service = new DiscountService();

        decimal result = service.CalculateFinalPrice(
            1000m, 20m, 10m);

        Assert.That(result, Is.EqualTo(720m));
    }

    [Test]
    public void CalculateFinalPrice_CapsCombinedDiscountAtThirtyPercent()
    {
        var service = new DiscountService();

        decimal result = service.CalculateFinalPrice(
            1000m, 25m, 20m);

        Assert.That(result, Is.EqualTo(700m));
    }

    [TestCaseSource(nameof(ValidPriceCases))]
    public void CalculateFinalPrice_HandlesBoundaryAndSingleDiscountCases(
        decimal originalPrice,
        decimal couponPercent,
        decimal loyaltyPercent,
        decimal expectedPrice)
    {
        var service = new DiscountService();

        decimal result = service.CalculateFinalPrice(
            originalPrice, couponPercent, loyaltyPercent);

        Assert.That(result, Is.EqualTo(expectedPrice));
    }

    [TestCaseSource(nameof(InvalidInputCases))]
    public void CalculateFinalPrice_RejectsInvalidInputs(
        decimal originalPrice,
        decimal couponPercent,
        decimal loyaltyPercent,
        string expectedParameter)
    {
        var service = new DiscountService();

        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => service.CalculateFinalPrice(
                originalPrice, couponPercent, loyaltyPercent));

        Assert.That(exception!.ParamName, Is.EqualTo(expectedParameter));
    }

    private static IEnumerable<TestCaseData> ValidPriceCases()
    {
        yield return new TestCaseData(1000m, 0m, 0m, 1000m);
        yield return new TestCaseData(1000m, 20m, 0m, 800m);
        yield return new TestCaseData(1000m, 0m, 10m, 900m);
        yield return new TestCaseData(0m, 20m, 10m, 0m);
        yield return new TestCaseData(1000m, 100m, 0m, 700m);
        yield return new TestCaseData(1000m, 20m, 12.5m, 700m);
        yield return new TestCaseData(decimal.MaxValue, 0m, 0m, decimal.MaxValue);
    }

    private static IEnumerable<TestCaseData> InvalidInputCases()
    {
        yield return new TestCaseData(-1m, 0m, 0m, "originalPrice");
        yield return new TestCaseData(100m, -1m, 0m, "couponPercent");
        yield return new TestCaseData(100m, 0m, 101m, "loyaltyPercent");
    }
}
