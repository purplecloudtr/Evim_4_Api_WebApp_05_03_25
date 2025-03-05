using Evim_4_Api_WebApp.Entities;

namespace Evim_4_Api_WebApp.IRepositories
{
    public interface IHomeSaleDetailRepository
    {
        Task<List<HomeSaleDetail>> GetAllAsync();
        Task<HomeSaleDetail> GetByIdAsync(int id);
        Task<HomeSaleDetail> CreateAsync(HomeSaleDetail homeSaleDetail);
        Task UpdateAsync(HomeSaleDetail homeSaleDetail);
        Task DeleteAsync(HomeSaleDetail homeSaleDetail);
    }
}
