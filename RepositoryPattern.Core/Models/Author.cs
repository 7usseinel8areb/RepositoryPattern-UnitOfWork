using System.ComponentModel.DataAnnotations;

namespace RepositoryPattern.Core.Models;

public class Author
{
    public int Id { get; set; }

    [Required, MaxLength(250)]
    public string Name { get; set; } = string.Empty;
    public ICollection<Book> Books { get; set; } = new List<Book>();
}
