namespace LegacyRenewalApp.PaymentMethods;

public class Paypal: IPaymentMethod
{
    public decimal Calculate(decimal amount)
    {
        return amount * 0.035m;
    }

    public string AdditionalInfo()
    {
        return "paypal fee; ";
    }
}