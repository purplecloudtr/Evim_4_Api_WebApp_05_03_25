using Evim_4_Api_WebApp.Entities;

namespace Evim_4_MVC_WebApp.Models
{
    public class CityViewModel
    {
        public int CityId { get; set; }
        public string CityName { get; set; }

        public int CountryId { get; set; }

        public virtual List<HomeList> Homes { get; set; }

        public virtual List<NHood> NHoods { get; set; }

        public virtual List<Building> Buildings { get; set; }
    }
}
