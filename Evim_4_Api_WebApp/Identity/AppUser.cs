using Microsoft.AspNetCore.Identity;

namespace Evim_4_Api_WebApp.Identity
{
    public class AppUser : IdentityUser<string>
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        //public string? Address { get; set; } //Intelisense önerdi
        //public string? PhoneNumber { get; set; }   //Intelisense önerdi
    }
}
