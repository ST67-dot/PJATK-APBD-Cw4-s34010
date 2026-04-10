namespace LegacyRenewalApp.PlanDiscounts;

public class StartPlanFee: IPlanFee
{
    public decimal Get()
    {
        return 250m;
    }
}