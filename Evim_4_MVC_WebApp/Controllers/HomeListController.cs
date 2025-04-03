using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Evim_4_MVC_WebApp.Models;
using Microsoft.Identity.Client;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Evim_4_Api_WebApp.IServices;
using Evim_4_Api_WebApp.Entities;
using Microsoft.EntityFrameworkCore;
using Evim_4_Api_WebApp.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace Evim_4_MVC_WebApp.Controllers
{
    public class HomeListController : Controller
    {

        private readonly IHttpClientFactory _httpClientFactory;
        //private readonly IAccountService _accountService;
        private readonly IHomeListService _homeListService;
        private readonly Evim4DbContext _context;

        public HomeListController(IHttpClientFactory httpClientFactory, IHomeListService homeListService, Evim4DbContext context /*, IAccountService accountService*/)
        {
            _httpClientFactory = httpClientFactory;
            //_accountService = accountService;
            _homeListService = homeListService;
            _context = context;
        }


        public async Task<IActionResult> Index()
        {

            var http = _httpClientFactory.CreateClient();

            var response = await http.GetAsync("https://localhost:7105/api/HomeLists");
            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var data = JsonConvert.DeserializeObject<IEnumerable<HomeListViewModel>>(jsonData);
                return View(data);
            }
            return View();
        }




        public IActionResult Create()
        {
            var varieties = _context.Varieties.ToList();
            var buildings = _context.Buildings.ToList();
            var situations = _context.Situations.ToList();

            ViewBag.Varieties = new SelectList(varieties, "VarietyId", "VarietyName");
            ViewBag.Buildings = new SelectList(buildings, "BuildingId", "BuildingName");
            ViewBag.Situations = new SelectList(situations, "SituationId", "SitName");
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(HomeListViewModel model)
        {

            //try
            //{ 
            // ModelState geçerli değilse, ViewBag'i tekrar doldurun
            
            //}
            //catch (System.Exception)
            //{   // Hata mesajını loglayın
            //    Console.WriteLine($"Error: ex.Message");

            //    // Hata durumunda kullanıcıya bilgi verin (opsiyonel)
            //    ModelState.AddModelError(string.Empty, "An error occurred while loading the form. Please try again later.");
            //}

            //return View(model);
           
            if (!ModelState.IsValid)
            {
                // ViewBag değişkenlerini tekrar dolduruyoruz
                var varieties = _context.Varieties.ToList();
                var buildings = _context.Buildings.ToList();
                var situations = _context.Situations.ToList();

                ViewBag.Varieties = new SelectList(varieties, "VarietyId", "VarietyName");
                ViewBag.Buildings = new SelectList(buildings, "BuildingId", "BuildingName");
                ViewBag.Situations = new SelectList(situations, "SituationId", "SitName");

                return View(model);
            }

            // Token'dan UserId'yi çözümleme
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userId, out var parsedUserId))
            {
                model.UserId = parsedUserId;
            }
            else
            {
                throw new Exception("UserId çözümlemesi başarısız oldu.");
            }



            var token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy5taWNyb3NvZnQuY29tL3dzLzIwMDgvMDYvaWRlbnRpdHkvY2xhaW1zL3JvbGUiOiJBZG1pbiIsIm5iZiI6MTcyNDQ5MjExNiwiZXhwIjoxNzI0NDkyNzE2LCJpc3MiOiJodHRwczovL2xvY2FsaG9zdCIsImF1ZCI6Imh0dHBzOi8vbG9jYWxob3N0In0.kIV_6FijOiQzxM5xPiN95RnBSz1dCEKmt8Ru61oBFM0";
            var http = _httpClientFactory.CreateClient();
            http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue(JwtBearerDefaults.AuthenticationScheme, token);
            var jsonData = JsonConvert.SerializeObject(model);
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var result = await http.PostAsync("https://localhost:7105/api/HomeLists/create", content);
            if (result.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            //ModelState.AddModelError(string.Empty, "Failed to create the data. Please try again.");
            // API'den dönen hata mesajını oku ve kullanıcıya göster
            var errorResponse = await result.Content.ReadAsStringAsync();
            ModelState.AddModelError(string.Empty, $"API Error: {errorResponse}");

            // ViewBag değişkenlerini tekrar dolduruyoruz
            var varieties2 = _context.Varieties.ToList();
            var buildings2 = _context.Buildings.ToList();
            var situations2 = _context.Situations.ToList();

            ViewBag.Varieties = new SelectList(varieties2, "VarietyId", "VarietyName");
            ViewBag.Buildings = new SelectList(buildings2, "BuildingId", "BuildingName");
            ViewBag.Situations = new SelectList(situations2, "SituationId", "SitName");

            return View(model);
        }

        




        public IActionResult Edit(int id)
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Edit(HomeListViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var http = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(model);
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var response = await http.PutAsync("https://localhost:7105/api/HomeLists/", content);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
                
            }
            ModelState.AddModelError(string.Empty, "Failed to update the data. Please try again.");
            return View(model);
        }


        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var http = _httpClientFactory.CreateClient();
            var response = await http.DeleteAsync("https://localhost:7105/api/HomeLists/{id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            ModelState.AddModelError(string.Empty, "Failed to delete the employee. Please try again.");
            return View();
        }

        public async Task<IActionResult> Details(int id)
        {
            var http = _httpClientFactory.CreateClient();
            var response = await http.GetAsync("https://localhost:7105/api/HomeLists/{id}");
            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var data = JsonConvert.DeserializeObject<HomeListViewModel>(jsonData);
                return View(data);
            }
            return RedirectToAction("Index");
        }







        public async Task<IActionResult> CreateVariety()
        {
            var http = _httpClientFactory.CreateClient();
            var response = await http.GetAsync("https://localhost:7105/api/Varieties");
            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var varieties = JsonConvert.DeserializeObject<List<Variety>>(jsonData);
                ViewBag.Varieties = varieties;
            }
            return View();
        }

        

    }
}

