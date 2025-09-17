using Microsoft.AspNetCore.Mvc;
using PropertyManagement.API.DTOs;
using PropertyManagementAPI.Services;

namespace PropertyManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropertiesController : ControllerBase
    {
        private readonly IPropertyService _propertyService;
        private readonly ILogger<PropertiesController> _logger;

        public PropertiesController(IPropertyService propertyService, ILogger<PropertiesController> logger)
        {
            _propertyService = propertyService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<PropertyDto>>> GetProperties([FromQuery] PropertyFilterDto filter)
        {
            try
            {
                if (filter.Page < 1) filter.Page = 1;
                if (filter.PageSize < 1 || filter.PageSize > 100) filter.PageSize = 10;

                var result = await _propertyService.GetPropertiesAsync(filter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting properties");
                return StatusCode(500, new { message = "An error occurred while processing your request" });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PropertyDto>> GetProperty(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return BadRequest(new { message = "Property ID is required" });
                }

                var property = await _propertyService.GetPropertyByIdAsync(id);
                
                if (property == null)
                {
                    return NotFound(new { message = $"Property with ID {id} not found" });
                }

                return Ok(property);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting property with ID {Id}", id);
                return StatusCode(500, new { message = "An error occurred while processing your request" });
            }
        }

        [HttpPost]
        public async Task<ActionResult<PropertyDto>> CreateProperty([FromBody] CreatePropertyDto createPropertyDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var property = await _propertyService.CreatePropertyAsync(createPropertyDto);
                return CreatedAtAction(nameof(GetProperty), new { id = property.Id }, property);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating property");
                return StatusCode(500, new { message = "An error occurred while processing your request" });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<PropertyDto>> UpdateProperty(string id, [FromBody] UpdatePropertyDto updatePropertyDto)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return BadRequest(new { message = "Property ID is required" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var property = await _propertyService.UpdatePropertyAsync(id, updatePropertyDto);
                
                if (property == null)
                {
                    return NotFound(new { message = $"Property with ID {id} not found" });
                }

                return Ok(property);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating property with ID {Id}", id);
                return StatusCode(500, new { message = "An error occurred while processing your request" });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteProperty(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return BadRequest(new { message = "Property ID is required" });
                }

                var deleted = await _propertyService.DeletePropertyAsync(id);
                
                if (!deleted)
                {
                    return NotFound(new { message = $"Property with ID {id} not found" });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting property with ID {Id}", id);
                return StatusCode(500, new { message = "An error occurred while processing your request" });
            }
        }


        [HttpPost("{id}/traces")]
        public async Task<ActionResult<PropertyTraceDto>> AddPropertyTrace(string id, [FromBody] CreatePropertyTraceDto traceDto)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return BadRequest(new { message = "Property ID is required" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                traceDto.IdProperty = id;
                var trace = await _propertyService.AddPropertyTraceAsync(id, traceDto);
                return CreatedAtAction(nameof(GetProperty), new { id }, trace);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding trace to property {Id}", id);
                return StatusCode(500, new { message = "An error occurred while processing your request" });
            }
        }

        [HttpPost("{id}/images")]
        public async Task<ActionResult<PropertyImageDto>> AddPropertyImage(string id, [FromBody] CreatePropertyImageDto imageDto)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return BadRequest(new { message = "Property ID is required" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var image = await _propertyService.AddPropertyImageAsync(id, imageDto);
                return CreatedAtAction(nameof(GetProperty), new { id }, image);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding image to property {Id}", id);
                return StatusCode(500, new { message = "An error occurred while processing your request" });
            }
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class OwnersController : ControllerBase
    {
        private readonly IPropertyService _propertyService;
        private readonly ILogger<OwnersController> _logger;

        public OwnersController(IPropertyService propertyService, ILogger<OwnersController> logger)
        {
            _propertyService = propertyService;
            _logger = logger;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<OwnerDto>>> GetOwners()
        {
            try
            {
                var owners = await _propertyService.GetOwnersAsync();
                return Ok(owners);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting owners");
                return StatusCode(500, new { message = "An error occurred while processing your request" });
            }
        }
    }
}