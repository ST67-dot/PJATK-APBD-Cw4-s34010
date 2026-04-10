namespace LegacyRenewalApp;

public interface IPaymentMethod
{
    decimal Calculate(decimal amount);
    string AdditionalInfo();
}