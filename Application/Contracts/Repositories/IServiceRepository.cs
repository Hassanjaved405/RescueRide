using RescueRide.Core.Models;

namespace RescueRide.Application.Contracts.Repositories
{
    public interface IServiceRepository
    {
        Task<string> AddServiceAsync(Service service);
        Task<Service> GetServiceByIdAsync(string serviceId);
        Task<List<Service>> GetServicesByUserIdAsync(string userId);
        Task UpdateServiceStatusAsync(string serviceId, string status);
        Task CancelServiceAsync(string serviceId);
    }
}
