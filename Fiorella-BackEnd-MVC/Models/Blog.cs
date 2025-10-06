namespace Fiorella_BackEnd_MVC.Models
{
    public class Blog:BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public DateTime Date { get; set; }
        public string Link { get; set; }
        public int ViewsCount { get; set; }
    }
}
