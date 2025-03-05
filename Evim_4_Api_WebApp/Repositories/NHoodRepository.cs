using Evim_4_Api_WebApp.Data;
using Evim_4_Api_WebApp.Entities;
using Evim_4_Api_WebApp.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace Evim_4_Api_WebApp.Repositories
{
    public class NHoodRepository   : INHoodRepository
    {
        private readonly Evim4DbContext _context;
        public NHoodRepository (Evim4DbContext context)
        {
            _context = context;
        }

        public async Task<NHood> CreateAsync(NHood nHood)
        {
           await _context.NHoods.AddAsync(nHood);
           await _context.SaveChangesAsync();
           return nHood;
        }

        public async Task DeleteAsync(NHood nHood)
        {
            _context.NHoods.Remove(nHood);
            await _context.SaveChangesAsync();
        }

        public async Task<List<NHood>> GetAllAsync()
        {
            return await _context.NHoods.ToListAsync();
        }

        public async Task<NHood> GetByIdAsync(int id)
        {
            var nHood = await _context.NHoods.FindAsync(id);
            return nHood;
        }

        public async Task UpdateAsync(NHood nHood)
        {
            var orjNHood = await _context.NHoods.FirstOrDefaultAsync (n => n.NHoodId == nHood.NHoodId);
            _context.Entry(orjNHood).CurrentValues.SetValues(nHood);
            await _context.SaveChangesAsync();
        }
    }
}
