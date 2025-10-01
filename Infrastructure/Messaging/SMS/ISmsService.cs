namespace RescueRide.Infrastructure.Messaging.SMS
{
    public interface ISmsService
    {
        Task SendSmsAsync(string phoneNumber, string message);
    }
}
