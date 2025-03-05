using AutoMapper;
using Evim_4_Api_WebApp.DTOs;
using Evim_4_Api_WebApp.Entities;
using Evim_4_Api_WebApp.IRepositories;
using Evim_4_Api_WebApp.IServices;

namespace Evim_4_Api_WebApp.Services
{
    public class HomeSaleService    : IHomeSaleService
    {
        private readonly IHomeSaleRepository _homeSaleRepository;
        private readonly IMapper _mapper;
        
        public HomeSaleService(IHomeSaleRepository homeSaleRepository, IMapper mapper)
        {
            _homeSaleRepository = homeSaleRepository;
            _mapper = mapper;
        }

        public async Task<HomeSaleDto> CreateAsync(HomeSaleDto homeSaledto)
        {
            var homeSale = _mapper.Map<HomeSale>(homeSaledto);
            var resultHomeSale = await _homeSaleRepository.CreateAsync(homeSale);
            return _mapper.Map<HomeSaleDto>(resultHomeSale);
        }

        public async Task<List<HomeSaleDto>> GetAll()
        {
            var homeSales = await _homeSaleRepository.GetAllAsync();
            return _mapper.Map<List<HomeSaleDto>>(homeSales);
        }

        public async Task<HomeSaleDto> Get(int id)
        {
            var homeSale = await _homeSaleRepository.GetByIdAsync(id);
            return _mapper.Map<HomeSaleDto>(homeSale);
        }

        public async Task UpdateAsync(HomeSaleDto homeSaleDto)
        {
            var homeSale = _mapper.Map<HomeSale>(homeSaleDto);
            await _homeSaleRepository.UpdateAsync(homeSale);
        }


        public async Task Delete(int id)
        {
            var homeSale = await _homeSaleRepository.GetByIdAsync(id);
            await _homeSaleRepository.DeleteAsync(homeSale);
        }


    }
}
