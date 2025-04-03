using Evim_4_Api_WebApp.Identity;
using Evim_4_Api_WebApp.IServices;
using Microsoft.Exchange.WebServices.Data;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection.Metadata;
using System.Security.Claims;
using System.Text;

namespace Evim_4_Api_WebApp.Services
{
    //AŞAĞIDAKİ JWT PROJESİNDEN ALDIĞIM KOD.
    public class AuthService : IAuthService
    {

        private readonly IConfiguration _configuration;

        public AuthService(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        public string GenerateToken(string userId)
        {
            // Bu metodu çağırırken `AppUser` parametresi sağlanmadığından, boş bir kullanıcı oluşturalım
            var user = new AppUser { Id = userId };
            return GenerateToken(user, new List<string>()); // Boş rollerle çağrılır
        }

        public string GenerateToken(/*string UserId*/ AppUser user, List<string> roles)
        {
            var jwtDefaults = _configuration.GetSection("JwtDefaults");
            var secretKey = jwtDefaults["SecretKey"];

            SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

            SigningCredentials signingCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);


            // Kullanıcı bilgilerini içeren claim'ler
            var claims = new List<Claim>
    {
        new Claim(JwtRegisteredClaimNames.Sub, user.Id), // UserId'yi ekliyoruz
        /*new Claim(ClaimTypes.Role, "Admin")*/        //Rol bilgisi (isteğe bağlı)
        new Claim(JwtRegisteredClaimNames.Email, user.Email), // Kullanıcı e-posta
        new Claim("FirstName", user.FirstName ?? ""), // İsim
        new Claim("LastName", user.LastName ?? "") // Soyisim
    };
         

            // Kullanıcının rollerini claim'lere ekle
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


            return new JwtSecurityTokenHandler().WriteToken(token); //1-copilot önerdi(bireysel proje workbook yaptığım değişklikler sheet), açıklama yaptım.
        


        }


    }
}
