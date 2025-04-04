using AutoMapper;
using Evim_4_Api_WebApp.DTOs;
using Evim_4_Api_WebApp.Entities;
using Evim_4_MVC_WebApp.Models;

namespace Evim_4_MVC_WebApp.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<HomeList, HomeListViewModel>().ReverseMap();
            CreateMap<ImageUrl, ImageUrlViewModel>().ReverseMap();
            CreateMap<HomeSaleDetail, HomeSaleDetailsViewModel>().ReverseMap();
            CreateMap<HomeSale, HomeSaleViewModel>().ReverseMap();
            CreateMap<Building, BuildingViewModel>().ReverseMap();
            CreateMap<City, CityViewModel>().ReverseMap();
            CreateMap<Country, CountryViewModel>().ReverseMap();
            CreateMap<NHood, NHoodViewModel>().ReverseMap();
            CreateMap<Situation, SituationViewModel>().ReverseMap();
            CreateMap<Variety, VarietyViewModel>().ReverseMap();
            CreateMap<Customer, CustomerViewModel>().ReverseMap();

            CreateMap<HomeListViewModel, HomeListDto>().ReverseMap();
            CreateMap<SituationViewModel, SituationDto>().ReverseMap();
            CreateMap<Situation, SituationDto>().ReverseMap();
            CreateMap<HomeListDto, HomeList>().ReverseMap();


        }
    }
}
