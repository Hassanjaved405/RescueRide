using Microsoft.AspNetCore.Mvc;
using RescueRide.Application.Contracts.Services;
using RescueRide.Core.Models;

namespace RescueRide.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationController : ControllerBase
    {
        private readonly ILocationService _locationService;

        public LocationController(ILocationService locationService)
        {
            _locationService = locationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllLocations()
        {
            var allLocations = await _locationService.GetAllLocationsAsync();
            return Ok(allLocations);
        }

        [HttpPost]
        public async Task<IActionResult> PostLocation([FromBody] DriverLocation location)
        {
            if (location == null)
            {
                return BadRequest("Invalid location data.");
            }

            await _locationService.InsertLocationAsync(location);
            return Ok("Document inserted and message published to RabbitMQ.");
        }

        [HttpPatch]
        public async Task<IActionResult> updateLocation([FromBody] DriverLocation location)
        {
            if (location == null || string.IsNullOrEmpty(location.DriverId))
            {
                return BadRequest("Invalid location data.");
            }

            var result = await _locationService.UpdateLocationAsync(location);
            if (result.MatchedCount == 0)
            {
                return NotFound("Driver not found.");
            }

            return Ok("Location updated successfully.");
        }
    }
}

