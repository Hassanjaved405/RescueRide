using RescueRide.Application.Contracts.Repositories;
using RescueRide.Application.Contracts.Services;
using RescueRide.Core.Models;
using System.Collections.Concurrent;

namespace RescueRide.Application.Services
{
    public class OtpService : IOtpService
    {
        private readonly IOtpRepository _otpRepository;
        private static readonly ConcurrentDictionary<string, (string Otp, DateTime Expiry)> _otpCache = new();

        public OtpService(IOtpRepository otpRepository)
        {
            _otpRepository = otpRepository;
        }

        public async Task<string> GenerateOtp(string phoneNumber)
        {
            var otp = new Random().Next(100000, 999999).ToString();
            await _otpRepository.DeleteOtpByPhoneNoAsync(phoneNumber);
            var otpRecord = new OtpRecord
            {
                PhoneNumber = phoneNumber,
                Otp = otp,
                Expiry = DateTime.UtcNow.AddMinutes(5)
            };

            await _otpRepository.AddOtpAsync(otpRecord);
            return otp;
        }

        public async Task<bool> VerifyOtp(string phoneNumber, string otp)
        {
            var otpRecord = await _otpRepository.GetOtpByPhoneNoAsync(phoneNumber);

            if (otpRecord != null && otpRecord.Otp == otp && otpRecord.Expiry > DateTime.UtcNow)
            {
                await _otpRepository.DeleteOtpByPhoneNoAsync(phoneNumber);
                return true;
            }

            return false;
        }
    }

}
