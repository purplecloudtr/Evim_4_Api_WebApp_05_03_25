using Evim_4_Api_WebApp.Entities;

namespace Evim_4_MVC_WebApp.Models
{
    public class VarietyViewModel
    {
        public int VarietyId { get; set; }

        public string VarietyName { get; set; }

        public virtual List<HomeList> Homes { get; set; }

        public int SitId { get; set; }
    }
}
