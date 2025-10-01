using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using MongoDB.Bson;
using RescueRide.Core.Models;
using RescueRide.Application.Contracts.Repositories;
using RescueRide.Infrastructure.Data.MongoDb;

namespace RescueRide.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IMongoCollection<User> _usersCollection;

        public UserRepository(MongoDbService mongoDbService)
        {
            _usersCollection = mongoDbService.GetCollection<User>("Users");
        }

        public async Task AddUserAsync(User user)
        {
            if (string.IsNullOrEmpty(user.Id) || !ObjectId.TryParse(user.Id, out _))
            {
                user.Id = ObjectId.GenerateNewId().ToString();
            }
            await _usersCollection.InsertOneAsync(user);
        }

        public async Task<User> GetUserByIdAsync(string userId)
        {
            return await _usersCollection.Find(user => user.Id == userId).FirstOrDefaultAsync();
        }

        public async Task<User> GetUserByEmailAsync(string email)
        {
            return await _usersCollection.Find(u => u.Email == email).FirstOrDefaultAsync();
        }

        public async Task<User> GetUserByUsernameAsync(string username)
        {
            return await _usersCollection.Find(u => u.Name == username).FirstOrDefaultAsync();
        }

        public async Task<User> GetUserByPhoneAsync(string phoneNo)
        {
            return await _usersCollection.Find(u => u.Phone == phoneNo).FirstOrDefaultAsync();
        }

        public async Task<bool> ValidateUserAsync(string username, string password)
        {
            var user = await GetUserByUsernameAsync(username);
            return user != null/*&& user.PasswordHash == password*/;
        }
    }
}
