using Microsoft.EntityFrameworkCore;
using System;
using RescueRide.Core.Models;
using RescueRide.Infrastructure.Data;
using RescueRide.Application.Contracts.Repositories;
using MongoDB.Driver;
using RescueRide.Infrastructure.Data.MongoDb;

namespace RescueRide.Infrastructure.Repositories
{
    public class VehicleRepository : IVehicleRepository
    {
        private readonly IMongoCollection<Vehicle> _vehicleCollection;

        public VehicleRepository(MongoDbService mongoDbService)
        {
            _vehicleCollection = mongoDbService.GetCollection<Vehicle>("Vehicles");
        }

        public async Task AddVehicleAsync(Vehicle vehicle)
        {
            await _vehicleCollection.InsertOneAsync(vehicle);
        }

        public async Task<List<Vehicle>> GetVehiclesByUserIdAsync(string userId)
        {
            var filter = Builders<Vehicle>.Filter.Eq(v => v.UserId, userId);
            return await _vehicleCollection.Find(filter).ToListAsync();
        }

        public async Task UpdateVehicleAsync(Vehicle vehicle)
        {
            var filter = Builders<Vehicle>.Filter.Eq(v => v.VehicleId, vehicle.VehicleId);
            await _vehicleCollection.ReplaceOneAsync(filter, vehicle);
        }

        public async Task DeleteVehicleAsync(string vehicleId)
        {
            var filter = Builders<Vehicle>.Filter.Eq(v => v.VehicleId, vehicleId);
            await _vehicleCollection.DeleteOneAsync(filter);
        }
    }
}
