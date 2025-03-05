using System.ComponentModel.DataAnnotations;

namespace Evim_4_Api_WebApp.Entities
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string CustomerEmail { get; set; } = string.Empty;

        public string CustomerPhone { get; set; } = string.Empty;

        public string CustomerPassword {  get; set; } = string.Empty;
        public string CustomerAddress { get; set; } = string.Empty;

        // İlişkili tablolar
        public virtual List<HomeSale> HomeSales { get; set; }    // Bir müşterinin birden fazla satışı olabilir


    }
}
