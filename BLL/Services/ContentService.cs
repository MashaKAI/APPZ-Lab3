using BLL.DTO;
using BLL.Interfaces;
using DAL.Entities;
using DAL.Interfaces;

namespace BLL.Services;

public class ContentService : IContentService
{
    private readonly IUnitOfWork _uow;

    public ContentService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public void AddContentItem(ContentItemDTO contentDto)
    {
        var content = new ContentItem
        {
            Title = contentDto.Title,
            Description = contentDto.Description,
            Format = contentDto.Format,
            StorageId = contentDto.StorageId
        };
        _uow.ContentItems.Create(content);
        _uow.Save();
    }

    public void DeleteContentItem(int id)
    {
        _uow.ContentItems.Delete(id);
        _uow.Save();
    }

    public IEnumerable<ContentItemDTO> GetAllContentItems()
    {
        var items = _uow.ContentItems.GetAll();
        return MapToDTO(items);
    }

    public ContentItemDTO? GetContentItem(int id)
    {
        var item = _uow.ContentItems.Get(id);
        if (item == null) return null;
        var storage = _uow.Storages.Get(item.StorageId);
        return new ContentItemDTO
        {
            Id = item.Id,
            Title = item.Title,
            Description = item.Description,
            Format = item.Format,
            StorageId = item.StorageId,
            StorageName = storage?.Name
        };
    }

    public IEnumerable<ContentItemDTO> SearchByFormat(ContentFormat format)
    {
        bool CheckFormat(ContentItem c)
        {
            return c.Format == format;
        }
        var items = _uow.ContentItems.Find(CheckFormat);
        return MapToDTO(items);
    }

    public IEnumerable<ContentItemDTO> SearchByTitle(string title)
    {
        bool CheckTitle(ContentItem c)
        {
            return c.Title.Contains(title, StringComparison.OrdinalIgnoreCase);
        }
        var items = _uow.ContentItems.Find(CheckTitle);
        return MapToDTO(items);
    }

    public void UpdateContentItem(ContentItemDTO contentDto)
    {
        var item = _uow.ContentItems.Get(contentDto.Id);
        if (item != null)
        {
            item.Title = contentDto.Title;
            item.Description = contentDto.Description;
            item.Format = contentDto.Format;
            item.StorageId = contentDto.StorageId;
            _uow.ContentItems.Update(item);
            _uow.Save();
        }
    }

    private IEnumerable<ContentItemDTO> MapToDTO(IEnumerable<ContentItem> items)
    {
        var result = new List<ContentItemDTO>();
        foreach (var item in items)
        {
            var storage = _uow.Storages.Get(item.StorageId);
            result.Add(new ContentItemDTO
            {
                Id = item.Id,
                Title = item.Title,
                Description = item.Description,
                Format = item.Format,
                StorageId = item.StorageId,
                StorageName = storage?.Name
            });
        }
        return result;
    }
}
