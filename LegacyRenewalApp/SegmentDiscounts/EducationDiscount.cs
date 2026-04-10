namespace LegacyRenewalApp.Discounts;

public class EducationDiscount: IDiscountSegment
{
    public string AdditionalInfo()
    {
        return "education discount; ";
    }

    public decimal CalculateDiscount(decimal baseAmount)
    {
        return baseAmount * 0.20m;
    }
}