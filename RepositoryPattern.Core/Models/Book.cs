using System.ComponentModel.DataAnnotations;

namespace RepositoryPattern.Core.Models;

public class Book
{
    public int Id { get; set; }

    [Required, MaxLength(250)]
    public string Title { get; set; } = string.Empty;
    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;
}