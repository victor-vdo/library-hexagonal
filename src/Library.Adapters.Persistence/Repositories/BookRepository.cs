using Library.Application.Ports.Out;
using Library.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Adapters.Persistence.Repositories;

public class BookRepository : IBookRepository
{
    private readonly LibraryDbContext _context;

    public BookRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<Book>> GetAllAsync(bool onlyActive)
    {
        var query = _context.Books.AsQueryable();
        if (onlyActive)
            query = query.Where(b => b.Active);

        return await query.OrderBy(b => b.Title).ToListAsync();
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        return await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<List<Book>> SearchAsync(string? title, string? author, int? year)
    {
        var query = _context.Books.AsQueryable();

        if (!string.IsNullOrWhiteSpace(title))
            query = query.Where(b => b.Title.ToLower().Contains(title.ToLower()));

        if (!string.IsNullOrWhiteSpace(author))
            query = query.Where(b => b.Author.ToLower().Contains(author.ToLower()));

        if (year.HasValue)
            query = query.Where(b => b.Year == year.Value);

        return await query.OrderBy(b => b.Title).ToListAsync();
    }

    public async Task<bool> IsbnExistsAsync(string isbn)
    {
        return await _context.Books.AnyAsync(b => b.ISBN == isbn);
    }

    public async Task<bool> HasActiveLoanAsync(int bookId)
    {
        return await _context.Loans.AnyAsync(l => l.BookId == bookId && !l.Returned);
    }

    public async Task AddAsync(Book book)
    {
        await _context.Books.AddAsync(book);
    }
}
