using Microsoft.AspNetCore.Mvc;
using RepositoryPattern.Core.Interfaces;

namespace RepositoryPattern.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BookController(IUnitOfWork _unit) : ControllerBase
{
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetBookorById(int id)
    {
        return Ok(await _unit.Books.GetByIdAsync(id));
    }

    [HttpGet("title/{title}")]
    public IActionResult GetBookByTitle(string title)
    {
        var book = _unit.Books.Find(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
        if (book == null)
        {
            return NotFound();
        }
        return Ok(book);
    }
}
