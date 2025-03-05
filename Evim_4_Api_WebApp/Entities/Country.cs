using System.ComponentModel.DataAnnotations;

namespace Evim_4_Api_WebApp.Entities
{
    public class Country
    {

        //Tablo sütunları

        [Key]
        public int CountryId { get; set; }
        public string? CountryName { get; set; }

        //İlişkili tablolar
        /*public virtual List<HomeList> Homes { get; set; }*/  //Bir ülkede birden fazla ev olabilir
                                                               //Pasife aldık çünkü evlerin ülkeye ait olması mantıklı değil.
        public virtual List<City>? Cities { get; set; }   //Bir ülkede birden fazla şehir olabilir
        public virtual List<HomeList> Homes { get; set; } //Bir ülkede birden fazla ev listesi olabilir

        /*public virtual List<Building> Buildings { get; set; }*/   //Bir ülkede birden fazla bina olabilir
                                                                    //Pasife aldık çünkü binaların ülkeye ait olması mantıklı değil.
        /* public virtual List<NHood> NHoods { get; set; }*/   //Bir ülkede birden fazla mahalle olabilir
                                                               //Pasife aldık çünkü mahallelerin ülkeye ait olması mantıklı değil.

        /*public virtual List<Situation> Sits { get; set; } */  //Bir ülkede birden fazla durum olabilir
                                                                //Pasife aldık çünkü durumların ülkeye ait olması mantıklı değil.
        /*public virtual List<Variety> Varieties { get; set; }*/ //Bir ülkede birden fazla çeşit olabilir
                                                                 //Pasife aldık çünkü çeşitlerin ülkeye ait olması mantıklı değil.
    }
}
