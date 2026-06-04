namespace DAL.Entities;

public class Storage
{
    public int Id { get; set; }
    public string Name { get; set; } 
    public string Location { get; set; } 

    public ICollection<ContentItem> ContentItems { get; set; } = new List<ContentItem>();
}
