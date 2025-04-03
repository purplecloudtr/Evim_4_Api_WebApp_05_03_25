using Evim_4_Api_WebApp.Identity;

namespace Evim_4_Api_WebApp.IServices
{
    public interface IAuthService
    {
        string GenerateToken(string UserId);
        string GenerateToken(/*string userId*/ AppUser user, List<string> roles);
        
    }
}
