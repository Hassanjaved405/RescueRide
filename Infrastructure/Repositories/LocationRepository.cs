using MongoDB.Driver;
using MongoDB.Driver.Linq;
using RescueRide.Application.Contracts.Repositories;
using RescueRide.Core.Models;
using RescueRide.Infrastructure.Data.MongoDb;

namespace RescueRide.Infrastructure.Repositories
{
    public class LocationRepository : ILocationRepository
    {
        private readonly MongoDbService _mongoDbService;
        private readonly IMongoCollection<DriverLocation> _collection;

        public LocationRepository(MongoDbService mongoDbService)
        {
            _mongoDbService = mongoDbService;
            _collection = _mongoDbService.GetCollection<DriverLocation>("DriverLocations");
        }

        public async Task<List<DriverLocation>> GetAllLocationsAsync()
        {
            return await _collection.AsQueryable().ToListAsync();
        }

        public async Task InsertLocationAsync(DriverLocation location)
        {
            await _collection.InsertOneAsync(location);
        }

        public async Task<UpdateResult> UpdateLocationAsync(string driverId, double latitude, double longitude)
        {
            var filter = Builders<DriverLocation>.Filter.Eq(d => d.DriverId, driverId);

            var update = Builders<DriverLocation>.Update
                .Set(d => d.Latitude, latitude)
                .Set(d => d.Longitude, longitude)
                .Set(d => d.Timestamp, DateTime.UtcNow);

            return await _collection.UpdateOneAsync(filter, update);
        }
    }
}
