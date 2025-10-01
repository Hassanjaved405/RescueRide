using RescueRide.Application.DTOs.DriversDTOs;
using RescueRide.Core.Models;

namespace RescueRide.Application.Contracts.Repositories
{
    public interface IDriverRepository
    {
        Task AddDriverAsync(Driver driver);
        Task<IEnumerable<Driver>> GetAllDriversAsync();
        Task<List<DriversDTO>> GetNearbyDriversAsync(double latitude, double longitude, double radius);
        Task<Driver> GetDriversByIdAsync(string id);
        Task UpdateAvailabilityAsync(string serviceProviderId, bool isAvailable);
    }

}
