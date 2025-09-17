using Microsoft.Extensions.Options;
using MongoDB.Driver;
using PropertyManagement.API.Models;
using PropertyManagement.API.DTOs;
using PropertyManagement.API.Configuration;
using MongoDB.Bson;
using PropertyManagementAPI.Models;

namespace PropertyManagementAPI.Services
{
    public interface IPropertyService
    {
        Task<PagedResult<PropertyDto>> GetPropertiesAsync(PropertyFilterDto filter);
        Task<PropertyDto?> GetPropertyByIdAsync(string id);
        Task<PropertyDto> CreatePropertyAsync(CreatePropertyDto createPropertyDto);
        Task<PropertyDto?> UpdatePropertyAsync(string id, UpdatePropertyDto updatePropertyDto);
        Task<bool> DeletePropertyAsync(string id);
        Task<IEnumerable<OwnerDto>> GetOwnersAsync();
        Task<PropertyTraceDto> AddPropertyTraceAsync(string propertyId, CreatePropertyTraceDto traceDto);
        Task<PropertyImageDto> AddPropertyImageAsync(string propertyId, CreatePropertyImageDto imageDto);
    }

    public class PropertyService : IPropertyService
    {
        private readonly IMongoCollection<Property> _propertiesCollection;
        private readonly IMongoCollection<Owner> _ownersCollection;

        public PropertyService(IMongoDatabase database, IOptions<MongoDbSettings> settings)
        {
            var mongoSettings = settings.Value;
            _propertiesCollection = database.GetCollection<Property>(mongoSettings.PropertiesCollectionName);
            _ownersCollection = database.GetCollection<Owner>(mongoSettings.OwnersCollectionName);
        }

        public async Task<PagedResult<PropertyDto>> GetPropertiesAsync(PropertyFilterDto filter)
        {
            var builder = Builders<Property>.Filter;
            var filterDefinition = builder.Empty;

            // Apply filters
            if (!string.IsNullOrEmpty(filter.Name))
            {
                filterDefinition &= builder.Regex(x => x.Name, 
                    new BsonRegularExpression(filter.Name, "i"));
            }

            if (!string.IsNullOrEmpty(filter.Address))
            {
                filterDefinition &= builder.Regex(x => x.Address, 
                    new BsonRegularExpression(filter.Address, "i"));
            }

            if (!string.IsNullOrEmpty(filter.CodeInternal))
            {
                filterDefinition &= builder.Regex(x => x.CodeInternal, 
                    new BsonRegularExpression(filter.CodeInternal, "i"));
            }

            if (!string.IsNullOrEmpty(filter.IdOwner))
            {
                filterDefinition &= builder.Eq(x => x.IdOwner, filter.IdOwner);
            }

            if (filter.MinPrice.HasValue)
            {
                filterDefinition &= builder.Gte(x => x.Price, filter.MinPrice.Value);
            }

            if (filter.MaxPrice.HasValue)
            {
                filterDefinition &= builder.Lte(x => x.Price, filter.MaxPrice.Value);
            }

            if (filter.Year.HasValue)
            {
                filterDefinition &= builder.Eq(x => x.Year, filter.Year.Value);
            }

            if (filter.Enabled.HasValue)
            {
                filterDefinition &= builder.Eq(x => x.Enabled, filter.Enabled.Value);
            }

            var totalCount = await _propertiesCollection.CountDocumentsAsync(filterDefinition);

            var properties = await _propertiesCollection
                .Find(filterDefinition)
                .Sort(Builders<Property>.Sort.Descending(x => x.CreatedAt))
                .Skip((filter.Page - 1) * filter.PageSize)
                .Limit(filter.PageSize)
                .ToListAsync();

            var propertyDtos = properties.Select(MapToDto).ToList();

            return new PagedResult<PropertyDto>
            {
                Items = propertyDtos,
                TotalCount = (int)totalCount,
                Page = filter.Page,
                PageSize = filter.PageSize
            };
        }

        public async Task<PropertyDto?> GetPropertyByIdAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return null;

            var property = await _propertiesCollection
                .Find(x => x.Id == id)
                .FirstOrDefaultAsync();

            return property != null ? MapToDto(property) : null;
        }

