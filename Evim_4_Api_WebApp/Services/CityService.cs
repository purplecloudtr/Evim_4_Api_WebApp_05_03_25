using AutoMapper;
using Evim_4_Api_WebApp.DTOs;
using Evim_4_Api_WebApp.Entities;
using Evim_4_Api_WebApp.IRepositories;
using Evim_4_Api_WebApp.IServices;

namespace Evim_4_Api_WebApp.Services
{
    public class CityService : ICityService
    {
        private readonly ICityRepository _cityRepository;
        private readonly IMapper _mapper;

        public CityService(ICityRepository cityRepository, IMapper mapper)
        {
            _cityRepository = cityRepository;
            _mapper = mapper;
        }

        public async Task<CityDto> CreateAsync(CityDto cityDto)
        {
            var city = _mapper.Map<City>(cityDto);
            city = await _cityRepository.CreateAsync(city);
            return _mapper.Map<CityDto>(city);
        }


        public async Task<List<CityDto>> GetAll()
        {
            var cities = await _cityRepository.GetAllAsync();
            return _mapper.Map<List<CityDto>>(cities);
        }

        public async Task<CityDto> Get(int id)
        {
            var city = await _cityRepository.GetByIdAsync(id);
            return _mapper.Map<CityDto>(city);
        }



        public async Task UpdateAsync(CityDto cityDto)
        {
            var city = _mapper.Map<City>(cityDto);
            await _cityRepository.UpdateAsync(city);
        }

        public async Task Delete(int id)
        {
            var city = await _cityRepository.GetByIdAsync(id);
            await _cityRepository.DeleteAsync(city);
        }

    }
}
