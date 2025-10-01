using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using MongoDB.Driver;
using RescueRide.Application.Contracts.Repositories;
using RescueRide.Application.DTOs.DriversDTOs;
using RescueRide.Core.Models;
using RescueRide.Infrastructure.Data;
using RescueRide.Infrastructure.Data.MongoDb;

namespace RescueRide.Infrastructure.Repositories
{
    public class DriverRepository : IDriverRepository
    {
        private readonly IMongoCollection<Driver> _driversCollection;

        public DriverRepository(MongoDbService mongoDbService)
        {
            _driversCollection = mongoDbService.GetCollection<Driver>("Drivers");
        }

        public async Task<IEnumerable<Driver>> GetAllDriversAsync()
        {
            var filter = Builders<Driver>.Filter.Eq(d => d.IsAvailable, true);
            return await _driversCollection.Find(filter).ToListAsync();
        }

        public async Task AddDriverAsync(Driver driver)
        {
            if (string.IsNullOrEmpty(driver.Id) || !ObjectId.TryParse(driver.Id, out _))
            {
                driver.Id = ObjectId.GenerateNewId().ToString();
            }
            await _driversCollection.InsertOneAsync(driver);
        }
        public async Task<List<DriversDTO>> GetNearbyDriversAsync(double latitude, double longitude, double radius)
        {
            var filter = Builders<Driver>.Filter.Eq(d => d.IsAvailable, true);
            var drivers = await _driversCollection.Find(filter).ToListAsync();

            var nearbyDrivers = drivers
                .Where(driver => driver.Latitude.HasValue && driver.Longitude.HasValue)
                .Select(driver => new DriversDTO
                {
                    Id = driver.Id,
                    Name = driver.Name,
                    Latitude = driver.Latitude.Value,
                    Longitude = driver.Longitude.Value,
                    Distance = CalculateDistance(latitude, longitude, driver.Latitude.Value, driver.Longitude.Value)
                })
                .Where(driver => driver.Distance <= radius)
                .OrderBy(driver => driver.Distance)
                .ToList();

            return nearbyDrivers;
        }

        public async Task<Driver> GetDriversByIdAsync(string id)
        {
            var filter = Builders<Driver>.Filter.Eq(d => d.Id, id);
            return await _driversCollection.Find(filter).FirstOrDefaultAsync();
        }

        public async Task UpdateAvailabilityAsync(string serviceProviderId, bool isAvailable)
        {
            var filter = Builders<Driver>.Filter.Eq(d => d.Id, serviceProviderId);
            var update = Builders<Driver>.Update.Set(d => d.IsAvailable, isAvailable);
            await _driversCollection.UpdateOneAsync(filter, update);
        }

        private double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            var earthRadiusKm = 6371;
            var dLat = DegreesToRadians(lat2 - lat1);
            var dLon = DegreesToRadians(lon2 - lon1);

            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2)) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return earthRadiusKm * c;
        }
        private double DegreesToRadians(double degrees) => degrees * Math.PI / 180;
    }

}
