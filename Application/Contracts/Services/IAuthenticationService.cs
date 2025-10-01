using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using RescueRide.Application.DTOs.Authentication;
using RescueRide.Core.Models;

namespace RescueRide.Application.Contracts.Services
{
    public interface IAuthenticationService
    {
        Task<TokenResponse> Authenticate(string username, string password);
        Task<dynamic> SendOtp (SendOtpDto requestDto);
        Task<dynamic> VerifyOtp(VerifyOtpDto request);
    }
}
