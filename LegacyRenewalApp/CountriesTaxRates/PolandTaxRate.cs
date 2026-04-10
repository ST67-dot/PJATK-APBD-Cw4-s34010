namespace LegacyRenewalApp;

public class PolandTaxRate: ICountryTaxRate
{
    public decimal Get()
    {
        return 0.23m;
    }
}