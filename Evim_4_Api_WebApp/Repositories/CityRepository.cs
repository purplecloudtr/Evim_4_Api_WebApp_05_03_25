using Evim_4_Api_WebApp.Data;
using Evim_4_Api_WebApp.Entities;
using Evim_4_Api_WebApp.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace Evim_4_Api_WebApp.Repositories
{
    public class CityRepository : ICityRepository
    {
        private readonly Evim4DbContext _context;
        public CityRepository(Evim4DbContext context) 
        {
            _context = context;
        }

        public async Task<City> CreateAsync(City city)
        {
            await _context.Cities.AddAsync(city);
            await _context.SaveChangesAsync();
            return city;
        }

        public async Task DeleteAsync(City city)
        {
            _context.Cities.Remove(city);
            await _context.SaveChangesAsync();
        }

        public async Task<List<City>> GetAllAsync()
        {
            return await _context.Cities.ToListAsync();
        }

        public async Task<City> GetByIdAsync(int id)
        {
            var city = await _context.Cities.FindAsync(id);
            return city;
        }

        public async Task UpdateAsync(City city)
        {
            var orjCity = await _context.Cities.FirstOrDefaultAsync(c => c.CityId == city.CityId);
            _context.Entry(orjCity).CurrentValues.SetValues(city);
            await _context.SaveChangesAsync();
        }
    }
}
