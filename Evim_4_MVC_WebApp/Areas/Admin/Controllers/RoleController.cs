//using Evim_4_Api_WebApp.IServices;
//using Evim_4_Api_WebApp.ViewModels;
//using Microsoft.AspNetCore.Mvc;
//using Newtonsoft.Json;
//using System.Text;

//namespace Evim_4_MVC_WebApp.Areas.Admin.Controllers
//{
//    [Area("Admin")]
//    //[Authorize]
//    public class RoleController : Controller
//    {
//        private readonly IAccountService _accountService;
//        private readonly IHttpClientFactory _httpClientFactory;

//        public RoleController(IAccountService accountService, IHttpClientFactory httpClientFactory)
//        {
//            _accountService = accountService;
//            _httpClientFactory = httpClientFactory;
//        }

//        public async Task<IActionResult> Index()
//        {
//            var http = _httpClientFactory.CreateClient();
//            var response = await http.GetAsync("https://localhost:7105/api/Account/Index");
//            if (response.IsSuccessStatusCode)
//            {
//                var jsonData = await response.Content.ReadAsStringAsync();
//                var data = JsonConvert.DeserializeObject<List<RoleViewModel>>(jsonData);
//                return View(data);
//            }

//            return View();
//        }


//        public IActionResult Create()
//        {
//            return View();
//        }
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create(RoleViewModel model)
//        {
//            if (ModelState.IsValid)
//            {
//                var http = _httpClientFactory.CreateClient();
//                var jsonData = JsonConvert.SerializeObject(model);
//                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
//                var response = await http.PostAsync("https://localhost:7105/api/Account/Create", content);
//                if (response.IsSuccessStatusCode)
//                {
//                    return RedirectToAction("Index");
//                }
//                else
//                {
//                    ModelState.AddModelError("", "Kayıt işlemi başarısız.");
//                }
//            }
//            return View(model);
//        }

//        public IActionResult Edit()
//        {
//            return View();

//        }
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(RoleViewModel model)
//        {
//            if (ModelState.IsValid)
//            {
//                var http = _httpClientFactory.CreateClient();
//                var jsonData = JsonConvert.SerializeObject(model);
//                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
//                var response = await http.PutAsync("https://localhost:7105/api/Account/Edit", content);
//                if (response.IsSuccessStatusCode)
//                {
//                    return RedirectToAction("Index");
//                }
//                else
//                {
//                    ModelState.AddModelError("", "Güncelleme işlemi başarısız.");
//                }
//            }
//            return View(model);
//        }
//        public IActionResult Delete()
//        {
//            return View();
//        }
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Delete(RoleViewModel model)
//        {
//            var http = _httpClientFactory.CreateClient();
//            var response = await http.DeleteAsync("https://localhost:7105/api/Account/Delete/" + model.Id);
//            if (response.IsSuccessStatusCode)
//            {
//                return RedirectToAction("Index");
//            }
//            else
//            {
//                ModelState.AddModelError("", "Silme işlemi başarısız.");
//            }
//            return View(model);
//        }
//    }
//}
