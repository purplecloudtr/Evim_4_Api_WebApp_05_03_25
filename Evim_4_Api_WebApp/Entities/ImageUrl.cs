using System.ComponentModel.DataAnnotations;

namespace Evim_4_Api_WebApp.Entities
{
    public class ImageUrl
    {
        [Key]
        public int ImageId { get; set; }

        public string? Url { get; set; }

        public int HomeId { get; set; }



        // İlişkili tablolar. 

        public virtual HomeList Home { get; set; } //bir image url bir ev listesine ait olabilir.

    }
}
