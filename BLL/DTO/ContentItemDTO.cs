using DAL.Entities;

namespace BLL.DTO;

public class ContentItemDTO
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public ContentFormat Format { get; set; }
    public int StorageId { get; set; }
    public string? StorageName { get; set; }
}
