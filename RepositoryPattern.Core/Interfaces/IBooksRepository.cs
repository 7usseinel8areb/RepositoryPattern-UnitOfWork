using RepositoryPattern.Core.Models;

namespace RepositoryPattern.Core.Interfaces;

public interface IBooksRepository : IBaseRepository<Book>
{
    Task<IEnumerable<Book>> SpecialMethod();
}
