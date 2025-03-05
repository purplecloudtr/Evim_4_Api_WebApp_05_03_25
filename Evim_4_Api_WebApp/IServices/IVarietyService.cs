using Evim_4_Api_WebApp.DTOs;

namespace Evim_4_Api_WebApp.IServices
{
    public interface IVarietyService
    {
        Task<List<VarietyDto>> GetAll();
        Task<VarietyDto> Get(int id);
        Task<VarietyDto> CreateAsync(VarietyDto varietyDto);
        Task UpdateAsync(VarietyDto varietyDto);
        Task Delete(int id);
    }
}
