using AutoMapper;
using Evim_4_Api_WebApp.DTOs;
using Evim_4_Api_WebApp.Entities;
using Evim_4_Api_WebApp.IRepositories;
using Evim_4_Api_WebApp.IServices;

namespace Evim_4_Api_WebApp.Services
{
    public class NHoodService   : INHoodService
    {
        private readonly INHoodRepository _nHoodRepository;
        private readonly IMapper _mapper;
        public NHoodService(INHoodRepository nHoodRepository, IMapper mapper)
        {
            _nHoodRepository = nHoodRepository;
            _mapper = mapper;
        }
        public async Task<List<NHoodDto>> GetAll()
        {
            var nHoods = await _nHoodRepository.GetAllAsync();
            return _mapper.Map<List<NHoodDto>>(nHoods);
        }
        public async Task<NHoodDto> Get(int id)
        {
            var nHood = await _nHoodRepository.GetByIdAsync(id);
            return _mapper.Map<NHoodDto>(nHood);
        }
        public async Task<NHoodDto> CreateAsync(NHoodDto nhoodDto)
        {
            var nHood = _mapper.Map<NHood>(nhoodDto);
            var createdNHood = await _nHoodRepository.CreateAsync(nHood);
            return _mapper.Map<NHoodDto>(createdNHood);
        }
        public async Task UpdateAsync(NHoodDto nhoodDto)
        {
            var nHood = _mapper.Map<NHood>(nhoodDto);
            await _nHoodRepository.UpdateAsync(nHood);
        }
        public async Task Delete(int id)
        {
            var nHood = await _nHoodRepository.GetByIdAsync(id);
            await _nHoodRepository.DeleteAsync(nHood);
        }
    }
}
