namespace LegacyRenewalApp;

public class NorwayTaxRate: ICountryTaxRate
{
    public decimal Get()
    {
        return 0.25m;
    }
}