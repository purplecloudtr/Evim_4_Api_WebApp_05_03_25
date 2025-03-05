using Evim_4_Api_WebApp.ViewModels;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Evim_4_MVC_WebApp.Areas.Admin.Controllers
{

    [Area("Admin")]
    //[Authorize]
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public HomeController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }


        public async Task<IActionResult> Index()
        {
            var token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJuYmYiOjE3MzYyNDM1NjksImV4cCI6MTczNjI0NDE2OSwiaXNzIjoiaHR0cHM6Ly9sb2NhbGhvc3Q6NzEwNSIsImF1ZCI6Imh0dHBzOi8vbG9jYWxob3N0OjcxMDUifQ.Devy55HZlr8Tyoynxh4uiqSTloSlX8FnK3E86zmZk3U";



            var http = _httpClientFactory.CreateClient();

            http.DefaultRequestHeaders.Authorization = new
            System.Net.Http.Headers.AuthenticationHeaderValue
            (JwtBearerDefaults.AuthenticationScheme, token);


            var response = await http.GetAsync("https://localhost:7105/api/HomeLists");
            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var data = JsonConvert.DeserializeObject<List<HomeListViewModel>>(jsonData);
                return View(data);
            }
            return View();
        }

    }
}
