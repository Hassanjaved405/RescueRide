using RescueRide.Application.Contracts.Repositories;
using RescueRide.Application.Contracts.Services;
using RescueRide.Application.DTOs.GuestDTOs;

namespace RescueRide.Application.Services
{
    public class GuestUserService : IGuestUserService
    {
        private readonly IGuestUserRepository _guestUserRepository;

        public GuestUserService(IGuestUserRepository guestUserRepository)
        {
            _guestUserRepository = guestUserRepository;
        }

        public async Task<int> CreateGuestUserAsync(GuestUserDTO guestUserDto)
        {
            return await _guestUserRepository.CreateGuestUserAsync(guestUserDto);
        }
    }
}
