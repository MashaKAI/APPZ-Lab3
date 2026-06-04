using DAL.Interfaces;
using DAL.Entities;
using DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace DAL.EF;

public class UnitOfWork : IUnitOfWork
{
    private readonly ContentLibraryContext _context;
    private GenericRepository<ContentItem>? _contentItemRepository;
    private GenericRepository<Storage>? _storageRepository;

    public UnitOfWork(string connectionString)
    {
        var optionsBuilder = new Microsoft.EntityFrameworkCore.DbContextOptionsBuilder<ContentLibraryContext>();
        optionsBuilder.UseSqlite(connectionString);
        _context = new ContentLibraryContext(optionsBuilder.Options);
    }

    public IRepository<ContentItem> ContentItems => 
        _contentItemRepository ??= new GenericRepository<ContentItem>(_context);

    public IRepository<Storage> Storages => 
        _storageRepository ??= new GenericRepository<Storage>(_context);

    public void Save()
    {
        _context.SaveChanges();
    }

    private bool _disposed = false;

    public virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                _context.Dispose();
            }
            _disposed = true;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
