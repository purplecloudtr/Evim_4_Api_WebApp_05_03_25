using Evim_4_Api_WebApp.DTOs;

namespace Evim_4_Api_WebApp.IServices
{
    public interface ICountryService
    {
        Task<List<CountryDto>> GetAll();
        Task<CountryDto> Get(int id);
        Task<CountryDto> CreateAsync(CountryDto countryDto);
        Task UpdateAsync(CountryDto countryDto);
        Task Delete(int id);
    }
}
