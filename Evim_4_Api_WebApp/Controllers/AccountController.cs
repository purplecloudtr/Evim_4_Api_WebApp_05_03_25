using Evim_4_Api_WebApp.IServices;
using Evim_4_Api_WebApp.Services;
using Evim_4_Api_WebApp.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Evim_4_Api_WebApp.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : Controller
    {

        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpGet("Index")]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("Register")]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                string msg = await _accountService.CreateUserAsync(model);
                if (msg == "OK")
                {
                    return RedirectToAction("Login");
                }
                else
                {
                    ModelState.AddModelError("", msg);
                }

            }
            return View(model);
        }

        [HttpGet("Login")]
        public IActionResult Login()
        {
            return View();
        }


        //LOGIN METODU 2 ADET ÖNERİ

        
        //ÖNERİ 2 (DAHA KAPSAMLI,Mevcut Login işlemine uygun olarak HomeListViewModel içindeki alanları doldurur
        //  kullanıcı doğrulama ve token oluşturma işlemiyle ilgili ek bilgileri de alır 
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginViewModel model)
        {
            // Kullanıcıyı doğrula ve kullanıcı objesini al
            var user = await _accountService.FindUserAsync(model.UserName, model.Password);

            if (user == null)
            {
                ModelState.AddModelError("", "Kullanıcı bulunamadı!");
                return Unauthorized();
            }

            // Kullanıcı rollerini al
            var roles = await _accountService.GetUserRolesAsync(user);

            // Kullanıcı için bir token oluştur
            var token = _accountService.GenerateToken(user, roles);

            // HomeListViewModel'i doldur
            var homeListViewModel = new HomeListViewModel
            {
                UserId = int.TryParse(user.Id, out var parsedUserId) ? parsedUserId : 0, // ID'yi int'e dönüştür
                UserName = user.UserName,
                UserPhone = user.PhoneNumber,
                UserEmail = user.Email,
                Description = "Kullanıcının giriş bilgileri kullanılarak HomeListViewModel oluşturuldu.",
                Created = DateTime.Now,
                Updated = DateTime.Now,
                // Diğer sabit veya boş bırakılacak alanlar:
                Price = 0, // Eğer ilgili değilse varsayılan değer
                Room = 0,
                Bathroom = 0,
                Address = "Henüz belirlenmedi",
                NHoodName = "Henüz belirlenmedi",
                BuildingName = "Henüz belirlenmedi",
                CityName = "Henüz belirlenmedi",
                CountryName = "Henüz belirlenmedi",
                IsLoan = false,
                IsDiscount = false
            };

            // Sonuç döndür
            return Ok(new
            {
                Token = token,
                UserId = user.Id,
                Username = user.UserName,
                Roles = roles,
                HomeDetails = homeListViewModel // HomeList ViewModel bilgileri
            });
        }


        //ÖNERİ 1 (DAHA BASİT)

        //[HttpPost("Login")]
        //public async Task<IActionResult> Login([FromBody] LoginViewModel model)
        //{
        //    //CoPilot'tan role ve user içeren login kodları

        //    // Kullanıcıyı doğrula ve kullanıcı objesini al
        //    var user = await _accountService.FindUserAsync(model.UserName, model.Password);

        //    if (user == null)
        //    {
        //        ModelState.AddModelError("", "Kullanıcı bulunamadı!");
        //        return View(model);

        //    }


        //    // Kullanıcı rollerini al
        //    var roles = await _accountService.GetUserRolesAsync(user);

        //    // Kullanıcı için bir token oluştur
        //    var token = _accountService.GenerateToken(user, roles);



        //    // Kullanıcı bilgilerini bir ViewModel veya DTO'ya dönüştürmek isterseniz
        //    var homeListViewModel = new HomeListViewModel
        //    {
        //        UserId = int.Parse(user.Id),  // parse ile string olan user.Id'yi, homelist viewmodeldeki gibi int'e çevirdik.
        //        UserName = user.UserName,
        //        UserEmail = user.Email,

        //        // Gerekirse ek bilgiler burada doldurulabilir
        //    };

        //    // Sonuç döndür
        //    return Ok(new
        //    {
        //        Token = token,
        //        UserId = user.Id,
        //        Username = user.UserName,
        //        Roles = roles,
        //        IsFavorite = true,
        //        HomeDetails = homeListViewModel // HomeList ViewModel bilgileri eklendi


        //    });

        //}

        // ÖNERİ HOCA:  Hocanın verdiği Login kodları
        //}string msg = await _accountService.FindByNameAsync(model);
        //if (msg == "Kullanıcı bulunamadı!")
        //{
        //    ModelState.AddModelError("", msg);
        //    return View(model);
        //}
        //            else if (msg == "OK")
        //{
        //    return Redirect(model.ReturnUrl ?? "/HomeList/Index");
        //}
        //else
        //{
        //    ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı!");
        //}
        //return View(model);
        //}






        [HttpPost("Logout")]
        public async Task<IActionResult> Logout()
        {
            await _accountService.SignOutAsync();
            return RedirectToAction("Index", "HomeList");
        }

        [HttpGet("AccessDenied")]
        public IActionResult AccessDenied()  // Login olan bir kullanıcı yetkisi dışında bir sayfaya girmeye kalkarsa görüntülenecek sayfa. 
        {
            return View();
        }
    }
}



