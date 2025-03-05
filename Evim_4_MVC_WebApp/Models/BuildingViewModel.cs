using Evim_4_Api_WebApp.Entities;

namespace Evim_4_MVC_WebApp.Models
{
    public class BuildingViewModel
    {
        public int BuildingId { get; set; }
        public string BuildingName { get; set; }

        

        public NHood NHood { get; set; }
    }
}
