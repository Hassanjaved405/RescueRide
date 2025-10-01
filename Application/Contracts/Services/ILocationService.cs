using MongoDB.Driver;
using RescueRide.Core.Models;

namespace RescueRide.Application.Contracts.Services
{
    public interface ILocationService
    {
        Task<List<DriverLocation>> GetAllLocationsAsync();
        Task InsertLocationAsync(DriverLocation location);
        Task<UpdateResult> UpdateLocationAsync(DriverLocation location);
    }
}
