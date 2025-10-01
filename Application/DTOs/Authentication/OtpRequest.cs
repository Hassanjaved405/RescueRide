namespace RescueRide.Application.DTOs.Authentication
{

    public class SendOtpDto
    {
        public string PhoneNumber { get; set; }
        public bool isLogin { get; set; }
    }

    public class VerifyOtpDto
    {
        public string PhoneNumber { get; set; }
        public string Otp { get; set; }
        public bool isLogin { get; set; }
    }
}
