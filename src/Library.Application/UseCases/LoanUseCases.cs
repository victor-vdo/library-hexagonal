using Library.Application.Common;
using Library.Application.DTOs;
using Library.Application.Ports.In;
using Library.Application.Ports.Out;
using Library.Domain.Entities;

namespace Library.Application.UseCases;

public class LoanUseCases : ILoanUseCases
{
    private readonly ILoanRepository _loans;
    private readonly IBookRepository _books;
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;

    public LoanUseCases(ILoanRepository loans, IBookRepository books, IUserRepository users, IUnitOfWork unitOfWork)
    {
        _loans = loans;
        _books = books;
        _users = users;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<LoanDto>> GetAllAsync()
    {
        var loans = await _loans.GetAllAsync();
        return loans.Select(ToDto).ToList();
    }

    public async Task<Result<LoanDto>> CreateAsync(CreateLoanDto dto)
    {
        var user = await _users.GetByIdAsync(dto.UserId);
        if (user is null || !user.Active)
            return Result<LoanDto>.Fail("User not found.");

        var book = await _books.GetByIdAsync(dto.BookId);
        if (book is null || !book.Active)
            return Result<LoanDto>.Fail("Book not found.");

        if (await _loans.HasActiveLoanForBookAsync(dto.BookId))
            return Result<LoanDto>.Fail("This book is already on loan.");

        var loan = Loan.Create(dto.UserId, dto.BookId);
        await _loans.AddAsync(loan);
        await _unitOfWork.SaveChangesAsync();

        loan.User = user;
        loan.Book = book;
        return Result<LoanDto>.Ok(ToDto(loan));
    }

    public async Task<Result> ReturnAsync(int loanId)
    {
        var loan = await _loans.GetByIdAsync(loanId);
        if (loan is null)
            return Result.Fail("Loan not found.");

        if (loan.Returned)
            return Result.Fail("This loan has already been returned.");

        loan.Return();
        await _unitOfWork.SaveChangesAsync();

        return Result.Ok();
    }

    private static LoanDto ToDto(Loan loan) => new()
    {
        Id = loan.Id,
        BookId = loan.BookId,
        BookTitle = loan.Book?.Title ?? string.Empty,
        UserId = loan.UserId,
        UserName = loan.User?.Name ?? string.Empty,
        LoanDate = loan.LoanDate,
        DueDate = loan.DueDate,
        ReturnDate = loan.ReturnDate,
        Returned = loan.Returned,
        DaysLate = loan.DaysLate,
        StatusMessage = loan.StatusMessage,
    };
}
