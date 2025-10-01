using RescueRide.Application.DTOs.DriversDTOs;
using RescueRide.Core.Models;

namespace RescueRide.Application.Contracts.Services
{
    public interface IDriverService
    {
        Task<IEnumerable<DriversDTO>> GetAllDriversAsync();
        Task<List<DriversDTO>> GetNearbyProvidersAsync(double latitude, double longitude, double radius);
        Task<Driver> GetServiceProviderByIdAsync(string id);
        Task UpdateAvailabilityAsync(string serviceProviderId, bool isAvailable);
        Task RegisterDriverAsync(Driver user);
    }
}
