using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;

namespace DAL.EF;

public class ContentLibraryContextFactory : IDesignTimeDbContextFactory<ContentLibraryContext>
{
    public ContentLibraryContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ContentLibraryContext>();
        optionsBuilder.UseSqlite("Data Source=content_library.db");
        return new ContentLibraryContext(optionsBuilder.Options);
    }
}
