using Evim_4_Api_WebApp.Identity;
using Evim_4_Api_WebApp.ViewModels;


namespace Evim_4_Api_WebApp.IServices
{
    public interface IAccountService
    {
        //Aşağıdaki propertyler BlogDb projesindeki IAccountService sınıfından aynen alındı.
        //Çünkü bu kurguya göre belirli viewmodellerden farklı metotlar hayat geçirilecek. 
        // örneğin aşağıda görüldüğü gibi register'dan create üretilmiş, login'den find üretilmiş, 
        //role'den create üretilmiş. Sonra bunları AccountService'te implement ediyorum.

        Task<string> CreateUserAsync(RegisterViewModel model);
        Task<string> FindByNameAsync(LoginViewModel model);
        Task<UserViewModel> Find(string username);
        Task<string> CreateRoleAsync(RoleViewModel model);
        Task<List<UserViewModel>> GetAllUsers();
        Task<List<RoleViewModel>> GetAllRoles();
        Task<UsersInOrOutRoleViewModel> GetAllUsersInOrOutRole(string id);
        Task<string> EditRoleListAsync(EditRoleViewModel model);
        Task DeleteRoleAsync(string id);


        Task<AppUser?> FindUserAsync(string username, string password);

        Task<List<string>> GetUserRolesAsync(AppUser user); // Roller
        string GenerateToken(AppUser user, List<string> roles); // Token oluşturma
        Task SignOutAsync();

        //AŞAĞIDAKİLERİ INTELISENSE ÖNERDİ
        Task<string> SignInAsync(LoginViewModel model);
        Task<string> SignOutAsync(LoginViewModel model);
        //Task<string> DeleteRoleAsync(string id);
        Task<string> DeleteUserAsync(string id);
        Task<string> EditUserAsync(UserViewModel model);
        Task<string> EditRoleAsync(RoleViewModel model);
        //Task<string> EditUserListAsync(EditUserViewModel model);
        //Task<string> EditRoleListAsync(EditRoleViewModel model);
        Task<string> AddUserToRoleAsync(string userId, string roleId);
        Task<string> RemoveUserFromRoleAsync(string userId, string roleId);
        //Task<string> DeleteUserAsync(string id);
        //Task<string> EditUserAsync(UserViewModel model);
  
    }
}
