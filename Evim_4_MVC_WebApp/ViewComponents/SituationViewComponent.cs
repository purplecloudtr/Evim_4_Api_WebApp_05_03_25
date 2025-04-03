using Evim_4_Api_WebApp.IServices;
using Microsoft.AspNetCore.Mvc;

namespace Evim_4_MVC_WebApp.ViewComponents
{
    public class SituationViewComponent : ViewComponent

    {

        private readonly ISituationService _situationService;

        public SituationViewComponent(ISituationService situationService)

        {
            _situationService = situationService;
        }

        public async Task<IViewComponentResult> InvokeAsync()

        {
            var situations = await _situationService.GetAll();

            return View(situations);


        }


    }
}
