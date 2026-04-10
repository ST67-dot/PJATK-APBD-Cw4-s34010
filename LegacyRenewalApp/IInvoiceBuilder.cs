
namespace LegacyRenewalApp;

public interface IInvoiceBuilder
{
    RenewalInvoice BuildInvoice(int customerId, string normalizedPlanCode, Customer customer,
        string normalizedPaymentMethod, int seatCount, decimal baseAmount, decimal discountAmount,decimal supportFee,
        decimal paymentFee, decimal taxAmount, decimal finalAmount,string notes);
}