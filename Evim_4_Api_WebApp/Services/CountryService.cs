using AutoMapper;
using Evim_4_Api_WebApp.DTOs;
using Evim_4_Api_WebApp.Entities;
using Evim_4_Api_WebApp.IRepositories;
using Evim_4_Api_WebApp.IServices;

namespace Evim_4_Api_WebApp.Services
{
    public class CountryService  : ICountryService
    {
        private readonly ICountryRepository _countryRepository;
        private readonly IMapper _mapper;

        public CountryService(ICountryRepository countryRepository, IMapper mapper)
        {
            _countryRepository = countryRepository;
            _mapper = mapper;
        }

        public async Task<CountryDto> CreateAsync(CountryDto countryDto)
        {
            var country = _mapper.Map<Country>(countryDto);
            var createdCountry = await _countryRepository.CreateAsync(country);
            return _mapper.Map<CountryDto>(createdCountry);
        }

        public async Task<List<CountryDto>> GetAll()
        {
            var countries = await _countryRepository.GetAllAsync();
            return _mapper.Map<List<CountryDto>>(countries);
        }

        public async Task<CountryDto> Get(int id)
        {
            var country = await _countryRepository.GetByIdAsync(id);
            return _mapper.Map<CountryDto>(country);
        }

        

        public async Task UpdateAsync(CountryDto countryDto)
        {
            var country = _mapper.Map<Country>(countryDto);
            await _countryRepository.UpdateAsync(country);
        }

        public async Task Delete(int id)
        {
            var country = await _countryRepository.GetByIdAsync(id);
            await _countryRepository.DeleteAsync(country);
        }
    }
}
