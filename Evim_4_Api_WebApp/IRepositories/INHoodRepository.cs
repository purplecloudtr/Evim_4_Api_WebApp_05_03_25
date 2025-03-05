using Evim_4_Api_WebApp.Entities;

namespace Evim_4_Api_WebApp.IRepositories
{
    public interface INHoodRepository
    {
        Task<List<NHood>> GetAllAsync();
        Task<NHood> GetByIdAsync(int id);
        Task<NHood> CreateAsync(NHood nHood);
        Task UpdateAsync(NHood nHood);
        Task DeleteAsync(NHood nHood);
    }
}
