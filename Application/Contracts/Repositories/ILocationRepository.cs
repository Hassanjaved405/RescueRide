using MongoDB.Driver;
using RescueRide.Core.Models;

namespace RescueRide.Application.Contracts.Repositories
{
    public interface ILocationRepository
    {
        Task<List<DriverLocation>> GetAllLocationsAsync();
        Task InsertLocationAsync(DriverLocation location);
        Task<UpdateResult> UpdateLocationAsync(string driverId, double latitude, double longitude);
    }
}
