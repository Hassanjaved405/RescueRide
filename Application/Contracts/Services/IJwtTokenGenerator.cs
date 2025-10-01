using RescueRide.Core.Models;

namespace RescueRide.Application.Contracts.Services
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(User user);
    }

}
