namespace LegacyRenewalApp.PlanDiscounts;

public class EnterprisePlanFee: IPlanFee
{
    public decimal Get()
    {
        return 700m;
    }
}