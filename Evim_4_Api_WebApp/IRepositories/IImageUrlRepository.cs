using Evim_4_Api_WebApp.Entities;

namespace Evim_4_Api_WebApp.IRepositories
{
    public interface IImageUrlRepository
    {
        Task<List<ImageUrl>> GetAllAsync();
        Task<ImageUrl> GetByIdAsync(int id);
        Task<ImageUrl> CreateAsync(ImageUrl imageUrl);
        Task UpdateAsync(ImageUrl imageUrl);
        Task DeleteAsync(ImageUrl imageUrl);

    }
}
