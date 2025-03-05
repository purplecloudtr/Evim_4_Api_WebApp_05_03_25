using Evim_4_Api_WebApp.Entities;

namespace Evim_4_Api_WebApp.DTOs
{
    public class CountryDto
    {
        public int CountryId { get; set; }
        public string? CountryName { get; set; }

        //İlişkili tablolar
        /*public virtual List<HomeList> Homes { get; set; }*/  //Bir ülkede birden fazla ev olabilir
                                                               //Pasife aldık çünkü evlerin ülkeye ait olması mantıklı değil.
        public virtual List<City>? Cities { get; set; }   //Bir ülkede birden fazla şehir olabilir
        public virtual List<HomeList> Homes { get; set; } //Bir ülkede birden fazla ev listesi olabilir
    }
}
