using Evim_4_Api_WebApp.DTOs;
using Evim_4_Api_WebApp.ViewModels;

namespace Evim_4_Api_WebApp.IServices
{
    public interface IHomeListService
    {
        Task<List<HomeListDto>> GetAllAsync();

        Task<HomeListDto> GetByIdAsync(int id);
    
        Task<HomeListDto> CreateAsync(HomeListDto home);

        Task UpdateAsync(HomeListDto home);

        Task DeleteAsync(HomeListDto home);
       
        Task Add(HomeListDto home);
    }
}
