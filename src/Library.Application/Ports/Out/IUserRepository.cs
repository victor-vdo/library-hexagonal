using Library.Domain.Entities;

namespace Library.Application.Ports.Out;

/// <summary>Driven port: implemented by the persistence adapter.</summary>
public interface IUserRepository
{
    Task<List<User>> GetAllAsync();
    Task<User?> GetByIdAsync(int id);
    Task<bool> EmailExistsAsync(string email);
    Task AddAsync(User user);
}
