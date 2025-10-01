using RescueRide.Core.Models;

namespace RescueRide.Application.Contracts.Repositories
{
    public interface IOtpRepository
    {
        Task AddOtpAsync(OtpRecord otp);
        Task<dynamic> GetOtpByPhoneNoAsync(string phoneNumber);
        Task DeleteOtpByPhoneNoAsync(string phoneNumber);
    }
}
