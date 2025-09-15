using RepositoryPattern.Core.Interfaces;
using RepositoryPattern.Core.Models;
using RepositoryPattern.EF.Data;

namespace RepositoryPattern.EF.Repository;

class BooksRepository(AppDbContext _context) : BaseRepository<Book>(_context), IBooksRepository
{
    public Task<IEnumerable<Book>> SpecialMethod()
    {
        throw new NotImplementedException();
    }
}
