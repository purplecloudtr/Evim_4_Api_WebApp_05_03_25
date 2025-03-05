using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedProjectClassLib.ViewModels
{
    public class HomeListViewModel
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

        public int NHoodId { get; set; }
        public int BuildingId { get; set; }

        public DateTime Created { get; set; } = DateTime.Now;

        public DateTime Updated { get; set; }

        public int CityId { get; set; }
        public int SituationId { get; set; }

        public string VarietyName { get; set; }

        //public virtual List<HomeSaleDetail> HomeSaleDetails { get; set; }
        //public virtual List<ImageUrl> ImageUrls { get; set; }

        //public virtual Variety Variety { get; set; }

        //public virtual City City { get; set; }

        //public virtual Situation Situation { get; set; }

        //public virtual Building Building { get; set; }

    }
}
