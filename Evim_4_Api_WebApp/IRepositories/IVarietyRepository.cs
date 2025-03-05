using Evim_4_Api_WebApp.Entities;

namespace Evim_4_Api_WebApp.IRepositories
{
    public interface IVarietyRepository
    {
        Task<List<Variety>> GetAllAsync();
        Task<Variety> GetByIdAsync(int id);
        Task<Variety> CreateAsync(Variety variety);
        Task UpdateAsync(Variety variety);
        Task DeleteAsync(Variety variety);
    }
}
