using Microsoft.EntityFrameworkCore;
using RescueRide.Application.DTOs.DriversDTOs;
using RescueRide.Core.Models;
using RescueRide.Application.Contracts.Services;
using RescueRide.Application.Contracts.Repositories;
using RescueRide.Infrastructure.Messaging.RabbitMQ;
using RescueRide.Infrastructure.Repositories;

namespace RescueRide.Application.Services
{
    public class DriverService : IDriverService
    {
        private readonly IDriverRepository _repository;
        private readonly IRabbitMQPublisher<IEnumerable<DriversDTO>> _rabbitMQPublisher;

        public DriverService(IDriverRepository repository, IRabbitMQPublisher<IEnumerable<DriversDTO>> rabbitMQPublisher)
        {
            _repository = repository;
            _rabbitMQPublisher = rabbitMQPublisher;
        }
        public async Task<IEnumerable<DriversDTO>> GetAllDriversAsync()
        {
            var drivers = await _repository.GetAllDriversAsync();
            var driverDTOs = drivers.Where(driver => driver.Latitude.HasValue && driver.Longitude.HasValue).Select(d => new DriversDTO
            {
                Id = d.Id,
                Name = d.Name,
                Latitude = d.Latitude.Value,
                Longitude = d.Longitude.Value
            });
            await _rabbitMQPublisher.PublishAsync(driverDTOs, "driver_updates");
            return driverDTOs;
        }
        public async Task RegisterDriverAsync(Driver user)
        {
            await _repository.AddDriverAsync(user);
        }

        public async Task<List<DriversDTO>> GetNearbyProvidersAsync(double latitude, double longitude, double radius)
        {
            return await _repository.GetNearbyDriversAsync(latitude, longitude, radius);
        }

        public async Task<Driver> GetServiceProviderByIdAsync(string id)
        {
            return await _repository.GetDriversByIdAsync(id);
        }

        public async Task UpdateAvailabilityAsync(string serviceProviderId, bool isAvailable)
        {
            await _repository.UpdateAvailabilityAsync(serviceProviderId, isAvailable);
        }
    }
}
