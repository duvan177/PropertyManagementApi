using System.ComponentModel.DataAnnotations;

namespace PropertyManagement.API.DTOs
{
    public class PropertyDto
    {
        public string? Id { get; set; }
        public string IdProperty { get; set; } = string.Empty;
        public string IdOwner { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string CodeInternal { get; set; } = string.Empty;
        public int? Year { get; set; }
        public bool Enabled { get; set; } = true;
        public PropertyCoordinatesDto? Coordinates { get; set; }
        public List<PropertyImageDto> Images { get; set; } = new List<PropertyImageDto>();
        public List<PropertyTraceDto> Traces { get; set; } = new List<PropertyTraceDto>();
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class PropertyImageDto
    {
        public string? Id { get; set; }
        public string IdPropertyImage { get; set; } = string.Empty;
        public string IdProperty { get; set; } = string.Empty;
        public string File { get; set; } = string.Empty;
        public bool Enabled { get; set; } = true;
        public DateTime CreatedAt { get; set; }
    }

    public class PropertyTraceDto
    {
        public string? Id { get; set; }
        public string IdPropertyTrace { get; set; } = string.Empty;
        public DateTime? DateSale { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Value { get; set; }
        public decimal Tax { get; set; }
        public string IdProperty { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class PropertyCoordinatesDto
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }

    public class CreatePropertyDto
    {
        [Required]
        public string IdProperty { get; set; } = string.Empty;

        [Required]
        public string IdOwner { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        public string CodeInternal { get; set; } = string.Empty;
        public int? Year { get; set; }
        public bool Enabled { get; set; } = true;
        public PropertyCoordinatesDto? Coordinates { get; set; }
        public List<CreatePropertyImageDto> Images { get; set; } = new List<CreatePropertyImageDto>();
    }

    public class CreatePropertyImageDto
    {
        [Required]
        public string IdPropertyImage { get; set; } = string.Empty;

        [Required]
        public string File { get; set; } = string.Empty;

        public bool Enabled { get; set; } = true;
    }

    public class CreatePropertyTraceDto
    {
        [Required]
        public string IdPropertyTrace { get; set; } = string.Empty;

        public DateTime? DateSale { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Value { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Tax { get; set; } = 0;

        [Required]
        public string IdProperty { get; set; } = string.Empty;
    }

    public class UpdatePropertyDto
    {
        [StringLength(200)]
        public string? Name { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal? Price { get; set; }

        public string? CodeInternal { get; set; }
        public int? Year { get; set; }
        public bool? Enabled { get; set; }
        public PropertyCoordinatesDto? Coordinates { get; set; }
    }

    public class PropertyFilterDto
    {
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? CodeInternal { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? Year { get; set; }
        public bool? Enabled { get; set; }
        public string? IdOwner { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class PagedResult<T>
    {
        public IEnumerable<T> Items { get; set; } = new List<T>();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasNextPage => Page < TotalPages;
        public bool HasPreviousPage => Page > 1;
    }

    public class OwnerDto
    {
        public string? Id { get; set; }
        public string IdOwner { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Photo { get; set; } = string.Empty;
        public DateTime? BirthDay { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}