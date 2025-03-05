using Evim_4_Api_WebApp.DTOs;


namespace Evim_4_Api_WebApp.IServices
{
    public interface ICityService
    {
        Task<List<CityDto>> GetAll();
        Task<CityDto> Get(int id);
        Task<CityDto> CreateAsync(CityDto cityDto);
        Task UpdateAsync(CityDto cityDto);
        Task Delete(int id);
    }
}