//AŞAĞIDAKİ KODLAR BLOG PROJESİNDEN ALINDI, HTTP İÇERMİYOR
//    public IActionResult Index()
//{
//    return View();
//}

//public IActionResult Register()
//{
//    return View();
//}
//[HttpPost]
//public async Task<IActionResult> Register(RegisterViewModel model)
//{
//    string msg = await _accountService.CreateUserAsync(model);
//    if (msg == "OK")
//    {
//        return RedirectToAction("Login");
//    }
//    else
//    {
//        ModelState.AddModelError("", msg);
//    }
//    return View(model);
//}

//public IActionResult Login()
//{
//    return View();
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





//AŞAĞIDAKİ KODLAR INTELISENSE TARAFINDAN ÖNERİLDİ
//    [HttpPost("register")]
//public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
//{
//    var user = _mapper.Map<User>(registerDto);
//    user.UserName = registerDto.Email;
//    var result = await _accountService.Register(user, registerDto.Password);
//    if (!result.Succeeded)
//        return BadRequest(new ApiResponse(400));
//    var userDto = _mapper.Map<UserDto>(user);
//    return new ObjectResult(userDto);
//}

//[HttpPost("login")]
//public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
//{
//    var user = await _accountService.GetUserByEmail(loginDto.Email);
//    if (user == null)
//        return Unauthorized(new ApiResponse(401));
//    var result = await _accountService.Login(user, loginDto.Password);
//    if (!result.Succeeded)
//        return Unauthorized(new ApiResponse(401));
//    var userDto = _mapper.Map<UserDto>(user);
//    return new ObjectResult(userDto);
//}

//[HttpPost("forgot-password")]
//public async Task<ActionResult> ForgotPassword(ForgotPasswordDto forgotPasswordDto)
//{
//    var user = await _accountService.GetUserByEmail(forgotPasswordDto.Email);
//    if (user == null)
//        return BadRequest(new ApiResponse(400));
//    var token = await _accountService.GeneratePasswordResetToken(user);
//    var passwordResetUrl = $"{_configuration["AppUrl"]}/reset-password?token={token}";
//    await _emailService.SendEmailAsync(user.Email, "Password Reset", $"<a href='{passwordResetUrl}'>Reset Password</a>");
//    return Ok();
//}

//[HttpPost("reset-password")]
//public async Task<ActionResult> ResetPassword(ResetPasswordDto resetPasswordDto)
//{
//    var user = await _accountService.GetUserByEmail(resetPasswordDto.Email);
//    if (user == null)
//        return BadRequest(new ApiResponse(400));
//    var result = await _accountService.ResetPassword(user, resetPasswordDto.Token, resetPasswordDto.Password);
//    if (!result.Succeeded)
//        return BadRequest(new ApiResponse(400));
//    return Ok();
//}

//[HttpPost("change-password")]
//public async Task<ActionResult> ChangePassword(ChangePasswordDto changePasswordDto)
//{
//    var user = await _accountService.GetUserByEmail(changePasswordDto.Email);
//    if (user == null)
//        return BadRequest(new ApiResponse(400));
//    var result = await _accountService.ChangePassword(user, changePasswordDto.CurrentPassword, changePasswordDto.NewPassword);
//    if (!result.Succeeded)
//        return BadRequest(new ApiResponse(400));
//    return Ok();
//}

//[HttpPost("update-profile")]
//public async Task<ActionResult> UpdateProfile(UpdateProfileDto updateProfileDto)
//{
//    var user = await _accountService.GetUserByEmail(updateProfileDto.Email);
//    if (user == null)
//        return BadRequest(new ApiResponse(400));
//    var result = await _accountService.UpdateProfile(user, updateProfileDto);
//    if (!result.Succeeded)
//        return BadRequest(new ApiResponse(400));
//    return Ok();
//}

