using RescueRide.Application.DTOs.Payment;
using Stripe.Checkout;

namespace RescueRide.Infrastructure.Payments
{
    public interface IStripePaymentService
    {
        Task<Session> CreateCheckoutSession(PaymentRequest request);
    }
}
