using Evim_4_Api_WebApp.Entities;

namespace Evim_4_MVC_WebApp.Models
{
    public class SituationViewModel
    {
        public int SituationId { get; set; }
        public string SitName { get; set; }

        public virtual List<Variety> Varieties { get; set; }

        public virtual List<HomeList> Homes { get; set; }
    }
}
