using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Oficina.Api.Controllers;
using Oficina.Api.Data;
using Oficina.Api.Models;
using Oficina.Api.Repository;
using System.Net.Sockets;

namespace Oficina.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VehicleController : ControllerBase
    {
        private readonly IVehicleRepository _repository;

        public VehicleController(IVehicleRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("/listVehicle")]
        public async Task<ActionResult<PagedResult<Vehicle>>> listVehicle([FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 50) pageSize = 50;

            var result = await _repository.ListVehicle(page, pageSize);
            return Ok(result);
        }

        [HttpGet("/getVehicleByPlate")]
        public async Task<ActionResult<Vehicle>> getVehicleByPlate(string Plate)
        {
            var vehicle = await _repository.GetVehicleByPlate(Plate);
            if (vehicle == null) NotFound();
            return Ok(vehicle);
        }

        [HttpPost("/createVehicle")]
        public async Task<ActionResult<Vehicle>> createVehicle(Vehicle vehicle)
        {
            var createVehicle = await _repository.CreateVehicle(vehicle);
            if (createVehicle == null) NotFound();
            return Ok(createVehicle);
        }

        [HttpPut("/editVehicle/{idVehicle: int}")]
        public async Task<ActionResult<Vehicle>> editVehicle(Vehicle vehicle, int idVehicle)
        {
            var editVehicle = await _repository.EditVehicle(vehicle, idVehicle);
            if (editVehicle == null) NotFound();
            return Ok(editVehicle);
        }
    }
}
