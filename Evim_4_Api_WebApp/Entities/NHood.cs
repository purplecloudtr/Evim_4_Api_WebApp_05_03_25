using System.ComponentModel.DataAnnotations;

namespace Evim_4_Api_WebApp.Entities
{
    public class NHood
    {
        [Key]
        public int NHoodId { get; set; }
        public string NHoodName { get; set; }

        public int CityId { get; set; }


        //İlişkili tablolar. DBContextteki situationdan varieties silindiği için burada da silindi.
        //public int CityId { get; set; }
        //public virtual City City { get; set; }
        public virtual List<HomeList> Homes { get; set; }  //Bir mahalleye ait birden fazla ev listesi olabilir

        public virtual List<Building> Buildings { get; set; }  //Bir mahalleye ait birden fazla bina listesi olabilir.

        public virtual City City { get; set; }  //Bir mahalle bir şehre ait olabilir

    }
}
