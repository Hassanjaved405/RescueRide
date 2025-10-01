using RescueRide.Core.Models;

namespace RescueRide.Application.Contracts.Services
{
    public interface IUserService
    {
        Task RegisterUserAsync(User user);
        Task<User> GetUserByIdAsync(string userId);
    }
}
