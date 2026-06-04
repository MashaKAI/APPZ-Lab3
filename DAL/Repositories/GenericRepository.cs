using DAL.EF;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories;

/// <summary>
/// Provides a generic implementation for basic CRUD operations.
/// </summary>
/// <typeparam name="T">The type of the entity, must be a reference type.</typeparam>
public class GenericRepository<T> : IRepository<T> where T : class
{
    private readonly ContentLibraryContext _databaseContext;
    private readonly DbSet<T> _entitySet;

    /// <summary>
    /// Initializes a new instance of the <see cref="GenericRepository{T}"/> class.
    /// </summary>
    /// <param name="databaseContext">The Entity Framework database context.</param>
    public GenericRepository(ContentLibraryContext databaseContext)
    {
        _databaseContext = databaseContext ?? throw new ArgumentNullException(nameof(databaseContext));
        _entitySet = _databaseContext.Set<T>();
    }

    public IEnumerable<T> GetAll()
    {
        return _entitySet.ToList();
    }

    public T? Get(int id)
    {
        return _entitySet.Find(id);
    }

    public IEnumerable<T> Find(Func<T, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return _entitySet.Where(predicate).ToList();
    }

    public void Create(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _entitySet.Add(item);
    }

    public void Update(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        
        _entitySet.Attach(item);
        _databaseContext.Entry(item).State = EntityState.Modified;
    }

    public void Delete(int id)
    {
        var entityToRemove = _entitySet.Find(id);
        
        if (entityToRemove != null)
        {
            _entitySet.Remove(entityToRemove);
        }
    }
}
