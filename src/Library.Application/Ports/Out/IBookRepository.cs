using Library.Domain.Entities;

namespace Library.Application.Ports.Out;

/// <summary>Driven port: implemented by the persistence adapter.</summary>
public interface IBookRepository
{
    Task<List<Book>> GetAllAsync(bool onlyActive);
    Task<Book?> GetByIdAsync(int id);
    Task<List<Book>> SearchAsync(string? title, string? author, int? year);
    Task<bool> IsbnExistsAsync(string isbn);
    Task<bool> HasActiveLoanAsync(int bookId);
    Task AddAsync(Book book);
}
