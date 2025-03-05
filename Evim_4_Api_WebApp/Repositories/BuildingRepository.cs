using Evim_4_Api_WebApp.Data;
using Evim_4_Api_WebApp.Entities;
using Evim_4_Api_WebApp.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace Evim_4_Api_WebApp.Repositories
{
    public class BuildingRepository : IBuildingRepository
    {
        private readonly Evim4DbContext _context;

        public BuildingRepository (Evim4DbContext context)
        {
            _context = context;
        }

        public async Task<Building> CreateAsync(Building building) //CreateAsync, IRepository'nin implement edilmesiyle geliyor.
        {
            await _context.Buildings.AddAsync(building);       //Buildings'İn geldiği yer DbContextteki "Buildings(get set)" metodu
           await _context.SaveChangesAsync();
            return building;
        }

        public async Task DeleteAsync(Building building)
        {
            _context.Buildings.Remove(building);
            try
            { await _context.SaveChangesAsync(); }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            await _context.SaveChangesAsync();
        }

        public async Task<List<Building>> GetAllAsync()
        {
           return await _context.Buildings.ToListAsync();    //ToListAsync metodu using FrameCore kullanıyor.
        }

        public async Task<Building> GetByIdAsync(int id)
        {
            var building = await _context.Buildings.FindAsync(id);
            return building;
        }

        public async Task UpdateAsync(Building building)
        {
            var orjBuilding = await _context.Buildings.FirstOrDefaultAsync(b => b.BuildingId == building.BuildingId);      
            _context.Entry(orjBuilding).CurrentValues.SetValues(building);
            await _context.SaveChangesAsync();     
        }
    }
}
