using Evim_4_Api_WebApp.Entities;

namespace Evim_4_Api_WebApp.IRepositories
{
    public interface IHomeSaleRepository
    {
        Task<List<HomeSale>> GetAllAsync();
        Task<HomeSale> GetByIdAsync(int id);
        Task<HomeSale> CreateAsync(HomeSale homeSale);
        Task UpdateAsync(HomeSale homeSale);
        Task DeleteAsync(HomeSale homeSale);

    }
}
