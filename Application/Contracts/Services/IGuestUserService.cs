using RescueRide.Application.DTOs.GuestDTOs;

namespace RescueRide.Application.Contracts.Services
{
    public interface IGuestUserService
    {
        Task<int> CreateGuestUserAsync(GuestUserDTO guestUserDto);
    }
}