        public async Task<PropertyDto> CreatePropertyAsync(CreatePropertyDto createPropertyDto)
        {
            var property = new Property
            {
                IdProperty = createPropertyDto.IdProperty,
                IdOwner = createPropertyDto.IdOwner,
                Name = createPropertyDto.Name,
                Address = createPropertyDto.Address,
                Price = createPropertyDto.Price,
                CodeInternal = createPropertyDto.CodeInternal,
                Year = createPropertyDto.Year,
                Enabled = createPropertyDto.Enabled,
                Coordinates = createPropertyDto.Coordinates != null ? new PropertyCoordinates
                {
                    Latitude = createPropertyDto.Coordinates.Latitude,
                    Longitude = createPropertyDto.Coordinates.Longitude
                } : null,
                Location = createPropertyDto.Coordinates != null ? new GeoJsonPoint
                {
                    Type = "Point",
                    Coordinates = new double[] { createPropertyDto.Coordinates.Longitude, createPropertyDto.Coordinates.Latitude }
                } : null,
                Images = createPropertyDto.Images.Select(img => new PropertyImage
                {
                    IdPropertyImage = img.IdPropertyImage,
                    IdProperty = createPropertyDto.IdProperty,
                    File = img.File,
                    Enabled = img.Enabled,
                    CreatedAt = DateTime.UtcNow
                }).ToList(),
                Traces = new List<PropertyTrace>(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _propertiesCollection.InsertOneAsync(property);
            return MapToDto(property);
        }

        public async Task<PropertyDto?> UpdatePropertyAsync(string id, UpdatePropertyDto updatePropertyDto)
        {
            if (!ObjectId.TryParse(id, out _))
                return null;

            var updateBuilder = Builders<Property>.Update;
            var updates = new List<UpdateDefinition<Property>>();

            if (!string.IsNullOrEmpty(updatePropertyDto.Name))
                updates.Add(updateBuilder.Set(x => x.Name, updatePropertyDto.Name));

            if (!string.IsNullOrEmpty(updatePropertyDto.Address))
                updates.Add(updateBuilder.Set(x => x.Address, updatePropertyDto.Address));

            if (updatePropertyDto.Price.HasValue)
                updates.Add(updateBuilder.Set(x => x.Price, updatePropertyDto.Price.Value));

            if (updatePropertyDto.CodeInternal != null)
                updates.Add(updateBuilder.Set(x => x.CodeInternal, updatePropertyDto.CodeInternal));

            if (updatePropertyDto.Year.HasValue)
                updates.Add(updateBuilder.Set(x => x.Year, updatePropertyDto.Year.Value));

            if (updatePropertyDto.Enabled.HasValue)
                updates.Add(updateBuilder.Set(x => x.Enabled, updatePropertyDto.Enabled.Value));

            if (updatePropertyDto.Coordinates != null)
            {
                updates.Add(updateBuilder.Set(x => x.Coordinates, new PropertyCoordinates
                {
                    Latitude = updatePropertyDto.Coordinates.Latitude,
                    Longitude = updatePropertyDto.Coordinates.Longitude
                }));
                updates.Add(updateBuilder.Set(x => x.Location, new GeoJsonPoint
                {
                    Type = "Point",
                    Coordinates = new double[] { updatePropertyDto.Coordinates.Longitude, updatePropertyDto.Coordinates.Latitude }
                }));
            }

            updates.Add(updateBuilder.Set(x => x.UpdatedAt, DateTime.UtcNow));

            if (!updates.Any())
                return await GetPropertyByIdAsync(id);

            var combinedUpdate = updateBuilder.Combine(updates);

            var result = await _propertiesCollection.UpdateOneAsync(
                x => x.Id == id,
                combinedUpdate);

            return result.ModifiedCount > 0 ? await GetPropertyByIdAsync(id) : null;
        }

        public async Task<bool> DeletePropertyAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return false;

            var result = await _propertiesCollection.DeleteOneAsync(x => x.Id == id);
            return result.DeletedCount > 0;
        }

        public async Task<IEnumerable<OwnerDto>> GetOwnersAsync()
        {
            var owners = await _ownersCollection
                .Find(_ => true)
                .ToListAsync();

            return owners.Select(owner => new OwnerDto
            {
                Id = owner.Id,
                IdOwner = owner.IdOwner,
                Name = owner.Name,
                Email = owner.Email,
                Phone = owner.Phone,
                Address = owner.Address,
                Photo = owner.Photo,
                BirthDay = owner.BirthDay,
                CreatedAt = owner.CreatedAt
            });
        }

        public async Task<PropertyTraceDto> AddPropertyTraceAsync(string propertyId, CreatePropertyTraceDto traceDto)
        {
            if (!ObjectId.TryParse(propertyId, out _))
                throw new ArgumentException("Invalid property ID");

            var newTrace = new PropertyTrace
            {
                IdPropertyTrace = traceDto.IdPropertyTrace,
                DateSale = traceDto.DateSale,
                Name = traceDto.Name,
                Value = traceDto.Value,
                Tax = traceDto.Tax,
                IdProperty = traceDto.IdProperty,
                CreatedAt = DateTime.UtcNow
            };

            var update = Builders<Property>.Update
                .Push(x => x.Traces, newTrace)
                .Set(x => x.UpdatedAt, DateTime.UtcNow);

            await _propertiesCollection.UpdateOneAsync(x => x.Id == propertyId, update);

            return new PropertyTraceDto
            {
                Id = newTrace.Id,
                IdPropertyTrace = newTrace.IdPropertyTrace,
                DateSale = newTrace.DateSale,
                Name = newTrace.Name,
                Value = newTrace.Value,
                Tax = newTrace.Tax,
                IdProperty = newTrace.IdProperty,
                CreatedAt = newTrace.CreatedAt
            };
        }

        public async Task<PropertyImageDto> AddPropertyImageAsync(string propertyId, CreatePropertyImageDto imageDto)
        {
            if (!ObjectId.TryParse(propertyId, out _))
                throw new ArgumentException("Invalid property ID");

            var newImage = new PropertyImage
            {
                IdPropertyImage = imageDto.IdPropertyImage,
                IdProperty = propertyId,
                File = imageDto.File,
                Enabled = imageDto.Enabled,
                CreatedAt = DateTime.UtcNow
            };

            var update = Builders<Property>.Update
                .Push(x => x.Images, newImage)
                .Set(x => x.UpdatedAt, DateTime.UtcNow);

            await _propertiesCollection.UpdateOneAsync(x => x.Id == propertyId, update);

            return new PropertyImageDto
            {
                Id = newImage.Id,
                IdPropertyImage = newImage.IdPropertyImage,
                IdProperty = newImage.IdProperty,
                File = newImage.File,
                Enabled = newImage.Enabled,
                CreatedAt = newImage.CreatedAt
            };
        }

        private static PropertyDto MapToDto(Property property)
        {
            return new PropertyDto
            {
                Id = property.Id,
                IdProperty = property.IdProperty,
                IdOwner = property.IdOwner,
                Name = property.Name,
                Address = property.Address,
                Price = property.Price,
                CodeInternal = property.CodeInternal,
                Year = property.Year,
                Enabled = property.Enabled,
                Coordinates = property.Coordinates != null ? new PropertyCoordinatesDto
                {
                    Latitude = property.Coordinates.Latitude,
                    Longitude = property.Coordinates.Longitude
                } : null,
                Images = property.Images?.Select(img => new PropertyImageDto
                {
                    Id = img.Id,
                    IdPropertyImage = img.IdPropertyImage,
                    IdProperty = img.IdProperty,
                    File = img.File,
                    Enabled = img.Enabled,
                    CreatedAt = img.CreatedAt
                }).ToList() ?? new List<PropertyImageDto>(),
                Traces = property.Traces?.Select(trace => new PropertyTraceDto
                {
                    Id = trace.Id,
                    IdPropertyTrace = trace.IdPropertyTrace,
                    DateSale = trace.DateSale,
                    Name = trace.Name,
                    Value = trace.Value,
                    Tax = trace.Tax,
                    IdProperty = trace.IdProperty,
                    CreatedAt = trace.CreatedAt
                }).ToList() ?? new List<PropertyTraceDto>(),
                CreatedAt = property.CreatedAt,
                UpdatedAt = property.UpdatedAt
            };
        }
    }
}