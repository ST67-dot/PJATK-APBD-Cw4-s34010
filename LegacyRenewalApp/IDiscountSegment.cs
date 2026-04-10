namespace LegacyRenewalApp;

public interface IDiscountSegment
{
    string AdditionalInfo();
    decimal CalculateDiscount(decimal baseAmount);
    
}