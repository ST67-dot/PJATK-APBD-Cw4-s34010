namespace LegacyRenewalApp;

public class CountryTaxRateFactory
{
    public static ICountryTaxRate Get(string countryName)
    {
        return countryName switch
        {
            "Poland" => new PolandTaxRate(),
            "Germany" => new GermanyTaxRate(),
            "Czech Republic" => new CzechRepublicTaxRate(),
            "Norway" => new NorwayTaxRate(),
            _ => null
        };
    }
}