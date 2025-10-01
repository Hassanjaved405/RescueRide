using Microsoft.AspNetCore.Mvc;
using RescueRide.Application.Contracts.Services;
using RescueRide.Core.Models;

namespace RescueRide.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehicleController : ControllerBase
    {
        private readonly IVehicleService _vehicleService;

        public VehicleController(IVehicleService vehicleService)
        {
            _vehicleService = vehicleService;
        }

        [HttpPost]
        public async Task<IActionResult> AddVehicle([FromBody] Vehicle vehicle)
        {
            await _vehicleService.AddVehicleAsync(vehicle);
            return Ok("Vehicle added successfully.");
        }

        [HttpGet("user/{id}")]
        public async Task<IActionResult> GetVehiclesByUserId(string id)
        {
            var vehicles = await _vehicleService.GetVehiclesByUserIdAsync(id);
            return Ok(vehicles);
        }
    }


}
