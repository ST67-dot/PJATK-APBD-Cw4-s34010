namespace LegacyRenewalApp.Discounts;

public class PlatinumDiscount: IDiscountSegment
{
    public string AdditionalInfo()
    {
        return "platinum discount; ";
    }

    public decimal CalculateDiscount(decimal baseAmount)
    {
        return baseAmount * 0.15m;
    }
}