using Evim_4_Api_WebApp.Entities;

namespace Evim_4_Api_WebApp.IRepositories
{
    public interface ISituationRepository
    {
        Task<List<Situation>> GetAllAsync();



        Task<Situation> GetByIdAsync(int id);
        Task<Situation> CreateAsync(Situation situation);
        Task UpdateAsync(Situation situation);
        Task DeleteAsync(Situation situation);
    }
}
