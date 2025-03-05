using Evim_4_Api_WebApp.Entities;

namespace Evim_4_MVC_WebApp.Models
{
    public class CountryViewModel
    {
        public int CountryId { get; set; }
        public string? CountryName { get; set; }

        public virtual List<City>? Cities { get; set; }
    }
}
