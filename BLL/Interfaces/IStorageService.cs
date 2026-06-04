using BLL.DTO;

namespace BLL.Interfaces;

public interface IStorageService
{
    void AddStorage(StorageDTO storageDto);
    void UpdateStorage(StorageDTO storageDto);
    void DeleteStorage(int id);
    StorageDTO? GetStorage(int id);
    IEnumerable<StorageDTO> GetAllStorages();
}
