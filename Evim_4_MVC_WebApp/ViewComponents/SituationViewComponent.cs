using AutoMapper;
using Evim_4_Api_WebApp.IServices;
using Evim_4_MVC_WebApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace Evim_4_MVC_WebApp.ViewComponents
{
    public class SituationViewComponent : ViewComponent

    {

        private readonly ISituationService _situationService;
        private readonly IMapper _mapper;

        public SituationViewComponent(ISituationService situationService, IMapper mapper)

        {
            _situationService = situationService;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync()

        {
            var situations = await _situationService.GetAll();

            return View(_mapper.Map<List<SituationViewModel>>(situations));
        }
    }
}
