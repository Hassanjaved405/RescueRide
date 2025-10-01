using RescueRide.Application.DTOs.GuestDTOs;

namespace RescueRide.Application.Contracts.Repositories
{
    public interface IGuestUserRepository
    {
        Task<int> CreateGuestUserAsync(GuestUserDTO guestUserDto);
    }
}
