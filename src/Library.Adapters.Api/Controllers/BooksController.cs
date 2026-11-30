using Library.Application.DTOs;
using Library.Application.Ports.In;
using Microsoft.AspNetCore.Mvc;

namespace Library.Adapters.Api.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    private readonly IBookUseCases _bookUseCases;

    public BooksController(IBookUseCases bookUseCases)
    {
        _bookUseCases = bookUseCases;
    }

    [HttpGet]
    public async Task<ActionResult<List<BookDto>>> GetAll(
        [FromQuery] bool onlyActive = true,
        [FromQuery] string? title = null,
        [FromQuery] string? author = null,
        [FromQuery] int? year = null)
    {
        var hasFilter = !string.IsNullOrWhiteSpace(title) || !string.IsNullOrWhiteSpace(author) || year.HasValue;

        var books = hasFilter
            ? await _bookUseCases.SearchAsync(title, author, year)
            : await _bookUseCases.GetAllAsync(onlyActive);

        return Ok(books);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookDto>> GetById(int id)
    {
        var book = await _bookUseCases.GetByIdAsync(id);
        return book is null ? NotFound() : Ok(book);
    }

    [HttpPost]
    public async Task<ActionResult<BookDto>> Create(CreateBookDto dto)
    {
        var result = await _bookUseCases.CreateAsync(dto);
        if (!result.Success)
            return BadRequest(new { error = result.Error });

        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _bookUseCases.DeleteAsync(id);
        if (!result.Success)
            return BadRequest(new { error = result.Error });

        return NoContent();
    }
}
