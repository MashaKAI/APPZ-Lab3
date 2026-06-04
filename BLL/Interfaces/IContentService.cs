using BLL.DTO;
using DAL.Entities;

namespace BLL.Interfaces;

public interface IContentService
{
    void AddContentItem(ContentItemDTO contentDto);
    void UpdateContentItem(ContentItemDTO contentDto);
    void DeleteContentItem(int id);
    ContentItemDTO? GetContentItem(int id);
    IEnumerable<ContentItemDTO> GetAllContentItems();
    IEnumerable<ContentItemDTO> SearchByTitle(string title);
    IEnumerable<ContentItemDTO> SearchByFormat(ContentFormat format);
}
