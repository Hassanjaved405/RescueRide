using RescueRide.Core.Models;

namespace RescueRide.Application.Contracts.Repositories
{
    public interface IPaymentRepository
    {
        Task AddPaymentAsync(Payment payment);
        Task UpdatePaymentStatusAsync(string transactionId, string status);
        Task<Payment> GetPaymentByTransactionIdAsync(string transactionId);
    }
}
