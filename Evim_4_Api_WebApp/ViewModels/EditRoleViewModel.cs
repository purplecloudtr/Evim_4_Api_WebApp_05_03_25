namespace Evim_4_Api_WebApp.ViewModels
{
    public class EditRoleViewModel
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string[] UsersIdsToAdd { get; set; }
        public string[] UsersIdsToDelete { get; set; }
    }
}
