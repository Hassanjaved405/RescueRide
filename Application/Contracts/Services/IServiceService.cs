using RescueRide.Core.Models;

namespace RescueRide.Application.Contracts.Services
{
    public interface IServiceService
    {
        Task<string> RequestServiceAsync(Service service);
        Task<Service> GetServiceByIdAsync(string serviceId);
        Task<List<Service>> GetServicesByUserIdAsync(string userId);
        Task UpdateServiceStatusAsync(string serviceId, string status);
        Task CancelServiceAsync(string serviceId);
    }

}
