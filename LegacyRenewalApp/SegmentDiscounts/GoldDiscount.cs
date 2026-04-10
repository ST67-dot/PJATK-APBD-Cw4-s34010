namespace LegacyRenewalApp.Discounts;

public class GoldDiscount : IDiscountSegment
{
    public string AdditionalInfo()
    {
        return "gold discount; ";
    }

    public decimal CalculateDiscount(decimal baseAmount)
    {
        return baseAmount * 0.10m;
    }
}