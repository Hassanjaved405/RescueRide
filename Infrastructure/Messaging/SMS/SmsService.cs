using Twilio;
using Twilio.Rest.Api.V2010.Account;

namespace RescueRide.Infrastructure.Messaging.SMS
{
    public class SmsService : ISmsService
    {
        private readonly IConfiguration _config;

        public SmsService(IConfiguration config)
        {
            _config = config;
            TwilioClient.Init(_config["Twilio:AccountSid"], _config["Twilio:AuthToken"]);
        }

        public async Task SendSmsAsync(string phoneNumber, string message)
        {
            await MessageResource.CreateAsync(
                body: message,
                from: new Twilio.Types.PhoneNumber(_config["Twilio:FromPhone"]),
                to: new Twilio.Types.PhoneNumber(phoneNumber)
            );
        }
    }
}
