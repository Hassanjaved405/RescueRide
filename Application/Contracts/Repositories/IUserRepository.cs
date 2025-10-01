using RescueRide.Core.Models;

namespace RescueRide.Application.Contracts.Repositories
{
    public interface IUserRepository
    {
        Task AddUserAsync(User user);
        Task<User> GetUserByIdAsync(string userId);
        Task<User> GetUserByEmailAsync(string email);
        Task<User> GetUserByUsernameAsync(string username);
        Task<User> GetUserByPhoneAsync(string phoneNo);
        Task<bool> ValidateUserAsync(string username, string password);
    }
}
