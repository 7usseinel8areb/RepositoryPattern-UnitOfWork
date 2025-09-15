using RepositoryPattern.Core.Models;

namespace RepositoryPattern.Core.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IBaseRepository<Author> Authors { get; }
    IBooksRepository Books { get; }

    int Complete();

}
