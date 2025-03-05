using Evim_4_Api_WebApp.Entities;

namespace Evim_4_MVC_WebApp.Models
{
    public class HomeSaleViewModel
    {
        public int HomeSaleId { get; set; }
        public int CustomerId { get; set; }

        public DateTime Created { get; set; } = DateTime.Now;
        public int TotalQuantity { get; set; }

        public decimal TotalPrice { get; set; }

        public virtual List<HomeSaleDetail> HomeSaleDetails { get; set; }

        public virtual Customer Customer { get; set; }
    }
}
