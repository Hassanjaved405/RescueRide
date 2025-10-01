using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace RescueRide.Core.Models
{
    public class Driver
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string LicenseNumber { get; set; }
        public DateTime? LicenseExpiry { get; set; }
        public string VehicleType { get; set; }
        public string VehicleNumber { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public bool? IsAvailable { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
