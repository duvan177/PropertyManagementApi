using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace PropertyManagementAPI.Models
{
    public class Property
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("idProperty")]
        [Required]
        public string IdProperty { get; set; } = string.Empty;

        [BsonElement("name")]
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [BsonElement("address")]
        [Required]
        [StringLength(500)]
        public string Address { get; set; } = string.Empty;

        [BsonElement("price")]
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [BsonElement("codeInternal")]
        public string CodeInternal { get; set; } = string.Empty;

        [BsonElement("year")]
        public int? Year { get; set; }

        [BsonElement("idOwner")]
        [Required]
        public string IdOwner { get; set; } = string.Empty;

        [BsonElement("enabled")]
        public bool Enabled { get; set; } = true;

        [BsonElement("coordinates")]
        public PropertyCoordinates? Coordinates { get; set; }

        [BsonElement("location")]
        public GeoJsonPoint? Location { get; set; }

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("updatedAt")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Relaciones
        [BsonElement("images")]
        public List<PropertyImage> Images { get; set; } = new List<PropertyImage>();

        [BsonElement("traces")]
        public List<PropertyTrace> Traces { get; set; } = new List<PropertyTrace>();
    }




    public class PropertyCoordinates
    {
        [BsonElement("latitude")]
        public double Latitude { get; set; }

        [BsonElement("longitude")]
        public double Longitude { get; set; }
    }

    public class GeoJsonPoint
    {
        [BsonElement("type")]
        public string Type { get; set; } = "Point";

        [BsonElement("coordinates")]
        public double[] Coordinates { get; set; } = new double[2]; 
    }
}