using Evim_4_Api_WebApp.IServices;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Evim_4_Api_WebApp.Services
{
    //AŞAĞIDAKİ JWT PROJESİNDEN ALDIĞIM KOD.
    public class AuthService     : IAuthService
    {

        private readonly IConfiguration _configuration;

        public AuthService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateToken()
        {
            var jwtDefaults = _configuration.GetSection("JwtDefaults");
            var secretKey = jwtDefaults["SecretKey"];

            SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

            SigningCredentials signingCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            List<Claim> claims = new List<Claim>(); // Aşağıda Admin kısmını pasif yapınca soldaki ";" ile kapatma istedi.
                                                    // Bu kısımı isteğe bağlı olarak kullanabilirsiniz.
            //{
            //    new Claim(ClaimTypes.Role, "Admin")
            //};

            JwtSecurityToken token = new JwtSecurityToken(issuer: jwtDefaults["ValidIssuer"], 
                audience: jwtDefaults["ValidAudience"], claims: claims, notBefore: DateTime.Now, 
                expires: DateTime.Now.AddMinutes(Convert.ToDouble(jwtDefaults["expires"])), 
                signingCredentials: signingCredentials);

            JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
            return handler.WriteToken(token);


            //AŞAĞIDA INTELISENSE TARAFINDNA ÖNERİLEN KOD VAR.
            //var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"]));
            //var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);
            //var tokenOptions = new JwtSecurityToken(
            //    issuer: _configuration["Jwt:Issuer"],
            //    audience: _configuration["Jwt:Audience"],
            //    claims: new List<Claim>(),
            //    expires: DateTime.Now.AddMinutes(Convert.ToDouble(_configuration["Jwt:Expires"])),
            //    signingCredentials: signinCredentials
            //);
            //var tokenString = new JwtSecurityTokenHandler().WriteToken(tokenOptions);
            //return tokenString;
        }
    }
}
