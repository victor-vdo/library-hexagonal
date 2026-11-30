namespace Library.Application.Ports.Out;

public interface IUnitOfWork
{
    Task SaveChangesAsync();
}
