using DAL.Entities;

namespace DAL.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<ContentItem> ContentItems { get; }
    IRepository<Storage> Storages { get; }
    void Save();
}
