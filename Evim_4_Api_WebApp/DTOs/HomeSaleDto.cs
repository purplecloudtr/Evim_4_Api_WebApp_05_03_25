using Evim_4_Api_WebApp.Entities;

namespace Evim_4_Api_WebApp.DTOs
{
    public class HomeSaleDto
    {
        public int HomeSaleId { get; set; }
        public int CustomerId { get; set; }

        public DateTime Created { get; set; } = DateTime.Now;
        public int TotalQuantity { get; set; }

        public decimal TotalPrice { get; set; }



        // Navigation Property-İlişkili Tablolar
        public virtual List<HomeSaleDetail> HomeSaleDetails { get; set; } //Bir satışın birden fazla satış detayı olabilir

        public virtual Customer Customer { get; set; }  //Bir satışın bir müşterisi olabilir
    }
}
