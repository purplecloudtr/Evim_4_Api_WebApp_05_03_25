using Evim_4_Api_WebApp.Entities;
using System.ComponentModel.DataAnnotations;

namespace Evim_4_Api_WebApp.DTOs
{
    public class VarietyDto
    {
        public int VarietyId { get; set; }

        public string VarietyName { get; set; }


        //İlişkili tablolar. DBContextteki Variety'den silindiği için burada da silindi.
        public virtual List<HomeList> Homes { get; set; }  //Bir çeşidin birden fazla ev listesi olabilir
    }
}
