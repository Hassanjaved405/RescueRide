using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace RescueRide.Core.Models
{
    public class OtpRecord
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("phoneNumber")]
        public string PhoneNumber { get; set; }

        [BsonElement("otp")]
        public string Otp { get; set; }

        [BsonElement("expiry")]
        public DateTime Expiry { get; set; }
    }
}
