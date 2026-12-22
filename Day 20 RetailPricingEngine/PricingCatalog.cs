namespace RetailPricingEngine;

public sealed class PricingCatalog
{
    public const string CatalogSource = "RetailCatalog";

    public decimal GetBasePrice(string sku)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sku);
        return 100m;
    }
}
