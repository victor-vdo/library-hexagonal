using Library.Application.DTOs;
using Library.Application.Ports.In;
using Microsoft.AspNetCore.Mvc;

namespace Library.Adapters.Api.Controllers;

[ApiController]
[Route("api/loans")]
public class LoansController : ControllerBase
{
    private readonly ILoanUseCases _loanUseCases;

    public LoansController(ILoanUseCases loanUseCases)
    {
        _loanUseCases = loanUseCases;
    }

    [HttpGet]
    public async Task<ActionResult<List<LoanDto>>> GetAll()
    {
        return Ok(await _loanUseCases.GetAllAsync());
    }

    [HttpPost]
    public async Task<ActionResult<LoanDto>> Create(CreateLoanDto dto)
    {
        var result = await _loanUseCases.CreateAsync(dto);
        if (!result.Success)
            return BadRequest(new { error = result.Error });

        return Created(string.Empty, result.Data);
    }

    [HttpPost("{id:int}/return")]
    public async Task<IActionResult> Return(int id)
    {
        var result = await _loanUseCases.ReturnAsync(id);
        if (!result.Success)
            return BadRequest(new { error = result.Error });

        return NoContent();
    }
}
