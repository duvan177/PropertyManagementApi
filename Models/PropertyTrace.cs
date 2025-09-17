using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace PropertyManagementAPI.Models
{
     public class PropertyTrace
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("idPropertyTrace")]
        [Required]
        public string IdPropertyTrace { get; set; } = string.Empty;

        [BsonElement("dateSale")]
        public DateTime? DateSale { get; set; }

        [BsonElement("name")]
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [BsonElement("value")]
        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Value { get; set; }

        [BsonElement("tax")]
        [Range(0, double.MaxValue)]
        public decimal Tax { get; set; } = 0;

        [BsonElement("idProperty")]
        [Required]
        public string IdProperty { get; set; } = string.Empty;

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}