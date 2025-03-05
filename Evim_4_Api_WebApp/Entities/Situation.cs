using System.ComponentModel.DataAnnotations;

namespace Evim_4_Api_WebApp.Entities
{
    public class Situation
    {

        //Situation Tablo sütunları
        [Key]
        public int SituationId { get; set; }
        public string SitName {get; set;}


        //İlişkili tablolar. DBContextteki situationdan varieties silindiği için burada da silindi.
        //public virtual List<Variety> Varieties { get; set; }

        public virtual List<HomeList> Homes { get; set; }  //Bir durumun birden fazla ev listesi olabilir
    }
}
