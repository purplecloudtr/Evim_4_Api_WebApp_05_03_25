using AutoMapper;
using Evim_4_Api_WebApp.DTOs;
using Evim_4_Api_WebApp.Entities;
using Evim_4_Api_WebApp.IRepositories;
using Evim_4_Api_WebApp.IServices;

namespace Evim_4_Api_WebApp.Services
{
    public class SituationService : ISituationService
    {
        private readonly ISituationRepository _situationRepository;
        private readonly IMapper _mapper;


        public SituationService(ISituationRepository situationRepository, IMapper mapper)
        {
            _situationRepository = situationRepository;
            _mapper = mapper;
        }

        public async Task<SituationDto> CreateAsync(SituationDto situationDto)
        {
            var situation = _mapper.Map<Situation>(situationDto);
            var resultSituation = await _situationRepository.CreateAsync(situation);
            return _mapper.Map<SituationDto>(resultSituation);
        }

        public async Task<List<SituationDto>> GetAll()
        {
            var situations = await _situationRepository.GetAllAsync();
            return _mapper.Map<List<SituationDto>>(situations);
        }

        //public async Task<IEnumerable<SituationViewModel>> GetAll()
        //{
        //    var list = await _situationRepository.GetAllAsync();
        //    return _mapper.Map<IEnumerable<SituationViewModel>>(list);

        //}

        public async Task<SituationDto> Get(int id)
        {
            var situation = await _situationRepository.GetByIdAsync(id);
            return _mapper.Map<SituationDto>(situation);
        }

        public async Task UpdateAsync(SituationDto situationDto)
        {
            var situation = _mapper.Map<Situation>(situationDto);
            await _situationRepository.UpdateAsync(situation);
        }

        public async Task Delete(int id)
        {
            var situation = await _situationRepository.GetByIdAsync(id);
            await _situationRepository.DeleteAsync(situation);
        }


    }


}
