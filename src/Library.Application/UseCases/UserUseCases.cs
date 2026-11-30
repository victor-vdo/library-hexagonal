using Library.Application.Common;
using Library.Application.DTOs;
using Library.Application.Ports.In;
using Library.Application.Ports.Out;
using Library.Domain.Entities;

namespace Library.Application.UseCases;

public class UserUseCases : IUserUseCases
{
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;

    public UserUseCases(IUserRepository users, IUnitOfWork unitOfWork)
    {
        _users = users;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<UserDto>> GetAllAsync()
    {
        var users = await _users.GetAllAsync();
        return users.Select(ToDto).ToList();
    }

    public async Task<Result<UserDto>> CreateAsync(CreateUserDto dto)
    {
        if (await _users.EmailExistsAsync(dto.Email))
            return Result<UserDto>.Fail("A user with this e-mail is already registered.");

        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            Active = true,
        };

        await _users.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return Result<UserDto>.Ok(ToDto(user));
    }

    private static UserDto ToDto(User user) => new()
    {
        Id = user.Id,
        Name = user.Name,
        Email = user.Email,
        Active = user.Active,
    };
}
