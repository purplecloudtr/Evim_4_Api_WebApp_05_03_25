using Evim_4_Api_WebApp.Entities;
using System.ComponentModel.DataAnnotations;

namespace Evim_4_Api_WebApp.ViewModels
{
    public class HomeListViewModel
    {
        public int HomeId { get; set; }  //primary key

        public int UserId { get; set; }             // foreign key. This is the user who posted the home for sale

        public int NHoodId { get; set; }       // foreign key. This is the neighborhood where the home is located
        [Required]
        public int BuildingId { get; set; }     // foreign key
        public int CityId { get; set; }          // foreign key

        [Required]
        public int SituationId { get; set; }    // foreign key

        [Required]
        public int VarietyId { get; set; }      // foreign key

        public int CountryId { get; set; }      // foreign key

        [Required]
        public string? Description { get; set; }       // foreign key 

        [Required]
        public double Price { get; set; }     // foreign key
        [Required]
        public int Room { get; set; }           // foreign key            
        [Required]
        public int Bathroom { get; set; }    // foreign key

        [Required]
        public string? Address { get; set; }     // foreign key


        public string? UserName { get; set; }      // foreign key

        [Required]
        public string? ImageUrl { get; set; }        // foreign key

        public string? UserPhone { get; set; }    // foreign key
        public string? UserEmail { get; set; }    // foreign key
        public bool IsLoan { get; set; }          // foreign key

        public bool IsDiscount { get; set; }      // foreign key



        public DateTime Created { get; set; } = DateTime.Now;   // foreign key 

        public DateTime Updated { get; set; } = DateTime.Now;   // foreign key


        public virtual List<HomeSaleDetail> HomeSaleDetails { get; set; }     // foreign key
        public virtual List<ImageUrl> ImageUrls { get; set; }   // foreign key

        

    }
}
