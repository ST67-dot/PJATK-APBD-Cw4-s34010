using System;

namespace LegacyRenewalApp
{
    public class SubscriptionRenewalService
    {
        private readonly ISubscriptionRenewalServiceValidator _validator;
        private readonly IInvoiceBuilder _invoiceBuilder;
        public SubscriptionRenewalService()
            : this(new SubscriptionRenewalServiceValidator(), new InvoiceBuilder())
        {
        }
        public SubscriptionRenewalService(ISubscriptionRenewalServiceValidator validator, IInvoiceBuilder invoiceBuilder)
        {
            _validator = validator ?? throw new ArgumentNullException(nameof(validator));
            _invoiceBuilder = new InvoiceBuilder();
        }
        public RenewalInvoice CreateRenewalInvoice(
            int customerId,
            string planCode,
            int seatCount,
            string paymentMethod,
            bool includePremiumSupport,
            bool useLoyaltyPoints)
        {
            
            _validator.ValidateCustomerID(customerId);
            _validator.ValidateSeatCount(seatCount);
            _validator.ValidatePlan(planCode);
            _validator.ValidatePaymentMethod(paymentMethod);
            var customerRepository = new CustomerRepository();
            var customer = customerRepository.GetById(customerId);
            _validator.ValidateCustomer(customer);
            
            string normalizedPlanCode = planCode.Trim().ToUpperInvariant();
            string normalizedPaymentMethod = paymentMethod.Trim().ToUpperInvariant();
            
            var planRepository = new SubscriptionPlanRepository();
            var plan = planRepository.GetByCode(normalizedPlanCode);
            
            decimal baseAmount = (plan.MonthlyPricePerSeat * seatCount * 12m) + plan.SetupFee;
            decimal discountAmount = 0m;
            string notes = string.Empty;

            var customerSegmentDiscount = DiscountSegmentFactory.Get(normalizedPlanCode);
            if (customerSegmentDiscount != null)
            {
                discountAmount += customerSegmentDiscount.CalculateDiscount(baseAmount);
                notes += customerSegmentDiscount.AdditionalInfo();
            }
            
            discountAmount = YearsWithCompanyDiscount(customer, discountAmount, baseAmount, ref notes);

            discountAmount = SeatCountDiscount(seatCount, discountAmount, baseAmount, ref notes);

            discountAmount = LoyaltyPointsDiscount(useLoyaltyPoints, customer, discountAmount, ref notes);

            decimal subtotalAfterDiscount = baseAmount - discountAmount;
            subtotalAfterDiscount = MinDiscountedSubtotal(subtotalAfterDiscount, ref notes);

            decimal supportFee = 0m;
            if (includePremiumSupport)
            {
                var premiumSupport = PlanFeeFactory.Get(normalizedPlanCode);
                if (premiumSupport != null)
                {
                    supportFee = premiumSupport.Get();
                    notes += "premium support included; ";
                }
            }

            decimal paymentFee = 0m;
            var paymentMethodInfo = PaymentMethodFactory.Get(normalizedPaymentMethod);
            paymentFee = paymentMethodInfo.Calculate((subtotalAfterDiscount + supportFee));
            notes += paymentMethodInfo.AdditionalInfo();

            decimal taxRate = 0.20m;
            var CountryTaxRate = CountryTaxRateFactory.Get(customer.Country);
            if (CountryTaxRate != null)
            {
                taxRate = CountryTaxRate.Get();
            }
            decimal taxBase = subtotalAfterDiscount + supportFee + paymentFee;
            decimal taxAmount = taxBase * taxRate;
            decimal finalAmount = taxBase + taxAmount;

            if (finalAmount < 500m)
            {
                finalAmount = 500m;
                notes += "minimum invoice amount applied; ";
            }

            var invoice = _invoiceBuilder.BuildInvoice(customerId, normalizedPlanCode, customer, normalizedPaymentMethod
                , seatCount, baseAmount, discountAmount, supportFee, paymentFee, taxAmount, finalAmount, notes);

            LegacyBillingGateway.SaveInvoice(invoice);

            if (!string.IsNullOrWhiteSpace(customer.Email))
            {
                string subject = "Subscription renewal invoice";
                string body =
                    $"Hello {customer.FullName}, your renewal for plan {normalizedPlanCode} " +
                    $"has been prepared. Final amount: {invoice.FinalAmount:F2}.";

                LegacyBillingGateway.SendEmail(customer.Email, subject, body);
            }

            return invoice;
        }

        private static decimal YearsWithCompanyDiscount(Customer customer, decimal discountAmount, decimal baseAmount,
            ref string notes)
        {
            if (customer.YearsWithCompany >= 5)
            {
                discountAmount += baseAmount * 0.07m;
                notes += "long-term loyalty discount; ";
            }
            else if (customer.YearsWithCompany >= 2)
            {
                discountAmount += baseAmount * 0.03m;
                notes += "basic loyalty discount; ";
            }

            return discountAmount;
        }

        private static decimal MinDiscountedSubtotal(decimal subtotalAfterDiscount, ref string notes)
        {
            if (subtotalAfterDiscount < 300m)
            {
                subtotalAfterDiscount = 300m;
                notes += "minimum discounted subtotal applied; ";
            }

            return subtotalAfterDiscount;
        }

        private static decimal LoyaltyPointsDiscount(bool useLoyaltyPoints, Customer customer, decimal discountAmount,
            ref string notes)
        {
            if (useLoyaltyPoints && customer.LoyaltyPoints > 0)
            {
                int pointsToUse = customer.LoyaltyPoints > 200 ? 200 : customer.LoyaltyPoints;
                discountAmount += pointsToUse;
                notes += $"loyalty points used: {pointsToUse}; ";
            }

            return discountAmount;
        }

        private static decimal SeatCountDiscount(int seatCount, decimal discountAmount, decimal baseAmount, ref string notes)
        {
            if (seatCount >= 50)
            {
                discountAmount += baseAmount * 0.12m;
                notes += "large team discount; ";
            }
            else if (seatCount >= 20)
            {
                discountAmount += baseAmount * 0.08m;
                notes += "medium team discount; ";
            }
            else if (seatCount >= 10)
            {
                discountAmount += baseAmount * 0.04m;
                notes += "small team discount; ";
            }

            return discountAmount;
        }

        
    }
    
}
