namespace LegacyRenewalApp.PaymentMethods;

public class Invoice: IPaymentMethod
{
    public decimal Calculate(decimal amount)
    {
        return amount * 0m;
    }

    public string AdditionalInfo()
    {
        return "invoice payment; ";
    }
}