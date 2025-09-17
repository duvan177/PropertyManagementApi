using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace PropertyManagementAPI.Models
{
        public class PropertyImage
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("idPropertyImage")]
        [Required]
        public string IdPropertyImage { get; set; } = string.Empty;

        [BsonElement("idProperty")]
        [Required]
        public string IdProperty { get; set; } = string.Empty;

        [BsonElement("file")]
        [Required]
        public string File { get; set; } = string.Empty;

        [BsonElement("enabled")]
        public bool Enabled { get; set; } = true;

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

}