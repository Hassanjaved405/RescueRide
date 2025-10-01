using RescueRide.Application.Contracts.Repositories;
using RescueRide.Application.Contracts.Services;
using RescueRide.Core.Models;
using Stripe;
using Stripe.Checkout;

namespace RescueRide.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly string _webhookSecret;

        public PaymentService(IPaymentRepository paymentRepository, IConfiguration configuration)
        {
            _paymentRepository = paymentRepository;
            _webhookSecret = configuration["Stripe:WebhookSecret"];
        }

        public async Task HandleStripeWebhookAsync(HttpRequest request)
        {
            var json = await new StreamReader(request.Body).ReadToEndAsync();

            var stripeEvent = EventUtility.ConstructEvent(
                json,
                request.Headers["Stripe-Signature"],
                _webhookSecret
            );

            if (stripeEvent.Type == "checkout.session.completed")
            {
                var session = stripeEvent.Data.Object as Session;

                var payment = new Payment
                {
                    ServiceId = session.Metadata["serviceId"],
                    PaymentMethod = "Credit Card",
                    TransactionId = session.PaymentIntentId,
                    Amount = session.AmountTotal / 100m,
                    PaymentDate = DateTime.UtcNow,
                    Status = "Success"
                };

                await _paymentRepository.AddPaymentAsync(payment);
            }
        }
    }
}
