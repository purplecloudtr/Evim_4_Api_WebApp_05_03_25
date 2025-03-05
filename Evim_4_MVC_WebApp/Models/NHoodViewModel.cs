using Evim_4_Api_WebApp.Entities;

namespace Evim_4_MVC_WebApp.Models
{
    public class NHoodViewModel
    {
        public int NHoodId { get; set; }
        public string NHoodName { get; set; }

        public int CityId { get; set; }

        public virtual List<Building> Buildings { get; set; }

        public virtual City City { get; set; }
    }
}
