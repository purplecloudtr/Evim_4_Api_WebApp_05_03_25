using AutoMapper;
using Evim_4_Api_WebApp.DTOs;
using Evim_4_Api_WebApp.Entities;
using Evim_4_Api_WebApp.IRepositories;
using Evim_4_Api_WebApp.IServices;

namespace Evim_4_Api_WebApp.Services
{
    public class HomeSaleDetailService  : IHomeSaleDetailService
    {
        private readonly IHomeSaleDetailRepository _homeSaleDetailRepository;
        private readonly IMapper _mapper;

        public HomeSaleDetailService(IHomeSaleDetailRepository homeSaleDetailRepository, IMapper mapper)
        {
            _homeSaleDetailRepository = homeSaleDetailRepository;
            _mapper = mapper;
        }

        public async Task<HomeSaleDetailDto> CreateAsync(HomeSaleDetailDto homeSaleDetailDto)
        {
            var homeSaleDetail = _mapper.Map<HomeSaleDetail>(homeSaleDetailDto);
            var homesaledetailResult = await _homeSaleDetailRepository.CreateAsync(homeSaleDetail);
            return _mapper.Map<HomeSaleDetailDto>(homesaledetailResult);
        }

        public async Task<List<HomeSaleDetailDto>> GetAll()
        {
            var homesaledetails = await _homeSaleDetailRepository.GetAllAsync();
            return _mapper.Map<List<HomeSaleDetailDto>>(homesaledetails);
        }

        public async Task<HomeSaleDetailDto> Get(int id)
        {
            var homesaledetail = await _homeSaleDetailRepository.GetByIdAsync(id);
            return _mapper.Map<HomeSaleDetailDto>(homesaledetail);
        }
        
        public async Task UpdateAsync(HomeSaleDetailDto homeSaleDetailDto)
        {
            var homesaledetail = _mapper.Map<HomeSaleDetail>(homeSaleDetailDto);
            await _homeSaleDetailRepository.UpdateAsync(homesaledetail);
        }
        public async Task Delete (int id) 
        {
            var homeSaleDetail = await _homeSaleDetailRepository.GetByIdAsync(id);
            await _homeSaleDetailRepository.DeleteAsync(homeSaleDetail);
        }


       
    }
}
