using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace RescueRide.Core.Models
{
    public class Vehicle
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string VehicleId { get; set; }
        public string UserId { get; set; }
        public string VehicleType { get; set; }
        public string LicensePlate { get; set; }
        public string Color { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
    }

}
