using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace RescueRide.Core.Models
{
    public class Service
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ServiceId { get; set; }
        public string CustomerId { get; set; }
        public string ServiceProviderId { get; set; }
        public int GuestUserId { get; set; }
        public int VehicleId { get; set; }
        public string ServiceType { get; set; }
        public DateTime RequestTime { get; set; }
        public DateTime? CompletionTime { get; set; }
        public string Status { get; set; } // Requested, Accepted, InProgress, Completed
        public decimal TotalCost { get; set; }
    }

}
