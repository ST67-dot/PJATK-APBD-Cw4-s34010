namespace LegacyRenewalApp.PaymentMethods;

public class BankTransfer: IPaymentMethod
{
    public decimal Calculate(decimal amount)
    {
        return amount * 0.01m;
    }

    public string AdditionalInfo()
    {
        return "bank transfer fee; ";
    }
}