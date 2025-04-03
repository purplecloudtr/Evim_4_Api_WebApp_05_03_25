using AutoMapper;
using Evim_4_Api_WebApp.Identity;
using Evim_4_Api_WebApp.IServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Evim_4_Api_WebApp.ViewModels;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Evim_4_Api_WebApp.Services
{
    public class AccountService   : IAccountService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IMapper _mapper;
        private readonly IAuthService _authService; // Yeni bağımlılık
        private readonly IConfiguration _configuration;


        public AccountService(
            UserManager<AppUser> userManager,
            RoleManager<AppRole> roleManager, 
            SignInManager<AppUser> signInManager, 
            IMapper mapper, 
            IAuthService authService,
            IConfiguration configuration)

        {
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
            _mapper = mapper;
            _authService = authService; // Yeni bağımlılık
            _configuration = configuration;
        }

        public async Task<string> CreateUserAsync(RegisterViewModel model)
        {
            string message = string.Empty;
            AppUser user = new AppUser()
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                UserName = model.UserName
            };
            var identityResult = await _userManager.CreateAsync(user, model.Password);

            if (identityResult.Succeeded)
            {
                message = "OK";
            }
            else
            {
                foreach (var error in identityResult.Errors)
                {
                    message = error.Description;
                }
            }
            return message;
        }
        public async Task<UserViewModel> Find(string username)
        {
            var user = await _userManager.FindByNameAsync(username);
            return _mapper.Map<UserViewModel>(user);
        }
        public async Task<string> FindByNameAsync(LoginViewModel model)
        {
            string message = string.Empty;
            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user == null)
            {
                message = "Kullanıcı bulunamadı!";
                return message;
            }
            var signInResult = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, false);

            if (signInResult.Succeeded)
            {
                message = "OK";
            }
            return message;
        }


                                            //USER OBJESİ TANIMI
        //Copilot 1. öneri::::::::::::: 
        //public async Task<User?> FindUserAsync(string username, string password)
        //{
        //    return await _context.Users
        //        .FirstOrDefaultAsync(u => u.Username == username && u.Password == password);
        //}


        //Copilot 2. öneri::::::::::::: 
        public async Task<AppUser?> FindUserAsync(string username, string password)
        {
            // Kullanıcıyı username ile bul
            var user = await _userManager.FindByNameAsync(username);
            if (user == null)
            {
                return null; // Kullanıcı bulunamazsa null döner
            }
        // Şifre doğrulama işlemi
        var signInResult = await _signInManager.CheckPasswordSignInAsync(user, password, false);
            if (!signInResult.Succeeded)
            {
                return null; // Şifre hatalıysa null döner
            }

            return user; // Kullanıcıyı döndür
        }


        //Copilot 3. öneri::::::::::::: 






        // GENERATE TOKEN METODU giriş yapan kullanıcının UserId bilgisiyle bir
        //JWT üretmek için AuthService'i kullanacaktır.




        //1. Copilot GenerateToken metodu - Roller dahil değil

        //public string GenerateToken(string userId)
        //{
        //    return _authService.GenerateToken(userId);
        //}

        //2. Copilot GenerateToken metodu - Roller dahil
        public string GenerateToken(AppUser user)
        {
            // Kullanıcının rollerini al
            var roles = _userManager.GetRolesAsync(user).Result;

            // Token oluşturmak için AuthService kullan
            return _authService.GenerateToken(user, roles.ToList());
        }




        //COPİLOT GET USER ÖNERİLERİ

        //COPILOT ÖNERİ 2 - TOKEN VAR
        public async Task<List<string>> GetUserRolesAsync(AppUser user)
        {
            return (await _userManager.GetRolesAsync(user)).ToList();
        }

        public string GenerateToken(AppUser user, List<string> roles)
        {
            var jwtDefaults = _configuration.GetSection("JwtDefaults");
            var secretKey = jwtDefaults["SecretKey"];

            SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            SigningCredentials signingCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
    {
        new Claim(JwtRegisteredClaimNames.Sub, user.Id), // Kullanıcı ID
        new Claim(JwtRegisteredClaimNames.Email, user.Email), // Kullanıcı e-posta
        new Claim("FirstName", user.FirstName ?? ""), // İsim
        new Claim("LastName", user.LastName ?? "") // Soyisim
    };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            JwtSecurityToken token = new JwtSecurityToken(
                issuer: jwtDefaults["ValidIssuer"],
                audience: jwtDefaults["ValidAudience"],
                claims: claims,
                notBefore: DateTime.Now,
                expires: DateTime.Now.AddMinutes(Convert.ToDouble(jwtDefaults["expires"])),
                signingCredentials: signingCredentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }




        //COPILOT ÖNERİ 1 - TOKEN YOK
        //public async Task<List<string>> GetUserRolesAsync(AppUser user)
        //{
        //    return (await _userManager.GetRolesAsync(user)).ToList();
        //}

        //public async Task SignOutAsync()
        //{
        //    await _signInManager.SignOutAsync();
        //}
        //public async Task<string> CreateRoleAsync(RoleViewModel model)
        //{
        //    string message = string.Empty;
        //    AppRole role = new AppRole()
        //    {
        //        Name = model.Name,
        //        Description = model.Description
        //    };
        //    var identityResult = await _roleManager.CreateAsync(role);

        //    if (identityResult.Succeeded)
        //    {
        //        message = "OK";
        //    }
        //    else
        //    {
        //        foreach (var error in identityResult.Errors)
        //        {
        //            message = error.Description;
        //        }
        //    }
        //    return message;
        //}



        public async Task<List<RoleViewModel>> GetAllRoles()
        {
            var roles = await _roleManager.Roles.ToListAsync();
            return _mapper.Map<List<RoleViewModel>>(roles);
        }
        public async Task<List<UserViewModel>> GetAllUsers()
        {
            var users = await _userManager.Users.ToListAsync();
            return _mapper.Map<List<UserViewModel>>(users);
        }
        public async Task<UsersInOrOutRoleViewModel> GetAllUsersInOrOutRole(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);

            var usersInRole = new List<AppUser>();
            var usersOutRole = new List<AppUser>();

            var users = await _userManager.Users.ToListAsync();

            foreach (var user in users)
            {
                if (await _userManager.IsInRoleAsync(user, role.Name))
                {
                    usersInRole.Add(user); //Rolde bulunan kulanıcılara ekle.
                }
                else
                {
                    usersOutRole.Add(user); //Rolde olmayan kulanıcılara ekle.
                }
            }
            UsersInOrOutRoleViewModel model = new UsersInOrOutRoleViewModel()
            {
                Role = _mapper.Map<RoleViewModel>(role),
                UsersInRole = _mapper.Map<List<UserViewModel>>(usersInRole),
                UsersOutRole = _mapper.Map<List<UserViewModel>>(usersOutRole),
            };
            return model;
        }
        public async Task<string> EditRoleListAsync(EditRoleViewModel model)
        {
            string message = "OK";

            foreach (var userId in model.UsersIdsToAdd ?? new string[] { })
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user != null)
                {
                    var result = await _userManager.AddToRoleAsync(user, model.RoleName);
                    if (!result.Succeeded)
                        message += $"{user.UserName} role eklenemedi.";
                }
            }

            foreach (var userId in model.UsersIdsToDelete ?? new string[] { })
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user != null)
                {
                    var result = await _userManager.RemoveFromRoleAsync(user, model.RoleName);
                    if (!result.Succeeded)
                        message += $"{user.UserName} rolden çıkarılamadı.";
                }
            }
            return message;
        }
        public async Task DeleteRoleAsync(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            await _roleManager.DeleteAsync(role);
        }





                        
        //AŞAĞIDAKİ KODLAR, IAcconutService'te intelisense tarafındna önerilen metotlar nedeniyle implement olarak geldi.
        public Task<string> SignInAsync(LoginViewModel model)
        {
            throw new NotImplementedException();
        }

        public Task<string> SignOutAsync(LoginViewModel model)
        {
            throw new NotImplementedException();
        }

        

        public Task<string> DeleteUserAsync(string id)
        {
            throw new NotImplementedException();
        }

        public Task<string> EditUserAsync(UserViewModel model)
        {
            throw new NotImplementedException();
        }

        public Task<string> EditRoleAsync(RoleViewModel model)
        {
            throw new NotImplementedException();
        }



        public Task<string> AddUserToRoleAsync(string userId, string roleId)
        {
            throw new NotImplementedException();
        }

        public Task<string> RemoveUserFromRoleAsync(string userId, string roleId)
        {
            throw new NotImplementedException();
        }

        public Task<string> CreateRoleAsync(RoleViewModel model)
        {
            throw new NotImplementedException();
        }

        public Task SignOutAsync()
        {
            throw new NotImplementedException();
        }
    }
}
