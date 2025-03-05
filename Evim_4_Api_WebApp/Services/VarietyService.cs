using AutoMapper;
using Evim_4_Api_WebApp.DTOs;
using Evim_4_Api_WebApp.Entities;
using Evim_4_Api_WebApp.IRepositories;
using Evim_4_Api_WebApp.IServices;

namespace Evim_4_Api_WebApp.Services
{
    public class VarietyService      : IVarietyService
    {
        private readonly IVarietyRepository _varietyRepository;
        private readonly IMapper _mapper;
        public VarietyService(IVarietyRepository varietyRepository, IMapper mapper)
        {
            _varietyRepository = varietyRepository;
            _mapper = mapper;
        }
        public async Task<List<VarietyDto>> GetAll()
        {
            var varieties = await _varietyRepository.GetAllAsync();
            return _mapper.Map<List<VarietyDto>>(varieties);
        }
        public async Task<VarietyDto> Get(int id)
        {
            var variety = await _varietyRepository.GetByIdAsync(id);
            return _mapper.Map<VarietyDto>(variety);
        }
        public async Task<VarietyDto> CreateAsync(VarietyDto varietyDto)
        {
            var variety = _mapper.Map<Variety>(varietyDto);
            variety = await _varietyRepository.CreateAsync(variety);
            return _mapper.Map<VarietyDto>(variety);
        }
        public async Task UpdateAsync(VarietyDto varietyDto)
        {
            var variety = _mapper.Map<Variety>(varietyDto);
            await _varietyRepository.UpdateAsync(variety);
        }
        public async Task Delete(int id)
        {
            var variety = await _varietyRepository.GetByIdAsync(id);
            await _varietyRepository.DeleteAsync(variety);
        }
    }
}
