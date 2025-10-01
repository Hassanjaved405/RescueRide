namespace RescueRide.Application.Contracts.Services
{
    public interface IOtpService
    {
        //Task<string> SendOtp(string phoneNumber);
        //Task<bool> ValidateOtp(string idToken);

        Task<string> GenerateOtp(string phoneNumber);
        Task<bool> VerifyOtp(string phoneNumber, string otp);
    }

}
