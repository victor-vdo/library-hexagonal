using Library.Application.Ports.In;
using Library.Application.UseCases;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IBookUseCases, BookUseCases>();
        services.AddScoped<IUserUseCases, UserUseCases>();
        services.AddScoped<ILoanUseCases, LoanUseCases>();

        return services;
    }
}
