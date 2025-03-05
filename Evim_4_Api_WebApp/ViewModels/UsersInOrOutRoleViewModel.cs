using Evim_4_Api_WebApp.ViewModels;

namespace Evim_4_Api_WebApp.ViewModels
{
    public class UsersInOrOutRoleViewModel
    {
        public RoleViewModel Role { get; set; }
        public List<UserViewModel> UsersInRole { get; set; }
        public List<UserViewModel> UsersOutRole { get; set; }

    }
}
