using Evim_4_Api_WebApp.Entities;
using Newtonsoft.Json;

namespace Evim_4_MVC_WebApp.Models
{
    public class HomeListViewModel
    {

        public HomeListViewModel()
        {
            HomeSaleDetails = new List<HomeSaleDetail>();
            ImageUrls = new List<ImageUrl>();
        }

        public int HomeId { get; set; }


        public int UserId { get; set; }

        public string? Description { get; set; }

        public double Price { get; set; }
        public int Room { get; set; }

        public int Bathroom { get; set; }

        public string? Address { get; set; }


        public string? UserName { get; set; }

        public string? ImageUrl { get; set; }

        public string? UserPhone { get; set; }
        public string? UserEmail { get; set; }
        public bool IsLoan { get; set; }

        public bool IsDiscount { get; set; }

       

        public DateTime Created { get; set; } = DateTime.Now;

        public DateTime Updated { get; set; } = DateTime.Now;

       
        public string? SituationName { get; set; }

        public string? VarietyName { get; set; }

        public string? CityName { get; set; }

        public string? CountryName { get; set; }
        public string? NHoodName { get; set; } // Ensure this property matches the API's expected JSON key

        public string? BuildingName { get; set; } // This can remain unchanged if not conflicting

        public int CountryId { get; set; }

        public int VarietyId { get; set; }  //Aşağıdaki ilişkili tablodaki "public Variety Variety" gereğince bir evin bir çeşide ait olabilmesi için VarietyId gerekir.

        public int BuildingId { get; set; }  //Aşağıdaki ilişkili tablodaki "public Building Building" gereğince bir evin bir şehre ait olabilmesi için CityId gerekir.

        public int SituationId { get; set; }  //Aşağıdaki ilişkili tablodaki "public Situation Situation" gereğince bir evin bir ülkeye ait olabilmesi için CountryId gerekir.

        public bool IsFavorite { get; set; } // Yeni alan

        //İlişkiler
        public virtual List<HomeSaleDetail> HomeSaleDetails { get; set; }   //Bir evin birden fazla satış detayı olabilir.
        public virtual List<ImageUrl> ImageUrls { get; set; }  //Bir evin birden fazla resmi olabilir.

       


    }
}
