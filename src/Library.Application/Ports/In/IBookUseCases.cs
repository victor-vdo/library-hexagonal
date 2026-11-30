using Library.Application.Common;
using Library.Application.DTOs;

namespace Library.Application.Ports.In;

/// <summary>Driving port: implemented by the application's use cases, called by inbound adapters (e.g. the API).</summary>
public interface IBookUseCases
{
    Task<List<BookDto>> GetAllAsync(bool onlyActive);
    Task<List<BookDto>> SearchAsync(string? title, string? author, int? year);
    Task<BookDto?> GetByIdAsync(int id);
    Task<Result<BookDto>> CreateAsync(CreateBookDto dto);
    Task<Result> DeleteAsync(int id);
}
