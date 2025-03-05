using Evim_4_Api_WebApp.Data;
using Evim_4_Api_WebApp.Entities;
using Evim_4_Api_WebApp.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace Evim_4_Api_WebApp.Repositories
{
    public class HomeSaleRepository : IHomeSaleRepository
    {

        private readonly Evim4DbContext _context;
        public HomeSaleRepository (Evim4DbContext context)
        {
            _context = context;
        }

        public async Task<HomeSale> CreateAsync(HomeSale homeSale)
        {
            await _context.HomeSales.AddAsync(homeSale);       //Buildings'İn geldiği yer DbContextteki "Buildings(get set)" metodu
            await _context.SaveChangesAsync();
            return homeSale;
        }

        public async Task DeleteAsync(HomeSale homeSale)
        {
            _context.HomeSales.Remove(homeSale);
            await _context.SaveChangesAsync();
        }

        public async Task<List<HomeSale>> GetAllAsync()
        {
            return await _context.HomeSales.ToListAsync();
        }

        public async Task<HomeSale> GetByIdAsync(int id)
        {
            var homeSale = await _context.HomeSales.FindAsync(id);
            return homeSale;
        }

        public async Task UpdateAsync(HomeSale homeSale)
        {
            var orjHomeSale = await _context.HomeSales.FirstOrDefaultAsync(b => b.HomeSaleId == homeSale.HomeSaleId);
            _context.Entry(orjHomeSale).CurrentValues.SetValues(homeSale);
            await _context.SaveChangesAsync();
        }
    }
}
