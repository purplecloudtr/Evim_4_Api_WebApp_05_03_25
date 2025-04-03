using AutoMapper;
using Evim_4_Api_WebApp.DTOs;
using Evim_4_Api_WebApp.Entities;
using Evim_4_Api_WebApp.IRepositories;
using Evim_4_Api_WebApp.IServices;
using Evim_4_Api_WebApp.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;   //USERID İÇİN


namespace Evim_4_Api_WebApp.Services
{
    public class HomeListService : IHomeListService
    {
        private readonly IHomeListRepository _homeRepository;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor; // USERID İÇİN Yeni bağımlılık



        public HomeListService(IHomeListRepository homeRepository, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _homeRepository = homeRepository;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor; // USERID İÇİN Yeni bağımlılığı ekle

        }

        public async Task<HomeListDto> CreateAsync(HomeListDto home) // Kullanıcı, "Ev Ekle" butonuna basar.
        {

            // USERID İÇİN: Kullanıcı ID'sini al
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

            //USERID İÇİN: UserId'yi ata
            if (int.TryParse(userId, out var parsedUserId))
            {
                home.UserId = parsedUserId;
            }
            else
            {
                throw new Exception("UserId çözümlemesi başarısız oldu veya null.");
            }

            // Created ve Updated tarihlerini burada ata
            home.Created = DateTime.Now;
            home.Updated = DateTime.Now;



            var entity = _mapper.Map<HomeList>(home);
            var addedHome = await _homeRepository.CreateAsync(entity); // homeRepository'nin CreateAsync metodu ile home nesnesi yani evin bilgileri eklenir.
            return _mapper.Map<HomeListDto>(addedHome); // addedHome içinde saklanan dto nesnesinin yeniden entity'ye dönüştürülerek frontende gönderilmesi


        }

        


        public async Task<HomeListDto> GetByIdAsync(int id)   // Kullanıcı belirli bir evin ID'sine tıklayarak evin bilgilerini getirir
        {
            // Repository'den ilişkisel verileri çek
            var home = await _homeRepository.GetByIdAsync(id); //homeRepository'nin GetByIdAsync metodu ile home nesnesi çağırlır ve evin bilgilerini getirilir

            if (home == null)
            {
                throw new Exception("HomeList not found."); // Eğer kayıt bulunamazsa hata fırlat
            }

            // HomeList entity'sini HomeListDto'ya dönüştür
            var homeListDto = _mapper.Map<HomeListDto>(home);

            return homeListDto;

            //return _mapper.Map<HomeListDto>(home);  // home nesnesinin yeniden dto'ya dönüştürülerek frontende gönderilmesi
        }
       
        public async Task<List<HomeListDto>> GetAllAsync()              // Kullanıcı tüm evleri görmek için "Evler" butonuna basar.
        {
            var homeList = await _homeRepository.GetAllAsync(); // homeRepository'nin GetAllAsync metodu ile tüm evler getirilir.
            return _mapper.Map<List<HomeListDto>>(homeList);  // homeList içinde saklanan dto nesnelerinin yeniden entity'ye dönüştürülerek frontende gönderilmesi
        }

        public async Task UpdateAsync(HomeListDto home)   // Kullanıcı, belirli bir evin ID'sine tıklayarak "Güncelle" butonuna basar.
        {
            
            home.Updated = DateTime.Now; // Updated tarihi güncellenir 
            await _homeRepository.UpdateAsync(_mapper.Map<HomeList>(home));
        } // homeRepository'nin UpdateAsync metodu ile home nesnesi yani evin bilgileri güncellenir.
            

        public async Task DeleteAsync(HomeListDto home)  // Kullanıcı, belirli bir evin ID'sine tıklayarak "Sil" butonuna basar.
        {

            await _homeRepository.DeleteAsync(_mapper.Map<HomeList>(home)); // homeRepository'nin DeleteAsync metodu ile home nesnesi yani evin bilgileri silinir.
  
        }
        public async Task Add(HomeListDto home) //Kullanıcıın ImageUrl  yüklemesi için Add metodu gerekiyor
        {
            await _homeRepository.CreateAsync(_mapper.Map<HomeList>(home));
        }


        



    }
}
