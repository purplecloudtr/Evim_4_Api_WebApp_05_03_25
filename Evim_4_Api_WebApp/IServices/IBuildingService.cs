using Evim_4_Api_WebApp.DTOs;

namespace Evim_4_Api_WebApp.IServices
{
    public interface IBuildingService
    {
        Task<List<BuildingDto>> GetAll();
        Task<BuildingDto> Get(int id);
        Task<BuildingDto> CreateAsync(BuildingDto buildingdto);
        Task UpdateAsync(BuildingDto buildingdto);
        Task Delete(int id);
    }
}
