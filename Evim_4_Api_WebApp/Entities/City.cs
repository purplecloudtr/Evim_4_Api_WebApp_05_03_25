using System.ComponentModel.DataAnnotations;

namespace Evim_4_Api_WebApp.Entities
{
    public class City
    {
        // Sütunlar


        [Key]
        public int CityId { get; set; }
        public string CityName { get; set; }

        public int CountryId { get; set; } //Aşağıda ilişkili tablodaki "public Country Country" gereğince bir şehrin bir ülkeye ait olabilmesi için Id gerekir.


        //public int CountryId { get; set; }


        // İlişkili tablolar
        public virtual Country Country { get; set; }   // Bir şehir bir ülkeye ait olabilir
        public virtual List<HomeList> Homes { get; set; }  // Bir şehirde birden fazla ev listesi olabilir

        public virtual List<NHood> NHoods { get; set; }   // Bir şehirde birden fazla mahalle olabilir

        
    }
}
