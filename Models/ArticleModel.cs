public class ArticleModel
{
    public int Id { get; set; }
    public string? Slug { get; set; } 
    public bool IsService { get; set; } = false; 
    public DateTime Date { get; set; }
    public required string Title { get; set; }
    
    public string? FirstImageUrl { get; set; }
    public string? FirstSubtitle { get; set; }
    public string? Description { get; set; }
    public string? SecondDescription { get; set; }
    public string[] ImageUrl { get; set; } = Array.Empty<string>();
    public string[] AudioUrl { get; set; } = Array.Empty<string>();
    public string[]? SectionTitles { get; set; }
    public string[] Content { get; set; } = Array.Empty<string>();
    public required string StoreUrl { get; set; }
}