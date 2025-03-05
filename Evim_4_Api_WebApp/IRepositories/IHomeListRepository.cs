using Evim_4_Api_WebApp.Entities;

namespace Evim_4_Api_WebApp.IRepositories
{
    public interface IHomeListRepository
    {
        Task<List<HomeList>> GetAllAsync();
        Task<HomeList> GetByIdAsync(int id);
        Task<HomeList> CreateAsync(HomeList home);
        Task UpdateAsync(HomeList home);
        Task DeleteAsync(HomeList home);
    }
}
