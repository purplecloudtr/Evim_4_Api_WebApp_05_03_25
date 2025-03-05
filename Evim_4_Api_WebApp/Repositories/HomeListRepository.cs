using Evim_4_Api_WebApp.Data;
using Evim_4_Api_WebApp.Entities;
using Evim_4_Api_WebApp.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace Evim_4_Api_WebApp.Repositories
{
    public class HomeListRepository : IHomeListRepository
    {
        private readonly Evim4DbContext _context;

        public HomeListRepository(Evim4DbContext context)
        {
            _context = context;
        }

        public async Task<HomeList> CreateAsync(HomeList home)
        {
            await _context.Homes.AddAsync(home);       //Buildings'İn geldiği yer DbContextteki "Buildings(get set)" metodu
            await _context.SaveChangesAsync();
            return home;
        }

        public async Task DeleteAsync(HomeList home)
        {
            _context.Homes.Remove(home);
            await _context.SaveChangesAsync();
        }

        public async Task<List<HomeList>> GetAllAsync()
        {
            return await _context.Homes.ToListAsync();
        }

        public async Task<HomeList> GetByIdAsync(int id)
        {
            var home = await _context.Homes
            .Include(h => h.Variety)    // Variety ilişkisini yükle
            .Include(h => h.Building)   // Building ilişkisini yükle
            .Include(h => h.Situation)  // Situation ilişkisini yükle
            .FirstOrDefaultAsync(h => h.HomeId == id); // HomeId'ye göre filtrele

            return home;
            //var home = await _context.Homes.FindAsync(id);
            //return home;
        }

        public async Task UpdateAsync(HomeList home)
        {
            var orjHome = await _context.Homes.FirstOrDefaultAsync(b => b.HomeId == home.HomeId);
            _context.Entry(orjHome).CurrentValues.SetValues(home);
            await _context.SaveChangesAsync();
        }
    }
}
