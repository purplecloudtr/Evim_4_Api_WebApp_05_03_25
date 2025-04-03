using Evim_4_Api_WebApp.Data;
using Evim_4_Api_WebApp.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Evim_4_Api_WebApp.StartExtensions
{
    public static class JwtExtensions
    {
        public static void AddJwtSettings(this IServiceCollection services, IConfiguration configuration)
        {
            var jwtDefaults = configuration.GetSection("JwtDefaults");
            var secretKey = jwtDefaults["SecretKey"];

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(opt =>
            {
                // HTTPS Metadata kontrolünü devre dışı bırak
                opt.RequireHttpsMetadata = false;

                // Token doğrulama parametrelerini yapılandır
                opt.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,                                    
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtDefaults["ValidIssuer"],
                    ValidAudience = jwtDefaults["ValidAudience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                    ClockSkew = TimeSpan.Zero

                };

                // Hataları veya doğrulamayı yönetmek için Events ekle(copilot önerisi, workbook bireysel proje, sheet yaptığım değişikliklar)
                 
                opt.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        // Authentication sırasında hata oluşursa loglayın
                        Console.WriteLine($"Authentication failed: {context.Exception.Message}");
                        return Task.CompletedTask;
                    },
                    OnTokenValidated = context =>
                    {
                        // Token doğrulama başarılıysa loglayabilirsiniz
                        Console.WriteLine("Token has been validated successfully.");
                        return Task.CompletedTask;
                    }
                };


                //USER-ROLE İÇİN GEREKLİ EXTENSIONS
                services.AddIdentity<AppUser, AppRole>(
                opt =>
                {
                    opt.Password.RequiredLength = 3;    //default 6 karakter
                    opt.Password.RequireNonAlphanumeric = false;
                    opt.Password.RequireUppercase = false;
                    opt.Password.RequireLowercase = false;
                    opt.Password.RequireDigit = false;

                    opt.User.RequireUniqueEmail = true;  //aynı email adresinin tekrar kullanılmasına izin vermez.
                    /*opt.User.AllowedUserNameCharacters = "abcdefghijklmnoprstuvyz0123456789";*/ //kullanıcı adı girilirken bunlardan başka birkarakter girilmesine izin vermez.
                    opt.Lockout.MaxFailedAccessAttempts = 3;  //default 5
                    opt.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(1); //default 5
                }).AddEntityFrameworkStores<Evim4DbContext>();

                
                //ACCOUNT-LOGIN/LOGOUT İÇİN GEREKLİ EXTENSIONS
                services.ConfigureApplicationCookie(opt =>
                {
                    opt.LoginPath = new PathString("/Account/Login");
                    opt.LogoutPath = new PathString("/Account/Logout");
                    opt.AccessDeniedPath = new PathString("/Account/AccessDenied");
                    opt.ExpireTimeSpan = TimeSpan.FromMinutes(10);
                    opt.SlidingExpiration = true; //10 dk. dolmadan kullanıcı yeniden login olursa, süre yeniden başlar.

                    opt.Cookie = new CookieBuilder()
                    {
                        Name = "Blog.Identity.Cookie",
                        HttpOnly = true
                    };
                });


            });
    
        }
    }                   
}
