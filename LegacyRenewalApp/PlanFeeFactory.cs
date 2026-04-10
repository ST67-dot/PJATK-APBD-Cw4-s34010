using LegacyRenewalApp.PlanDiscounts;

namespace LegacyRenewalApp;

public class PlanFeeFactory
{
    public static IPlanFee Get(string planCode)
    {
        return planCode switch
        {
            "Start" => new StartPlanFee(),
            "Pro" => new ProPlanFee(),
            "Enterprise" => new EnterprisePlanFee(),
            _ => null
        };
    }
}