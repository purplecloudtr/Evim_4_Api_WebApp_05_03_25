using Evim_4_Api_WebApp.DTOs;

namespace Evim_4_Api_WebApp.IServices
{
    public interface IImageUrlService
    {
        Task<List<ImageUrlDto>> GetAll();

        Task<ImageUrlDto> Get(int id);

        Task<ImageUrlDto> CreateAsync(ImageUrlDto imageurlDto);

        Task UpdateAsync(ImageUrlDto imageurlDto);

        Task Delete(int id);
    }
}
