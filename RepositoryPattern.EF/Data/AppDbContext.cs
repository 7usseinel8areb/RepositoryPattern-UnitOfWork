using Microsoft.EntityFrameworkCore;
using RepositoryPattern.Core.Models;

namespace RepositoryPattern.EF.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{

    public DbSet<Author> Authors { get; set; }
    public DbSet<Book> Books { get; set; }

}
