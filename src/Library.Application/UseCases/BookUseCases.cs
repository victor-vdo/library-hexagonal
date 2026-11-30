using Library.Application.Common;
using Library.Application.DTOs;
using Library.Application.Ports.In;
using Library.Application.Ports.Out;
using Library.Domain.Entities;

namespace Library.Application.UseCases;

public class BookUseCases : IBookUseCases
{
    private readonly IBookRepository _books;
    private readonly IUnitOfWork _unitOfWork;

    public BookUseCases(IBookRepository books, IUnitOfWork unitOfWork)
    {
        _books = books;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<BookDto>> GetAllAsync(bool onlyActive)
    {
        var books = await _books.GetAllAsync(onlyActive);
        return books.Select(ToDto).ToList();
    }

    public async Task<List<BookDto>> SearchAsync(string? title, string? author, int? year)
    {
        var books = await _books.SearchAsync(title, author, year);
        return books.Select(ToDto).ToList();
    }

    public async Task<BookDto?> GetByIdAsync(int id)
    {
        var book = await _books.GetByIdAsync(id);
        return book is null ? null : ToDto(book);
    }

    public async Task<Result<BookDto>> CreateAsync(CreateBookDto dto)
    {
        if (await _books.IsbnExistsAsync(dto.ISBN))
            return Result<BookDto>.Fail("A book with this ISBN is already registered.");

        var book = new Book
        {
            Title = dto.Title,
            Author = dto.Author,
            ISBN = dto.ISBN,
            Year = dto.Year,
            Active = true,
        };

        await _books.AddAsync(book);
        await _unitOfWork.SaveChangesAsync();

        return Result<BookDto>.Ok(ToDto(book));
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var book = await _books.GetByIdAsync(id);
        if (book is null)
            return Result.Fail("Book not found.");

        if (await _books.HasActiveLoanAsync(id))
            return Result.Fail("Cannot remove: the book currently has an active loan.");

        book.Active = false;
        await _unitOfWork.SaveChangesAsync();

        return Result.Ok();
    }

    private static BookDto ToDto(Book book) => new()
    {
        Id = book.Id,
        Title = book.Title,
        Author = book.Author,
        ISBN = book.ISBN,
        Year = book.Year,
        Active = book.Active,
    };
}
