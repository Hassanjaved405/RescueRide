using Microsoft.AspNetCore.Mvc;
using RescueRide.Application.Contracts.Services;
using RescueRide.Application.Services;
using RescueRide.Core.Models;

namespace RescueRide.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DriverController : ControllerBase
    {
        private readonly IDriverService _driverService;

        public DriverController(IDriverService driverService)
        {
            _driverService = driverService;
        }

        [HttpGet("GetAllDrivers")]
        public async Task<IActionResult> GetAllDrivers()
        {
            var drivers = await _driverService.GetAllDriversAsync();
            return Ok(drivers);
        }

        [HttpPost("registerDriver")]
        public async Task<IActionResult> RegisterDriver([FromBody] Driver driver)
        {
            if (string.IsNullOrEmpty(driver.Name) || string.IsNullOrEmpty(driver.Phone) || string.IsNullOrEmpty(driver.Email))
                return BadRequest("Missing required fields");
            await _driverService.RegisterDriverAsync(driver);

            return Ok(new { message = "User registered successfully", driver });
        }

        [HttpGet("nearby")]
        public async Task<IActionResult> GetNearbyDrivers([FromQuery] double latitude, [FromQuery] double longitude, [FromQuery] double radius = 10)
        {
            var providers = await _driverService.GetNearbyProvidersAsync(latitude, longitude, radius);
            return Ok(providers);
        }

        [HttpPut("{id}/availability")]
        public async Task<IActionResult> UpdateAvailability(string id, [FromBody] bool isAvailable)
        {
            await _driverService.UpdateAvailabilityAsync(id, isAvailable);
            return Ok("Availability updated successfully.");
        }
    }
}
