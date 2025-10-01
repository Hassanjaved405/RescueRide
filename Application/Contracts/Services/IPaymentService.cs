namespace RescueRide.Application.Contracts.Services
{
    public interface IPaymentService
    {
        Task HandleStripeWebhookAsync(HttpRequest request);
    }
}
