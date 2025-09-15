using Microsoft.AspNetCore.Mvc;
using RepositoryPattern.Core.Interfaces;

namespace RepositoryPattern.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(IUnitOfWork _unit) : ControllerBase
{
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAuthorById(int id)
    {
        return Ok(await _unit.Authors.GetByIdAsync(id));
    }
}
