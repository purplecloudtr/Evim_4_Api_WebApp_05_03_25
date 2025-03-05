using Evim_4_Api_WebApp.Data;
using Evim_4_Api_WebApp.Entities;
using Evim_4_Api_WebApp.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace Evim_4_Api_WebApp.Repositories
{
    public class SituationRepository   : ISituationRepository
    {

        private readonly Evim4DbContext _context;
        public SituationRepository(Evim4DbContext context)
        {
            _context = context;
        }

        public async Task<Situation> CreateAsync(Situation situation)
        {
            await _context.Situations.AddAsync(situation);
            await _context.SaveChangesAsync();
            return situation;
        }

        public async Task DeleteAsync(Situation situation)
        {
            _context.Situations.Remove(situation);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Situation>> GetAllAsync()
        {
            return await _context.Situations.ToListAsync();
        }

        public async Task<Situation> GetByIdAsync(int id)
        {
            var situation = await _context.Situations.FindAsync(id);
            return situation;
        }

        public async Task UpdateAsync(Situation situation)
        {
            var orjSituation = await _context.Situations.FirstOrDefaultAsync(s => s.SituationId == situation.SituationId);
            _context.Entry(orjSituation).CurrentValues.SetValues(situation);
            await _context.SaveChangesAsync();                              

        }
    }
}
