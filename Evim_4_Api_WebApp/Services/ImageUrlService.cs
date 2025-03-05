using AutoMapper;
using Evim_4_Api_WebApp.DTOs;
using Evim_4_Api_WebApp.Entities;
using Evim_4_Api_WebApp.IRepositories;
using Evim_4_Api_WebApp.IServices;

namespace Evim_4_Api_WebApp.Services
{
    public class ImageUrlService : IImageUrlService
    {
        private readonly IImageUrlRepository _imageUrlRepository;
        private readonly IMapper _mapper;
        public ImageUrlService(IImageUrlRepository imageUrlRepository, IMapper mapper)
        {
            _imageUrlRepository = imageUrlRepository;
            _mapper = mapper;
        }
        public async Task<ImageUrlDto> CreateAsync(ImageUrlDto imageurlDto)
        {
            var imageurl = _mapper.Map<ImageUrl>(imageurlDto);
            var resultImageUrl = await _imageUrlRepository.CreateAsync(imageurl);
            return _mapper.Map<ImageUrlDto>(resultImageUrl);
        }
        public async Task<List<ImageUrlDto>> GetAll()
        {
            var imageUrls = await _imageUrlRepository.GetAllAsync();
            return _mapper.Map<List<ImageUrlDto>>(imageUrls);
        }
        public async Task<ImageUrlDto> Get(int id)
        {
            var imageUrl = await _imageUrlRepository.GetByIdAsync(id);
            return _mapper.Map<ImageUrlDto>(imageUrl);
        }
        public async Task UpdateAsync(ImageUrlDto imageurlDto)
        {
            var imageurl = _mapper.Map<ImageUrl>(imageurlDto);
            await _imageUrlRepository.UpdateAsync(imageurl);
        }
        public async Task Delete(int id)
        {
            var imageUrl = await _imageUrlRepository.GetByIdAsync(id);
            await _imageUrlRepository.DeleteAsync(imageUrl);
        }

    }
}
