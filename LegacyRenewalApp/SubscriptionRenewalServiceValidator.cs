using System;
namespace LegacyRenewalApp;

public class SubscriptionRenewalServiceValidator: ISubscriptionRenewalServiceValidator
{
    public void ValidateCustomerID(int customerId)
    {
        if (customerId <= 0)
        {
            throw new ArgumentException("Customer id must be positive");
        }
    }

    public void ValidateCustomer(Customer customer)
    {
        if (!customer.IsActive)
        {
            throw new InvalidOperationException("Inactive customers cannot renew subscriptions");
        }
    }

    public void ValidatePlan(string planCode)
    {
        if (string.IsNullOrWhiteSpace(planCode))//g
        {
            throw new ArgumentException("Plan code is required");
        }
    }

    public void ValidatePaymentMethod(string paymentMethod)
    {
        if (string.IsNullOrWhiteSpace(paymentMethod))
        {
            throw new ArgumentException("Payment method is required");
        }
    }

    public void ValidateSeatCount(int seatCount)
    {
        if (seatCount <= 0)
        {
            throw new ArgumentException("Seat count must be positive");
        }
    }
}