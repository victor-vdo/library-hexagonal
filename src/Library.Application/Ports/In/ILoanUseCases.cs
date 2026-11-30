using Library.Application.Common;
using Library.Application.DTOs;

namespace Library.Application.Ports.In;

/// <summary>Driving port: implemented by the application's use cases, called by inbound adapters (e.g. the API).</summary>
public interface ILoanUseCases
{
    Task<List<LoanDto>> GetAllAsync();
    Task<Result<LoanDto>> CreateAsync(CreateLoanDto dto);
    Task<Result> ReturnAsync(int loanId);
}
