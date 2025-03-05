using Evim_4_Api_WebApp.Entities;

namespace Evim_4_MVC_WebApp.Models
{
    public class CustomerViewModel
    {
        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string CustomerEmail { get; set; } = string.Empty;

        public string CustomerPhone { get; set; } = string.Empty;

        public string CustomerPassword { get; set; } = string.Empty;
        public string CustomerAddress { get; set; } = string.Empty;

        public virtual List<HomeSale> HomeSales { get; set; }
    }
}
