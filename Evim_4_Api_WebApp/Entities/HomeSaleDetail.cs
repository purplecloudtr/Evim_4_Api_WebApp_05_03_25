using System.ComponentModel.DataAnnotations;

namespace Evim_4_Api_WebApp.Entities
{
    public class HomeSaleDetail
    {
        [Key]
        public int HomeSaleDetailId { get; set; }
        public int HomeId { get; set; }
        public int HomeSaleId { get; set; }
        public int Number {  get; set; }

        public decimal UnitPrice { get; set; }

        //İlişkili tablolar
        public virtual HomeSale HomeSales { get; set; }   //Bir satış detayının bir satışı olabilir

        public virtual HomeList Home {  get; set; }   // Bir satış detayının bir ev listesi olabilir

    }
}
