using RepositoryPattern.Core.Interfaces;
using RepositoryPattern.Core.Models;
using RepositoryPattern.EF.Data;

namespace RepositoryPattern.EF.Repository;

public class UnitOfWork(AppDbContext _context) : IUnitOfWork
{
    public IBaseRepository<Author> Authors => new BaseRepository<Author>(_context);

    public IBooksRepository Books => new BooksRepository(_context);

    public int Complete() => _context.SaveChanges();

    public void Dispose() => _context.Dispose();
}
