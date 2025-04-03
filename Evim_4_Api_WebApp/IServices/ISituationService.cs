using Evim_4_Api_WebApp.DTOs;

namespace Evim_4_Api_WebApp.IServices
{
    public interface ISituationService
    {
        Task<List<SituationDto>> GetAll();


        Task<SituationDto> Get(int id);
        Task<SituationDto> CreateAsync(SituationDto situationDto);
        Task UpdateAsync(SituationDto situationDto);
        Task Delete(int id);
    }
}
