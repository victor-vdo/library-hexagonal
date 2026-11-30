using Library.Domain.Entities;

namespace Library.Application.Ports.Out;

/// <summary>Driven port: implemented by the persistence adapter.</summary>
public interface ILoanRepository
{
    Task<List<Loan>> GetAllAsync();
    Task<Loan?> GetByIdAsync(int id);
    Task<bool> HasActiveLoanForBookAsync(int bookId);
    Task AddAsync(Loan loan);
}
