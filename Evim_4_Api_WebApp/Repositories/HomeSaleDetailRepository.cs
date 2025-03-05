using Evim_4_Api_WebApp.Data;
using Evim_4_Api_WebApp.Entities;
using Evim_4_Api_WebApp.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace Evim_4_Api_WebApp.Repositories
{
    public class HomeSaleDetailRepository : IHomeSaleDetailRepository
    {

        private readonly Evim4DbContext _context;
        public HomeSaleDetailRepository (Evim4DbContext context)
        {
            _context = context;
        }

        public async Task<HomeSaleDetail> CreateAsync(HomeSaleDetail homeSaleDetail)
        {
            await _context.HomeSaleDetails.AddAsync(homeSaleDetail);       //Buildings'İn geldiği yer DbContextteki "Buildings(get set)" metodu
            await _context.SaveChangesAsync();
            return homeSaleDetail;
        }

        public async Task DeleteAsync(HomeSaleDetail homeSaleDetail)
        {
            _context.HomeSaleDetails.Remove(homeSaleDetail);
            await _context.SaveChangesAsync();
        }

        public async Task<List<HomeSaleDetail>> GetAllAsync()
        {
            return await _context.HomeSaleDetails.ToListAsync();
        }

        public async Task<HomeSaleDetail> GetByIdAsync(int id)
        {
            var homesaledetail = await _context.HomeSaleDetails.FindAsync(id);
            return homesaledetail;
        }

        public async Task UpdateAsync(HomeSaleDetail homeSaleDetail)
        {
            var orjHomeSaleDetail = await _context.HomeSaleDetails.FirstOrDefaultAsync(b => b.HomeSaleDetailId == homeSaleDetail.HomeSaleDetailId);
            _context.Entry(orjHomeSaleDetail).CurrentValues.SetValues(homeSaleDetail);
            await _context.SaveChangesAsync();
        }
    }

}
