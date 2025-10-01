using Microsoft.EntityFrameworkCore;
using System;
using RescueRide.Core.Models;
using RescueRide.Infrastructure.Data;
using RescueRide.Application.Contracts.Repositories;
using MongoDB.Bson;
using MongoDB.Driver;
using RescueRide.Infrastructure.Data.MongoDb;

namespace RescueRide.Infrastructure.Repositories
{
    public class ServiceRepository : IServiceRepository
    {
        private readonly IMongoCollection<Service> _servicesCollection;

        public ServiceRepository(MongoDbService mongoDbService)
        {
            _servicesCollection = mongoDbService.GetCollection<Service>("Services");
        }

        public async Task<string> AddServiceAsync(Service service)
        {
            if (string.IsNullOrEmpty(service.ServiceId) || !ObjectId.TryParse(service.ServiceId, out _))
            {
                service.ServiceId = ObjectId.GenerateNewId().ToString();
            }

            await _servicesCollection.InsertOneAsync(service);
            return service.ServiceId;
        }

        public async Task<Service> GetServiceByIdAsync(string serviceId)
        {
            var filter = Builders<Service>.Filter.Eq(s => s.ServiceId, serviceId.ToString());
            return await _servicesCollection.Find(filter).FirstOrDefaultAsync();
        }

        public async Task<List<Service>> GetServicesByUserIdAsync(string userId)
        {
            var filter = Builders<Service>.Filter.Eq(s => s.CustomerId, userId);
            return await _servicesCollection.Find(filter).ToListAsync();
        }

        public async Task UpdateServiceStatusAsync(string serviceId, string status)
        {
            var filter = Builders<Service>.Filter.Eq(s => s.ServiceId, serviceId.ToString());
            var update = Builders<Service>.Update.Set(s => s.Status, status);

            await _servicesCollection.UpdateOneAsync(filter, update);
        }

        public async Task CancelServiceAsync(string serviceId)
        {
            var filter = Builders<Service>.Filter.Eq(s => s.ServiceId, serviceId.ToString());
            await _servicesCollection.DeleteOneAsync(filter);
        }
    }
}
