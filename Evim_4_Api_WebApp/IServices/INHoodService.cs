using Evim_4_Api_WebApp.DTOs;

namespace Evim_4_Api_WebApp.IServices
{
    public interface INHoodService
    {
        Task<List<NHoodDto>> GetAll();
        Task<NHoodDto> Get(int id);
        Task<NHoodDto> CreateAsync(NHoodDto nhoodDto);
        Task UpdateAsync(NHoodDto nhoodDto);
        Task Delete(int id);
    }
}
