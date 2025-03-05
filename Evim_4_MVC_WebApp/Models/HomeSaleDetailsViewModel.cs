using Evim_4_Api_WebApp.Entities;

namespace Evim_4_MVC_WebApp.Models
{
    public class HomeSaleDetailsViewModel
    {
        public int HomeSaleDetailId { get; set; }
        public int HomeId { get; set; }
        public int HomeSaleId { get; set; }
        public int Number { get; set; }

        public decimal UnitPrice { get; set; }

        public virtual HomeSale HomeSales { get; set; }

        public virtual HomeList Homes { get; set; }
    }
}