//[HttpPost("update-profile-image")]
//public async Task<ActionResult> UpdateProfileImage(UpdateProfileImageDto updateProfileImageDto)
//{
//    var user = await _accountService.GetUserByEmail(updateProfileImageDto.Email);
//    if (user == null)
//        return BadRequest(new ApiResponse(400));
//    var imageUrl = await _imageUrlRepository.UploadImageAsync(updateProfileImageDto.Image);
//    var result = await _accountService.UpdateProfileImage(user, imageUrl);
//    if (!result.Succeeded)
//        return BadRequest(new ApiResponse(400));
//    return Ok();
//}

//[HttpGet("profile")]
//public async Task<ActionResult<UserDto>> Profile(string email)
//{
//    var user = await _accountService.GetUserByEmail(email);
//    if (user == null)
//        return BadRequest(new ApiResponse(400));
//    var userDto = _mapper.Map<UserDto>(user);
//    return new ObjectResult(userDto);
//}

//[HttpGet("profile-image")]
//public async Task<ActionResult<string>> ProfileImage(string email)
//{
//    var user = await _accountService.GetUserByEmail(email);
//    if (user == null)
//        return BadRequest(new ApiResponse(400));
//    return new ObjectResult(user.ProfileImage);
//}

//[HttpGet("verify-email")]
//public async Task<ActionResult> VerifyEmail(string email, string token)
//{
//    var user = await _accountService.GetUserByEmail(email);
//    if (user == null)
//        return BadRequest(new ApiResponse(400));
//    var result = await _accountService.VerifyEmail(user, token);
//    if (!result.Succeeded)
//        return BadRequest(new ApiResponse(400));
//    return Ok();
//}

//[HttpPost("send-verification-email")]
//public async Task<ActionResult> SendVerificationEmail(string email)
//{
//    var user = await _accountService.GetUserByEmail(email);
//    if (user == null)
//        return BadRequest(new ApiResponse(400));
//    var token = await _accountService.GenerateEmailVerificationToken(user);
//    var verificationUrl = $"{_configuration["AppUrl"]}/verify-email?email={email}&token={token}";
//    await _emailService.SendEmailAsync(user.Email, "Email Verification", $"<a href='{verificationUrl}'>Verify Email</a>");
//    return Ok();
//}

//[HttpPost("send-verification-sms")]
//public async Task<ActionResult> SendVerificationSms(string phoneNumber)
//{
//    var user = await _accountService.GetUserByPhoneNumber(phoneNumber);
//    if (user == null)
//        return BadRequest(new ApiResponse(400));
//    var token = await _accountService.GeneratePhoneVerificationToken(user);
//    await _smsService.SendSmsAsync(user.PhoneNumber, $"Your verification code is: {token}");
//    return Ok();
//}

//[HttpGet("verify-phone")]
//public async Task<ActionResult> VerifyPhone(string phoneNumber, string token)
//{
//    var user = await _accountService.GetUserByPhoneNumber(phoneNumber);
//    if (user == null)
//        return BadRequest(new ApiResponse(400));
//    var result = await _accountService.VerifyPhone(user, token);
//    if (!result.Succeeded)
//        return BadRequest(new ApiResponse(400));
//    return Ok();
//}

//[HttpPost("send-reset-password-sms")]
//public async Task<ActionResult> SendResetPasswordSms(string phoneNumber)
//{
//    var user = await _accountService.GetUserByPhoneNumber(phoneNumber);
//    if (user == null)
//        return BadRequest(new ApiResponse(400));
//    var token = await _accountService.GeneratePhonePasswordResetToken(user);
//    await _smsService.SendSmsAsync(user.PhoneNumber, $"Your password reset code is: {token}");
//    return Ok();
//}

//[HttpPost("reset-password-sms")]
//public async Task<ActionResult> ResetPasswordSms(ResetPasswordSmsDto resetPasswordSmsDto)
//{
//    var user = await _accountService.GetUserByPhoneNumber(resetPasswordSmsDto.PhoneNumber);
//    if (user == null)
//        return BadRequest(new ApiResponse(400));
//    var result = await _accountService.ResetPassword(user, resetPasswordSmsDto.Token, resetPasswordSmsDto.Password);
//    if (!result.Succeeded)
//        return BadRequest(new ApiResponse(400));
//    return Ok();
//}

