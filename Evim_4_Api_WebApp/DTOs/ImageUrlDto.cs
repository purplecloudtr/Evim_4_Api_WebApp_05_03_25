using Evim_4_Api_WebApp.Entities;
using System.ComponentModel.DataAnnotations;

namespace Evim_4_Api_WebApp.DTOs
{
    public class ImageUrlDto
    {
        
        public int ImageId { get; set; }

        public string? Url { get; set; }



        // İlişkili tablolar. 

        public virtual HomeList Home { get; set; } //bir image url bir ev listesine ait olabilir.
    }
}
