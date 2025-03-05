using Microsoft.AspNetCore.Identity;

namespace Evim_4_Api_WebApp.Identity
{
    public class AppRole : IdentityRole<string>
    {
        public string? Description { get; set; }
    }
}
