using LegacyRenewalApp.PaymentMethods;
using System;
namespace LegacyRenewalApp;

public class PaymentMethodFactory
{
    public static IPaymentMethod Get(string paymentMethod)
    {
        return paymentMethod switch
        {
            "CARD" => new Card(),
            "BANK_TRANSFER"=> new BankTransfer(),
            "PAYPAL" => new Paypal(),
            "INVOICE" => new Invoice(),
            _ => throw new ArgumentException("Unsupported payment method")
        };
    }
}