using RescueRide.Application.Contracts.Repositories;
using RescueRide.Application.Contracts.Services;
using RescueRide.Core.Models;

namespace RescueRide.Application.Services
{
    public class VehicleService : IVehicleService
    {
        private readonly IVehicleRepository _vehicleRepository;

        public VehicleService(IVehicleRepository vehicleRepository)
        {
            _vehicleRepository = vehicleRepository;
        }

        public async Task AddVehicleAsync(Vehicle vehicle)
        {
            await _vehicleRepository.AddVehicleAsync(vehicle);
        }

        public async Task<List<Vehicle>> GetVehiclesByUserIdAsync(string userId)
        {
            return await _vehicleRepository.GetVehiclesByUserIdAsync(userId);
        }

        public async Task UpdateVehicleAsync(Vehicle vehicle)
        {
            await _vehicleRepository.UpdateVehicleAsync(vehicle);
        }

        public async Task DeleteVehicleAsync(string vehicleId)
        {
            await _vehicleRepository.DeleteVehicleAsync(vehicleId);
        }
    }

}
