namespace LegacyRenewalApp.PlanDiscounts;

public class ProPlanFee: IPlanFee
{
    public decimal Get()
    {
        return 400m;
    }
}