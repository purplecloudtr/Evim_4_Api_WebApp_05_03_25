using AutoMapper;
using Evim_4_Api_WebApp.DTOs;
using Evim_4_Api_WebApp.Entities;
using Evim_4_Api_WebApp.Identity;
using Evim_4_Api_WebApp.ViewModels;


namespace Evim_4_Api_WebApp.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<AppUser, UserViewModel>().ReverseMap();
            CreateMap<AppRole, RoleViewModel>().ReverseMap();
            CreateMap<HomeList, HomeListViewModel>().ReverseMap();
            CreateMap<HomeListViewModel, HomeListDto>().ReverseMap();
            CreateMap<SituationViewModel, SituationDto>().ReverseMap();
            CreateMap<LoginViewModel, AppUser>().ReverseMap();
            CreateMap<RegisterViewModel, AppUser>().ReverseMap();
            CreateMap<RegisterViewModel, AppRole>().ReverseMap();
            CreateMap<RegisterViewModel, UserViewModel>().ReverseMap();
            CreateMap<RegisterViewModel, RoleViewModel>().ReverseMap();


            CreateMap<Building, BuildingDto>().ReverseMap();

            CreateMap<City, CityDto>().ReverseMap();

            CreateMap<Country, CountryDto>().ReverseMap();

            CreateMap<HomeList, HomeListDto>().ReverseMap();

            CreateMap<HomeSale, HomeSaleDto>().ReverseMap();

            CreateMap<HomeSaleDetail, HomeSaleDetailDto>().ReverseMap();

            CreateMap<NHood, NHoodDto>().ReverseMap();

            CreateMap<Situation, SituationDto>().ReverseMap();

            CreateMap<Variety, VarietyDto>().ReverseMap();

            // Önerilen yeni eşlemeler
            CreateMap<HomeListViewModel, HomeListDto>()
                .ForMember(dest => dest.VarietyId, opt => opt.MapFrom(src => src.VarietyId))
                .ForMember(dest => dest.BuildingId, opt => opt.MapFrom(src => src.BuildingId))
                .ForMember(dest => dest.SituationId, opt => opt.MapFrom(src => src.SituationId))
                .ReverseMap();

            CreateMap<HomeListDto, HomeList>()
                .ForMember(dest => dest.VarietyId, opt => opt.MapFrom(src => src.VarietyId))
                .ForMember(dest => dest.BuildingId, opt => opt.MapFrom(src => src.BuildingId))
                .ForMember(dest => dest.SituationId, opt => opt.MapFrom(src => src.SituationId))
                .ReverseMap();



        }

    }
}
