using Evim_4_Api_WebApp.Entities;
using System.ComponentModel.DataAnnotations;

namespace Evim_4_Api_WebApp.DTOs
{
    public class HomeListDto
    {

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

        public string? NHoodName { get; set; }
        public string? BuildingName { get; set; }

   
        // Kullanıcıya gösterilmek için sadece get-only yapılabilir
        public DateTime Created { get; set; }
        public DateTime Updated { get; set; }

        public string? CityName { get; set; }
        public string? SituationName { get; set; }

        public string? VarietyName { get; set; }

        public string? CountryName { get; set; }

         public int CountryId { get; set; }  //Aşağıdaki ilişkili tablodaki "public Country Country" gereğince bir evin bir ülkeye ait olabilmesi için CountryId gerekir.

        // İlişkisel alanlar
        
        [Required(ErrorMessage = "VarietyId alanı zorunludur.")]
        public int VarietyId { get; set; }  // Eklendi
       
        [Required(ErrorMessage = "BuildingId alanı zorunludur.")]
        public int BuildingId { get; set; } // Eklendi

        [Required(ErrorMessage = "SituationId alanı zorunludur.")]
        public int SituationId { get; set; } // Eklendi



        //İlişkiler
        public virtual List<HomeSaleDetail> HomeSaleDetails { get; set; }   //Bir evin birden fazla satış detayı olabilir.
        public virtual List<ImageUrl> ImageUrls { get; set; }  //Bir evin birden fazla resmi olabilir.

      

        public virtual Country? Country { get; set; }  //Bir evin bir ülkesi olabilir.
    }
}
