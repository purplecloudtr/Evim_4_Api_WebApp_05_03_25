using Evim_4_Api_WebApp.DTOs;

namespace Evim_4_Api_WebApp.IServices
{
    public interface IHomeSaleService
    {
        Task<List<HomeSaleDto>> GetAll();
        Task<HomeSaleDto> Get(int id);
        Task<HomeSaleDto> CreateAsync(HomeSaleDto homeSaleDto);
        Task UpdateAsync(HomeSaleDto homeSaleDto);
        Task Delete(int id);
    }
}
