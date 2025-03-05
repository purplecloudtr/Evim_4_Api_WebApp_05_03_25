//using Evim_4_Api_WebApp.IServices;
//using Evim_4_Api_WebApp.ViewModels;
//using Microsoft.AspNetCore.Mvc;
//using Newtonsoft.Json;
//using System.Net.Http;
//using System.Text;


//namespace Evim_4_MVC_WebApp.Controllers
//{
//    public class AccountController : Controller
//    {

//        private readonly IAccountService _accountService;
//        private readonly IHttpClientFactory _httpClientFactory;

//        public AccountController(IAccountService accountService, IHttpClientFactory httpClientFactory )
//        {
//            _accountService = accountService;

//            _httpClientFactory = httpClientFactory;
//        }


//        

//        public IActionResult Register() 
//        { 
//            return View(); 
//        }
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Register(RegisterViewModel model)
//        {
//            if (ModelState.IsValid)
//            {
//                var http = _httpClientFactory.CreateClient();
//                var jsonData = JsonConvert.SerializeObject(model);
//                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
//                var response = await http.PostAsync("https://localhost:7105/api/Account/Register", content);

//                if (response.IsSuccessStatusCode)
//                {
//                    return RedirectToAction("Login");
//                }
//                else
//                {
//                    ModelState.AddModelError("", "Kayıt işlemi başarısız.");
//                }
//            }
//            return View(model);
//        }

//        public IActionResult Login() 
//        { 
//            return View(); 
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Login(LoginViewModel model)
//        {
//            if (ModelState.IsValid)
//            {
//                var http = _httpClientFactory.CreateClient();
//                var jsonData = JsonConvert.SerializeObject(model);
//                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
//                var response = await http.PostAsync("https://localhost:7105/api/Account/login", content);

//                if (response.IsSuccessStatusCode)
//                {
//                    var responseContent = await response.Content.ReadAsStringAsync();
//                    var token = JsonConvert.DeserializeObject<string>(responseContent);
//                    HttpContext.Session.SetString("AuthToken", token);
//                    return RedirectToAction("Index", "Home");
//                }
//                else
//                {
//                    ModelState.AddModelError("", "Giriş işlemi başarısız.");
//                }
//            }
//            return View(model);
//        }

        


//        //AŞAĞIDAKİ LOGOUT METODUNU COPILOT ÖNERDİ.
//        public async Task<IActionResult> Logout()
//        {
//            var http = _httpClientFactory.CreateClient();
//            var token = HttpContext.Session.GetString("AuthToken");
//            var content = new StringContent("", Encoding.UTF8, "application/json");
//            var request = new HttpRequestMessage
//            {
//                Method = HttpMethod.Post,
//                RequestUri = new Uri("https://api.example.com/logout"),
//                Content = content,
//            };

//            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

//            var response = await http.SendAsync(request);

//            if (response.IsSuccessStatusCode)
//            {
//                HttpContext.Session.Remove("AuthToken");
//                return RedirectToAction("Index", "HomeList");
//            }

//            ModelState.AddModelError("", "Oturum kapatma işlemi başarısız.");
//            return RedirectToAction("Index", "HomeList");
//        }


//        public IActionResult AccessDenied()
//        {
//            return View();
//        }


           //public IActionResult Index()
//        //{
//        //    return View();
//        //}



        //AŞAĞIDAKİ LOGOUT METODU DAHA BASİT... INTELISENSE ÖNERDİ.

        //public async Task<IActionResult> Logout()
        //{
        //    var http = _httpClientFactory.CreateClient();
        //    var response = await http.PostAsync("https://localhost:7105/api/Account/logout", null);
        //    if (response.IsSuccessStatusCode)
        //    {
        //        HttpContext.Session.Remove("AuthToken");
        //        return RedirectToAction("Index", "Home");
        //    }
        //    return RedirectToAction("Index", "Home");
        //}






        //AŞAĞIDAKİ METODLAR API İÇERMEYEN METODLAR, SADECE HTTP'LER EKLENMİŞTİ
        //public IActionResult Login(string? ReturnUrl)
        //{
        //    LoginViewModel model = new LoginViewModel()
        //    {
        //        ReturnUrl = ReturnUrl
        //    };
        //    return View(model);

        //}

        //[HttpPost]
        //public async Task<IActionResult> Login(LoginViewModel model)
        //{
        //    string msg = await _accountService.FindByNameAsync(model);
        //    if (msg == "Kullanıcı bulunamadı!")
        //    {
        //        ModelState.AddModelError("", msg);
        //        return View(model);
        //    }
        //    else if (msg == "OK")
        //    {
        //        return Redirect(model.ReturnUrl ?? "/Home/Index");
        //    }
        //    else
        //    {
        //        ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı!");
        //        return View(model);
        //    }
        //}

        //public IActionResult Register()
        //{
        //    return View();
        //}

        //[HttpPost]
        //public async Task<IActionResult> Register(RegisterViewModel model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        string msg = await _accountService.CreateUserAsync(model);
        //        if (msg == "OK")
        //        {
        //            return RedirectToAction("Login");
        //        }
        //        else
        //        {
        //            ModelState.AddModelError("", msg);
        //        }

        //    }
        //    return View(model);
        //}

        //public async Task<IActionResult> Logout()
        //{
        //    await _accountService.SignOutAsync();
        //    return RedirectToAction("Index", "Home");
        //}

        //public IActionResult AccessDenied()  //Login olan bir kullanıcı yetkisi dışında bir sayfaya girmeye kalkarsa görüntülenecek sayfa. 
        //{
        //    return View();
        //}


    //}
//}
