namespace LegacyRenewalApp;

public interface ISubscriptionRenewalServiceValidator
{
    void ValidateCustomerID(int customerID);
    void ValidateCustomer(Customer customer);
    void ValidatePlan(string planCode);
    void ValidatePaymentMethod(string paymentMethod);
    
    void ValidateSeatCount(int seatCount);
}