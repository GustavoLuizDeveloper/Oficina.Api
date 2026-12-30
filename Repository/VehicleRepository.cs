using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Oficina.Api.Data;
using Oficina.Api.Models;

namespace Oficina.Api.Repository
{
    public class VehicleRepository : IVehicleRepository
    {
        private readonly AppDbContext _context;

        public VehicleRepository(AppDbContext context) 
        {
            _context = context;
        }

        public async Task<PagedResult<Vehicle>> ListVehicle(int page, int pageSize)
        {
            var query = _context.Vehicle.AsNoTracking();

            var totalItems = await query.CountAsync();

            var items = await query
                .OrderBy(c => c.Plate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Vehicle>
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalItems = totalItems
            };
        }
        public async Task<ActionResult<Vehicle>> GetVehicleByPlate(string plate)
        {
            var Vehicle = await _context.Vehicle.Where(x => x.Plate.ToLower() == plate.ToLower()).FirstOrDefaultAsync();
            return Vehicle;
        }
        public async Task<ActionResult<Vehicle>> CreateVehicle(Vehicle Vehicle)
        {
            _context.Vehicle.Add(Vehicle);
            await _context.SaveChangesAsync();
            return Vehicle;

        }
        public async Task<ActionResult<Vehicle>> EditVehicle(Vehicle Vehicle, int idVehicle)
        {
            var getVehicle = _context.Vehicle.FirstOrDefault(x => x.Id == idVehicle);
            Vehicle editVehicle = new();
            {
                editVehicle.Plate = getVehicle.Plate;
                editVehicle.Brand = getVehicle.Brand;
                editVehicle.Year = getVehicle.Year;
                editVehicle.Model = getVehicle.Model;
                editVehicle.Client = getVehicle.Client;
            }
            _context.Vehicle.Add(editVehicle);
            await _context.SaveChangesAsync();
            return editVehicle;

        }
        public async Task<ActionResult<Vehicle>> DeleteVehicle(int idVehicle)
        {
            var Vehicle = _context.Vehicle.FirstOrDefault(x => x.Id == idVehicle);
            Vehicle.IsDeleted = true;
            await _context.SaveChangesAsync();
            return Vehicle;

        }
    }
}
