using Evim_4_Api_WebApp.Data;
using Evim_4_Api_WebApp.Entities;
using Evim_4_Api_WebApp.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace Evim_4_Api_WebApp.Repositories
{
    public class CountryRepository : ICountryRepository
    {
        private readonly Evim4DbContext _context;

        public CountryRepository(Evim4DbContext context)
        {
            _context = context;
        }

        public async Task<Country> CreateAsync(Country country)
        {
            await _context.Countries.AddAsync(country);
            await _context.SaveChangesAsync();
            return country;
        }

      

        public async Task DeleteAsync(Country country)
        {
            _context.Countries.Remove(country);
            await _context.SaveChangesAsync();
        }

     

        public async Task<List<Country>> GetAllAsync()
        {
            return await _context.Countries.ToListAsync();  //ToListAsync metodu using FrameCore kullanıyor.
        }


        public async Task<Country> GetByIdAsync(int id)
        {
            var country = await _context.Countries.FindAsync(id);
            return country;
        }

        public async Task UpdateAsync(Country country)
        {
            var orjCountry = await _context.Countries.FirstOrDefaultAsync(c=> c.CountryId == country.CountryId);
            _context.Entry(orjCountry).CurrentValues.SetValues(country);
            await _context.SaveChangesAsync();
        }
    }
}
