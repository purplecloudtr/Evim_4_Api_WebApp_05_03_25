using Evim_4_Api_WebApp.Entities;
using System.ComponentModel.DataAnnotations;

namespace Evim_4_Api_WebApp.DTOs
{
    public class BuildingDto
    {
       
        public int BuildingId { get; set; }
        public string BuildingName { get; set; }

     
        public int NHoodId { get; set; } //Aşağıda ilişkili tablodaki "public Nhood NHood" gereğince bir binanın bir mahalleye ait olabilmesi için mahalle id'si gereklidir.


        //İlişkili tablolar.
        public NHood NHood { get; set; }  //Bir bina bir mahalleye ait olabilir
        public virtual List<HomeList> Homes { get; set; } //Bir binada birden fazla ev listesi olabilir
    }
}
