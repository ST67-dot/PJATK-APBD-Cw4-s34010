using System;
using LegacyRenewalApp.Discounts;
namespace LegacyRenewalApp;

public class DiscountSegmentFactory
{
    public static IDiscountSegment Get(string planCode)
    {
        var planRepository = new SubscriptionPlanRepository();
        var plan = planRepository.GetByCode(planCode);
        return planCode switch
        {
            "Silver" => new SilverDiscount(),
            "Gold" => new GoldDiscount(),
            "Platinum" => new PlatinumDiscount(),
            "Education" => plan.IsEducationEligible ? new EducationDiscount(): null,
            _ => null
        };
    }
}