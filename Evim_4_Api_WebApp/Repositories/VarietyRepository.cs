using Evim_4_Api_WebApp.Data;
using Evim_4_Api_WebApp.Entities;
using Evim_4_Api_WebApp.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace Evim_4_Api_WebApp.Repositories
{
    public class VarietyRepository  : IVarietyRepository
    {
        private readonly Evim4DbContext _context;

        public VarietyRepository(Evim4DbContext context)
        {
            _context = context;
        }

        public async Task<Variety> CreateAsync(Variety variety)
        {
            await _context.Varieties.AddAsync(variety);
            await _context.SaveChangesAsync(); 
            return variety;

        }

        public async Task DeleteAsync(Variety variety)
        {
            _context.Varieties.Remove(variety);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Variety>> GetAllAsync()
        {
            return await _context.Varieties.ToListAsync();
        }

        public async Task<Variety> GetByIdAsync(int id)
        {
            var variety = await _context.Varieties.FindAsync(id);
            return variety;
        }

        public async Task UpdateAsync(Variety variety)
        {
            var orjvariety = await _context.Varieties.FirstOrDefaultAsync(v => v.VarietyId == variety.VarietyId);
            _context.Entry(orjvariety).CurrentValues.SetValues(variety);
            await _context.SaveChangesAsync();
        }
    }
}
