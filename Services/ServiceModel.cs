namespace Meteor_Web_App.Models
{
    public class ServiceItem
    {
        public string Slug { get; set; } = string.Empty; 
        public string Title { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public int ArticleId { get; set; } 
        public bool IsFlipped { get; set; } = false;
    }
}