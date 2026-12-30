using Microsoft.AspNetCore.Mvc;
using Oficina.Api.Models;

namespace Oficina.Api.Repository
{
    public interface IVehicleRepository
    {
        Task<PagedResult<Vehicle>> ListVehicle(int page, int pageSize);
        Task<ActionResult<Vehicle>> GetVehicleByPlate(string plate);
        Task<ActionResult<Vehicle>> CreateVehicle(Vehicle Vehicle);
        Task<ActionResult<Vehicle>> EditVehicle(Vehicle Vehicle, int idVehicle);
        Task<ActionResult<Vehicle>> DeleteVehicle(int idVehicle);
    }
}
