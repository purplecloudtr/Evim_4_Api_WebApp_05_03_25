using Evim_4_Api_WebApp.Data;
using Evim_4_Api_WebApp.Entities;
using Evim_4_Api_WebApp.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace Evim_4_Api_WebApp.Repositories
{
    public class ImageUrlRepository  : IImageUrlRepository
    {

        private readonly Evim4DbContext _context;

        public ImageUrlRepository(Evim4DbContext context)
        {
            _context = context;
        }                                                               

        public async Task<ImageUrl> CreateAsync(ImageUrl imageUrl)
        {
            await _context.Images.AddAsync(imageUrl);
            await _context.SaveChangesAsync();
            return imageUrl;
        }

        public async Task DeleteAsync(ImageUrl imageUrl)
        {
            _context.Images.Remove(imageUrl);
            await _context.SaveChangesAsync();
        }

        public async Task<List<ImageUrl>> GetAllAsync()
        {
            
            return await _context.Images.ToListAsync();
        }

        public async Task<ImageUrl> GetByIdAsync(int id)
        {
            var image = await _context.Images.FindAsync(id);
            return image;
        }

        public async Task UpdateAsync(ImageUrl imageUrl)
        {
            var orjImageUrl = await _context.Images.FirstOrDefaultAsync(i => i.ImageId == imageUrl.ImageId);
            _context.Entry(orjImageUrl).CurrentValues.SetValues(imageUrl);
            await _context.SaveChangesAsync();
        }

    }
}
