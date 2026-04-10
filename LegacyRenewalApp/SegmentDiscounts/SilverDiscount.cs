namespace LegacyRenewalApp.Discounts;

public class SilverDiscount: IDiscountSegment
{
    public string AdditionalInfo()
    {
        return "silver discount; ";
    }

    public decimal CalculateDiscount(decimal baseAmount)
    {
        return baseAmount * 0.05m;
    }
}