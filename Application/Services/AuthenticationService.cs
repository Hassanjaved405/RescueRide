using RescueRide.Application.Contracts.Repositories;
using RescueRide.Application.Contracts.Services;
using RescueRide.Application.DTOs.Authentication;
using RescueRide.Infrastructure.Messaging.SMS;


namespace RescueRide.Application.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUserRepository _userRepository;
        private readonly IOtpService _otpService;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly ISmsService _smsService;

        public AuthenticationService(IUserRepository userRepository, IOtpService otpService, IJwtTokenGenerator jwtTokenGenerator, ISmsService smsService)
        {
            _userRepository = userRepository;
            _otpService = otpService;
            _jwtTokenGenerator = jwtTokenGenerator;
            _smsService = smsService;
        }

        public async Task<TokenResponse> Authenticate(string email, string password)
        {
            var user = await _userRepository.GetUserByEmailAsync(email);
            if (user == null)
            {
                return new TokenResponse { ErrorMessage = "Invalid Email" };
            }
            var isValidPassword = await _userRepository.ValidateUserAsync(email, password);
            if (!isValidPassword)
            {
                return new TokenResponse { ErrorMessage = "Invalid Password" };
            }

            var token = _jwtTokenGenerator.GenerateToken(user);

            return new TokenResponse
            {
                Token = token,
                Expiration = DateTime.UtcNow.AddHours(1)
            };
        }

        public async Task<dynamic> SendOtp(SendOtpDto requestDto)
        {
            if(requestDto.isLogin)
            {
                var user = await _userRepository.GetUserByPhoneAsync(requestDto.PhoneNumber);
                if (user == null)
                {
                    return new { message = "Phone number not associated with any account, Kindly register first" };
                }
            }

            var otp = _otpService.GenerateOtp(requestDto.PhoneNumber);
            await _smsService.SendSmsAsync(requestDto.PhoneNumber, $"Your OTP is: {otp}");

            return new { message = "OTP sent successfully" };
        }

        public async Task<dynamic> VerifyOtp(VerifyOtpDto request)
        {
            var isValidOtp = await _otpService.VerifyOtp(request.PhoneNumber, request.Otp);
            if (!isValidOtp)
            {
                return new { message = "Invalid or expired OTP" };
            }

            var user = await _userRepository.GetUserByPhoneAsync(request.PhoneNumber);
            if (request.isLogin)
            {
                var token = _jwtTokenGenerator.GenerateToken(user);
                return token;
            }
            return new { message = "OTP Verified"};
        }
        
    }

}
