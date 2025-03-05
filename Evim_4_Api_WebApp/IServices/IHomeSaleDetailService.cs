using Evim_4_Api_WebApp.DTOs;

namespace Evim_4_Api_WebApp.IServices
{
    public interface IHomeSaleDetailService
    {
        Task<List<HomeSaleDetailDto>> GetAll();
        Task<HomeSaleDetailDto> Get(int id);
        Task<HomeSaleDetailDto> CreateAsync(HomeSaleDetailDto homesaledetailDto);
        Task UpdateAsync(HomeSaleDetailDto homesaledetailDto);
        Task Delete(int id);
    }
}


