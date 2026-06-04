namespace DAL.Entities;

public enum ContentFormat
{
    Book,
    Document,
    Video,
    Audio
}

public class ContentItem
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; } 
    public ContentFormat Format { get; set; }
    
    public int StorageId { get; set; }
    public Storage Storage { get; set; } 
}
