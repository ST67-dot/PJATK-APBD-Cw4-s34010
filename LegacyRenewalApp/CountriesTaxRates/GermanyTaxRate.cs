namespace LegacyRenewalApp;

public class GermanyTaxRate: ICountryTaxRate
{
    public decimal Get()
    {
        return 0.19m;
    }
}