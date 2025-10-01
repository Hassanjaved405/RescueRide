using MongoDB.Driver;
using RescueRide.Application.Contracts.Repositories;
using RescueRide.Core.Models;
using RescueRide.Infrastructure.Data.MongoDb;

namespace RescueRide.Infrastructure.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly IMongoCollection<Payment> _paymentsCollection;

        public PaymentRepository(MongoDbService mongoDbService)
        {
            _paymentsCollection = mongoDbService.GetCollection<Payment>("Payments");
        }

        public async Task AddPaymentAsync(Payment payment)
        {
            await _paymentsCollection.InsertOneAsync(payment);
        }

        public async Task UpdatePaymentStatusAsync(string transactionId, string status)
        {
            var filter = Builders<Payment>.Filter.Eq(p => p.TransactionId, transactionId);
            var update = Builders<Payment>.Update.Set(p => p.Status, status);

            await _paymentsCollection.UpdateOneAsync(filter, update);
        }

        public async Task<Payment> GetPaymentByTransactionIdAsync(string transactionId)
        {
            return await _paymentsCollection.Find(p => p.TransactionId == transactionId).FirstOrDefaultAsync();
        }
    }
}