//[HttpPost("change-password-sms")]
//public async Task<ActionResult> ChangePasswordSms(ChangePasswordSmsDto changePasswordSmsDto)
//{
//    var user = await _accountService.GetUserByPhoneNumber(changePasswordSmsDto.PhoneNumber);
//    if (user == null)
//        return BadRequest(new ApiResponse(400));
//    var result = await _accountService.ChangePassword(user, changePasswordSmsDto.CurrentPassword, changePasswordSmsDto.NewPassword);
//    if (!result.Succeeded)
//        return BadRequest(new ApiResponse(400));
//    return Ok();
//}

//[HttpPost("update-profile-sms")]
//public async Task<ActionResult> UpdateProfileSms(UpdateProfileSmsDto updateProfileSmsDto)
//{
//    var user = await _accountService.GetUserByPhoneNumber(updateProfileSmsDto.PhoneNumber);
//    if (user == null)
//        return BadRequest(new ApiResponse(400));
//    var result = await _accountService.UpdateProfile(user, updateProfileSmsDto);
//    if (!result.Succeeded)
//        return BadRequest(new ApiResponse(400));
//    return Ok();
//}

//[HttpPost("update-profile-image-sms")]
//public async Task<ActionResult> UpdateProfileImageSms(UpdateProfileImageSmsDto updateProfileImageSmsDto)
//{
//    var user = await _accountService.GetUserByPhoneNumber(updateProfileImageSmsDto.PhoneNumber);
//    if (user == null)
//        return BadRequest(new ApiResponse(400));
//    var imageUrl = await _imageUrlRepository.UploadImageAsync(updateProfileImageSmsDto.Image);
//    var result = await _accountService.UpdateProfileImage(user, imageUrl);
//    if (!result.Succeeded)
//        return BadRequest(new ApiResponse(400));
//    return Ok();
//}

//[HttpGet("profile-sms")]
//public async Task<ActionResult<UserDto>> ProfileSms(string phoneNumber)
//{
//    var user = await _accountService.GetUserByPhoneNumber(phoneNumber);
//    if (user == null)
//        return BadRequest(new ApiResponse(400));
//    var userDto = _mapper.Map<UserDto>(user);
//    return new ObjectResult(userDto);
//}




//AŞAĞIDAKİ KODLARIN TATMINI INTELISENSE ÖNERDİĞİ GİBİ YAPILMIŞTIR. KODLARIN ÇALIŞIRLIĞI TEST EDİLMEMİŞTİR.
//        private readonly IUserService _userService;
//private readonly IMapper _mapper;
//private readonly IConfiguration _configuration;
//private readonly IEmailService _emailService;
//private readonly ITokenService _tokenService;
//private readonly IImageUrlRepository _imageUrlRepository;
//private readonly IVarietyService _varietyService;
//private readonly ISituationService _situationService;
//private readonly INHoodService _nHoodService;
//public AccountController(IUserService userService, IMapper mapper, IConfiguration configuration, IEmailService emailService, ITokenService tokenService, IImageUrlRepository imageUrlRepository, IVarietyService varietyService, ISituationService situationService, INHoodService nHoodService)
//{
//    _userService = userService;
//    _mapper = mapper;
//    _configuration = configuration;
//    _emailService = emailService;
//    _tokenService = tokenService;
//    _imageUrlRepository = imageUrlRepository;
//    _varietyService = varietyService;
//    _situationService = situationService;
//    _nHoodService = nHoodService;
//}
//[HttpPost("register")]
//public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
//{
//    var user = _mapper.Map<User>(registerDto);
//    user.UserName = registerDto.Email;
//    var result = await _userService.Register(user, registerDto.Password);
//    if (!result.Succeeded)
//        return BadRequest(new ApiResponse(400));
//    var userDto = _mapper.Map<UserDto>(user);
//    return new ObjectResult(userDto);
//}
//[HttpPost("login")]
//public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
//{
//    var user = await _userService.GetUserByEmail(loginDto.Email);
//    if (user == null)
//        return Unauthorized(new ApiResponse(401));
//    var result = await _userService.Login(user, loginDto.Password);
//    if (!result.Succeeded)
//        return Unauthorized(new ApiResponse(401));
//    var userDto = _mapper.Map<UserDto>(user);
//    return new ObjectResult(userDto);
//}
//[HttpPost("forgot-password")]
//public async Task<ActionResult> ForgotPassword(ForgotPasswordDto forgotPasswordDto)
//{
//    var user = await _userService.GetUserByEmail(forgotPasswordDto.Email);
//    if (user == null)
//        return BadRequest(new ApiResponse(400));
//    var token = await _userService.GeneratePasswordResetToken(user);
//    var passwordResetUrl = $"{_configuration["AppUrl"]}/reset-password?token={

//}


