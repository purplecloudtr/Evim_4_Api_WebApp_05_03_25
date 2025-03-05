namespace Evim_4_MVC_WebApp.Models
{
    public class ImageUrlViewModel
    {
        public int ImageId { get; set; }
        public string Url { get; set; }
        public int HomeId { get; set; }
        public HomeListViewModel Home { get; set; }
    }
}
