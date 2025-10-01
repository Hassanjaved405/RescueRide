using Microsoft.AspNetCore.Mvc;
using RescueRide.Application.Contracts.Services;
using RescueRide.Application.DTOs.Authentication;
using RescueRide.Core.Models;

namespace RescueRide.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class AuthController : ControllerBase
    {
        private readonly Application.Contracts.Services.IAuthenticationService _authenticationService;

        public AuthController(Application.Contracts.Services.IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        [HttpPost("send-otp")]
        public async Task<IActionResult> SendOtp([FromBody] SendOtpDto request)
        {
            var result =  await _authenticationService.SendOtp(request);
            return Ok(result);
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpDto request)
        {
            var result = await _authenticationService.VerifyOtp(request);
            return Ok(new { message = "Login successful", result });
        }
    }
}
