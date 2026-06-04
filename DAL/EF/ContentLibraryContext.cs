using DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL.EF;

public class ContentLibraryContext : DbContext
{
    public DbSet<ContentItem> ContentItems { get; set; } = null!;

    public DbSet<Storage> Storages { get; set; } = null!;

    public ContentLibraryContext()
    {
    }

    public ContentLibraryContext(DbContextOptions<ContentLibraryContext> options) 
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=content_library.db");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}
