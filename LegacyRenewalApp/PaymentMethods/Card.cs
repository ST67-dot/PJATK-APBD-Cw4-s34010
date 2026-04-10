namespace LegacyRenewalApp.PaymentMethods;

public class Card: IPaymentMethod
{
    public decimal Calculate(decimal amount)
    {
        return amount * 0.02m;
    }

    public string AdditionalInfo()
    {
        return "card payment fee; ";
    }
}