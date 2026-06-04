using BLL.DTO;
using BLL.Interfaces;
using DAL.Entities;
using DAL.Interfaces;

namespace BLL.Services;

public class StorageService : IStorageService
{
    private readonly IUnitOfWork _uow;

    public StorageService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public void AddStorage(StorageDTO storageDto)
    {
        var storage = new Storage
        {
            Name = storageDto.Name,
            Location = storageDto.Location
        };
        _uow.Storages.Create(storage);
        _uow.Save();
    }

    public void DeleteStorage(int id)
    {
        _uow.Storages.Delete(id);
        _uow.Save();
    }

    public IEnumerable<StorageDTO> GetAllStorages()
    {
        var storages = _uow.Storages.GetAll();
        return storages.Select(s => new StorageDTO
        {
            Id = s.Id,
            Name = s.Name,
            Location = s.Location
        }).ToList();
    }

    public StorageDTO? GetStorage(int id)
    {
        var storage = _uow.Storages.Get(id);
        if (storage == null) return null;
        return new StorageDTO
        {
            Id = storage.Id,
            Name = storage.Name,
            Location = storage.Location
        };
    }

    public void UpdateStorage(StorageDTO storageDto)
    {
        var storage = _uow.Storages.Get(storageDto.Id);
        if (storage != null)
        {
            storage.Name = storageDto.Name;
            storage.Location = storageDto.Location;
            _uow.Storages.Update(storage);
            _uow.Save();
        }
    }
}
