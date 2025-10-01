using Stripe.Checkout;
using Stripe;
using RescueRide.Application.DTOs.Payment;
using RescueRide.Core.Models;

namespace RescueRide.Infrastructure.Payments
{
    public class StripePaymentService : IStripePaymentService
    {
        private readonly string _secretKey = "";

        public StripePaymentService(IConfiguration configuration)
        {
            _secretKey = configuration["Stripe:SecretKey"];
            StripeConfiguration.ApiKey = _secretKey;
        }

        public async Task<Session> CreateCheckoutSession(PaymentRequest request)
        {
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
            {
                new SessionLineItemOptions
                {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            Currency = request.Currency,
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = "Rescue Service Payment"
                            },
                            UnitAmount = (long)(request.Amount * 100)
                        },
                        Quantity = 1
                }
            },
                Metadata = new Dictionary<string, string>
                {
                    { "serviceId", request.ServiceId.ToString() }
                },
                Mode = "payment",
                SuccessUrl = request.SuccessUrl,
                CancelUrl = request.CancelUrl
            };

            var service = new SessionService();
            return await service.CreateAsync(options);
        }
    }
}
