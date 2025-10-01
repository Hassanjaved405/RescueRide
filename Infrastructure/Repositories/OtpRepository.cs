using MongoDB.Driver;
using RescueRide.Core.Models;
using RescueRide.Infrastructure.Data.MongoDb;
using RescueRide.Infrastructure.Data;
using MongoDB.Bson;
using RescueRide.Application.Contracts.Repositories;

namespace RescueRide.Infrastructure.Repositories
{
    public class OtpRepository : IOtpRepository
    {
        private readonly IMongoCollection<OtpRecord> _otpCollection;

        public OtpRepository(MongoDbService mongoDbService)
        {
            _otpCollection = mongoDbService.GetCollection<OtpRecord>("OtpRecord");
        }

        public async Task AddOtpAsync(OtpRecord otp)
        {
            if (string.IsNullOrEmpty(otp.Id) || !ObjectId.TryParse(otp.Id, out _))
            {
                otp.Id = ObjectId.GenerateNewId().ToString();
            }
            await _otpCollection.InsertOneAsync(otp);
        }

        public async Task<dynamic> GetOtpByPhoneNoAsync(string phoneNumber)
        {
            return await _otpCollection.Find(otp => otp.PhoneNumber == phoneNumber).FirstOrDefaultAsync();
        }

        public async Task DeleteOtpByPhoneNoAsync(string phoneNumber)
        {
            await _otpCollection.DeleteOneAsync(x => x.PhoneNumber == phoneNumber);
        }
    }
}
