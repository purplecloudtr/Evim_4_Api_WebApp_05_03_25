using Evim_4_Api_WebApp.Entities;
using System.ComponentModel.DataAnnotations;

namespace Evim_4_Api_WebApp.DTOs
{
    public class SituationDto
    {
        public int SituationId { get; set; }
        public string SitName { get; set; }


        //İlişkili tablolar. 
        

        public virtual List<HomeList> Homes { get; set; }  //Bir durumun birden fazla ev listesi olabilir
    }
}
