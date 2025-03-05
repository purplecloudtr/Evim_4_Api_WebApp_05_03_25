using Evim_4_Api_WebApp.Entities;

namespace Evim_4_Api_WebApp.IRepositories
{
    public interface IBuildingRepository
    {
        Task<List<Building>>GetAllAsync();
        Task<Building> GetByIdAsync(int id);

        Task<Building> CreateAsync(Building building);

        Task UpdateAsync(Building building);

        Task DeleteAsync(Building building); 
      


    }
}
