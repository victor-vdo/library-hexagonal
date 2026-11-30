using Library.Application.DTOs;
using Library.Application.Ports.In;
using Microsoft.AspNetCore.Mvc;

namespace Library.Adapters.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IUserUseCases _userUseCases;

    public UsersController(IUserUseCases userUseCases)
    {
        _userUseCases = userUseCases;
    }

    [HttpGet]
    public async Task<ActionResult<List<UserDto>>> GetAll()
    {
        return Ok(await _userUseCases.GetAllAsync());
    }

    [HttpPost]
    public async Task<ActionResult<UserDto>> Create(CreateUserDto dto)
    {
        var result = await _userUseCases.CreateAsync(dto);
        if (!result.Success)
            return BadRequest(new { error = result.Error });

        return Created(string.Empty, result.Data);
    }
}
