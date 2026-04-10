namespace LegacyRenewalApp;

public class CzechRepublicTaxRate: ICountryTaxRate
{
    public decimal Get()
    {
        return 0.21m;
    }
}