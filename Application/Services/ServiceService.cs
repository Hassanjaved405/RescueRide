using RescueRide.Application.Contracts.Repositories;
using RescueRide.Application.Contracts.Services;
using RescueRide.Core.Models;

namespace RescueRide.Application.Services
{
    public class ServiceService : IServiceService
    {
        private readonly IServiceRepository _serviceRepository;

        public ServiceService(IServiceRepository serviceRepository)
        {
            _serviceRepository = serviceRepository;
        }

        public async Task<string> RequestServiceAsync(Service service)
        {
            return await _serviceRepository.AddServiceAsync(service);
        }

        public async Task<Service> GetServiceByIdAsync(string serviceId)
        {
            return await _serviceRepository.GetServiceByIdAsync(serviceId);
        }

        public async Task<List<Service>> GetServicesByUserIdAsync(string userId)
        {
            return await _serviceRepository.GetServicesByUserIdAsync(userId);
        }

        public async Task UpdateServiceStatusAsync(string serviceId, string status)
        {
            await _serviceRepository.UpdateServiceStatusAsync(serviceId, status);
        }

        public async Task CancelServiceAsync(string serviceId)
        {
            await _serviceRepository.CancelServiceAsync(serviceId);
        }
    }
}
