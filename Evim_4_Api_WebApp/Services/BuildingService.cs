using AutoMapper;
using Evim_4_Api_WebApp.DTOs;
using Evim_4_Api_WebApp.Entities;
using Evim_4_Api_WebApp.IRepositories;
using Evim_4_Api_WebApp.IServices;

namespace Evim_4_Api_WebApp.Services
{
    public class BuildingService : IBuildingService
    {
        private readonly IBuildingRepository _buildingRepository;
        private readonly IMapper _mapper;


        public BuildingService(IBuildingRepository buildingRepository, IMapper mapper)
        {
            _buildingRepository = buildingRepository;
            _mapper = mapper;
        }

        public async Task<BuildingDto> CreateAsync(BuildingDto buildingdto)
        {
           var building = _mapper.Map<Building>(buildingdto);
           var createdBuilding = await _buildingRepository.CreateAsync(building);
           return _mapper.Map<BuildingDto>(createdBuilding);
        }

        public async Task<List<BuildingDto>> GetAll()
        {
            var buildingList = await _buildingRepository.GetAllAsync();
            return _mapper.Map<List<BuildingDto>>(buildingList);

        }

        public async Task<BuildingDto> Get(int id)
        {
            var building = await _buildingRepository.GetByIdAsync(id);
            return _mapper.Map<BuildingDto>(building);
        }

        public async Task UpdateAsync(BuildingDto buildingdto)
        {
            var building = _mapper.Map<Building>(buildingdto);
            await _buildingRepository.UpdateAsync(building);
        }

        public async Task Delete(int id)
        {
            var home = await _buildingRepository.GetByIdAsync(id);
            await _buildingRepository.DeleteAsync(home);
        }
    }
}
